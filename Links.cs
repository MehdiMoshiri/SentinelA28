using System;
using System.Collections.Concurrent;
using System.IO;
using System.IO.Ports;
using System.Net.Sockets;
using System.Threading;

namespace SentinelTester
{
    /// <summary>A byte channel to the instrument.</summary>
    public interface ILink
    {
        /// <summary>Waits a short time for data. Returns 0 when nothing arrived; throws when the link is lost.</summary>
        int Read(byte[] buffer);
        void Write(byte[] data);
        void Close();
    }

    public sealed class SerialLink : ILink
    {
        private readonly SerialPort port;

        public SerialLink(string portName, int baud)
        {
            port = CreatePort(portName, baud);
            port.Open();
        }

        // The instrument is fixed at 8 data bits, no parity, 1 stop bit, no flow control.
        public static SerialPort CreatePort(string portName, int baud)
        {
            return new SerialPort(portName, baud, Parity.None, 8, StopBits.One)
            {
                Handshake = Handshake.None,
                DtrEnable = true,
                RtsEnable = true,
                ReadTimeout = 500,
                WriteTimeout = 2000
            };
        }

        // Polling on purpose: SerialPort.DataReceived does not work on Mono.
        public int Read(byte[] buffer)
        {
            int available = port.BytesToRead;
            if (available <= 0)
            {
                Thread.Sleep(20);
                return 0;
            }
            return port.Read(buffer, 0, Math.Min(available, buffer.Length));
        }

        public void Write(byte[] data) { port.Write(data, 0, data.Length); }

        public void Close() { port.Close(); }
    }

    public sealed class TelnetLink : ILink
    {
        private const byte IAC = 255, DONT = 254, DO = 253, WONT = 252, WILL = 251, SB = 250, SE = 240;

        private readonly TcpClient client;
        private readonly byte[] raw = new byte[4096];
        private int state;      // 0 data, 1 after IAC, 2 option byte, 3 sub-negotiation, 4 IAC inside sub-negotiation
        private byte verb;

        public TelnetLink(TcpClient connectedClient)
        {
            client = connectedClient;
            client.SendTimeout = 2000;
        }

        public int Read(byte[] buffer)
        {
            if (!client.Client.Poll(50000, SelectMode.SelectRead)) return 0;
            int received = client.Client.Receive(raw, 0, Math.Min(raw.Length, buffer.Length), SocketFlags.None);
            if (received == 0) throw new IOException("Connection closed by the device.");
            return StripNegotiation(received, buffer);
        }

        // Removes Telnet negotiation bytes and refuses every option the server offers.
        private int StripNegotiation(int count, byte[] output)
        {
            int length = 0;
            for (int i = 0; i < count; i++)
            {
                byte b = raw[i];
                switch (state)
                {
                    case 0:
                        if (b == IAC) state = 1; else output[length++] = b;
                        break;
                    case 1:
                        if (b == DO || b == DONT || b == WILL || b == WONT) { verb = b; state = 2; }
                        else if (b == SB) state = 3;
                        else { if (b == IAC) output[length++] = b; state = 0; }
                        break;
                    case 2:
                        if (verb == DO) Write(new[] { IAC, WONT, b });
                        else if (verb == WILL) Write(new[] { IAC, DONT, b });
                        state = 0;
                        break;
                    case 3:
                        if (b == IAC) state = 4;
                        break;
                    case 4:
                        state = b == SE ? 0 : 3;
                        break;
                }
            }
            return length;
        }

        public void Write(byte[] data) { client.GetStream().Write(data, 0, data.Length); }

        public void Close() { client.Close(); }
    }

    public sealed class LinkEvent
    {
        public DateTime Time;
        public byte[] Data;     // null when Error is set
        public string Error;
    }

    /// <summary>Reads a link on a background thread. The UI drains Events with a timer.</summary>
    public sealed class Connection
    {
        public readonly ConcurrentQueue<LinkEvent> Events = new ConcurrentQueue<LinkEvent>();

        private readonly ILink link;
        private readonly Thread reader;
        private volatile bool stopping;

        public Connection(ILink link)
        {
            this.link = link;
            reader = new Thread(ReadLoop) { IsBackground = true };
            reader.Start();
        }

        private void ReadLoop()
        {
            var buffer = new byte[4096];
            try
            {
                while (!stopping)
                {
                    int count = link.Read(buffer);
                    if (count <= 0) continue;
                    var data = new byte[count];
                    Array.Copy(buffer, data, count);
                    Events.Enqueue(new LinkEvent { Time = DateTime.Now, Data = data });
                }
            }
            catch (Exception ex)
            {
                if (!stopping) Events.Enqueue(new LinkEvent { Time = DateTime.Now, Error = ex.Message });
            }
        }

        public void Send(byte[] data) { link.Write(data); }

        public void Close()
        {
            stopping = true;
            reader.Join(1000);
            try { link.Close(); }
            catch (IOException) { }     // the adapter may already be unplugged
        }
    }
}
