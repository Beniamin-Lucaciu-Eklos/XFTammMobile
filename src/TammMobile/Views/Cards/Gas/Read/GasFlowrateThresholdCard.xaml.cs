using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace TammMobile.Views.Cards.Gas.Read
{
    public partial class GasFlowrateThresholdCard : TrnCard
    {
        public GasFlowrateThresholdCard()
            : this(null)
        {
        }

        public GasFlowrateThresholdCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //FlowratePressureThresholdsFiorentiniSsmIcon250Lte
            if (UIDeviceRules.IsFlowratePressureThresholdsFiorentiniSsmIcon250LteSupported(model))
            {
                var maximumFlowrateThresholdEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "MaximumFlowrateThreshold".GetClientResource()
                };
                maximumFlowrateThresholdEntry.SetBindingsFor("MaximumFlowrateThreshold");
                content.Children.Add(maximumFlowrateThresholdEntry);

                var highFlowrateThresholdEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "HighFlowrateThreshold".GetClientResource()
                };
                highFlowrateThresholdEntry.SetBindingsFor("HighFlowrateThreshold");
                content.Children.Add(highFlowrateThresholdEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsFlowratePressureThresholdsFiorentiniSsmIcon250LteSupported(model);
        }
    }
}