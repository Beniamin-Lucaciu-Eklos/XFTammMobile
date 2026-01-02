using System;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public class TrnTimePicker : TimePicker
    {
        public TrnTimePicker()
        {
            ButtonOkText = (string)Application.Current.Resources[Strings.OKStringKey];
            ButtonCancelText = (string)Application.Current.Resources[Strings.CancelStringKey];
            ButtonClearText = (string)Application.Current.Resources[Strings.ClearStringKey];

            SelectedTime = null;
            TextColor = Color.Black;
        }

        public static readonly BindableProperty PlaceHolderProperty =
            BindableProperty.Create(nameof(PlaceHolder), typeof(string), typeof(TrnTimePicker), "");

        public string PlaceHolder
        {
            get { return (string)GetValue(PlaceHolderProperty); }
            set
            {
                SetValue(PlaceHolderProperty, value);
            }
        }

        public static readonly BindableProperty SelectedTimeProperty =
            BindableProperty.Create(nameof(SelectedTime), typeof(TimeSpan?), typeof(TrnTimePicker), null, defaultBindingMode: BindingMode.TwoWay);

        public static readonly BindableProperty ButtonOkTextProperty =
            BindableProperty.Create(nameof(ButtonOkText), typeof(string), typeof(TrnTimePicker), "");

        public string ButtonOkText
        {
            get { return (string)GetValue(ButtonOkTextProperty); }
            set { SetValue(ButtonOkTextProperty, value); }
        }

        public static readonly BindableProperty ButtonClearTextProperty =
          BindableProperty.Create(nameof(ButtonClearText), typeof(string), typeof(TrnTimePicker), "");

        public string ButtonClearText
        {
            get { return (string)GetValue(ButtonClearTextProperty); }
            set { SetValue(ButtonClearTextProperty, value); }
        }

        public static readonly BindableProperty ButtonCancelTextProperty =
            BindableProperty.Create(nameof(ButtonCancelText), typeof(string), typeof(TrnTimePicker), "");

        public string ButtonCancelText
        {
            get { return (string)GetValue(ButtonCancelTextProperty); }
            set { SetValue(ButtonCancelTextProperty, value); }
        }

        public TimeSpan? SelectedTime
        {
            get { return (TimeSpan?)GetValue(SelectedTimeProperty); }
            set
            {
                if (SelectedTime != value)
                {
                    if (value?.TotalSeconds >= 86400)
                    {
                        SetValue(SelectedTimeProperty, null);
                    }
                    else
                    {
                        SetValue(SelectedTimeProperty, value);
                    }
                }
            }
        }

        protected override void OnPropertyChanged(string propertyName = null)
        {
            base.OnPropertyChanged(propertyName);

            if (propertyName == TimeProperty.PropertyName)
            {
                SelectedTime = Time;
            }
            else if (propertyName == SelectedTimeProperty.PropertyName
                        && SelectedTime is not null
                        && SelectedTime != Time
                        && SelectedTime.Value.TotalSeconds < 86400)
            {
                Time = SelectedTime.Value;
            }
        }
    }
}
