using SACObjects.Communications.Protocols;
using System;
using System.Globalization;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Methods
{
    public class FirmwareUpdateMethod : CtrDeviceField<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FW_UPDATE };

        public FirmwareUpdateMethod(ITMDevice device)
            : base(CtrObj.Pdr, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.UploadFirmware;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FirmwareUpdateMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            string vf = valuesForWriting.FirmwareVersion.Value;

            DateTime activationDate = valuesForReading.LocalDateTime.Value != null ? valuesForReading.LocalDateTime.Value.AddDays(-1) : new DateTime(2015, 1, 1, 1, 1, 1);
            SetValue(string.Format("{0};00000;{1};{2}", valuesForWriting.FirmwareImagePathFileName.Value, vf, activationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)));
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.FirmwareVersion.SetValue(valuesForWriting.FirmwareVersion.Value, valuesForWriting.FirmwareVersion.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.FirmwareVersion.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return null;
        }

        public override string Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            return Value;
        }

    }
}