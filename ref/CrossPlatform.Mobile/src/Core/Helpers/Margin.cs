using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Helpers
{
    public static class Margin
    {
        public static readonly BindableProperty LeftProperty = BindableProperty.CreateAttached("Left", typeof(double), typeof(Margin), 0.0,
                                    propertyChanged: OnLeftChanged);

        public static void SetLeftProperty(BindableObject view, bool hasBorder)
        {
            view.SetValue(LeftProperty, hasBorder);
        }

        public static double GetLeftProperty(BindableObject view)
        {
            return (double)view.GetValue(LeftProperty);
        }

        static void OnLeftChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var view = bindable as View;
            var margin = (double)newValue;
            if (view is null || margin < 0)
            {
                return;
            }
            view.Margin = new Thickness(margin, view.Margin.Top, view.Margin.Right, view.Margin.Bottom);
        }
    }
}
