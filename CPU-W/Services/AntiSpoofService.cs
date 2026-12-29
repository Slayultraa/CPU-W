using System;
using System.Collections.Generic;
using System.Linq;
using CpuW.Data;
using CpuW.Models;

namespace CpuW.Services
{
    /// <summary>
    /// Detects registry-spoofed Windows 10 Mobile devices (HKLM\SYSTEM\Platform\DeviceTargetingInfo)
    /// and identifies the true original phone model by cross-checking 7 unspoofable physical hardware
    /// invariants: kernel logical CPU core count, CPU ARMv8/ARMv7 silicon instruction set, DXGI GPU
    /// kernel adapter name (Adreno model), raw panel pixel resolution, physical DPI &amp; diagonal screen
    /// size, baseband/OEM firmware prefix, and RAM / flash storage tier.
    /// </summary>
    public class AntiSpoofService
    {
        public SpoofAnalysisResult Analyze(
            SystemSnapshot sys,
            DisplayStorageSnapshot disp,
            BatterySnapshot bat)
        {
            var res = new SpoofAnalysisResult
            {
                ReportedManufacturerString = sys != null ? sys.DeviceManufacturer : "Unknown",
                ReportedModelString = sys != null ? sys.DeviceModel : "Unknown",
                IsSpoofed = false
            };

            if (sys == null)
            {
                res.TrueOriginalProfile = WindowsMobileDeviceDb.CreateGenericFallback(null);
                return res;
            }

            // 1. Check what the registry (EasClientDeviceInformation -> DeviceTargetingInfo) claims the phone is
            var claimed = WindowsMobileDeviceDb.FindByRegistryString(sys.DeviceManufacturer, sys.DeviceModel);
            res.ClaimedProfile = claimed;

            bool isArm = !string.IsNullOrEmpty(sys.ProcessorArchitecture) &&
                         sys.ProcessorArchitecture.IndexOf("ARM", StringComparison.OrdinalIgnoreCase) >= 0;

            // On non-ARM Desktop PCs/emulators without a mobile device family, skip mobile spoof scoring
            if (!isArm && !sys.IsMobileFamily && claimed == null)
            {
                res.TrueOriginalProfile = WindowsMobileDeviceDb.CreateGenericFallback(sys);
                res.ConfidenceLabel = "Host PC / Emulator";
                return res;
            }

            string dxgiGpu = (sys.DxgiGpu != null && sys.DxgiGpu.IsAvailable) ? (sys.DxgiGpu.Description ?? "") : "";
            bool hasAdrenoString = dxgiGpu.IndexOf("Adreno", StringComparison.OrdinalIgnoreCase) >= 0;
            bool actualArmV8 = sys.CpuFeatures != null && sys.CpuFeatures.HasArmV8;
            int actualCores = sys.LogicalProcessors;

            uint actualShortPx = disp != null ? disp.RawShortPixels : 0;
            uint actualLongPx = disp != null ? disp.RawLongPixels : 0;
            double actualDpi = disp != null ? disp.RawDpi : 0;
            double actualInches = disp != null ? disp.PhysicalDiagonalInches : 0;
            double actualStorageGb = (disp != null && disp.HasInternalStorage) ? disp.InternalTotalGB : 0;
            string fw = sys.FirmwareVersion ?? "";

            // Estimate physical RAM tier from UWP AppMemoryUsageLimit (or DXGI SharedSystemMemory)
            int estimatedRamMb = EstimatePhysicalRamTierMb(sys);

            // 2. Verify whether the registry-claimed profile violates hard physical hardware invariants
            var hardSiliconMismatches = new List<string>();
            var softDisplayMismatches = new List<string>();
            bool hasDifferentKnownAdreno = false;

            if (claimed != null)
            {
                if (actualCores > 0 && claimed.CoreCount != actualCores)
                {
                    hardSiliconMismatches.Add(string.Format("CPU Cores: {0} physical vs {1} claimed ({2})",
                        actualCores, claimed.CoreCount, claimed.DisplayName));
                }

                if (isArm && sys.CpuFeatures != null && (sys.CpuFeatures.HasNeon || sys.CpuFeatures.HasArmV8))
                {
                    if (claimed.IsArmV8Silicon != actualArmV8)
                    {
                        hardSiliconMismatches.Add(string.Format("Silicon ISA: {0} physical vs {1} claimed",
                            actualArmV8 ? "ARMv8-A" : "ARMv7-A",
                            claimed.IsArmV8Silicon ? "ARMv8-A" : "ARMv7-A"));
                    }
                }

                if (hasAdrenoString && !string.IsNullOrEmpty(claimed.GpuToken))
                {
                    string detectedGpuToken = ExtractKnownAdrenoModel(dxgiGpu);
                    if (!string.IsNullOrEmpty(detectedGpuToken) &&
                        !AreGpuTokensCompatible(detectedGpuToken, claimed.GpuToken))
                    {
                        hasDifferentKnownAdreno = true;
                        hardSiliconMismatches.Add(string.Format("DXGI GPU: {0} physical vs Adreno {1} claimed",
                            dxgiGpu, claimed.GpuToken));
                    }
                }

                if (actualShortPx > 0 && actualLongPx > 0 && claimed.ExpectedShortPixels > 0)
                {
                    int diffShort = Math.Abs((int)actualShortPx - claimed.ExpectedShortPixels);
                    bool longEdgeOk = IsLongEdgeCompatible(actualLongPx, claimed.ExpectedLongPixels);
                    if (diffShort > 48 || !longEdgeOk)
                    {
                        softDisplayMismatches.Add(string.Format("Panel: {0}x{1} vs {2}x{3} claimed",
                            actualShortPx, actualLongPx, claimed.ExpectedShortPixels, claimed.ExpectedLongPixels));
                    }
                }

                if (actualDpi > 50 && claimed.FallbackDpi > 50 && Math.Abs(actualDpi - claimed.FallbackDpi) > 75)
                {
                    softDisplayMismatches.Add(string.Format("DPI: {0:0} dpi vs {1} dpi claimed",
                        actualDpi, claimed.FallbackDpi));
                }

                // Only compare diagonal screen size when full uncropped height is available
                bool isFullHeight = actualLongPx == 0 || claimed.ExpectedLongPixels == 0 ||
                                    Math.Abs((int)actualLongPx - claimed.ExpectedLongPixels) <= 64;
                if (isFullHeight && actualInches > 2.5 && claimed.FallbackScreenInches > 2.5 &&
                    Math.Abs(actualInches - claimed.FallbackScreenInches) > 0.45)
                {
                    softDisplayMismatches.Add(string.Format("Size: {0:0.00}\" vs {1:0.00}\" claimed",
                        actualInches, claimed.FallbackScreenInches));
                }
            }

            // 3. Score every profile in our Windows Phone / Windows 10 Mobile database purely on UNSPOOFABLE hardware signals
            var scored = new List<KeyValuePair<DeviceProfile, int>>();
            foreach (var candidate in WindowsMobileDeviceDb.Profiles)
            {
                int score = ScoreHardwareCandidate(
                    candidate,
                    actualCores,
                    isArm,
                    actualArmV8,
                    hasAdrenoString,
                    dxgiGpu,
                    actualShortPx,
                    actualLongPx,
                    actualDpi,
                    actualInches,
                    actualStorageGb,
                    estimatedRamMb,
                    fw);

                if (score > 0)
                {
                    scored.Add(new KeyValuePair<DeviceProfile, int>(candidate, score));
                }
            }

            scored.Sort((a, b) => b.Value.CompareTo(a.Value));
            DeviceProfile bestHwMatch = scored.Count > 0 ? scored[0].Key : null;
            int bestScore = scored.Count > 0 ? scored[0].Value : 0;
            DeviceProfile secondMatch = scored.Count > 1 && (bestScore - scored[1].Value) <= 15 ? scored[1].Key : null;

            // Combine mismatches: soft display mismatches ONLY count as spoof if they point to a DIFFERENT real profile in the DB
            // (never override matching CPU core count + ARM ISA + GPU on a genuine phone due to Window.Bounds / DPI scaling quirks).
            var mismatches = new List<string>(hardSiliconMismatches);
            bool matchedDifferentProfile = bestHwMatch != null &&
                                           (claimed == null || bestHwMatch.ProfileId != claimed.ProfileId);

            if (claimed != null && mismatches.Count == 0 && matchedDifferentProfile && bestScore >= 110)
            {
                bool fwMatchesOther = MatchesFirmwarePrefix(bestHwMatch, fw) && !MatchesFirmwarePrefix(claimed, fw);
                if (fwMatchesOther)
                {
                    mismatches.Add(string.Format("Firmware '{0}' belongs to {1}", fw, bestHwMatch.DisplayName));
                }
                else if (softDisplayMismatches.Count >= 2)
                {
                    mismatches.AddRange(softDisplayMismatches);
                }
            }

            bool isRealSpoof = mismatches.Count > 0 && (matchedDifferentProfile || hardSiliconMismatches.Count > 0 || hasDifferentKnownAdreno);

            if (isRealSpoof)
            {
                res.IsSpoofed = true;
                res.TrueOriginalProfile = bestHwMatch ?? WindowsMobileDeviceDb.CreateGenericFallback(sys);
                res.RunnerUpProfile = (secondMatch != null && secondMatch.ProfileId != res.TrueOriginalProfile.ProfileId)
                    ? secondMatch
                    : null;
                res.MismatchSummary = string.Join(" • ", mismatches);
                res.ConfidenceLabel = bestScore >= 140
                    ? "High (Silicon + GPU + Panel matched)"
                    : (bestScore >= 85 ? "Medium-High (Core + Panel matched)" : "Hardware mismatch confirmed");

                string origName = bestHwMatch != null
                    ? bestHwMatch.DisplayName
                    : string.Format("{0}-core {1} hardware", actualCores > 0 ? actualCores : 0, actualArmV8 ? "ARMv8" : "ARMv7");
                if (res.RunnerUpProfile != null)
                {
                    origName += " (or " + res.RunnerUpProfile.DisplayName + ")";
                }

                res.BannerHeadline = "REGISTRY SPOOF DETECTED";
                res.BannerDetail = string.Format(
                    "Registry reports \"{0} {1}\", but physical silicon & display match {2}.",
                    res.ReportedManufacturerString,
                    res.ReportedModelString,
                    origName);
            }
            else if (claimed != null)
            {
                // Genuine, unspoofed phone!
                res.IsSpoofed = false;
                res.TrueOriginalProfile = claimed;
                res.ConfidenceLabel = "Authentic (Registry matches physical hardware)";
            }
            else if (bestHwMatch != null && bestScore >= 95)
            {
                // Registry returned a generic/carrier RM code not in MatchTokens, identified via hardware fingerprint!
                res.IsSpoofed = false;
                res.TrueOriginalProfile = bestHwMatch;
                res.RunnerUpProfile = secondMatch;
                res.ConfidenceLabel = "Identified by physical hardware fingerprint";
            }
            else
            {
                res.IsSpoofed = false;
                res.TrueOriginalProfile = WindowsMobileDeviceDb.CreateGenericFallback(sys);
                res.ConfidenceLabel = "Live UWP / DXGI telemetry";
            }

            return res;
        }

