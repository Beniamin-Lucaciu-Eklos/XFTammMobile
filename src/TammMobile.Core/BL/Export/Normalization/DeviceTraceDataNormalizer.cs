using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.Core.BL.Export
{
    public class DeviceTraceDataNormalizer : DeviceDataNormalizer<DeviceMeasure, DeviceTraceSearchResultDescriptor>
    {
        public override List<DeviceTraceSearchResultDescriptor> Normalize(List<DeviceMeasure> samples)
        {
            var builtItems = new List<DeviceTraceSearchResultDescriptor>();

            try
            {
                switch (Context.Stage.Device.Model.DeviceKind)
                {
                    case TammMobileDeviceKind.GdMEnergy:
                        {
                            var qhSamplesEE = samples.Where(x => x.SamplingKind == DeviceMeasureSamplingKind.QuarterHourly).ToList();

                            var tracesActiveEnergyImport = qhSamplesEE.BuildQuarterHourlyTracesForElectricService(DeviceMeasureKind.ImportedActiveEnergy, UnitMeasure.Wh);
                            builtItems.AddRange(tracesActiveEnergyImport);

                            var tracesActiveEnergyExport = qhSamplesEE.BuildQuarterHourlyTracesForElectricService(DeviceMeasureKind.ExportedActiveEnergy, UnitMeasure.Wh);
                            builtItems.AddRange(tracesActiveEnergyExport);

                            var tracesReactiveEnergyQI = qhSamplesEE.BuildQuarterHourlyTracesForElectricService(DeviceMeasureKind.ImportedReactiveInductiveEnergy, UnitMeasure.varh);
                            builtItems.AddRange(tracesReactiveEnergyQI);

                            var tracesReactiveEnergyQII = qhSamplesEE.BuildQuarterHourlyTracesForElectricService(DeviceMeasureKind.ImportedReactiveCapacitiveEnergy, UnitMeasure.varh);
                            builtItems.AddRange(tracesReactiveEnergyQII);

                            var tracesReactiveEnergyQIII = qhSamplesEE.BuildQuarterHourlyTracesForElectricService(DeviceMeasureKind.ExportedReactiveInductiveEnergy, UnitMeasure.varh);
                            builtItems.AddRange(tracesReactiveEnergyQIII);

                            var tracesReactiveEnergyQIV = qhSamplesEE.BuildQuarterHourlyTracesForElectricService(DeviceMeasureKind.ExportedReactiveCapacitiveEnergy, UnitMeasure.varh);
                            builtItems.AddRange(tracesReactiveEnergyQIV);
                        }
                        break;
                    case TammMobileDeviceKind.GdM:
                        {
                            if (Context.Stage.Device.Model.Service == Terranova.EIP.Plugin.MDM.Abstractions.MdmServiceKind.Gas)
                            {
                                var hSamplesGas = samples.Where(x => x.SamplingKind == DeviceMeasureSamplingKind.Hourly).ToList();

                                UnitMeasure qbUnitMeasure = Context.Stage.Device.Model.MeasurementSystem == DeviceMeasurementSystem.International ? UnitMeasure.SMch : UnitMeasure.ccfh;
                                UnitMeasure qmUnitMeasure = Context.Stage.Device.Model.MeasurementSystem == DeviceMeasurementSystem.International ? UnitMeasure.Mch : UnitMeasure.cfh;

                                var deviceTimezone = Context.Stage.Device.TimeZone?.Value;
                                var startOfConventionalGasDay = Context.Stage.Device.StartOfConventionalGasDay?.Value;

                                var tracesQb = hSamplesGas.BuildHourlyTracesForGasService(DeviceMeasureKind.CompensatedFlow, qbUnitMeasure, deviceTimezone, startOfConventionalGasDay);
                                builtItems.AddRange(tracesQb);

                                var tracesQm = hSamplesGas.BuildHourlyTracesForGasService(DeviceMeasureKind.MeasuredFlow, qmUnitMeasure, deviceTimezone, startOfConventionalGasDay);
                                builtItems.AddRange(tracesQm);

                                var tracesP = hSamplesGas.BuildHourlyTracesForGasService(DeviceMeasureKind.Pressure, UnitMeasure.PressureBar, deviceTimezone, startOfConventionalGasDay);
                                builtItems.AddRange(tracesP);

                                var tracesT = hSamplesGas.BuildHourlyTracesForGasService(DeviceMeasureKind.Temperature, UnitMeasure.TemperatureK, deviceTimezone, startOfConventionalGasDay);
                                builtItems.AddRange(tracesT);
                            }

                            //TMBL [DATI_ISOLA]: Aggiungere curve orarie per Acqua
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Context.Logger.WriteError(ex);
                throw;
            }

            foreach (var item in builtItems)
                item.FillFromContext(Context);

            return builtItems;
        }
    }
}
