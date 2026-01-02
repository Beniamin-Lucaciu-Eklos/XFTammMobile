using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Text;
using Android.Text.Format;
using Android.Util;
using Android.Views;
using Android.Widget;
using Java.Interop;
using Java.Lang;
using Java.Util.Zip;
using Org.Apache.Http.Cookies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

namespace Terranova.CrossPlatform.Mobile.Droid.Renderers
{
    public class TimePickerDialog : AlertDialog
    {
        private readonly string HOUR = "HH";
        private readonly string MINUTE = "mm";
        private readonly string SECONDS = "ss";

        private TimePickerEx _timePicker;

        private int _initialHourOfDay;
        private int _initialMinute;
        private int _initialSeconds;

        public TimePickerDialog(Context context, int hourOfDay, int minute, int seconds, string format)
            : this(context, 0, hourOfDay, minute, seconds, format) { }

        public TimePickerDialog(Context context, int theme, int hourOfDay, int minute, int seconds, string format) : base(context, theme)
        {
            _initialHourOfDay = hourOfDay;
            _initialMinute = minute;
            _initialSeconds = seconds;

            _timePicker = new TimePickerEx(context);
            _timePicker.SetPickersVisibilityByFormat(format);
            UpdateTime(_initialHourOfDay, _initialMinute, _initialSeconds);

            SetView(_timePicker);
        }

        public void UpdateTime(int hours, int minutes, int seconds)
        {
            _timePicker.SetHours(hours);
            _timePicker.SetMinutes(minutes);
            _timePicker.SetSeconds(seconds);
        }

        private void UpdateTitle(int hour, int minute, int seconds)
        {
            SetTitle($"{hour}:{minute}:{seconds}");
        }

        public override Bundle OnSaveInstanceState()
        {
            Bundle state = base.OnSaveInstanceState();
            state.PutInt(HOUR, _timePicker.Hours);
            state.PutInt(MINUTE, _timePicker.Minutes);
            state.PutInt(SECONDS, _timePicker.Seconds);
            return state;
        }

        public override void OnRestoreInstanceState(Bundle savedInstanceState)
        {
            base.OnRestoreInstanceState(savedInstanceState);
            int hour = savedInstanceState.GetInt(HOUR);
            int minute = savedInstanceState.GetInt(MINUTE);
            int seconds = savedInstanceState.GetInt(SECONDS);
            UpdateTime(hour, minute, seconds);
            UpdateTitle(hour, minute, seconds);
        }

        public TimeSpan GetSelectedTime() => _timePicker.GetSelectedTime();
    }

    public class TimePickerEx : FrameLayout
    {
        private NumberPicker _hourPicker;
        private NumberPicker _minutePicker;
        private NumberPicker _secondPicker;

        public class TwoDigitFormatter : Java.Lang.Object, NumberPicker.IFormatter
        {
            public string Format(int value)
            {
                return $"{value:D2}";
            }
        }

        public TimePickerEx(Context context) : this(context, null) { }

        public TimePickerEx(Context context, IAttributeSet attrs) : this(context, attrs, 0) { }

        public TimePickerEx(Context context, IAttributeSet attrs, int defStyle) : base(context, attrs, defStyle)
        {
            var inflater = (LayoutInflater)context.GetSystemService(Context.LayoutInflaterService);
            inflater.Inflate(Resource.Layout.layout_time_picker_dialog, this, true);

            _hourPicker = FindViewById<NumberPicker>(Resource.Id.hour);
            _hourPicker.MinValue = 0;
            _hourPicker.MaxValue = 23;
            _hourPicker.SetFormatter(new TwoDigitFormatter());
            _hourPicker.ValueChanged += (s, e) =>
            {
                Hours = e.NewVal;
            };

            _minutePicker = FindViewById<NumberPicker>(Resource.Id.minute);
            _minutePicker.MinValue = 0;
            _minutePicker.MaxValue = 59;
            _minutePicker.SetFormatter(new TwoDigitFormatter());
            _minutePicker.ValueChanged += (s, e) =>
            {
                Minutes = e.NewVal;
            };

            _secondPicker = FindViewById<NumberPicker>(Resource.Id.seconds);
            _secondPicker.MinValue = 0;
            _secondPicker.MaxValue = 59;
            _secondPicker.SetFormatter(new TwoDigitFormatter());
            _secondPicker.ValueChanged += (s, e) =>
            {
                Seconds = e.NewVal;
            };
        }

        public override bool Enabled
        {
            get => base.Enabled;
            set
            {
                base.Enabled = value;
                OnEnabledChanged();
            }
        }

        private void OnEnabledChanged()
        {
            _hourPicker.Enabled = Enabled;
            _minutePicker.Enabled = Enabled;
            _secondPicker.Enabled = Enabled;
        }

        public int Hours { get; protected set; }

        public void SetHours(int hours)
        {
            Hours = hours;
            _hourPicker.Value = hours;
        }

        public int Minutes { get; protected set; }

        public void SetMinutes(int minutes)
        {
            Minutes = minutes;
            _minutePicker.Value = minutes;
        }

        public int Seconds { get; protected set; }

        public void SetSeconds(int seconds)
        {
            Seconds = seconds;
            _secondPicker.Value = seconds;
        }

        public TimeSpan GetSelectedTime() => new TimeSpan(Hours, Minutes, Seconds);

        //TMBL [CR] hardcoded formats
        public void SetPickersVisibilityByFormat(string format)
        {
            _hourPicker.Visibility = (format?.Contains("HH", StringComparison.OrdinalIgnoreCase) ?? false || format.IsNullOrWhiteSpace())
                ? ViewStates.Visible : ViewStates.Gone;
            _minutePicker.Visibility = (format?.Contains("mm", StringComparison.OrdinalIgnoreCase) ?? false || format.IsNullOrWhiteSpace())
                ? ViewStates.Visible : ViewStates.Gone;
            _secondPicker.Visibility = (format?.Contains("ss", StringComparison.OrdinalIgnoreCase) ?? false || format.IsNullOrWhiteSpace())
                ? ViewStates.Visible : ViewStates.Gone;
        }
    }
}