using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
#if V83
using V83;
#else
using V85;
#endif

namespace V8SessionCleaner
{
    public partial class MainForm : Form
    {
        public MainForm() : this(new AppLog(), false)
        {
        }

        internal MainForm(AppLog appLog, bool autoMode)
        {
            this.appLog = appLog;
            this.autoMode = autoMode;
            InitializeComponent();
            dataGrid.ColumnHeaderMouseClick += dataGrid_ColumnHeaderMouseClick;

            this.txtBoxServerName.Text = ConfigurationManager.AppSettings.Get("Servers");
            this.labelTotal.Text = labelTotalText;
            this.labelKilledSessions.Text = labelKilledSessionsText;
            this.labelKilledSessions.Visible = false;

            listOfServers = new List<string>(this.txtBoxServerName.Text.Split(';'));

            List<string> tmpList = new List<string>();
            foreach (string s in listOfServers)
            {
                string _s = s.Trim();
                if (_s.Trim() != "" || _s.Trim() != string.Empty)
                    tmpList.Add(_s);

            }
            listOfServers.Clear();
            listOfServers = tmpList;

        }

        public int KilledSessions = 0;
        internal int FailedSessions { get; private set; }
        private const string labelTotalText = "Всего сеансов: ";
        private const string labelKilledSessionsText = "Удалено: ";
        private const string labelSleepedSessionsText = "Спящих: ";

        private readonly AppLog appLog;
        private readonly bool autoMode;

        private List<string> listOfServers = null;
        private List<V8SessionInfo> sList = null;
        private PropertyDescriptor sortProperty;
        private ListSortDirection sortDirection = ListSortDirection.Ascending;

        public string GetServerNames()
        {
            return this.txtBoxServerName.Text;
        }

        public void GetDeadSessions(string ServerName, bool DelDeadSessions)
        {
            GetDeadSessions(ServerName, DelDeadSessions, null);
        }

        private void GetDeadSessions(string ServerName, bool DelDeadSessions, IList<V8SessionInfo> sessionsToDelete)
        {
            COMConnector comConnector = null;
            IServerAgentConnection agentConnection = null;

            try
            {
                if (comConnector == null) comConnector = new COMConnector();
                try
                {
                    if (agentConnection == null) agentConnection = comConnector.ConnectAgent(ServerName);
                }
                catch(Exception e)
                {
                    throw new V8SessionCleanerException(
                        string.Format("Не удалось подключиться к агенту сервера: {0}", ServerName),
                        e);
                }

                Array clusters = agentConnection.GetClusters();
                Array sessions = null;

                foreach (IClusterInfo c in clusters)
                {
                    agentConnection.Authenticate(c, "", "");

                    sessions = agentConnection.GetSessions(c);
                    foreach (ISessionInfo s in sessions)
                    {
                        V8SessionInfo v8sf = new V8SessionInfo(ServerName,c, s);

                        bool shouldDelete = sessionsToDelete == null
                            ? v8sf.Hibernate && DelDeadSessions
                            : sessionsToDelete.Any(selected =>
                                selected.Server.Equals(v8sf.Server, StringComparison.OrdinalIgnoreCase) &&
                                selected.Cluster.Equals(v8sf.Cluster, StringComparison.OrdinalIgnoreCase) &&
                                selected.SessionID == v8sf.SessionID);

                        if (shouldDelete)
                            try {
                                agentConnection.TerminateSession(c, s);
                                KilledSessions++;
                            }
                            catch (Exception e)
                            {
                                FailedSessions++;
                                appLog.WriteEntry(
                                    string.Format("Ошибка при удалении сеанса. Сервер: {0}; кластер: {1}; ID сеанса: {2}.{3}{4}",
                                        ServerName, v8sf.Cluster, v8sf.SessionID, Environment.NewLine, e)
                                    , EventLogEntryType.Error);
                                sList.Add(v8sf);
                            }
                        else
                            sList.Add(v8sf);

                    }
                }
            }
            finally
            {
                if (comConnector!=null)
                    Marshal.ReleaseComObject(comConnector);
                if (agentConnection != null)
                    Marshal.ReleaseComObject(agentConnection);

                comConnector = null;
                agentConnection = null;
            }

        }

        public void Kill(bool DelDeadSessions)
        {
            Kill(DelDeadSessions, null);
        }

