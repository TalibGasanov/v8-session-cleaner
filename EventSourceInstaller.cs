using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Diagnostics;

namespace V8SessionCleaner
{
    [RunInstaller(true)]
    public sealed class EventSourceInstaller : Installer
    {
        private const string SourceCreatedKey = "V8SessionCleaner.EventSourceCreated";
        private const string LogName = "Application";

        public override void Install(IDictionary stateSaver)
        {
            base.Install(stateSaver);
            try
            {
                EnsureSource(stateSaver,
                    () => EventLog.SourceExists(SourceName),
                    () => EventLog.LogNameFromSourceName(SourceName, "."),
                    () => EventLog.CreateEventSource(SourceName, LogName));
            }
            catch (Exception error) when (error is InvalidOperationException ||
                error is System.Security.SecurityException ||
                error is UnauthorizedAccessException ||
                error is System.ComponentModel.Win32Exception)
            {
                throw new InstallException("Не удалось зарегистрировать источник событий. Запустите установщик от имени администратора.", error);
            }
        }

        public override void Rollback(IDictionary savedState)
        {
            try
            {
                RollbackSource(savedState,
                    () => EventLog.SourceExists(SourceName),
                    () => EventLog.LogNameFromSourceName(SourceName, "."),
                    () => EventLog.DeleteEventSource(SourceName));
            }
            finally
            {
                base.Rollback(savedState);
            }
        }

        private static string SourceName
        {
            get { return typeof(EventSourceInstaller).Assembly.GetName().Name; }
        }

        internal static void EnsureSource(IDictionary state, Func<bool> exists, Func<string> getLogName, Action create)
        {
            if (exists())
            {
                string existingLog = getLogName();
                if (!string.Equals(existingLog, LogName, StringComparison.OrdinalIgnoreCase))
                    throw new InstallException(string.Format(
                        "Источник событий {0} уже зарегистрирован в журнале {1}, а не {2}.",
                        SourceName, existingLog, LogName));
                return;
            }

            create();
            state[SourceCreatedKey] = true;
        }

        internal static void RollbackSource(IDictionary state, Func<bool> exists, Func<string> getLogName, Action delete)
        {
            if (state != null && state.Contains(SourceCreatedKey) &&
                state[SourceCreatedKey] is bool && (bool)state[SourceCreatedKey] &&
                exists() && string.Equals(getLogName(), LogName, StringComparison.OrdinalIgnoreCase))
                delete();
        }
    }
}
