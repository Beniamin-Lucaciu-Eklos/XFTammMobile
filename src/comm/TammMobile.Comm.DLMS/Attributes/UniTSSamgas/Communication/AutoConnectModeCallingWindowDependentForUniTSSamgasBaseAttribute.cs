using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public abstract class AutoConnectModeCallingWindowDependentForUniTSSamgasBaseAttribute : AutoConnectCallingWindowForUniTSAttribute
    {
        public AutoConnectModeCallingWindowDependentForUniTSSamgasBaseAttribute(ITMDevice device, MicroOperationParam _SupportedMicroOpeParam, TammDeviceFieldModelParam[] _SupportedModelParams)
            : base(device, _SupportedMicroOpeParam, _SupportedModelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            bool sacCommunicationEnabled = valuesForWriting.IsSacCommunicationEnabled.Value;

            if (sacCommunicationEnabled)
            {
                if (valuesForWriting.AwakeningTime1.Value is null)
                {
                    TimeSpan defaultHourForWindow = Constants.DefaultStartOfConventionalDay;
                    valuesForWriting.AwakeningTime1.SetValue(defaultHourForWindow);
                }
            }
            else
            {
                TimeSpan? disabledWindowForOldSamgasFirmwares = null;
                valuesForWriting.AwakeningTime1.SetValue(disabledWindowForOldSamgasFirmwares);
                valuesForWriting.AwakeningTime2.SetValue(disabledWindowForOldSamgasFirmwares);
                valuesForWriting.AwakeningTime3.SetValue(disabledWindowForOldSamgasFirmwares);
                valuesForWriting.AwakeningTime4.SetValue(disabledWindowForOldSamgasFirmwares);
            }

            base.SetValue(valuesForReading, valuesForWriting);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            List<DLMSWindowElement> executionTimes = Value;
            if (executionTimes is null)
                executionTimes = new List<DLMSWindowElement>();

            bool isSamgasAutoConnectModeEnabled = executionTimes.Count > 0 && executionTimes[0] is not null && executionTimes[0].AsTimeSpan is not null;
            bool isAutoConnectModeEnabled = valuesForReading.IsSacCommunicationEnabled.IsValid ? valuesForReading.IsSacCommunicationEnabled.Value : true;
            valuesForReading.IsSacCommunicationEnabled.SetValue(isSamgasAutoConnectModeEnabled && isAutoConnectModeEnabled);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IsSacCommunicationEnabled.SetValue(valuesForWriting.IsSacCommunicationEnabled.Value, valuesForWriting.IsSacCommunicationEnabled.ValueException);
        }
    }
}