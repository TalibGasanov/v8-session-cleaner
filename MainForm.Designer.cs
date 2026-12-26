namespace V8SessionCleaner
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.toolStripMain = new System.Windows.Forms.ToolStrip();
            this.labelServerName = new System.Windows.Forms.ToolStripLabel();
            this.txtBoxServerName = new System.Windows.Forms.ToolStripTextBox();
            this.btnRefresh = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnDeleteSelected = new System.Windows.Forms.ToolStripButton();
            this.btnAboutBox = new System.Windows.Forms.ToolStripButton();
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.statusStripMain = new System.Windows.Forms.StatusStrip();
            this.labelTotal = new System.Windows.Forms.ToolStripStatusLabel();
            this.labelSleepedSessions = new System.Windows.Forms.ToolStripStatusLabel();
            this.labelKilledSessions = new System.Windows.Forms.ToolStripStatusLabel();
            this.dataGrid = new System.Windows.Forms.DataGridView();
            this.toolStripMain.SuspendLayout();
            this.groupBox.SuspendLayout();
            this.statusStripMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStripMain
            // 
            this.toolStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labelServerName,
            this.txtBoxServerName,
            this.btnRefresh,
            this.btnDelete,
            this.btnDeleteSelected,
            this.btnAboutBox});
            this.toolStripMain.Location = new System.Drawing.Point(0, 0);
            this.toolStripMain.Name = "toolStripMain";
            this.toolStripMain.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.toolStripMain.Size = new System.Drawing.Size(1000, 25);
            this.toolStripMain.TabIndex = 0;
            this.toolStripMain.Text = "toolStrip1";
            // 
            // labelServerName
            // 
            this.labelServerName.Name = "labelServerName";
            this.labelServerName.Size = new System.Drawing.Size(59, 22);
            this.labelServerName.Text = "Cерверы:";
            // 
            // txtBoxServerName
            // 
            this.txtBoxServerName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBoxServerName.Name = "txtBoxServerName";
            this.txtBoxServerName.ReadOnly = true;
            this.txtBoxServerName.Size = new System.Drawing.Size(223, 25);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Image = global::V8SessionCleaner.Properties.Resources.i_Refresh;
            this.btnRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(123, 22);
            this.btnRefresh.Text = "Обновить список";
            this.btnRefresh.ToolTipText = "Обновить список сеансов";
            this.btnRefresh.Click += new System.EventHandler(this.btnPrintSessions_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Image = global::V8SessionCleaner.Properties.Resources.i_Delete;
            this.btnDelete.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(117, 22);
            this.btnDelete.Text = "Удалить спящие";
            this.btnDelete.Click += new System.EventHandler(this.btnClean_Click);
            //
            // btnDeleteSelected
            //
            this.btnDeleteSelected.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new System.Drawing.Size(133, 22);
            this.btnDeleteSelected.Text = "Удалить выделенные";
            this.btnDeleteSelected.Click += new System.EventHandler(this.btnDeleteSelected_Click);
            //
            // btnAboutBox
            // 
            this.btnAboutBox.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnAboutBox.Image = ((System.Drawing.Image)(resources.GetObject("btnAboutBox.Image")));
            this.btnAboutBox.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAboutBox.Name = "btnAboutBox";
            this.btnAboutBox.Size = new System.Drawing.Size(86, 22);
            this.btnAboutBox.Text = "О программе";
            this.btnAboutBox.Click += new System.EventHandler(this.btnAboutBox_Click_1);
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.statusStripMain);
            this.groupBox.Controls.Add(this.dataGrid);
            this.groupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox.Location = new System.Drawing.Point(0, 25);
            this.groupBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox.Name = "groupBox";
            this.groupBox.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox.Size = new System.Drawing.Size(1000, 543);
            this.groupBox.TabIndex = 2;
            this.groupBox.TabStop = false;
            this.groupBox.Text = "Список сеансов";
            // 
            // statusStripMain
            // 
            this.statusStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labelTotal,
            this.labelSleepedSessions,
            this.labelKilledSessions});
            this.statusStripMain.Location = new System.Drawing.Point(4, 516);
            this.statusStripMain.Name = "statusStripMain";
            this.statusStripMain.Padding = new System.Windows.Forms.Padding(2, 0, 21, 0);
            this.statusStripMain.Size = new System.Drawing.Size(992, 22);
            this.statusStripMain.TabIndex = 1;
            this.statusStripMain.Text = "statusStripMain";
            // 
            // labelTotal
            // 
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new System.Drawing.Size(41, 17);
            this.labelTotal.Text = "Всего:";
            // 
            // labelSleepedSessions
            // 
            this.labelSleepedSessions.Name = "labelSleepedSessions";
            this.labelSleepedSessions.Size = new System.Drawing.Size(54, 17);
            this.labelSleepedSessions.Text = "Спящих:";
            // 
            // labelKilledSessions
            // 
            this.labelKilledSessions.Name = "labelKilledSessions";
            this.labelKilledSessions.Size = new System.Drawing.Size(56, 17);
            this.labelKilledSessions.Text = "Удалено:";
            // 
            // dataGrid
            // 
            this.dataGrid.AllowUserToAddRows = false;
            this.dataGrid.AllowUserToDeleteRows = false;
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGrid.Location = new System.Drawing.Point(4, 24);
            this.dataGrid.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.MultiSelect = true;
            this.dataGrid.ReadOnly = true;
            this.dataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGrid.Size = new System.Drawing.Size(992, 514);
            this.dataGrid.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 568);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.toolStripMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Удаление зависших сеансов 1С";
            this.toolStripMain.ResumeLayout(false);
            this.toolStripMain.PerformLayout();
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.statusStripMain.ResumeLayout(false);
            this.statusStripMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStripMain;
        private System.Windows.Forms.ToolStripTextBox txtBoxServerName;
        private System.Windows.Forms.ToolStripButton btnRefresh;
        private System.Windows.Forms.GroupBox groupBox;
        //private System.Windows.Forms.DataGridViewTextBoxColumn infoBaseDataGridViewTextBoxColumn;
        //private System.Windows.Forms.DataGridViewTextBoxColumn sessionIDDataGridViewTextBoxColumn;
        //private System.Windows.Forms.DataGridViewTextBoxColumn userNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridView dataGrid;
        private System.Windows.Forms.ToolStripLabel labelServerName;
        private System.Windows.Forms.ToolStripButton btnDelete;
        private System.Windows.Forms.ToolStripButton btnDeleteSelected;
        private System.Windows.Forms.StatusStrip statusStripMain;
        private System.Windows.Forms.ToolStripStatusLabel labelTotal;
        private System.Windows.Forms.ToolStripStatusLabel labelKilledSessions;
        private System.Windows.Forms.ToolStripStatusLabel labelSleepedSessions;
        private System.Windows.Forms.ToolStripButton btnAboutBox;
    }
}

