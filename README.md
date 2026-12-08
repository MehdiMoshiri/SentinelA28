# SentinelTester

**English** | [فارسی](README.fa.md)

A small Windows Forms tool for finding out **what a CTS Sentinel A28 leak tester sends over RS-232 or Ethernet (Telnet), and when**. It shows every received line exactly as it arrived (with `<TAB>`, `<CR>`, `<LF>` made visible), splits the Sentinel message header into fields, lets you send commands, and writes everything, including raw hex, to a log file.

> **Unofficial.** This project is not affiliated with, endorsed by, or supported by Cincinnati Test Systems (CTS). "Sentinel" is a trademark of its owner. The protocol notes come from the public Sentinel I28 manual and from experiments on a real A28. **Use at your own risk**: some commands start a real test cycle or change device settings (see [Safety](#safety)).

## Features

- Two windows: **Serial (RS-232)** and **Network (Telnet)**. Both share the same console panel.
- **Received lines** tab: exact text with visible control characters, the time of arrival and the gap to the previous line.
- **Fields** tab: parses the `XXYYZZZ<TAB>T<TAB>data` header (CRC, sequence, length, type) and numbers the data fields. Guesses are marked with `?`.
- Command box with presets (`TABLE HEADER/RESULT/EVALUATION/VARIABLE/SEGMENT`, `M\S1TCAP`, `P1\R\Fill`), plus **START test** / **STOP test** buttons.
- **Add mark** button: writes a marker into the log, so you can tell which action produced which data.
- Raw bytes (`RAW` hex) and every line are saved to `logs\` next to the exe.
- **Find baud**: tries 9600 to 115200 and looks for a reply.
- Network: ping, port test, async connect with timeout, Telnet option negotiation (IAC) handled, interface selection (`1`).
- Small default window (about 776x439), wraps its buttons on narrow screens, so it fits a 800x480 Raspberry Pi display.
- Forms and the shared panel are normal Visual Studio Designer files.
- No third-party packages. .NET Framework 4.8, Mono compatible.

## Requirements

- Windows with .NET Framework 4.8 (included in Windows 10/11), **or** Linux/Raspberry Pi with Mono and a graphical session.
- To build: Visual Studio 2019/2022 (or Build Tools) with the ".NET desktop development" workload.
- A CTS Sentinel A28 (or a similar Sentinel I28/C28 family instrument) and an RS-232 or Ethernet connection.

## Build

Open `SentinelTester.sln` in Visual Studio and build. The output is `bin\Release\SentinelTester.exe`.

Or from a developer command prompt:

```powershell
msbuild SentinelTester.sln -p:Configuration=Release
```

To edit the forms visually, double-click `SerialForm.cs`, `NetworkForm.cs` or `ConsolePanel.cs`. Do not edit the `*.Designer.cs` files by hand.

## Device settings

For the device to send test results by itself after each test, set (menu names follow the I28 manual and may differ slightly on the A28):

| Setting | Serial | Network |
|---|---|---|
| Menu | `Global Config > RS232 1` | `Global Config > Telnet 1` |
| Interface | `2-way` (not `Barcode`) | n/a |
| Results | `RS232 1 Results = On` | `TCP/IP 1 Results = On` |
| Test Field | `All Result Information` | same |

Serial parameters are fixed: 8 data bits, no parity, 1 stop bit, no flow control. Baud can be 9600, 19200, 38400, 57600 or 115200.

### Serial wiring

The device has a DB9 male connector: pin 2 = RX, pin 3 = TX, pin 5 = GND. To a PC you need a **null-modem** cable (crossed). A Raspberry Pi's GPIO UART is 3.3 V TTL, so use a **USB to RS-232 adapter** (or a MAX3232 module). Do not connect RS-232 directly to the GPIO pins.

## Usage

1. Start `SentinelTester.exe` (the Serial window opens).
2. Choose the COM port, press **Find baud** (or pick the baud yourself), then **Connect**.
3. Send `TABLE HEADER` from the command box. If you get lines back, two-way communication works.
4. Press **Add mark** before each action (start a test on the device, send a command, ...), then look at what arrives.
5. For Ethernet use **Network window**: enter the device IP (port 23), **Ping** / **Test port**, **Connect**. If the device shows a `TCP/IP INTERFACE SELECTION` menu, press **Select interface 1**.

## Safety

- **START test** runs a real cycle. Air is applied and fixtures may move. The program asks for confirmation.
- Any command containing `=` **writes a setting** on the device. The program asks for confirmation. Note the current value first.
- `M\S1TAutoCal` runs a calibration cycle. Do not send it casually.
- Writing settings over the serial line has not been verified on an A28. Read first, write only on a program you do not use.

## What we found out (A28, serial, 19200 8N1)

The message format, the result line and the commands below were observed on a real A28. Anything marked "the manual says" comes from the I28 manual and is not verified on the A28.

Message format. Lines end with CR LF. Lines starting with `*` have no header and must be ignored.

```
XXYYZZZ<TAB>T<TAB>data
  XX  = 8-bit CRC (hex)
  YY  = sequence 01..FF, +1 for each message
  ZZZ = data length (hex), counted after the first TAB, without CR LF
  T   = data type: V variable, L list, M message, Q result list,
        T/S/X streaming started/value/stopped, R result
```

Example result line, sent automatically about 1 to 1.5 s after a test when `Results = On`:

```
D59E030<TAB>R<TAB>C01 P30 08:40:49.240 12/07/26 0000004359 SL -
```

| Field | Example | Meaning |
|---|---|---|
| Channel | `C01` | channel |
| Program | `P30` | part program |
| Time / Date | `08:40:49.240` `12/07/26` | device clock, MM/DD/YY (the clock may be wrong, so timestamp on the PC) |
| Unique ID | `0000004359` | test counter |
| Evaluation | `SL` | code from `TABLE EVALUATION` (here SEVERE LEAK, no part connected) |
| Last | `-` | probably the SPC flag (`*` = SPC data). Not confirmed. |

With a real part and `Test Field = All Result Information`, the manual says the line continues with test type, a pass/fail letter and values such as `LR 0.123456 sccm`. This has not been captured yet.

Commands that worked:

| Command | Reply |
|---|---|
| `TABLE HEADER` / `RESULT` / `EVALUATION` / `VARIABLE` / `SEGMENT` | lists of codes (8, 11, 137, 589 and 126 entries) |
| `M\S1TStart` | `M01: Start Test-S01P30` |
| `M\S1TStop` | `* Station Stopped` (then the `*` menu box) |
| `M\S1TCAP` | `V01: MS1TCAP=30` |
| `P1\R\Fill` | `V<TAB>P1\R\FILL=5.00<TAB>sec<TAB>f` |

Pass/fail limits are stored in the part program on the device. The PC does not need to send them; it only reads the evaluation code.

## Not verified yet

- Ethernet/Telnet against a real device.
- Running on Mono / Raspberry Pi.
- The full result line with measured values.
- Starting a test with the device's own Start key (instead of `M\S1TStart`).
- Pressure streaming (`T`, `S`, `X` lines).
- Writing or copying part programs over serial.

## Project layout

| File | Purpose |
|---|---|
| `Program.cs` | entry point, opens the Serial window |
| `Links.cs` | `SerialLink`, `TelnetLink`, `Connection` (reader thread and queue) |
| `Protocol.cs` | header parsing, escaping of control characters |
| `ConsolePanel.cs` | shared UI: command box, tabs, logging |
| `SerialForm.cs`, `NetworkForm.cs` | connection rows |
| `ScreenFit.cs` | keeps windows inside small screens |

Design notes: Mono's `SerialPort.DataReceived` is unreliable, so the serial link polls `BytesToRead`. Linux ports (`/dev/ttyUSB*`, `ttyACM*`, `ttyAMA*`, `serial*`) are added manually to the port list.

## Raspberry Pi (not tested yet)

```bash
sudo apt install mono-complete
sudo usermod -aG dialout $USER    # serial access; log out and in again
mono SentinelTester.exe
```

Copy the `.exe` built on Windows. A graphical session is required.

## Contributing

Issues and pull requests are welcome, especially log files and result lines from real A28 / I28 / C28 devices. Remove anything you do not want to publish (IP addresses, serial numbers, barcodes) before sharing logs.

## License

[MIT](LICENSE)
