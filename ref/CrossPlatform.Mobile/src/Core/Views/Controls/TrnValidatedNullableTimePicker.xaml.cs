using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidatedNullableTimePicker : TrnValidationView
    {
        private Color _oldColor;
        public TrnValidatedNullableTimePicker()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty IsHeaderVisibleProperty = BindableProperty.Create(nameof(IsHeaderVisible), typeof(bool), typeof(TrnValidatedNullableTimePicker), true);

        public static readonly BindableProperty TimeFormatProperty = BindableProperty.Create(nameof(TimeFormat), typeof(string), typeof(TrnValidatedNullableTimePicker), null);

        public static readonly BindableProperty TimeProperty = BindableProperty.Create(nameof(Time), typeof(TimeSpan?), typeof(TrnValidatedNullableTimePicker), null, BindingMode.TwoWay, propertyChanged: OnTimeChanged);

        public static readonly BindableProperty TimePickerProperty = BindableProperty.Create(nameof(TimeFormat), typeof(string), typeof(TrnValidatedNullableTimePicker), null);

        public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnValidatedNullableTimePicker), Color.Black);

        public bool IsHeaderVisible
        {
            get { return (bool)GetValue(IsHeaderVisibleProperty); }
            set { SetValue(IsHeaderVisibleProperty, value); }
        }

        public TimeSpan? Time
        {
            get { return (TimeSpan?)GetValue(TimeProperty); }
            set { SetValue(TimeProperty, value); }
        }

        public string TimeFormat
        {
            get { return (string)GetValue(TimeFormatProperty); }
            set { SetValue(TimeFormatProperty, value); }
        }

        public Color TextColor
        {
            get { return (Color)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        static void OnTimeChanged(BindableObject bindable, object oldValue, object newValue)
        {
            // Property changed implementation goes here
            _ = true;
        }

        private void Entry_Focused(object sender, FocusEventArgs e)
        {
            if (IsEditable)
            {
                _oldColor = EntryBorder.BorderColor;
                EntryBorder.BorderColor = (Color)Application.Current.Resources["colorAccent"];
            }
        }

        private void Entry_Unfocused(object sender, FocusEventArgs e)
        {
            if (IsEditable)
            {
                EntryBorder.BorderColor = _oldColor;
            }
        }
    }
}