using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace TammMobile.Views.Cards.Electric.GME
{
    public partial class GMELoadProfileSettingsISKRAMT880Write : StackLayout
    {
        public GMELoadProfileSettingsISKRAMT880Write()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsLoadProfileSettingsISKRAMT880Supported(model);
        }
    }
}