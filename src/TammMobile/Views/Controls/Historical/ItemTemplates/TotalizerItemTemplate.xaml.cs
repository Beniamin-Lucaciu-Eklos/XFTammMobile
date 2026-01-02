using Xamarin.Forms;

namespace TammMobile.Views.Controls.Historical.ItemTemplates
{
    public partial class TotalizerItemTemplate : StackLayout
    {
        public TotalizerItemTemplate(string PathDescription, string PathTimeStamp)
        {
            InitializeComponent();

            if (PathDescription is not null)
                lblDescription.SetBinding(Label.TextProperty, new Binding { Path = PathDescription });

            if (PathTimeStamp is not null)
                lblTimeStamp.SetBinding(Label.TextProperty, new Binding { Path = PathTimeStamp });
        }
    }
}