        private void Kill(bool DelDeadSessions, IList<V8SessionInfo> sessionsToDelete)
        {
            int failedWritesBefore = appLog.FailedWrites;
            try
            {
                KillCore(DelDeadSessions, sessionsToDelete);
            }
            finally
            {
                for (int i = failedWritesBefore; !autoMode && i < appLog.FailedWrites; i++)
                    MessageBox.Show(appLog.Failures[i], "Ошибка записи журнала",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void KillCore(bool DelDeadSessions, IList<V8SessionInfo> sessionsToDelete)
        {
            if (sList == null)
                sList = new List<V8SessionInfo>();

            sList.Clear();
            dataGrid.DataSource = null;
            dataGrid.Refresh();
            KilledSessions = 0;
            FailedSessions = 0;

            if (listOfServers.Count <= 0) return;

            foreach (string ServerName in listOfServers)
                GetDeadSessions(ServerName, DelDeadSessions, sessionsToDelete);

            UpdateGrid();

            this.labelTotal.Text = labelTotalText + sList.Count().ToString();

            if (KilledSessions != 0)
            {
                this.labelKilledSessions.Text = labelKilledSessionsText + KilledSessions.ToString();
                this.labelKilledSessions.Visible = true;
            }
            else
            {
                this.labelKilledSessions.Text = labelKilledSessionsText + "0";
                this.labelKilledSessions.Visible = false;
            }

            int sleepedCount = 0;
            foreach (V8SessionInfo si in sList) if (si.Hibernate) sleepedCount++;

            this.labelSleepedSessions.Text = labelSleepedSessionsText + sleepedCount.ToString();

        }

        private void UpdateGrid()
        {
            if (sortProperty == null)
                dataGrid.DataSource = sList;
            else if (sortDirection == ListSortDirection.Ascending)
                dataGrid.DataSource = sList.OrderBy(session => sortProperty.GetValue(session)).ToList();
            else
                dataGrid.DataSource = sList.OrderByDescending(session => sortProperty.GetValue(session)).ToList();

            foreach (DataGridViewColumn column in dataGrid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.Programmatic;
                column.HeaderCell.SortGlyphDirection =
                    sortProperty != null && column.DataPropertyName == sortProperty.Name
                        ? (sortDirection == ListSortDirection.Ascending ? SortOrder.Ascending : SortOrder.Descending)
                        : SortOrder.None;
            }

            dataGrid.Refresh();
        }

        private void dataGrid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridViewColumn column = dataGrid.Columns[e.ColumnIndex];
            PropertyDescriptor property = TypeDescriptor.GetProperties(typeof(V8SessionInfo))[column.DataPropertyName];
            if (property == null)
                return;

            sortDirection = sortProperty != null && sortProperty.Name == property.Name &&
                sortDirection == ListSortDirection.Ascending
                    ? ListSortDirection.Descending
                    : ListSortDirection.Ascending;
            sortProperty = property;
            UpdateGrid();
        }

        private void btnPrintSessions_Click(object sender, EventArgs e)
        {
            Kill(false);
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            Kill(true);
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            List<V8SessionInfo> selectedSessions = new List<V8SessionInfo>();
            foreach (DataGridViewRow row in dataGrid.SelectedRows)
            {
                V8SessionInfo session = row.DataBoundItem as V8SessionInfo;
                if (session != null)
                    selectedSessions.Add(session);
            }

            if (selectedSessions.Count == 0)
            {
                MessageBox.Show("Выделите сеансы для удаления.", "Удалить выделенные",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                string.Format("Завершить выбранные сеансы ({0})? Активные сеансы также будут завершены.", selectedSessions.Count),
                "Удалить выделенные",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirmation != DialogResult.Yes)
                return;

            Kill(false, selectedSessions);
        }


        private void btnAboutBox_Click_1(object sender, EventArgs e)
        {
            AboutBox ab = new AboutBox();
            ab.ShowDialog();
        }
    }

    public class V8SessionInfo
    {

        public V8SessionInfo(string ServerName, IClusterInfo c, ISessionInfo s)
        {
            this.Server = ServerName;
            this.SessionID = s.SessionID;
            this.UserName = s.userName;
            this.Hibernate = s.Hibernate;
            this.infoBase = s.infoBase.Name;
            this.Cluster = c.ClusterName;
        }

        public string Server { get; }
        public int SessionID { get; }
        public string UserName { get; }
        public string infoBase { get; }
        public string Cluster { get; }

        public bool Hibernate { get; set; }

    }

    [Serializable()]
    public class V8SessionCleanerException : Exception
    {

        public V8SessionCleanerException(string message)
            : base(message)
        {
        }

        public V8SessionCleanerException(string message, Exception innerException)
            : base(innerException == null ? message : message + Environment.NewLine + innerException.Message, innerException)
        {
        }
    }


}
