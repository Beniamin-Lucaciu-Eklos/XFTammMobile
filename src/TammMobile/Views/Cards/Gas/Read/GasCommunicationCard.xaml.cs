using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasCommunicationCard : TrnCard
    {
        public GasCommunicationCard()
            : this(null)
        {
        }

        public GasCommunicationCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //GSMSignalRead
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

            //InstantGSMSignalDBRead
            if (UIDeviceRules.IsGSMSignalInstantSupported(model))
            {
                var InstantGSMSignalDBRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "InstantGSMSignalDB".GetClientResource()
                };
                //InstantGSMSignalDBRead.SetBinding(TrnEntry.TextProperty, "InstantGSMSignalDB");
                InstantGSMSignalDBRead.SetBindingsFor("InstantGSMSignalDB");
                content.Children.Add(InstantGSMSignalDBRead);
            }
            ////GSMSignalDataLoggerRead
            //var GSMSignalDataLoggerRead = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "GSMSignal".GetClientResource()
            //};
            //GSMSignalDataLoggerRead.SetBinding(TrnEntry.TextProperty, "GSMSignal");
            //content.Children.Add(GSMSignalDataLoggerRead);

            //SACCommunicationEnabledRead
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

            //LteEcl
            if (UIDeviceRules.IsLteEclSupported(model))
            {
                var lteEclRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "LteEcl".GetClientResource()
                };
                lteEclRead.SetBindingsFor("LteEcl");
                content.Children.Add(lteEclRead);
            }

            //LteRsrpRead
            if (UIDeviceRules.IsLteRsrpSupported(model))
            {
                var lteRsrpRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "LteRSRP".GetClientResource()
                };
                lteRsrpRead.SetBindingsFor("LteRSRP");
                content.Children.Add(lteRsrpRead);
            }

            //LteRsrpRead
            if (UIDeviceRules.IsLteRsrqSupported(model))
            {
                var lteRsrpRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "LteRSRQ".GetClientResource()
                };
                lteRsrpRead.SetBindingsFor("LteRSRQ");
                content.Children.Add(lteRsrpRead);
            }

            //RadioModuleRead
            if (UIDeviceRules.IsRadioModuleSupported(model))
            {
                var radioModuleRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "RFMode".GetClientResource()
                };
                radioModuleRead.SetBindingsFor("PM1RFMode");
                content.Children.Add(radioModuleRead);
            }
            ////PM1RFChannelRead
            //var PM1RFChannelRead = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "RFChannel".GetClientResource()
            //};
            //PM1RFChannelRead.SetBinding(TrnEntry.TextProperty, "RFChannel");
            //content.Children.Add(PM1RFChannelRead);

            //PM1OrfanoRead
            if (UIDeviceRules.IsPM1OrfanoSupported(model))
            {
                var pm1OrfanoRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "StatoOrfano".GetClientResource()
                };
                pm1OrfanoRead.SetBindingsFor("PM1IsOrfano");
                content.Children.Add(pm1OrfanoRead);
            }

            if (UIDeviceRules.IsPM1AffiliationStatusSupported(model))
            {
                var pm1AffiliatedRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PM1Affiliation".GetClientResource()
                };
                pm1AffiliatedRead.SetBindingsFor("PM1IsAffiliated");
                content.Children.Add(pm1AffiliatedRead);
            }

            //PM1TransmittingERPowerRead
            if (UIDeviceRules.IsPM1TransmittingERPowerSupported(model))
            {
                var pm1TransmittingERPowerRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PM1TransmittingERPower".GetClientResource()
                };
                pm1TransmittingERPowerRead.SetBindingsFor("PM1TransmittingERPower");
                content.Children.Add(pm1TransmittingERPowerRead);
            }

            //CommunicationNBIoTMode
            if (UIDeviceRules.IsNBIoTModeSupported(model))
            {
                var NBIoTMode = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "NBIoTMode".GetClientResource()
                };
                NBIoTMode.SetBindingsFor("NBIoTMode");
                content.Children.Add(NBIoTMode);
            }

            //CommunicationModulePairing
            if (UIDeviceRules.IsCommunicationModuleCurrentPairingSupported(model))
            {
                var communicationModulePairing = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "CommunicationModulePairing".GetClientResource()
                };
                communicationModulePairing.SetBindingsFor("CurrentPairingCommunicationModule");
                content.Children.Add(communicationModulePairing);
            }

            //CommunicationPriorityFiorentiniSSMIcon250LTE
            if (UIDeviceRules.IsCommunicationPriorityFiorentiniSSMIcon250LTESupported(model))
            {
                var communicationPriority = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "General_CommunicationPriority".GetClientResource()
                };
                communicationPriority.SetBindingsFor("CommunicationPriority");
                content.Children.Add(communicationPriority);
            }

            //RemoteCommunicationActivationDate
            if (UIDeviceRules.IsRemoteCommunicationActivationDateFiorentiniSsmIcon250LteSupported(model))
            {
                var remoteCommunicationActivationDateRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "RemoteCommunicationActivationDate".GetClientResource()
                };
                remoteCommunicationActivationDateRead.SetBindingsFor("RemoteCommunicationActivationDate");
                content.Children.Add(remoteCommunicationActivationDateRead);
            }

            ////PM1TransmittingERPower2Read
            //var PM1TransmittingERPower2Read = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "PM1TransmittingERPower2".GetClientResource()
            //};
            //PM1TransmittingERPower2Read.SetBinding(TrnEntry.TextProperty, "PM1TransmittingERPower2");
            //content.Children.Add(PM1TransmittingERPower2Read);

            ////PM1TransmittingERPower3Read
            //var PM1TransmittingERPower3Read = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "PM1TransmittingERPower3".GetClientResource()
            //};
            //PM1TransmittingERPower3Read.SetBinding(TrnEntry.TextProperty, "PM1TransmittingERPower3");
            //content.Children.Add(PM1TransmittingERPower3Read);

            ////PM1TransmittingERPower4Read
            //var PM1TransmittingERPower4Read = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "PM1TransmittingERPower4".GetClientResource()
            //};
            //PM1TransmittingERPower4Read.SetBinding(TrnEntry.TextProperty, "PM1TransmittingERPower4");
            //content.Children.Add(PM1TransmittingERPower4Read);

            ////PM1TransmittingERPower5Read
            //var PM1TransmittingERPower5Read = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "PM1TransmittingERPower5".GetClientResource()
            //};
            //PM1TransmittingERPower5Read.SetBinding(TrnEntry.TextProperty, "PM1TransmittingERPower5");
            //content.Children.Add(PM1TransmittingERPower5Read);

            ////PM1TransmittingERPower6Read
            //var PM1TransmittingERPower6Read = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "PM1TransmittingERPower6".GetClientResource()
            //};
            //PM1TransmittingERPower6Read.SetBinding(TrnEntry.TextProperty, "PM1TransmittingERPower6");
            //content.Children.Add(PM1TransmittingERPower6Read);

            ////ModemStatusRead
            //var ModemStatusRead = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "ModemStatus".GetClientResource()
            //};
            //ModemStatusRead.SetBinding(TrnEntry.TextProperty, "ModemStatus");
            //content.Children.Add(ModemStatusRead);

            ////ModemNetworkStatusRead
            //var ModemNetworkStatusRead = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "ModemNetworkStatus".GetClientResource()
            //};
            //ModemNetworkStatusRead.SetBinding(TrnEntry.TextProperty, "ModemNetworkStatus");
            //content.Children.Add(ModemNetworkStatusRead);

            ////RadioSignalQualityRead
            //var RadioSignalQualityRead = new TrnEntry
            //{
            //    IsReadOnly = true,
            //    Header = "RadioSignalQuality".GetClientResource()
            //};
            //RadioSignalQualityRead.SetBinding(TrnEntry.TextProperty, "PP3CellInfo");
            //content.Children.Add(RadioSignalQualityRead);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsGSMSignalLastCommunicationSupported(model)
                || UIDeviceRules.IsEnableSACCommunicationSupported(model)
                || UIDeviceRules.IsLteEclSupported(model)
                || UIDeviceRules.IsLteRsrpSupported(model)
                || UIDeviceRules.IsLteRsrqSupported(model)
                || UIDeviceRules.IsRadioModuleSupported(model)
                || UIDeviceRules.IsPM1OrfanoSupported(model)
                || UIDeviceRules.IsPM1TransmittingERPowerSupported(model)
                || UIDeviceRules.IsNBIoTModeSupported(model)
                || UIDeviceRules.IsCommunicationModuleCurrentPairingSupported(model)
                || UIDeviceRules.IsCommunicationPriorityFiorentiniSSMIcon250LTESupported(model)
                || UIDeviceRules.IsRemoteCommunicationActivationDateFiorentiniSsmIcon250LteSupported(model)
                || UIDeviceRules.IsPM1AffiliationStatusSupported(model)
                || UIDeviceRules.IsGSMSignalInstantSupported(model);
        }
    }
}
