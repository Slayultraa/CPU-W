using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CpuW.Models
{
    public enum SpecValueTone
    {
        Accent,     // Default CPU-Z lavender/purple (#A87FFF)
        Normal,     // Crisp light gray/white
        Good,       // Green (#66BB6A)
        Warning,    // Amber (#FFB74D)
        Critical,   // Red (#EF5350)
        Muted       // Dim gray (#9E9E9E)
    }

    public class SpecRow : INotifyPropertyChanged
    {
        private string _label;
        private string _value;
        private string _subNote;
        private bool _isIndented;
        private bool _showBar;
        private double _barPercent;
        private bool _showDivider = true;
        private SpecValueTone _tone = SpecValueTone.Accent;

        public SpecRow()
        {
        }

        public SpecRow(
            string label,
            string value,
            bool isIndented = false,
            SpecValueTone tone = SpecValueTone.Accent,
            string subNote = null,
            bool showBar = false,
            double barPercent = 0)
        {
            _label = label;
            _value = value;
            _isIndented = isIndented;
            _tone = tone;
            _subNote = subNote;
            _showBar = showBar;
            _barPercent = barPercent;
        }

        public string Label
        {
            get { return _label; }
            set { SetField(ref _label, value); }
        }

        public string Value
        {
            get { return _value; }
            set { SetField(ref _value, value); }
        }

        public string SubNote
        {
            get { return _subNote; }
            set { SetField(ref _subNote, value); }
        }

        public bool IsIndented
        {
            get { return _isIndented; }
            set { SetField(ref _isIndented, value); }
        }

        public bool ShowBar
        {
            get { return _showBar; }
            set { SetField(ref _showBar, value); }
        }

        public double BarPercent
        {
            get { return _barPercent; }
            set { SetField(ref _barPercent, value); }
        }

        public bool ShowDivider
        {
            get { return _showDivider; }
            set { SetField(ref _showDivider, value); }
        }

        public SpecValueTone Tone
        {
            get { return _tone; }
            set { SetField(ref _tone, value); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            var handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private bool SetField<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
