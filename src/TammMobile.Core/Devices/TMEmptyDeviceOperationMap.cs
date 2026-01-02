using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Core.Activities;

namespace TammMobile.Core.Devices
{
    public sealed class TMEmptyDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<TMEmptyDeviceOperationMap> _map = new Lazy<TMEmptyDeviceOperationMap>(() => new TMEmptyDeviceOperationMap());

        public static TMEmptyDeviceOperationMap Instance { get { return _map.Value; } }

        private TMEmptyDeviceOperationMap()
        {
        }
    }
}
