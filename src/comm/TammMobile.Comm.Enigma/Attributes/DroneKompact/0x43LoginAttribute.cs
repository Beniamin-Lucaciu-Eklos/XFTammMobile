using TammMobile.Comm.Enigma.Types.DroneKompact;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Enigma.Attributes.DroneKompact
{
    public class LoginAttribute : EnigmaFieldBase<LoginStructure>
    {
        public const byte Administrator = 0x08;

        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaDroneKompact,
        };
               
        public LoginAttribute()
            : this(null)
        {
        }

        public LoginAttribute(IDevice device)
            : base(0x43, TMDeviceFieldWriteMode.Exec, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new LoginStructure();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(LoginAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public void SetValue(byte user, byte[] password)
        {
            Value.User = user;
            Value.Password = password;
        }

        public override LoginStructure Value { get; protected set; }
    }
}