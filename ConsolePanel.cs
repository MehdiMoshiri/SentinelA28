using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace SentinelTester
{
    /// <summary>
    /// The part both windows share: command line, received text, log files and parsing.
    /// The window around it owns the connection settings and calls Attach.
    /// </summary>
    public partial class ConsolePanel : UserControl
    {
        // A line with no CR/LF is shown after this much silence (prompts, menus).
        private const int PartialLineTimeoutMs = 500;
        private const int MaxViewChars = 300000;

        private readonly List<byte> pending = new List<byte>();
        private DateTime pendingStart;
        private DateTime lastByteTime;
        private DateTime lastLineTime;
        private Connection connection;
        private StreamWriter logFile;

        /// <summary>Start of the log file name, for example "serial".</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LogPrefix { get; set; }

        /// <summary>Raised with true after Attach and false after the connection ends.</summary>
        public event Action<bool> ConnectionChanged;

        public bool IsConnected { get { return connection != null; } }

        public ConsolePanel()
        {
            InitializeComponent();
            LogPrefix = "log";
            // A fixed-width font keeps the columns aligned. Courier New is not on the Raspberry Pi.
            Font monospace = new Font(FontFamily.GenericMonospace, 8.5F);
            txtLines.Font = monospace;
            txtFields.Font = monospace;
        }

        // ---------- layout ----------

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            timer.Start();
            FitRows();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (IsHandleCreated) FitRows();
        }

        // Rows wrap their buttons on a narrow screen, so each row takes the height it needs.
        private void FitRows()
        {
            ScreenFit.FitRow(pnlCommand, ClientSize.Width);
            ScreenFit.FitRow(pnlBottom, ClientSize.Width);
        }

        // ---------- connection ----------

        public void Attach(ILink link, string description)
        {
            connection = new Connection(link);
            lastLineTime = DateTime.MinValue;
            Info("Connected: " + description);
            SetStatus("Connected: " + description);
            RaiseConnectionChanged(true);
        }

        public void Disconnect()
        {
            if (connection == null) return;
            ProcessEvents();
            if (connection == null) return;     // ProcessEvents already handled a link error
            connection.Close();
            connection = null;
            FlushPending();
            Info("Disconnected");
            SetStatus("Not connected");
            RaiseConnectionChanged(false);
        }

        /// <summary>Call when the window closes: ends the connection and closes the log file.</summary>
        public void Shutdown()
        {
            Disconnect();
            timer.Stop();
            if (logFile != null)
            {
                logFile.Dispose();
                logFile = null;
            }
        }

        private void RaiseConnectionChanged(bool connected)
        {
            Action<bool> handler = ConnectionChanged;
            if (handler != null) handler(connected);
        }

        // ---------- sending ----------

        public void SendLine(string command)
        {
            if (connection == null)
            {
                SetStatus("Connect first.");
                return;
            }
            try
            {
                connection.Send(Protocol.Bytes.GetBytes(command + "\r\n"));
                Info("TX  " + command + "<CR><LF>");
            }
            catch (Exception ex)
            {
                Info("Send failed: " + ex.Message);
            }
        }

        private void SendTypedCommand()
        {
            string command = cmbCommand.Text;
            if (command.Contains("=") &&
                !Confirm("This command contains '=', so it CHANGES a setting on the device. Send it?"))
                return;
            if (command.IndexOf("TStart", StringComparison.OrdinalIgnoreCase) >= 0 ||
                command.IndexOf("TAutoCal", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (!Confirm("This runs a real cycle (air and fixture may move). Send it?")) return;
            }
            SendLine(command);
        }

        private bool Confirm(string question)
        {
            return MessageBox.Show(this, question, "Confirm", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        // ---------- receiving ----------

        private void ProcessEvents()
        {
            if (connection == null) return;

            LinkEvent item;
            while (connection != null && connection.Events.TryDequeue(out item))
            {
                if (item.Error != null)
                {
                    FlushPending();
                    connection.Close();
                    connection = null;
                    Info("Link lost: " + item.Error);
                    SetStatus("Link lost");
                    RaiseConnectionChanged(false);
                    return;
                }
                WriteLog(string.Format("{0:HH:mm:ss.fff}  RAW {1}", item.Time, Protocol.Hex(item.Data)));
                foreach (byte b in item.Data)
                {
                    if (pending.Count == 0) pendingStart = item.Time;
                    pending.Add(b);
                    if (b == (byte)'\n' || pending.Count >= 8192) FlushPending();
                }
                lastByteTime = item.Time;
            }

            if (pending.Count > 0 && (DateTime.Now - lastByteTime).TotalMilliseconds > PartialLineTimeoutMs)
                FlushPending();
        }

        private void FlushPending()
        {
            if (pending.Count == 0) return;
            byte[] data = pending.ToArray();
            pending.Clear();

            string line = Protocol.Bytes.GetString(data);
            string gap = lastLineTime == DateTime.MinValue
                ? "first"
                : "+" + (pendingStart - lastLineTime).TotalSeconds.ToString("0.000") + "s";
            lastLineTime = pendingStart;

            string stamp = string.Format("{0:HH:mm:ss.fff} ({1})", pendingStart, gap);
            string text = stamp + "  RX  " + Protocol.Escape(line);
            if (!line.EndsWith("\n")) text += "   [no CR/LF]";
            WriteLog(text);
            Append(txtLines, text);
            if (chkHex.Checked) Append(txtLines, "      HEX " + Protocol.Hex(data));

            string fields = Protocol.Describe(line);
            if (fields.Length > 0) Append(txtFields, stamp + Environment.NewLine + fields);
        }

        // ---------- log ----------

        /// <summary>A note of our own (not from the device).</summary>
        public void Info(string message)
        {
            string text = string.Format("{0:HH:mm:ss.fff}  {1}", DateTime.Now, message);
            WriteLog(text);
            Append(txtLines, text);
        }

        public void SetStatus(string text) { lblStatus.Text = text; }

        private static string LogDirectory
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs"); }
        }

        private void WriteLog(string text)
        {
            try
            {
                if (logFile == null)
                {
                    Directory.CreateDirectory(LogDirectory);
                    string name = string.Format("{0}_{1:yyyyMMdd_HHmmss}.log", LogPrefix, DateTime.Now);
                    logFile = new StreamWriter(Path.Combine(LogDirectory, name), true, Encoding.UTF8) { AutoFlush = true };
                }
                logFile.WriteLine(text);
            }
            catch (IOException ex)
            {
                SetStatus("Cannot write log: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                SetStatus("Cannot write log: " + ex.Message);
            }
        }

        private static void Append(TextBox box, string text)
        {
            if (box.TextLength > MaxViewChars) box.Text = box.Text.Substring(box.TextLength / 2);
            box.AppendText(text + Environment.NewLine);
        }

        // ---------- events ----------

        private void timer_Tick(object sender, EventArgs e) { ProcessEvents(); }

        private void btnSend_Click(object sender, EventArgs e) { SendTypedCommand(); }

        private void cmbCommand_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            SendTypedCommand();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (Confirm("This starts a REAL test cycle. The fixture may move.\nIs the machine safe to run?"))
                SendLine(@"M\S1TStart");
        }

        private void btnStop_Click(object sender, EventArgs e) { SendLine(@"M\S1TStop"); }

        private void btnMark_Click(object sender, EventArgs e)
        {
            Info("---- MARK (press this when you touch a key on the device) ----");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtLines.Clear();
            txtFields.Clear();
        }

        private void btnLogs_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(LogDirectory);
                Process.Start(LogDirectory);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, LogDirectory + "\n\n" + ex.Message, "Log folder");
            }
        }
    }
}
