using System;
using CpuW.Models;
using Windows.Devices.Power;
using Windows.Foundation;
using Windows.System.Power;

namespace CpuW.Services
{
    public class BatteryService : IDisposable
    {
        private Battery _battery;
        private TypedEventHandler<Battery, object> _reportHandler;

        public event EventHandler Updated;

        public void Start()
        {
            try
            {
                _battery = Battery.AggregateBattery;
                _reportHandler = (s, e) =>
                {
                    var h = Updated;
                    if (h != null) h(this, EventArgs.Empty);
                };
                _battery.ReportUpdated += _reportHandler;
                PowerManager.EnergySaverStatusChanged += OnPowerManagerChanged;
                PowerManager.PowerSupplyStatusChanged += OnPowerManagerChanged;
                PowerManager.RemainingChargePercentChanged += OnPowerManagerChanged;
            }
            catch
            {
                // Ignore if battery API unavailable.
            }
        }

        private void OnPowerManagerChanged(object sender, object e)
        {
            var h = Updated;
            if (h != null) h(this, EventArgs.Empty);
        }

        public BatterySnapshot GetSnapshot(DeviceProfile profile)
        {
            var snap = new BatterySnapshot
            {
                FallbackMah = profile != null ? profile.BatteryDesignMah : 0,
                TechnologyText = profile != null && !string.IsNullOrEmpty(profile.BatteryTech) ? profile.BatteryTech : "Li-Ion"
            };

            try
            {
                var battery = _battery ?? Battery.AggregateBattery;
                var report = battery.GetReport();

                snap.StatusText = FormatBatteryStatus(report.Status);
                snap.HasBattery = report.Status != BatteryStatus.NotPresent;

                snap.ChargeRateMw = report.ChargeRateInMilliwatts;
                snap.DesignCapacityMwh = report.DesignCapacityInMilliwattHours;
                snap.FullChargeCapacityMwh = report.FullChargeCapacityInMilliwattHours;
                snap.RemainingCapacityMwh = report.RemainingCapacityInMilliwattHours;

                if (report.RemainingCapacityInMilliwattHours.HasValue &&
                    report.FullChargeCapacityInMilliwattHours.HasValue &&
                    report.FullChargeCapacityInMilliwattHours.Value > 0)
                {
                    snap.ChargePercent = Math.Max(0, Math.Min(100,
                        (report.RemainingCapacityInMilliwattHours.Value * 100.0) /
                        report.FullChargeCapacityInMilliwattHours.Value));
                }
                else
                {
                    snap.ChargePercent = PowerManager.RemainingChargePercent;
                }

                if (report.DesignCapacityInMilliwattHours.HasValue &&
                    report.FullChargeCapacityInMilliwattHours.HasValue &&
                    report.DesignCapacityInMilliwattHours.Value > 0)
                {
                    double healthRatio = (report.FullChargeCapacityInMilliwattHours.Value * 100.0) /
                                         report.DesignCapacityInMilliwattHours.Value;
                    double wear = Math.Max(0, 100.0 - healthRatio);
                    snap.WearLevelPercent = wear;

                    if (healthRatio >= 85) snap.HealthText = string.Format("Good ({0:0}%)", Math.Min(100, healthRatio));
                    else if (healthRatio >= 65) snap.HealthText = string.Format("Fair ({0:0}%)", healthRatio);
                    else snap.HealthText = string.Format("Degraded ({0:0}%)", healthRatio);
                }
                else
                {
                    snap.HealthText = snap.HasBattery ? "Good" : "No Battery";
                }
            }
            catch
            {
                snap.HasBattery = false;
                snap.HealthText = "Unavailable";
                snap.StatusText = "Unknown";
            }

            try
            {
                snap.PowerSourceText = FormatPowerSupply(PowerManager.PowerSupplyStatus);
                snap.EnergySaverText = PowerManager.EnergySaverStatus == EnergySaverStatus.On ? "On" : "Off";
                if (!snap.ChargePercent.HasValue)
                {
                    snap.ChargePercent = PowerManager.RemainingChargePercent;
                }
            }
            catch
            {
                snap.PowerSourceText = "Unknown";
                snap.EnergySaverText = "Unknown";
            }

            return snap;
        }

        private static string FormatBatteryStatus(BatteryStatus status)
        {
            switch (status)
            {
                case BatteryStatus.Charging: return "Charging";
                case BatteryStatus.Discharging: return "Discharging";
                case BatteryStatus.Idle: return "Idle / Full";
                case BatteryStatus.NotPresent: return "Not Present";
                default: return "Unknown";
            }
        }

        private static string FormatPowerSupply(PowerSupplyStatus status)
        {
            switch (status)
            {
                case PowerSupplyStatus.Adequate: return "AC / Fast Charger";
                case PowerSupplyStatus.Inadequate: return "USB / Low Power";
                case PowerSupplyStatus.NotPresent: return "Battery (Unplugged)";
                default: return "Unknown";
            }
        }

        public void Dispose()
        {
            try
            {
                if (_battery != null && _reportHandler != null)
                {
                    _battery.ReportUpdated -= _reportHandler;
                }
                PowerManager.EnergySaverStatusChanged -= OnPowerManagerChanged;
                PowerManager.PowerSupplyStatusChanged -= OnPowerManagerChanged;
                PowerManager.RemainingChargePercentChanged -= OnPowerManagerChanged;
            }
            catch
            {
            }
        }
    }
}
