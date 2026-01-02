using System;
using System.ComponentModel;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Platform.UWP;

[assembly: ExportRenderer(typeof(TrnTimePicker), typeof(Terranova.CrossPlatform.Mobile.UWP.Renderers.TimePickerRenderer))]
namespace Terranova.CrossPlatform.Mobile.UWP.Renderers
{
    public class TimePickerRenderer : ViewRenderer<TrnTimePicker, FormsButton>, ITabStopOnDescendants
    {
        Windows.UI.Xaml.Media.Brush _defaultBrush;
        bool _fontApplied;
        FontFamily _defaultFontFamily;

        protected override void Dispose(bool disposing)
        {
            if (disposing && Control is not null)
            {
                //Control.TimeChanged -= OnControlTimeChanged;
                Control.Loaded -= ControlOnLoaded;
                Control.Tapped -= Control_Tapped;
                (Control.Flyout as TimePickerFlyout).TimePicked -= NullableTimePickerRenderer_TimePicked;
                (Control.Flyout as TimePickerFlyout).Closed -= NullableTimePickerRenderer_Closed;
            }

            base.Dispose(disposing);
        }

        protected override void OnElementChanged(ElementChangedEventArgs<TrnTimePicker> e)
        {
            base.OnElementChanged(e);

            if (e.NewElement is not null)
            {
                if (Control is null)
                {
                    var button = new FormsButton();
                    button.Content = (e.NewElement.SelectedTime.HasValue) ? DateTime.Now.Date.Add(e.NewElement.SelectedTime.Value).ToString(e.NewElement.Format) : e.NewElement.PlaceHolder;
                    button.Flyout = new TimePickerFlyout();

                    SetNativeControl(button);

                    Control.BorderThickness = new Windows.UI.Xaml.Thickness(2);
                    Control.BorderBrush = new Windows.UI.Xaml.Media.SolidColorBrush(Windows.UI.Colors.Gray);
                    Control.Background = new Windows.UI.Xaml.Media.SolidColorBrush(Windows.UI.Colors.Transparent);
                    Control.Loaded += ControlOnLoaded;
                    Control.Tapped += Control_Tapped;
                    Control.FontSize = 18;
                    Control.MinWidth = 150;
                    Control.Style = Windows.UI.Xaml.Application.Current.Resources["TrnButtonStyle"] as Windows.UI.Xaml.Style;
                    (Control.Flyout as TimePickerFlyout).TimePicked += NullableTimePickerRenderer_TimePicked;
                    (Control.Flyout as TimePickerFlyout).Closed += NullableTimePickerRenderer_Closed;
                }
                //else
                //{
                //	WireUpFormsVsm();
                //}

                UpdateDisplayedTime();
                //UpdateCharacterSpacing();
                //UpdateFlowDirection();
            }
        }

        private void NullableTimePickerRenderer_Closed(object sender, object e)
        {
            if (_isReset)
                Element.SelectedTime = null;
        }

        private void Control_Tapped(object sender, Windows.UI.Xaml.Input.TappedRoutedEventArgs e)
        {
            _isReset = true;
            Control.Flyout.ShowAt(Control);
        }
        bool _isReset = true;

        private void NullableTimePickerRenderer_TimePicked(TimePickerFlyout sender, TimePickedEventArgs args)
        {
            _isReset = false;
            Element.SelectedTime = args.NewTime;
        }

        void ControlOnLoaded(object sender, RoutedEventArgs routedEventArgs)
        {
            // The defaults from the control template won't be available
            // right away; we have to wait until after the template has been applied
            _defaultBrush = Control.Foreground;
            _defaultFontFamily = Control.FontFamily;
            UpdateFont();
            UpdateTextColor();
        }



        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnElementPropertyChanged(sender, e);

            if (e.PropertyName == TrnTimePicker.SelectedTimeProperty.PropertyName)
                UpdateDisplayedTime();
            else if (e.PropertyName == TrnTimePicker.TextColorProperty.PropertyName)
                UpdateTextColor();
            else if (e.PropertyName == TrnTimePicker.FontAttributesProperty.PropertyName || e.PropertyName == TrnTimePicker.FontFamilyProperty.PropertyName || e.PropertyName == TrnTimePicker.FontSizeProperty.PropertyName)
                UpdateFont();

            //else if (e.PropertyName is nullableTimePicker.CharacterSpacingProperty.PropertyName)
            //	UpdateCharacterSpacing();

            //if (e.PropertyName == VisualElement.FlowDirectionProperty.PropertyName)
            //	UpdateFlowDirection();
        }

        protected override bool PreventGestureBubbling { get; set; } = false;

        //void UpdateFlowDirection()
        //{
        //	Control.UpdateFlowDirection(Element);
        //}

        void PickerOnForceInvalidate(object sender, EventArgs eventArgs)
        {
            ((IVisualElementController)Element)?.InvalidateMeasure(InvalidationTrigger.SizeRequestChanged);
        }

        void UpdateFont()
        {
            if (Control is null)
                return;

            TrnTimePicker timePicker = Element;

            if (timePicker is null)
                return;

            bool timePickerIsDefault = timePicker.FontFamily is null && timePicker.FontSize == Device.GetNamedSize(NamedSize.Default, typeof(TrnTimePicker), true) && timePicker.FontAttributes == FontAttributes.None;

            if (timePickerIsDefault && !_fontApplied)
                return;

            if (timePickerIsDefault)
            {
                // ReSharper disable AccessToStaticMemberViaDerivedType
                Control.ClearValue(ComboBox.FontStyleProperty);
                Control.ClearValue(ComboBox.FontSizeProperty);
                Control.ClearValue(ComboBox.FontFamilyProperty);
                Control.ClearValue(ComboBox.FontWeightProperty);
                Control.ClearValue(ComboBox.FontStretchProperty);
                // ReSharper restore AccessToStaticMemberViaDerivedType
            }
            //else
            //{
            //	Control.ApplyFont(timePicker);
            //}

            _fontApplied = true;
        }

        private void UpdateDisplayedTime()
        {
            string displayedTime = Element.SelectedTime is not null ? DateTime.Now.Date.Add(Element.SelectedTime.Value).ToString(Element.Format) : null;
            Control.Content = displayedTime;
        }

        //void UpdateCharacterSpacing()
        //{
        //	Control.CharacterSpacing = Element.CharacterSpacing.ToEm();
        //}

        void UpdateTextColor()
        {
            Color color = Element.TextColor;
            Control.Foreground = color.IsDefault ? (_defaultBrush ?? color.ToBrush()) : color.ToBrush();
        }
    }
}