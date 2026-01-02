using SACObjects.Communications.Protocols;
using SharedDataStore;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class H2Attribute : CtrDeviceField<float>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.H2 };

        public H2Attribute(ITMDevice device)
            : base(CtrObj.H2C, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.Register;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(H2Attribute), SupportedMicroOpeParam, SupportedModelParams);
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

            SetValue((float)vcg.H2C.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.H2CTR.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.H2CTR.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.H2CTR.ValueToString(false);
            return descriptiveValue;
        }

        public override float Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.H2CTR.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.H2CTR.SetValue(valuesForWriting.H2CTR.Value, valuesForWriting.H2CTR.ValueException);
        }

    }
}
