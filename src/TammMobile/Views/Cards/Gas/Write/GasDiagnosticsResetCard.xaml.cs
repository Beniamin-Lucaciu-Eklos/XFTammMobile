using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using TammMobile.Views.Cards.Gas.Read;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Gas.Write
{
    public partial class GasDiagnosticsResetCard : TrnCard
    {
        public GasDiagnosticsResetCard()
            : this(null)
        {
        }

        public GasDiagnosticsResetCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsMetrologicalEventResetSupported(model))
            {
                var metrologicalLogReset = new TrnValidatedSwitch
                {
                    Header = "MetrologicalEvents".GetClientResource()
                };
                metrologicalLogReset.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsMetrologicalEventToBeReset");

                if (UIDeviceRules.IsSigilloHWSwitchProgTecnosystemPitagoraSupported(model))
                {
                    var buttonInfoSigilloHWSwitchProgTecnosystemPitagora = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgTecnosystemPitagora.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchProgTecnosystemPitagoraViewCommand");
                    AppendWithButtonInfoAtRight(metrologicalLogReset, buttonInfoSigilloHWSwitchProgTecnosystemPitagora);
                }

                if (UIDeviceRules.IsSigilloHwSwitch11FiorentiniExplorerPlusSupported(model))
                {
                    var buttonInfoSigilloHWSwitch11FiorentiniExplorerPlus = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitch11FiorentiniExplorerPlus.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitch11FiorentiniExplorerPlusViewCommand");
                    AppendWithButtonInfoAtRight(metrologicalLogReset, buttonInfoSigilloHWSwitch11FiorentiniExplorerPlus);
                }

                if (UIDeviceRules.IsSigilloHwSwitch11FiorentiniExplorerMiniSupported(model))
                {
                    var buttonInfoSigilloHWSwitch11FiorentiniExplorerMini = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitch11FiorentiniExplorerMini.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitch11FiorentiniExplorerMiniViewCommand");
                    AppendWithButtonInfoAtRight(metrologicalLogReset, buttonInfoSigilloHWSwitch11FiorentiniExplorerMini);
                }

                if (UIDeviceRules.IsSigilloHWEcorSupported(model))
                {
                    var buttonInfoSigilloHWEcor = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWEcor.SetBinding(Button.CommandProperty, "ShowSigilloHWEcorViewCommand");
                    AppendWithButtonInfoAtRight(metrologicalLogReset, buttonInfoSigilloHWEcor);
                }

                if (UIDeviceRules.IsSigilloHwSwitchProgFastModusSupported(model))
                {
                    var buttonInfoSigilloHWSwitchProgFastModus = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgFastModus.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchProgFastModusViewCommand");
                    AppendWithButtonInfoAtRight(metrologicalLogReset, buttonInfoSigilloHWSwitchProgFastModus);
                }

                content.Children.Add(metrologicalLogReset);
            }

            if (UIDeviceRules.IsNonMetrologicalEventResetSupported(model))
            {
                var eventLogbookReset = new TrnValidatedSwitch
                {
                    Header = "NonMetrologicalEvents".GetClientResource()
                };
                eventLogbookReset.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsNonMetrologicalEventToBeReset");
                content.Children.Add(eventLogbookReset);
            }

            if (UIDeviceRules.IsCurrentDiagnosticsResetSupported(model))
            {
                var resetCurrentDiagnostic = new TrnValidatedSwitch
                {
                    Header = "CurrentDiagnostics".GetClientResource()
                };
                resetCurrentDiagnostic.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsCurrentDiagnosticsToBeReset");

                if (UIDeviceRules.IsSigilloHWSwitchProgItronCorusSupported(model))
                {
                    var buttonInfoSigilloHWSwitchProgItronCorus = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgItronCorus.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchProgItronCorusViewCommand");
                    AppendWithButtonInfoAtRight(resetCurrentDiagnostic, buttonInfoSigilloHWSwitchProgItronCorus);
                }

                if (UIDeviceRules.IsSigilloHwSwitchProgFastModusSupported(model))
                {
                    var buttonInfoSigilloHWSwitchProgFastModus = new GasReadButtonDialogInfo();
                    buttonInfoSigilloHWSwitchProgFastModus.SetBinding(Button.CommandProperty, "ShowSigilloHWSwitchProgFastModusViewCommand");
                    AppendWithButtonInfoAtRight(resetCurrentDiagnostic, buttonInfoSigilloHWSwitchProgFastModus);
                }
                content.Children.Add(resetCurrentDiagnostic);
            }

            if (UIDeviceRules.IsNotEnrolledDetectedListResetSupported(model))
            {
                var notEnrolledDevicesLogbookReset = new TrnValidatedSwitch
                {
                    Header = "NotEnrolledDetectedListReset".GetClientResource()
                };
                notEnrolledDevicesLogbookReset.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsNotEnrolledListToBeReset");
                content.Children.Add(notEnrolledDevicesLogbookReset);
            }

            if (UIDeviceRules.IsEnrolledDetectedListResetSupported(model))
            {
                var enrolledDevicesLogbookReset = new TrnValidatedSwitch
                {
                    Header = "EnrolledDetectedListReset".GetClientResource()
                };
                enrolledDevicesLogbookReset.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsEnrolledListToBeReset");
                content.Children.Add(enrolledDevicesLogbookReset);
            }

            if (UIDeviceRules.IsWhiteListResetSupported(model))
            {
                var whiteListLogbookReset = new TrnValidatedSwitch
                {
                    Header = "IsWhiteListToBeReset".GetClientResource()
                };
                whiteListLogbookReset.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsWhiteListToBeReset");
                content.Children.Add(whiteListLogbookReset);
            }

            if (UIDeviceRules.IsBlackListResetSupported(model))
            {
                var blackListLogbookReset = new TrnValidatedSwitch
                {
                    Header = "IsBlackListToBeReset".GetClientResource()
                };
                blackListLogbookReset.SetBinding(TrnValidatedSwitch.IsToggledProperty, "IsBlackListToBeReset");
                content.Children.Add(blackListLogbookReset);
            }
        }

        private void AppendWithButtonInfoAtRight(TrnValidatedSwitch validatedSwitch, GasReadButtonDialogInfo buttonInfo)
        {
            validatedSwitch.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
            Grid.SetColumn(buttonInfo, 3);
            validatedSwitch.Children.Add(buttonInfo);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsMetrologicalEventResetSupported(model)
                || UIDeviceRules.IsNonMetrologicalEventResetSupported(model)
                || UIDeviceRules.IsCurrentDiagnosticsResetSupported(model)
                || UIDeviceRules.IsEnrolledDetectedListResetSupported(model)
                || UIDeviceRules.IsNotEnrolledDetectedListResetSupported(model)
                || UIDeviceRules.IsWhiteListResetSupported(model)
                || UIDeviceRules.IsBlackListResetSupported(model);
        }
    }
}