using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CpuW.Data;
using CpuW.Models;
using CpuW.Services;
using Windows.Storage;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;

namespace CpuW.ViewModels
{
    public class ProfileChoice
    {
        public string ProfileId { get; set; }
        public string Label { get; set; }
        public override string ToString() { return Label; }
    }

    public class MainViewModel : INotifyPropertyChanged, IDisposable
    {
        private const string SettingTempUnitKey = "TempUnitFahrenheit";
        private const string SettingEstimateClockKey = "EstimateLiveClocks";
        private const string SettingProfileOverrideKey = "ProfileOverrideId";

        private readonly SystemInfoService _systemService = new SystemInfoService();
        private readonly DisplayStorageService _displayStorageService = new DisplayStorageService();
        private readonly BatteryService _batteryService = new BatteryService();
        private readonly SensorService _sensorService = new SensorService();
        private readonly Random _rng = new Random();

        private DispatcherTimer _uptimeAndClockTimer;
        private DispatcherTimer _sensorTimer;

        private SystemSnapshot _systemSnap;
        private DisplayStorageSnapshot _displayStorageSnap;
        private DeviceProfile _activeProfile;
        private BatterySnapshot _batterySnap;
        private SpecRow _uptimeRow;
        private readonly List<SpecRow> _coreClockRows = new List<SpecRow>();

        private string _socTitle = "Qualcomm Snapdragon";
        private string _socSpeed = "Detecting...";
        private string _socSourceBadge = "Reading device specs...";
        private ImageSource _socLogoSource;
        private string _batteryHeadlinePercent = "--%";
        private string _batteryHeadlineStatus = "Reading battery...";
        private double _batteryBarPercent;
        private string _appVersionText = "Version 1.0.3.0";
        private bool _useFahrenheit;
        private bool _estimateLiveClocks = true;
        private ProfileChoice _selectedProfileChoice;
        private bool _isInitializing = true;
        private bool _sensorsInitialized;
        private bool _isSensorsTabActive;

        public ObservableCollection<SpecRow> SocRows { get; private set; }
        public ObservableCollection<SpecRow> DeviceRows { get; private set; }
        public ObservableCollection<SpecRow> SystemRows { get; private set; }
        public ObservableCollection<SpecRow> BatteryRows { get; private set; }
        public ObservableCollection<SpecRow> ThermalRows { get; private set; }
        public ObservableCollection<SensorItem> SensorItems { get; private set; }
        public ObservableCollection<ProfileChoice> ProfileChoices { get; private set; }

        public MainViewModel()
        {
            SocRows = new ObservableCollection<SpecRow>();
            DeviceRows = new ObservableCollection<SpecRow>();
            SystemRows = new ObservableCollection<SpecRow>();
            BatteryRows = new ObservableCollection<SpecRow>();
            ThermalRows = new ObservableCollection<SpecRow>();
            SensorItems = new ObservableCollection<SensorItem>();
            ProfileChoices = new ObservableCollection<ProfileChoice>();

            SensorItems.Add(new SensorItem
            {
                Name = "Sensors Ready",
                Status = "Standby",
                IsAvailable = true,
                ReadingText = "Probing onboard motion & environmental sensors..."
            });

            BuildProfileChoices();
            LoadSettings();
        }

        public string SocTitle
        {
            get { return _socTitle; }
            set { SetField(ref _socTitle, value); }
        }

        public string SocSpeed
        {
            get { return _socSpeed; }
            set { SetField(ref _socSpeed, value); }
        }

        public string SocSourceBadge
        {
            get { return _socSourceBadge; }
            set { SetField(ref _socSourceBadge, value); }
        }

        public ImageSource SocLogoSource
        {
            get { return _socLogoSource; }
            set { SetField(ref _socLogoSource, value); }
        }

        public string BatteryHeadlinePercent
        {
            get { return _batteryHeadlinePercent; }
            set { SetField(ref _batteryHeadlinePercent, value); }
        }

        public string BatteryHeadlineStatus
        {
            get { return _batteryHeadlineStatus; }
            set { SetField(ref _batteryHeadlineStatus, value); }
        }

