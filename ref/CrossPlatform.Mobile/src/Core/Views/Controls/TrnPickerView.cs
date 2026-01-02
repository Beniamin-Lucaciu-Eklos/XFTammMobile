using System.Collections;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public class TrnPickerView : View
    {
        public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(nameof(ItemsSource),
            typeof(IEnumerable), typeof(TrnPickerView), null);

        public IEnumerable ItemsSource
        {
            get { return (IEnumerable)GetValue(ItemsSourceProperty); }
            set { SetValue(ItemsSourceProperty, value); }
        }

        public static readonly BindableProperty SelectedIndexProperty =
            BindableProperty.Create(nameof(SelectedIndex), typeof(int), typeof(TrnPickerView), -1, BindingMode.TwoWay,
                coerceValue: CoerceSelectedIndex);


        public int SelectedIndex
        {
            get { return (int)GetValue(SelectedIndexProperty); }
            set { SetValue(SelectedIndexProperty, value); }
        }

        private static object CoerceSelectedIndex(BindableObject bindable, object value)
        {
            if (value is null)
                return 0;

            return value;
        }

        public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(nameof(FontSize), typeof(double), typeof(TrnPickerView), -1.0,
               defaultValueCreator: bindable => Device.GetNamedSize(NamedSize.Default, (TrnPickerView)bindable),
               coerceValue: CoerceFontSize);

        public double FontSize
        {
            get { return (double)GetValue(FontSizeProperty); }
            set { SetValue(FontSizeProperty, value); }
        }

        private static object CoerceFontSize(BindableObject bindable, object value)
        {
            if (value is null)
            {
                return Device.GetNamedSize(NamedSize.Default, (TrnPickerView)bindable);
            }
            return value;
        }

        public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(TrnPickerView), default(string));

        public string FontFamily
        {
            get { return (string)GetValue(FontFamilyProperty); }
            set { SetValue(FontFamilyProperty, value); }
        }
    }
}
