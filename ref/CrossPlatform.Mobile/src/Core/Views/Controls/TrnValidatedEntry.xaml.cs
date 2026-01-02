using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Terranova.CrossPlatform.Mobile.MVVM.Behaviors;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidatedEntry : TrnValidationView
    {
        private const string NotNumericRegex = "[^0-9]";
        private const string NotNumericExceptCommaSeparatorsRegex = "[^,.0-9]";

        private Color _oldColor;

        public TrnValidatedEntry()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty FontProperty = BindableProperty.Create(nameof(Font), typeof(Font), typeof(TrnEntry), default(Font));

        public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(TrnEntry), default(string));

        public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(nameof(FontSize), typeof(double), typeof(TrnEntry), 18.0);

        public static readonly BindableProperty FontAttributesProperty = BindableProperty.Create(nameof(FontAttributes), typeof(FontAttributes), typeof(TrnEntry), FontAttributes.None);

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

        protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            try
            {
                base.OnPropertyChanged(propertyName);

                if (!MaskedChanges)
                {
                    using (MaskChanges())
                    {
                        SetNumericBindablePropertyIfNeeded(TextAsIntProperty, propertyName, () => Text.TryParseAsInt());
                        SetNumericBindablePropertyIfNeeded(TextAsUIntProperty, propertyName, () => Text.TryParseAsUInt());
                        SetNumericBindablePropertyIfNeeded(TextAsDoubleProperty, propertyName, () => Text.TryParseAsDouble());
                        SetNumericBindablePropertyIfNeeded(TextAsFloatProperty, propertyName, () => Text.TryParseAsFloat());
                        SetNumericBindablePropertyIfNeeded(TextAsDecimalProperty, propertyName, () => Text.TryParseAsDecimal());
                    }
                }
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        private void SetNumericBindablePropertyIfNeeded(BindableProperty numericBindableProperty, string propertyNameChanged, Func<object> getParsedNumericBindablePropertyValue)
        {
            bool isSetNumericBindableProperty = IsSet(numericBindableProperty);
            if (propertyNameChanged == TextProperty.PropertyName && isSetNumericBindableProperty)
            {
                object numericParsedBindablePropertyValue = getParsedNumericBindablePropertyValue();
                SetValue(numericBindableProperty, numericParsedBindablePropertyValue);
            }
            else if (propertyNameChanged == numericBindableProperty.PropertyName && isSetNumericBindableProperty)
            {
                object numericBindablePropertyValue = GetValue(numericBindableProperty);
                Text = string.Format(CultureInfo.CurrentCulture, "{0}", numericBindablePropertyValue);
            }
        }

        private bool IsNumeric()
        {
            bool isNumeric = IsSet(TextAsIntProperty);
            isNumeric |= IsSet(TextAsUIntProperty);
            isNumeric |= IsSet(TextAsDoubleProperty);
            isNumeric |= IsSet(TextAsFloatProperty);
            isNumeric |= IsSet(TextAsDecimalProperty);

            return isNumeric;
        }

        private static object OnTextCoerceValue(BindableObject bindable, object value)
        {
            try
            {
                var validatedEntry = bindable as TrnValidatedEntry;
                if (validatedEntry.IsNumeric())
                {
                    string invalidNumericRegex = validatedEntry.GetInvalidNumericRegex();
                    value = validatedEntry.GetOldNumericValueIfInvalid(value, invalidNumericRegex);
                }

                return value;
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        private string GetInvalidNumericRegex()
        {
            return IsSet(TextAsIntProperty) || IsSet(TextAsUIntProperty) ? NotNumericRegex : NotNumericExceptCommaSeparatorsRegex;
        }

        private object GetOldNumericValueIfInvalid(object newValue, string invalidNumericRegex)
        {
            try
            {
                string input = !newValue.IsNullOrWhiteSpace() ? newValue.ToString() : string.Empty;
                bool isInvalidNumericValue = System.Text.RegularExpressions.Regex.IsMatch(input, invalidNumericRegex);
                if (isInvalidNumericValue)
                {
                    newValue = GetValue(TextProperty);
                    OnPropertyChanged(TextProperty.PropertyName);
                }

                return newValue;
            }
            catch (Exception ex)
            {
                TrnMobileApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }

        public void AddEventToCommandBehaviorToEntry(EventToCommandBehavior behavior)
        {
            inputEntry.Behaviors.Add(behavior);
        }

        public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text),
            typeof(string),
            typeof(TrnEntry),
            default(string),
            BindingMode.TwoWay,
            coerceValue: OnTextCoerceValue);

        public static readonly BindableProperty TextAsIntProperty = BindableProperty.Create(nameof(TextAsInt), typeof(int?), typeof(TrnEntry),
            null, BindingMode.TwoWay);

        public static readonly BindableProperty TextAsUIntProperty = BindableProperty.Create(nameof(TextAsUInt), typeof(uint?), typeof(TrnEntry),
           null, BindingMode.TwoWay);

        public static readonly BindableProperty TextAsDoubleProperty = BindableProperty.Create(nameof(TextAsDouble), typeof(double?), typeof(TrnEntry),
           null, BindingMode.TwoWay);

        public static readonly BindableProperty TextAsFloatProperty = BindableProperty.Create(nameof(TextAsFloat), typeof(float?), typeof(TrnEntry),
           null, BindingMode.TwoWay);

        public static readonly BindableProperty TextAsDecimalProperty = BindableProperty.Create(nameof(TextAsDecimal), typeof(decimal?), typeof(TrnEntry),
          null, BindingMode.TwoWay);

        public static readonly BindableProperty KeyboardProperty = BindableProperty.Create(nameof(Keyboard), typeof(Keyboard), typeof(TrnEntry), InputView.KeyboardProperty.DefaultValue);

        public static readonly BindableProperty IsPasswordProperty = BindableProperty.Create(nameof(IsPassword), typeof(bool), typeof(TrnEntry), false);

        public static readonly BindableProperty MaxLengthProperty = BindableProperty.Create(nameof(MaxLength), typeof(int), typeof(TrnValidatedEntry), int.MaxValue);

        public static readonly BindableProperty PlaceholderColorProperty = BindableProperty.Create(nameof(PlaceholderColor), typeof(Color), typeof(TrnValidatedEntry), Color.Black);

        public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(nameof(Placeholder), typeof(string), typeof(TrnValidatedEntry));

        public static readonly BindableProperty SelectAllOnFocusProperty = BindableProperty.Create(nameof(SelectAllOnFocus), typeof(bool), typeof(TrnValidatedEntry), false);

        public static readonly BindableProperty HorizontalTextAlignmentProperty = BindableProperty.Create(nameof(HorizontalTextAlignment), typeof(TextAlignment), typeof(TrnValidatedEntry), TextAlignment.Start);

        public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnValidatedEntry), Color.Black);

        public static readonly BindableProperty ReturnTypeProperty = BindableProperty.Create(nameof(ReturnType), typeof(ReturnType), typeof(TrnValidatedEntry), ReturnType.Default);

        public ReturnType ReturnType
        {
            get { return (ReturnType)GetValue(ReturnTypeProperty); }
            set { SetValue(ReturnTypeProperty, value); }
        }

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

        public string Placeholder
        {
            get { return (string)GetValue(PlaceholderProperty); }
            set { SetValue(PlaceholderProperty, value); }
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

        public Color PlaceholderColor
        {
            get { return (Color)GetValue(PlaceholderColorProperty); }
            set { SetValue(PlaceholderColorProperty, value); }
        }

        public Keyboard Keyboard
        {
            get { return (Keyboard)GetValue(KeyboardProperty); }
            set { SetValue(KeyboardProperty, value); }
        }

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        public bool IsPassword
        {
            get { return (bool)GetValue(IsPasswordProperty); }
            set { SetValue(IsPasswordProperty, value); }
        }

        public int? TextAsInt
        {
            get { return (int?)GetValue(TextAsIntProperty); }
            set { SetValue(TextAsIntProperty, value); }
        }

        public uint? TextAsUInt
        {
            get { return (uint?)GetValue(TextAsUIntProperty); }
            set { SetValue(TextAsUIntProperty, value); }
        }

        public double? TextAsDouble
        {
            get { return (double?)GetValue(TextAsDoubleProperty); }
            set { SetValue(TextAsDoubleProperty, value); }
        }

        public float? TextAsFloat
        {
            get { return (float?)GetValue(TextAsFloatProperty); }
            set { SetValue(TextAsFloatProperty, value); }
        }

        public decimal? TextAsDecimal
        {
            get { return (decimal?)GetValue(TextAsDecimalProperty); }
            set { SetValue(TextAsDecimalProperty, value); }
        }

        public int MaxLength
        {
            get { return (int)GetValue(MaxLengthProperty); }
            set { SetValue(MaxLengthProperty, value); }
        }

        private void Entry_Focused(object sender, FocusEventArgs e)
        {
            if (IsEditable)
            {
                _oldColor = EntryBorder.BorderColor;
                EntryBorder.BorderColor = (Color)Application.Current.Resources[Colors.AccentColorKey];
            }
        }

        private void Entry_Unfocused(object sender, FocusEventArgs e)
        {
            if (IsEditable)
            {
                EntryBorder.BorderColor = _oldColor;
            }
        }

        private void TrnValidationControl_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsVisibleProperty.PropertyName)
                _self.ColumnDefinitions[1].Width = ((TrnValidationControl)sender).IsVisible ? 36 : 0;
        }
    }
}