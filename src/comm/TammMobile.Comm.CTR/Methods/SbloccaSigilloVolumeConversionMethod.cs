using SACObjects.Communications.Protocols;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Methods
{
    public class SbloccaSigilloVolumeConversionMethod : CtrDeviceField<Sigilli>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SIGILLO_VOLUMES_ALIGNMENT_CTR_V8 };

        public SbloccaSigilloVolumeConversionMethod(ITMDevice device)
            : base(CtrObj.DisattivaSigilli, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.ExecuteByPreparing;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SbloccaSigilloVolumeConversionMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(Sigilli.VolumeConversionParamsChange);
        }

        public override Sigilli Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            return Value;
        }
    }
}