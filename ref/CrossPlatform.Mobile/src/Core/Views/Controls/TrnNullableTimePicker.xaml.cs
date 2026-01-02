using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnNullableTimePicker : Grid
    {
        private Color _oldColor;
        public TrnNullableTimePicker()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty IsEditableProperty = BindableProperty.Create(nameof(IsEditable), typeof(bool), typeof(TrnNullableTimePicker), true);

        public static readonly BindableProperty IsHeaderVisibleProperty = BindableProperty.Create(nameof(IsHeaderVisible), typeof(bool), typeof(TrnNullableTimePicker), true);

        public static readonly BindableProperty HeaderProperty = BindableProperty.Create(nameof(Header), typeof(string), typeof(TrnNullableTimePicker), default(string));

        public static readonly BindableProperty TimeFormatProperty = BindableProperty.Create(nameof(TimeFormat), typeof(string), typeof(TrnNullableTimePicker), null);

        public static readonly BindableProperty TimeProperty = BindableProperty.Create(nameof(Time), typeof(TimeSpan?), typeof(TrnNullableTimePicker), null, BindingMode.TwoWay, propertyChanged: OnTimeChanged);

        public static readonly BindableProperty TimePickerProperty = BindableProperty.Create(nameof(TimeFormat), typeof(string), typeof(TrnNullableTimePicker), null);

        public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnNullableTimePicker), Color.Black);

        public bool IsEditable
        {
            get { return (bool)GetValue(IsEditableProperty); }
            set { SetValue(IsEditableProperty, value); }
        }

        public bool IsHeaderVisible
        {
            get { return (bool)GetValue(IsHeaderVisibleProperty); }
            set { SetValue(IsHeaderVisibleProperty, value); }
        }

        public string Header
        {
            get { return (string)GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }

        public TimeSpan? Time
        {
            get { return (TimeSpan?)GetValue(TimeProperty); }
            set { SetValue(TimeProperty, value); }
        }

        public string TimeFormat
        {
            get { return (string)GetValue(TimeFormatProperty); }
            set { SetValue(TimeFormatProperty, value); }
        }

        public Color TextColor
        {
            get { return (Color)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        static void OnTimeChanged(BindableObject bindable, object oldValue, object newValue)
        {
            // Property changed implementation goes here
            _ = true;
        }

        private void Entry_Focused(object sender, FocusEventArgs e)
        {
            if (IsEditable)
            {
                _oldColor = EntryBorder.BorderColor;
                EntryBorder.BorderColor = (Color)Application.Current.Resources["colorAccent"];
            }
        }

        private void Entry_Unfocused(object sender, FocusEventArgs e)
        {
            if (IsEditable)
            {
                EntryBorder.BorderColor = _oldColor;
            }
        }
    }
}