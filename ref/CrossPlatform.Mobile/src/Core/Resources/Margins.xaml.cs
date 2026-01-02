using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries
{
    public partial class Margins : ResourceDictionary
    {
        private static readonly Lazy<Margins> _instance = new Lazy<Margins>(() => new Margins());
        public static Margins Instance => _instance.Value;

        public const string DefaultMarginSizeKey = "DefaultMarginSize";
        public const string DefaultItemSpacingKey = "DefaultItemSpacing";
        public const string OnlyTopMarginKey = "OnlyTopMargin";
        public const string OnlyBottomMarginKey = "OnlyBottomMargin";
        public const string OnlyLeftMarginKey = "OnlyLeftMargin";
        public const string OnlyRightMarginKey = "OnlyRightMargin";
        public const string OnlyVerticalMarginKey = "OnlyVerticalMargin";
        public const string OnlyHorizontalMarginKey = "OnlyHorizontalMargin";
        public const string CommandButtonPaddingKey = "CommandButtonPadding";
        public const string DialogWidthKey = "DialogWidth";
        public const string CommandButtonFontSizeKey = "CommandButtonFontSize";
        public const string CommandButtonsContainerHeightKey = "CommandButtonsContainerHeight";
        public const string CommandButtonHeightKey = "CommandButtonHeight";
        public const string DefaultLeftRightMarginSizeKey = "DefaultLeftRightMarginSize";
        public const string DialogTitlePaddingKey = "DialogTitlePadding";
        public const string CenterDialogContentMarginKey = "CenterDialogContentMargin";
        public const string EndDialogContentMarginKey = "EndDialogContentMargin";
        public const string HeaderContentSeparatorMarginKey = "HeaderContentSeparatorMargin";

        public Margins()
        {
            InitializeComponent();
        }

        public double DefaultMarginSize
        {
            get => (double)this[DefaultMarginSizeKey];
            set => this.SetItem(DefaultMarginSizeKey, value);
        }


        public double DefaultItemSpacing
        {
            get => (double)this[DefaultItemSpacingKey];
            set => this.SetItem(DefaultItemSpacingKey, value);
        }

        public Thickness OnlyTopMargin
        {
            get => (Thickness)this[OnlyTopMarginKey];
            set => this.SetItem(OnlyTopMarginKey, value);
        }

        public Thickness OnlyBottomMargin
        {
            get => (Thickness)this[OnlyBottomMarginKey];
            set => this.SetItem(OnlyBottomMarginKey, value);
        }

        public Thickness OnlyLeftMargin
        {
            get => (Thickness)this[OnlyLeftMarginKey];
            set => this.SetItem(OnlyLeftMarginKey, value);
        }

        public Thickness OnlyRightMargin
        {
            get => (Thickness)this[OnlyRightMarginKey];
            set => this.SetItem(OnlyRightMarginKey, value);
        }

        public Thickness OnlyVerticalMargin
        {
            get => (Thickness)this[OnlyVerticalMarginKey];
            set => this.SetItem(OnlyVerticalMarginKey, value);
        }

        public Thickness OnlyHorizontalMargin
        {
            get => (Thickness)this[OnlyHorizontalMarginKey];
            set => this.SetItem(OnlyHorizontalMarginKey, value);
        }

        public Thickness CommandButtonPadding
        {
            get => (Thickness)this[CommandButtonPaddingKey];
            set => this.SetItem(CommandButtonPaddingKey, value);
        }

        public double DialogWidth
        {
            get => (double)this[DialogWidthKey];
            set => this.SetItem(DialogWidthKey, value);
        }

        public double CommandButtonFontSize
        {
            get => (double)this[CommandButtonFontSizeKey];
            set => this.SetItem(CommandButtonFontSizeKey, value);
        }
        public double CommandButtonsContainerHeight
        {
            get => (double)this[CommandButtonsContainerHeightKey];
            set => this.SetItem(CommandButtonsContainerHeightKey, value);
        }

        public double CommandButtonHeight
        {
            get => (double)this[CommandButtonHeightKey];
            set => this.SetItem(CommandButtonHeightKey, value);
        }

        public double DefaultLeftRightMarginSize
        {
            get => (double)this[DefaultLeftRightMarginSizeKey];
            set => this.SetItem(DefaultLeftRightMarginSizeKey, value);
        }

        public Thickness DialogTitlePadding
        {
            get => (Thickness)this[DialogTitlePaddingKey];
            set => this.SetItem(DialogTitlePaddingKey, value);
        }

        public Thickness CenterDialogContentMargin
        {
            get => (Thickness)this[CenterDialogContentMarginKey];
            set => this.SetItem(CenterDialogContentMarginKey, value);
        }

        public Thickness EndDialogContentMargin
        {
            get => (Thickness)this[EndDialogContentMarginKey];
            set => this.SetItem(EndDialogContentMarginKey, value);
        }

        public Thickness HeaderContentSeparatorMargin
        {
            get => (Thickness)this[HeaderContentSeparatorMarginKey];
            set => this.SetItem(HeaderContentSeparatorMarginKey, value);
        }
    }
}