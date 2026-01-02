using TammMobile.Contracts.Devices.Enigma;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public interface IEnigmaDeviceValues
    {
        IDeviceValue<object> RawReadAnagraficaDispositivo { get; }
        IDeviceValue<object> RawReadModemConfiguration { get; }

        IDeviceValue<EnigmaDisco> Disco { get; }

        IDeviceValue<EnigmaGprsCommunication> PrimaryGprsAddress { get; }

        IDeviceValue<string> PrimaryDataClientNumber { get; }

        IDeviceValue<string> SMSMainClientNumber { get; }

        IDeviceValue<string> SMSPostcardsClientNumber { get; }

        IDeviceValue<string> SMSAlarmsClientNumber { get; }

        IDeviceValue<float?> LastReadingOnChannel1 { get; }
        IDeviceValue<float?> LastReadingOnChannel2 { get; }
        IDeviceValue<float?> LastReadingOnChannel3 { get; }
        IDeviceValue<float?> LastReadingOnChannel4 { get; }
        IDeviceValue<float?> LastReadingOnChannel5 { get; }
        IDeviceValue<float?> LastReadingOnChannel6 { get; }
        IDeviceValue<float?> LastReadingOnChannel7 { get; }
        IDeviceValue<float?> LastReadingOnChannel8 { get; }
        IDeviceValue<float?> LastReadingOnChannel9 { get; }
        IDeviceValue<float?> LastReadingOnChannel10 { get; }
        IDeviceValue<float?> LastReadingOnChannel11 { get; }
        IDeviceValue<float?> LastReadingOnChannel12 { get; }

        IDeviceValue<EnigmaNetworkCouplingStrategy> GSMNetworkCouplingStrategy { get; }
        IDeviceValue<bool> IsResetModemPowerOnCurrentCount { get; }
        IDeviceValue<string> TelephoneOperatorsRoamingCodes { get; }

        IDeviceValue<EnigmaDeviceWorkingModeValues> DeviceWorkingModeValue { get; }
        IDeviceValue<EnigmaPowerSupplyModeValues> PowerSupplyModeValue { get; }

        IDeviceValue<EnigmaRefreshIntervals> RefreshInterval { get; }

        IDeviceValue<EnigmaChannelConfiguration> Channel1Configuration { get; }
        IDeviceValue<object> RawReadChannel1Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel2Configuration { get; }
        IDeviceValue<object> RawReadChannel2Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel3Configuration { get; }
        IDeviceValue<object> RawReadChannel3Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel4Configuration { get; }
        IDeviceValue<object> RawReadChannel4Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel5Configuration { get; }
        IDeviceValue<object> RawReadChannel5Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel6Configuration { get; }
        IDeviceValue<object> RawReadChannel6Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel7Configuration { get; }
        IDeviceValue<object> RawReadChannel7Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel8Configuration { get; }
        IDeviceValue<object> RawReadChannel8Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel9Configuration { get; }
        IDeviceValue<object> RawReadChannel9Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel10Configuration { get; }
        IDeviceValue<object> RawReadChannel10Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel11Configuration { get; }
        IDeviceValue<object> RawReadChannel11Configuration { get; }
        IDeviceValue<EnigmaChannelConfiguration> Channel12Configuration { get; }
        IDeviceValue<object> RawReadChannel12Configuration { get; }

        IDeviceValue<EnigmaPostCardReasonValues> PostCardReasonValue { get; }

        IDeviceValue<int?> BatteryPercent { get; }

        IDeviceValue<EnigmaModemStatus> ModemStatus { get; }
        IDeviceValue<EnigmaModemConfigurationStatus> ModemConfigurationStatus { get; }

        IDeviceValue<string> AuthorityCode { get; }

        IDeviceValue<GeoPosition> GeoPosition { get; }

        IDeviceValue<string> CustomerCode { get; }

        IDeviceValue<TimeSpan?> EndOfMetrologicalDay { get; }

        IDeviceValue<FirmwareUploadStatus> FirmwareUploadStatus { get; }
        IDeviceValue<EnigmaFirmwareToBeUploaded> FirmwareToBeUploaded { get; }
        
        IDeviceValue<object> RawReadStatisticChannelsLog1 { get; }
        IDeviceValue<object> RawReadStatisticChannelsLog2 { get; }
        IDeviceValue<object> RawReadStatisticChannelsLog3 { get; }

        IDeviceValue<object> RawReadContinuousChannelsLog1 { get; }
        IDeviceValue<object> RawReadContinuousChannelsLog2 { get; }
        IDeviceValue<object> RawReadContinuousChannelsLog3 { get; }
    }
}
