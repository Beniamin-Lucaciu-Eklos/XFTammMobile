using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidatedIntervalPicker : TrnValidationView
    {
        public TrnValidatedIntervalPicker()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty IsHeaderVisibleProperty = BindableProperty.Create(nameof(IsHeaderVisible), typeof(bool), typeof(TrnValidatedIntervalPicker), true);

        public bool IsHeaderVisible
        {
            get { return (bool)GetValue(IsHeaderVisibleProperty); }
            set { SetValue(IsHeaderVisibleProperty, value); }
        }

        public static readonly BindableProperty TimeProperty = BindableProperty.Create(nameof(Time), typeof(TimeSpan?), typeof(TrnValidatedIntervalPicker), null, BindingMode.TwoWay, propertyChanged: OnTimeChanged);

        public static readonly BindableProperty IsHoursVisibleProperty = BindableProperty.Create(nameof(IsHoursVisible), typeof(bool), typeof(TrnValidatedIntervalPicker), true, propertyChanged: OnIsHoursVisibleChanged);

        public static readonly BindableProperty IsSecondsVisibleProperty = BindableProperty.Create(nameof(IsSecondsVisible), typeof(bool), typeof(TrnValidatedIntervalPicker), true, propertyChanged: OnIsSecondsVisibleChanged);

        public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnValidatedIntervalPicker), Color.Black);

        static void OnTimeChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (oldValue == newValue)
                return;
            var picker = bindable as TrnValidatedIntervalPicker;
            picker.Time = newValue as TimeSpan?;
        }

        static void OnIsHoursVisibleChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (oldValue == newValue)
                return;

            var picker = bindable as TrnValidatedIntervalPicker;
            picker.SetIsHoursVisible((bool)newValue);
        }

        static void OnIsSecondsVisibleChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (oldValue == newValue)
                return;
            var picker = bindable as TrnValidatedIntervalPicker;
            picker.SetIsSecondsVisible((bool)newValue);
        }

        public void SetIsHoursVisible(bool isVisible)
        {
        }

        public void SetIsSecondsVisible(bool isVisible)
        {
        }

        public TimeSpan? Time
        {
            get { return (TimeSpan?)GetValue(TimeProperty); }
            set { SetValue(TimeProperty, value); }
        }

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

        public Color TextColor
        {
            get { return (Color)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        private void TrnValidationControl_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsVisibleProperty.PropertyName)
                _self.ColumnDefinitions[1].Width = ((TrnValidationControl)sender).IsVisible ? 36 : 0;
        }
    }
}