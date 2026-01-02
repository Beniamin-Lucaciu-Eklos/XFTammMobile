using Xamarin.Forms;
using Xamarin.Forms.PlatformConfiguration;
using Xamarin.Forms.Xaml;

namespace TammMobile.Views.Devices.Electric.SMPR
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SMPRContentPage : TMContentPage
    {
        public SMPRContentPage()
        {
        }

        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        //TMBL !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!  PageContentProperty 
        public static BindableProperty PageContentProperty = BindableProperty.Create(nameof(PageContent), typeof(SMPRContentPage), typeof(View), null, propertyChanged: PageContentChanged);

        private static void PageContentChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ((SMPRContentPage)bindable).PageContent = newValue as View;
        }

        public View PageContent { get => pageContent.Content; set => pageContent.Content = value; }
    }
}