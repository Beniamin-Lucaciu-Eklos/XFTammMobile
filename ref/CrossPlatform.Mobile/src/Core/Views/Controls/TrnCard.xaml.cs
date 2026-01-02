using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnCard : TrnContentView
    {
        public TrnCard()
        {
        }

        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        public static BindableProperty HeaderProperty = BindableProperty.Create(nameof(Header), typeof(View), typeof(TrnCard));
        public static BindableProperty HeaderCaptionProperty = BindableProperty.Create(nameof(HeaderCaption), typeof(string), typeof(TrnCard));
        public static BindableProperty HeaderImageProperty = BindableProperty.Create(nameof(HeaderImage), typeof(ImageSource), typeof(TrnCard));
        public static BindableProperty HeaderSymbolProperty = BindableProperty.Create(nameof(HeaderSymbol), typeof(string), typeof(TrnCard));

        public View Header
        {
            get => (View)GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        public string HeaderCaption
        {
            get => (string)GetValue(HeaderCaptionProperty);
            set => SetValue(HeaderCaptionProperty, value);
        }

        public ImageSource HeaderImage
        {
            get => (ImageSource)GetValue(HeaderImageProperty);
            set => SetValue(HeaderImageProperty, value);
        }

        public string HeaderSymbol
        {
            get => (string)GetValue(HeaderSymbolProperty);
            set => SetValue(HeaderSymbolProperty, value);
        }
    }
}
