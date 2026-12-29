using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CpuW.Models;
using Windows.Foundation.Metadata;
using Windows.Graphics.Display;
using Windows.Storage;

namespace CpuW.Services
{
    public class DisplayStorageService
    {
        public async Task<DisplayStorageSnapshot> CollectAsync(DeviceProfile profile)
        {
            var snap = new DisplayStorageSnapshot();

            try
            {
                var display = DisplayInformation.GetForCurrentView();
                double scalePercent = (double)display.ResolutionScale;
                double rawScale = display.RawPixelsPerViewPixel;
                if (rawScale <= 0) rawScale = 1.0;

                uint rawW = 0;
                uint rawH = 0;
                if (ApiInformation.IsPropertyPresent("Windows.Graphics.Display.DisplayInformation", "ScreenWidthInRawPixels"))
                {
                    rawW = display.ScreenWidthInRawPixels;
                    rawH = display.ScreenHeightInRawPixels;
                }
                else
                {
                    // Windows 10 Mobile 10586 fallback: compute physical screen pixels from Window bounds * RawPixelsPerViewPixel
                    var bounds = Windows.UI.Xaml.Window.Current.Bounds;
                    if (bounds.Width > 0 && bounds.Height > 0)
                    {
                        rawW = (uint)Math.Round(bounds.Width * rawScale);
                        rawH = (uint)Math.Round(bounds.Height * rawScale);
                    }
                }

                if (rawW > 0 && rawH > 0)
                {
                    uint shortSide = Math.Min(rawW, rawH);
                    uint longSide = Math.Max(rawW, rawH);
                    snap.RawShortPixels = shortSide;
                    snap.RawLongPixels = longSide;
                    snap.ResolutionText = string.Format("{0} x {1} pixels", shortSide, longSide);
                    snap.EffectiveResolutionText = string.Format("{0:0} x {1:0} ep", shortSide / rawScale, longSide / rawScale);
                }
                else
                {
                    snap.ResolutionText = profile != null ? profile.FallbackResolution : "Unknown";
                    snap.EffectiveResolutionText = "N/A";
                }

                double dpiX = display.RawDpiX;
                double dpiY = display.RawDpiY;
                if (dpiX > 0)
                {
                    snap.RawDpi = dpiX;
                    snap.DensityText = string.Format("{0:0} dpi", dpiX);
                }
                else if (profile != null && profile.FallbackDpi > 0)
                {
                    snap.DensityText = string.Format("{0} dpi (DB)", profile.FallbackDpi);
                }
                else
                {
                    snap.DensityText = string.Format("{0:0} dpi (logical)", display.LogicalDpi);
                }

                double? diagonal = null;
                if (ApiInformation.IsPropertyPresent("Windows.Graphics.Display.DisplayInformation", "DiagonalSizeInInches"))
                {
                    diagonal = display.DiagonalSizeInInches;
                }

                if (diagonal.HasValue && diagonal.Value > 0.5)
                {
                    snap.PhysicalDiagonalInches = diagonal.Value;
                    snap.ScreenSizeText = string.Format("{0:0.00} inches", diagonal.Value);
                }
                else if (rawW > 0 && rawH > 0 && dpiX > 0 && dpiY > 0)
                {
                    double wIn = rawW / dpiX;
                    double hIn = rawH / dpiY;
                    double diag = Math.Sqrt(wIn * wIn + hIn * hIn);
                    snap.PhysicalDiagonalInches = diag;
                    snap.ScreenSizeText = string.Format("{0:0.00} inches", diag);
                }
                else if (profile != null && profile.FallbackScreenInches > 0)
                {
                    snap.ScreenSizeText = string.Format("{0:0.00} inches (DB)", profile.FallbackScreenInches);
                }
                else
                {
                    snap.ScreenSizeText = "Unknown";
                }

                snap.ScaleFactorText = string.Format("{0:0}% ({1:0.00}x)", scalePercent, rawScale);
                snap.OrientationText = display.CurrentOrientation.ToString();
                snap.RefreshRateHint = "60 Hz (nominal)";
            }
            catch
            {
                snap.ScreenSizeText = profile != null && profile.FallbackScreenInches > 0
                    ? string.Format("{0:0.00} inches", profile.FallbackScreenInches)
                    : "Unknown";
                snap.ResolutionText = profile != null ? profile.FallbackResolution : "Unknown";
                snap.DensityText = profile != null && profile.FallbackDpi > 0
                    ? profile.FallbackDpi + " dpi"
                    : "Unknown";
                snap.ScaleFactorText = "N/A";
                snap.OrientationText = "Portrait";
                snap.RefreshRateHint = "60 Hz (nominal)";
            }

            // Internal storage via UWP LocalFolder properties (guarded with a 1.5s timeout so storage I/O never stalls UI)
            try
            {
                var local = ApplicationData.Current.LocalFolder;
                var propTask = local.Properties.RetrievePropertiesAsync(new[] { "System.Capacity", "System.FreeSpace" }).AsTask();
                var finished = await Task.WhenAny(propTask, Task.Delay(1500));
                if (finished == propTask)
                {
                    var props = await propTask;
                    ulong capacity = ExtractUlong(props, "System.Capacity");
                    ulong free = ExtractUlong(props, "System.FreeSpace");
                    if (capacity > 0)
                    {
                        snap.HasInternalStorage = true;
                        snap.InternalTotalGB = capacity / (1024.0 * 1024.0 * 1024.0);
                        snap.InternalFreeGB = free / (1024.0 * 1024.0 * 1024.0);
                        snap.InternalFreePercent = (free * 100.0) / capacity;
                    }
                }
            }
            catch
            {
                snap.HasInternalStorage = false;
            }

            snap.HasSdCard = false;
            return snap;
        }

        private static ulong ExtractUlong(IDictionary<string, object> props, string key)
        {
            object val;
            if (props != null && props.TryGetValue(key, out val) && val != null)
            {
                return Convert.ToUInt64(val);
            }
            return 0;
        }
    }
}
