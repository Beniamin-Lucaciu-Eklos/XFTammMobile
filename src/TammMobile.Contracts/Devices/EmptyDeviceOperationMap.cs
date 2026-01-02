using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;

namespace TammMobile.Contracts.Devices
{
    public sealed class EmptyDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<EmptyDeviceOperationMap> _map = new Lazy<EmptyDeviceOperationMap>(() => new EmptyDeviceOperationMap());

        public static EmptyDeviceOperationMap Instance { get { return _map.Value; } }

        private EmptyDeviceOperationMap()
        {
        }
    }
}
