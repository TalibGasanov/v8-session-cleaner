using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Text;
using System.Threading;

namespace V8SessionCleaner
{
    internal sealed class AppLog
    {
        private const long MaxFileBytes = 1024 * 1024;
        private const int MaxEntryChars = 32000;
        private readonly Action<string, EventLogEntryType> writeEvent;
        private readonly Action<string> writeFallback;
        private readonly Action<string> reportFailure;
        private readonly List<string> failures = new List<string>();

        internal AppLog(Action<string> reportFailure = null)
            : this(WriteEvent, WriteFallback, reportFailure)
        {
        }

        internal AppLog(Action<string, EventLogEntryType> writeEvent, Action<string> writeFallback, Action<string> reportFailure)
        {
            this.writeEvent = writeEvent;
            this.writeFallback = writeFallback;
            this.reportFailure = reportFailure;
        }

        internal int FailedWrites { get { return failures.Count; } }
        internal IReadOnlyList<string> Failures { get { return failures; } }

        internal void WriteEntry(string message, EventLogEntryType type)
        {
            try
            {
                writeEvent(message, type);
            }
            catch (Exception eventError) when (IsLoggingError(eventError))
            {
                try
                {
                    writeFallback(string.Format("{0:O} [{1}]{2}{3}{2}Ошибка журнала Windows: {4}{2}{2}",
                        DateTimeOffset.Now, type, Environment.NewLine, message, eventError));
                }
                catch (Exception fileError) when (IsLoggingError(fileError))
                {
                    string failure = string.Format("Не удалось записать сообщение в журнал Windows и резервный файл.{0}" +
                        "Исходное сообщение: {1}{0}Ошибка журнала Windows: {2}{0}Ошибка резервного файла: {3}",
                        Environment.NewLine, message, eventError, fileError);
                    failures.Add(failure);
                    if (reportFailure != null)
                    {
                        try
                        {
                            reportFailure(failure);
                        }
                        catch (Exception reportError) when (IsLoggingError(reportError))
                        {
                            // FailedWrites still signals the failure if stderr is unavailable.
                        }
                    }
                }
            }
        }

        private static void WriteEvent(string message, EventLogEntryType type)
        {
            using (EventLog log = new EventLog())
            {
                log.Source = typeof(AppLog).Assembly.GetName().Name;
                log.WriteEntry(message, type);
            }
        }

        private static void WriteFallback(string entry)
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrEmpty(localAppData))
                throw new IOException("Не удалось определить каталог LocalApplicationData.");

            WriteFallback(entry, Path.Combine(localAppData, "V8SessionCleaner", "Logs"));
        }

        internal static void WriteFallback(string entry, string directory)
        {
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "V8SessionCleaner.log");
            if (entry.Length > MaxEntryChars)
                entry = entry.Substring(0, MaxEntryChars) + Environment.NewLine + "[Запись сокращена]" + Environment.NewLine;

            FileStream lockFile = null;
            for (int attempt = 0; attempt < 10; attempt++)
            {
                try
                {
                    lockFile = new FileStream(path + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                    break;
                }
                catch (IOException)
                {
                    if (attempt == 9) throw;
                    Thread.Sleep(100);
                }
            }

            using (lockFile)
            {
                if (File.Exists(path) && new FileInfo(path).Length + Encoding.UTF8.GetByteCount(entry) > MaxFileBytes)
                {
                    string previous = path + ".1";
                    if (File.Exists(previous))
                        File.Delete(previous);
                    File.Move(path, previous);
                }
                File.AppendAllText(path, entry, Encoding.UTF8);
            }
        }

        private static bool IsLoggingError(Exception error)
        {
            return error is IOException || error is UnauthorizedAccessException ||
                error is SecurityException || error is Win32Exception ||
                error is InvalidOperationException || error is ArgumentException ||
                error is NotSupportedException;
        }
    }
}
