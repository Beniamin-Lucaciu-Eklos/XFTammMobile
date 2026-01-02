using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Electric.GME.Read
{
    public partial class GMEFirmwareForMeterCard : TrnCard
    {
        public GMEFirmwareForMeterCard()
            : this(null)
        {
        }

        public GMEFirmwareForMeterCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsMetrologicalFirmwareVersionSupported(model))
            {
                var metrologicalFirmwareVersion = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "MetrologicalFirmwareVersion".GetClientResource()
                };
                metrologicalFirmwareVersion.SetBindingsFor("MetrologicalFirmwareVersion");
                content.Children.Add(metrologicalFirmwareVersion);
            }

            if (UIDeviceRules.IsNonMetrologicalFirmwareVersionSupported(model))
            {
                var nonMetrologicalFirmwareVersion = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "NonMetrologicalFirmwareVersion".GetClientResource()
                };
                nonMetrologicalFirmwareVersion.SetBindingsFor("NonMetrologicalFirmwareVersion");
                content.Children.Add(nonMetrologicalFirmwareVersion);
            }

            if (UIDeviceRules.IsFWVersionSupported(model))
            {
                var fWRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "FirmwareVersion".GetClientResource()
                };
                fWRead.SetBindingsFor("FirmwareVersion");
                content.Children.Add(fWRead);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsMetrologicalFirmwareVersionSupported(model)
                || UIDeviceRules.IsNonMetrologicalFirmwareVersionSupported(model)
                || UIDeviceRules.IsFWVersionSupported(model);
        }
    }
}