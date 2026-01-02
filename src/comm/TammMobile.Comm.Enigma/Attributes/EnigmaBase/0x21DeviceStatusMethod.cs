using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Types;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class DeviceStatusMethod : EnigmaFieldBase<DeviceStatusChangeStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaNext,
            ModelParam.EnigmaDroneKompact
        };

        public DeviceStatusMethod()
            : this(null)
        {
        }

        public DeviceStatusMethod(IDevice device)
            : base(0x21, TMDeviceFieldWriteMode.Exec, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DeviceStatusChangeStructure();
            ActualStatus = TMDeviceStatus.InError;
            NewStatus = TMDeviceStatus.InError;
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(DeviceStatusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        //protected override void OnAcknowledgeReading(IDeviceData valuesForReading)
        //{
        //}

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            SetValue(valuesForReading.Status.Value, valuesForWriting.Status.Value);
        }

        private void SetValue(TMDeviceStatus actualStatus, TMDeviceStatus newStatus)
        {
            if (actualStatus == TMDeviceStatus.InError)
                throw new ArgumentException("Actual Value not specified");

            if (newStatus == TMDeviceStatus.InError)
                throw new ArgumentException("New Value not specified");

            switch (newStatus)
            {
                case TMDeviceStatus.Normal:
                    Value.NewStatus = 1;
                    break;

                case TMDeviceStatus.Maintenance:
                    Value.NewStatus = 2;
                    break;

                case TMDeviceStatus.NotConfigured:
                    Value.NewStatus = 0;
                    break;

                default:
                    throw new InvalidOperationException(string.Format("Invalid operation: Actual value:{0} - New Value:{1}", actualStatus, newStatus));
            }

            ActualStatus = actualStatus;
            NewStatus = newStatus;

            SetValue(Value);
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            valuesForReading.Status.SetValue(NewStatus, ValueException);
        }

        private TMDeviceStatus ActualStatus { get; set; }

        private TMDeviceStatus NewStatus { get; set; }

        public override DeviceStatusChangeStructure Value { get; protected set; }
    }
}