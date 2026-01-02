using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Types.General.MeterItalia;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.Communication
{
    public class PM1PushScheduler1ForDLMSUniTSMeteritalia169ExecutionTimeAttribute : DLMSAttribute<List<DLMSPushSchedulerExecutionTimeForMeterItalia169>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_WAKE_UP1_METERITALIA };

        public PM1PushScheduler1ForDLMSUniTSMeteritalia169ExecutionTimeAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 15, 0, 4, 255 }, 22, 4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public override List<DLMSPushSchedulerExecutionTimeForMeterItalia169> Value { get; protected set; }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1PushScheduler1ForDLMSUniTSMeteritalia169ExecutionTimeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            throw new NotImplementedException();
        }

        public override DlmsData TypedValue { get { return GetTypedValue(); } }

        protected virtual DlmsData GetTypedValue()
        {
            DlmsData typedArray;

            if (Value is not null && Value.Count > 0)
            {
                List<DlmsData> typedStructures = new List<DlmsData>();

                Value.Each(element => typedStructures.Add(element.GetTypedValue()));

                typedArray = new DlmsArray(typedStructures.ToArray());
            }
            else
            {
                typedArray = new DlmsArray();
            }

            return typedArray;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var values = new List<DLMSPushSchedulerExecutionTimeForMeterItalia169>();

            values.Add(new DLMSPushSchedulerExecutionTimeForMeterItalia169(valuesForWriting.AwakeningTime1?.Value));
            values.Add(new DLMSPushSchedulerExecutionTimeForMeterItalia169(valuesForWriting.AwakeningTime2?.Value));
            values.Add(new DLMSPushSchedulerExecutionTimeForMeterItalia169(valuesForWriting.AwakeningTime3?.Value));
            values.Add(new DLMSPushSchedulerExecutionTimeForMeterItalia169(valuesForWriting.AwakeningTime4?.Value));

            SetValue(values);
        }
    }
}
