using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasGeneralInformationsCard : TrnCard
    {
        public GasGeneralInformationsCard()
            : this(null)
        {
        }

        public GasGeneralInformationsCard(ITMContext context)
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

            if (UIDeviceRules.IsAssociatedMeterSerialNumberSupported(model))
            {
                var associatedMeterSerialNumber = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "MatricolaContatoreAssociato".GetClientResource()
                };
                associatedMeterSerialNumber.SetBindingsFor("AssociatedMeterSerialNumber");
                content.Children.Add(associatedMeterSerialNumber);
            }

            if (UIDeviceRules.IsPDRSupported(model))
            {
                string header;
                if (model.Kind != DeviceModelKind.FiorentiniSsmIcon250Lte)
                    header = "PDR".GetClientResource();
                else
                    header = "UserCode".GetClientResource();

                var pdrRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = header
                };
                pdrRead.SetBindingsFor("SupplyPointCode");
                content.Children.Add(pdrRead);
            }

            if (UIDeviceRules.IsDiscoDLMSSupported(model)
                || UIDeviceRules.IsDiscoCTRSupported(model))
            {
                var discoRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "Disco".GetClientResource()
                };
                discoRead.SetBindingsFor("Disco");
                content.Children.Add(discoRead);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return true;
        }
    }
}