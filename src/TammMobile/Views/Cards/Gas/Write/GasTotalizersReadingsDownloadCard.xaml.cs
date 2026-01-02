using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasTotalizersReadingsDownloadCard : TrnCard
    {
        public GasTotalizersReadingsDownloadCard()
            : this(null)
        {
        }

        public GasTotalizersReadingsDownloadCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsTotalizersReadingsDownloadRecordsSupported(model))
            {
                var totalizersReadingsDownload = new TrnSwitch { Header = "TotalizersReadings".GetClientResource() };
                totalizersReadingsDownload.SetBinding(TrnSwitch.IsToggledProperty, "IsTotalizersReadingsToBeRead");
                totalizersReadingsDownload.SetBinding(TrnSwitch.IsEnabledProperty, "IsTotalizersReadingsEnabled");
                content.Children.Add(totalizersReadingsDownload);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsTotalizersReadingsDownloadRecordsSupported(model);
        }
    }
}