using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Events
{
    public class FiorentiniAquoCurrentDiagnosticsResetMethod : FiorentiniAquoDeviceField<byte>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CURRENT_DIAGNOSTICS_RESET };

        public FiorentiniAquoCurrentDiagnosticsResetMethod(ITMDevice device)
            : base(0x27, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoCurrentDiagnosticsResetMethod), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(0);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                //NOTA: noi leggiamo solo i primi 9 bit del vettore che contiene 4 byte...
                byte[] dt = new byte[4];
                dt[0] = byte.MinValue;
                dt[1] = byte.MinValue;
                dt[2] = byte.MinValue;
                dt[3] = byte.MinValue;

                var tv = new SsmAquoTypedValue
                {
                    { Command, dt }
                };

                return tv;
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IsCurrentDiagnosticsToBeReset.SetValue(false, valuesForWriting.IsCurrentDiagnosticsToBeReset.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.IsCurrentDiagnosticsToBeReset.Invalidate(exInvalidate);
        }

        public override byte Value { get; protected set; }
    }
}
