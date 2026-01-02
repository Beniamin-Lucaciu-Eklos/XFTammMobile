using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy
{
    public abstract class MaxDemandActivePowerExportWithTimestampAttribute : MaxDemandActivePowerWithTimestampAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.EXPORTED_ACTIVE_PEAK_POWER_WITH_TIMESTAMP };

        public MaxDemandActivePowerExportWithTimestampAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedActivePeakPower.SetValue(Value.Item1, ValueException);
            valuesForReading.ExportedActivePeakPower.Timestamp = Value.Item2;
            valuesForReading.ExportedActivePeakPower.UnitMeasure = GetDeviceUnitMeasure();
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedActivePeakPower.Invalidate(exInvalidate);
        }
    }
}