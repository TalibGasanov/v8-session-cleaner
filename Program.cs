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
        static void Main()
        {

            EventLog appLog = new EventLog();
            appLog.Source = System.Reflection.Assembly.GetCallingAssembly().GetName().Name;

            string[] args = Environment.GetCommandLineArgs();

            if (args.Count() > 2) throw new Exception("Не допустимое количество параметров командной строки");

            bool autoMode = (args.Contains("auto") || args.Contains("Auto") || args.Contains("AUTO"));

            if (!autoMode)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            else
            {
                MainForm f = null;
                bool Error = false;
                try
                {
                    f = new MainForm();
                    f.Kill(true);
                    Error = false;
                }
                catch (Exception e)
                {
                    appLog.WriteEntry(
                        string.Format("Возникла ошибка при удалении сеансов c сообщением: {0} Вложенное сообщение: {1}. Список серверов для обработки: {2}"
                        , e.Message
                        , (e.InnerException == null) ? "Пусто" : e.InnerException.Message,
                        f.GetServerNames())
                        ,EventLogEntryType.Error);
                    Error = true;
                }
                if (!Error)
                    appLog.WriteEntry(
                        string.Format("Обработка сеансов на серверах {0} выполнена. Удалено сеансов {1}", f.GetServerNames(), 
                                    f.KilledSessions)
                        , EventLogEntryType.Information);

                Environment.Exit(0);
            }

        }
    }
}