        private static int ScoreHardwareCandidate(
            DeviceProfile p,
            int actualCores,
            bool isArm,
            bool actualArmV8,
            bool hasAdrenoString,
            string dxgiGpu,
            uint shortPx,
            uint longPx,
            double dpi,
            double inches,
            double storageGb,
            int estRamMb,
            string fw)
        {
            // Hard eliminators: CPU core count and ARMv7/ARMv8 silicon generation cannot disagree!
            if (actualCores > 0 && p.CoreCount != actualCores)
                return -100;

            if (isArm && p.IsArmV8Silicon != actualArmV8)
                return -100;

            // Only hard-eliminate on GPU if DXGI reported an incompatible Adreno family
            int score = 40; // Base score for matching core count + ARM generation
            if (hasAdrenoString && !string.IsNullOrEmpty(p.GpuToken))
            {
                string detectedGpuToken = ExtractKnownAdrenoModel(dxgiGpu);
                if (!string.IsNullOrEmpty(detectedGpuToken))
                {
                    if (string.Equals(detectedGpuToken, p.GpuToken, StringComparison.OrdinalIgnoreCase))
                        score += 70;
                    else if (AreGpuTokensCompatible(detectedGpuToken, p.GpuToken))
                        score += 55;
                    else
                        return -100;
                }
            }

            // Screen resolution match (soft penalty instead of hard-eliminate so Window.Bounds/DPI quirks never drop a valid phone)
            if (shortPx > 0 && longPx > 0 && p.ExpectedShortPixels > 0)
            {
                int ds = Math.Abs((int)shortPx - p.ExpectedShortPixels);
                int dl = Math.Abs((int)longPx - p.ExpectedLongPixels);
                if (ds <= 16 && dl <= 16)
                    score += 45;
                else if (ds <= 32 && IsLongEdgeCompatible(longPx, p.ExpectedLongPixels))
                    score += 34;
                else
                    score -= 10;
            }

            // Physical DPI match
            if (dpi > 50 && p.FallbackDpi > 50)
            {
                double dpiDiff = Math.Abs(dpi - p.FallbackDpi);
                if (dpiDiff <= 12) score += 30;
                else if (dpiDiff <= 28) score += 16;
                else if (dpiDiff > 65) score -= 35;
            }

            // Physical diagonal screen size match
            if (inches > 2.5 && p.FallbackScreenInches > 2.5)
            {
                double inDiff = Math.Abs(inches - p.FallbackScreenInches);
                if (inDiff <= 0.14) score += 25;
                else if (inDiff <= 0.28) score += 12;
                else if (inDiff > 0.45) score -= 30;
            }

            // Baseband / Nokia / Microsoft firmware prefix match (survives DeviceTargetingInfo spoofs!)
            if (MatchesFirmwarePrefix(p, fw))
            {
                score += 40;
            }

            // Internal flash capacity tier match (e.g. 8 GB vs 16 GB vs 32 GB vs 64 GB)
            if (storageGb > 1.0 && p.NominalStorageGB > 0)
            {
                // Usable partition is typically ~70%–93% of nominal eMMC size
                double ratio = storageGb / p.NominalStorageGB;
                if (ratio >= 0.55 && ratio <= 1.08)
                    score += 18;
                else if (storageGb > p.NominalStorageGB * 1.25)
                    score -= 12;
            }

            // Physical RAM tier match (512 MB vs 1 GB vs 2 GB vs 3 GB+)
            if (estRamMb > 0 && p.TotalRamMB > 0)
            {
                if (estRamMb == p.TotalRamMB)
                    score += 20;
                else if (Math.Abs(estRamMb - p.TotalRamMB) <= 512)
                    score += 6;
                else
                    score -= 15;
            }

            return score;
        }

