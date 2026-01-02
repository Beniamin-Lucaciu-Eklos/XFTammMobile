using System;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public class TrnDatePicker : DatePicker
    {
        public TrnDatePicker()
        {
            ButtonOkText = (string)Application.Current.Resources[Strings.OKStringKey];
            ButtonCancelText = (string)Application.Current.Resources[Strings.CancelStringKey];
            ButtonClearText = (string)Application.Current.Resources[Strings.ClearStringKey];
            TextColor = Color.Black;
        }

        public static readonly BindableProperty PlaceHolderProperty =
            BindableProperty.Create(nameof(PlaceHolder), typeof(string), typeof(TrnDatePicker), "");

        public static readonly BindableProperty SelectedDateProperty =
            BindableProperty.Create(nameof(SelectedDate), typeof(DateTime?), typeof(TrnDatePicker), null, defaultBindingMode: BindingMode.TwoWay);

        public string PlaceHolder
        {
            get { return (string)GetValue(PlaceHolderProperty); }
            set { SetValue(PlaceHolderProperty, value); }
        }

        public DateTime? SelectedDate
        {
            get { return (DateTime?)GetValue(SelectedDateProperty); }
            set
            {
                if (SelectedDate != value)
                {
                    SetValue(SelectedDateProperty, value);
                }
            }
        }

        protected override void OnPropertyChanged(string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);
        }

        public static readonly BindableProperty ButtonOkTextProperty =
          BindableProperty.Create(nameof(ButtonOkText), typeof(string), typeof(TrnDatePicker), "");

        public string ButtonOkText
        {
            get { return (string)GetValue(ButtonOkTextProperty); }
            set { SetValue(ButtonOkTextProperty, value); }
        }

        public static readonly BindableProperty ButtonClearTextProperty =
          BindableProperty.Create(nameof(ButtonClearText), typeof(string), typeof(TrnDatePicker), "");
        
        public string ButtonClearText
        {
            get { return (string)GetValue(ButtonClearTextProperty); }
            set { SetValue(ButtonClearTextProperty, value); }
        }

        public static readonly BindableProperty ButtonCancelTextProperty =
         BindableProperty.Create(nameof(ButtonCancelText), typeof(string), typeof(TrnDatePicker), "");
        
        public string ButtonCancelText
        {
            get { return (string)GetValue(ButtonCancelTextProperty); }
            set { SetValue(ButtonCancelTextProperty, value); }
        }

        public static readonly BindableProperty ShowMonthYearOnlyPickerProperty =
          BindableProperty.Create(nameof(ShowMonthYearOnlyPicker), typeof(bool), typeof(TrnDatePicker), false);
        
        public bool ShowMonthYearOnlyPicker
        {
            get { return (bool)GetValue(ShowMonthYearOnlyPickerProperty); }
            set { SetValue(ShowMonthYearOnlyPickerProperty, value); }
        }
    }
}
