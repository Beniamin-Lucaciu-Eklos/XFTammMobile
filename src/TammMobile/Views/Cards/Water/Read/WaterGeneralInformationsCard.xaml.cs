using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterGeneralInformationsCard : TrnCard
    {
        public WaterGeneralInformationsCard()
            : this(null)
        {
        }

        public WaterGeneralInformationsCard(ITMContext context)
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

            if (UIDeviceRules.IsLdnUIBoardSupported(model))
            {
                var ldnUIBoard = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_Ldn".GetClientResource(),
                };
                ldnUIBoard.SetBindingsFor("LdnUIBoard");
                content.Children.Add(ldnUIBoard);
            }

            if (UIDeviceRules.IsDNSupported(model))
            {
                var dnEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_DN".GetClientResource(),
                };
                dnEntry.SetBindingsFor("DN");
                content.Children.Add(dnEntry);
            }

            if (UIDeviceRules.IsFlowSupported(model))
            {
                var flowEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_Flow".GetClientResource(),
                };
                flowEntry.SetBindingsFor("FLOW");
                content.Children.Add(flowEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return true;
        }
    }
}