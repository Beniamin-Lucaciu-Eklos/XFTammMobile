using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TammMobile.Views.Controls.Historical.ItemTemplates
{
    public partial class LogbookItemTemplate : Grid
    {
        public LogbookItemTemplate(string PathDescription, string PathTimeStamp,string PathCount)
        {
            InitializeComponent();
            if (PathDescription is not null)
                lblDescription.SetBinding(Label.TextProperty, new Binding { Path = PathDescription });
            if (PathTimeStamp is not null)
                lblTimeStamp.SetBinding(Label.TextProperty, new Binding { Path = PathTimeStamp });
        }
    }
}