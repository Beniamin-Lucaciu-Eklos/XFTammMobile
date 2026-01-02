using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class WaterDeviceDiagnosticCard : TrnCard
    {
        public WaterDeviceDiagnosticCard()
            : this(null)
        {
        }

        public WaterDeviceDiagnosticCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;
            var resources = context.Resources;

            var currentDiagnosticsStackLayout = new StackLayout();
            var captionLabelForCurrentDiagnostics = new Label { Text = "CurrentDiagnostics".GetClientResource() };
            captionLabelForCurrentDiagnostics.SetDynamicResource(Label.StyleProperty, Styles.FormLabelStyleKey);
            currentDiagnosticsStackLayout.Children.Add(captionLabelForCurrentDiagnostics);

            var trnNoCurrentDiagnosticsIssues = new TrnEntry { IsReadOnly = true, IsHeaderVisible = false, EntryTextColor = Color.Black };
            trnNoCurrentDiagnosticsIssues.SetBindingsFor("NoCurrentDiagnosticsIssues");
            currentDiagnosticsStackLayout.Children.Add(trnNoCurrentDiagnosticsIssues);

            currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("CurrentDiagnosticsValueLeak", resources.GetConstantResource(CurrentDiagnosticsValue.Leak));
            currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("CurrentDiagnosticsValueBurst", resources.GetConstantResource(CurrentDiagnosticsValue.Burst));
            currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("CurrentDiagnosticsValueOverflow", resources.GetConstantResource(CurrentDiagnosticsValue.Overflow));
            currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("CurrentDiagnosticsValueInverseFlux", resources.GetConstantResource(CurrentDiagnosticsValue.InverseFlux));
            currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("TamperingDetected", resources.GetConstantResource(CurrentDiagnosticsValue.TamperingDetected));
            currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("CurrentDiagnosticsValueReverseFlow", resources.GetConstantResource(CurrentDiagnosticsValue.ReverseFlow));
            currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("BatteryLevelLessThan10Percent", resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent));
            currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("CurrentDiagnosticsValueMBComm", resources.GetConstantResource(CurrentDiagnosticsValue.MBComm));
            currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("CurrentDiagnosticsValueIceError", resources.GetConstantResource(CurrentDiagnosticsValue.IceError));
            currentDiagnosticsStackLayout.AppendWithCurrentDiagnosticsWithFrameEditor("CurrentDiagnosticsValueNoWaterError", resources.GetConstantResource(CurrentDiagnosticsValue.NoWaterError));

            content.Children.Add(currentDiagnosticsStackLayout);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsCurrentDiagnosticFiorentiniWaterSupported(model);
        }
    }
}
