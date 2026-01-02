using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;
using CoreResourceDictionariesStyles = Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Styles;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasValveCard : TrnCard
    {
        public GasValveCard()
            : this(null)
        {
        }

        public GasValveCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            bool isValveClosed = context.Stage.Device.ValveState.IsValid ? !context.Stage.Device.ValveState.Value : true;

            //ValveOutputStateRead
            if (UIDeviceRules.IsValveOutputStateSupported(model))
            {
                var valveOutputStateRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "ValveOutputState".GetClientResource()
                };
                valveOutputStateRead.SetBindingsFor("ValveOutputState");
                content.Children.Add(valveOutputStateRead);
            }

            //ValveClosureCauseReading
            if (UIDeviceRules.IsValveClosureCauseSupported(model) && isValveClosed)
            {
                var readValveClosureCauseContainer = new Grid();
                readValveClosureCauseContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                readValveClosureCauseContainer.RowDefinitions.Add(new RowDefinition());

                var lblValveClosureCause = new Label
                {
                    Text = "ValveClosureCause".GetClientResource()
                };
                lblValveClosureCause.SetDynamicResource(Label.StyleProperty, CoreResourceDictionariesStyles.FormLabelStyleKey);
                readValveClosureCauseContainer.Children.Add(lblValveClosureCause);

                var valveClosureCauseStack = new StackLayout();
                Grid.SetRow(valveClosureCauseStack, 1);
                valveClosureCauseStack.AppendWithCurrentDiagnosticsWithFrameEditor("ValveClosedDueToCommunicationAbsenceForFewDays", "ValveClosedDueToCommunicationAbsenceForFewDays".GetClientResource());
                valveClosureCauseStack.AppendWithCurrentDiagnosticsWithFrameEditor("ValveClosedDueToFewTamperingAttempts", "ValveClosedDueToFewTamperingAttempts".GetClientResource());
                valveClosureCauseStack.AppendWithCurrentDiagnosticsWithFrameEditor("ValveClosedDueToBatteryLevelBelowDefinedValue", "ValveClosedDueToBatteryLevelBelowDefinedValue".GetClientResource());
                valveClosureCauseStack.AppendWithCurrentDiagnosticsWithFrameEditor("ValveClosedDueToUnauthorizedBatteryChange", "ValveClosedDueToUnauthorizedBatteryChange".GetClientResource());
                valveClosureCauseStack.AppendWithCurrentDiagnosticsWithFrameEditor("ValveClosedDueToBatteryChangeTimeExceededMaximumLimit", "ValveClosedDueToBatteryChangeTimeExceededMaximumLimit".GetClientResource());
                valveClosureCauseStack.AppendWithCurrentDiagnosticsWithFrameEditor("ValveClosedDueToMeasuringSystemFault", "ValveClosedDueToMeasuringSystemFault".GetClientResource());
                valveClosureCauseStack.AppendWithCurrentDiagnosticsWithFrameEditor("ValveClosedDueToRemoteOrLocalCommand", "ValveClosedDueToRemoteOrLocalCommand".GetClientResource());
                if (UIDeviceRules.IsValveManagementCplConcordiaF4Supported(model))
                {
                    valveClosureCauseStack.AppendWithCurrentDiagnosticsWithFrameEditor("ValveClosedDueToExhaustedPasswordAttempts", "ValveClosedDueToExhaustedPasswordAttempts".GetClientResource());
                    valveClosureCauseStack.AppendWithCurrentDiagnosticsWithFrameEditor("ValveClosedDueToExhaustedOpenAttempsDuringLeak", "ValveClosedDueToExhaustedOpenAttempsDuringLeak".GetClientResource());
                }
                readValveClosureCauseContainer.Children.Add(valveClosureCauseStack);
                content.Children.Add(readValveClosureCauseContainer);
            }

            //LastValveClosureCauseReading
            if (UIDeviceRules.IsValveLastClosureCauseSsmIcon250LteSupported(model))
            {
                var valveLastClosureCauseRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "LastValveClosureCause".GetClientResource()
                };
                valveLastClosureCauseRead.SetBindingsFor("ValveLastClosureCauseSsmIcon250Lte");
                content.Children.Add(valveLastClosureCauseRead);
            }

            //ValveControlStateRead
            if (UIDeviceRules.IsValveControlStateSupported(model))
            {
                var valveControlStateRead = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "ValveControlState".GetClientResource()
                };
                valveControlStateRead.SetBindingsFor("ValveControlState");
                content.Children.Add(valveControlStateRead);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsValveOutputStateSupported(model)
                || UIDeviceRules.IsValveClosureCauseSupported(model)
                || UIDeviceRules.IsValveLastClosureCauseSsmIcon250LteSupported(model)
                || UIDeviceRules.IsValveControlStateSupported(model);
        }
    }
}