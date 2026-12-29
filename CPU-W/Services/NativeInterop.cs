using System;
using System.Runtime.InteropServices;

namespace CpuW.Services
{
    public class DxgiGpuInfo
    {
        public bool IsAvailable { get; set; }
        public string Description { get; set; }
        public uint VendorId { get; set; }
        public uint DeviceId { get; set; }
        public uint Revision { get; set; }
        public ulong DedicatedVideoMemoryBytes { get; set; }
        public ulong SharedSystemMemoryBytes { get; set; }
    }

    public class ArmCpuFeatureInfo
    {
        public bool HasNeon { get; set; }
        public bool HasVfp32 { get; set; }
        public bool HasDivide { get; set; }
        public bool HasArmV8 { get; set; }
        public bool HasArmV8Crypto { get; set; }
        public bool HasArmV8Crc32 { get; set; }

        public string FormatFeatureSummary(string fallbackIsa)
        {
            if (HasArmV8)
            {
                string extras = "NEON";
                if (HasArmV8Crypto) extras += ", Crypto";
                if (HasArmV8Crc32) extras += ", CRC32";
                return "ARMv8-A (" + extras + ")";
            }
            if (HasNeon)
            {
                return "ARMv7-A (NEON" + (HasDivide ? ", IDIV" : "") + ")";
            }
            return string.IsNullOrEmpty(fallbackIsa) ? "Unknown" : fallbackIsa;
        }
    }

    /// <summary>
    /// Safe P/Invoke helpers restricted strictly to UWP AppContainer-approved Win32 &amp; DXGI APIs
    /// (GetNativeSystemInfo, GetTickCount64, IsProcessorFeaturePresent, CreateDXGIFactory1)
    /// available across all Windows 10 Mobile builds (10586 through 15254).
    /// These query kernel &amp; GPU driver silicon directly and cannot be fooled by registry spoofing.
    /// </summary>
    public static class NativeInterop
    {
        public const ushort PROCESSOR_ARCHITECTURE_INTEL = 0;
        public const ushort PROCESSOR_ARCHITECTURE_ARM = 5;
        public const ushort PROCESSOR_ARCHITECTURE_AMD64 = 9;
        public const ushort PROCESSOR_ARCHITECTURE_ARM64 = 12;

        // Processor feature flags from winnt.h
        private const uint PF_ARM_VFP_32_REGISTERS_AVAILABLE = 18;
        private const uint PF_ARM_NEON_INSTRUCTIONS_AVAILABLE = 19;
        private const uint PF_ARM_DIVIDE_INSTRUCTION_AVAILABLE = 24;
        private const uint PF_ARM_V8_INSTRUCTIONS_AVAILABLE = 29;
        private const uint PF_ARM_V8_CRYPTO_INSTRUCTIONS_AVAILABLE = 30;
        private const uint PF_ARM_V8_CRC32_INSTRUCTIONS_AVAILABLE = 31;

        private static readonly Guid IID_IDXGIFactory1 = new Guid("770aae78-f26f-4dba-a829-253c83d1b387");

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

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct DXGI_ADAPTER_DESC1
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string Description;
            public uint VendorId;
            public uint DeviceId;
            public uint SubSysId;
            public uint Revision;
            public UIntPtr DedicatedVideoMemory;
            public UIntPtr DedicatedSystemMemory;
            public UIntPtr SharedSystemMemory;
            public uint AdapterLuidLow;
            public int AdapterLuidHigh;
            public uint Flags;
        }

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate uint ReleaseDelegate(IntPtr thisPtr);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int EnumAdapters1Delegate(IntPtr thisPtr, uint adapterIndex, out IntPtr ppAdapter);

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate int GetDesc1Delegate(IntPtr thisPtr, out DXGI_ADAPTER_DESC1 pDesc);

        [DllImport("api-ms-win-core-sysinfo-l1-2-0.dll", SetLastError = false)]
        private static extern void GetNativeSystemInfo(out SYSTEM_INFO lpSystemInfo);

        [DllImport("api-ms-win-core-sysinfo-l1-1-0.dll", SetLastError = false)]
        private static extern ulong GetTickCount64();