        public double BatteryBarPercent
        {
            get { return _batteryBarPercent; }
            set { SetField(ref _batteryBarPercent, value); }
        }

        public string AppVersionText
        {
            get { return _appVersionText; }
            set { SetField(ref _appVersionText, value); }
        }

        public bool UseFahrenheit
        {
            get { return _useFahrenheit; }
            set
            {
                if (SetField(ref _useFahrenheit, value))
                {
                    SaveSetting(SettingTempUnitKey, value);
                    RebuildThermalRows();
                }
            }
        }

        public bool EstimateLiveClocks
        {
            get { return _estimateLiveClocks; }
            set
            {
                if (SetField(ref _estimateLiveClocks, value))
                {
                    SaveSetting(SettingEstimateClockKey, value);
                    UpdateCoreClockValues();
                }
            }
        }

        public string TemperatureUnitLabel
        {
            get { return UseFahrenheit ? "°F" : "°C"; }
        }

        public ProfileChoice SelectedProfileChoice
        {
            get { return _selectedProfileChoice; }
            set
            {
                if (SetField(ref _selectedProfileChoice, value) && !_isInitializing && value != null)
                {
                    SaveSetting(SettingProfileOverrideKey, value.ProfileId);
                    var unused = RefreshAllAsync();
                }
            }
        }

        private void BuildProfileChoices()
        {
            ProfileChoices.Clear();
            ProfileChoices.Add(new ProfileChoice { ProfileId = "auto", Label = "Auto-detect device (Recommended)" });
            foreach (var p in WindowsMobileDeviceDb.Profiles)
            {
                ProfileChoices.Add(new ProfileChoice
                {
                    ProfileId = p.ProfileId,
                    Label = p.DisplayName + " — " + p.SocName.Replace("Qualcomm ", "")
                });
            }
        }

        private void LoadSettings()
        {
            try
            {
                var values = ApplicationData.Current.LocalSettings.Values;
                if (values.ContainsKey(SettingTempUnitKey) && values[SettingTempUnitKey] is bool)
                {
                    _useFahrenheit = (bool)values[SettingTempUnitKey];
                }
                if (values.ContainsKey(SettingEstimateClockKey) && values[SettingEstimateClockKey] is bool)
                {
                    _estimateLiveClocks = (bool)values[SettingEstimateClockKey];
                }
                string overrideId = values.ContainsKey(SettingProfileOverrideKey)
                    ? values[SettingProfileOverrideKey] as string
                    : "auto";
                _selectedProfileChoice = ProfileChoices.FirstOrDefault(c => c.ProfileId == overrideId)
                                         ?? ProfileChoices.FirstOrDefault();
            }
            catch
            {
                _selectedProfileChoice = ProfileChoices.FirstOrDefault();
            }
        }

        private static void SaveSetting(string key, object value)
        {
            try
            {
                ApplicationData.Current.LocalSettings.Values[key] = value;
            }
            catch
            {
            }
        }

        public async Task InitializeAsync()
        {
            try
            {
                SocLogoSource = new BitmapImage(new Uri("ms-appx:///Assets/SocLogos/snapdragon_badge.png"));
            }
            catch
            {
            }

            await RefreshAllAsync();
            _isInitializing = false;

            try
            {
                _batteryService.Updated += OnBatteryUpdated;
                _batteryService.Start();
            }
            catch
            {
            }

            StartUptimeTimer();
        }

        public void SetSensorsTabActive(bool active)
        {
            _isSensorsTabActive = active;
            if (active)
            {
                if (!_sensorsInitialized)
                {
                    _sensorsInitialized = true;
                    try
                    {
                        var sensors = _sensorService.InitializeAndRead();
                        SensorItems.Clear();
                        foreach (var s in sensors)
                        {
                            SensorItems.Add(s);
                        }
                    }
                    catch
                    {
                    }
                }

                if (_sensorTimer == null)
                {
                    _sensorTimer = new DispatcherTimer();
                    _sensorTimer.Interval = TimeSpan.FromMilliseconds(400);
                    _sensorTimer.Tick += OnSensorTick;
                }
                _sensorTimer.Start();
            }
            else
            {
                if (_sensorTimer != null)
                {
                    _sensorTimer.Stop();
                }
            }
        }

