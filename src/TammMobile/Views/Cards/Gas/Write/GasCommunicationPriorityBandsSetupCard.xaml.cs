using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasCommunicationPriorityBandsSetupCard : TrnCard
    {
        public GasCommunicationPriorityBandsSetupCard()
            : this(null)
        {
        }

        public GasCommunicationPriorityBandsSetupCard(ITMContext context)
        {
            InitializeComponent();

            CreateControlsUnits(context);
        }

        private void CreateControlsUnits(ITMContext context)
        {
            content.SetBinding(StackLayout.BindingContextProperty, "CommunicationPriorityBandsSetup");

            var device = context.Stage.Device;
            var communicationPrioritySsmIcon250LteFrequencyBandMask = "CommunicationPrioritySsmIcon250LteFrequencyBandMask".GetClientResource();

            FillWithCatMFrequencyBands(communicationPrioritySsmIcon250LteFrequencyBandMask);
            FillWithNbiotFrequencyBands(communicationPrioritySsmIcon250LteFrequencyBandMask);

            //switch (device.CommunicationPrioritySsmIcon250Lte.Value)
            //{
            //    case CommunicationPriority.NBIoT:
            //        FillWithNbiotFrequencyBands(communicationPrioritySsmIcon250LteFrequencyBandMask);
            //        break;

            //    case CommunicationPriority.CatM:
            //        FillWithCatMFrequencyBands(communicationPrioritySsmIcon250LteFrequencyBandMask);
            //        break;

            //    default:
            //        break;
            //}
        }

        private void FillWithNbiotFrequencyBands(string communicationPrioritySsmIcon250LteFrequencyBandMask)
        {
            var lblSelectedCommunicationPriorityCaption = new Label
            {
                Text = "CommunicationPrioritySsmIcon250LteNBIoTFrequencyBands".GetClientResource(),
                Style = Styles.Instance.FormLabelStyle,
            };
            content.Children.Add(lblSelectedCommunicationPriorityCaption);

            //B1
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 1), "SetCommunicationBandNBIoTLte01");
            //B2
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 2), "SetCommunicationBandNBIoTLte02");
            //B3
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 3), "SetCommunicationBandNBIoTLte03");
            //B4
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 4), "SetCommunicationBandNBIoTLte04");
            //B5
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 5), "SetCommunicationBandNBIoTLte05");
            //B8
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 8), "SetCommunicationBandNBIoTLte08");
            //B12
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 12), "SetCommunicationBandNBIoTLte12");
            //B13
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 13), "SetCommunicationBandNBIoTLte13");
            //B18
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 18), "SetCommunicationBandNBIoTLte18");
            //B19
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 19), "SetCommunicationBandNBIoTLte19");
            //B20
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 20), "SetCommunicationBandNBIoTLte20");
            //B25
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 25), "SetCommunicationBandNBIoTLte25");
            //B28
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 28), "SetCommunicationBandNBIoTLte28");
            //B31
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 31), "SetCommunicationBandNBIoTLte31");
            //B66
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 66), "SetCommunicationBandNBIoTLte66");
            //B71
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 71), "SetCommunicationBandNBIoTLte71");
            //B72
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 72), "SetCommunicationBandNBIoTLte72");
            //B73
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 73), "SetCommunicationBandNBIoTLte73");
            //B85
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 85), "SetCommunicationBandNBIoTLte85");
        }

        private void FillWithCatMFrequencyBands(string communicationPrioritySsmIcon250LteFrequencyBandMask)
        {
            var lblSelectedCommunicationPriorityCaption = new Label
            {
                Text = "CommunicationPrioritySsmIcon250LteCATMFrequencyBands".GetClientResource(),
                Style = Styles.Instance.FormLabelStyle,
            };
            content.Children.Add(lblSelectedCommunicationPriorityCaption);

            //B1
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 1), "SetCommunicationBandCatMLte01");
            //B2
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 2), "SetCommunicationBandCatMLte02");
            //B3
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 3), "SetCommunicationBandCatMLte03");
            //B4
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 4), "SetCommunicationBandCatMLte04");
            //B5
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 5), "SetCommunicationBandCatMLte05");
            //B8
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 8), "SetCommunicationBandCatMLte08");
            //B12
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 12), "SetCommunicationBandCatMLte12");
            //B13
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 13), "SetCommunicationBandCatMLte13");
            //B18
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 18), "SetCommunicationBandCatMLte18");
            //B19
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 19), "SetCommunicationBandCatMLte19");
            //B20
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 20), "SetCommunicationBandCatMLte20");
            //B25
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 25), "SetCommunicationBandCatMLte25");
            //B26
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 26), "SetCommunicationBandCatMLte26");
            //B27
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 27), "SetCommunicationBandCatMLte27");
            //B28
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 28), "SetCommunicationBandCatMLte28");
            //B31
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 31), "SetCommunicationBandCatMLte31");
            //B66
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 66), "SetCommunicationBandCatMLte66");
            //B72
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 72), "SetCommunicationBandCatMLte72");
            //B73
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 73), "SetCommunicationBandCatMLte73");
            //B85
            FillContentWithSwitch(FormatAsLteBand(communicationPrioritySsmIcon250LteFrequencyBandMask, 85), "SetCommunicationBandCatMLte85");
        }

        private string FormatAsLteBand(string communicationPrioritySsmIcon250LteFrequencyBandMask, int bandNumber)
        {
            return string.Format(communicationPrioritySsmIcon250LteFrequencyBandMask, bandNumber);
        }

        private void FillContentWithSwitch(string header,
            string isToggledBindPath)
        {
            var trnValidateSwitch = new TrnValidatedSwitch
            {
                Header = header,
                ValidationPath = isToggledBindPath
            };

            trnValidateSwitch.SetBinding(TrnValidatedSwitch.IsToggledProperty, isToggledBindPath);

            content.Children.Add(trnValidateSwitch);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsCommunicationPriorityFiorentiniSSMIcon250LTESupported(model);
        }
    }
}