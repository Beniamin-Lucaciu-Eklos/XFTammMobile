using System;
using TammMobile.Comm.IEC21.Attributes.Siemens.Clock;
using TammMobile.Comm.IEC21.Attributes.Siemens.General;
using TammMobile.Comm.IEC21.Attributes.Siemens.Readings;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.IEC21.Maps
{
    public class IEC21SiemensDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<IEC21SiemensDeviceOperationMap> _map = new Lazy<IEC21SiemensDeviceOperationMap>(() => new IEC21SiemensDeviceOperationMap());

        public static IEC21SiemensDeviceOperationMap Instance { get { return _map.Value; } }

        private IEC21SiemensDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, IEC21SiemensSRNAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, IECSiemensClockDateAttribute.CreateInfo(),
                                                         IECSiemensClockTimeAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, IECSiemensClockDateAttribute.CreateInfo(),
                                                         IECSiemensClockTimeAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DTL_R, QuarterHourlyForSiemensAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DML_R, MonthlyBillingAndCurrentValuesForSiemensAttribute.CreateInfo());
        }
    }
}
