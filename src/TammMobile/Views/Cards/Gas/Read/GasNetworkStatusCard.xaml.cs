using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasNetworkStatusCard : TrnCard
    {
        public GasNetworkStatusCard()
            : this(null)
        {
        }

        public GasNetworkStatusCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //PP4ModemStatusReadUserControl
            if (UIDeviceRules.IsPP4ModemStatusSupported(model))
            {
                var pp4ModemStatus = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "ModemStatus".GetClientResource()
                };
                pp4ModemStatus.SetBindingsFor("PP4ModemStatus");
                content.Children.Add(pp4ModemStatus);
            }

            //NetworkStatusConnectionStateReadUserControl
            if (UIDeviceRules.IsPPNetworkCommunicationStatusSupported(model))
            {
                var networkStatusConnectionStateRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "NetworkStatusConnectionState".GetClientResource()
                };
                networkStatusConnectionStateRead.SetBindingsFor("NetworkStatusConnectionState");
                content.Children.Add(networkStatusConnectionStateRead);
            }

            //NetworkStatusOrphanStateReadUserControl
            if (UIDeviceRules.IsNetworkStatusOrphanStateSupported(model))
            {
                var networkStatusOrphanStateRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "StatoOrfano".GetClientResource()
                };
                networkStatusOrphanStateRead.SetBindingsFor("NetworkStatusOrphanState");
                content.Children.Add(networkStatusOrphanStateRead);
            }

            //NetworkStatusOrphanStateReadUserControl
            if (UIDeviceRules.IsNetworkStatusStrategySupported(model))
            {
                var networkStatusStrategyRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "NetworkStatusStrategy".GetClientResource()
                };
                networkStatusStrategyRead.SetBindingsFor("NetworkStatusStrategy");
                content.Children.Add(networkStatusStrategyRead);
            }

            if (UIDeviceRules.IsPPNetworkCommunicationStatusForFiorentiniSsmIcon250LteSupported(model))
            {
                var ppNetworkCommunicationStatusRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "CommunicationOutcome".GetClientResource()
                };
                ppNetworkCommunicationStatusRead.SetBindingsFor("PPNetworkCommunicationStatus");
                content.Children.Add(ppNetworkCommunicationStatusRead);
            }
            if (UIDeviceRules.IsNetworkStatusCommunicationSessionSupported(model))
            {
                var networkStatusCommunicationSessionRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "NetworkStatusCommunicationSession".GetClientResource()
                };
                networkStatusCommunicationSessionRead.SetBindingsFor("NetworkStatusCommunicationSession");
                content.Children.Add(networkStatusCommunicationSessionRead);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPP4ModemStatusSupported(model)
                || UIDeviceRules.IsPPNetworkCommunicationStatusSupported(model)
                || UIDeviceRules.IsNetworkStatusOrphanStateSupported(model)
                || UIDeviceRules.IsNetworkStatusStrategySupported(model)
                || UIDeviceRules.IsNetworkStatusCommunicationSessionSupported(model)
                || UIDeviceRules.IsPPNetworkCommunicationStatusForFiorentiniSsmIcon250LteSupported(model);
        }
    }
}