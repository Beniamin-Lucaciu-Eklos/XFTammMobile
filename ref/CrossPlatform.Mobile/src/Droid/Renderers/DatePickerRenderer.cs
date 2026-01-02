using Android.App;
using Android.Content;
using Android.Widget;
using System;
using System.ComponentModel;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Terranova.CrossPlatform.Mobile.Droid.Dialogs;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(TrnDatePicker), typeof(Terranova.CrossPlatform.Mobile.Droid.Renderers.DatePickerRenderer))]
namespace Terranova.CrossPlatform.Mobile.Droid.Renderers
{
    public class DatePickerRenderer : ViewRenderer<TrnDatePicker, EditText>
    {
        private DatePickerDialog _dateDialog;
        private MonthYearPickerDialog _monthYearDialog;

        public DatePickerRenderer(Context context)
            : base(context)
        {
        }

        protected override void OnElementChanged(ElementChangedEventArgs<TrnDatePicker> e)
        {
            base.OnElementChanged(e);

            this.SetNativeControl(new Android.Widget.EditText(Context));

            if (Control is null || e.NewElement is null)
                return;

            var entry = (TrnDatePicker)this.Element;

            this.Control.Click += OnPickerClick;
            this.Control.FocusChange += OnPickerFocusChange;
            this.Control.Text = !entry.SelectedDate.HasValue ? entry.PlaceHolder : Element.Date.ToString(Element.Format);
            this.Control.KeyListener = null;

            Control.Background = null;

            var layoutParams = new MarginLayoutParams(Control.LayoutParameters);
            layoutParams.SetMargins(0, 0, 0, 0);
            LayoutParameters = layoutParams;
            Control.LayoutParameters = layoutParams;
            Control.SetPadding(0, 0, 0, 0);
            SetPadding(0, 0, 0, 0);


            this.Control.Enabled = Element.IsEnabled;
            UpdateDisplayedDate();
            UpdateTextColor();
        }

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //if (e.PropertyName == Xamarin.Forms.DatePicker.DateProperty.PropertyName || e.PropertyName == Xamarin.Forms.DatePicker.FormatProperty.PropertyName)
            //{
            //    var entry = (TammMobile.Core.Views.Controls.DatePicker)this.Element;

            //    if (this.Element.Format == entry.PlaceHolder)
            //    {
            //        this.Control.Text = entry.PlaceHolder;
            //        return;
            //    }
            //}
            //base.OnElementPropertyChanged(sender, e);
            base.OnElementPropertyChanged(sender, e);
            if (e.PropertyName == TrnDatePicker.SelectedDateProperty.PropertyName || e.PropertyName == TrnDatePicker.FormatProperty.PropertyName)
                UpdateDisplayedDate();
            else if (e.PropertyName == TrnDatePicker.TextColorProperty.PropertyName)
                UpdateTextColor();
        }

        private void UpdateDisplayedDate()
        {
            Control.Text = Element?.SelectedDate?.ToString(Element.Format);
        }

        private void UpdateTextColor()
        {
            var textColor = Element.TextColor.ToAndroid();
            Control.SetTextColor(textColor);
        }

        private void OnPickerFocusChange(object sender, Android.Views.View.FocusChangeEventArgs e)
        {
            if (e.HasFocus)
            {
                ShowDatePicker();
            }
        }

        private void OnPickerClick(object sender, EventArgs e)
        {
            ShowDatePicker();
        }

        private void SetDate(DateTime date)
        {
            this.Control.Text = date.ToString(Element.Format);
            Element.Date = date;
        }

        private void ShowDatePicker()
        {
            var date = Element.SelectedDate is not null ? Element.SelectedDate.Value : DateTime.Now;
            if (Element.ShowMonthYearOnlyPicker)
            {
                CreateMonthYearDialog(date);
            }
            else
                CreateDateDialog(date);
        }

        private void CreateMonthYearDialog(DateTime date)
        {
            TrnDatePicker view = Element;
            _monthYearDialog = new MonthYearPickerDialog();
            _monthYearDialog.ButtonOkText = Element.ButtonOkText;
            _monthYearDialog.ButtonCancelText = Element.ButtonCancelText;
            _monthYearDialog.ButtonClearText = Element.ButtonClearText;
            _monthYearDialog.Date = date;
            _monthYearDialog.OnDateTimeChanged += (s, e) =>
            {
                SetDate(e.Date);
                this.Element.SelectedDate = Element.Date;

                ClearPickerFocus();
                _monthYearDialog = null;
            };

            _monthYearDialog.OnClear += (s, e) =>
            {
                this.Element.SelectedDate = null;
                Control.Text = null;

                ClearPickerFocus();
                _monthYearDialog = null;
            };

            var appcompatActivity = Context.GetActivity() as AndroidX.AppCompat.App.AppCompatActivity;
            var mFragManager = appcompatActivity?.SupportFragmentManager;
            if (mFragManager is not null)
            {
                _monthYearDialog.Show(mFragManager, nameof(MonthYearPickerDialog));
            }
        }

        private void CreateDateDialog(DateTime date)
        {
            TrnDatePicker view = Element;
            _dateDialog = new DatePickerDialog(Context, (o, e) =>
            {
                view.Date = e.Date;
                ClearPickerFocus();
                _dateDialog = null;
            }, date.Year, date.Month - 1, date.Day);

            _dateDialog.SetButton(Element.ButtonOkText, (sender, e) =>
            {
                SetDate(_dateDialog.DatePicker.DateTime);
                this.Element.SelectedDate = Element.Date;
            });
            _dateDialog.SetButton2(Element.ButtonCancelText, (sender, e) =>
            {
                //this.Element.AssignValue(null);
                //Control.Text = this.Element.Format;
            });

            if (!string.IsNullOrWhiteSpace(Element.ButtonClearText))
            {
                _dateDialog.SetButton3(Element.ButtonClearText, (sender, e) =>
                {
                    this.Element.SelectedDate = null;
                    Control.Text = null;
                });
            }
            _dateDialog.Show();

            if (Element.ButtonClearText is not null)
                _dateDialog.GetButton((int)DialogButtonType.Neutral).SetTextColor(Android.Graphics.Color.Red);
        }

        private void ClearPickerFocus()
        {
            ((IElementController)Element).SetValueFromRenderer(VisualElement.IsFocusedProperty, false);
            Control.ClearFocus();
        }

        protected override void Dispose(bool disposing)
        {
            if (Control is not null)
            {
                this.Control.Click -= OnPickerClick;
                this.Control.FocusChange -= OnPickerFocusChange;

                if (_dateDialog is not null)
                {
                    _dateDialog.Hide();
                    _dateDialog.Dispose();
                    _dateDialog = null;
                }

                if (_monthYearDialog is not null)
                {
                    _monthYearDialog.Hide();
                    _monthYearDialog.Dispose();
                    _monthYearDialog = null;
                }
            }

            base.Dispose(disposing);
        }
    }
}