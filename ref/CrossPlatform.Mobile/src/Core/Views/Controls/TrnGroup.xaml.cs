using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Views.Controls
{
    public partial class TrnGroup : TrnContentView
    {
        public TrnGroup()
        {
        }

        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        public static readonly BindableProperty HeaderProperty = BindableProperty.Create(nameof(Header), typeof(string), typeof(TrnGroup), default(string));

        public string Header
        {
            get { return (string)GetValue(HeaderProperty); }
            set { SetValue(HeaderProperty, value); }
        }
    }
}