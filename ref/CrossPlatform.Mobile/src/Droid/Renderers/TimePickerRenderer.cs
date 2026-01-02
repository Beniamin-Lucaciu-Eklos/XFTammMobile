using Android.App;
using Android.Content;
using Android.Widget;
using System;
using System.ComponentModel;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(TrnTimePicker), typeof(Terranova.CrossPlatform.Mobile.Droid.Renderers.TimePickerRenderer))]
namespace Terranova.CrossPlatform.Mobile.Droid.Renderers
{
    public class TimePickerRenderer : ViewRenderer<TrnTimePicker, EditText>
    {
        public TimePickerRenderer(Context context) : base(context)
        {
        }

        TimePickerDialog _dialog;
        protected override void OnElementChanged(ElementChangedEventArgs<TrnTimePicker> e)
        {
            base.OnElementChanged(e);


            this.SetNativeControl(new Android.Widget.EditText(Context));
            if (Control is null || e.NewElement is null)
                return;

            if (e.OldElement is null)
            {
                //var nativeEditText = (global::Android.Widget.EditText)Control;
                //var shape = new ShapeDrawable(new Android.Graphics.Drawables.Shapes.RectShape());
                //shape.Paint.Color = Xamarin.Forms.Color.FromHex("#bbbbbb").ToAndroid();
                //shape.Paint.SetStyle(Paint.Style.Stroke);
                //shape.Paint.StrokeWidth = 8;
                //nativeEditText.Background = shape;
            }

            Control.Background = null;

            var layoutParams = new MarginLayoutParams(Control.LayoutParameters);
            layoutParams.SetMargins(0, 0, 0, 0);
            LayoutParameters = layoutParams;
            Control.LayoutParameters = layoutParams;
            Control.SetPadding(0, 0, 0, 0);
            SetPadding(0, 0, 0, 0);

            this.Control.Click += OnPickerClick;

            this.Control.KeyListener = null;
            this.Control.FocusChange += OnPickerFocusChange;
            this.Control.Text = Element.SelectedTime is not null ? DateTime.Now.Date.Add(Element.Time).ToString(Element.Format) : Element.PlaceHolder;
            this.Control.Enabled = Element.IsEnabled;

            UpdateTextColor();
        }

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnElementPropertyChanged(sender, e);

            if (e.PropertyName == TrnTimePicker.SelectedTimeProperty.PropertyName ||
                e.PropertyName == Xamarin.Forms.TimePicker.FormatProperty.PropertyName)
                UpdateDisplayedTime();
            else if (e.PropertyName == Xamarin.Forms.TimePicker.TextColorProperty.PropertyName)
                UpdateTextColor();
        }

        private void UpdateDisplayedTime()
        {
            string displayedTime = Element.SelectedTime is not null ? DateTime.Now.Date.Add(Element.SelectedTime.Value).ToString(Element.Format) : null;
            Control.Text = displayedTime;
        }

        private void UpdateTextColor()
        {
            if (Element is null)
                return;

            var androidTextColor = Element.TextColor.ToAndroid();
            Control.SetTextColor(androidTextColor);
        }

        private void OnPickerFocusChange(object sender, Android.Views.View.FocusChangeEventArgs e)
        {
            if (e.HasFocus)
            {
                ShowTimePicker();
            }
        }

        private void OnPickerClick(object sender, EventArgs e)
        {
            ShowTimePicker();
        }

        private void ShowTimePicker()
        {
            CreateTimePickerDialog(this.Element.Time.Hours, this.Element.Time.Minutes, this.Element.Time.Seconds);
            _dialog.Show();
            if (Element.ButtonClearText is not null)
                _dialog.GetButton((int)DialogButtonType.Neutral).SetTextColor(Android.Graphics.Color.Red);
        }

        private void CreateTimePickerDialog(int hours, int minutes, int seconds)
        {
            TrnTimePicker view = Element;
            _dialog = new TimePickerDialog(Context, Android.Resource.Style.ThemeHoloLight, hours, minutes, seconds, view.Format);
            _dialog.SetButton(Element.ButtonOkText, (sender, e) =>
            {
                var selectedTime = _dialog.GetSelectedTime();
                SetTime(selectedTime);
                ((IElementController)view).SetValueFromRenderer(VisualElement.IsFocusedProperty, false);
                Control.ClearFocus();
                _dialog = null;
            });

            _dialog.SetButton2(Element.ButtonCancelText, (sender, e) =>
            {
            });

            if (!Element.ButtonClearText.IsNullOrWhiteSpace())
            {
                _dialog.SetButton3(Element.ButtonClearText, (sender, e) =>
                {
                    Element.SelectedTime = null;
                    Control.Text = null;
                });
            }
        }

        private void SetTime(TimeSpan time)
        {
            Control.Text = DateTime.Today.Add(time).ToString(Element.Format);
            Element.SelectedTime = time;
        }

        protected override void Dispose(bool disposing)
        {
            if (Control is not null)
            {
                this.Control.Click -= OnPickerClick;
                this.Control.FocusChange -= OnPickerFocusChange;

                if (_dialog is not null)
                {
                    _dialog.Hide();
                    _dialog.Dispose();
                    _dialog = null;
                }
            }

            base.Dispose(disposing);
        }
    }
}