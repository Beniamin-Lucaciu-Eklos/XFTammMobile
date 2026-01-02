using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.App;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidatedEntryDate : TrnValidationView
    {
        public TrnValidatedEntryDate()
        {
            InitializeComponent();
        }
        public static readonly BindableProperty IsHeaderVisibleProperty = BindableProperty.Create(nameof(IsHeaderVisible), typeof(bool), typeof(TrnValidatedEntryDate), true);

        public static readonly BindableProperty TextProperty =
            BindableProperty.Create(nameof(Text), typeof(string), typeof(TrnValidatedEntryDate), default(string),
                BindingMode.TwoWay, propertyChanged: OnTextChanged, coerceValue: OnTextCoerceValue);

        public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnValidatedEntryDate), Color.Black);

        public static readonly BindableProperty DateProperty = BindableProperty.Create(nameof(Date), typeof(DateTime?), typeof(TrnValidatedEntryDate), (DateTime?)null, BindingMode.TwoWay, propertyChanged: OnDateChanged);

        public static readonly BindableProperty DisplayAsDatePickerProperty = BindableProperty.Create(nameof(DisplayAsDatePicker), typeof(bool), typeof(TrnValidatedEntryDate), false, BindingMode.TwoWay, propertyChanged: DisplayAsDatePickerChanged);

        public static readonly BindableProperty FormatProperty = BindableProperty.Create(nameof(Format), typeof(string), typeof(TrnValidatedEntryDate), "d");

        public bool IsHeaderVisible
        {
            get { return (bool)GetValue(IsHeaderVisibleProperty); }
            set { SetValue(IsHeaderVisibleProperty, value); }
        }

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        public Color TextColor
        {
            get { return (Color)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        public DateTime? Date
        {
            get { return (DateTime?)GetValue(DateProperty); }
            set { SetValue(DateProperty, value); }
        }

        private static object OnTextCoerceValue(BindableObject bindable, object value)
        {
            try
            {
                var validatedEntry = bindable as TrnValidatedEntryDate;

                return value;
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        private static void DisplayAsDatePickerChanged(BindableObject bindable, object oldValue, object newValue)
        {
        }

        private static void OnTextChanged(BindableObject bindable, object oldValue, object newValue)
        {
        }

        private static void OnDateChanged(BindableObject bindable, object oldValue, object newValue)
        {
        }

        public bool DisplayAsDatePicker
        {
            get { return (bool)GetValue(DisplayAsDatePickerProperty); }
            set { SetValue(DisplayAsDatePickerProperty, value); }
        }

        public string Format
        {
            get { return (string)GetValue(FormatProperty); }
            set { SetValue(FormatProperty, value); }
        }

        public static readonly BindableProperty ShowMonthYearOnlyPickerProperty =
          BindableProperty.Create(nameof(ShowMonthYearOnlyPicker), typeof(bool), typeof(TrnValidatedEntryDate), false);

        public bool ShowMonthYearOnlyPicker
        {
            get { return (bool)GetValue(ShowMonthYearOnlyPickerProperty); }
            set { SetValue(ShowMonthYearOnlyPickerProperty, value); }
        }

        private void TrnValidationControl_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsVisibleProperty.PropertyName)
                _self.ColumnDefinitions[1].Width = ((TrnValidationControl)sender).IsVisible ? 36 : 0;
        }
    }
}