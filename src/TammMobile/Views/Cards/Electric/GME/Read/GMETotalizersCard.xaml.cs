using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;
using Xamarin.Forms;

namespace TammMobile.Views.Cards.Electric.GME.Read
{
    public partial class GMETotalizersCard : TrnCard
    {
        public GMETotalizersCard()
            : this(null)
        {
        }

        public GMETotalizersCard(ITMContext context)
        {
            InitializeComponent();

            if (context is not null)
                CreateControls(context);
        }

        private void CreateControls(ITMContext context)
        {
            content.Children.Clear();

            IDeviceModel model = context.Stage.Device.Model;

            if (UIDeviceRules.IsImportedActiveEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ImportedActiveEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsExportedActiveEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true,
                };
                entry.SetBindingsFor("ExportedActiveEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsImportedReactiveInductiveEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ImportedReactiveInductiveEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsImportedReactiveCapacitiveEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ImportedReactiveCapacitiveEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsExportedReactiveInductiveEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ExportedReactiveInductiveEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsExportedReactiveCapacitiveEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ExportedReactiveCapacitiveEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsImportedApparentEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ImportedApparentEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsExportedApparentEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ExportedApparentEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsImportedReactiveEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ImportedReactiveEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsExportedReactiveEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ExportedReactiveEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsReactiveInductiveEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ReactiveInductiveEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsReactiveCapacitiveEnergyTotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ReactiveCapacitiveEnergyTotalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsImportedActiveEnergyL1TotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ImportedActiveEnergyL1Totalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsImportedActiveEnergyL2TotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ImportedActiveEnergyL2Totalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsImportedActiveEnergyL3TotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ImportedActiveEnergyL3Totalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsExportedActiveEnergyL1TotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ExportedActiveEnergyL1Totalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsExportedActiveEnergyL2TotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ExportedActiveEnergyL2Totalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsExportedActiveEnergyL3TotalizerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ExportedActiveEnergyL3Totalizer");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsImportedActivePeakPowerWithTimestampSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ImportedActivePeakPowerWithTimestamp");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsExportedActivePeakPowerWithTimestampSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ExportedActivePeakPowerWithTimestamp");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsImportedActivePeakPowerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ImportedActivePeakPower");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }

            if (UIDeviceRules.IsExportedActivePeakPowerSupported(model))
            {
                var entry = new TrnEntry
                {
                    IsReadOnly = true
                };
                entry.SetBindingsFor("ExportedActivePeakPower");
                entry.SetBinding(TrnEntry.HeaderProperty, "Header");
                content.Children.Add(entry);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsImportedActiveEnergyTotalizerSupported(model)
                || UIDeviceRules.IsExportedActiveEnergyTotalizerSupported(model)
                || UIDeviceRules.IsImportedReactiveInductiveEnergyTotalizerSupported(model)
                || UIDeviceRules.IsImportedReactiveCapacitiveEnergyTotalizerSupported(model)
                || UIDeviceRules.IsExportedReactiveInductiveEnergyTotalizerSupported(model)
                || UIDeviceRules.IsExportedReactiveCapacitiveEnergyTotalizerSupported(model)
                || UIDeviceRules.IsImportedApparentEnergyTotalizerSupported(model)
                || UIDeviceRules.IsExportedApparentEnergyTotalizerSupported(model)
                || UIDeviceRules.IsImportedReactiveEnergyTotalizerSupported(model)
                || UIDeviceRules.IsExportedReactiveEnergyTotalizerSupported(model)
                || UIDeviceRules.IsReactiveInductiveEnergyTotalizerSupported(model)
                || UIDeviceRules.IsReactiveCapacitiveEnergyTotalizerSupported(model)
                || UIDeviceRules.IsImportedActiveEnergyL1TotalizerSupported(model)
                || UIDeviceRules.IsImportedActiveEnergyL2TotalizerSupported(model)
                || UIDeviceRules.IsImportedActiveEnergyL3TotalizerSupported(model)
                || UIDeviceRules.IsExportedActiveEnergyL1TotalizerSupported(model)
                || UIDeviceRules.IsExportedActiveEnergyL2TotalizerSupported(model)
                || UIDeviceRules.IsExportedActiveEnergyL3TotalizerSupported(model)
                || UIDeviceRules.IsImportedActivePeakPowerSupported(model)
                || UIDeviceRules.IsExportedActivePeakPowerSupported(model)
                || UIDeviceRules.IsImportedActivePeakPowerWithTimestampSupported(model)
                || UIDeviceRules.IsExportedActivePeakPowerWithTimestampSupported(model);
        }
    }
}