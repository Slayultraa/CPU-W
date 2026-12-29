using System;
using System.Reflection;
using Windows.Foundation.Metadata;
using Windows.UI;

namespace CpuW.Services
{
    /// <summary>
    /// Safely configures Windows 10 Mobile specific UI APIs (StatusBar) via reflection
    /// so the solution compiles cleanly without a version-locked WindowsMobile SDK reference.
    /// </summary>
    public static class MobilePlatformHelper
    {
        public static void ApplyDarkStatusBar(Color backgroundColor, Color foregroundColor)
        {
            try
            {
                if (!ApiInformation.IsTypePresent("Windows.UI.ViewManagement.StatusBar"))
                    return;

                var statusBarType = Type.GetType("Windows.UI.ViewManagement.StatusBar, Windows, ContentType=WindowsRuntime");
                if (statusBarType == null) return;

                var getForCurrentView = statusBarType.GetRuntimeMethod("GetForCurrentView", Type.EmptyTypes);
                if (getForCurrentView == null) return;

                var statusBar = getForCurrentView.Invoke(null, null);
                if (statusBar == null) return;

                var bgProp = statusBarType.GetRuntimeProperty("BackgroundColor");
                if (bgProp != null) bgProp.SetValue(statusBar, backgroundColor);

                var opacityProp = statusBarType.GetRuntimeProperty("BackgroundOpacity");
                if (opacityProp != null) opacityProp.SetValue(statusBar, 1.0);

                var fgProp = statusBarType.GetRuntimeProperty("ForegroundColor");
                if (fgProp != null) fgProp.SetValue(statusBar, foregroundColor);
            }
            catch
            {
                // Ignore on Desktop / unsupported builds.
            }
        }
    }
}
