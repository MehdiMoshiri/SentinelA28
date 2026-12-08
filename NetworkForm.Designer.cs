namespace SentinelTester
{
    partial class NetworkForm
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
            this.lblHost = new System.Windows.Forms.Label();
            this.txtHost = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.nudPort = new System.Windows.Forms.NumericUpDown();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnPing = new System.Windows.Forms.Button();
            this.btnTestPort = new System.Windows.Forms.Button();
            this.btnSelectInterface = new System.Windows.Forms.Button();
            this.consolePanel = new SentinelTester.ConsolePanel();
            this.pnlConnection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPort)).BeginInit();
            this.SuspendLayout();
            //
            // pnlConnection
            //
            this.pnlConnection.Controls.Add(this.lblHost);
            this.pnlConnection.Controls.Add(this.txtHost);
            this.pnlConnection.Controls.Add(this.lblPort);
            this.pnlConnection.Controls.Add(this.nudPort);
            this.pnlConnection.Controls.Add(this.btnConnect);
            this.pnlConnection.Controls.Add(this.btnPing);
            this.pnlConnection.Controls.Add(this.btnTestPort);
            this.pnlConnection.Controls.Add(this.btnSelectInterface);
            this.pnlConnection.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlConnection.Location = new System.Drawing.Point(0, 0);
            this.pnlConnection.Name = "pnlConnection";
            this.pnlConnection.Padding = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.pnlConnection.Size = new System.Drawing.Size(760, 30);
            this.pnlConnection.TabIndex = 1;
            //
            // lblHost
            //
            this.lblHost.AutoSize = true;
            this.lblHost.Location = new System.Drawing.Point(6, 7);
            this.lblHost.Margin = new System.Windows.Forms.Padding(4, 6, 0, 0);
            this.lblHost.Name = "lblHost";
            this.lblHost.Size = new System.Drawing.Size(55, 13);
            this.lblHost.TabIndex = 0;
            this.lblHost.Text = "Device IP:";
            //
            // txtHost
            //
            this.txtHost.Location = new System.Drawing.Point(64, 4);
            this.txtHost.Margin = new System.Windows.Forms.Padding(2, 3, 2, 0);
            this.txtHost.Name = "txtHost";
            this.txtHost.Size = new System.Drawing.Size(110, 20);
            this.txtHost.TabIndex = 1;
            this.txtHost.Text = "192.168.1.50";
            //
            // lblPort
            //
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(180, 7);
            this.lblPort.Margin = new System.Windows.Forms.Padding(4, 6, 0, 0);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(29, 13);
            this.lblPort.TabIndex = 2;
            this.lblPort.Text = "Port:";
            //
            // nudPort
            //
            this.nudPort.Location = new System.Drawing.Point(212, 4);
            this.nudPort.Margin = new System.Windows.Forms.Padding(2, 3, 2, 0);
            this.nudPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.nudPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPort.Name = "nudPort";
            this.nudPort.Size = new System.Drawing.Size(60, 20);
            this.nudPort.TabIndex = 3;
            this.nudPort.Value = new decimal(new int[] {
            23,
            0,
            0,
            0});
            //
            // btnConnect
            //
            this.btnConnect.AutoSize = true;
            this.btnConnect.Location = new System.Drawing.Point(276, 2);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(75, 23);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "Connect";
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            //
            // btnPing
            //
            this.btnPing.AutoSize = true;
            this.btnPing.Location = new System.Drawing.Point(355, 2);
            this.btnPing.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnPing.Name = "btnPing";
            this.btnPing.Size = new System.Drawing.Size(75, 23);
            this.btnPing.TabIndex = 5;
            this.btnPing.Text = "Ping";
            this.btnPing.Click += new System.EventHandler(this.btnPing_Click);
            //
            // btnTestPort
            //
            this.btnTestPort.AutoSize = true;
            this.btnTestPort.Location = new System.Drawing.Point(434, 2);
            this.btnTestPort.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnTestPort.Name = "btnTestPort";
            this.btnTestPort.Size = new System.Drawing.Size(75, 23);
            this.btnTestPort.TabIndex = 6;
            this.btnTestPort.Text = "Test port";
            this.btnTestPort.Click += new System.EventHandler(this.btnTestPort_Click);
            //
            // btnSelectInterface
            //
            this.btnSelectInterface.AutoSize = true;
            this.btnSelectInterface.Location = new System.Drawing.Point(513, 2);
            this.btnSelectInterface.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnSelectInterface.Name = "btnSelectInterface";
            this.btnSelectInterface.Size = new System.Drawing.Size(110, 23);
            this.btnSelectInterface.TabIndex = 7;
            this.btnSelectInterface.Text = "Select interface 1";
            this.btnSelectInterface.Click += new System.EventHandler(this.btnSelectInterface_Click);
            //
            // consolePanel
            //
            this.consolePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.consolePanel.Location = new System.Drawing.Point(0, 30);
            this.consolePanel.Name = "consolePanel";
            this.consolePanel.Size = new System.Drawing.Size(760, 370);
            this.consolePanel.TabIndex = 0;
            //
            // NetworkForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 400);
            this.Controls.Add(this.consolePanel);
            this.Controls.Add(this.pnlConnection);
            this.MinimumSize = new System.Drawing.Size(420, 280);
            this.Name = "NetworkForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sentinel A28 tester - Network (Telnet)";
            this.pnlConnection.ResumeLayout(false);
            this.pnlConnection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPort)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnlConnection;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.NumericUpDown nudPort;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnPing;
        private System.Windows.Forms.Button btnTestPort;
        private System.Windows.Forms.Button btnSelectInterface;
        private ConsolePanel consolePanel;
    }
}
