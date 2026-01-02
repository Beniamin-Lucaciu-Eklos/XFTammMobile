
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using Tsm;

namespace TammMobile.Comm.Dlms.Methods
{
    public class AAReplyToHLSAuthMethod : DLMSMethod<byte[]>
    {
        public AAReplyToHLSAuthMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 40, 0, 3, 255 }, 15, 1, device)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            if (value is byte[])
            {
                this.Value = (byte[])value;
            }
            else
            {
                throw new AuthenticationException();
            }
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return Value.ToOctetString(); } }
    }
}
