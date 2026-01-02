using System;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Layers
{
    public class HDLCSettings : CommLayerSettings
    {
        public const int DefaultRetries = 3;
        public const bool DefaultSendBreakOnDisconnect = true;

        public HDLCSettings()
            : base(DefaultOpenTimeout, DefaultResponseTimeout, DefaultCloseTimeout, DefaultRetries,
                    DefaultSendBreakOnDisconnect, keepConnectionOpened: false)
        {
        }

        public DeviceAssociationKind AssociationKind { get; set; }

        public HDLCSettings Acquire(HDLCSettings other)
        {
            if (other is not null && other != this)
            {
                base.Acquire(other);

                AssociationKind = other.AssociationKind;
            }

            return this;
        }
    }
}