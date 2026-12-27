using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace V8SessionCleaner
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static int Main()
        {
            string[] args = Environment.GetCommandLineArgs();

            if (args.Count() > 2) throw new Exception("Не допустимое количество параметров командной строки");

            bool autoMode = (args.Contains("auto") || args.Contains("Auto") || args.Contains("AUTO"));

            if (!autoMode)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
                return 0;
            }
            else
            {
                AppLog appLog = new AppLog(message => Console.Error.WriteLine(message));
                MainForm f = null;
                bool error = false;
                try
                {
                    f = new MainForm(appLog, true);
                    f.Kill(true);
                    error = f.FailedSessions != 0;
                    appLog.WriteEntry(
                        string.Format("Обработка сеансов на серверах {0} выполнена. Удалено сеансов: {1}. Ошибок удаления: {2}.",
                            f.GetServerNames(), f.KilledSessions, f.FailedSessions),
                        error ? EventLogEntryType.Error : EventLogEntryType.Information);
                }
                catch (Exception e)
                {
                    appLog.WriteEntry(
                        string.Format("Возникла ошибка при обработке сеансов. Список серверов: {0}{1}{2}",
                            f == null ? "недоступен" : f.GetServerNames(), Environment.NewLine, e),
                        EventLogEntryType.Error);
                    error = true;
                }
                finally
                {
                    if (f != null)
                        f.Dispose();
                }
                return error || appLog.FailedWrites != 0 ? 1 : 0;
            }

        }
    }
}
