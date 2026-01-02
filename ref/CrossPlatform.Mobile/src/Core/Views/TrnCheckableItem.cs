using System.ComponentModel;

namespace Terranova.CrossPlatform.Mobile.Core.Views
{
    public class TrnCheckableItem : INotifyPropertyChanged
    {
        public int Id { get; set; }

        public string Name { get; set; }

        private bool _isChecked;
        
        public bool IsChecked
        {
            get => _isChecked;

            set
            {
                if (_isChecked != value)
                {
                    _isChecked = value;
                    OnPropertyChanged(nameof(IsChecked));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
