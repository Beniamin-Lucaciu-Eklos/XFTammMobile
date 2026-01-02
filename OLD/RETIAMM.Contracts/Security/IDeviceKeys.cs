using TammMobile.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Security
{
    public interface IDeviceKeys : IClearable, ITakingValues<IDeviceKeys>
    {
        string KEYT { get; set; }
        string KEYC { get; set; }
        string USN0 { get; set; }
        byte[] PWD0 { get; set; }
        string USN1 { get; set; }
        string PWD1 { get; set; }
        string KeyGarante { get; set; }
        bool HasKeyT { get; }
        bool HasKeyC { get; }
        bool HasPWD0 { get; }
        DeviceKeysOrigin Origin { get; set; }
        IDeviceKeys ShallowCopy();
    }
}
