using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Comm.Dlms.Types.General.Metersit;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Communication
{
    public class PushSchedulerOnOrphanStateExecutionTimeForMetersitDnNBIoTAttribute : PushSchedulerBaseExecutionTimeForMetersitDnNBioTAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE };

        public PushSchedulerOnOrphanStateExecutionTimeForMetersitDnNBIoTAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PushSchedulerOnOrphanStateExecutionTimeForMetersitDnNBIoTAttribute(ITMDevice device, MicroOperationParam microOpeParam, TammDeviceFieldModelParam[] modelParams)
           : base(new byte[] { 0, 4, 15, 0, 4, 255 }, 22, 4, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnOrphanStateExecutionTimeForMetersitDnNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime1(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings1OnOrphanState;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime2(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings2OnOrphanState;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime3(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings3OnOrphanState;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime4(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings4OnOrphanState;
        }
    }
}