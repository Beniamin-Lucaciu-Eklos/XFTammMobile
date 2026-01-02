using System.Windows.Input;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TammMobile.Views.Controls.Historical.ItemTemplates
{
    public partial class DataArchiveItemTemplate : Grid
    {
        public DataArchiveItemTemplate(string PathDescription, string PathTimeStamp, string PathCount, ICommand DetailsCommand = null, ICommand DeleteCommand = null)
        {
            InitializeComponent();
            if (PathDescription is not null)
                lblDescription.SetBinding(Label.TextProperty, new Binding { Path = PathDescription });
            if (PathTimeStamp is not null)
                lblTimeStamp.SetBinding(Label.TextProperty, new Binding { Path = PathTimeStamp });
            if (PathCount is not null)
                lblTag.SetBinding(Label.TextProperty, new Binding { Path = PathCount });
            if (DetailsCommand is not null)
                detailsGesture.SetBinding(TapGestureRecognizer.CommandProperty, new Binding { Source = DetailsCommand });
            if (DeleteCommand is not null)
                deleteGesture.SetBinding(TapGestureRecognizer.CommandProperty, new Binding { Source = DeleteCommand });
        }
    }
}