        private static readonly string[] KnownAdrenoTokens =
        {
            "530", "430", "420", "418", "405", "330", "320", "305", "304", "302", "225"
        };

        private static string ExtractKnownAdrenoModel(string dxgiGpu)
        {
            if (string.IsNullOrWhiteSpace(dxgiGpu)) return null;
            foreach (var tok in KnownAdrenoTokens)
            {
                if (System.Text.RegularExpressions.Regex.IsMatch(dxgiGpu, @"\b" + tok + @"\b"))
                    return tok;
            }
            return null;
        }

        private static bool AreGpuTokensCompatible(string detectedToken, string profileToken)
        {
            if (string.Equals(detectedToken, profileToken, StringComparison.OrdinalIgnoreCase))
                return true;

            // Qualcomm unified Windows 10 Mobile WDDM drivers report the family name on some Lumias:
            // e.g. Lumia 950 (Adreno 418) can report "Adreno 430" via the unified Adreno 418/430 driver.
            bool bothAdreno4xxFlagship =
                (detectedToken == "418" || detectedToken == "420" || detectedToken == "430") &&
                (profileToken == "418" || profileToken == "420" || profileToken == "430");
            if (bothAdreno4xxFlagship)
                return true;

            // Low/mid-range Snapdragon 200/210/212/400 can share Adreno 30x driver strings.
            bool bothAdreno30x =
                (detectedToken == "302" || detectedToken == "304" || detectedToken == "305") &&
                (profileToken == "302" || profileToken == "304" || profileToken == "305");
            if (bothAdreno30x)
                return true;

            return false;
        }

