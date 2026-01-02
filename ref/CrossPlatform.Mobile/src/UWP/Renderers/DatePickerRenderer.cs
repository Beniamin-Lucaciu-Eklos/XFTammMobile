using System.ComponentModel;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using Xamarin.Forms.Platform.UWP;

[assembly: ExportRenderer(typeof(TrnDatePicker), typeof(Terranova.CrossPlatform.Mobile.UWP.Renderers.DatePickerRenderer))]
namespace Terranova.CrossPlatform.Mobile.UWP.Renderers
{
    public class DatePickerRenderer : ViewRenderer<TrnDatePicker, Windows.UI.Xaml.Controls.Button>, ITabStopOnDescendants
    {
        Brush _defaultBrush;
        bool _fontApplied;
        FontFamily _defaultFontFamily;

        protected override void Dispose(bool disposing)
        {
            if (disposing && Control is not null)
            {
                //Control.TimeChanged -= OnControlTimeChanged;
                Control.Loaded -= ControlOnLoaded;
                Control.Tapped -= Control_Tapped;
                (Control.Flyout as DatePickerFlyout).DatePicked -= DatePickerRenderer_DatePicked;
                (Control.Flyout as DatePickerFlyout).Closed -= DatePickerRenderer_Closed;
            }

            base.Dispose(disposing);
        }

        private void DatePickerRenderer_DatePicked(DatePickerFlyout sender, DatePickedEventArgs args)
        {
            _isReset = false;
            Element.SelectedDate = args.NewDate.Date;
        }

        protected override void OnElementChanged(ElementChangedEventArgs<TrnDatePicker> e)
        {
            base.OnElementChanged(e);

            if (e.NewElement is not null)
            {
                if (Control is null)
                {
                    var button = new FormsButton();
                    button.Content = (e.NewElement.SelectedDate.HasValue) ? e.NewElement.SelectedDate.Value.ToString(e.NewElement.Format) : e.NewElement.PlaceHolder;
                    button.Flyout = new DatePickerFlyout();

                    SetNativeControl(button);

                    //Control.BorderThickness = new Windows.UI.Xaml.Thickness(2);
                    //Control.BorderBrush = new Windows.UI.Xaml.Media.SolidColorBrush(Windows.UI.Colors.Gray);
                    Control.Background = new Windows.UI.Xaml.Media.SolidColorBrush(Windows.UI.Colors.Transparent);
                    Control.Foreground = new Windows.UI.Xaml.Media.SolidColorBrush(Windows.UI.Colors.Black);
                    Control.HorizontalContentAlignment = HorizontalAlignment.Left;
                    Control.Loaded += ControlOnLoaded;
                    Control.Tapped += Control_Tapped;
                    Control.FontSize = 18;
                    Control.MinWidth = 150;
                    Control.Style = Windows.UI.Xaml.Application.Current.Resources["TrnButtonStyle"] as Windows.UI.Xaml.Style;
                    (Control.Flyout as DatePickerFlyout).DatePicked += DatePickerRenderer_DatePicked;
                    (Control.Flyout as DatePickerFlyout).Closed += DatePickerRenderer_Closed;

                }
                UpdateDate();

            }
        }

        private void DatePickerRenderer_Closed(object sender, object e)
        {
            if (_isReset)
                Element.SelectedDate = null;
        }

        private void Control_Tapped(object sender, Windows.UI.Xaml.Input.TappedRoutedEventArgs e)
        {
            _isReset = true;
            Control.Flyout.ShowAt(Control);
        }
        bool _isReset = true;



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
            if (e.PropertyName == TrnDatePicker.SelectedDateProperty.PropertyName)
                UpdateDate();
            else if (e.PropertyName == TrnDatePicker.TextColorProperty.PropertyName)
                UpdateTextColor();
            else if (e.PropertyName == TrnDatePicker.FontAttributesProperty.PropertyName || e.PropertyName == TrnDatePicker.FontFamilyProperty.PropertyName || e.PropertyName == TrnDatePicker.FontSizeProperty.PropertyName)
                UpdateFont();

        }


        void UpdateFont()
        {
            if (Control is null)
                return;

            TrnDatePicker datePicker = Element;

            if (datePicker is null)
                return;

            bool datePickerIsDefault = datePicker.FontFamily is null && datePicker.FontSize == Xamarin.Forms.Device.GetNamedSize(Xamarin.Forms.NamedSize.Default, typeof(TrnDatePicker), true) && datePicker.FontAttributes == Xamarin.Forms.FontAttributes.None;

            if (datePickerIsDefault && !_fontApplied)
                return;

            if (datePickerIsDefault)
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

        void UpdateDate()
        {
            var val = Element.SelectedDate;
            Control.Content = (Element.SelectedDate.HasValue) ? Element.SelectedDate.Value.ToString(Element.Format) : Element.PlaceHolder;
        }

        //void UpdateCharacterSpacing()
        //{
        //	Control.CharacterSpacing = Element.CharacterSpacing.ToEm();
        //}

        void UpdateTextColor()
        {
            Xamarin.Forms.Color color = Element.TextColor;
            Control.Foreground = color.IsDefault ? (_defaultBrush ?? color.ToBrush()) : color.ToBrush();
        }


    }

    class TrnFormsButton : FormsButton
    {

    }
}
