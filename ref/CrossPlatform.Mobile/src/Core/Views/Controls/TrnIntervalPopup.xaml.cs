using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnIntervalPopup : Frame, IDialogAware
    {
        private List<string> _hours;
        private List<string> _minutes;
        private List<string> _seconds;

        private TaskCompletionSource<ButtonType> _result = new TaskCompletionSource<ButtonType>();

        public event Action<IDialogParameters> RequestClose;

        public TrnIntervalPopup(TimeSpan? startValue, string okText, string cancelText, string clearText)
        {
            InitializeComponent();
            Initialize(startValue, okText, cancelText, clearText);
        }

        private void Initialize(TimeSpan? startValue, string okText, string cancelText, string clearText)
        {
            _hours = new List<string>();
            _minutes = new List<string>();
            _seconds = new List<string>();

            for (int i = 0; i < 60; i++)
            {
                var add = i.ToString().PadLeft(2, '0');
                if (i < 24)
                    _hours.Add(add);

                _minutes.Add(i.ToString().PadLeft(2, '0'));
                _seconds.Add(i.ToString().PadLeft(2, '0'));
            }

            if (startValue.HasValue)
            {
                SelectedHours = startValue.Value.Hours;
                SelectedMinutes = startValue.Value.Minutes;
                SelectedSeconds = startValue.Value.Seconds;
            }

            if (clearText.IsNullOrEmpty())
            {
                btnClear.IsVisible = false;
                lineClear.IsVisible = false;
            }
            else
                btnClear.Text = clearText;

            btnOk.Text = okText;
            btnCancel.Text = cancelText;
        }

        private void btnOk_Clicked(object sender, EventArgs e)
        {
            _result.TrySetResult(ButtonType.OK);
            RequestClose.Invoke(null);
        }

        private void btnClear_Clicked(object sender, EventArgs e)
        {
            _result.TrySetResult(ButtonType.Clear);
            RequestClose.Invoke(null);
        }

        private void btnCancel_Clicked(object sender, EventArgs e)
        {
            _result.TrySetResult(ButtonType.Cancel);
            RequestClose.Invoke(null);
        }

        public bool CanCloseDialog()
        {
            return true;
        }

        public void OnDialogClosed()
        {
            if (!_result.Task.IsCompleted)
                _result.TrySetResult(ButtonType.Cancel);
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
        }

        public int SelectedHours
        {
            get => (int)GetValue(SelectedHoursProperty);
            set => SetValue(SelectedHoursProperty, value);
        }


        public int SelectedMinutes
        {
            get => (int)GetValue(SelectedMinutesProperty);
            set => SetValue(SelectedMinutesProperty, value);
        }

        public int SelectedSeconds
        {
            get => (int)GetValue(SelectedSecondsProperty);
            set => SetValue(SelectedSecondsProperty, value);
        }


        public List<string> HoursSource
        {
            get => _hours;
        }

        public List<string> MinutesSource
        {
            get => _minutes;
        }

        public List<string> SecondsSource
        {
            get => _seconds;
        }

        public static readonly BindableProperty IsHoursVisibleProperty = BindableProperty.Create(nameof(IsHoursVisible), typeof(bool), typeof(TrnValidatedIntervalPicker), true);

        public static readonly BindableProperty IsSecondsVisibleProperty = BindableProperty.Create(nameof(IsSecondsVisible), typeof(bool), typeof(TrnValidatedIntervalPicker), true);

        public static readonly BindableProperty SelectedHoursProperty = BindableProperty.Create(nameof(SelectedHours), typeof(int), typeof(TrnValidatedIntervalPicker), 0);

        public static readonly BindableProperty SelectedMinutesProperty = BindableProperty.Create(nameof(SelectedMinutes), typeof(int), typeof(TrnValidatedIntervalPicker), 0);

        public static readonly BindableProperty SelectedSecondsProperty = BindableProperty.Create(nameof(SelectedSeconds), typeof(int), typeof(TrnValidatedIntervalPicker), 0);

        public bool IsHoursVisible
        {
            get { return (bool)GetValue(IsHoursVisibleProperty); }
            set { SetValue(IsHoursVisibleProperty, value); }
        }

        public bool IsSecondsVisible
        {
            get { return (bool)GetValue(IsSecondsVisibleProperty); }
            set { SetValue(IsSecondsVisibleProperty, value); }
        }

        public TaskCompletionSource<ButtonType> Result { get => _result; }
    }

    public enum ButtonType
    {
        OK,
        Cancel,
        Clear
    }
}