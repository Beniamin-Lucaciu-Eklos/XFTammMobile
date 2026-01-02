using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Electric.GME.Read
{
    public partial class GMECommunicationCard : TrnCard
    {
        public GMECommunicationCard()
            : this(null)
        {
        }

        public GMECommunicationCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsGSMSignalLastCommunicationSupported(model))
            {
                var gsmSignalRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "GsmSignalLastCom".GetClientResource()
                };
                gsmSignalRead.SetBindingsFor("PP3CellInfo");
                content.Children.Add(gsmSignalRead);
            }

            if (UIDeviceRules.IsEnableSACCommunicationSupported(model))
            {
                var sacCommunicationEnabledRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "EnableSACCommunication".GetClientResource()
                };
                sacCommunicationEnabledRead.SetBindingsFor("SACCommunicationEnabled");
                content.Children.Add(sacCommunicationEnabledRead);
            }      
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsGSMSignalLastCommunicationSupported(model)
                || UIDeviceRules.IsEnableSACCommunicationSupported(model);
        }
    }
}
