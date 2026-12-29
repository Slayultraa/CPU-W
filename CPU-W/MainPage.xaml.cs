using System;
using CpuW.ViewModels;
using Windows.ApplicationModel.DataTransfer;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace CpuW
{
    public sealed partial class MainPage : Page
    {
        public MainViewModel ViewModel { get; private set; }
        private string _pendingShareReport;
        private DispatcherTimer _toastTimer;
        private bool _hasInitializedTelemetry;

        public MainPage()
        {
            InitializeComponent();
            ViewModel = new MainViewModel();
            DataContext = ViewModel;

            Loaded += OnPageLoaded;
        }

        private void OnPageLoaded(object sender, RoutedEventArgs e)
        {
            var app = Application.Current as App;
            if (app != null)
            {
                app.MarkContentReady();
            }

            if (_hasInitializedTelemetry)
                return;

            _hasInitializedTelemetry = true;

            // Yield until AFTER the first frame renders and dismisses the Windows 10 Mobile splash screen
            var unused = Dispatcher.RunAsync(CoreDispatcherPriority.Low, async () =>
            {
                try
                {
                    await ViewModel.InitializeAsync();
                }
                catch (Exception ex)
                {
                    ShowToast("Init warning: " + ex.Message);
                }
            });
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            try
            {
                DataTransferManager.GetForCurrentView().DataRequested += OnShareDataRequested;
            }
            catch
            {
            }
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            try
            {
                DataTransferManager.GetForCurrentView().DataRequested -= OnShareDataRequested;
            }
            catch
            {
            }
            ViewModel.SuspendTimers();
        }

        private void OnPivotSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ViewModel == null || MainPivot == null) return;
            // Index 5 is SENSORS — initialize and poll hardware sensors only while viewing the SENSORS tab
            bool isSensorsTab = MainPivot.SelectedIndex == 5;
            ViewModel.SetSensorsTabActive(isSensorsTab);
        }

        public void HandleSuspending()
        {
            ViewModel.SuspendTimers();
        }

        public void HandleResuming()
        {
            ViewModel.ResumeTimers(MainPivot != null && MainPivot.SelectedIndex == 5);
        }

        private async void OnRefreshClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                await ViewModel.RefreshAllAsync();
                ShowToast("Specs refreshed");
            }
            catch (Exception ex)
            {
                ShowToast("Refresh warning: " + ex.Message);
            }
        }

        private void OnCopyReportClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                string report = ViewModel.BuildValidationReport();
                var dp = new DataPackage();
                dp.SetText(report);
                Clipboard.SetContent(dp);
                ShowToast("Validation report copied to clipboard");
            }
            catch
            {
                ShowToast("Could not copy report");
            }
        }

        private void OnShareReportClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                _pendingShareReport = ViewModel.BuildValidationReport();
                DataTransferManager.ShowShareUI();
            }
            catch
            {
                ShowToast("Share unavailable on this build");
            }
        }

        private void OnShareDataRequested(DataTransferManager sender, DataRequestedEventArgs args)
        {
            var data = args.Request.Data;
            data.Properties.Title = "CPU-W Hardware Validation Report";
            data.Properties.Description = "Device specs captured by CPU-W for Windows 10 Mobile";
            data.SetText(_pendingShareReport ?? ViewModel.BuildValidationReport());
        }

        private async void OnValidateClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                string report = ViewModel.BuildValidationReport();
                var scroll = new ScrollViewer
                {
                    MaxHeight = 360,
                    Content = new TextBlock
                    {
                        Text = report,
                        FontFamily = new Windows.UI.Xaml.Media.FontFamily("Consolas"),
                        FontSize = 11.5,
                        TextWrapping = TextWrapping.Wrap
                    }
                };

                var dialog = new ContentDialog
                {
                    Title = "CPU-W Validation Report",
                    Content = scroll,
                    PrimaryButtonText = "Copy",
                    SecondaryButtonText = "Close"
                };

                var result = await dialog.ShowAsync();
                if (result == ContentDialogResult.Primary)
                {
                    OnCopyReportClicked(this, new RoutedEventArgs());
                }
            }
            catch
            {
                OnCopyReportClicked(this, new RoutedEventArgs());
            }
        }

        private void OnToggleTempUnitClicked(object sender, RoutedEventArgs e)
        {
            ViewModel.UseFahrenheit = !ViewModel.UseFahrenheit;
            ShowToast("Temperature unit: " + ViewModel.TemperatureUnitLabel);
        }

        private void OnHideSpoofBannerClicked(object sender, RoutedEventArgs e)
        {
            ViewModel.ShowSpoofBanner = false;
            ShowToast("Spoof banner hidden (re-enable in ABOUT)");
        }

        private void OnToggleSpoofBannerClicked(object sender, RoutedEventArgs e)
        {
            ViewModel.ShowSpoofBanner = !ViewModel.ShowSpoofBanner;
            ShowToast(ViewModel.ShowSpoofBanner ? "Spoof banner shown" : "Spoof banner hidden");
        }

        private void OnOpenAboutClicked(object sender, RoutedEventArgs e)
        {
            MainPivot.SelectedIndex = 6;
        }

        private void ShowToast(string message)
        {
            ToastText.Text = message;
            ToastBanner.Visibility = Visibility.Visible;

            if (_toastTimer == null)
            {
                _toastTimer = new DispatcherTimer();
                _toastTimer.Interval = TimeSpan.FromSeconds(2.2);
                _toastTimer.Tick += (s, args) =>
                {
                    ToastBanner.Visibility = Visibility.Collapsed;
                    _toastTimer.Stop();
                };
            }
            _toastTimer.Stop();
            _toastTimer.Start();
        }
    }
}
