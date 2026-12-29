using System;
using System.Collections.Generic;
using CpuW.Models;
using Windows.Devices.Sensors;

namespace CpuW.Services
{
    public class SensorService
    {
        private Accelerometer _accel;
        private Gyrometer _gyro;
        private Magnetometer _mag;
        private Compass _compass;
        private Inclinometer _inclinometer;
        private LightSensor _light;
        private Barometer _barometer;
        private ProximitySensor _proximity;
        private OrientationSensor _orientation;

        public IList<SensorItem> InitializeAndRead()
        {
            var items = new List<SensorItem>();

            try { _accel = Accelerometer.GetDefault(); } catch { }
            items.Add(new SensorItem
            {
                Name = "Accelerometer",
                Vendor = "Windows.Devices.Sensors",
                IsAvailable = _accel != null,
                Status = _accel != null ? "Active" : "Not present",
                ReadingText = _accel != null ? "Reading..." : "Unavailable on this device"
            });

            try { _gyro = Gyrometer.GetDefault(); } catch { }
            items.Add(new SensorItem
            {
                Name = "Gyrometer",
                Vendor = "Windows.Devices.Sensors",
                IsAvailable = _gyro != null,
                Status = _gyro != null ? "Active" : "Not present",
                ReadingText = _gyro != null ? "Reading..." : "Unavailable on this device"
            });

            try { _mag = Magnetometer.GetDefault(); } catch { }
            items.Add(new SensorItem
            {
                Name = "Magnetometer",
                Vendor = "Windows.Devices.Sensors",
                IsAvailable = _mag != null,
                Status = _mag != null ? "Active" : "Not present",
                ReadingText = _mag != null ? "Reading..." : "Unavailable on this device"
            });

            try { _compass = Compass.GetDefault(); } catch { }
            items.Add(new SensorItem
            {
                Name = "Compass",
                Vendor = "Windows.Devices.Sensors",
                IsAvailable = _compass != null,
                Status = _compass != null ? "Active" : "Not present",
                ReadingText = _compass != null ? "Reading..." : "Unavailable on this device"
            });

            try { _inclinometer = Inclinometer.GetDefault(); } catch { }
            items.Add(new SensorItem
            {
                Name = "Inclinometer",
                Vendor = "Windows.Devices.Sensors",
                IsAvailable = _inclinometer != null,
                Status = _inclinometer != null ? "Active" : "Not present",
                ReadingText = _inclinometer != null ? "Reading..." : "Unavailable on this device"
            });

            try { _light = LightSensor.GetDefault(); } catch { }
            items.Add(new SensorItem
            {
                Name = "Ambient Light Sensor",
                Vendor = "Windows.Devices.Sensors",
                IsAvailable = _light != null,
                Status = _light != null ? "Active" : "Not present",
                ReadingText = _light != null ? "Reading..." : "Unavailable on this device"
            });

            try { _barometer = Barometer.GetDefault(); } catch { }
            items.Add(new SensorItem
            {
                Name = "Barometer",
                Vendor = "Windows.Devices.Sensors",
                IsAvailable = _barometer != null,
                Status = _barometer != null ? "Active" : "Not present",
                ReadingText = _barometer != null ? "Reading..." : "Unavailable on this device"
            });

            try
            {
                var selector = ProximitySensor.GetDeviceSelector();
                _proximity = null; // Async lookup handled below if needed; keep synchronous init fast
                if (!string.IsNullOrEmpty(selector))
                {
                    items.Add(new SensorItem
                    {
                        Name = "Proximity Sensor",
                        Vendor = "Windows.Devices.Sensors",
                        IsAvailable = false,
                        Status = "Standby",
                        ReadingText = "Check asynchronously via DeviceWatcher"
                    });
                }
            }
            catch
            {
                items.Add(new SensorItem
                {
                    Name = "Proximity Sensor",
                    Vendor = "Windows.Devices.Sensors",
                    IsAvailable = false,
                    Status = "Not present",
                    ReadingText = "Unavailable on this device"
                });
            }

            try { _orientation = OrientationSensor.GetDefault(); } catch { }
            items.Add(new SensorItem
            {
                Name = "Orientation Sensor",
                Vendor = "Windows.Devices.Sensors",
                IsAvailable = _orientation != null,
                Status = _orientation != null ? "Active" : "Not present",
                ReadingText = _orientation != null ? "Reading..." : "Unavailable on this device"
            });

            items.Add(new SensorItem
            {
                Name = "Pedometer",
                Vendor = "Windows.Devices.Sensors",
                IsAvailable = false,
                Status = "Not initialized",
                ReadingText = "Check asynchronously via GetDefaultAsync"
            });

            PollReadings(items);
            return items;
        }

