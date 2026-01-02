using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Electric.GME.Read
{
    public partial class GMEReadGeneralInformationsCard : TrnCard
    {
        public GMEReadGeneralInformationsCard()
            : this(null)
        {
        }

        public GMEReadGeneralInformationsCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            var trnModel = new TrnEntry
            {
                IsReadOnly = true,
                Header = "General_Model".GetClientResource()
            };
            trnModel.SetBindingsFor("Model");
            content.Children.Add(trnModel);

            if (UIDeviceRules.IsSerialNumberSupported(model))
            {
                var serialNumber = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_Matricola".GetClientResource()
                };
                serialNumber.SetBindingsFor("SerialNumber");
                content.Children.Add(serialNumber);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return true;
        }
    }
}