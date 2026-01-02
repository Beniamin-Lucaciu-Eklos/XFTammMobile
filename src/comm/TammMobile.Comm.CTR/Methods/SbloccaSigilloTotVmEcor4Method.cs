using SACObjects.Communications.Protocols;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Methods
{
    public class SbloccaSigilloTotVmEcor4Method : CtrDeviceField<Sigilli>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SIGILLO_VM_S_METERITALIA_ECOR4 };

        public SbloccaSigilloTotVmEcor4Method(ITMDevice device)
            : base(CtrObj.DisattivaSigilli, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.ExecuteByPreparing;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SbloccaSigilloTotVmEcor4Method), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(Sigilli.Reserved14);//Ecor4TotVm
        }

        public override Sigilli Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            return Value;
        }
    }
}