using System;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SentinelTester
{
    public partial class NetworkForm : Form
    {
        private const int ConnectTimeoutMs = 3000;

        private bool connecting;

        public NetworkForm()
        {
            Font = new Font(Font.FontFamily, 8.25F);
            InitializeComponent();

            consolePanel.LogPrefix = "network";
            consolePanel.ConnectionChanged += connected => btnConnect.Text = connected ? "Disconnect" : "Connect";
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
            base.OnFormClosing(e);
            if (!e.Cancel) consolePanel.Shutdown();
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            await ToggleConnectionAsync();
        }

        private async Task ToggleConnectionAsync()
        {
            if (connecting) return;
            if (consolePanel.IsConnected)
            {
                consolePanel.Disconnect();
                return;
            }
            string host = txtHost.Text.Trim();
            int port = (int)nudPort.Value;
            connecting = true;
            btnConnect.Enabled = false;
            consolePanel.SetStatus("Connecting...");
            try
            {
                TcpClient client = await OpenAsync(host, port);
                if (IsDisposed) client.Close();
                else consolePanel.Attach(new TelnetLink(client), host + ":" + port);
            }
            catch (Exception ex)
            {
                consolePanel.Info("Cannot connect to " + host + ":" + port + ": " + ex.Message);
                consolePanel.SetStatus("Not connected");
            }
            finally
            {
                connecting = false;
                if (!IsDisposed) btnConnect.Enabled = true;
            }
        }

        private static async Task<TcpClient> OpenAsync(string host, int port)
        {
            var client = new TcpClient();
            try
            {
                Task connect = client.ConnectAsync(host, port);
                if (await Task.WhenAny(connect, Task.Delay(ConnectTimeoutMs)) != connect)
                    throw new TimeoutException("No answer within " + ConnectTimeoutMs / 1000 + " seconds.");
                await connect;
                return client;
            }
            catch
            {
                client.Close();
                throw;
            }
        }

        private async void btnPing_Click(object sender, EventArgs e)
        {
            string host = txtHost.Text.Trim();
            try
            {
                using (var ping = new Ping())
                {
                    PingReply reply = await ping.SendPingAsync(host, 2000);
                    consolePanel.Info("Ping " + host + ": " + reply.Status +
                         (reply.Status == IPStatus.Success ? " (" + reply.RoundtripTime + " ms)" : ""));
                }
            }
            catch (Exception ex)
            {
                consolePanel.Info("Ping failed: " + (ex.InnerException ?? ex).Message);
            }
        }

        private async void btnTestPort_Click(object sender, EventArgs e)
        {
            if (consolePanel.IsConnected)
            {
                consolePanel.Info("Already connected, so the port is open.");
                return;
            }
            string host = txtHost.Text.Trim();
            int port = (int)nudPort.Value;
            try
            {
                using (await OpenAsync(host, port))
                    consolePanel.Info("Port " + port + " on " + host + " is OPEN.");
            }
            catch (Exception ex)
            {
                consolePanel.Info("Port " + port + " on " + host + " is not reachable: " + ex.Message);
            }
        }

        // The device first asks which of its 4 interfaces to use.
        private void btnSelectInterface_Click(object sender, EventArgs e)
        {
            consolePanel.SendLine("1");
        }
    }
}
