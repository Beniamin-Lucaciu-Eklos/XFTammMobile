using SACObjects.Communications.Protocols;
using SharedDataStore;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class DGASAttribute : CtrDeviceField<float>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GAS_DENSITY };

        public DGASAttribute(ITMDevice device)
            : base(CtrObj.GASDENSITY, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.Register;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DGASAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {

            VolumeConversionGroup vcg = null;

            if (value.CurrentDeviceConfiguration is GasMeterConfiguration gmc)
            {
                if (gmc.VolumeConversion == null)
                    gmc.VolumeConversion = new VolumeConversionGroup();
                vcg = gmc.VolumeConversion;
            }

            SetValue((float)vcg.GASDENSITY.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.DGasCTR.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.DGasCTR.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.DGasCTR.ValueToString(false);
            return descriptiveValue;
        }

        public override float Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.DGasCTR.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.DGasCTR.SetValue(valuesForWriting.DGasCTR.Value, valuesForWriting.DGasCTR.ValueException);
        }
    }
}

