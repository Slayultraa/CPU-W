using System;
using System.Collections.Generic;
using System.Text;
using CpuW.Models;

namespace CpuW.Services
{
    public static class ReportExporter
    {
        public static string BuildPlainTextReport(
            string socTitle,
            IEnumerable<SpecRow> socRows,
            IEnumerable<SpecRow> deviceRows,
            IEnumerable<SpecRow> systemRows,
            IEnumerable<SpecRow> batteryRows,
            IEnumerable<SensorItem> sensors)
        {
            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("CPU-W Hardware Validation Report");
            sb.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("========================================");
            sb.AppendLine();

            sb.AppendLine("[SOC] " + (socTitle ?? "Unknown SoC"));
            AppendSection(sb, socRows);

            sb.AppendLine("[DEVICE]");
            AppendSection(sb, deviceRows);

            sb.AppendLine("[SYSTEM]");
            AppendSection(sb, systemRows);

            sb.AppendLine("[BATTERY]");
            AppendSection(sb, batteryRows);

            sb.AppendLine("[SENSORS]");
            if (sensors != null)
            {
                foreach (var s in sensors)
                {
                    sb.AppendLine(string.Format("  {0,-24} {1} ({2})", s.Name + ":", s.ReadingText, s.Status));
                }
            }
            sb.AppendLine();
            sb.AppendLine("CPU-W for Windows 10 Mobile (UWP)");
            return sb.ToString();
        }

        private static void AppendSection(StringBuilder sb, IEnumerable<SpecRow> rows)
        {
            if (rows == null) return;
            foreach (var r in rows)
            {
                string label = r.IsIndented ? "    " + r.Label : "  " + r.Label;
                sb.AppendLine(string.Format("{0,-24} {1}", label + ":", (r.Value ?? "").Replace("\n", " / ")));
            }
            sb.AppendLine();
        }
    }
}
