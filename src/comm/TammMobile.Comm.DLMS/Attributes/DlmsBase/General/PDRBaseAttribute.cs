using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class PdrBaseAttribute : MeteringPointIdBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PDR };
        public new int MaxLength = 14;

        public PdrBaseAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
    }
}