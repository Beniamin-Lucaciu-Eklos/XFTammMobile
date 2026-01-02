using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Core.BL.Export
{
    public class DeviceTotalizerDataNormalizer : DeviceDataNormalizer<DeviceMeasure, DeviceTotalizersSearchResultDescriptor>
    {
        public override List<DeviceTotalizersSearchResultDescriptor> Normalize(List<DeviceMeasure> samples)
        {
            var outcome = new List<DeviceTotalizersSearchResultDescriptor>();

            var managedTotalizers = samples.Where(x => x.SamplingKind == DeviceMeasureSamplingKind.Instantaneous
                                                        || x.SamplingKind == DeviceMeasureSamplingKind.Daily
                                                        || x.SamplingKind == DeviceMeasureSamplingKind.BillingPeriod
                                                 ).ToList();

            switch (Context.Stage.Device.Model.Service)
            {
                case MdmServiceKind.Electric:
                    {
                        var totalizersActiveEnergyImport = managedTotalizers.BuildTotalizersForElectricService(DeviceMeasureKind.ImportedActiveEnergy, DeviceMeasureRepresentation.Index, UnitMeasure.Wh);
                        outcome.AddRange(totalizersActiveEnergyImport);

                        var totalizersActiveEnergyExport = managedTotalizers.BuildTotalizersForElectricService(DeviceMeasureKind.ExportedActiveEnergy, DeviceMeasureRepresentation.Index, UnitMeasure.Wh);
                        outcome.AddRange(totalizersActiveEnergyExport);

                        var totalizersReactiveEnergyQI = managedTotalizers.BuildTotalizersForElectricService(DeviceMeasureKind.ImportedReactiveInductiveEnergy, DeviceMeasureRepresentation.Index, UnitMeasure.varh);
                        outcome.AddRange(totalizersReactiveEnergyQI);

                        var totalizersReactiveEnergyQII = managedTotalizers.BuildTotalizersForElectricService(DeviceMeasureKind.ImportedReactiveCapacitiveEnergy, DeviceMeasureRepresentation.Index, UnitMeasure.varh);
                        outcome.AddRange(totalizersReactiveEnergyQII);

                        var totalizersReactiveEnergyQIII = managedTotalizers.BuildTotalizersForElectricService(DeviceMeasureKind.ExportedReactiveInductiveEnergy, DeviceMeasureRepresentation.Index, UnitMeasure.varh);
                        outcome.AddRange(totalizersReactiveEnergyQIII);

                        var totalizersReactiveEnergyQIV = managedTotalizers.BuildTotalizersForElectricService(DeviceMeasureKind.ExportedReactiveCapacitiveEnergy, DeviceMeasureRepresentation.Index, UnitMeasure.varh);
                        outcome.AddRange(totalizersReactiveEnergyQIV);

                        var totalizersMaxActivePowerImport = managedTotalizers.BuildTotalizersForElectricService(DeviceMeasureKind.ImportedActivePower, DeviceMeasureRepresentation.Max, UnitMeasure.W);
                        outcome.AddRange(totalizersMaxActivePowerImport);

                        var totalizersMaxActivePowerExport = managedTotalizers.BuildTotalizersForElectricService(DeviceMeasureKind.ExportedActivePower, DeviceMeasureRepresentation.Max, UnitMeasure.W);
                        outcome.AddRange(totalizersMaxActivePowerExport);
                    }
                    break;

                case MdmServiceKind.Gas:
                    {
                        var totalizersVb = managedTotalizers.BuildTotalizersForGasService(DeviceMeasureKind.CompensatedVolume, DeviceMeasureRepresentation.Index, UnitMeasure.SMc);
                        outcome.AddRange(totalizersVb);

                        var totalizersVe = managedTotalizers.BuildTotalizersForGasService(DeviceMeasureKind.CompensatedVolumeInError, DeviceMeasureRepresentation.Index, UnitMeasure.SMc);
                        outcome.AddRange(totalizersVe);

                        var totalizersVm = managedTotalizers.BuildTotalizersForGasService(DeviceMeasureKind.MeasuredVolume, DeviceMeasureRepresentation.Index, UnitMeasure.Mc);
                        outcome.AddRange(totalizersVm);

                        var totalizersVme = managedTotalizers.BuildTotalizersForGasService(DeviceMeasureKind.MeasuredVolumeInError, DeviceMeasureRepresentation.Index, UnitMeasure.Mc);
                        outcome.AddRange(totalizersVme);
                    }
                    break;
            }

            foreach (var item in outcome)
                item.FillFromContext(Context);

            return outcome;
        }
    }
}
