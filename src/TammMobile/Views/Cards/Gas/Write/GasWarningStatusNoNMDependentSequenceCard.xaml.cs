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
    public partial class GasWarningStatusNONMDependentSequenceCard : Frame
    {
        public GasWarningStatusNONMDependentSequenceCard()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsWarningStatusNOMNDependentSequenceSupported(model);
        }
    }
}