using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using TammMobile.Views.Cards.Gas.Read;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasVolumesAlignmentCard : TrnCard
    {
        public GasVolumesAlignmentCard()
            : this(null)
        {
        }

        public GasVolumesAlignmentCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //VMWrite
            if (UIDeviceRules.IsVMSetSupported(model))
            {
                var vmWrite = new TrnValidatedEntry
                {
                    Header = "VolumeVm".GetClientResource(),
                    ValidationPath = "VolumeVm",

                };
                vmWrite.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "VolumeVm");

                if (UIDeviceRules.IsSigilloHWSwitchProgFiorentiniExplorerPlusSupported(model))
                {
                    var buttonInfoSigilloHWSwitchProgFiorentiniExplorerPlus = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgFiorentiniExplorerPlus.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchProgFiorentiniExplorerPlusForVmViewCommand");
                    AppendWithButtonInfoAtRight(vmWrite, buttonInfoSigilloHWSwitchProgFiorentiniExplorerPlus);
                }

                if (UIDeviceRules.IsSigilloHWSwitchProgItronCorusSupported(model))
                {
                    var buttonInfoSigilloHWSwitchProgItronCorus = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgItronCorus.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchProgItronCorusViewCommand");
                    AppendWithButtonInfoAtRight(vmWrite, buttonInfoSigilloHWSwitchProgItronCorus);
                }

                if (UIDeviceRules.IsSigilloHWSwitchProgTecnosystemPitagoraSupported(model))
                {
                    var buttonInfoSigilloHWSwitchProgTecnosystemPitagora = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgTecnosystemPitagora.SetBinding(Button.CommandProperty, " ShowSigilloHWSwitchProgTecnosystemPitagoraViewCommand");
                    AppendWithButtonInfoAtRight(vmWrite, buttonInfoSigilloHWSwitchProgTecnosystemPitagora);
                }

                if (UIDeviceRules.IsSigilloHWSwitchProgFiorentiniExplorerMiniSupported(model))
                {
                    var buttonInfoSigilloHWSwitchProgFiorentiniExplorerMini = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgFiorentiniExplorerMini.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchProgFiorentiniExplorerMiniForVmViewCommand");
                    AppendWithButtonInfoAtRight(vmWrite, buttonInfoSigilloHWSwitchProgFiorentiniExplorerMini);
                }

                if (UIDeviceRules.IsSigilloHWEcorSupported(model))
                {
                    var buttonInfoSigilloHWEcor = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWEcor.SetBinding(Button.CommandProperty, "ShowSigilloHWEcorViewCommand");
                    AppendWithButtonInfoAtRight(vmWrite, buttonInfoSigilloHWEcor);

                }
                if (UIDeviceRules.IsSigilloHWSwitchProgMetrixMX3000Supported(model))
                {
                    var buttonInfoSigilloHWSwitchProgMetrixMX3000 = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgMetrixMX3000.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchProgMetrixMX3000ViewCommand");
                    AppendWithButtonInfoAtRight(vmWrite, buttonInfoSigilloHWSwitchProgMetrixMX3000);
                }

                if (UIDeviceRules.IsSigilloHWSwitchServizioCPLEcor3Supported(model))
                {
                    var buttonInfoSigilloHWSwitchServizioCPLEcor3 = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchServizioCPLEcor3.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchServizioCPLEcor3ViewCommand");
                    AppendWithButtonInfoAtRight(vmWrite, buttonInfoSigilloHWSwitchServizioCPLEcor3);
                }

                if (UIDeviceRules.IsSigilloHWSwitchProgDedImpFcSupported(model))
                {
                    var buttonInfoSigilloHWSwitchProgDedImpFc = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgDedImpFc.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchProgDedImpFcViewCommand");
                    AppendWithButtonInfoAtRight(vmWrite, buttonInfoSigilloHWSwitchProgDedImpFc);
                }

                content.Children.Add(vmWrite);
            }

            //VMEWrite
            if (UIDeviceRules.IsVMESetSupported(model))
            {
                var vmeWrite = new TrnValidatedEntry
                {
                    Header = "VolumeVme".GetClientResource(),
                    ValidationPath = "VolumeVme",
                };

                vmeWrite.SetBinding(TrnValidatedEntry.TextAsUIntProperty, "VolumeVme");

                if (UIDeviceRules.IsSigilloHWSwitchProgItronCorusSupported(model))
                {
                    var buttonInfoSigilloHWSwitchProgItronCorus = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgItronCorus.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchProgItronCorusViewCommand");
                    AppendWithButtonInfoAtRight(vmeWrite, buttonInfoSigilloHWSwitchProgItronCorus);
                }
                content.Children.Add(vmeWrite);
            }

        }

        private void AppendWithButtonInfoAtRight(TrnValidatedEntry entry, GasReadButtonDialogInfo buttonInfo)
        {
            entry.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
            int totalColumnSpan = Grid.GetColumnSpan(entry.Children[0]) + 1;
            Grid.SetColumnSpan(entry.Children[0], totalColumnSpan);

            Grid.SetRow(buttonInfo, 1);
            Grid.SetColumn(buttonInfo, 3);
            entry.Children.Add(buttonInfo);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsVMSetSupported(model)
                || UIDeviceRules.IsVMESetSupported(model);
        }
    }
}