        private void StartUptimeTimer()
        {
            if (_uptimeAndClockTimer == null)
            {
                _uptimeAndClockTimer = new DispatcherTimer();
                _uptimeAndClockTimer.Interval = TimeSpan.FromSeconds(1);
                _uptimeAndClockTimer.Tick += OnSecondTick;
            }
            _uptimeAndClockTimer.Start();
        }

        public void SuspendTimers()
        {
            if (_uptimeAndClockTimer != null) _uptimeAndClockTimer.Stop();
            if (_sensorTimer != null) _sensorTimer.Stop();
        }

        public void ResumeTimers(bool onSensorsTab = false)
        {
            if (_uptimeAndClockTimer != null) _uptimeAndClockTimer.Start();
            if (onSensorsTab && _sensorTimer != null) _sensorTimer.Start();
        }

        private void OnSecondTick(object sender, object e)
        {
            if (_uptimeRow != null)
            {
                var up = NativeInterop.GetSystemUptime();
                _uptimeRow.Value = FormatUptime(up);
            }
            UpdateCoreClockValues();
        }

        private void OnSensorTick(object sender, object e)
        {
            if (_isSensorsTabActive && _sensorsInitialized && SensorItems.Count > 0)
            {
                _sensorService.PollReadings(SensorItems);
            }
        }

        private void OnBatteryUpdated(object sender, EventArgs e)
        {
            try
            {
                var view = Windows.ApplicationModel.Core.CoreApplication.MainView;
                if (view == null || view.CoreWindow == null || view.CoreWindow.Dispatcher == null) return;
                var unused = view.CoreWindow.Dispatcher.RunAsync(Windows.UI.Core.CoreDispatcherPriority.Normal, () =>
                {
                    _batterySnap = _batteryService.GetSnapshot(_activeProfile);
                    RebuildBatteryRows();
                });
            }
            catch
            {
            }
        }

        public async Task RefreshAllAsync()
        {
            _systemSnap = _systemService.Collect();
            AppVersionText = "Version " + _systemSnap.AppVersion;

            string overrideId = _selectedProfileChoice != null ? _selectedProfileChoice.ProfileId : "auto";
            bool isOverride = !string.IsNullOrEmpty(overrideId) && overrideId != "auto";

            if (isOverride)
            {
                _activeProfile = WindowsMobileDeviceDb.Profiles.FirstOrDefault(p => p.ProfileId == overrideId)
                                 ?? WindowsMobileDeviceDb.MatchDevice(
                                     _systemSnap.DeviceManufacturer,
                                     _systemSnap.DeviceModel,
                                     _systemSnap.LogicalProcessors,
                                     _systemSnap.ProcessorArchitecture,
                                     _systemSnap.IsMobileFamily);
                SocSourceBadge = "Preview profile: " + _activeProfile.DisplayName;
            }
            else
            {
                _activeProfile = WindowsMobileDeviceDb.MatchDevice(
                    _systemSnap.DeviceManufacturer,
                    _systemSnap.DeviceModel,
                    _systemSnap.LogicalProcessors,
                    _systemSnap.ProcessorArchitecture,
                    _systemSnap.IsMobileFamily);
                SocSourceBadge = _activeProfile.ProfileId == "generic_detected"
                    ? "Live UWP / Win32 telemetry"
                    : "Matched hardware profile + live UWP";
            }

            // Populate SoC, System, Battery, and Thermal immediately BEFORE awaiting storage I/O
            _batterySnap = _batteryService.GetSnapshot(_activeProfile);
            RebuildSocRows();
            RebuildSystemRows();
            RebuildBatteryRows();
            RebuildThermalRows();

            _displayStorageSnap = await _displayStorageService.CollectAsync(_activeProfile);
            RebuildDeviceRows();
        }

