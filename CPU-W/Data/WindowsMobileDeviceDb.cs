using System;
using System.Collections.Generic;
using System.Linq;
using CpuW.Models;

namespace CpuW.Data
{
    public static class WindowsMobileDeviceDb
    {
        public static readonly IReadOnlyList<DeviceProfile> Profiles = new List<DeviceProfile>
        {
            new DeviceProfile
            {
                ProfileId = "lumia_950_xl",
                DisplayName = "Lumia 950 XL",
                Codename = "Cityman",
                Manufacturer = "Microsoft",
                MatchTokens = new[] { "950 XL", "RM-1085", "RM-1116", "CITYMAN" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 810",
                SocHeadlineSpeed = "2.00 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8994",
                BoardName = "msm8994",
                HardwarePlatform = "qcom",
                CoreCount = 8,
                ClusterSummary = "HMP (2 clusters)",
                Architecture = "ARM Cortex-A57 / A53",
                Topology = "4x ARM Cortex-A53 @ 1.56 GHz\n4x ARM Cortex-A57 @ 2.00 GHz",
                Revision = "r2p1",
                ProcessNode = "20 nm",
                MinClockMHz = 384,
                MaxClockMHz = 2000,
                Clusters = new[]
                {
                    new CoreCluster { Label = "LITTLE", Count = 4, MinMHz = 384, MaxMHz = 1555 },
                    new CoreCluster { Label = "big", Count = 4, MinMHz = 384, MaxMHz = 1996 }
                },
                InstructionSet = "ARMv8-A (32-bit OS mode)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 430 @ 600 MHz",
                DirectXSupport = "Direct3D 11 (FL 11.1 / 12.0)",
                FallbackScreenInches = 5.7,
                FallbackResolution = "1440 x 2560 pixels",
                FallbackDpi = 518,
                TotalRamMB = 3072,
                NominalStorageGB = 32,
                BatteryDesignMah = 3340,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_950",
                DisplayName = "Lumia 950",
                Codename = "Talkman",
                Manufacturer = "Microsoft",
                MatchTokens = new[] { "LUMIA 950", "RM-1104", "RM-1105", "RM-1118", "TALKMAN" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 808",
                SocHeadlineSpeed = "1.82 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8992",
                BoardName = "msm8992",
                HardwarePlatform = "qcom",
                CoreCount = 6,
                ClusterSummary = "HMP (2 clusters)",
                Architecture = "ARM Cortex-A57 / A53",
                Topology = "4x ARM Cortex-A53 @ 1.44 GHz\n2x ARM Cortex-A57 @ 1.82 GHz",
                Revision = "r1p1",
                ProcessNode = "20 nm",
                MinClockMHz = 384,
                MaxClockMHz = 1824,
                Clusters = new[]
                {
                    new CoreCluster { Label = "LITTLE", Count = 4, MinMHz = 384, MaxMHz = 1440 },
                    new CoreCluster { Label = "big", Count = 2, MinMHz = 384, MaxMHz = 1824 }
                },
                InstructionSet = "ARMv8-A (32-bit OS mode)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 418 @ 600 MHz",
                DirectXSupport = "Direct3D 11 (FL 11.1 / 12.0)",
                FallbackScreenInches = 5.2,
                FallbackResolution = "1440 x 2560 pixels",
                FallbackDpi = 564,
                TotalRamMB = 3072,
                NominalStorageGB = 32,
                BatteryDesignMah = 3000,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "hp_elite_x3",
                DisplayName = "HP Elite x3",
                Codename = "Falcon",
                Manufacturer = "HP",
                MatchTokens = new[] { "ELITE X3", "HP X3", "FALCON" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 820",
                SocHeadlineSpeed = "2.15 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8996",
                BoardName = "msm8996",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "HMP (2 clusters)",
                Architecture = "Qualcomm Kryo",
                Topology = "2x Kryo Silver @ 1.59 GHz\n2x Kryo Gold @ 2.15 GHz",
                Revision = "r2p1",
                ProcessNode = "14 nm FinFET",
                MinClockMHz = 307,
                MaxClockMHz = 2150,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Efficiency", Count = 2, MinMHz = 307, MaxMHz = 1593 },
                    new CoreCluster { Label = "Performance", Count = 2, MinMHz = 307, MaxMHz = 2150 }
                },
                InstructionSet = "ARMv8-A (32-bit OS mode)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 530 @ 624 MHz",
                DirectXSupport = "Direct3D 11 (FL 11.1 / 12.0)",
                FallbackScreenInches = 5.96,
                FallbackResolution = "1440 x 2560 pixels",
                FallbackDpi = 493,
                TotalRamMB = 4096,
                NominalStorageGB = 64,
                BatteryDesignMah = 4150,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "alcatel_idol_4s",
                DisplayName = "Alcatel IDOL 4S",
                Codename = "Idol4S Windows",
                Manufacturer = "Alcatel",
                MatchTokens = new[] { "IDOL 4S", "6077X", "6077W" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 820",
                SocHeadlineSpeed = "2.15 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8996",
                BoardName = "msm8996",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "HMP (2 clusters)",
                Architecture = "Qualcomm Kryo",
                Topology = "2x Kryo Silver @ 1.59 GHz\n2x Kryo Gold @ 2.15 GHz",
                Revision = "r2p1",
                ProcessNode = "14 nm FinFET",
                MinClockMHz = 307,
                MaxClockMHz = 2150,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Efficiency", Count = 2, MinMHz = 307, MaxMHz = 1593 },
                    new CoreCluster { Label = "Performance", Count = 2, MinMHz = 307, MaxMHz = 2150 }
                },
                InstructionSet = "ARMv8-A (32-bit OS mode)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 530 @ 624 MHz",
                DirectXSupport = "Direct3D 11 (FL 11.1 / 12.0)",
                FallbackScreenInches = 5.5,
                FallbackResolution = "1080 x 1920 pixels",
                FallbackDpi = 401,
                TotalRamMB = 4096,
                NominalStorageGB = 64,
                BatteryDesignMah = 3000,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_930",
                DisplayName = "Lumia 930",
                Codename = "Martini",
                Manufacturer = "Nokia",
                MatchTokens = new[] { "930", "RM-1045", "RM-1087", "MARTINI" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 800",
                SocHeadlineSpeed = "2.16 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8974",
                BoardName = "msm8974",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "Qualcomm Krait 400",
                Topology = "4x Qualcomm Krait 400 @ 2.16 GHz",
                Revision = "r1p1",
                ProcessNode = "28 nm HPm",
                MinClockMHz = 300,
                MaxClockMHz = 2157,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Krait 400", Count = 4, MinMHz = 300, MaxMHz = 2157 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 330 @ 450 MHz",
                DirectXSupport = "Direct3D 11 (FL 10.1 / 11.0)",
                FallbackScreenInches = 5.0,
                FallbackResolution = "1080 x 1920 pixels",
                FallbackDpi = 441,
                TotalRamMB = 2048,
                NominalStorageGB = 32,
                BatteryDesignMah = 2420,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_1520",
                DisplayName = "Lumia 1520",
                Codename = "Bandit",
                Manufacturer = "Nokia",
                MatchTokens = new[] { "1520", "RM-937", "RM-938", "RM-939", "RM-940" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 800",
                SocHeadlineSpeed = "2.16 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8974",
                BoardName = "msm8974",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "Qualcomm Krait 400",
                Topology = "4x Qualcomm Krait 400 @ 2.16 GHz",
                Revision = "r1p1",
                ProcessNode = "28 nm HPm",
                MinClockMHz = 300,
                MaxClockMHz = 2157,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Krait 400", Count = 4, MinMHz = 300, MaxMHz = 2157 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 330 @ 450 MHz",
                DirectXSupport = "Direct3D 11 (FL 10.1 / 11.0)",
                FallbackScreenInches = 6.0,
                FallbackResolution = "1080 x 1920 pixels",
                FallbackDpi = 367,
                TotalRamMB = 2048,
                NominalStorageGB = 32,
                BatteryDesignMah = 3400,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_830",
                DisplayName = "Lumia 830",
                Codename = "Tesla",
                Manufacturer = "Nokia",
                MatchTokens = new[] { "830", "RM-983", "RM-984", "RM-985" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 400",
                SocHeadlineSpeed = "1.20 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8926",
                BoardName = "msm8926",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "ARM Cortex-A7",
                Topology = "4x ARM Cortex-A7 @ 1.20 GHz",
                Revision = "r0p3",
                ProcessNode = "28 nm LP",
                MinClockMHz = 300,
                MaxClockMHz = 1190,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Cortex-A7", Count = 4, MinMHz = 300, MaxMHz = 1190 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 305 @ 450 MHz",
                DirectXSupport = "Direct3D 11 (FL 9.3)",
                FallbackScreenInches = 5.0,
                FallbackResolution = "720 x 1280 pixels",
                FallbackDpi = 294,
                TotalRamMB = 1024,
                NominalStorageGB = 16,
                BatteryDesignMah = 2200,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_650",
                DisplayName = "Lumia 650",
                Codename = "Saana",
                Manufacturer = "Microsoft",
                MatchTokens = new[] { "650", "RM-1150", "RM-1152", "RM-1154" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 212",
                SocHeadlineSpeed = "1.30 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8909v2",
                BoardName = "msm8909",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "ARM Cortex-A7",
                Topology = "4x ARM Cortex-A7 @ 1.30 GHz",
                Revision = "r0p5",
                ProcessNode = "28 nm LP",
                MinClockMHz = 200,
                MaxClockMHz = 1267,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Cortex-A7", Count = 4, MinMHz = 200, MaxMHz = 1267 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 304 @ 400 MHz",
                DirectXSupport = "Direct3D 11 (FL 9.3)",
                FallbackScreenInches = 5.0,
                FallbackResolution = "720 x 1280 pixels",
                FallbackDpi = 294,
                TotalRamMB = 1024,
                NominalStorageGB = 16,
                BatteryDesignMah = 2000,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_640_xl",
                DisplayName = "Lumia 640 XL",
                Codename = "Makepeace",
                Manufacturer = "Microsoft",
                MatchTokens = new[] { "640 XL", "RM-1062", "RM-1063", "RM-1064", "RM-1065", "RM-1066", "RM-1067", "RM-1096" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 400",
                SocHeadlineSpeed = "1.20 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8226 / MSM8926",
                BoardName = "msm8926",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "ARM Cortex-A7",
                Topology = "4x ARM Cortex-A7 @ 1.20 GHz",
                Revision = "r0p3",
                ProcessNode = "28 nm LP",
                MinClockMHz = 300,
                MaxClockMHz = 1190,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Cortex-A7", Count = 4, MinMHz = 300, MaxMHz = 1190 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 305 @ 450 MHz",
                DirectXSupport = "Direct3D 11 (FL 9.3)",
                FallbackScreenInches = 5.7,
                FallbackResolution = "720 x 1280 pixels",
                FallbackDpi = 259,
                TotalRamMB = 1024,
                NominalStorageGB = 8,
                BatteryDesignMah = 3000,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_640",
                DisplayName = "Lumia 640",
                Codename = "Dempsey",
                Manufacturer = "Microsoft",
                MatchTokens = new[] { "LUMIA 640", "RM-1072", "RM-1073", "RM-1074", "RM-1075", "RM-1077", "RM-1109", "RM-1113" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 400",
                SocHeadlineSpeed = "1.20 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8926",
                BoardName = "msm8926",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "ARM Cortex-A7",
                Topology = "4x ARM Cortex-A7 @ 1.20 GHz",
                Revision = "r0p3",
                ProcessNode = "28 nm LP",
                MinClockMHz = 300,
                MaxClockMHz = 1190,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Cortex-A7", Count = 4, MinMHz = 300, MaxMHz = 1190 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 305 @ 450 MHz",
                DirectXSupport = "Direct3D 11 (FL 9.3)",
                FallbackScreenInches = 5.0,
                FallbackResolution = "720 x 1280 pixels",
                FallbackDpi = 294,
                TotalRamMB = 1024,
                NominalStorageGB = 8,
                BatteryDesignMah = 2500,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_550",
                DisplayName = "Lumia 550",
                Codename = "Saimaa",
                Manufacturer = "Microsoft",
                MatchTokens = new[] { "550", "RM-1127", "RM-1128", "RM-1129" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 210",
                SocHeadlineSpeed = "1.10 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8909",
                BoardName = "msm8909",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "ARM Cortex-A7",
                Topology = "4x ARM Cortex-A7 @ 1.10 GHz",
                Revision = "r0p5",
                ProcessNode = "28 nm LP",
                MinClockMHz = 200,
                MaxClockMHz = 1094,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Cortex-A7", Count = 4, MinMHz = 200, MaxMHz = 1094 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 304 @ 400 MHz",
                DirectXSupport = "Direct3D 11 (FL 9.3)",
                FallbackScreenInches = 4.7,
                FallbackResolution = "720 x 1280 pixels",
                FallbackDpi = 315,
                TotalRamMB = 1024,
                NominalStorageGB = 8,
                BatteryDesignMah = 2100,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_735",
                DisplayName = "Lumia 735",
                Codename = "Superman",
                Manufacturer = "Nokia",
                MatchTokens = new[] { "735", "RM-1038", "RM-1039", "RM-1041" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 400",
                SocHeadlineSpeed = "1.20 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8926",
                BoardName = "msm8926",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "ARM Cortex-A7",
                Topology = "4x ARM Cortex-A7 @ 1.20 GHz",
                Revision = "r0p3",
                ProcessNode = "28 nm LP",
                MinClockMHz = 300,
                MaxClockMHz = 1190,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Cortex-A7", Count = 4, MinMHz = 300, MaxMHz = 1190 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 305 @ 450 MHz",
                DirectXSupport = "Direct3D 11 (FL 9.3)",
                FallbackScreenInches = 4.7,
                FallbackResolution = "720 x 1280 pixels",
                FallbackDpi = 316,
                TotalRamMB = 1024,
                NominalStorageGB = 8,
                BatteryDesignMah = 2200,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_535",
                DisplayName = "Lumia 535",
                Codename = "Chakra",
                Manufacturer = "Microsoft",
                MatchTokens = new[] { "535", "RM-1089", "RM-1090", "RM-1091", "RM-1092" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 200",
                SocHeadlineSpeed = "1.20 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8212",
                BoardName = "msm8212",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "ARM Cortex-A7",
                Topology = "4x ARM Cortex-A7 @ 1.20 GHz",
                Revision = "r0p3",
                ProcessNode = "28 nm LP",
                MinClockMHz = 300,
                MaxClockMHz = 1190,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Cortex-A7", Count = 4, MinMHz = 300, MaxMHz = 1190 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 302 @ 400 MHz",
                DirectXSupport = "Direct3D 11 (FL 9.3)",
                FallbackScreenInches = 5.0,
                FallbackResolution = "540 x 960 pixels",
                FallbackDpi = 220,
                TotalRamMB = 1024,
                NominalStorageGB = 8,
                BatteryDesignMah = 1905,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "lumia_icon",
                DisplayName = "Lumia Icon (929)",
                Codename = "Icon",
                Manufacturer = "Nokia",
                MatchTokens = new[] { "929", "ICON", "RM-927" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 800",
                SocHeadlineSpeed = "2.16 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8974",
                BoardName = "msm8974",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "Qualcomm Krait 400",
                Topology = "4x Qualcomm Krait 400 @ 2.16 GHz",
                Revision = "r1p1",
                ProcessNode = "28 nm HPm",
                MinClockMHz = 300,
                MaxClockMHz = 2157,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Krait 400", Count = 4, MinMHz = 300, MaxMHz = 2157 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 330 @ 450 MHz",
                DirectXSupport = "Direct3D 11 (FL 10.1 / 11.0)",
                FallbackScreenInches = 5.0,
                FallbackResolution = "1080 x 1920 pixels",
                FallbackDpi = 441,
                TotalRamMB = 2048,
                NominalStorageGB = 32,
                BatteryDesignMah = 2420,
                BatteryTech = "Li-Ion"
            },
            new DeviceProfile
            {
                ProfileId = "htc_one_m8_w",
                DisplayName = "HTC One (M8) Windows",
                Codename = "W8",
                Manufacturer = "HTC",
                MatchTokens = new[] { "M8", "W8", "0P6B" },
                SocVendor = "Qualcomm",
                SocName = "Qualcomm Snapdragon 801",
                SocHeadlineSpeed = "2.26 GHz",
                SocModelCode = "Qualcomm Technologies, Inc MSM8974AB",
                BoardName = "msm8974ab",
                HardwarePlatform = "qcom",
                CoreCount = 4,
                ClusterSummary = "SMP (1 cluster)",
                Architecture = "Qualcomm Krait 400",
                Topology = "4x Qualcomm Krait 400 @ 2.26 GHz",
                Revision = "r2p1",
                ProcessNode = "28 nm HPm",
                MinClockMHz = 300,
                MaxClockMHz = 2265,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Krait 400", Count = 4, MinMHz = 300, MaxMHz = 2265 }
                },
                InstructionSet = "ARMv7-A (32-bit)",
                IsSnapdragon = true,
                GpuVendor = "Qualcomm",
                GpuRenderer = "Adreno (TM) 330 @ 578 MHz",
                DirectXSupport = "Direct3D 11 (FL 10.1 / 11.0)",
                FallbackScreenInches = 5.0,
                FallbackResolution = "1080 x 1920 pixels",
                FallbackDpi = 441,
                TotalRamMB = 2048,
                NominalStorageGB = 32,
                BatteryDesignMah = 2600,
                BatteryTech = "Li-Po"
            }
        };

        public static DeviceProfile MatchDevice(string manufacturer, string model, int detectedCores, string arch, bool isMobile)
        {
            string haystack = ((manufacturer ?? "") + " " + (model ?? "")).ToUpperInvariant();

            // Check most-specific tokens first (profiles are ordered with XL / specific variants first)
            foreach (var profile in Profiles)
            {
                if (profile.MatchTokens != null && profile.MatchTokens.Any(tok => haystack.Contains(tok.ToUpperInvariant())))
                {
                    return profile;
                }
            }

            // Fallback dynamic profile using whatever real system info UWP returned
            int cores = detectedCores > 0 ? detectedCores : (isMobile ? 4 : 2);
            bool isArm = !string.IsNullOrEmpty(arch) && arch.IndexOf("ARM", StringComparison.OrdinalIgnoreCase) >= 0;

            return new DeviceProfile
            {
                ProfileId = "generic_detected",
                DisplayName = string.IsNullOrWhiteSpace(model) ? "Windows Device" : model,
                Codename = isMobile ? "Windows Mobile" : "Desktop / Continuum",
                Manufacturer = string.IsNullOrWhiteSpace(manufacturer) ? "Unknown" : manufacturer,
                MatchTokens = new string[0],
                SocVendor = isArm ? "Qualcomm" : "Unknown",
                SocName = isArm ? "ARM Processor (Sandbox Restricted)" : (arch + " Processor"),
                SocHeadlineSpeed = "Restricted by UWP",
                SocModelCode = isArm ? "Unknown SoC (UWP Sandbox)" : "Host CPU (" + cores + " logical cores)",
                BoardName = "Not exposed by UWP",
                HardwarePlatform = isArm ? "qcom" : (arch ?? "unknown").ToLowerInvariant(),
                CoreCount = cores,
                ClusterSummary = "SMP (" + cores + " logical)",
                Architecture = arch ?? "Unknown",
                Topology = cores + "x Logical CPU (" + (arch ?? "Unknown") + ")",
                Revision = "N/A",
                ProcessNode = "N/A",
                MinClockMHz = 0,
                MaxClockMHz = 0,
                Clusters = new[]
                {
                    new CoreCluster { Label = "Logical", Count = cores, MinMHz = 0, MaxMHz = 0 }
                },
                InstructionSet = arch ?? "Unknown",
                IsSnapdragon = isMobile && isArm,
                GpuVendor = "Not exposed (C# UWP)",
                GpuRenderer = "Requires DXGI native module",
                DirectXSupport = "Direct3D 11 / 12",
                FallbackScreenInches = 0,
                FallbackResolution = "Unknown",
                FallbackDpi = 0,
                TotalRamMB = 0,
                NominalStorageGB = 0,
                BatteryDesignMah = 0,
                BatteryTech = "Li-Ion"
            };
        }
    }
}
