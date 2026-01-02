using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Core.Devices
{
    public class EnigmaDeviceValues : IEnigmaDeviceValues
    {
        public EnigmaDeviceValues(IDeviceValues parent)
        {
            Initialize(parent);
        }

        private void Initialize(IDeviceValues parent)
        {
            RawReadAnagraficaDispositivo = parent.AddDeviceValue<object>(nameof(RawReadAnagraficaDispositivo));
            RawReadModemConfiguration = parent.AddDeviceValue<object>(nameof(RawReadModemConfiguration));

            Disco = parent.AddDeviceValue<EnigmaDisco>(nameof(EnigmaDisco));

            PrimaryGprsAddress = parent.AddDeviceValue<EnigmaGprsCommunication>(nameof(PrimaryGprsAddress));
            PrimaryDataClientNumber = parent.AddDeviceValue<string>(nameof(PrimaryDataClientNumber));
            SMSMainClientNumber = parent.AddDeviceValue<string>(nameof(SMSMainClientNumber));
            SMSPostcardsClientNumber = parent.AddDeviceValue<string>(nameof(SMSPostcardsClientNumber));
            SMSAlarmsClientNumber = parent.AddDeviceValue<string>(nameof(SMSAlarmsClientNumber));

            GSMNetworkCouplingStrategy = parent.AddDeviceValue<EnigmaNetworkCouplingStrategy>(nameof(GSMNetworkCouplingStrategy));

            IsResetModemPowerOnCurrentCount = parent.AddDeviceValue<bool>(nameof(IsResetModemPowerOnCurrentCount));

            TelephoneOperatorsRoamingCodes = parent.AddDeviceValue<string>(nameof(TelephoneOperatorsRoamingCodes));

            LastReadingOnChannel1 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel1));
            LastReadingOnChannel2 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel2));
            LastReadingOnChannel3 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel3));
            LastReadingOnChannel4 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel4));
            LastReadingOnChannel5 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel5));
            LastReadingOnChannel6 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel6));
            LastReadingOnChannel7 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel7));
            LastReadingOnChannel8 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel8));
            LastReadingOnChannel9 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel9));
            LastReadingOnChannel10 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel10));
            LastReadingOnChannel11 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel11));
            LastReadingOnChannel12 = parent.AddDeviceValue<float?>(nameof(LastReadingOnChannel12));

            DeviceWorkingModeValue = parent.AddDeviceValue<EnigmaDeviceWorkingModeValue>(nameof(EnigmaDeviceWorkingModeValue));
            PowerSupplyModeValue = parent.AddDeviceValue<EnigmaPowerSupplyModeValue>(nameof(EnigmaPowerSupplyModeValue));

            RefreshInterval = parent.AddDeviceValue<EnigmaRefreshInterval>(nameof(EnigmaRefreshInterval));

            Channel1Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel1Configuration));
            RawReadChannel1Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel1Configuration));
            Channel2Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel2Configuration));
            RawReadChannel2Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel2Configuration));
            Channel3Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel3Configuration));
            RawReadChannel3Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel3Configuration));
            Channel4Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel4Configuration));
            RawReadChannel4Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel4Configuration));
            Channel5Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel5Configuration));
            RawReadChannel5Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel5Configuration));
            Channel6Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel6Configuration));
            RawReadChannel6Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel6Configuration));
            Channel7Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel7Configuration));
            RawReadChannel7Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel7Configuration));
            Channel8Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel8Configuration));
            RawReadChannel8Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel8Configuration));
            Channel9Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel9Configuration));
            RawReadChannel9Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel9Configuration));
            Channel10Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel10Configuration));
            RawReadChannel10Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel10Configuration));
            Channel11Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel11Configuration));
            RawReadChannel11Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel11Configuration));
            Channel12Configuration = parent.AddDeviceValue<EnigmaChannelConfiguration>(nameof(Channel12Configuration));
            RawReadChannel12Configuration = parent.AddDeviceValue<object>(nameof(RawReadChannel12Configuration));

            PostCardReasonValue = parent.AddDeviceValue<EnigmaPostCardReasonValue>(nameof(EnigmaPostCardReasonValue));

            BatteryPercent = parent.AddDeviceValue<int?>(nameof(BatteryPercent));

            ModemStatus = parent.AddDeviceValue<EnigmaModemStatus>(nameof(ModemStatus));
            ModemConfigurationStatus = parent.AddDeviceValue<EnigmaModemConfigurationStatus>(nameof(ModemConfigurationStatus));

            AuthorityCode = parent.AddDeviceValue<string>(nameof(AuthorityCode));
            GeoPosition = parent.AddDeviceValue<GeoPosition>(nameof(GeoPosition));

            CustomerCode = parent.AddDeviceValue<string>(nameof(CustomerCode));

            EndOfMetrologicalDay = parent.AddDeviceValue<TimeSpan?>(nameof(EndOfMetrologicalDay));

            FirmwareUploadStatus = parent.AddDeviceValue<FirmwareUploadStatus>(nameof(FirmwareUploadStatus));
            FirmwareToBeUploaded = parent.AddDeviceValue<EnigmaFirmwareToBeUploaded>(nameof(FirmwareToBeUploaded));

            RawReadStatisticChannelsLog1 = parent.AddDeviceValue<object>(nameof(RawReadStatisticChannelsLog1));
            RawReadStatisticChannelsLog2 = parent.AddDeviceValue<object>(nameof(RawReadStatisticChannelsLog2));
            RawReadStatisticChannelsLog3 = parent.AddDeviceValue<object>(nameof(RawReadStatisticChannelsLog3));

            RawReadContinuousChannelsLog1 = parent.AddDeviceValue<object>(nameof(RawReadContinuousChannelsLog1));
            RawReadContinuousChannelsLog2 = parent.AddDeviceValue<object>(nameof(RawReadContinuousChannelsLog2));
            RawReadContinuousChannelsLog3 = parent.AddDeviceValue<object>(nameof(RawReadContinuousChannelsLog3));
        }

        public IDeviceValue<object> RawReadAnagraficaDispositivo { get; protected set; }
        public IDeviceValue<object> RawReadModemConfiguration { get; protected set; }

        public IDeviceValue<EnigmaDisco> Disco { get; protected set; }

        public IDeviceValue<EnigmaGprsCommunication> PrimaryGprsAddress { get; protected set; }

        public IDeviceValue<string> PrimaryDataClientNumber { get; protected set; }

        public IDeviceValue<string> SMSMainClientNumber { get; protected set; }

        public IDeviceValue<string> SMSPostcardsClientNumber { get; protected set; }

        public IDeviceValue<string> SMSAlarmsClientNumber { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel1 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel2 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel3 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel4 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel5 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel6 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel7 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel8 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel9 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel10 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel11 { get; protected set; }

        public IDeviceValue<float?> LastReadingOnChannel12 { get; protected set; }

        public IDeviceValue<EnigmaNetworkCouplingStrategy> GSMNetworkCouplingStrategy { get; protected set; }

        public IDeviceValue<bool> IsResetModemPowerOnCurrentCount { get; protected set; }

        public IDeviceValue<string> TelephoneOperatorsRoamingCodes { get; protected set; }

        public IDeviceValue<EnigmaDeviceWorkingModeValue> DeviceWorkingModeValue { get; protected set; }
        public IDeviceValue<EnigmaPowerSupplyModeValue> PowerSupplyModeValue { get; protected set; }

        public IDeviceValue<EnigmaRefreshInterval> RefreshInterval { get; protected set; }

        public IDeviceValue<EnigmaChannelConfiguration> Channel1Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel1Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel2Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel2Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel3Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel3Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel4Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel4Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel5Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel5Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel6Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel6Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel7Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel7Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel8Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel8Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel9Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel9Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel10Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel10Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel11Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel11Configuration { get; protected set; }
        public IDeviceValue<EnigmaChannelConfiguration> Channel12Configuration { get; protected set; }
        public IDeviceValue<object> RawReadChannel12Configuration { get; protected set; }

        public IDeviceValue<EnigmaPostCardReasonValue> PostCardReasonValue { get; protected set; }

        public IDeviceValue<int?> BatteryPercent { get; protected set; }

        public IDeviceValue<EnigmaModemStatus> ModemStatus { get; protected set; }
        public IDeviceValue<EnigmaModemConfigurationStatus> ModemConfigurationStatus { get; protected set; }

        public IDeviceValue<string> AuthorityCode { get; protected set; }

        public IDeviceValue<GeoPosition> GeoPosition { get; protected set; }

        public IDeviceValue<string> CustomerCode { get; protected set; }

        public IDeviceValue<TimeSpan?> EndOfMetrologicalDay { get; protected set; }

        public IDeviceValue<FirmwareUploadStatus> FirmwareUploadStatus { get; protected set; }
        public IDeviceValue<EnigmaFirmwareToBeUploaded> FirmwareToBeUploaded { get; protected set; }

        public IDeviceValue<object> RawReadStatisticChannelsLog1 { get; protected set; }
        public IDeviceValue<object> RawReadStatisticChannelsLog2 { get; protected set; }
        public IDeviceValue<object> RawReadStatisticChannelsLog3 { get; protected set; }

        public IDeviceValue<object> RawReadContinuousChannelsLog1 { get; protected set; }
        public IDeviceValue<object> RawReadContinuousChannelsLog2 { get; protected set; }
        public IDeviceValue<object> RawReadContinuousChannelsLog3 { get; protected set; }
    }
}