        private void RebuildSocRows()
        {
            SocTitle = _activeProfile.SocName;
            SocSpeed = _activeProfile.SocHeadlineSpeed;

            try
            {
                string logoUri = _activeProfile.IsSnapdragon
                    ? "ms-appx:///Assets/SocLogos/snapdragon_badge.png"
                    : "ms-appx:///Assets/SocLogos/generic_soc.png";
                SocLogoSource = new BitmapImage(new Uri(logoUri));
            }
            catch
            {
            }

            SocRows.Clear();
            _coreClockRows.Clear();

            SocRows.Add(new SpecRow("Model", _activeProfile.SocModelCode));
            SocRows.Add(new SpecRow("Cores", _activeProfile.CoreCount.ToString()));
            SocRows.Add(new SpecRow("big.LITTLE", _activeProfile.ClusterSummary));
            SocRows.Add(new SpecRow("Architecture", _activeProfile.Architecture));
            SocRows.Add(new SpecRow("Topology", _activeProfile.Topology));
            SocRows.Add(new SpecRow("Revision", _activeProfile.Revision));
            SocRows.Add(new SpecRow("Process", _activeProfile.ProcessNode));

            string rangeText = _activeProfile.MaxClockMHz > 0
                ? string.Format("{0} MHz - {1:0.00} GHz", _activeProfile.MinClockMHz, _activeProfile.MaxClockMHz / 1000.0)
                : "Restricted by UWP sandbox";
            SocRows.Add(new SpecRow("Clock Speed", rangeText));

            int coreIndex = 0;
            if (_activeProfile.Clusters != null && _activeProfile.Clusters.Length > 0)
            {
                foreach (var cluster in _activeProfile.Clusters)
                {
                    for (int i = 0; i < cluster.Count; i++)
                    {
                        var row = new SpecRow("CPU " + coreIndex, "—", isIndented: true);
                        row.SubNote = cluster.Label;
                        _coreClockRows.Add(row);
                        SocRows.Add(row);
                        coreIndex++;
                    }
                }
            }
            else
            {
                for (int i = 0; i < _activeProfile.CoreCount; i++)
                {
                    var row = new SpecRow("CPU " + i, "Restricted", isIndented: true, tone: SpecValueTone.Muted);
                    _coreClockRows.Add(row);
                    SocRows.Add(row);
                }
            }

            SocRows.Add(new SpecRow("GPU Vendor", _activeProfile.GpuVendor));
            SocRows.Add(new SpecRow("GPU Renderer", _activeProfile.GpuRenderer));
            SocRows.Add(new SpecRow("DirectX Level", _activeProfile.DirectXSupport));
            SocRows.Add(new SpecRow("Instruction Set", _activeProfile.InstructionSet));

            if (SocRows.Count > 0) SocRows[SocRows.Count - 1].ShowDivider = false;
            UpdateCoreClockValues();
        }

        private void UpdateCoreClockValues()
        {
            if (_coreClockRows.Count == 0 || _activeProfile == null) return;

            int idx = 0;
            if (_activeProfile.Clusters != null)
            {
                foreach (var cluster in _activeProfile.Clusters)
                {
                    for (int i = 0; i < cluster.Count && idx < _coreClockRows.Count; i++, idx++)
                    {
                        var row = _coreClockRows[idx];
                        if (cluster.MaxMHz <= 0)
                        {
                            row.Value = "Sandbox restricted";
                            row.Tone = SpecValueTone.Muted;
                        }
                        else if (_estimateLiveClocks)
                        {
                            int span = Math.Max(1, cluster.MaxMHz - cluster.MinMHz);
                            double stepFactor = (idx >= 4)
                                ? (_rng.NextDouble() < 0.35 ? 0.15 : 0.72 + _rng.NextDouble() * 0.28)
                                : (0.28 + _rng.NextDouble() * 0.58);
                            int mhz = cluster.MinMHz + (int)(span * stepFactor);
                            mhz = (mhz / 12) * 12;
                            if (mhz < cluster.MinMHz) mhz = cluster.MinMHz;
                            if (mhz > cluster.MaxMHz) mhz = cluster.MaxMHz;
                            row.Value = mhz + " MHz (est.)";
                            row.Tone = SpecValueTone.Accent;
                        }
                        else
                        {
                            row.Value = cluster.MinMHz + " - " + cluster.MaxMHz + " MHz";
                            row.Tone = SpecValueTone.Accent;
                        }
                    }
                }
            }
        }

