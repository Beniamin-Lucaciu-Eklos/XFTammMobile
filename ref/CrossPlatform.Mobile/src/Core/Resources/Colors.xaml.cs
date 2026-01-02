using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries
{
    public partial class Colors : ResourceDictionary
    {
        private static readonly Lazy<Colors> _instance = new Lazy<Colors>(() => new Colors());
        public static Colors Instance => _instance.Value;

        public const string PrimaryColorKey = "PrimaryColor";
        public const string SecondaryColorKey = "SecondaryColor";
        public const string AccentColorKey = "AccentColor";
        public const string ReadOnlyColorKey = "ReadOnlyColor";

        public const string CardHeaderButtonBackgroundColorKey = "CardHeaderButtonBackgroundColor";
        public const string CardHeaderCaptionTextColorKey = "CardHeaderCaptionTextColor";

        public const string BorderColorKey = "BorderColor";
        public const string TabItemSelectedColorKey = "TabItemSelectedColor";
        public const string TabItemDisabledTextColorKey = "TabItemDisabledTextColor";
        public const string BgButtonDisabledColorKey = "BgButtonDisabledColor";
        public const string PageBackgroundColorKey = "PageBackgroundColor";
        public const string FormLabelTextColorKey = "FormLabelTextColor";
        public const string ToolbarPanelBackgroundColorKey = "ToolbarPanelBackgroundColor";

        public const string ValidationStatusErrorColorKey = "ValidationStatusErrorColor";
        public const string ValidationStatusWarningColorKey = "ValidationStatusWarningColor";
        public const string ValidationStatusOkColorKey = "ValidationStatusOkColor";
        public const string ValidationStatusUnknownColorKey = "ValidationStatusUnknownColor";

        private Colors()
        {
            InitializeComponent();
        }

        public Color PrimaryColor
        {
            get => (Color)Application.Current.Resources[PrimaryColorKey];
            set => this.SetItem(PrimaryColorKey, value);
        }

        public Color SecondaryColor
        {
            get => (Color)Application.Current.Resources[SecondaryColorKey];
            set => this.SetItem(SecondaryColorKey, value);
        }

        public Color AccentColor
        {
            get => (Color)Application.Current.Resources[AccentColorKey];
            set => this.SetItem(AccentColorKey, value);
        }

        public Color ReadOnlyColor
        {
            get => (Color)Application.Current.Resources[ReadOnlyColorKey];
            set => this.SetItem(ReadOnlyColorKey, value);
        }

        public Color CardHeaderButtonBackgroundColor
        {
            get => (Color)Application.Current.Resources[CardHeaderButtonBackgroundColorKey];
            set => this.SetItem(CardHeaderButtonBackgroundColorKey, value);
        }

        public Color CardHeaderCaptionTextColor
        {
            get => (Color)Application.Current.Resources[CardHeaderCaptionTextColorKey];
            set => this.SetItem(CardHeaderCaptionTextColorKey, value);
        }

        public Color BorderColor
        {
            get => (Color)Application.Current.Resources[BorderColorKey];
            set => this.SetItem(BorderColorKey, value);
        }

        public Color TabItemSelectedColor
        {
            get => (Color)Application.Current.Resources[TabItemSelectedColorKey];
            set => this.SetItem(TabItemSelectedColorKey, value);
        }

        public Color TabItemDisabledTextColor
        {
            get => (Color)Application.Current.Resources[TabItemDisabledTextColorKey];
            set => this.SetItem(TabItemDisabledTextColorKey, value);
        }

        public Color BgButtonDisabledColor
        {
            get => (Color)Application.Current.Resources[BgButtonDisabledColorKey];
            set => this.SetItem(BgButtonDisabledColorKey, value);
        }

        public Color PageBackgroundColor
        {
            get => (Color)Application.Current.Resources[PageBackgroundColorKey];
            set => this.SetItem(PageBackgroundColorKey, value);
        }

        public Color FormLabelTextColor
        {
            get => (Color)Application.Current.Resources[FormLabelTextColorKey];
            set => this.SetItem(FormLabelTextColorKey, value);
        }

        public Color ToolbarPanelBackgroundColor
        {
            get => (Color)Application.Current.Resources[ToolbarPanelBackgroundColorKey];
            set => this.SetItem(ToolbarPanelBackgroundColorKey, value);
        }

        public Color ValidationStatusErrorColor
        {
            get => (Color)this[ValidationStatusErrorColorKey];
            set => this.SetItem(ValidationStatusErrorColorKey, value);
        }

        public Color ValidationStatusWarningColor
        {
            get => (Color)this[ValidationStatusWarningColorKey];
            set => this.SetItem(ValidationStatusWarningColorKey, value);
        }

        public Color ValidationStatusOkColor
        {
            get => (Color)Application.Current.Resources[ValidationStatusOkColorKey];
            set => this.SetItem(ValidationStatusOkColorKey, value);
        }

        public Color ValidationStatusUnknownColor
        {
            get => (Color)Application.Current.Resources[ValidationStatusUnknownColorKey];
            set => this.SetItem(ValidationStatusUnknownColorKey, value);
        }
    }
}