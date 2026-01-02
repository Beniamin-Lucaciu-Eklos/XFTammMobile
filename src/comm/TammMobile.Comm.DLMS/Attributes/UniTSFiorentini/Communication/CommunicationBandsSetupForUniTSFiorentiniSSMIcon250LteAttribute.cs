using TammMobile.Comm.Dlms.Types.General.Fiorentini;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication
{
    public class CommunicationBandsSetupForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<DLMSCommunicationBandsToUseForSSMIcon250Lte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.COMMUNICATION_BANDS_SETUP_FIORENTINI_SSM_ICON250_LTE };

        public CommunicationBandsSetupForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 0, 128, 93, 39, 255, 16 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CommunicationBandsSetupForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{ new Tsm.Dlms.Type.DlmsVisibleString(Value.CatMHexString),
                                                    new Tsm.Dlms.Type.DlmsVisibleString (Value.NBIoTHexString)
                });
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.ToCommunicationBandsConfigurationFiorentiniSSMIcon250LTE());
            Value.MakeLargeHexStringCommunicationBandsConfigurationForWriting();
        }

        protected override void OnAcquireValue(object value)
        {
            Tsm.Dlms.Type.DlmsData[] dlmsData = ((object[])value) as Tsm.Dlms.Type.DlmsData[];
            SetValue(new DLMSCommunicationBandsToUseForSSMIcon250Lte((string)dlmsData[0].Value, (string)dlmsData[1].Value));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SetCommunicationBandCatMLte01.SetValue(Value.CommunicationBandCatMLte01, ValueException);
            valuesForReading.SetCommunicationBandCatMLte02.SetValue(Value.CommunicationBandCatMLte02, ValueException);
            valuesForReading.SetCommunicationBandCatMLte03.SetValue(Value.CommunicationBandCatMLte03, ValueException);
            valuesForReading.SetCommunicationBandCatMLte04.SetValue(Value.CommunicationBandCatMLte04, ValueException);
            valuesForReading.SetCommunicationBandCatMLte05.SetValue(Value.CommunicationBandCatMLte05, ValueException);
            valuesForReading.SetCommunicationBandCatMLte08.SetValue(Value.CommunicationBandCatMLte08, ValueException);
            valuesForReading.SetCommunicationBandCatMLte12.SetValue(Value.CommunicationBandCatMLte12, ValueException);
            valuesForReading.SetCommunicationBandCatMLte13.SetValue(Value.CommunicationBandCatMLte13, ValueException);
            valuesForReading.SetCommunicationBandCatMLte18.SetValue(Value.CommunicationBandCatMLte18, ValueException);
            valuesForReading.SetCommunicationBandCatMLte19.SetValue(Value.CommunicationBandCatMLte19, ValueException);
            valuesForReading.SetCommunicationBandCatMLte20.SetValue(Value.CommunicationBandCatMLte20, ValueException);
            valuesForReading.SetCommunicationBandCatMLte25.SetValue(Value.CommunicationBandCatMLte25, ValueException);
            valuesForReading.SetCommunicationBandCatMLte26.SetValue(Value.CommunicationBandCatMLte26, ValueException);
            valuesForReading.SetCommunicationBandCatMLte27.SetValue(Value.CommunicationBandCatMLte27, ValueException);
            valuesForReading.SetCommunicationBandCatMLte28.SetValue(Value.CommunicationBandCatMLte28, ValueException);
            valuesForReading.SetCommunicationBandCatMLte31.SetValue(Value.CommunicationBandCatMLte31, ValueException);
            valuesForReading.SetCommunicationBandCatMLte66.SetValue(Value.CommunicationBandCatMLte66, ValueException);
            valuesForReading.SetCommunicationBandCatMLte72.SetValue(Value.CommunicationBandCatMLte72, ValueException);
            valuesForReading.SetCommunicationBandCatMLte73.SetValue(Value.CommunicationBandCatMLte73, ValueException);
            valuesForReading.SetCommunicationBandCatMLte85.SetValue(Value.CommunicationBandCatMLte85, ValueException);

            valuesForReading.SetCommunicationBandNBIoTLte01.SetValue(Value.CommunicationBandNBIoTLte01, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte02.SetValue(Value.CommunicationBandNBIoTLte02, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte03.SetValue(Value.CommunicationBandNBIoTLte03, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte04.SetValue(Value.CommunicationBandNBIoTLte04, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte05.SetValue(Value.CommunicationBandNBIoTLte05, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte08.SetValue(Value.CommunicationBandNBIoTLte08, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte12.SetValue(Value.CommunicationBandNBIoTLte12, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte13.SetValue(Value.CommunicationBandNBIoTLte13, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte18.SetValue(Value.CommunicationBandNBIoTLte18, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte19.SetValue(Value.CommunicationBandNBIoTLte19, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte20.SetValue(Value.CommunicationBandNBIoTLte20, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte25.SetValue(Value.CommunicationBandNBIoTLte25, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte28.SetValue(Value.CommunicationBandNBIoTLte28, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte31.SetValue(Value.CommunicationBandNBIoTLte31, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte66.SetValue(Value.CommunicationBandNBIoTLte66, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte71.SetValue(Value.CommunicationBandNBIoTLte71, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte72.SetValue(Value.CommunicationBandNBIoTLte72, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte73.SetValue(Value.CommunicationBandNBIoTLte73, ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte85.SetValue(Value.CommunicationBandNBIoTLte85, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SetCommunicationBandCatMLte01.SetValue(valuesForWriting.SetCommunicationBandCatMLte01.Value, valuesForWriting.SetCommunicationBandCatMLte01.ValueException);
            valuesForReading.SetCommunicationBandCatMLte02.SetValue(valuesForWriting.SetCommunicationBandCatMLte02.Value, valuesForWriting.SetCommunicationBandCatMLte02.ValueException);
            valuesForReading.SetCommunicationBandCatMLte03.SetValue(valuesForWriting.SetCommunicationBandCatMLte03.Value, valuesForWriting.SetCommunicationBandCatMLte03.ValueException);
            valuesForReading.SetCommunicationBandCatMLte04.SetValue(valuesForWriting.SetCommunicationBandCatMLte04.Value, valuesForWriting.SetCommunicationBandCatMLte04.ValueException);
            valuesForReading.SetCommunicationBandCatMLte05.SetValue(valuesForWriting.SetCommunicationBandCatMLte05.Value, valuesForWriting.SetCommunicationBandCatMLte05.ValueException);
            valuesForReading.SetCommunicationBandCatMLte08.SetValue(valuesForWriting.SetCommunicationBandCatMLte08.Value, valuesForWriting.SetCommunicationBandCatMLte08.ValueException);
            valuesForReading.SetCommunicationBandCatMLte12.SetValue(valuesForWriting.SetCommunicationBandCatMLte12.Value, valuesForWriting.SetCommunicationBandCatMLte12.ValueException);
            valuesForReading.SetCommunicationBandCatMLte13.SetValue(valuesForWriting.SetCommunicationBandCatMLte13.Value, valuesForWriting.SetCommunicationBandCatMLte13.ValueException);
            valuesForReading.SetCommunicationBandCatMLte18.SetValue(valuesForWriting.SetCommunicationBandCatMLte18.Value, valuesForWriting.SetCommunicationBandCatMLte18.ValueException);
            valuesForReading.SetCommunicationBandCatMLte19.SetValue(valuesForWriting.SetCommunicationBandCatMLte19.Value, valuesForWriting.SetCommunicationBandCatMLte19.ValueException);
            valuesForReading.SetCommunicationBandCatMLte20.SetValue(valuesForWriting.SetCommunicationBandCatMLte20.Value, valuesForWriting.SetCommunicationBandCatMLte20.ValueException);
            valuesForReading.SetCommunicationBandCatMLte25.SetValue(valuesForWriting.SetCommunicationBandCatMLte25.Value, valuesForWriting.SetCommunicationBandCatMLte25.ValueException);
            valuesForReading.SetCommunicationBandCatMLte26.SetValue(valuesForWriting.SetCommunicationBandCatMLte26.Value, valuesForWriting.SetCommunicationBandCatMLte26.ValueException);
            valuesForReading.SetCommunicationBandCatMLte27.SetValue(valuesForWriting.SetCommunicationBandCatMLte27.Value, valuesForWriting.SetCommunicationBandCatMLte27.ValueException);
            valuesForReading.SetCommunicationBandCatMLte28.SetValue(valuesForWriting.SetCommunicationBandCatMLte28.Value, valuesForWriting.SetCommunicationBandCatMLte28.ValueException);
            valuesForReading.SetCommunicationBandCatMLte31.SetValue(valuesForWriting.SetCommunicationBandCatMLte31.Value, valuesForWriting.SetCommunicationBandCatMLte31.ValueException);
            valuesForReading.SetCommunicationBandCatMLte66.SetValue(valuesForWriting.SetCommunicationBandCatMLte66.Value, valuesForWriting.SetCommunicationBandCatMLte66.ValueException);
            valuesForReading.SetCommunicationBandCatMLte72.SetValue(valuesForWriting.SetCommunicationBandCatMLte72.Value, valuesForWriting.SetCommunicationBandCatMLte72.ValueException);
            valuesForReading.SetCommunicationBandCatMLte73.SetValue(valuesForWriting.SetCommunicationBandCatMLte73.Value, valuesForWriting.SetCommunicationBandCatMLte73.ValueException);
            valuesForReading.SetCommunicationBandCatMLte85.SetValue(valuesForWriting.SetCommunicationBandCatMLte85.Value, valuesForWriting.SetCommunicationBandCatMLte85.ValueException);

            valuesForReading.SetCommunicationBandNBIoTLte01.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte01.Value, valuesForWriting.SetCommunicationBandNBIoTLte01.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte02.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte02.Value, valuesForWriting.SetCommunicationBandNBIoTLte02.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte03.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte03.Value, valuesForWriting.SetCommunicationBandNBIoTLte03.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte04.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte04.Value, valuesForWriting.SetCommunicationBandNBIoTLte04.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte05.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte05.Value, valuesForWriting.SetCommunicationBandNBIoTLte05.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte08.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte08.Value, valuesForWriting.SetCommunicationBandNBIoTLte08.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte12.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte12.Value, valuesForWriting.SetCommunicationBandNBIoTLte12.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte13.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte13.Value, valuesForWriting.SetCommunicationBandNBIoTLte13.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte18.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte18.Value, valuesForWriting.SetCommunicationBandNBIoTLte18.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte19.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte19.Value, valuesForWriting.SetCommunicationBandNBIoTLte19.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte20.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte20.Value, valuesForWriting.SetCommunicationBandNBIoTLte20.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte25.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte25.Value, valuesForWriting.SetCommunicationBandNBIoTLte25.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte28.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte28.Value, valuesForWriting.SetCommunicationBandNBIoTLte28.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte31.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte31.Value, valuesForWriting.SetCommunicationBandNBIoTLte31.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte66.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte66.Value, valuesForWriting.SetCommunicationBandNBIoTLte66.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte71.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte71.Value, valuesForWriting.SetCommunicationBandNBIoTLte71.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte72.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte72.Value, valuesForWriting.SetCommunicationBandNBIoTLte72.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte73.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte73.Value, valuesForWriting.SetCommunicationBandNBIoTLte73.ValueException);
            valuesForReading.SetCommunicationBandNBIoTLte85.SetValue(valuesForWriting.SetCommunicationBandNBIoTLte85.Value, valuesForWriting.SetCommunicationBandNBIoTLte85.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SetCommunicationBandCatMLte01.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte02.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte03.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte04.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte05.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte08.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte12.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte13.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte18.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte19.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte20.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte25.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte26.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte27.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte28.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte31.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte66.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte72.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte73.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandCatMLte85.Invalidate(exInvalidate);

            valuesForReading.SetCommunicationBandNBIoTLte01.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte02.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte03.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte04.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte05.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte08.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte12.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte13.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte18.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte19.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte20.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte25.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte28.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte31.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte66.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte71.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte72.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte73.Invalidate(exInvalidate);
            valuesForReading.SetCommunicationBandNBIoTLte85.Invalidate(exInvalidate);
        }

        public override DLMSCommunicationBandsToUseForSSMIcon250Lte Value { get; protected set; }
    }
}