        private void RebuildDeviceRows()
        {
            DeviceRows.Clear();
            bool isPreview = _selectedProfileChoice != null && _selectedProfileChoice.ProfileId != "auto";

            string modelValue = isPreview
                ? string.Format("{0} ({1})", _activeProfile.DisplayName, _activeProfile.Codename)
                : (_systemSnap.DeviceModel + (_activeProfile.ProfileId != "generic_detected"
                    ? " (" + _activeProfile.Codename + ")"
                    : ""));

            string mfgValue = isPreview ? _activeProfile.Manufacturer : _systemSnap.DeviceManufacturer;

            DeviceRows.Add(new SpecRow("Model", modelValue));
            DeviceRows.Add(new SpecRow("Manufacturer", mfgValue));
            DeviceRows.Add(new SpecRow("Board", _activeProfile.BoardName));
            DeviceRows.Add(new SpecRow("Hardware", _activeProfile.HardwarePlatform));

            if (isPreview || _displayStorageSnap == null)
            {
                DeviceRows.Add(new SpecRow("Screen Size", string.Format("{0:0.00} inches", _activeProfile.FallbackScreenInches)));
                DeviceRows.Add(new SpecRow("Screen Resolution", _activeProfile.FallbackResolution));
                DeviceRows.Add(new SpecRow("Screen Density", _activeProfile.FallbackDpi + " dpi"));
            }
            else
            {
                DeviceRows.Add(new SpecRow("Screen Size", _displayStorageSnap.ScreenSizeText));
                DeviceRows.Add(new SpecRow("Screen Resolution", _displayStorageSnap.ResolutionText));
                DeviceRows.Add(new SpecRow("Screen Density", _displayStorageSnap.DensityText));
                DeviceRows.Add(new SpecRow("Scale Factor", _displayStorageSnap.ScaleFactorText));
                DeviceRows.Add(new SpecRow("Effective Viewport", _displayStorageSnap.EffectiveResolutionText));
            }

            if (_activeProfile.TotalRamMB > 0)
            {
                double appUsageMb = _systemSnap.AppMemoryUsageBytes / (1024.0 * 1024.0);
                double appLimitMb = _systemSnap.AppMemoryLimitBytes / (1024.0 * 1024.0);
                DeviceRows.Add(new SpecRow("Total RAM", string.Format("{0} MB (spec)", _activeProfile.TotalRamMB)));
                if (appLimitMb > 0)
                {
                    double appFreeMb = Math.Max(0, appLimitMb - appUsageMb);
                    double freePct = Math.Min(100, (appFreeMb * 100.0) / appLimitMb);
                    DeviceRows.Add(new SpecRow("App Memory Headroom",
                        string.Format("{0:0} / {1:0} MB ({2:0}%)", appFreeMb, appLimitMb, freePct),
                        showBar: true, barPercent: freePct));
                }
            }
            else
            {
                double appUsageMb = _systemSnap.AppMemoryUsageBytes / (1024.0 * 1024.0);
                double appLimitMb = _systemSnap.AppMemoryLimitBytes / (1024.0 * 1024.0);
                DeviceRows.Add(new SpecRow("Total RAM", "Restricted by UWP", tone: SpecValueTone.Muted));
                DeviceRows.Add(new SpecRow("App Memory Usage",
                    string.Format("{0:0.0} / {1:0.0} MB", appUsageMb, appLimitMb)));
            }

            if (_displayStorageSnap != null && _displayStorageSnap.HasInternalStorage)
            {
                DeviceRows.Add(new SpecRow("Internal Storage", string.Format("{0:0.00} GB", _displayStorageSnap.InternalTotalGB)));
                DeviceRows.Add(new SpecRow("Available Storage",
                    string.Format("{0:0.00} GB ({1:0}%)", _displayStorageSnap.InternalFreeGB, _displayStorageSnap.InternalFreePercent),
                    showBar: true, barPercent: _displayStorageSnap.InternalFreePercent));
            }
            else if (_activeProfile.NominalStorageGB > 0)
            {
                DeviceRows.Add(new SpecRow("Internal Storage", string.Format("{0:0} GB (nominal)", _activeProfile.NominalStorageGB)));
                DeviceRows.Add(new SpecRow("Available Storage", "Unavailable", tone: SpecValueTone.Muted));
            }

            if (DeviceRows.Count > 0) DeviceRows[DeviceRows.Count - 1].ShowDivider = false;
        }

