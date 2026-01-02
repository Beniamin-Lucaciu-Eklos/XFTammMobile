using SACObjects.Communications.Protocols;
using SharedDataStore;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class PCSAttribute : CtrDeviceField<float>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PCS };

        public PCSAttribute(ITMDevice device)
            : base(CtrObj.PCS_i_V8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.Register;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PCSAttribute), SupportedMicroOpeParam, SupportedModelParams);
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

            SetValue((float)vcg.PCS.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PCSCTR.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PCSCTR.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.PCSCTR.ValueToString(false);
            return descriptiveValue;
        }

        public override float Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.PCSCTR.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PCSCTR.SetValue(valuesForWriting.PCSCTR.Value, valuesForWriting.PCSCTR.ValueException);
        }

    }
}

