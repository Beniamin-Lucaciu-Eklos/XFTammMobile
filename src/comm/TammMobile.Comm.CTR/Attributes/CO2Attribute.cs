using SACObjects.Communications.Protocols;
using SharedDataStore;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class CO2Attribute : CtrDeviceField<float>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CO2 };
        public CO2Attribute(ITMDevice device)
            : base(CtrObj.CO2C, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.Register;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CO2Attribute), SupportedMicroOpeParam, SupportedModelParams);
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

            SetValue((float)vcg.CO2C.Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.CO2CTR.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CO2CTR.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.CO2CTR.SetValue(valuesForWriting.CO2CTR.Value, valuesForWriting.CO2CTR.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CO2CTR.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.CO2CTR.ValueToString(false);
            return descriptiveValue;
        }

        public override float Value { get; protected set; }

    }
}
