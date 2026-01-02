using TammMobile.Comm.Dlms.Attributes.DlmsBase;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra
{
    public class TotalActiveEnergyImportScalerForIskraMT880 : ScalerUnitAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.TOTAL_ACTIVE_ENERGY_IMPORT_SCALER };

        public TotalActiveEnergyImportScalerForIskraMT880(ITMDevice device)
            : base(new byte[] { 1, 0, 1, 8, 0, 255 }, 3, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(TotalActiveEnergyImportScalerForIskraMT880), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.TotalActiveEnergyImportScaler.SetValue(Value.Scaler, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.TotalActiveEnergyImportScaler.Invalidate(exInvalidate);
        }
    }
}