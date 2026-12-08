using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SentinelTester
{
    /// <summary>
    /// Text helpers for the Sentinel output. The layout comes from the CTS Sentinel I28 manual,
    /// chapter 24. It is not confirmed for the A28, so the field names are only guesses.
    /// </summary>
    public static class Protocol
    {
        // One byte = one char, so nothing the device sends is lost.
        public static readonly Encoding Bytes = Encoding.GetEncoding(28591);

        // Header: CRC (2 hex) + sequence (2 hex) + length (3 hex), then the data type code.
        private static readonly Regex Header = new Regex(
            @"^([0-9A-Fa-f]{2})([0-9A-Fa-f]{2})([0-9A-Fa-f]{3})[ \t]+([VLMQTSXR])[ \t]?(.*)$",
            RegexOptions.Singleline);

        private static readonly Dictionary<string, string> TypeNames = new Dictionary<string, string>
        {
            { "V", "Variable edit" }, { "L", "List" }, { "M", "Message" }, { "Q", "Result list" },
            { "T", "Streaming started" }, { "S", "Streaming value" }, { "X", "Streaming stopped" },
            { "R", "Result" }
        };

        /// <summary>Shows control characters as visible tags.</summary>
        public static string Escape(string text)
        {
            var sb = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                if (c == '\t') sb.Append("<TAB>");
                else if (c == '\r') sb.Append("<CR>");
                else if (c == '\n') sb.Append("<LF>");
                else if (c < ' ' || c > '~') sb.AppendFormat("<{0:X2}>", (int)c);
                else sb.Append(c);
            }
            return sb.ToString();
        }

        public static string Hex(byte[] data)
        {
            return BitConverter.ToString(data).Replace('-', ' ');
        }

        /// <summary>Breaks one received line into header and numbered fields.</summary>
        public static string Describe(string line)
        {
            line = line.TrimEnd('\r', '\n');
            if (line.Length == 0) return "";
            if (line[0] == '*') return "  notice (no header): " + Escape(line) + Environment.NewLine;

            var sb = new StringBuilder();
            string payload = line;
            string type = "";
            Match m = Header.Match(line);
            if (m.Success)
            {
                type = m.Groups[4].Value;
                payload = m.Groups[5].Value;
                sb.AppendFormat("  header: CRC={0} SEQ={1} LEN={2} TYPE={3} ({4})",
                    m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value, type, TypeNames[type]);
                sb.AppendLine();
            }
            else
            {
                sb.AppendLine("  header: not recognised");
            }

            // Streaming lines are comma delimited, results are TAB delimited.
            bool streaming = type == "S" || type == "T" || type == "X";
            string[] fields = payload.TrimEnd('\t').Split(streaming ? new[] { ',', '\t' } : new[] { '\t' });
            for (int i = 0; i < fields.Length; i++)
            {
                string value = fields[i].Trim();
                sb.AppendFormat("  [{0,2}] {1,-28} {2}", i + 1, value.Length == 0 ? "(empty)" : Escape(value), Guess(value));
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private static string Guess(string value)
        {
            if (Regex.IsMatch(value, @"^C\d\d$")) return "? channel";
            if (Regex.IsMatch(value, @"^P\d\d$")) return "? program";
            if (Regex.IsMatch(value, @"^\d{1,2}:\d\d:\d\d(\.\d+)?$")) return "? time";
            if (Regex.IsMatch(value, @"^\d\d/\d\d/\d{2,4}$")) return "? date";
            if (Regex.IsMatch(value, @"^\d{10}$")) return "? unique test number";

            Match m = Regex.Match(value, @"^([A-Za-z][A-Za-z0-9]{0,5})\s+(-?\d*\.?\d+(?:[eE][+-]?\d+)?)\s+(\S+)$");
            if (m.Success)
                return string.Format("? test data: id={0} value={1} unit={2}",
                    m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value);
            return "";
        }
    }
}