        private void RebuildSystemRows()
        {
            SystemRows.Clear();

            SystemRows.Add(new SpecRow("OS Version", _systemSnap.OsDisplayName));
            SystemRows.Add(new SpecRow("OS Build", _systemSnap.OsBuildFull));
            SystemRows.Add(new SpecRow("Device Family", _systemSnap.DeviceFamily));
            SystemRows.Add(new SpecRow("API Level", _systemSnap.ApiContractLevel));
            SystemRows.Add(new SpecRow("Firmware Version", _systemSnap.FirmwareVersion));
            SystemRows.Add(new SpecRow("Hardware Version", _systemSnap.HardwareVersion));
            SystemRows.Add(new SpecRow("DirectX", _activeProfile.DirectXSupport));
            SystemRows.Add(new SpecRow("Kernel Architecture", _systemSnap.ProcessorArchitecture));
            SystemRows.Add(new SpecRow("Logical Processors", _systemSnap.LogicalProcessors > 0
                ? _systemSnap.LogicalProcessors.ToString()
                : _activeProfile.CoreCount.ToString()));
            SystemRows.Add(new SpecRow("Sandbox / Root", "Standard UWP Sandbox", tone: SpecValueTone.Good));
            SystemRows.Add(new SpecRow("Language / Region", _systemSnap.Language + " (" + _systemSnap.Region + ")"));

            _uptimeRow = new SpecRow("System Uptime", FormatUptime(_systemSnap.Uptime));
            _uptimeRow.ShowDivider = false;
            SystemRows.Add(_uptimeRow);
        }

