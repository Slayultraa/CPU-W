using System;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;

namespace CpuW.Services
{
    /// <summary>
    /// Updates the Windows 10 Mobile Start screen Live Tile using native Adaptive Tile XML.
    /// Queues two notifications (front transparent icon face + back CPU/GPU specs face) with
    /// EnableNotificationQueue(true) so the tile flips smoothly on the Start screen while
    /// preserving the transparent background that reveals the phone's wallpaper.
    /// </summary>
    public static class LiveTileService
    {
        public static void UpdateLiveTile(string cpuName, string cpuSpeed, string gpuName, bool enabled)
        {
            try
            {
                var updater = TileUpdateManager.CreateTileUpdaterForApplication();
                if (!enabled)
                {
                    updater.Clear();
                    updater.EnableNotificationQueue(false);
                    return;
                }

                updater.EnableNotificationQueue(true);
                updater.Clear();

                string safeCpu = EscapeXml(ShortenCpuName(cpuName));
                string safeSpeed = EscapeXml(string.IsNullOrWhiteSpace(cpuSpeed) ? "" : cpuSpeed.Trim());
                string safeGpu = EscapeXml(ShortenGpuName(gpuName));

                // Tile 1: Transparent CPU-W microchip logo (shows phone Start wallpaper through it)
                string frontXml =
                    "<tile>" +
                    "  <visual branding=\"name\">" +
                    "    <binding template=\"TileMedium\">" +
                    "      <image src=\"ms-appx:///Assets/Square150x150Logo.png\" placement=\"background\" hint-overlay=\"0\" />" +
                    "    </binding>" +
                    "    <binding template=\"TileWide\">" +
                    "      <image src=\"ms-appx:///Assets/Wide310x150Logo.png\" placement=\"background\" hint-overlay=\"0\" />" +
                    "    </binding>" +
                    "    <binding template=\"TileLarge\">" +
                    "      <image src=\"ms-appx:///Assets/Square310x310Logo.png\" placement=\"background\" hint-overlay=\"0\" />" +
                    "    </binding>" +
                    "  </visual>" +
                    "</tile>";

                // Tile 2: Flipped specs face showing CPU name and GPU name
                string speedLineMedium = string.IsNullOrEmpty(safeSpeed)
                    ? ""
                    : "<text hint-style=\"captionSubtle\">" + safeSpeed + "</text>";

                string specsXml =
                    "<tile>" +
                    "  <visual branding=\"name\">" +
                    "    <binding template=\"TileMedium\" hint-textStacking=\"center\">" +
                    "      <text hint-style=\"captionSubtle\">CPU</text>" +
                    "      <text hint-style=\"caption\" hint-wrap=\"true\" hint-maxLines=\"2\">" + safeCpu + "</text>" +
                    "      <text hint-style=\"captionSubtle\" hint-wrap=\"true\" hint-maxLines=\"2\">GPU: " + safeGpu + "</text>" +
                    "    </binding>" +
                    "    <binding template=\"TileWide\" hint-textStacking=\"center\">" +
                    "      <group>" +
                    "        <subgroup hint-weight=\"32\">" +
                    "          <image src=\"ms-appx:///Assets/Square150x150Logo.png\" hint-removeMargin=\"true\" />" +
                    "        </subgroup>" +
                    "        <subgroup hint-weight=\"68\">" +
                    "          <text hint-style=\"captionSubtle\">CPU</text>" +
                    "          <text hint-style=\"body\" hint-wrap=\"true\" hint-maxLines=\"1\">" + safeCpu + "</text>" +
                    speedLineMedium +
                    "          <text hint-style=\"captionSubtle\">GPU</text>" +
                    "          <text hint-style=\"caption\" hint-wrap=\"true\" hint-maxLines=\"1\">" + safeGpu + "</text>" +
                    "        </subgroup>" +
                    "      </group>" +
                    "    </binding>" +
                    "    <binding template=\"TileLarge\" hint-textStacking=\"center\">" +
                    "      <text hint-style=\"subtitle\" hint-align=\"center\">CPU-W</text>" +
                    "      <text hint-style=\"captionSubtle\" hint-align=\"center\">CPU</text>" +
                    "      <text hint-style=\"body\" hint-align=\"center\" hint-wrap=\"true\">" + safeCpu + "</text>" +
                    (string.IsNullOrEmpty(safeSpeed) ? "" : "<text hint-style=\"captionSubtle\" hint-align=\"center\">" + safeSpeed + "</text>") +
                    "      <text hint-style=\"captionSubtle\" hint-align=\"center\">GPU</text>" +
                    "      <text hint-style=\"body\" hint-align=\"center\" hint-wrap=\"true\">" + safeGpu + "</text>" +
                    "    </binding>" +
                    "  </visual>" +
                    "</tile>";

                var frontDoc = new XmlDocument();
                frontDoc.LoadXml(frontXml);
                var frontNote = new TileNotification(frontDoc) { Tag = "cpuw_front" };
                updater.Update(frontNote);

                var specsDoc = new XmlDocument();
                specsDoc.LoadXml(specsXml);
                var specsNote = new TileNotification(specsDoc) { Tag = "cpuw_specs" };
                updater.Update(specsNote);
            }
            catch
            {
                // Live Tile updates are best-effort; never fail app launch/refresh.
            }
        }

        private static string ShortenCpuName(string cpu)
        {
            if (string.IsNullOrWhiteSpace(cpu)) return "Unknown CPU";
            string s = cpu.Trim();
            if (s.StartsWith("Qualcomm ", StringComparison.OrdinalIgnoreCase))
            {
                s = s.Substring("Qualcomm ".Length).Trim();
            }
            return s;
        }

        private static string ShortenGpuName(string gpu)
        {
            if (string.IsNullOrWhiteSpace(gpu)) return "Unknown GPU";
            string s = gpu.Trim();
            if (s.StartsWith("Qualcomm ", StringComparison.OrdinalIgnoreCase))
            {
                s = s.Substring("Qualcomm ".Length).Trim();
            }
            // Strip "@ 600 MHz" for cleaner compact display on Medium tile
            int atIdx = s.IndexOf(" @", StringComparison.Ordinal);
            if (atIdx > 0)
            {
                s = s.Substring(0, atIdx).Trim();
            }
            s = s.Replace("(TM)", "").Replace("  ", " ").Trim();
            return s;
        }

        private static string EscapeXml(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&apos;");
        }
    }
}
