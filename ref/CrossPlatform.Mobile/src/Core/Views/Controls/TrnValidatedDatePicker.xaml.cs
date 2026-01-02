using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidatedDatePicker : TrnValidationView
    {
        public TrnValidatedDatePicker()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty DateProperty = BindableProperty.Create(nameof(Date), typeof(DateTime?), typeof(TrnValidatedDatePicker), (DateTime?)null, BindingMode.TwoWay);

        public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnValidatedDatePicker), Color.Black);

        public DateTime? Date
        {
            get
            {
                return (DateTime?)GetValue(DateProperty);
            }
            set
            {
                SetValue(DateProperty, value);
            }
        }

        public Color TextColor
        {
            get { return (Color)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        private void TrnValidationControl_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsVisibleProperty.PropertyName)
                _self.ColumnDefinitions[1].Width = ((TrnValidationControl)sender).IsVisible ? 36 : 0;
        }
    }
}