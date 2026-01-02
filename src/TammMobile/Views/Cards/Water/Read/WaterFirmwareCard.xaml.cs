using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterFirmwareCard : TrnCard
    {
        public WaterFirmwareCard()
            : this(null)
        {
        }

        public WaterFirmwareCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //FW version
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
            return UIDeviceRules.IsFWVersionSupported(model);
        }
    }
}