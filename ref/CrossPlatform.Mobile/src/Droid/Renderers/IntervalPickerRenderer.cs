using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Widget;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(TrnTimeInterval), typeof(Terranova.CrossPlatform.Mobile.Droid.Renderers.TrnTimeIntervalRenderer))]
namespace Terranova.CrossPlatform.Mobile.Droid.Renderers
{
    //TMBL DAN
    public class TrnTimeIntervalRenderer : ViewRenderer<TrnTimeInterval, EditText>
    {
        public TrnTimeIntervalRenderer(Context context) : base(context)
        {
        }

        protected override void OnElementChanged(ElementChangedEventArgs<TrnTimeInterval> e)
        {
            base.OnElementChanged(e);

            this.SetNativeControl(new Android.Widget.EditText(Context));
            if (Control is null || e.NewElement is null)
                return;

            if (e.OldElement is null)
            {
                var nativeEditText = (global::Android.Widget.EditText)Control;
                var shape = new ShapeDrawable(new Android.Graphics.Drawables.Shapes.RectShape());
                shape.Paint.Color = Xamarin.Forms.Color.FromHex("#bbbbbb").ToAndroid();
                shape.Paint.SetStyle(Paint.Style.Stroke);
                shape.Paint.StrokeWidth = 8;
                nativeEditText.Background = shape;
            }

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
            else if (e.PropertyName == TrnTimeInterval.TextColorProperty.PropertyName)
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

        private async void OnPickerClick(object sender, EventArgs e)
        {
            TrnIntervalPopup pop = new TrnIntervalPopup(Element.SelectedTime, Element.ButtonOkText, Element.ButtonCancelText, Element.ButtonClearText);
            pop.IsHoursVisible = Element.IsHoursVisible;
            pop.IsSecondsVisible = Element.IsSecondsVisible;

            //DA VERIFICARE
            var dialogService = TrnMobileApplication.Current.Services.GetRequiredService<IDialogService>();
            await dialogService.ShowDialogAsync(nameof(TrnIntervalPopup), new TrnDialogParameters());

            var result = await pop.Result.Task;
            switch (result)
            {
                case ButtonType.OK:
                    Element.SelectedTime = new TimeSpan(pop.SelectedHours, pop.SelectedMinutes, pop.SelectedSeconds);
                    break;
                case ButtonType.Clear:
                    Element.SelectedTime = null;
                    break;
            }

            //var navigService= DependencyResolver.Resolve<ITrnNavigationService>();

            //PrismNavigationService.NavigateAsync(uri, parameters);
            //ShowTimePicker();
        }

        private void ShowTimePicker()
        {
            // CreateTimePickerDialog(this.Element.Time.Hours, this.Element.Time.Minutes);
            // _dialog.Show();
            // if (Element.ButtonClearText is not null)
            //    _dialog.GetButton((int)DialogButtonType.Neutral).SetTextColor(Android.Graphics.Color.Red);
        }

        //private void CreateTimePickerDialog(int hours, int minutes)
        //{
        //    TimePicker view = Element;
        //    _dialog = new TimePickerDialog(Context,Android.Resource.Style.ThemeHoloLight, (o, e) =>
        //    {
        //        var selectedTime = new TimeSpan(hours: e.HourOfDay, minutes: e.Minute, seconds: 0);
        //        SetTime(selectedTime);
        //        ((IElementController)view).SetValueFromRenderer(VisualElement.IsFocusedProperty, false);
        //        Control.ClearFocus();

        //        _dialog = null;
        //    }, hours, minutes, true);

        //    _dialog.SetButton2(Element.ButtonCancelText, (sender, e) =>
        //    {
        //    });

        //    if (!Element.ButtonClearText.IsNullOrWhiteSpace())
        //    {
        //        _dialog.SetButton3(Element.ButtonClearText, (sender, e) =>
        //        {
        //            Element.SelectedTime = null;
        //            Control.Text = null;
        //        });
        //    }
        //}

        private void SetTime(TimeSpan time)
        {
            Control.Text = DateTime.Today.Add(time).ToString(Element.Format);
            Element.Time = time;
        }

        protected override void Dispose(bool disposing)
        {
            if (Control is not null)
            {
                this.Control.Click -= OnPickerClick;
                this.Control.FocusChange -= OnPickerFocusChange;
            }

            base.Dispose(disposing);
        }
    }
}