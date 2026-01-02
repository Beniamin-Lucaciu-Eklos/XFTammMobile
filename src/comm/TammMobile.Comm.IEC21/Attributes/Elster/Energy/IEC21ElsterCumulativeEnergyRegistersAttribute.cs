using System;
using System.Collections.Generic;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Elster.Energy
{
    public class IEC21ElsterCumulativeEnergyRegistersAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_INSTANTANEOUS };

        public IEC21ElsterCumulativeEnergyRegistersAttribute(ITMDevice device)
            : base("507001", "40", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21ElsterCumulativeEnergyRegistersAttribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            SetEnergyValues(valuesForReading);

            valuesForReading.ImportedActiveEnergyTotalizer.ApplyDeviceValueConversionIfNeededForElster();
            valuesForReading.ExportedActiveEnergyTotalizer.ApplyDeviceValueConversionIfNeededForElster();
            valuesForReading.ImportedReactiveInductiveEnergyTotalizer.ApplyDeviceValueConversionIfNeededForElster();
            valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer.ApplyDeviceValueConversionIfNeededForElster();
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.ApplyDeviceValueConversionIfNeededForElster();
            valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer.ApplyDeviceValueConversionIfNeededForElster();
        }

        private void SetEnergyValues(IDeviceValues values)
        {
            List<string> decByteValuesSplit = new List<string>();

            try
            {
                for (int i = 0; i < Value.Length; i = i + 16)
                {
                    string tmp1 = Value.Substring(i, 16);

                    List<string> tmp2 = new List<string>();

                    for (int j = 0; j < tmp1.Length; j = j + 2)
                    {
                        tmp2.Add(tmp1[j].ToString() + tmp1[j + 1].ToString());
                    }

                    tmp2.Reverse();

                    string tmp3 = null;
                    foreach (string s in tmp2) tmp3 += s;

                    decByteValuesSplit.Add(tmp3);
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            double? activeEnergyImport = decByteValuesSplit?[0].TryParseAsDoubleInvariant();
            values.ImportedActiveEnergyTotalizer.SetValue(activeEnergyImport ?? 0, ValueToException(activeEnergyImport));
            values.ImportedActiveEnergyTotalizer.Timestamp = DateTime.Now;
            values.ImportedActiveEnergyTotalizer.UnitMeasure = UnitMeasure.Wh;

            double? activeEnergyExport = decByteValuesSplit?[1].TryParseAsDoubleInvariant();
            values.ExportedActiveEnergyTotalizer.SetValue(activeEnergyExport ?? 0, ValueToException(activeEnergyExport));
            values.ExportedActiveEnergyTotalizer.Timestamp = DateTime.Now;
            values.ExportedActiveEnergyTotalizer.UnitMeasure = UnitMeasure.Wh;

            double? reactiveEnergyQI = decByteValuesSplit?[2].TryParseAsDoubleInvariant();
            values.ImportedReactiveInductiveEnergyTotalizer.SetValue(reactiveEnergyQI ?? 0, ValueToException(reactiveEnergyQI));
            values.ImportedReactiveInductiveEnergyTotalizer.Timestamp = DateTime.Now;
            values.ImportedReactiveInductiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;

            double? reactiveEnergyQII = decByteValuesSplit?[3].TryParseAsDoubleInvariant();
            values.ImportedReactiveCapacitiveEnergyTotalizer.SetValue(reactiveEnergyQII ?? 0, ValueToException(reactiveEnergyQII));
            values.ImportedReactiveCapacitiveEnergyTotalizer.Timestamp = DateTime.Now;
            values.ImportedReactiveCapacitiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;

            double? reactuveEnergyQIII = decByteValuesSplit?[4].TryParseAsDoubleInvariant();
            values.ExportedReactiveInductiveEnergyTotalizer.SetValue(reactuveEnergyQIII ?? 0, ValueToException(reactuveEnergyQIII));
            values.ExportedReactiveInductiveEnergyTotalizer.Timestamp = DateTime.Now;
            values.ExportedReactiveInductiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;

            double? reactuveEnergyQIV = decByteValuesSplit?[5].TryParseAsDoubleInvariant();
            values.ExportedReactiveCapacitiveEnergyTotalizer.SetValue(reactuveEnergyQIV ?? 0, ValueToException(reactuveEnergyQIV));
            values.ExportedReactiveCapacitiveEnergyTotalizer.Timestamp = DateTime.Now;
            values.ExportedReactiveCapacitiveEnergyTotalizer.UnitMeasure = UnitMeasure.varh;
        }

        private TammDeviceValueException ValueToException(double? value) => value is null ? new TammMissingDeviceValueException() : null;

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ExportedActiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ImportedReactiveInductiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.Invalidate(exInvalidate);
            valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer.Invalidate(exInvalidate);
        }
    }
}
