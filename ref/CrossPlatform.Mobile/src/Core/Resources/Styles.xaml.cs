using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries
{
    public partial class Styles : ResourceDictionary
    {
        private static readonly Lazy<Styles> _instance = new Lazy<Styles>(() => new Styles());
        public static Styles Instance => _instance.Value;

        public const string SeparatorStyleKey = "SeparatorStyle";
        public const string IconBtnStyleKey = "IconBtnStyle";
        public const string FormLabelStyleKey = "FormLabelStyle";
        public const string PageStyleKey = "PageStyle";
        public const string DialogFrameStyleKey = "DialogFrameStyle";
        public const string DialogTitleFrameStyleKey = "DialogTitleFrameStyle";
        public const string DialogTitleLabelStyleKey = "DialogTitleLabelStyle";
        public const string DialogSignImageStyleKey = "DialogSignImageStyle";
        public const string DialogMessageLabelStyleKey = "DialogMessageLabelStyle";
        public const string LabelIconStyleKey = "LabelIconStyle";
        public const string CommandButtonStyleKey = "CommandButtonStyle";

        private Styles()
        {
            InitializeComponent();
        }

        public Style SeparatorStyle
        {
            get => (Style)this[SeparatorStyleKey];
            set => this.SetItem(SeparatorStyleKey, value);
        }

        public Style IconBtnStyle
        {
            get => (Style)this[IconBtnStyleKey];
            set => this.SetItem(IconBtnStyleKey, value);
        }

        public Style FormLabelStyle
        {
            get => (Style)this[FormLabelStyleKey];
            set => this.SetItem(FormLabelStyleKey, value);
        }

        public Style PageStyle
        {
            get => (Style)this[PageStyleKey];
            set => this.SetItem(PageStyleKey, value);
        }

        public Style DialogFrameStyle
        {
            get => (Style)this[DialogFrameStyleKey];
            set => this.SetItem(DialogFrameStyleKey, value);
        }

        public Style DialogTitleFrameStyle
        {
            get => (Style)this[DialogTitleFrameStyleKey];
            set => this.SetItem(DialogTitleFrameStyleKey, value);
        }

        public Style DialogTitleLabelStyle
        {
            get => (Style)this[DialogTitleLabelStyleKey];
            set => this.SetItem(DialogTitleLabelStyleKey, value);
        }

        public Style DialogSignImageStyle
        {
            get => (Style)this[DialogSignImageStyleKey];
            set => this.SetItem(DialogSignImageStyleKey, value);
        }

        public Style DialogMessageLabelStyle
        {
            get => (Style)this[DialogMessageLabelStyleKey];
            set => this.SetItem(DialogMessageLabelStyleKey, value);
        }

        public Style LabelIconStyle
        {
            get => (Style)this[LabelIconStyleKey];
            set => this.SetItem(LabelIconStyleKey, value);
        }


        public Style CommandButtonStyle
        {
            get => (Style)this[CommandButtonStyleKey];
            set => this.SetItem(CommandButtonStyleKey, value);
        }
    }
}