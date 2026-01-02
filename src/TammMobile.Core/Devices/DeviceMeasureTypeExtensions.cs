using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core.Devices
{
    public static class DeviceMeasureKindExtensions
    {
        public static UnitMeasure AsUnitMeasure(this DeviceMeasureKind type)
        {
            if (type == DeviceMeasureKind.ExportedActiveEnergy
                || type == DeviceMeasureKind.ImportedActiveEnergy)
                return UnitMeasure.Wh;

            if (type == DeviceMeasureKind.ImportedActivePower
                || type == DeviceMeasureKind.ExportedActivePower)
                return UnitMeasure.W;            

            if (type == DeviceMeasureKind.ImportedReactiveInductiveEnergy
                || type == DeviceMeasureKind.ImportedReactiveCapacitiveEnergy
                || type == DeviceMeasureKind.ExportedReactiveInductiveEnergy
                || type == DeviceMeasureKind.ExportedReactiveCapacitiveEnergy)
                return UnitMeasure.varh;

            if (type == DeviceMeasureKind.ExportedActivePower
                || type == DeviceMeasureKind.ImportedActivePower)
                return UnitMeasure.W;

            if (type == DeviceMeasureKind.ImportedReactiveInductivePower
                || type == DeviceMeasureKind.ImportedReactiveCapacitivePower
                || type == DeviceMeasureKind.ExportedReactiveInductivePower
                || type == DeviceMeasureKind.ExportedReactiveCapacitivePower)
                return UnitMeasure.VAr;


            throw new ArgumentException($"unmatched DeviceMeasureKind {type}");
        }
    }
}
