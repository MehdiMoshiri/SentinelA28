using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SentinelTester
{
    public partial class SerialForm : Form
    {
        private static readonly int[] BaudRates = { 9600, 19200, 38400, 57600, 115200 };

        private NetworkForm networkForm;
        private bool searching;

        public SerialForm()
        {
            Font = new Font(Font.FontFamily, 8.25F);
            InitializeComponent();

            consolePanel.LogPrefix = "serial";
            consolePanel.ConnectionChanged += connected => btnConnect.Text = connected ? "Disconnect" : "Connect";
            foreach (int baud in BaudRates) cmbBaud.Items.Add(baud);
            cmbBaud.SelectedIndex = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RefreshPorts();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ScreenFit.Clamp(this);
            ScreenFit.FitRow(pnlConnection, ClientSize.Width);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (IsHandleCreated) ScreenFit.FitRow(pnlConnection, ClientSize.Width);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Close the second window first so its log is flushed.
            if (networkForm != null && !networkForm.IsDisposed) networkForm.Close();
            base.OnFormClosing(e);
            if (!e.Cancel) consolePanel.Shutdown();
        }

        private void RefreshPorts()
        {
            string current = cmbPort.Text;
            var names = new List<string>(SerialPort.GetPortNames());

            // Mono does not always list the Raspberry Pi ports.
            if (Environment.OSVersion.Platform == PlatformID.Unix)
            {
                foreach (string pattern in new[] { "ttyUSB*", "ttyACM*", "ttyAMA*", "serial*" })
                    foreach (string path in Directory.GetFiles("/dev", pattern))
                        if (!names.Contains(path)) names.Add(path);
            }

            names.Sort(StringComparer.OrdinalIgnoreCase);
            cmbPort.Items.Clear();
            cmbPort.Items.AddRange(names.ToArray());
            if (current.Length > 0) cmbPort.Text = current;
            else if (cmbPort.Items.Count > 0) cmbPort.SelectedIndex = 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e) { RefreshPorts(); }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (searching) return;
            if (consolePanel.IsConnected)
            {
                consolePanel.Disconnect();
                return;
            }
            string port = cmbPort.Text.Trim();
            if (port.Length == 0)
            {
                consolePanel.SetStatus("Choose a port.");
                return;
            }
            try
            {
                int baud = (int)cmbBaud.SelectedItem;
                consolePanel.Attach(new SerialLink(port, baud), port + " @ " + baud);
            }
            catch (Exception ex)
            {
                consolePanel.Info("Cannot open " + port + ": " + ex.Message);
            }
        }

        private async void btnFindBaud_Click(object sender, EventArgs e)
        {
            await FindBaudAsync();
        }

        // Sends the harmless "TABLE HEADER" query at every baud rate until the reply is readable.
        private async Task FindBaudAsync()
        {
            string port = cmbPort.Text.Trim();
            if (searching || port.Length == 0) return;
            consolePanel.Disconnect();
            searching = true;
            btnFindBaud.Enabled = false;
            btnConnect.Enabled = false;
            try
            {
                foreach (int baud in BaudRates)
                {
                    consolePanel.SetStatus("Trying " + baud + " ...");
                    string reply = await Task.Run(() => Probe(port, baud));
                    if (IsDisposed) return;
                    bool ok = reply.IndexOf("Streaming", StringComparison.OrdinalIgnoreCase) >= 0
                           || reply.IndexOf("Result", StringComparison.OrdinalIgnoreCase) >= 0;
                    string sample = reply.Length > 80 ? reply.Substring(0, 80) + "..." : reply;
                    consolePanel.Info(string.Format("Baud {0}: {1} bytes {2}", baud, reply.Length, Protocol.Escape(sample)));
                    if (ok)
                    {
                        cmbBaud.SelectedItem = baud;
                        consolePanel.SetStatus("Device answers at " + baud + ". Press Connect.");
                        return;
                    }
                }
                consolePanel.SetStatus("No readable answer. Check cable (null modem) and that Interface = 2-way.");
            }
            catch (Exception ex)
            {
                consolePanel.Info("Find baud failed: " + ex.Message);
                consolePanel.SetStatus("Find baud failed");
            }
            finally
            {
                searching = false;
                if (!IsDisposed)
                {
                    btnFindBaud.Enabled = true;
                    btnConnect.Enabled = true;
                }
            }
        }

        private static string Probe(string portName, int baud)
        {
            using (SerialPort port = SerialLink.CreatePort(portName, baud))
            {
                port.Open();
                port.DiscardInBuffer();
                port.Write("TABLE HEADER\r\n");

                var reply = new StringBuilder();
                var buffer = new byte[1024];
                DateTime end = DateTime.Now.AddMilliseconds(1500);
                while (DateTime.Now < end)
                {
                    int available = port.BytesToRead;
                    if (available > 0)
                    {
                        int count = port.Read(buffer, 0, Math.Min(available, buffer.Length));
                        reply.Append(Protocol.Bytes.GetString(buffer, 0, count));
                    }
                    else Thread.Sleep(20);
                }
                return reply.ToString();
            }
        }

        private void btnNetwork_Click(object sender, EventArgs e)
        {
            if (networkForm == null || networkForm.IsDisposed)
            {
                networkForm = new NetworkForm();
                networkForm.Show();
            }
            else networkForm.Activate();
        }
    }
}
