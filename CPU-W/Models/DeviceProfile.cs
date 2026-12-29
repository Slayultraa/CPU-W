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

        // Device baseline specs (used as fallback when UWP sandbox hides exact physical values)
        public double FallbackScreenInches { get; set; }
        public string FallbackResolution { get; set; }
        public int FallbackDpi { get; set; }
        public int TotalRamMB { get; set; }
        public double NominalStorageGB { get; set; }
        public int BatteryDesignMah { get; set; }
        public string BatteryTech { get; set; }
    }
}
