using System.Globalization;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class RFModuleSecondaryDeviceAddressForUniTSAttribute : DLMSAttribute<DLMSRFDeviceAddress>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DISCO };

        public RFModuleSecondaryDeviceAddressForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 31, 0, 0, 255 }, 73, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(RFModuleSecondaryDeviceAddressForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return ((byte[])this.Value).ToOctetString(); } }

        protected override void OnAcquireValue(object value)
        {
            Value = new DLMSRFDeviceAddress((byte[])value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort? disco = valuesForWriting.Disco.Value.TryParseAsUshort(CultureInfo.InvariantCulture);
            SetValue(new DLMSRFDeviceAddress(disco is not null && disco.Value > 0 ? disco.Value : (ushort)0));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Disco.SetValue(this.Value.IfNotNull(x => x.UtilityCode.FormatAsDlmsDisco()), this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Disco.SetValue(valuesForWriting.Disco.Value, valuesForWriting.Disco.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Disco.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.Disco.Value;
        }

        public override DLMSRFDeviceAddress Value { get; protected set; }

        public override bool IsValid { get { return this.ValueException is null && this.Value is not null; } }
    }
}