using System.ComponentModel;
using System.Windows.Media;

namespace AppSwitcher.Models
{
    public class AppWindow : INotifyPropertyChanged
    {
        public IntPtr Handle { get; set; }
        public string Title { get; set; } = string.Empty;
        public ImageSource? Icon { get; set; }

        private bool _isActive;
        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive != value)
                {
                    _isActive = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsActive)));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}