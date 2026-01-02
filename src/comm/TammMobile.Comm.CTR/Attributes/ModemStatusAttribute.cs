using PersistentStore;
using SACObjects.Communications.Protocols;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using FiorentiniModemStatus = PersistentStore.FiorentiniModemStatus;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class ModemStatusAttribute : CtrDeviceField<FiorentiniModemStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GSM_MODEM_STATUS };
        
        public ModemStatusAttribute(ITMDevice device)
            : base(CtrObj.CustomA004Object, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ModemStatusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            TerminaleExtraInfo internalInfo = value.InternalInfo;
            Value = new FiorentiniModemStatus
            {
                callStatus = internalInfo.fiorentiniModemStatus.callStatus,
                modemStatus = internalInfo.fiorentiniModemStatus.modemStatus,
                smsStatus = internalInfo.fiorentiniModemStatus.smsStatus,
            };
            SetValue(Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            FiorentiniModemStatus newValue = new FiorentiniModemStatus();

            newValue.callStatus = (FiorentiniModemCall)valuesForWriting.ModemNetworkStatus.Value;
            newValue.modemStatus = (FiorentiniModemInit)valuesForWriting.ModemStatus.Value;
            //newValue.smsStatus = valuesForWriting.Password.Value;
            SetValue(newValue);
        }

        public ModemStatusForCTRV2 Status
        {
            get
            {
                return new ModemStatusForCTRV2((byte)Value.modemStatus, (byte)Value.callStatus, (byte)Value.smsStatus);
            }
        }

        public override FiorentiniModemStatus Value { get; protected set; }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return null;
        }

    }
}