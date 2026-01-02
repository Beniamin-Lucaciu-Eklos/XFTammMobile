using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Water.Read
{
    public partial class DisplayDataVisualizationCard : TrnCard
    {
        public DisplayDataVisualizationCard()
            : this(null)
        {
        }

        public DisplayDataVisualizationCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            //DisplayDataVisualization
            if (UIDeviceRules.IsDisplayDataVisualizationWaterSupported(model))
            {
                var displayDataVisualizationEntry = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "DisplayDataVisualization".GetClientResource()
                };
                displayDataVisualizationEntry.SetBindingsFor("DisplayDataVisualization");
                content.Children.Add(displayDataVisualizationEntry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsDisplayDataVisualizationWaterSupported(model);
        }
    }
}
