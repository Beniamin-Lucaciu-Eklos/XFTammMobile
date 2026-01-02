using TammMobile.Comm.Dlms.Attributes.DlmsBase;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra
{
    public class MaxActiveEnergyImportScalerForIskraMT880 : ScalerUnitAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.MAX_ACTIVE_ENERGY_IMPORT_SCALER };

        public MaxActiveEnergyImportScalerForIskraMT880(ITMDevice device)
            : base(new byte[] { 1, 0, 1, 6, 0, 255 }, 4, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MaxActiveEnergyImportScalerForIskraMT880), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MaxActiveEnergyImportScaler.SetValue(Value.Scaler, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MaxActiveEnergyImportScaler.Invalidate(exInvalidate);
        }
    }
}