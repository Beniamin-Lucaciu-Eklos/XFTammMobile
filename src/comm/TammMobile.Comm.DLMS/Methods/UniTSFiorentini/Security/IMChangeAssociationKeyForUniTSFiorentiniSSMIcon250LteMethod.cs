using TammMobile.Comm.Dlms.Methods;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm;

namespace TammMobile.Comm.DLMS.Methods.UniTSFiorentini.Security
{
    public class IMChangeAssociationKeyForUniTSFiorentiniSSMIcon250LteMethod : DLMSMethod<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.IM_SECURITY_KEYS_CHANGE_FIORENTINI_SSM_ICON250_LTE };

        public IMChangeAssociationKeyForUniTSFiorentiniSSMIcon250LteMethod(ITMDevice device)
            : this(new byte[] { 0, 0, 40, 0, 3, 255 }, 15, 2, device)
        {
        }

        public IMChangeAssociationKeyForUniTSFiorentiniSSMIcon250LteMethod(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IMChangeAssociationKeyForUniTSFiorentiniSSMIcon250LteMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                byte[] installerKeyByteVect = Value.ConvertHexStringToByteVector();
                return new Tsm.Dlms.Type.DlmsOctetString(installerKeyByteVect);
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Keys.KeyT);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Keys.KeyT = valuesForWriting.Keys.KeyT;
        }
    }
}