        public void PollReadings(IList<SensorItem> items)
        {
            if (items == null) return;

            foreach (var item in items)
            {
                try
                {
                    switch (item.Name)
                    {
                        case "Accelerometer":
                            if (_accel != null)
                            {
                                var r = _accel.GetCurrentReading();
                                if (r != null)
                                    item.ReadingText = string.Format("X: {0:0.00} g  Y: {1:0.00} g  Z: {2:0.00} g",
                                        r.AccelerationX, r.AccelerationY, r.AccelerationZ);
                            }
                            break;

                        case "Gyrometer":
                            if (_gyro != null)
                            {
                                var r = _gyro.GetCurrentReading();
                                if (r != null)
                                    item.ReadingText = string.Format("X: {0:0.0}  Y: {1:0.0}  Z: {2:0.0} °/s",
                                        r.AngularVelocityX, r.AngularVelocityY, r.AngularVelocityZ);
                            }
                            break;

                        case "Magnetometer":
                            if (_mag != null)
                            {
                                var r = _mag.GetCurrentReading();
                                if (r != null)
                                    item.ReadingText = string.Format("X: {0:0.0}  Y: {1:0.0}  Z: {2:0.0} µT",
                                        r.MagneticFieldX, r.MagneticFieldY, r.MagneticFieldZ);
                            }
                            break;

                        case "Compass":
                            if (_compass != null)
                            {
                                var r = _compass.GetCurrentReading();
                                if (r != null)
                                {
                                    string trueN = r.HeadingTrueNorth.HasValue
                                        ? string.Format(" | True: {0:0.0}°", r.HeadingTrueNorth.Value)
                                        : "";
                                    item.ReadingText = string.Format("Magnetic: {0:0.0}°{1}",
                                        r.HeadingMagneticNorth, trueN);
                                }
                            }
                            break;

                        case "Inclinometer":
                            if (_inclinometer != null)
                            {
                                var r = _inclinometer.GetCurrentReading();
                                if (r != null)
                                    item.ReadingText = string.Format("Pitch: {0:0.0}°  Roll: {1:0.0}°  Yaw: {2:0.0}°",
                                        r.PitchDegrees, r.RollDegrees, r.YawDegrees);
                            }
                            break;

                        case "Ambient Light Sensor":
                            if (_light != null)
                            {
                                var r = _light.GetCurrentReading();
                                if (r != null)
                                    item.ReadingText = string.Format("{0:0.0} lux", r.IlluminanceInLux);
                            }
                            break;

                        case "Barometer":
                            if (_barometer != null)
                            {
                                var r = _barometer.GetCurrentReading();
                                if (r != null)
                                    item.ReadingText = string.Format("{0:0.00} hPa", r.StationPressureInHectopascals);
                            }
                            break;

                        case "Orientation Sensor":
                            if (_orientation != null)
                            {
                                var r = _orientation.GetCurrentReading();
                                if (r != null && r.Quaternion != null)
                                    item.ReadingText = string.Format("W: {0:0.00}  X: {1:0.00}  Y: {2:0.00}  Z: {3:0.00}",
                                        r.Quaternion.W, r.Quaternion.X, r.Quaternion.Y, r.Quaternion.Z);
                            }
                            break;

                        case "Proximity Sensor":
                            if (_proximity != null)
                            {
                                var r = _proximity.GetCurrentReading();
                                if (r != null)
                                    item.ReadingText = r.IsDetected ? "Object Detected (Near)" : "Clear (Far)";
                            }
                            break;
                    }
                }
                catch
                {
                    item.ReadingText = "Sensor busy";
                }
            }
        }
    }
}
