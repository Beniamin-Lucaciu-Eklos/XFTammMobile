using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidatedSwitch : TrnValidationView
    {
        public TrnValidatedSwitch()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty IsToggledProperty = BindableProperty.Create(nameof(IsToggled), typeof(bool), typeof(TrnValidatedSwitch), default(bool), BindingMode.TwoWay);

        public bool IsToggled
        {
            get { return (bool)GetValue(IsToggledProperty); }
            set { SetValue(IsToggledProperty, value); }
        }

        private void TrnValidationControl_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsVisibleProperty.PropertyName)
                _self.ColumnDefinitions[2].Width = ((TrnValidationControl)sender).IsVisible ? 36 : 0;
        }
    }
}