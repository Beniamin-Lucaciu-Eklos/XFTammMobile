using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Methods.FIO.MiniDL
{
    public class MiniDLEnterMaintenanceStatusMethod : MiniDLDeviceStatusMethod
    {
        public MiniDLEnterMaintenanceStatusMethod(IDevice device)
            : base(device)
        {
        }

        public static new TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLEnterMaintenanceStatusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }


        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            valuesForWriting.Status.SetValue(TMDeviceStatus.Maintenance);
            base.SetValue(valuesForReading, valuesForWriting);
        }
    }
}
