using Terranova.CrossPlatform.Mobile.Core.Effects;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Terranova.CrossPlatform.Mobile.MVVM.Behaviors;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnValidatedEntryPassword : TrnValidationView
    {
        private Color _lastColor;

        public TrnValidatedEntryPassword()
        {
            InitializeComponent();
        }


        //public static readonly BindableProperty MinimumLegthProperty = BindableProperty.Create(nameof(MinimumLegth), typeof(int), typeof(TrnValidatedEntryPassword), 0,BindingMode.TwoWay,propertyChanged: OnMinimumLegthChanged);

        public static readonly BindableProperty FontProperty = BindableProperty.Create(nameof(Font), typeof(Font), typeof(TrnValidatedEntryPassword), default(Font));

        public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(TrnValidatedEntryPassword), default(string));

        public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(nameof(FontSize), typeof(double), typeof(TrnValidatedEntryPassword), 18.0);

        public static readonly BindableProperty FontAttributesProperty = BindableProperty.Create(nameof(FontAttributes), typeof(FontAttributes), typeof(TrnValidatedEntryPassword), FontAttributes.None);

        //public int MinimumLegth
        //{
        //    get { return (int)GetValue(MinimumLegthProperty); }
        //    set { SetValue(MinimumLegthProperty, value); }
        //}

        //static void OnMinimumLegthChanged(BindableObject bindable, object oldValue, object newValue)
        //{
        //    // Property changed implementation goes here
        //}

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

        public void AddEventToCommandBehaviorToEntry(EventToCommandBehavior behavior)
        {
            inputEntry.Behaviors.Add(behavior);
        }

        public static readonly BindableProperty TextProperty =
            BindableProperty.Create(nameof(Text),
            typeof(string),
            typeof(TrnValidatedEntryPassword),
            default(string),
            BindingMode.TwoWay);

        public static readonly BindableProperty KeyboardProperty =
            BindableProperty.Create(nameof(Keyboard), typeof(Keyboard), typeof(TrnValidatedEntryPassword), InputView.KeyboardProperty.DefaultValue);

        public static readonly BindableProperty MaxLengthProperty =
            BindableProperty.Create(nameof(MaxLength), typeof(int), typeof(TrnValidatedEntryPassword), int.MaxValue);

        public static readonly BindableProperty PlaceholderColorProperty =
            BindableProperty.Create(nameof(PlaceholderColor), typeof(Color), typeof(TrnValidatedEntryPassword), Color.Black);

        public static readonly BindableProperty PlaceholderProperty =
            BindableProperty.Create(nameof(Placeholder), typeof(string), typeof(TrnValidatedEntryPassword));

        public static readonly BindableProperty SelectAllOnFocusProperty =
            BindableProperty.Create(nameof(SelectAllOnFocus), typeof(bool), typeof(TrnValidatedEntryPassword), false);

        public static readonly BindableProperty HorizontalTextAlignmentProperty =
            BindableProperty.Create(nameof(HorizontalTextAlignment), typeof(TextAlignment), typeof(TrnValidatedEntryPassword), TextAlignment.Start);

        public static readonly BindableProperty TextColorProperty =
            BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnValidatedEntryPassword), Color.Black);

        public static readonly BindableProperty ReturnTypeProperty =
            BindableProperty.Create(nameof(ReturnType), typeof(ReturnType), typeof(TrnValidatedEntryPassword), ReturnType.Default);

        public static readonly BindableProperty HidePasswordProperty =
            BindableProperty.Create(nameof(HidePassword), typeof(bool), typeof(TrnValidatedEntryPassword), defaultValue: true);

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

        public int MaxLength
        {
            get { return (int)GetValue(MaxLengthProperty); }
            set { SetValue(MaxLengthProperty, value); }
        }

        public bool HidePassword
        {
            get => (bool)GetValue(HidePasswordProperty);
            set
            {
                if (value != HidePassword)
                {
                    SetValue(HidePasswordProperty, value);
                    lblShowPassword.Text = value ? TrnIconFont.Visibility : TrnIconFont.VisibilityOff;
                }
            }
        }

        private void Entry_Focused(object sender, FocusEventArgs e)
        {
            if (IsEditable)
            {
                _lastColor = EntryBorder.BorderColor;
                EntryBorder.BorderColor = (Color)Application.Current.Resources[Colors.AccentColorKey];
            }
        }

        private void Entry_Unfocused(object sender, FocusEventArgs e)
        {
            if (IsEditable)
            {
                EntryBorder.BorderColor = _lastColor;
            }
        }

        private void TrnValidationControl_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == IsVisibleProperty.PropertyName)
                _self.ColumnDefinitions[1].Width = ((TrnValidationControl)sender).IsVisible ? 36 : 0;
        }

        void PasswordVisibilityButton_Tapped(System.Object sender, System.EventArgs e)
        {
            HidePassword = !HidePassword;
           
        }
    }
}