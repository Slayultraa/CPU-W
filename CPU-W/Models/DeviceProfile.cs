namespace CpuW.Models
{
    public class CoreCluster
    {
        public string Label { get; set; }
        public int Count { get; set; }
        public int MinMHz { get; set; }
        public int MaxMHz { get; set; }
    }

    public class DeviceProfile
    {
        public string ProfileId { get; set; }
        public string DisplayName { get; set; }
        public string Codename { get; set; }
        public string Manufacturer { get; set; }
        public string[] MatchTokens { get; set; }

        // Physical unspoofable fingerprint invariants
        public bool IsArmV8Silicon { get; set; }
        public string GpuToken { get; set; }            // e.g. "430", "418", "530", "405", "330", "305", "304", "302", "225"
        public int ExpectedShortPixels { get; set; }    // e.g. 1440, 1080, 768, 720, 540, 480
        public int ExpectedLongPixels { get; set; }     // e.g. 2560, 1920, 1280, 960, 854, 800
        public string[] FirmwarePrefixes { get; set; }  // e.g. "01078", "02540", "02177", "3051"

        // SoC specs
        public string SocVendor { get; set; }
        public string SocName { get; set; }
        public string SocHeadlineSpeed { get; set; }
        public string SocModelCode { get; set; }
        public string BoardName { get; set; }
        public string HardwarePlatform { get; set; }
        public int CoreCount { get; set; }
        public string ClusterSummary { get; set; }
        public string Architecture { get; set; }
        public string Topology { get; set; }
        public string Revision { get; set; }
        public string ProcessNode { get; set; }
        public int MinClockMHz { get; set; }
        public int MaxClockMHz { get; set; }
        public CoreCluster[] Clusters { get; set; }
        public string InstructionSet { get; set; }
        public bool IsSnapdragon { get; set; } = true;

        // GPU specs
        public string GpuVendor { get; set; }
        public string GpuRenderer { get; set; }
        public string DirectXSupport { get; set; }

        // Device baseline specs
        public double FallbackScreenInches { get; set; }
        public string FallbackResolution { get; set; }
        public int FallbackDpi { get; set; }
        public int TotalRamMB { get; set; }
        public double NominalStorageGB { get; set; }
        public int BatteryDesignMah { get; set; }
        public string BatteryTech { get; set; }
    }
}
