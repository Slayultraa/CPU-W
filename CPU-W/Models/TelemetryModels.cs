using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CpuW.Services;

namespace CpuW.Models
{
    public class BatterySnapshot
    {
        public bool HasBattery { get; set; }
        public string HealthText { get; set; }
        public double? ChargePercent { get; set; }
        public string StatusText { get; set; }
        public string PowerSourceText { get; set; }
        public string EnergySaverText { get; set; }
        public string TechnologyText { get; set; }
        public int? ChargeRateMw { get; set; }
        public int? DesignCapacityMwh { get; set; }
        public int? FullChargeCapacityMwh { get; set; }
        public int? RemainingCapacityMwh { get; set; }
        public double? WearLevelPercent { get; set; }
        public int FallbackMah { get; set; }
    }

    public class SensorItem : INotifyPropertyChanged
    {
        private string _name;
        private string _vendor;
        private string _status;
        private string _readingText;
        private bool _isAvailable;

        public string Name
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(); }
        }

        public string Vendor
        {
            get { return _vendor; }
            set { _vendor = value; OnPropertyChanged(); }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; OnPropertyChanged(); }
        }

        public string ReadingText
        {
            get { return _readingText; }
            set { _readingText = value; OnPropertyChanged(); }
        }

        public bool IsAvailable
        {
            get { return _isAvailable; }
            set { _isAvailable = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            var handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class DisplayStorageSnapshot
    {
        public uint RawShortPixels { get; set; }
        public uint RawLongPixels { get; set; }
        public double RawDpi { get; set; }
        public double PhysicalDiagonalInches { get; set; }

        public string ScreenSizeText { get; set; }
        public string ResolutionText { get; set; }
        public string DensityText { get; set; }
        public string EffectiveResolutionText { get; set; }
        public string ScaleFactorText { get; set; }
        public string OrientationText { get; set; }
        public string RefreshRateHint { get; set; }

        public bool HasInternalStorage { get; set; }
        public double InternalTotalGB { get; set; }
        public double InternalFreeGB { get; set; }
        public double InternalFreePercent { get; set; }

        public bool HasSdCard { get; set; }
        public string SdCardName { get; set; }
        public double SdCardTotalGB { get; set; }
        public double SdCardFreeGB { get; set; }
    }

    public class SystemSnapshot
    {
        public string DeviceManufacturer { get; set; }
        public string DeviceModel { get; set; }
        public string FriendlyName { get; set; }
        public string HardwareVersion { get; set; }
        public string FirmwareVersion { get; set; }
        public string DeviceFamily { get; set; }
        public string OsDisplayName { get; set; }
        public string OsVersionNumber { get; set; }
        public string OsBuildFull { get; set; }
        public uint OsBuildNumber { get; set; }
        public string ApiContractLevel { get; set; }
        public string ProcessorArchitecture { get; set; }
        public int LogicalProcessors { get; set; }
        public ushort ProcessorLevel { get; set; }
        public ushort ProcessorRevision { get; set; }
        public ArmCpuFeatureInfo CpuFeatures { get; set; }
        public DxgiGpuInfo DxgiGpu { get; set; }
        public ulong? PhysicalTotalRamBytes { get; set; }
        public ulong? PhysicalAvailRamBytes { get; set; }
        public ulong AppMemoryUsageBytes { get; set; }
        public ulong AppMemoryLimitBytes { get; set; }
        public string Language { get; set; }
        public string Region { get; set; }
        public string AppVersion { get; set; }
        public TimeSpan Uptime { get; set; }
        public bool IsMobileFamily { get; set; }
    }

    public class SpoofAnalysisResult
    {
        public bool IsSpoofed { get; set; }
        public string ReportedModelString { get; set; }
        public string ReportedManufacturerString { get; set; }
        public DeviceProfile ClaimedProfile { get; set; }
        public DeviceProfile TrueOriginalProfile { get; set; }
        public DeviceProfile RunnerUpProfile { get; set; }
        public string ConfidenceLabel { get; set; }
        public string MismatchSummary { get; set; }
        public string BannerHeadline { get; set; }
        public string BannerDetail { get; set; }
    }
}
