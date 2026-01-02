using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasWarningStatusNCNMDependentSequenceCard : Frame
    {
        public GasWarningStatusNCNMDependentSequenceCard()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsWarningStatusNCMNDependentSequenceSupported(model);
        }
    }
}