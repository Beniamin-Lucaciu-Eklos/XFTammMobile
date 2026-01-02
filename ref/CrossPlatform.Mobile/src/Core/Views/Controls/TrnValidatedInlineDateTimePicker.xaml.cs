using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidatedInlineDateTimePicker : TrnValidationView
    {
        public TrnValidatedInlineDateTimePicker()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color),
            typeof(TrnValidatedInlineDateTimePicker), Color.Black);

        public static readonly BindableProperty SelectedDateTimeProperty = BindableProperty.Create(nameof(SelectedDateTime), typeof(DateTime?),
            typeof(TrnValidatedInlineDateTimePicker), (DateTime?)null, BindingMode.TwoWay, propertyChanged: OnSelectedDateTimeChanged);

        public static readonly BindableProperty FormatProperty = BindableProperty.Create(nameof(Format), typeof(string),
            typeof(TrnValidatedInlineDateTimePicker), "d");

        public static readonly BindableProperty TimeFormatProperty = BindableProperty.Create(nameof(TimeFormat), typeof(string), typeof(TrnNullableTimePicker), null);

        public Color TextColor
        {
            get { return (Color)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        public DateTime? SelectedDateTime
        {
            get { return (DateTime?)GetValue(SelectedDateTimeProperty); }
            set { SetValue(SelectedDateTimeProperty, value); }
        }

        public string TimeFormat
        {
            get { return (string)GetValue(TimeFormatProperty); }
            set { SetValue(TimeFormatProperty, value); }
        }

        public static readonly BindableProperty ShowMonthYearOnlyPickerProperty =
       BindableProperty.Create(nameof(ShowMonthYearOnlyPicker), typeof(bool), typeof(TrnValidatedInlineDateTimePicker), false);
        
        public bool ShowMonthYearOnlyPicker
        {
            get { return (bool)GetValue(ShowMonthYearOnlyPickerProperty); }
            set { SetValue(ShowMonthYearOnlyPickerProperty, value); }
        }

        private static void OnSelectedDateTimeChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var uc = bindable as TrnValidatedInlineDateTimePicker;
            uc.BindSelectedDateTime();
        }

        private void BindSelectedDateTime()
        {
            var time = SelectedDateTime?.TimeOfDay;
            trnTimePicker.SelectedTime = time;
        }

        public string Format
        {
            get { return (string)GetValue(FormatProperty); }
            set { SetValue(FormatProperty, value); }
        }

        private void TrnValidationControl_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsVisibleProperty.PropertyName)
                _self.ColumnDefinitions[1].Width = ((TrnValidationControl)sender).IsVisible ? 36 : 0;
        }

        private void trnTimePicker_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == TrnTimePicker.SelectedTimeProperty.PropertyName)
            {
                var newTime = trnTimePicker.SelectedTime;
                if (SelectedDateTime is not null && newTime is not null)
                {
                    var newDateTime = new DateTime(SelectedDateTime.Value.Year, 
                        SelectedDateTime.Value.Month, 
                        SelectedDateTime.Value.Day,
                        newTime.Value.Hours, newTime.Value.Minutes, newTime.Value.Seconds);

                    if (newDateTime != SelectedDateTime)
                        SelectedDateTime = newDateTime;
                }
                else
                    SelectedDateTime = null;
            }
        }
    }
}