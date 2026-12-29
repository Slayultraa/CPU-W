using System;
using CpuW.Services;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.UI;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

namespace CpuW
{
    sealed partial class App : Application
    {
        private bool _hasRenderedContent;

        public App()
        {
            InitializeComponent();
            Suspending += OnSuspending;
            Resuming += OnResuming;
            UnhandledException += OnUnhandledException;
        }

        public void MarkContentReady()
        {
            _hasRenderedContent = true;
        }

        private void OnUnhandledException(object sender, Windows.UI.Xaml.UnhandledExceptionEventArgs e)
        {
            e.Handled = true;
            if (!_hasRenderedContent)
            {
                ShowFallbackDiagnosticScreen("Startup Exception", e.Message + "\n\n" + (e.Exception != null ? e.Exception.ToString() : ""));
            }
        }

        protected override void OnLaunched(LaunchActivatedEventArgs e)
        {
            try
            {
                Frame rootFrame = Window.Current.Content as Frame;
                if (rootFrame == null)
                {
                    rootFrame = new Frame();
                    rootFrame.Background = new SolidColorBrush(Color.FromArgb(255, 18, 18, 18));
                    rootFrame.NavigationFailed += OnNavigationFailed;
                    Window.Current.Content = rootFrame;
                }

                if (rootFrame.Content == null)
                {
                    rootFrame.Navigate(typeof(MainPage), e != null ? e.Arguments : null);
                }

                Window.Current.Activate();
                ConfigureWindowChrome();
            }
            catch (Exception ex)
            {
                ShowFallbackDiagnosticScreen("Launch Error", ex.ToString());
            }
        }

        private void ShowFallbackDiagnosticScreen(string title, string details)
        {
            try
            {
                var panel = new StackPanel { Padding = new Thickness(18, 28, 18, 28) };
                panel.Children.Add(new TextBlock
                {
                    Text = "CPU-W — " + title,
                    Foreground = new SolidColorBrush(Color.FromArgb(255, 255, 64, 64)),
                    FontSize = 18,
                    Margin = new Thickness(0, 0, 0, 12)
                });
                panel.Children.Add(new TextBlock
                {
                    Text = details ?? "Unknown error",
                    Foreground = new SolidColorBrush(Colors.White),
                    FontSize = 12.5,
                    TextWrapping = TextWrapping.Wrap
                });

                var scroll = new ScrollViewer
                {
                    Background = new SolidColorBrush(Color.FromArgb(255, 18, 18, 18)),
                    Content = panel
                };

                Window.Current.Content = scroll;
                Window.Current.Activate();
                _hasRenderedContent = true;
            }
            catch
            {
            }
        }

        private void ConfigureWindowChrome()
        {
            var headerBg = Color.FromArgb(255, 27, 27, 27);      // #1B1B1B
            var fgWhite = Color.FromArgb(255, 240, 240, 240);    // #F0F0F0
            var redHover = Color.FromArgb(255, 213, 0, 0);       // #D50000 Bright Red hover

            MobilePlatformHelper.ApplyDarkStatusBar(headerBg, fgWhite);

            try
            {
                var titleBar = ApplicationView.GetForCurrentView().TitleBar;
                titleBar.BackgroundColor = headerBg;
                titleBar.ForegroundColor = fgWhite;
                titleBar.InactiveBackgroundColor = headerBg;
                titleBar.InactiveForegroundColor = Colors.Gray;
                titleBar.ButtonBackgroundColor = headerBg;
                titleBar.ButtonForegroundColor = fgWhite;
                titleBar.ButtonHoverBackgroundColor = redHover;
                titleBar.ButtonHoverForegroundColor = Colors.White;
                titleBar.ButtonInactiveBackgroundColor = headerBg;
            }
            catch
            {
            }
        }

        private void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            e.Handled = true;
            ShowFallbackDiagnosticScreen(
                "Navigation Failed (" + (e.SourcePageType != null ? e.SourcePageType.Name : "Page") + ")",
                e.Exception != null ? e.Exception.ToString() : "Navigation failed without exception details.");
        }

        private void OnSuspending(object sender, SuspendingEventArgs e)
        {
            var deferral = e.SuspendingOperation.GetDeferral();
            try
            {
                var frame = Window.Current.Content as Frame;
                var page = frame != null ? frame.Content as MainPage : null;
                if (page != null)
                {
                    page.HandleSuspending();
                }
            }
            catch
            {
            }
            deferral.Complete();
        }

        private void OnResuming(object sender, object e)
        {
            try
            {
                var frame = Window.Current.Content as Frame;
                var page = frame != null ? frame.Content as MainPage : null;
                if (page != null)
                {
                    page.HandleResuming();
                }
            }
            catch
            {
            }
        }
    }
}
