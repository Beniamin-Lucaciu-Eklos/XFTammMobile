using System;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using Tsm.Comm;

namespace TammMobile.Comm.Ctr.Layers;

public class CtrSettings : CommLayerSettings
{
    public const int DefaultTimeout = 60000;
    public const int DefaultRetries = 3;
    public const int DefaultBaudRate = 1;
    public const StopBits DefaultStopBits = StopBits.One;

    public const bool DefaultSendBreakOnDisconnect = false;

    public CtrSettings()
        : this(null, null, null, DeviceAssociationKind.Public, DefaultOpenTimeout, DefaultResponseTimeout, DefaultCloseTimeout, DefaultRetries)
    {
    }

    public CtrSettings(string keyC, string keyGarante, string password, DeviceAssociationKind associationKind,
                        TimeSpan openTimeout, TimeSpan responseTimeout, TimeSpan closeTimeout, int retries)
        : base(openTimeout, responseTimeout, closeTimeout, retries,
              sendBreakOnDisconnect: DefaultSendBreakOnDisconnect, keepConnectionOpened: false)
    {
        KeyC = keyC;
        KeyGarante = keyGarante;
        Password = password;

        SessionDataQueryOmitted = false;
    }

    public CtrSettings Acquire(CtrSettings other)
    {
        if (other is not null && other != this)
        {
            base.Acquire(other);

            KeyC = other.KeyC;
            KeyGarante = other.KeyGarante;
            Password = other.Password;

            SessionDataQueryOmitted = other.SessionDataQueryOmitted;
        }

        return this;
    }

    public string KeyC { get; set; }

    public string KeyGarante { get; set; }

    public string Password { get; set; }

    public bool SessionDataQueryOmitted { get; set; }
}
