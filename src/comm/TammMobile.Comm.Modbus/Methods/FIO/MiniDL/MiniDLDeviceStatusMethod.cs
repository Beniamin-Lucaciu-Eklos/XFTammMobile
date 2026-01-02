using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Modbus.Types.FIO.MiniDL;
using System.Globalization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Modbus.Methods.FIO.MiniDL
{
    public class MiniDLDeviceStatusMethod : MiniDLMasterCommandMethod
    {
        public MiniDLDeviceStatusMethod(IDevice device)
            : base(device)
        {
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(MiniDLDeviceStatusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            if (valuesForWriting.Status.Value == TMDeviceStatus.Normal)
                SetValue((ushort)MiniDLCommandValue.EnterNormalOperationStatus);

            else if (valuesForWriting.Status.Value == TMDeviceStatus.Maintenance)
                SetValue((ushort)MiniDLCommandValue.EnterMaintenanceStatus);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            valuesForReading.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);
        }
    }
}
