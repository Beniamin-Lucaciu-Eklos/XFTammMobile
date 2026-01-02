using System;
using TammMobile.Comm.IEC21.Attributes.Cewe.General;
using TammMobile.Core.Activities;
using TammMobile.Comm.IEC21.Attributes.Cewe.Energy;
using TammMobile.Comm.IEC21.Attributes.Cewe.Firmware;
using TammMobile.Comm.IEC21.Attributes.Cewe.Clock;

namespace TammMobile.Comm.IEC21.Maps
{
    public class IEC21CewePometerDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<IEC21CewePometerDeviceOperationMap> _map = new Lazy<IEC21CewePometerDeviceOperationMap>(() => new IEC21CewePometerDeviceOperationMap());

        public static IEC21CewePometerDeviceOperationMap Instance { get { return _map.Value; } }

        private IEC21CewePometerDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, IEC21CeweSerialNumberAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, IEC21CeweClockObisAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, IEC21CeweClockObisAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.FWV_G, IEC21CeweFWMetrologiclaVersion.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.TEN_G, IEC21CeweCumulativeEnergyRegistersAttribute.CreateInfo(),
                                                         IEC21CeweMDPower0Attribute.CreateInfo(),
                                                         IEC21CeweMDPower1Attribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.VGI_G, IEC21CeweIstantEnergyValuesAttribute.CreateInfo());
        }
    }
}
