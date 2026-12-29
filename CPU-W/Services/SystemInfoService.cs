using System;
using System.Linq;
using CpuW.Models;
using Windows.ApplicationModel;
using Windows.Foundation.Metadata;
using Windows.Security.ExchangeActiveSyncProvisioning;
using Windows.System;
using Windows.System.Profile;
using Windows.System.UserProfile;

namespace CpuW.Services
{
    public class SystemInfoService
    {
        public SystemSnapshot Collect()
        {
            var snap = new SystemSnapshot();

            try
            {
                var eas = new EasClientDeviceInformation();
                snap.DeviceManufacturer = string.IsNullOrWhiteSpace(eas.SystemManufacturer) ? "Unknown" : eas.SystemManufacturer.Trim();
                snap.DeviceModel = string.IsNullOrWhiteSpace(eas.SystemProductName) ? "Windows Device" : eas.SystemProductName.Trim();
                snap.FriendlyName = string.IsNullOrWhiteSpace(eas.FriendlyName) ? snap.DeviceModel : eas.FriendlyName.Trim();

                try
                {
                    snap.HardwareVersion = string.IsNullOrWhiteSpace(eas.SystemHardwareVersion) ? "N/A" : eas.SystemHardwareVersion.Trim();
                }
                catch
                {
                    snap.HardwareVersion = "N/A";
                }

                try
                {
                    snap.FirmwareVersion = string.IsNullOrWhiteSpace(eas.SystemFirmwareVersion) ? "N/A" : eas.SystemFirmwareVersion.Trim();
                }
                catch
                {
                    snap.FirmwareVersion = "N/A";
                }
            }
            catch
            {
                snap.DeviceManufacturer = "Unknown";
                snap.DeviceModel = "Windows Device";
                snap.FriendlyName = "Windows Device";
                snap.HardwareVersion = "N/A";
                snap.FirmwareVersion = "N/A";
            }

            try
            {
                var versionInfo = AnalyticsInfo.VersionInfo;
                snap.DeviceFamily = versionInfo.DeviceFamily;
                snap.IsMobileFamily = string.Equals(snap.DeviceFamily, "Windows.Mobile", StringComparison.OrdinalIgnoreCase);

                ulong v;
                if (ulong.TryParse(versionInfo.DeviceFamilyVersion, out v))
                {
                    ulong major = (v & 0xFFFF000000000000L) >> 48;
                    ulong minor = (v & 0x0000FFFF00000000L) >> 32;
                    ulong build = (v & 0x00000000FFFF0000L) >> 16;
                    ulong rev = (v & 0x000000000000FFFFL);
                    snap.OsBuildNumber = (uint)build;
                    snap.OsBuildFull = string.Format("{0}.{1}.{2}.{3}", major, minor, build, rev);
                    snap.OsVersionNumber = MapWindows10Release(snap.OsBuildNumber);
                    snap.OsDisplayName = snap.IsMobileFamily
                        ? "Windows 10 Mobile (" + snap.OsVersionNumber + ")"
                        : "Windows 10 (" + snap.OsVersionNumber + ")";
                }
                else
                {
                    snap.OsBuildFull = "Unknown";
                    snap.OsVersionNumber = "10";
                    snap.OsDisplayName = snap.IsMobileFamily ? "Windows 10 Mobile" : "Windows 10";
                }
            }
            catch
            {
                snap.DeviceFamily = "Windows.Mobile";
                snap.OsDisplayName = "Windows 10 Mobile";
                snap.OsBuildFull = "Unknown";
            }

            snap.ApiContractLevel = DetectUniversalApiContract();

            NativeInterop.SYSTEM_INFO sysInfo;
            if (NativeInterop.TryGetSystemInfo(out sysInfo))
            {
                snap.ProcessorArchitecture = NativeInterop.FormatArchitecture(sysInfo.wProcessorArchitecture);
                snap.LogicalProcessors = (int)sysInfo.dwNumberOfProcessors;
                snap.ProcessorLevel = sysInfo.wProcessorLevel;
                snap.ProcessorRevision = sysInfo.wProcessorRevision;
            }
            else
            {
                try
                {
                    snap.ProcessorArchitecture = Package.Current.Id.Architecture.ToString().ToUpperInvariant();
                }
                catch
                {
                    snap.ProcessorArchitecture = "ARM";
                }
                snap.LogicalProcessors = Math.Max(1, Environment.ProcessorCount);
            }

            // Direct unspoofable silicon probes: CPU instruction set + DXGI kernel GPU driver
            snap.CpuFeatures = NativeInterop.ProbeArmCpuFeatures();
            snap.DxgiGpu = NativeInterop.ProbeDxgiGpu();

            try
            {
                snap.AppMemoryUsageBytes = MemoryManager.AppMemoryUsage;
                snap.AppMemoryLimitBytes = MemoryManager.AppMemoryUsageLimit;
            }
            catch
            {
                snap.AppMemoryUsageBytes = 0;
                snap.AppMemoryLimitBytes = 0;
            }

            try
            {
                snap.Language = GlobalizationPreferences.Languages.FirstOrDefault() ?? "en-US";
                snap.Region = GlobalizationPreferences.HomeGeographicRegion ?? "US";
            }
            catch
            {
                snap.Language = "en-US";
                snap.Region = "US";
            }

            try
            {
                var ver = Package.Current.Id.Version;
                snap.AppVersion = string.Format("{0}.{1}.{2}.{3}", ver.Major, ver.Minor, ver.Build, ver.Revision);
            }
            catch
            {
                snap.AppVersion = "1.1.0.0";
            }

            snap.Uptime = NativeInterop.GetSystemUptime();
            return snap;
        }

        private static string MapWindows10Release(uint build)
        {
            if (build >= 15254) return "1709 / Feature 2";
            if (build >= 15063) return "1703 / Creators Update";
            if (build >= 14393) return "1607 / Anniversary Update";
            if (build >= 10586) return "1511 / November Update";
            if (build >= 10240) return "1507 / Initial Release";
            return "Build " + build;
        }

        private static string DetectUniversalApiContract()
        {
            try
            {
                for (ushort major = 15; major >= 1; major--)
                {
                    if (ApiInformation.IsApiContractPresent("Windows.Foundation.UniversalApiContract", major))
                    {
                        return "UniversalApiContract v" + major + ".0";
                    }
                }
            }
            catch
            {
            }
            return "UniversalApiContract v2.0";
        }
    }
}
