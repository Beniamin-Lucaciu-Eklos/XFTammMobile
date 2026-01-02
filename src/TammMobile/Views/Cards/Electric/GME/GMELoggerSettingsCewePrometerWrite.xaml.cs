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
    public partial class GMELoggerSettingsCewePrometerWrite : StackLayout
    {
        public GMELoggerSettingsCewePrometerWrite()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsLoggerSettingsCewePrometerSupported(model);
        }
    }
}