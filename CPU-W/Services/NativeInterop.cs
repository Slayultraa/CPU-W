using System;
using System.Runtime.InteropServices;

namespace CpuW.Services
{
    /// <summary>
    /// Safe P/Invoke helpers restricted strictly to UWP AppContainer-approved Win32 APIs
    /// (GetNativeSystemInfo and GetTickCount64) available on all Windows 10 Mobile builds.
    /// </summary>
    public static class NativeInterop
    {
        public const ushort PROCESSOR_ARCHITECTURE_INTEL = 0;
        public const ushort PROCESSOR_ARCHITECTURE_ARM = 5;
        public const ushort PROCESSOR_ARCHITECTURE_AMD64 = 9;
        public const ushort PROCESSOR_ARCHITECTURE_ARM64 = 12;

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEM_INFO
        {
            public ushort wProcessorArchitecture;
            public ushort wReserved;
            public uint dwPageSize;
            public IntPtr lpMinimumApplicationAddress;
            public IntPtr lpMaximumApplicationAddress;
            public IntPtr dwActiveProcessorMask;
            public uint dwNumberOfProcessors;
            public uint dwProcessorType;
            public uint dwAllocationGranularity;
            public ushort wProcessorLevel;
            public ushort wProcessorRevision;
        }

        [DllImport("api-ms-win-core-sysinfo-l1-2-0.dll", SetLastError = false)]
        private static extern void GetNativeSystemInfo(out SYSTEM_INFO lpSystemInfo);

        [DllImport("api-ms-win-core-sysinfo-l1-1-0.dll", SetLastError = false)]
        private static extern ulong GetTickCount64();

        public static bool TryGetSystemInfo(out SYSTEM_INFO info)
        {
            try
            {
                GetNativeSystemInfo(out info);
                return info.dwNumberOfProcessors > 0;
            }
            catch
            {
                info = new SYSTEM_INFO();
                info.dwNumberOfProcessors = (uint)Math.Max(1, Environment.ProcessorCount);
                info.wProcessorArchitecture = PROCESSOR_ARCHITECTURE_ARM;
                return true;
            }
        }

        public static TimeSpan GetSystemUptime()
        {
            try
            {
                ulong ms = GetTickCount64();
                return TimeSpan.FromMilliseconds(ms);
            }
            catch
            {
                int ticks = Environment.TickCount & int.MaxValue;
                return TimeSpan.FromMilliseconds(ticks);
            }
        }

        public static bool TryGetPhysicalMemory(out ulong totalBytes, out ulong availBytes)
        {
            // GlobalMemoryStatusEx is omitted from static imports to ensure 100% loader
            // compatibility on older Windows 10 Mobile builds (10586/14393/15063/15254).
            totalBytes = 0;
            availBytes = 0;
            return false;
        }

        public static string FormatArchitecture(ushort arch)
        {
            switch (arch)
            {
                case PROCESSOR_ARCHITECTURE_ARM:
                    return "ARM";
                case PROCESSOR_ARCHITECTURE_ARM64:
                    return "ARM64";
                case PROCESSOR_ARCHITECTURE_AMD64:
                    return "x64 (AMD64)";
                case PROCESSOR_ARCHITECTURE_INTEL:
                    return "x86";
                default:
                    return "ARM";
            }
        }
    }
}
