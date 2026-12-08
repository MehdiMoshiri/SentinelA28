namespace SentinelTester
{
    partial class ConsolePanel
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabs = new System.Windows.Forms.TabControl();
            this.pageLines = new System.Windows.Forms.TabPage();
            this.txtLines = new System.Windows.Forms.TextBox();
            this.pageFields = new System.Windows.Forms.TabPage();
            this.txtFields = new System.Windows.Forms.TextBox();
            this.pnlBottom = new System.Windows.Forms.FlowLayoutPanel();
            this.btnMark = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnLogs = new System.Windows.Forms.Button();
            this.chkHex = new System.Windows.Forms.CheckBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlCommand = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCommand = new System.Windows.Forms.Label();
            this.cmbCommand = new System.Windows.Forms.ComboBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.tabs.SuspendLayout();
            this.pageLines.SuspendLayout();
            this.pageFields.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlCommand.SuspendLayout();
            this.SuspendLayout();
            //
            // tabs
            //
            this.tabs.Controls.Add(this.pageLines);
            this.tabs.Controls.Add(this.pageFields);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Location = new System.Drawing.Point(0, 30);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(760, 306);
            this.tabs.TabIndex = 0;
            //
            // pageLines
            //
            this.pageLines.Controls.Add(this.txtLines);
            this.pageLines.Location = new System.Drawing.Point(4, 22);
            this.pageLines.Name = "pageLines";
            this.pageLines.Size = new System.Drawing.Size(752, 280);
            this.pageLines.TabIndex = 0;
            this.pageLines.Text = "Received lines (exact)";
            //
            // txtLines
            //
            this.txtLines.BackColor = System.Drawing.Color.White;
            this.txtLines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLines.Location = new System.Drawing.Point(0, 0);
            this.txtLines.MaxLength = 0;
            this.txtLines.Multiline = true;
            this.txtLines.Name = "txtLines";
            this.txtLines.ReadOnly = true;
            this.txtLines.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtLines.Size = new System.Drawing.Size(752, 280);
            this.txtLines.TabIndex = 0;
            this.txtLines.WordWrap = false;
            //
            // pageFields
            //
            this.pageFields.Controls.Add(this.txtFields);
            this.pageFields.Location = new System.Drawing.Point(4, 22);
            this.pageFields.Name = "pageFields";
            this.pageFields.Size = new System.Drawing.Size(752, 280);
            this.pageFields.TabIndex = 1;
            this.pageFields.Text = "Fields (parsed)";
            //
            // txtFields
            //
            this.txtFields.BackColor = System.Drawing.Color.White;
            this.txtFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFields.Location = new System.Drawing.Point(0, 0);
            this.txtFields.MaxLength = 0;
            this.txtFields.Multiline = true;
            this.txtFields.Name = "txtFields";
            this.txtFields.ReadOnly = true;
            this.txtFields.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtFields.Size = new System.Drawing.Size(752, 280);
            this.txtFields.TabIndex = 0;
            this.txtFields.WordWrap = false;
            //
            // pnlBottom
            //
            this.pnlBottom.Controls.Add(this.btnMark);
            this.pnlBottom.Controls.Add(this.btnClear);
            this.pnlBottom.Controls.Add(this.btnLogs);
            this.pnlBottom.Controls.Add(this.chkHex);
            this.pnlBottom.Controls.Add(this.lblStatus);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 336);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.pnlBottom.Size = new System.Drawing.Size(760, 30);
            this.pnlBottom.TabIndex = 2;
            //
            // btnMark
            //
            this.btnMark.AutoSize = true;
            this.btnMark.Location = new System.Drawing.Point(4, 2);
            this.btnMark.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnMark.Name = "btnMark";
            this.btnMark.Size = new System.Drawing.Size(75, 23);
            this.btnMark.TabIndex = 0;
            this.btnMark.Text = "Add mark";
            this.btnMark.Click += new System.EventHandler(this.btnMark_Click);
            //
            // btnClear
            //
            this.btnClear.AutoSize = true;
            this.btnClear.Location = new System.Drawing.Point(83, 2);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnLogs
            //
            this.btnLogs.AutoSize = true;
            this.btnLogs.Location = new System.Drawing.Point(162, 2);
            this.btnLogs.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnLogs.Name = "btnLogs";
            this.btnLogs.Size = new System.Drawing.Size(75, 23);
            this.btnLogs.TabIndex = 2;
            this.btnLogs.Text = "Logs";
            this.btnLogs.Click += new System.EventHandler(this.btnLogs_Click);
            //
            // chkHex
            //
            this.chkHex.AutoSize = true;
            this.chkHex.Location = new System.Drawing.Point(247, 6);
            this.chkHex.Margin = new System.Windows.Forms.Padding(6, 5, 6, 0);
            this.chkHex.Name = "chkHex";
            this.chkHex.Size = new System.Drawing.Size(48, 17);
            this.chkHex.TabIndex = 3;
            this.chkHex.Text = "HEX";
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(307, 7);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(6, 6, 0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(72, 13);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Not connected";
            //
            // pnlCommand
            //
            this.pnlCommand.Controls.Add(this.lblCommand);
            this.pnlCommand.Controls.Add(this.cmbCommand);
            this.pnlCommand.Controls.Add(this.btnSend);
            this.pnlCommand.Controls.Add(this.btnStart);
            this.pnlCommand.Controls.Add(this.btnStop);
            this.pnlCommand.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCommand.Location = new System.Drawing.Point(0, 0);
            this.pnlCommand.Name = "pnlCommand";
            this.pnlCommand.Padding = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.pnlCommand.Size = new System.Drawing.Size(760, 30);
            this.pnlCommand.TabIndex = 1;
            //
            // lblCommand
            //
            this.lblCommand.AutoSize = true;
            this.lblCommand.Location = new System.Drawing.Point(6, 7);
            this.lblCommand.Margin = new System.Windows.Forms.Padding(4, 6, 0, 0);
            this.lblCommand.Name = "lblCommand";
            this.lblCommand.Size = new System.Drawing.Size(57, 13);
            this.lblCommand.TabIndex = 0;
            this.lblCommand.Text = "Command:";
            //
            // cmbCommand
            //
            this.cmbCommand.FormattingEnabled = true;
            this.cmbCommand.Items.AddRange(new object[] {
            "TABLE HEADER",
            "TABLE RESULT",
            "TABLE EVALUATION",
            "TABLE VARIABLE",
            "TABLE SEGMENT",
            "M\\S1TCAP",
            "P1\\R\\Fill"});
            this.cmbCommand.Location = new System.Drawing.Point(69, 4);
            this.cmbCommand.Margin = new System.Windows.Forms.Padding(2, 3, 2, 0);
            this.cmbCommand.Name = "cmbCommand";
            this.cmbCommand.Size = new System.Drawing.Size(230, 21);
            this.cmbCommand.TabIndex = 1;
            this.cmbCommand.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbCommand_KeyDown);
            //
            // btnSend
            //
            this.btnSend.AutoSize = true;
            this.btnSend.Location = new System.Drawing.Point(303, 2);
            this.btnSend.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(75, 23);
            this.btnSend.TabIndex = 2;
            this.btnSend.Text = "Send";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            //
            // btnStart
            //
            this.btnStart.AutoSize = true;
            this.btnStart.Location = new System.Drawing.Point(382, 2);
            this.btnStart.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 3;
            this.btnStart.Text = "START test";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            //
            // btnStop
            //
            this.btnStop.AutoSize = true;
            this.btnStop.Location = new System.Drawing.Point(461, 2);
            this.btnStop.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 23);
            this.btnStop.TabIndex = 4;
            this.btnStop.Text = "STOP test";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            //
            // timer
            //
            this.timer.Interval = 100;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            //
            // ConsolePanel
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.pnlCommand);
            this.Name = "ConsolePanel";
            this.Size = new System.Drawing.Size(760, 366);
            this.tabs.ResumeLayout(false);
            this.pageLines.ResumeLayout(false);
            this.pageLines.PerformLayout();
            this.pageFields.ResumeLayout(false);
            this.pageFields.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.pnlCommand.ResumeLayout(false);
            this.pnlCommand.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage pageLines;
        private System.Windows.Forms.TextBox txtLines;
        private System.Windows.Forms.TabPage pageFields;
        private System.Windows.Forms.TextBox txtFields;
        private System.Windows.Forms.FlowLayoutPanel pnlBottom;
        private System.Windows.Forms.Button btnMark;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnLogs;
        private System.Windows.Forms.CheckBox chkHex;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel pnlCommand;
        private System.Windows.Forms.Label lblCommand;
        private System.Windows.Forms.ComboBox cmbCommand;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Timer timer;
    }
}
