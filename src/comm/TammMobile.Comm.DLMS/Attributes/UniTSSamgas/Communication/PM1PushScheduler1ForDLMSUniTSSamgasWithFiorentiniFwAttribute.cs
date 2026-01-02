using System.Collections.Generic;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PM1PushScheduler1ForDLMSUniTSSamgasWithFiorentiniFwAttribute : AwakeningTimeForUnitsAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_WAKE_UP1_SAMGAS_WITH_FIORENTINI_FW };


        public PM1PushScheduler1ForDLMSUniTSSamgasWithFiorentiniFwAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1PushScheduler1ForDLMSUniTSSamgasWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            List<DLMSPM1ExecutionTime> elements = ToSamgasWithFiorentiniPM1ExecutionTimes(valuesForWriting);
            base.SetValue(elements);
        }

        public static List<DLMSPM1ExecutionTime> ToSamgasWithFiorentiniPM1ExecutionTimes(IDeviceValues values)
        {
            List<DLMSPM1ExecutionTime> elements = ToPM1ExecutionTimes(values);

            if (elements is null)
                elements = new List<DLMSPM1ExecutionTime>();

            for (int i = elements.Count; i < MaxAllowedElementsCount; i++)
            {
                elements.Add(DLMSPM1ExecutionTime.CreateForDisabledUniTS());
            }

            return elements;
        }
    }
}