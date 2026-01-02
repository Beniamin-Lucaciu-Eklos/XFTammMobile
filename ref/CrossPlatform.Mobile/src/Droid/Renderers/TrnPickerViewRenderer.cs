using Android.Content;
using Android.Graphics;
using Android.Util;
using Android.Widget;
using System.Collections.Generic;
using System.ComponentModel;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Terranova.CrossPlatform.Mobile.Droid.Renderers;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

//TMBL DAN
[assembly: ExportRenderer(typeof(TrnPickerView), typeof(TrnPickerViewRenderer))]
namespace Terranova.CrossPlatform.Mobile.Droid.Renderers
{
    public class TrnPickerViewRenderer : ViewRenderer<TrnPickerView, NumberPicker>
    {
        Context _context;
        public TrnPickerViewRenderer(Context context) : base(context)
        {
            _context = context;
        }
        protected override void OnElementChanged(ElementChangedEventArgs<TrnPickerView> e)
        {
            base.OnElementChanged(e);

            if (Control is null)
                SetNativeControl(new NumberPicker(_context));
            else
                Control.ValueChanged -= Control_ValueChanged;

            if (e.NewElement is not null)
            {
                Control.ValueChanged += Control_ValueChanged;
                UpdateItemsSource();
                UpdateSelectedIndex();
                UpdateFont();
            }
        }

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnElementPropertyChanged(sender, e);

            if (e.PropertyName == TrnPickerView.ItemsSourceProperty.PropertyName)
            {
                UpdateItemsSource();
            }
            else if (e.PropertyName == TrnPickerView.SelectedIndexProperty.PropertyName)
            {
                UpdateSelectedIndex();
            }
            else if (e.PropertyName == TrnPickerView.FontFamilyProperty.PropertyName)
            {
                UpdateFont();
            }
            else if (e.PropertyName == TrnPickerView.FontSizeProperty.PropertyName)
            {
                UpdateFont();
            }
        }

        private void UpdateItemsSource()
        {
            var arr = new List<string>();
            if (Element.ItemsSource is not null)
            {
                foreach (var item in Element.ItemsSource)
                {
                    arr.Add(item.ToString());
                }

            }

            if (arr.Count > 0)
            {
                int newMax = arr.Count - 1;
                if (newMax < Control.Value)
                {
                    Element.SelectedIndex = newMax;
                }

                var extend = Control.MaxValue <= newMax;

                if (extend)
                {
                    Control.SetDisplayedValues(arr.ToArray());
                }

                Control.MaxValue = newMax;
                Control.MinValue = 0;

                if (!extend)
                {
                    Control.SetDisplayedValues(arr.ToArray());
                }
            }
        }

        private void UpdateSelectedIndex()
        {
            if (Element.SelectedIndex < Control.MinValue || Element.SelectedIndex >= Control.MaxValue)
            {
                return;
            }

            Control.Value = Element.SelectedIndex;
        }

        void UpdateFont()
        {
            Xamarin.Forms.Font font = string.IsNullOrEmpty(Element.FontFamily) ?
                Font.SystemFontOfSize(Element.FontSize) :
                Font.OfSize(Element.FontFamily, Element.FontSize);

            SetTextSize(Control, font.ToTypeface(), (float)(Element.FontSize * Context.Resources.DisplayMetrics.Density));
        }

        void Control_ValueChanged(object sender, NumberPicker.ValueChangeEventArgs e)
        {
            Element.SelectedIndex = e.NewVal;
        }

        /// <summary>
        /// NumberPicker の文字サイズを変更するハック
        /// </summary>
        /// <see cref="http://stackoverflow.com/questions/22962075/change-the-text-color-of-numberpicker"/>
        /// <param name="numberPicker">Number picker.</param>
        /// <param name="textSizeInSp">Text size in pixel.</param>
        private static void SetTextSize(NumberPicker numberPicker, Typeface fontFamily, float textSizeInSp)
        {
            int count = numberPicker.ChildCount;
            for (int i = 0; i < count; i++)
            {
                var child = numberPicker.GetChildAt(i);
                var editText = child as EditText;

                if (editText is not null)
                {
                    try
                    {
                        var selectorWheelPaintField = numberPicker.Class
                            .GetDeclaredField("mSelectorWheelPaint");
                        selectorWheelPaintField.Accessible = true;
                        ((Paint)selectorWheelPaintField.Get(numberPicker)).TextSize = textSizeInSp;
                        editText.Typeface = fontFamily;
                        editText.SetTextSize(ComplexUnitType.Px, textSizeInSp);
                        numberPicker.Invalidate();
                    }
                    catch (System.Exception e)
                    {
                        System.Diagnostics.Debug.WriteLine("SetNumberPickerTextColor failed.", e);
                    }
                }
            }
        }
    }
}