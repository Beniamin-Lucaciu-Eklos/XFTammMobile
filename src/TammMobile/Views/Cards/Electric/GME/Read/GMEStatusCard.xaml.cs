using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Electric.GME.Read
{
    public partial class GMEStatusCard : TrnCard
    {
        public GMEStatusCard()
            : this(null)
        {
        }

        public GMEStatusCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsDeviceStatusSupported(model))
            {
                var deviceStatusRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "DeviceStatus".GetClientResource()
                };
                deviceStatusRead.SetBindingsFor("DeviceStatus");
                content.Children.Add(deviceStatusRead);
            }

            if (UIDeviceRules.IsMetrologicalEventDownloadableRecordsSupported(model))
            {
                var metrologicalEventDownloadableEvents = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "MetrologicalEventDownloadableRecords".GetClientResource()
                };
                metrologicalEventDownloadableEvents.SetBindingsFor("MetrologicalEventDownloadableRecords");
                content.Children.Add(metrologicalEventDownloadableEvents);
            }

            if (UIDeviceRules.IsNonMetrologicalEventDownloadableRecordsSupported(model))
            {
                var nonMetrologicalEventDownloadableRecords = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "NonMetrologicalEventDownloadableRecords".GetClientResource()
                };
                nonMetrologicalEventDownloadableRecords.SetBindingsFor("NonMetrologicalEventDownloadableRecords");
                content.Children.Add(nonMetrologicalEventDownloadableRecords);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsDeviceStatusSupported(model)
                || UIDeviceRules.IsMetrologicalEventDownloadableRecordsSupported(model)
                || UIDeviceRules.IsNonMetrologicalEventDownloadableRecordsSupported(model);
        }
    }
}
