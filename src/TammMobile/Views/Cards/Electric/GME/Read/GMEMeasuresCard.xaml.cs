using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Electric.GME.Read
{
    public partial class GMEMeasuresCard : TrnCard
    {
        public GMEMeasuresCard()
            : this(null)
        {
        }

        public GMEMeasuresCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;
            
            if (UIDeviceRules.IsPhaseVoltageInstantaneousSupported(model))
            {
                AddPhaseWithThreeEntry("EnergyPhaseVoltage");
            }

            if (UIDeviceRules.IsPhaseCurrentInstantaneousSupported(model))
            {
                AddPhaseWithThreeEntry("EnergyPhaseCurrent");
            }

            if (UIDeviceRules.IsPhasePowerFactorInstantaneousSupported(model))
            {
                AddPhaseWithThreeEntry("EnergyPhasePowerFactor");
            }

            if (UIDeviceRules.IsVoltageCurrentDisplacementPhaseAngleL1_L2_L3Supported(model))
            {
                AddPhaseWithThreeEntry("VoltageCurrentDisplacementPhaseAngleL1_L2_L3");
            }

            if (UIDeviceRules.IsVoltageDisplacementPhaseAngleL3L1_L3L2_L2L1Supported(model))
            {
                AddPhaseWithThreeEntry("VoltageDisplacementPhaseAngleL3L1_L3L2_L2L1");
            }

            //Phases L1,L2,L3 order sequence...
            if (UIDeviceRules.IsPhaseSequenceFromPhaseAngleL1_L2_L3Supported(model))
            {
                var energyPhaseSequenceFromPhaseAngleL3L1_L3L2_L2L1Read = new TrnEntry
                {
                    IsReadOnly = true,
                    Header = "PhaseCycle".GetClientResource()
                };
                energyPhaseSequenceFromPhaseAngleL3L1_L3L2_L2L1Read.SetBindingsFor("EnergyPhaseSequenceFromPhaseAngle_L3L1_L3L2_L2L1");
                content.Children.Add(energyPhaseSequenceFromPhaseAngleL3L1_L3L2_L2L1Read);
            }
        }

        private void AddPhaseWithThreeEntry(string bindingPathViewModel)
        {
            //TODO: test, si fa una griglia 1x4...
            Grid gridEnergyPhases = new Grid();
            gridEnergyPhases.SetBinding(Grid.BindingContextProperty, bindingPathViewModel);
            gridEnergyPhases.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); //Header...
            gridEnergyPhases.RowDefinitions.Add(new RowDefinition()); //L1
            gridEnergyPhases.RowDefinitions.Add(new RowDefinition()); //L2
            gridEnergyPhases.RowDefinitions.Add(new RowDefinition()); //L3

            gridEnergyPhases.ColumnSpacing = Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Margins.Instance.DefaultItemSpacing;

            var lblEnergyPhasePhase = new Label
            {
                Style = Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Styles.Instance.FormLabelStyle,
            };
            lblEnergyPhasePhase.SetBinding(Label.TextProperty, "Header");
            gridEnergyPhases.Children.Add(lblEnergyPhasePhase);

            var energyPhaseL1 = new TrnEntry
            {
                IsReadOnly = true,
                IsHeaderVisible = false
            };
            energyPhaseL1.SetBindingsFor("Phase1");
            Grid.SetRow(energyPhaseL1, 1);
            Grid.SetColumn(energyPhaseL1, 0);
            gridEnergyPhases.Children.Add(energyPhaseL1);

            var energyPhaseL2 = new TrnEntry
            {
                IsReadOnly = true,
                IsHeaderVisible = false
            };
            energyPhaseL2.SetBindingsFor("Phase2");
            Grid.SetRow(energyPhaseL2, 2);
            Grid.SetColumn(energyPhaseL2, 0);
            gridEnergyPhases.Children.Add(energyPhaseL2);

            var energyPhaseL3 = new TrnEntry
            {
                IsReadOnly = true,
                IsHeaderVisible = false
            };
            energyPhaseL3.SetBindingsFor("Phase3");
            Grid.SetRow(energyPhaseL3, 3);
            Grid.SetColumn(energyPhaseL3, 0);
            gridEnergyPhases.Children.Add(energyPhaseL3);

            content.Children.Add(gridEnergyPhases);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPhaseVoltageInstantaneousSupported(model)
                || UIDeviceRules.IsPhaseCurrentInstantaneousSupported(model)
                || UIDeviceRules.IsPhasePowerFactorInstantaneousSupported(model)
                || UIDeviceRules.IsVoltageDisplacementPhaseAngleL3L1_L3L2_L2L1Supported(model)
                || UIDeviceRules.IsPhaseSequenceFromPhaseAngleL1_L2_L3Supported(model)
                || UIDeviceRules.IsInstantaneousActivePowerExportSupported(model)
                || UIDeviceRules.IsInstantaneousActivePowerImportSupported(model);
        }
    }
}
