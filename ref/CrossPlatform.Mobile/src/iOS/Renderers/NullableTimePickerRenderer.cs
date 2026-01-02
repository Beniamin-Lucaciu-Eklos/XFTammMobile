using System;
using System.Collections.Generic;
using System.ComponentModel;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Terranova.CrossPlatform.Mobile.iOS.Renderers;
using UIKit;
using Xamarin.Forms;
using Xamarin.Forms.Platform.iOS;

[assembly: ExportRenderer(typeof(TimePicker), typeof(NullableTimePickerRenderer))]
namespace Terranova.CrossPlatform.Mobile.iOS.Renderers
{
    public class NullableTimePickerRenderer : TimePickerRenderer
    {
        private TrnTimePicker _timePicker;

        protected override void OnElementChanged(ElementChangedEventArgs<TimePicker> e)
        {
            base.OnElementChanged(e);

            if (e.NewElement is not null && this.Control is not null)
            {
                _timePicker = this.Element as TrnTimePicker;

                Control.Background = null;
                Control.BorderStyle = UITextBorderStyle.None;

                SetPicker();

                AddClearButton();
            }
        }

        private void SetPicker()
        {
            var customModelPickerView = new UIPickerView
            {
                Model = new TimeCountdownPickerView(_timePicker)
            };

            Control.InputView = customModelPickerView;
        }

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnElementPropertyChanged(sender, e);
            if (e.PropertyName == TrnTimePicker.FormatProperty.PropertyName)
            {
                SetPicker();
            }
        }

        private void AddClearButton()
        {
            var originalToolbar = this.Control.InputAccessoryView as UIToolbar;

            if (originalToolbar is not null && originalToolbar.Items.Length <= 2)
            {
                var clearButton = new UIBarButtonItem("Clear", UIBarButtonItemStyle.Plain, ((sender, ev) =>
                {
                    TrnTimePicker baseTimePicker = this.Element as TrnTimePicker;
                    this.Element.Unfocus();
                    this.Element.Time = new TimeSpan(0, 0, 0);
                    baseTimePicker.SelectedTime = null;

                }));

                var newItems = new List<UIBarButtonItem>();
                foreach (var item in originalToolbar.Items)
                {
                    newItems.Add(item);
                }

                newItems.Insert(0, clearButton);

                originalToolbar.Items = newItems.ToArray();
                originalToolbar.SetNeedsDisplay();
            }
        }
    }

    public class TimeCountdownPickerView : UIPickerViewModel
    {
        public bool HasHours { get; private set; }
        public bool HasMinutes { get; private set; }
        public bool HasSeconds { get; private set; }
        private TrnTimePicker timeCountdownPicker { get; }

        public TimeCountdownPickerView(TrnTimePicker picker)
        {
            timeCountdownPicker = picker;
            HasHours = timeCountdownPicker.Format.Contains("HH", StringComparison.InvariantCultureIgnoreCase);
            HasMinutes = timeCountdownPicker.Format.Contains("mm", StringComparison.InvariantCultureIgnoreCase);
            HasSeconds = timeCountdownPicker.Format.Contains("ss", StringComparison.InvariantCultureIgnoreCase);
        }

        public override nint GetComponentCount(UIPickerView pickerView)
        {
            return new nint((HasHours ? 1 : 0) + (HasMinutes ? 1 : 0) + (HasSeconds ? 1 : 0));
        }

        public override nint GetRowsInComponent(UIPickerView pickerView, nint component)
        {
            if (component == 0)
            {
                return HasHours ? new nint(24) : new nint(60);
            }

            // Minutes & seconds
            return new nint(60);
        }

        public override string GetTitle(UIPickerView pickerView, nint row, nint component)
        {
            return row.ToString("#0");
        }

        public override void Selected(UIPickerView pickerView, nint row, nint component)
        {
            var selectedHours = HasHours ? pickerView.SelectedRowInComponent(0) : 0;
            var selectedMinutes = (HasHours && HasMinutes) ? pickerView.SelectedRowInComponent(1) : (HasMinutes ? pickerView.SelectedRowInComponent(0) : 0);
            var selectedSeconds = (HasHours && HasMinutes && HasSeconds) ? pickerView.SelectedRowInComponent(2) : (HasMinutes && HasSeconds ? pickerView.SelectedRowInComponent(1) : (HasSeconds ? pickerView.SelectedRowInComponent(0) : 0));

            var time = new TimeSpan((int)selectedHours, (int)selectedMinutes, (int)selectedSeconds);

            timeCountdownPicker.SelectedTime = time;
        }

        public override nfloat GetComponentWidth(UIPickerView pickerView, nint component)
        {
            var screenWidth = (int)UIScreen.MainScreen.NativeBounds.Width;

            var componentWidth = screenWidth / 3 / UIScreen.MainScreen.Scale;

            return new nfloat(componentWidth);
        }
    }
}