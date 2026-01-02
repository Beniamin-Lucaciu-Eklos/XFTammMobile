using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TammMobile.Views.Devices.Electric.SMPR
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SMPRTariffReprogrammingView : TrnCardStack
    {
        public SMPRTariffReprogrammingView()
        {
            InitializeComponent();
        }
    }
}