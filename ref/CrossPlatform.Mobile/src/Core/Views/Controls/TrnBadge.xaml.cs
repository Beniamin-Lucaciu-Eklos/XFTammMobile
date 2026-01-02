using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnBadge : TrnContentView
    {
        public TrnBadge()
        {
        }

        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty TextProperty =
            BindableProperty.Create(nameof(Text), typeof(string), typeof(TrnBadge), default(string));

        public static readonly BindableProperty TextPaddingProperty =
            BindableProperty.Create(nameof(TextPadding), typeof(Thickness), typeof(TrnBadge), new Thickness(0));

        public static readonly BindableProperty TextColorProperty =
          BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(TrnBadge), Color.White);

        public static readonly BindableProperty ColorProperty =
             BindableProperty.Create(nameof(Color), typeof(Color), typeof(TrnBadge), Color.Transparent);

        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }

        public Thickness TextPadding
        {
            get { return (Thickness)GetValue(TextPaddingProperty); }
            set { SetValue(TextPaddingProperty, value); }
        }

        public Color TextColor
        {
            get { return (Color)GetValue(TextColorProperty); }
            set { SetValue(TextColorProperty, value); }
        }

        public Color Color
        {
            get { return (Color)GetValue(ColorProperty); }
            set { SetValue(ColorProperty, value); }
        }
    }
}