        private static bool IsLongEdgeCompatible(uint actualLong, int expectedLong)
        {
            if (expectedLong <= 0 || actualLong == 0) return true;
            // On Windows 10 Mobile (especially 10586 with on-screen nav bar + status bar at 300%-400% scale),
            // Window.Bounds height can be up to ~18%-20% shorter than physical panel height (e.g. 2272 vs 2560 on Lumia 950).
            double minAllowed = expectedLong * 0.78;
            double maxAllowed = expectedLong + 32;
            return actualLong >= minAllowed && actualLong <= maxAllowed;
        }

        private static bool MatchesFirmwarePrefix(DeviceProfile p, string fw)
        {
            if (p == null || p.FirmwarePrefixes == null || string.IsNullOrWhiteSpace(fw))
                return false;

            foreach (var prefix in p.FirmwarePrefixes)
            {
                if (!string.IsNullOrEmpty(prefix) && fw.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static int EstimatePhysicalRamTierMb(SystemSnapshot sys)
        {
            // On Windows 10 Mobile, DXGI SharedSystemMemory and MemoryManager.AppMemoryUsageLimit
            // scale deterministically with physical RAM (512 MB, 1024 MB, 2048 MB, 3072 MB, 4096 MB).
            if (sys.DxgiGpu != null && sys.DxgiGpu.SharedSystemMemoryBytes > 0)
            {
                double sharedMb = sys.DxgiGpu.SharedSystemMemoryBytes / (1024.0 * 1024.0);
                // Qualcomm Windows 10 Mobile WDDM driver typically exposes ~50% of physical RAM as SharedSystemMemory
                if (sharedMb >= 1700) return 4096;
                if (sharedMb >= 1200) return 3072;
                if (sharedMb >= 750) return 2048;
                if (sharedMb >= 360) return 1024;
                if (sharedMb >= 150) return 512;
            }

            if (sys.AppMemoryLimitBytes > 0)
            {
                double limitMb = sys.AppMemoryLimitBytes / (1024.0 * 1024.0);
                // Standard Windows 10 Mobile foreground AppMemoryUsageLimit tiers:
                // 512 MB phone -> ~180–205 MB; 1 GB phone -> ~380–450 MB; 2 GB phone -> ~800–1024 MB; 3–4 GB -> 1500+ MB
                if (limitMb >= 1700) return 4096;
                if (limitMb >= 1150) return 3072;
                if (limitMb >= 600) return 2048;
                if (limitMb >= 260) return 1024;
                if (limitMb > 80) return 512;
            }

            return 0;
        }
    }
}
