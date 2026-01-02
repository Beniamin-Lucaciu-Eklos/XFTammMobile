using System;
using TammMobile.Comm.IEC21.Attributes.Elster.Clock;
using TammMobile.Comm.IEC21.Attributes.Elster.Energy;
using TammMobile.Comm.IEC21.Attributes.Elster.General;
using TammMobile.Comm.IEC21.Attributes.Elster.Readings;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.IEC21.Maps
{
    public class IEC21ElsterDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<IEC21ElsterDeviceOperationMap> _map = new Lazy<IEC21ElsterDeviceOperationMap>(() => new IEC21ElsterDeviceOperationMap());

        public static IEC21ElsterDeviceOperationMap Instance { get { return _map.Value; } }

        private IEC21ElsterDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationKind.SRN_G, SerialNumberForElsterAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.SCI_G, IEC21ElsterEnergySchemeIdentificationAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationKind.CLO_G, IEC21ElsterClockObisAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.CLO_S, IEC21ElsterClockObisAttribute.CreateInfo());

#if !DEBUG_TEST_FEATURES
            AddModelOpeParams(DeviceOperationKind.TEN_G, IEC21ElsterCumulativeEnergyRegistersAttribute.CreateInfo());
#else
            AddModelOpeParams(DeviceOperationKind.TEN_G, IEC21ElsterCumulativeEnergyRegistersAttribute.CreateInfo(),
                                                         IEC21ElsterCumulativePowerRegisters001Attribute.CreateInfo(),
                                                         IEC21ElsterCumulativePowerRegisters002Attribute.CreateInfo(),
                                                         IEC21ElsterCumulativePowerRegisters003Attribute.CreateInfo(),
                                                         IEC21ElsterCumulativePowerRegisters004Attribute.CreateInfo(),
                                                         IEC21ElsterCumulativePowerRegisters005Attribute.CreateInfo());
#endif
            AddModelOpeParams(DeviceOperationKind.DML_R, MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.ELP_A, LoadProfileRegisterSettingsWritingForElsterAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.ELP_G, LoadProfileRegisterSettingsReadingForElsterAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationKind.DTL_R, QuarterHourlyLoadProfileCaptureObjectsForElsterA1700Attribute.CreateInfo());
            //AddModelOpeParams(DeviceOperationKind.DLE_R, LogbookEventsCaptureObjectsForElster1700Attribute.CreateInfo());
        }
    }
}
