namespace SentinelTester
{
    partial class SerialForm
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

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support - do not modify the contents of this method with the code editor.</summary>
        private void InitializeComponent()
        {
            this.pnlConnection = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPort = new System.Windows.Forms.Label();
            this.cmbPort = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblBaud = new System.Windows.Forms.Label();
            this.cmbBaud = new System.Windows.Forms.ComboBox();
            this.lblFormat = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnFindBaud = new System.Windows.Forms.Button();
            this.btnNetwork = new System.Windows.Forms.Button();
            this.consolePanel = new SentinelTester.ConsolePanel();
            this.pnlConnection.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlConnection
            //
            this.pnlConnection.Controls.Add(this.lblPort);
            this.pnlConnection.Controls.Add(this.cmbPort);
            this.pnlConnection.Controls.Add(this.btnRefresh);
            this.pnlConnection.Controls.Add(this.lblBaud);
            this.pnlConnection.Controls.Add(this.cmbBaud);
            this.pnlConnection.Controls.Add(this.lblFormat);
            this.pnlConnection.Controls.Add(this.btnConnect);
            this.pnlConnection.Controls.Add(this.btnFindBaud);
            this.pnlConnection.Controls.Add(this.btnNetwork);
            this.pnlConnection.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlConnection.Location = new System.Drawing.Point(0, 0);
            this.pnlConnection.Name = "pnlConnection";
            this.pnlConnection.Padding = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.pnlConnection.Size = new System.Drawing.Size(760, 30);
            this.pnlConnection.TabIndex = 1;
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(6, 7);
            this.lblPort.Margin = new System.Windows.Forms.Padding(4, 6, 0, 0);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(29, 13);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "Port:";
            //
            // cmbPort
            //
            this.cmbPort.FormattingEnabled = true;
            this.cmbPort.Location = new System.Drawing.Point(38, 4);
            this.cmbPort.Margin = new System.Windows.Forms.Padding(2, 3, 2, 0);
            this.cmbPort.Name = "cmbPort";
            this.cmbPort.Size = new System.Drawing.Size(120, 21);
            this.cmbPort.TabIndex = 1;
            //
            // btnRefresh
            //
            this.btnRefresh.AutoSize = true;
            this.btnRefresh.Location = new System.Drawing.Point(162, 2);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblBaud
            //
            this.lblBaud.AutoSize = true;
            this.lblBaud.Location = new System.Drawing.Point(243, 7);
            this.lblBaud.Margin = new System.Windows.Forms.Padding(4, 6, 0, 0);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Size = new System.Drawing.Size(35, 13);
            this.lblBaud.TabIndex = 3;
            this.lblBaud.Text = "Baud:";
            //
            // cmbBaud
            //
            this.cmbBaud.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaud.FormattingEnabled = true;
            this.cmbBaud.Location = new System.Drawing.Point(282, 4);
            this.cmbBaud.Margin = new System.Windows.Forms.Padding(2, 3, 2, 0);
            this.cmbBaud.Name = "cmbBaud";
            this.cmbBaud.Size = new System.Drawing.Size(70, 21);
            this.cmbBaud.TabIndex = 4;
            //
            // lblFormat
            //
            this.lblFormat.AutoSize = true;
            this.lblFormat.Location = new System.Drawing.Point(358, 7);
            this.lblFormat.Margin = new System.Windows.Forms.Padding(4, 6, 0, 0);
            this.lblFormat.Name = "lblFormat";
            this.lblFormat.Size = new System.Drawing.Size(24, 13);
            this.lblFormat.TabIndex = 5;
            this.lblFormat.Text = "8N1";
            //
            // btnConnect
            //
            this.btnConnect.AutoSize = true;
            this.btnConnect.Location = new System.Drawing.Point(386, 2);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(75, 23);
            this.btnConnect.TabIndex = 6;
            this.btnConnect.Text = "Connect";
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            //
            // btnFindBaud
            //
            this.btnFindBaud.AutoSize = true;
            this.btnFindBaud.Location = new System.Drawing.Point(465, 2);
            this.btnFindBaud.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnFindBaud.Name = "btnFindBaud";
            this.btnFindBaud.Size = new System.Drawing.Size(75, 23);
            this.btnFindBaud.TabIndex = 7;
            this.btnFindBaud.Text = "Find baud";
            this.btnFindBaud.Click += new System.EventHandler(this.btnFindBaud_Click);
            //
            // btnNetwork
            //
            this.btnNetwork.AutoSize = true;
            this.btnNetwork.Location = new System.Drawing.Point(544, 2);
            this.btnNetwork.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnNetwork.Name = "btnNetwork";
            this.btnNetwork.Size = new System.Drawing.Size(98, 23);
            this.btnNetwork.TabIndex = 8;
            this.btnNetwork.Text = "Network window";
            this.btnNetwork.Click += new System.EventHandler(this.btnNetwork_Click);
            //
            // consolePanel
            //
            this.consolePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.consolePanel.Location = new System.Drawing.Point(0, 30);
            this.consolePanel.Name = "consolePanel";
            this.consolePanel.Size = new System.Drawing.Size(760, 370);
            this.consolePanel.TabIndex = 0;
            //
            // SerialForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 400);
            this.Controls.Add(this.consolePanel);
            this.Controls.Add(this.pnlConnection);
            this.MinimumSize = new System.Drawing.Size(420, 280);
            this.Name = "SerialForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sentinel A28 tester - Serial (RS-232)";
            this.pnlConnection.ResumeLayout(false);
            this.pnlConnection.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnlConnection;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.ComboBox cmbPort;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.ComboBox cmbBaud;
        private System.Windows.Forms.Label lblFormat;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnFindBaud;
        private System.Windows.Forms.Button btnNetwork;
        private ConsolePanel consolePanel;
    }
}