        [DllImport("api-ms-win-core-processthreads-l1-1-0.dll", SetLastError = false)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsProcessorFeaturePresent(uint processorFeature);

        [DllImport("dxgi.dll", ExactSpelling = true)]
        private static extern int CreateDXGIFactory1(ref Guid riid, out IntPtr ppFactory);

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

        public static ArmCpuFeatureInfo ProbeArmCpuFeatures()
        {
            var feat = new ArmCpuFeatureInfo();
            try
            {
                feat.HasVfp32 = IsProcessorFeaturePresent(PF_ARM_VFP_32_REGISTERS_AVAILABLE);
                feat.HasNeon = IsProcessorFeaturePresent(PF_ARM_NEON_INSTRUCTIONS_AVAILABLE);
                feat.HasDivide = IsProcessorFeaturePresent(PF_ARM_DIVIDE_INSTRUCTION_AVAILABLE);
                feat.HasArmV8 = IsProcessorFeaturePresent(PF_ARM_V8_INSTRUCTIONS_AVAILABLE);
                feat.HasArmV8Crypto = IsProcessorFeaturePresent(PF_ARM_V8_CRYPTO_INSTRUCTIONS_AVAILABLE);
                feat.HasArmV8Crc32 = IsProcessorFeaturePresent(PF_ARM_V8_CRC32_INSTRUCTIONS_AVAILABLE);
            }
            catch
            {
            }
            return feat;
        }

        /// <summary>
        /// Queries the physical hardware graphics adapter directly via DXGI 1.1 COM vtable.
        /// Skips software WARP adapters (Flags &amp; 2) to return real Qualcomm Adreno silicon info.
        /// </summary>
        public static DxgiGpuInfo ProbeDxgiGpu()
        {
            var result = new DxgiGpuInfo();
            IntPtr pFactory = IntPtr.Zero;
            try
            {
                Guid iid = IID_IDXGIFactory1;
                int hr = CreateDXGIFactory1(ref iid, out pFactory);
                if (hr < 0 || pFactory == IntPtr.Zero)
                    return result;

                IntPtr factoryVtbl = Marshal.ReadIntPtr(pFactory);
                // IDXGIFactory1::EnumAdapters1 is vtable slot 12 (IUnknown 0..2, IDXGIObject 3..6, IDXGIFactory 7..11, IDXGIFactory1 12)
                IntPtr pEnumAdapters1 = Marshal.ReadIntPtr(factoryVtbl, 12 * IntPtr.Size);
                var enumAdapters1 = Marshal.GetDelegateForFunctionPointer<EnumAdapters1Delegate>(pEnumAdapters1);

                for (uint index = 0; index < 4; index++)
                {
                    IntPtr pAdapter = IntPtr.Zero;
                    int enumHr = enumAdapters1(pFactory, index, out pAdapter);
                    if (enumHr < 0 || pAdapter == IntPtr.Zero)
                        break;

                    try
                    {
                        IntPtr adapterVtbl = Marshal.ReadIntPtr(pAdapter);
                        // IDXGIAdapter1::GetDesc1 is vtable slot 10 (IUnknown 0..2, IDXGIObject 3..6, IDXGIAdapter 7..9, IDXGIAdapter1 10)
                        IntPtr pGetDesc1 = Marshal.ReadIntPtr(adapterVtbl, 10 * IntPtr.Size);
                        var getDesc1 = Marshal.GetDelegateForFunctionPointer<GetDesc1Delegate>(pGetDesc1);

                        DXGI_ADAPTER_DESC1 desc;
                        if (getDesc1(pAdapter, out desc) >= 0)
                        {
                            bool isSoftware = (desc.Flags & 2u) != 0 ||
                                              (!string.IsNullOrEmpty(desc.Description) &&
                                               desc.Description.IndexOf("Basic Render", StringComparison.OrdinalIgnoreCase) >= 0);

                            if (!isSoftware || !result.IsAvailable)
                            {
                                result.IsAvailable = true;
                                result.Description = (desc.Description ?? "").Trim();
                                result.VendorId = desc.VendorId;
                                result.DeviceId = desc.DeviceId;
                                result.Revision = desc.Revision;
                                result.DedicatedVideoMemoryBytes = desc.DedicatedVideoMemory.ToUInt64();
                                result.SharedSystemMemoryBytes = desc.SharedSystemMemory.ToUInt64();

                                if (!isSoftware)
                                    break; // Found real hardware GPU!
                            }
                        }
                    }
                    finally
                    {
                        ReleaseComPtr(pAdapter);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                ReleaseComPtr(pFactory);
            }

            return result;
        }

        private static void ReleaseComPtr(IntPtr ptr)
        {
            if (ptr == IntPtr.Zero) return;
            try
            {
                IntPtr vtbl = Marshal.ReadIntPtr(ptr);
                IntPtr pRelease = Marshal.ReadIntPtr(vtbl, 2 * IntPtr.Size);
                var release = Marshal.GetDelegateForFunctionPointer<ReleaseDelegate>(pRelease);
                release(ptr);
            }
            catch
            {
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
