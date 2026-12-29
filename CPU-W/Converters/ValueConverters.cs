using System;
using CpuW.Models;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Media;

namespace CpuW.Converters
{
    public class BoolToVisibilityConverter : IValueConverter
    {
        public bool Invert { get; set; }

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            bool b = value is bool && (bool)value;
            if (Invert) b = !b;
            return b ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotSupportedException();
        }
    }

    public class StringNotEmptyToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            string s = value as string;
            return !string.IsNullOrWhiteSpace(s) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotSupportedException();
        }
    }

    public class IndentToMarginConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            bool indented = value is bool && (bool)value;
            return indented ? new Thickness(18, 0, 8, 0) : new Thickness(0, 0, 8, 0);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotSupportedException();
        }
    }

    /// <summary>
    /// Lazily constructs SolidColorBrush instances on the XAML UI thread during Convert
    /// (avoiding static constructor DependencyObject creation under .NET Native).
    /// </summary>
    public class ToneToBrushConverter : IValueConverter
    {
        private SolidColorBrush _accentBrush;
        private SolidColorBrush _normalBrush;
        private SolidColorBrush _goodBrush;
        private SolidColorBrush _warningBrush;
        private SolidColorBrush _criticalBrush;
        private SolidColorBrush _mutedBrush;

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (_accentBrush == null)
            {
                _accentBrush = new SolidColorBrush(Color.FromArgb(255, 255, 64, 64));    // #FF4040 Bright Red
                _normalBrush = new SolidColorBrush(Color.FromArgb(255, 232, 232, 232));  // #E8E8E8
                _goodBrush = new SolidColorBrush(Color.FromArgb(255, 102, 187, 106));    // #66BB6A
                _warningBrush = new SolidColorBrush(Color.FromArgb(255, 255, 183, 77));  // #FFB74D
                _criticalBrush = new SolidColorBrush(Color.FromArgb(255, 255, 23, 23));  // #FF1717
                _mutedBrush = new SolidColorBrush(Color.FromArgb(255, 158, 158, 158));   // #9E9E9E
            }

            if (value is SpecValueTone)
            {
                switch ((SpecValueTone)value)
                {
                    case SpecValueTone.Normal: return _normalBrush;
                    case SpecValueTone.Good: return _goodBrush;
                    case SpecValueTone.Warning: return _warningBrush;
                    case SpecValueTone.Critical: return _criticalBrush;
                    case SpecValueTone.Muted: return _mutedBrush;
                    default: return _accentBrush;
                }
            }
            return _accentBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotSupportedException();
        }
    }

    public class SensorActiveToBrushConverter : IValueConverter
    {
        private SolidColorBrush _activeBrush;
        private SolidColorBrush _inactiveBrush;

        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (_activeBrush == null)
            {
                _activeBrush = new SolidColorBrush(Color.FromArgb(255, 255, 64, 64));     // #FF4040 Bright Red
                _inactiveBrush = new SolidColorBrush(Color.FromArgb(255, 120, 120, 120));
            }
            bool active = value is bool && (bool)value;
            return active ? _activeBrush : _inactiveBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotSupportedException();
        }
    }
}
