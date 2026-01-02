using System;
using TammMobile.Comm.IEC21.Attributes.LandisGyrIec;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.IEC21.Maps
{
    public class IEC21LandisGyrIecDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<IEC21LandisGyrIecDeviceOperationMap> _map = new Lazy<IEC21LandisGyrIecDeviceOperationMap>(() => new IEC21LandisGyrIecDeviceOperationMap());

        public static IEC21LandisGyrIecDeviceOperationMap Instance { get { return _map.Value; } }

        private IEC21LandisGyrIecDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, IEC21LandisGyrIecSRNAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, ClockForLandisGyrIecAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, SetClockForLandisGyrIecAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.TEN_G, CurrentValuesForLandisGyrIecAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.DML_R, MonthlyBillingForLandisGyrIecAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DTL_R, QuarterHourlyForLandisGyrIecAttribute.CreateInfo());
        }
    }
}
