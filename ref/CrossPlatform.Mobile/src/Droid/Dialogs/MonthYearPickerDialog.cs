using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using Java.Interop;
using System;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Mobile.Droid.Dialogs
{
    public partial class MonthYearPickerDialog : AndroidX.Fragment.App.DialogFragment
    {
        public event EventHandler<DateTime> OnDateTimeChanged;
        public event EventHandler<DateTime> OnClosed;
        public event EventHandler<EventArgs> OnClear;

        private const int DefaultDay = 1;
        private const int MinNumberOfMonths = 1;
        private const int MaxNumberOfMonths = 12;
        private const int MinNumberOfYears = 1900;
        private const int MaxNumberOfYears = 2100;

        private NumberPicker _monthPicker;
        private NumberPicker _yearPicker;

        public DateTime? MinDate { get; set; }

        public DateTime? MaxDate { get; set; }

        public DateTime? Date { get; set; }

        public bool InfiniteScroll { get; set; }

        public void Hide() => base.Dialog?.Hide();

        public string ButtonOkText { get; set; }

        public string ButtonCancelText { get; set; }

        public string ButtonClearText { get; set; }

        public override Dialog OnCreateDialog(Bundle savedInstanceState)
        {
            var builder = new Android.App.AlertDialog.Builder(Activity);
            var inflater = Activity.LayoutInflater;

            var selectedDate = GetSelectedDate();

            var dialog = inflater.Inflate(Terranova.CrossPlatform.Mobile.Droid.Resource.Layout.layout_date_picker_dialog, null);
            _monthPicker = (NumberPicker)dialog.FindViewById(Terranova.CrossPlatform.Mobile.Droid.Resource.Id.picker_month);
            _yearPicker = (NumberPicker)dialog.FindViewById(Terranova.CrossPlatform.Mobile.Droid.Resource.Id.picker_year);

            InitializeMonthPicker(selectedDate.Month);
            InitializeYearPicker(selectedDate.Year);
            SetMaxMinDate(MaxDate, MinDate);

            builder.SetView(dialog)
                .SetPositiveButton(ButtonOkText, (sender, e) =>
                {
                    selectedDate = new DateTime(_yearPicker.Value, _monthPicker.Value, DefaultDay);
                    OnDateTimeChanged?.Invoke(dialog, selectedDate);
                })
                .SetNegativeButton(ButtonCancelText, (sender, e) =>
                {
                    Dialog.Cancel();
                    OnClosed?.Invoke(dialog, selectedDate);
                })
                .SetNeutralButton(ButtonClearText, (sender, e) =>
                {
                    OnClear?.Invoke(this, EventArgs.Empty);
                });

            var dialogBuild = builder.Create();
            if (!ButtonClearText.IsNullOrWhiteSpace())
                dialogBuild.SetOnShowListener(new OnShowListener());
            return dialogBuild;
        }

        private class OnShowListener : Java.Lang.Object, IDialogInterfaceOnShowListener
        {
            public JniManagedPeerStates JniManagedPeerState { get; set; }
            public void Disposed() { }
            public void DisposeUnlessReferenced() { }
            public void Finalized() { }

            public OnShowListener() { }

            public void OnShow(IDialogInterface dialog)
            {
                var alertDialog = dialog as Android.App.AlertDialog;
                alertDialog.GetButton((int)DialogButtonType.Neutral).SetTextColor(Android.Graphics.Color.Red);
            }

            public void SetJniIdentityHashCode(int value) { }
            public void SetJniManagedPeerState(JniManagedPeerStates value) { }
            public void SetPeerReference(JniObjectReference reference) { }
        }

        protected override void Dispose(bool disposing)
        {
            if (_yearPicker is not null)
            {
                _yearPicker.ScrollChange -= YearPicker_ScrollChange;
                _yearPicker.Dispose();
                _yearPicker = null;
            }

            _monthPicker?.Dispose();
            _monthPicker = null;


            base.Dispose(disposing);
        }

        private DateTime GetSelectedDate() => Date ?? DateTime.Now;

        private void InitializeYearPicker(int year)
        {
            _yearPicker.MinValue = MinNumberOfYears;
            _yearPicker.MaxValue = MaxNumberOfYears;
            _yearPicker.Value = year;
            _yearPicker.ScrollChange += YearPicker_ScrollChange;
            if (!InfiniteScroll)
            {
                _yearPicker.WrapSelectorWheel = false;
                _yearPicker.DescendantFocusability = DescendantFocusability.BlockDescendants;
            }
        }

        private void InitializeMonthPicker(int month)
        {
            _monthPicker.MinValue = MinNumberOfMonths;
            _monthPicker.MaxValue = MaxNumberOfMonths;
            _monthPicker.SetDisplayedValues(GetMonthNames());
            _monthPicker.Value = month;
            if (!InfiniteScroll)
            {
                _monthPicker.WrapSelectorWheel = false;
                _monthPicker.DescendantFocusability = DescendantFocusability.BlockDescendants;
            }
        }

        private void YearPicker_ScrollChange(object sender, View.ScrollChangeEventArgs e)
        {
            SetMaxMinDate(MaxDate, MinDate);
        }

        private void SetMaxMinDate(DateTime? maxDate, DateTime? minDate)
        {
            if (maxDate.HasValue)
            {
                var maxYear = maxDate.Value.Year;
                var maxMonth = maxDate.Value.Month;

                if (_yearPicker.Value == maxYear)
                {
                    _monthPicker.MaxValue = maxMonth;
                }
                else if (_monthPicker.MaxValue != MaxNumberOfMonths)
                {
                    _monthPicker.MaxValue = MaxNumberOfMonths;
                }

                _yearPicker.MaxValue = maxYear;
            }

            if (minDate.HasValue)
            {
                var minYear = minDate.Value.Year;
                var minMonth = minDate.Value.Month;

                if (_yearPicker.Value == minYear)
                {
                    _monthPicker.MinValue = minMonth;
                }
                else if (_monthPicker.MinValue != MinNumberOfMonths)
                {
                    _monthPicker.MinValue = MinNumberOfMonths;
                }

                _yearPicker.MinValue = minYear;
            }

            _monthPicker.SetDisplayedValues(GetMonthNames(_monthPicker.MinValue));
        }

        private string[] GetMonthNames(int start = 1) => DateTimeFormatInfo.CurrentInfo.MonthNames.Skip(start - 1).ToArray();
    }
}