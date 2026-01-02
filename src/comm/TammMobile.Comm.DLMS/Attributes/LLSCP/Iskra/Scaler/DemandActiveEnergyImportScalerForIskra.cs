using TammMobile.Comm.Dlms.Attributes.DlmsBase;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra
{
    public class DemandActiveEnergyImportScalerForIskraMT880 : ScalerUnitAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DEMAND_ACTIVE_ENERGY_IMPORT_SCALER };

        public DemandActiveEnergyImportScalerForIskraMT880(ITMDevice device)
            : base(new byte[] { 1, 0, 1, 5, 0, 255 }, 4, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DemandActiveEnergyImportScalerForIskraMT880), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.DemandActiveEnergyImportScaler.SetValue(Value.Scaler, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.DemandActiveEnergyImportScaler.Invalidate(exInvalidate);
        }
    }
}