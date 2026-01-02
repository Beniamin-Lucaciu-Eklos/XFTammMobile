using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Terranova.CrossPlatform.Mobile.MVVM.Behaviors;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidatedSearchBox : TrnValidationView
    {
        public TrnValidatedSearchBox()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty FontProperty = BindableProperty.Create(nameof(Font),
            typeof(Font), typeof(TrnValidatedSearchBox), default(Font));

        public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily),
            typeof(string), typeof(TrnValidatedSearchBox), default(string));

        public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(nameof(FontSize),
            typeof(double), typeof(TrnValidatedSearchBox), 18.0);

        public static readonly BindableProperty FontAttributesProperty = BindableProperty.Create(nameof(FontAttributes),
            typeof(FontAttributes), typeof(TrnValidatedSearchBox), FontAttributes.None);

        public double FontSize
        {
            get { return (double)GetValue(FontSizeProperty); }
            set { SetValue(FontSizeProperty, value); }
        }

        public string FontFamily
        {
            get { return (string)GetValue(FontFamilyProperty); }
            set { SetValue(FontFamilyProperty, value); }
        }

        public Font Font
        {
            get { return (Font)GetValue(FontProperty); }
            set { SetValue(FontFamilyProperty, value); }
        }

        public FontAttributes FontAttributes
        {
            get { return (FontAttributes)GetValue(FontAttributesProperty); }
            set { SetValue(FontAttributesProperty, value); }
        }

        public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text),
            typeof(string),
            typeof(TrnValidatedSearchBox),
            default(string),
            BindingMode.TwoWay);

        public static readonly BindableProperty SelectAllOnFocusProperty = BindableProperty.Create(nameof(SelectAllOnFocus), typeof(bool), typeof(TrnValidatedSearchBox), false);

        public static readonly BindableProperty HorizontalTextAlignmentProperty = BindableProperty.Create(nameof(HorizontalTextAlignment), typeof(TextAlignment), typeof(TrnValidatedSearchBox), TextAlignment.Start);

        public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnValidatedSearchBox), Color.Black);

        public bool SelectAllOnFocus
        {
            get { return (bool)GetValue(SelectAllOnFocusProperty); }
            set { SetValue(SelectAllOnFocusProperty, value); }
        }

        public new bool IsFocused
        {
            get { return (bool)GetValue(IsFocusedProperty); }
            set { SetValue(IsFocusedProperty, value); }
        }

        public TextAlignment HorizontalTextAlignment
        {
            get { return (TextAlignment)GetValue(HorizontalTextAlignmentProperty); }
            set { SetValue(HorizontalTextAlignmentProperty, value); }
        }

        public Color TextColor
        {
            get { return (Color)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        public static readonly BindableProperty ShowRightFontIconProperty = BindableProperty.Create(nameof(ShowRightFontIcon),
            typeof(bool), typeof(TrnValidatedSearchBox), false);
        public bool ShowRightFontIcon
        {
            get { return (bool)GetValue(ShowRightFontIconProperty); }
            set { SetValue(ShowRightFontIconProperty, value); }
        }

        public static readonly BindableProperty RightFontIconProperty = BindableProperty.Create(nameof(RightFontIcon),
            typeof(string), typeof(TrnValidatedSearchBox), TrnIconFont.Search);
        public string RightFontIcon
        {
            get { return (string)GetValue(RightFontIconProperty); }
            set { SetValue(RightFontIconProperty, value); }
        }

        public static readonly BindableProperty EntryCommandProperty = BindableProperty.Create(nameof(EntryCommand),
            typeof(ICommand), typeof(TrnValidatedSearchBox), null);
        public ICommand EntryCommand
        {
            get { return (ICommand)GetValue(EntryCommandProperty); }
            set { SetValue(EntryCommandProperty, value); }
        }

        public static readonly BindableProperty EntryCommandParameterProperty = BindableProperty.Create(nameof(EntryCommandParameter),
            typeof(object), typeof(TrnValidatedSearchBox), null);
        public object EntryCommandParameter
        {
            get { return (object)GetValue(EntryCommandParameterProperty); }
            set { SetValue(EntryCommandParameterProperty, value); }
        }

        private void TrnValidationControl_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsVisibleProperty.PropertyName)
                _self.ColumnDefinitions[1].Width = ((TrnValidationControl)sender).IsVisible ? 36 : 0;
        }
    }
}