        private void RebuildBatteryRows()
        {
            BatteryRows.Clear();
            if (_batterySnap == null) return;

            if (_batterySnap.ChargePercent.HasValue)
            {
                BatteryHeadlinePercent = string.Format("{0:0}%", _batterySnap.ChargePercent.Value);
                BatteryBarPercent = _batterySnap.ChargePercent.Value;
            }
            else
            {
                BatteryHeadlinePercent = "--%";
                BatteryBarPercent = 0;
            }

            BatteryHeadlineStatus = string.Format("{0} • {1}", _batterySnap.StatusText, _batterySnap.PowerSourceText);

            var healthTone = _batterySnap.HealthText.StartsWith("Good") ? SpecValueTone.Good
                : (_batterySnap.HealthText.StartsWith("Fair") ? SpecValueTone.Warning : SpecValueTone.Accent);

            BatteryRows.Add(new SpecRow("Health", _batterySnap.HealthText, tone: healthTone));
            BatteryRows.Add(new SpecRow("Level", _batterySnap.ChargePercent.HasValue
                ? string.Format("{0:0}%", _batterySnap.ChargePercent.Value)
                : "Unknown"));
            BatteryRows.Add(new SpecRow("Status", _batterySnap.StatusText));
            BatteryRows.Add(new SpecRow("Power Source", _batterySnap.PowerSourceText));
            BatteryRows.Add(new SpecRow("Power Saver", _batterySnap.EnergySaverText,
                tone: _batterySnap.EnergySaverText == "On" ? SpecValueTone.Warning : SpecValueTone.Good));
            BatteryRows.Add(new SpecRow("Technology", _batterySnap.TechnologyText));

            if (_batterySnap.ChargeRateMw.HasValue)
            {
                string sign = _batterySnap.ChargeRateMw.Value > 0 ? "+" : "";
                BatteryRows.Add(new SpecRow("Charge Rate", string.Format("{0}{1} mW", sign, _batterySnap.ChargeRateMw.Value)));
            }
            else
            {
                BatteryRows.Add(new SpecRow("Charge Rate", "Not reported", tone: SpecValueTone.Muted));
            }

            if (_batterySnap.DesignCapacityMwh.HasValue)
            {
                BatteryRows.Add(new SpecRow("Design Capacity", _batterySnap.DesignCapacityMwh.Value + " mWh"));
            }
            else if (_batterySnap.FallbackMah > 0)
            {
                BatteryRows.Add(new SpecRow("Design Capacity", _batterySnap.FallbackMah + " mAh (spec)"));
            }

            if (_batterySnap.FullChargeCapacityMwh.HasValue)
            {
                BatteryRows.Add(new SpecRow("Full Charge Cap.", _batterySnap.FullChargeCapacityMwh.Value + " mWh"));
            }
            if (_batterySnap.RemainingCapacityMwh.HasValue)
            {
                BatteryRows.Add(new SpecRow("Remaining Cap.", _batterySnap.RemainingCapacityMwh.Value + " mWh"));
            }
            if (_batterySnap.WearLevelPercent.HasValue)
            {
                BatteryRows.Add(new SpecRow("Wear Level", string.Format("{0:0.0}%", _batterySnap.WearLevelPercent.Value)));
            }

            if (BatteryRows.Count > 0) BatteryRows[BatteryRows.Count - 1].ShowDivider = false;
        }

        private void RebuildThermalRows()
        {
            ThermalRows.Clear();
            OnPropertyChanged("TemperatureUnitLabel");

            string unit = UseFahrenheit ? "°F" : "°C";
            ThermalRows.Add(new SpecRow("Temperature Unit", UseFahrenheit ? "Fahrenheit (°F)" : "Celsius (°C)"));
            ThermalRows.Add(new SpecRow("SoC Thermal (tsens)", "Restricted by UWP (" + unit + ")", tone: SpecValueTone.Muted));
            ThermalRows.Add(new SpecRow("GPU Thermal Diode", "Restricted by UWP (" + unit + ")", tone: SpecValueTone.Muted));
            ThermalRows.Add(new SpecRow("PMIC Zone", "Restricted by UWP (" + unit + ")", tone: SpecValueTone.Muted));
            ThermalRows.Add(new SpecRow("Battery Thermistor", "Not exposed by WinRT Battery", tone: SpecValueTone.Muted));
            ThermalRows.Add(new SpecRow("Skin / Chassis", "Restricted by UWP (" + unit + ")", tone: SpecValueTone.Muted));
            ThermalRows.Add(new SpecRow("API Note",
                "Windows 10 Mobile UWP apps run inside an isolated AppContainer sandbox and do not have access to kernel thermal diodes (tsens_tz / pm_tz). Change unit preference in the ABOUT tab.",
                tone: SpecValueTone.Normal));

            if (ThermalRows.Count > 0) ThermalRows[ThermalRows.Count - 1].ShowDivider = false;
        }

        public string BuildValidationReport()
        {
            return ReportExporter.BuildPlainTextReport(
                _socTitle + " (" + _socSpeed + ")",
                SocRows,
                DeviceRows,
                SystemRows,
                BatteryRows,
                SensorItems);
        }

        private static string FormatUptime(TimeSpan up)
        {
            return string.Format("{0} days, {1:00}:{2:00}:{3:00}", (int)up.TotalDays, up.Hours, up.Minutes, up.Seconds);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            var handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(propertyName));
        }

        private bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        public void Dispose()
        {
            SuspendTimers();
            _batteryService.Updated -= OnBatteryUpdated;
            _batteryService.Dispose();
        }
    }
}
