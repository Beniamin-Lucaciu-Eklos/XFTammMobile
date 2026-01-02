using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy
{
    public abstract class MaxDemandActivePowerImportWithTimestampAttribute : MaxDemandActivePowerWithTimestampAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.IMPORTED_ACTIVE_PEAK_POWER_WITH_TIMESTAMP };

        public MaxDemandActivePowerImportWithTimestampAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActivePeakPower.SetValue(Value.Item1, ValueException);
            valuesForReading.ImportedActivePeakPower.Timestamp = Value.Item2;
            valuesForReading.ImportedActivePeakPower.UnitMeasure = GetDeviceUnitMeasure();
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActivePeakPower.Invalidate(exInvalidate);
        }
    }
}