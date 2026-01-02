using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.Tamm.SharedLibraries.Test.Hes.TestData;
using Xunit;

namespace Terranova.Tamm.SharedLibraries.Test.Hes;

public class DeviceEventsTests : TslTester
{
    [Fact]
    public void TestGetInfoWithModelKind()
    {
        // Arrange
        var hesProtocolCode = Costruttore.METERSIT_GSM_LLS.ToString();
        var eventCode = 1;
        var queue = MdmDeviceEventQueue.Metrological;
        MetersitFirmwareVersion FW = new MetersitFirmwareVersion("--/O401");

        // Act & Assert
        // Case: MetersitDomusNextGprsIec
        var eventInfo = DeviceEventsMapper.GetInfo(hesProtocolCode, eventCode, queue);
        var expectedEventInfo = METERSIT_DeviceEventsInfoMapper.Instance.FindInfo(eventCode, queue);
        expectedEventInfo.HesProtocolCode = hesProtocolCode;
        AssertEquivalent(eventInfo, expectedEventInfo);

        // Case: MetersitDomusNext169Iec
        eventInfo = DeviceEventsMapper.GetInfo(hesProtocolCode, eventCode, queue);
        expectedEventInfo = METERSIT_DeviceEventsInfoMapper.Instance.FindInfo(eventCode, queue);
        expectedEventInfo.HesProtocolCode = hesProtocolCode;
        AssertEquivalent(eventInfo, expectedEventInfo);

        // Case: MetersitDomusNextNBIoTIec
        eventInfo = DeviceEventsMapper.GetInfo(hesProtocolCode, eventCode, queue);
        expectedEventInfo = METERSIT_DeviceEventsInfoMapper.Instance.FindInfo(eventCode, queue);
        expectedEventInfo.HesProtocolCode = hesProtocolCode;
        AssertEquivalent(eventInfo, expectedEventInfo);

        // Case: MetersitDomusNextGprsDlms
        eventInfo = DeviceEventsMapper.GetInfo(hesProtocolCode, eventCode, queue, FW);
        expectedEventInfo = DLMS_UNITS_11_DeviceEventsInfoMapper.Instance.FindInfo(eventCode, queue);
        expectedEventInfo.HesProtocolCode = hesProtocolCode;
        AssertEquivalent(eventInfo, expectedEventInfo);

        // Case: MetersitDomusNext169Dlms
        eventInfo = DeviceEventsMapper.GetInfo(hesProtocolCode, eventCode, queue, FW);
        expectedEventInfo = DLMS_UNITS_11_DeviceEventsInfoMapper.Instance.FindInfo(eventCode, queue);
        expectedEventInfo.HesProtocolCode = hesProtocolCode;
        AssertEquivalent(eventInfo, expectedEventInfo);

        // Case: MetersitDomusNextNBIoTDlms
        Costruttore Cost = Costruttore.METERSIT_NBIOT;
        string HesProtocolCode = Cost.ToString();
        eventInfo = DeviceEventsMapper.GetInfo(HesProtocolCode, eventCode, queue);
        expectedEventInfo = DLMS_UNITS_12_DeviceEventsInfoMapper.Instance.FindInfo(eventCode, queue);
        expectedEventInfo.HesProtocolCode = HesProtocolCode;
        AssertEquivalent(eventInfo, expectedEventInfo);

        // Default case
        eventInfo = DeviceEventsMapper.GetInfo(hesProtocolCode, eventCode, queue);
        expectedEventInfo = METERSIT_DeviceEventsInfoMapper.Instance.FindInfo(eventCode, queue);
        expectedEventInfo.HesProtocolCode = hesProtocolCode;
        AssertEquivalent(eventInfo, expectedEventInfo);

        // Default case
        eventInfo = DeviceEventsMapper.GetInfo(Costruttore.ACTARIS.ToString(), eventCode, queue);
        expectedEventInfo = ACTARIS_DeviceEventsInfoMapper.Instance.FindInfo(eventCode, queue);
        expectedEventInfo.HesProtocolCode = Costruttore.ACTARIS.ToString();
        AssertEquivalent(eventInfo, expectedEventInfo);
    }

    [Fact]
    public void TestGetInfo()
    {
        Action<string, int, MdmDeviceEventQueue> validateForDefaultEvent = (hesProtocolCode, key, queue) =>
        {
            var item = DeviceEventsMapper.GetInfo(hesProtocolCode, key, queue);
            //Assert.True(item.RawCode == key);
            Assert.True(item.Value == MdmDeviceEvent.Generic);
            Assert.True(item.Queue == queue);
            Assert.True(item.Timing == MdmDeviceEventTiming.SnapshotDate);
        };

        validateForDefaultEvent("UnknownEventCode", 0, MdmDeviceEventQueue.Metrological);
        validateForDefaultEvent("UnknownHesProtocol", 0, MdmDeviceEventQueue.NonMetrological);
        validateForDefaultEvent(null, 0, MdmDeviceEventQueue.NonMetrological);

        DeviceEventInfoV1 eventInfo;

        eventInfo = DeviceEventsMapper.GetInfo(Costruttore.ACTARIS.ToString(), 0, MdmDeviceEventQueue.Metrological);

        Assert.True(eventInfo.RawCode == "0");
        Assert.True(eventInfo.RawDescription == "PERIODICAL_EOI");
        Assert.True(eventInfo.Value == MdmDeviceEvent.Generic);
        Assert.True(eventInfo.Queue == MdmDeviceEventQueue.Metrological);
        Assert.True(eventInfo.Timing == MdmDeviceEventTiming.SnapshotDate);

        eventInfo.Queue = MdmDeviceEventQueue.NonMetrological;

        AssertNotEquivalent(eventInfo, DeviceEventsMapper.GetInfo(Costruttore.ACTARIS.ToString(), 0, MdmDeviceEventQueue.Metrological));

        eventInfo = DeviceEventsMapper.GetInfo(Costruttore.ACTARIS.ToString(), 1, MdmDeviceEventQueue.NonMetrological);
        Assert.True(eventInfo.RawCode == "1");
        Assert.True(eventInfo.RawDescription == "ASYNCHRONOUS_EOI");
        Assert.True(eventInfo.Value == MdmDeviceEvent.Generic);
        Assert.True(eventInfo.Queue == MdmDeviceEventQueue.NonMetrological);
        Assert.True(eventInfo.Timing == MdmDeviceEventTiming.SnapshotDate);
    }

    [Fact]
    public void ACTARIS_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.ACTARIS.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = ACTARIS_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(ACTARIS_TestData.BuildEventInfoTestData), MemberType = typeof(ACTARIS_TestData))]
    public void ACTARIS_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.ACTARIS.ToString(), expectedEventInfo);
    }

    [Fact]
    public void AEM_GPRS_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.AEM_GSM_UNITS.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = AEM_GPRS_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(AEM_GPRS_TestData.BuildEventInfoTestData), MemberType = typeof(AEM_GPRS_TestData))]
    public void AEM_GPRS_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.AEM_GSM_UNITS.ToString(), expectedEventInfo);
    }

    [Fact]
    public void CEWE_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.CEWE.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = CEWE_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(CEWE_TestData.BuildEventInfoTestData), MemberType = typeof(CEWE_TestData))]
    public void CEWE_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.CEWE.ToString(), expectedEventInfo);
    }

    [Fact(Skip = "Mapper is actually empty")]
    public void CHINT_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.CHINT.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = CHINT_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory(Skip = "Mapper is actually empty"), MemberData(nameof(CHINT_TestData.BuildEventInfoTestData), MemberType = typeof(CHINT_TestData))]
    public void CHINT_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.CHINT.ToString(), expectedEventInfo);
    }

    [Fact]
    public void CTRV8_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.DeD_IMPFC.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = CTRV8_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(CTRV8_TestData.BuildEventInfoTestData), MemberType = typeof(CTRV8_TestData))]
    public void CTRV8_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.DeD_IMPFC.ToString(), expectedEventInfo);
    }





    [Fact]
    public void APK_CTRV8_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.MADDALENA_APK_NBIOT.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = APK_CTRV8_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }


    [Theory, MemberData(nameof(APK_CTRV8_TestData.BuildEventInfoTestData), MemberType = typeof(APK_CTRV8_TestData))]
    public void APK_CTRV8_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.MADDALENA_APK_NBIOT.ToString(), expectedEventInfo);
    }

    [Fact]
    public void CTRV8_CUSTOM_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.CPL_ECOR.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = CTRV8_CUSTOM_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(CTRV8_CUSTOM_TestData.BuildEventInfoTestData), MemberType = typeof(CTRV8_CUSTOM_TestData))]
    public void CTRV8_CUSTOM_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.CPL_ECOR.ToString(), expectedEventInfo);
    }

    [Fact]
    public void CPL_CTRV8_ECOR4_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetCtrMapperByCia("ECOR4");

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = CPL_CTRV8_ECOR4_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(CPL_CTRV8_ECOR4_TestData.BuildEventInfoTestData), MemberType = typeof(CPL_CTRV8_ECOR4_TestData))]
    public void CPL_CTRV8_ECOR4_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfoByCia("ECOR4", expectedEventInfo);
    }


    [Fact]
    public void ELSTER_CTRV8_EK155_MX3000_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetCtrMapperByCia("2yA");

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = ELSTER_CTRV8_EK155_MX3000_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);



        mapper = DeviceEventsMapper.GetCtrMapperByCia("MX-3K");

        allEventsCount = mapper.GetAllEvents().Count;

        expectedEventsCount = ELSTER_CTRV8_EK155_MX3000_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);

    }

    [Theory, MemberData(nameof(ELSTER_CTRV8_EK155_MX3000_TestData.BuildEventInfoTestData), MemberType = typeof(ELSTER_CTRV8_EK155_MX3000_TestData))]
    public void ELSTER_CTRV8_EK155_MX3000_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfoByCia("2yA", expectedEventInfo);  //EK155
        ValidateEventInfoByCia("MX-3K", expectedEventInfo);  //MX3000
    }

    [Fact]
    public void ELSTER_EK280_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.ELSTER_EK280.ToString()]();

        var EventsCountMetr = mapper.GetAllEvents(MdmDeviceEventQueue.Metrological).Count;
        var EventsCountNonMetr = mapper.GetAllEvents(MdmDeviceEventQueue.NonMetrological).Count;
        var AllEventsCount = EventsCountMetr + EventsCountNonMetr;

        var expectedEventsCount = ELSTER_EK280_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, AllEventsCount);
        Assert.Equal(24, EventsCountMetr);
        Assert.Equal(41, EventsCountNonMetr);
    }

    [Theory, MemberData(nameof(ELSTER_EK280_TestData.BuildEventInfoTestData), MemberType = typeof(ELSTER_EK280_TestData))]
    public void ELSTER_EK280_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.ELSTER_EK280.ToString(), expectedEventInfo, (MdmDeviceEventQueue)expectedEventInfo.Queue);
    }

    [Fact]
    public void IGS_CTRV8_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.IGS.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = IGS_CTRV8_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(IGS_CTRV8_TestData.BuildEventInfoTestData), MemberType = typeof(IGS_CTRV8_TestData))]
    public void IGS_CTRV8_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.IGS.ToString(), expectedEventInfo);
    }

    [Fact]
    public void PF_CTRV8_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.FIORENTINI_HM.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = PF_CTRV8_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(PF_CTRV8_TestData.BuildEventInfoTestData), MemberType = typeof(PF_CTRV8_TestData))]
    public void PF_CTRV8_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.FIORENTINI_HM.ToString(), expectedEventInfo);
    }

    [Fact]
    public void TECNOSYSTEM_CTRV8_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.TECNOSYSTEM_PITAGORA.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = TECNOSYSTEM_CTRV8_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(TECNOSYSTEM_CTRV8_TestData.BuildEventInfoTestData), MemberType = typeof(TECNOSYSTEM_CTRV8_TestData))]
    public void TECNOSYSTEM_CTRV8_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.TECNOSYSTEM_PITAGORA.ToString(), expectedEventInfo);
    }

    [Fact]
    public void PF_CTRV2_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.FIORENTINI_EXPLORER.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = PF_CTRV2_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(PF_CTRV2_TestData.BuildEventInfoTestData), MemberType = typeof(PF_CTRV2_TestData))]
    public void PF_CTRV2_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.FIORENTINI_EXPLORER.ToString(), expectedEventInfo);
    }

    [Fact]
    public void DPEE_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.DPEE.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = DPEE_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(DPEE_TestData.BuildEventInfoTestData), MemberType = typeof(DPEE_TestData))]
    public void DPEE_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.DPEE.ToString(), expectedEventInfo);
    }

    [Fact]
    public void DRESSER_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.DRESSER_GSM_UNITS.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = DRESSER_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(DRESSER_TestData.BuildEventInfoTestData), MemberType = typeof(DRESSER_TestData))]
    public void DRESSER_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.DRESSER_GSM_UNITS.ToString(), expectedEventInfo);
    }

    [Fact]
    public void DIGICOM_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.DIGICOM_GW.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = DIGICOM_DLMS_UNITS_11_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(ITRON_ISMP_TestData.BuildEventInfoTestData), MemberType = typeof(ITRON_ISMP_TestData))]
    public void ITRON_ISMP_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.ITRON_ISMP.ToString(), expectedEventInfo, (MdmDeviceEventQueue)expectedEventInfo.Queue);
    }

    [Fact]
    public void ITRON_ISMP_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.ITRON_ISMP.ToString()]();

        var NonMetrCount = mapper.GetAllEvents(MdmDeviceEventQueue.NonMetrological).Count;
        var MetrCount = mapper.GetAllEvents(MdmDeviceEventQueue.Metrological).Count;
        var allEventsCount = NonMetrCount + MetrCount;

        var expectedEventsCount = ITRON_ISMP_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(ITRON_GALLUS_CIG_TestData.BuildEventInfoTestData), MemberType = typeof(ITRON_GALLUS_CIG_TestData))]
    public void ITRON_GALLUS_CIG_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        DeviceFirmwareVersion FirmwareVersion = new DeviceFirmwareVersion("2.17/0204");
        ValidateEventInfo(Costruttore.ITRON_GALLUS.ToString(), expectedEventInfo, FirmwareVersion, (MdmDeviceEventQueue)expectedEventInfo.Queue);
    }

    [Fact]
    public void ITRON_GALLUS_CIG_EventsCount()
    {
        DeviceFirmwareVersion DeviceFirmwareVersion = new DeviceFirmwareVersion("2.17/0204");
        var mapper = DeviceEventsMapper.GetEventsInfoMapper(Costruttore.ITRON_GALLUS.ToString(), DeviceFirmwareVersion);

        var MetrEventsCount = mapper.GetAllEvents(MdmDeviceEventQueue.Metrological).Count;
        var NonMetrEventsCount = mapper.GetAllEvents(MdmDeviceEventQueue.NonMetrological).Count;
        var CommEventsCount = mapper.GetAllEvents(MdmDeviceEventQueue.Communication).Count;
        var allEventsCount = MetrEventsCount + NonMetrEventsCount + CommEventsCount;

        var expectedEventsCount = ITRON_GALLUS_CIG_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(ITRON_GALLUS_TestData.BuildEventInfoTestData), MemberType = typeof(ITRON_GALLUS_TestData))]
    public void ITRON_GALLUS_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        DeviceFirmwareVersion FirmwareVersion = new DeviceFirmwareVersion("2.4/0204");
        ValidateEventInfo(Costruttore.ITRON_GALLUS.ToString(), expectedEventInfo, FirmwareVersion);
    }

    [Fact]
    public void ITRON_GALLUS_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.ITRON_GALLUS.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = ITRON_GALLUS_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(DIGICOM_DLMS_UNITS_11_TestData.BuildEventInfoTestData), MemberType = typeof(DIGICOM_DLMS_UNITS_11_TestData))]
    public void DIGICOM_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.DIGICOM_GW.ToString(), expectedEventInfo);
    }

    [Fact]
    public void EDMI_NBIOT_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.EDMI_NBIOT.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = EDMI_NBIOT_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(EDMI_NBIOT_TestData.BuildEventInfoTestData), MemberType = typeof(EDMI_NBIOT_TestData))]
    public void EDMI_NBIOT_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.EDMI_NBIOT.ToString(), expectedEventInfo);
    }

    [Fact]
    public void EDMI_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.EDMI_PP4.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = EDMI_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(EDMI_TestData.BuildEventInfoTestData), MemberType = typeof(EDMI_TestData))]
    public void EDMI_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.EDMI_PP4.ToString(), expectedEventInfo);
    }

    [Fact]
    public void ELSTER_A1700_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.ELSTER_A1700.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = ELSTER_A1700_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(ELSTER_A1700_TestData.BuildEventInfoTestData), MemberType = typeof(ELSTER_A1700_TestData))]
    public void ELSTER_A1700_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.ELSTER_A1700.ToString(), expectedEventInfo);
    }

    [Fact]
    public void ELSTER_THEMIS_UNO_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.ELSTER_THEMISUNO.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = ELSTER_THEMIS_UNO_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(ELSTER_THEMIS_UNO_TestData.BuildEventInfoTestData), MemberType = typeof(ELSTER_THEMIS_UNO_TestData))]
    public void ELSTER_THEMIS_UNO_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.ELSTER_THEMISUNO.ToString(), expectedEventInfo);
    }

    [Fact]
    public void EMH_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.EMH.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = EMH_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(EMH_TestData.BuildEventInfoTestData), MemberType = typeof(EMH_TestData))]
    public void EMH_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.EMH.ToString(), expectedEventInfo);
    }

    [Fact]
    public void FIORENTINI_RSE_GSM_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.FIORENTINI_RSE_GSM.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = FIORENTINI_DLMS_UNITS_11_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(FIORENTINI_DLMS_UNITS_12_TestData.BuildEventInfoTestData), MemberType = typeof(FIORENTINI_DLMS_UNITS_12_TestData))]
    public void FIORENTINI_RSE_GSM_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        DeviceFirmwareVersion firmwareVersion = new DeviceFirmwareVersion("0800/0800");
        ValidateEventInfo(Costruttore.FIORENTINI_RSE_GSM.ToString(), expectedEventInfo, firmwareVersion);
    }

    [Theory, MemberData(nameof(FIORENTINI_DLMS_UNITS_11_TestData.BuildEventInfoTestData), MemberType = typeof(FIORENTINI_DLMS_UNITS_11_TestData))]
    public void FIORENTINI_RSE_GSM_EventInfo_OldFirmwareVersion(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        DeviceFirmwareVersion firmwareVersion = new DeviceFirmwareVersion("0000/0000");
        ValidateEventInfo(Costruttore.FIORENTINI_RSE_GSM.ToString(), expectedEventInfo, firmwareVersion);
    }

    [Fact]
    public void FIORENTINI_SSM_NTC_NBIOT_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.FIORENTINI_SSM_NTC_NBIOT.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = FIORENTINI_DLMS_UNITS_12_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(FIORENTINI_DLMS_UNITS_12_TestData.BuildEventInfoTestData), MemberType = typeof(FIORENTINI_DLMS_UNITS_12_TestData))]
    public void FIORENTINI_SSM_NTC_NBIOT_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.FIORENTINI_SSM_NTC_NBIOT.ToString(), expectedEventInfo);
    }

    [Fact]
    public void FIORENTINI_HM_ICON_NBIOT_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.FIORENTINI_HM_ICON_NBIOT.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = FIORENTINI_DLMS_UNITS_13_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(FIORENTINI_DLMS_UNITS_13_TestData.BuildEventInfoTestData), MemberType = typeof(FIORENTINI_DLMS_UNITS_13_TestData))]
    public void FIORENTINI_HM_ICON_NBIOT_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.FIORENTINI_HM_ICON_NBIOT.ToString(), expectedEventInfo);
    }

    [Fact]
    public void FIORENTINI_SSM_ICON250_LTE_Metrological_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.FIORENTINI_SSM_ICON250_LTE.ToString()]();

        var allEventsCount = mapper.GetAllEvents(MdmDeviceEventQueue.Metrological).Count;

        var expectedEventsCount = FIORENTINI_SSM_ICON250_LTE_TestData.BuildGetInfoMetrologicalTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(FIORENTINI_SSM_ICON250_LTE_TestData.BuildGetInfoMetrologicalTestData), MemberType = typeof(FIORENTINI_SSM_ICON250_LTE_TestData))]
    public void FIORENTINI_SSM_ICON250_LTE_MetrologicalEventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.FIORENTINI_SSM_ICON250_LTE.ToString(), expectedEventInfo, MdmDeviceEventQueue.Metrological);
    }

    [Fact]
    public void FIORENTINI_SSM_ICON250_LTE_NonMetrological_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.FIORENTINI_SSM_ICON250_LTE.ToString()]();

        var allEventsCount = mapper.GetAllEvents(MdmDeviceEventQueue.NonMetrological).Count;

        var expectedEventsCount = FIORENTINI_SSM_ICON250_LTE_TestData.BuildGetInfoNonMetrologicalTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(FIORENTINI_SSM_ICON250_LTE_TestData.BuildGetInfoNonMetrologicalTestData), MemberType = typeof(FIORENTINI_SSM_ICON250_LTE_TestData))]
    public void FIORENTINI_SSM_ICON250_LTE_NonMetrologicalEventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.FIORENTINI_SSM_ICON250_LTE.ToString(), expectedEventInfo, MdmDeviceEventQueue.NonMetrological);
    }

    [Fact]
    public void FIORENTINI_SSM_ICON250_LTE_Alarms_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.FIORENTINI_SSM_ICON250_LTE.ToString()]();

        var allEventsCount = mapper.GetAllEvents(MdmDeviceEventQueue.Alarm).Count;

        var expectedEventsCount = FIORENTINI_SSM_ICON250_LTE_TestData.BuildGetInfoAlarmsTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(FIORENTINI_SSM_ICON250_LTE_TestData.BuildGetInfoAlarmsTestData), MemberType = typeof(FIORENTINI_SSM_ICON250_LTE_TestData))]
    public void FIORENTINI_SSM_ICON250_LTE_AlarmsEventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.FIORENTINI_SSM_ICON250_LTE.ToString(), expectedEventInfo, MdmDeviceEventQueue.Alarm);
    }

    [Fact(Skip = "Mapper is actually empty")]
    public void FIORENTINI_SSM_ICON250_LTE_Earthquake_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.FIORENTINI_SSM_ICON250_LTE.ToString()]();

        var allEventsCount = mapper.GetAllEvents(MdmDeviceEventQueue.Earthquake).Count;

        var expectedEventsCount = FIORENTINI_SSM_ICON250_LTE_TestData.BuildGetInfoEarthquakeTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory(Skip = "Mapper is actually empty"), MemberData(nameof(FIORENTINI_SSM_ICON250_LTE_TestData.BuildGetInfoEarthquakeTestData), MemberType = typeof(FIORENTINI_SSM_ICON250_LTE_TestData))]
    public void FIORENTINI_SSM_ICON250_LTE_EarthquakeEventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.FIORENTINI_SSM_ICON250_LTE.ToString(), expectedEventInfo, MdmDeviceEventQueue.Earthquake);
    }

    [Fact(Skip = "Mapper is actually empty")]
    public void ISKRA_DLMS_HDLC_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.ISKRA_DLMS_HDLC.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = ISKRA_DLMS_HDLC_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory(Skip = "Mapper is actually empty"), MemberData(nameof(ISKRA_DLMS_HDLC_TestData.BuildEventInfoTestData), MemberType = typeof(ISKRA_DLMS_HDLC_TestData))]
    public void ISKRA_DLMS_HDLC_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.ISKRA_DLMS.ToString(), expectedEventInfo);
    }

    [Fact]
    public void ISKRA_DLMS_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.ISKRA_DLMS.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = ISKRA_DLMS_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(ISKRA_DLMS_TestData.BuildEventInfoTestData), MemberType = typeof(ISKRA_DLMS_TestData))]
    public void ISKRA_DLMS_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.ISKRA_DLMS.ToString(), expectedEventInfo);
    }

    [Fact]
    public void ISKRA_IEC62056_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.ISKRA_IEC62056.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = ISKRA_IEC62056_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(ISKRA_IEC62056_TestData.BuildEventInfoTestData), MemberType = typeof(ISKRA_IEC62056_TestData))]
    public void ISKRA_IEC62056_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.ISKRA_IEC62056.ToString(), expectedEventInfo);
    }

    [Fact]
    public void LANDISGYR_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.LANDISGYR.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = LANDISGYR_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(LANDISGYR_TestData.BuildEventInfoTestData), MemberType = typeof(LANDISGYR_TestData))]
    public void LANDISGYR_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.LANDISGYR.ToString(), expectedEventInfo);
    }

    [Fact]
    public void LEVERTECH_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.LEVERTECH.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = LEVERTECH_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(LEVERTECH_TestData.BuildEventInfoTestData), MemberType = typeof(LEVERTECH_TestData))]
    public void LEVERTECH_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.LEVERTECH.ToString(), expectedEventInfo);
    }

    [Fact]
    public void PAFAL_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.PAFAL.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = PAFAL_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(PAFAL_TestData.BuildEventInfoTestData), MemberType = typeof(PAFAL_TestData))]
    public void PAFAL_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.PAFAL.ToString(), expectedEventInfo);
    }

    [Fact]
    public void SIEMENS_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.SIEMENS.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;

        var expectedEventsCount = SIEMENS_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(SIEMENS_TestData.BuildEventInfoTestData), MemberType = typeof(SIEMENS_TestData))]
    public void SIEMENS_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.SIEMENS.ToString(), expectedEventInfo);
    }


    [Fact]
    public void ELSTER_THEMIPLUS_EventsCount()
    {
        var mapper = DeviceEventsMapper.GetAllMappers()[Costruttore.ELSTER_THEMISPLUS.ToString()]();

        var allEventsCount = mapper.GetAllEvents().Count;
        allEventsCount += mapper.GetAllEvents(MdmDeviceEventQueue.NonMetrological).Count;
        allEventsCount += mapper.GetAllEvents(MdmDeviceEventQueue.Alarm).Count;

        var expectedEventsCount = ELSTER_THEMIPLUS_TestData.BuildEventInfoTestData().Count();

        Assert.Equal(expectedEventsCount, allEventsCount);
    }

    [Theory, MemberData(nameof(ELSTER_THEMIPLUS_TestData.BuildEventInfoTestData), MemberType = typeof(ELSTER_THEMIPLUS_TestData))]
    public void ELSTER_THEMIPLUS_EventInfo(DeviceEventInfoV1ForTest expectedEventInfo)
    {
        ValidateEventInfo(Costruttore.ELSTER_THEMISPLUS.ToString(), expectedEventInfo, expectedEventInfo.Queue.Value);
    }

    private static void ValidateEventInfo(string protocolCode, DeviceEventInfoV1ForTest expectedEventInfo, MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological)
    {
        DeviceEventInfoV1 eventInfo = DeviceEventsMapper.GetInfo(protocolCode, expectedEventInfo.Code, queue);

        string messagePrefix = $"Fail with protocol code {protocolCode} and Code {expectedEventInfo.Code}: ";

        Assert.True(eventInfo.HesProtocolCode == protocolCode, $"{messagePrefix}value {protocolCode} - expected {expectedEventInfo.HesProtocolCode}");
        Assert.True(eventInfo.Value == expectedEventInfo.Value, $"{messagePrefix}value {(uint)eventInfo.Value} - expected {expectedEventInfo.Value}");
        Assert.True(eventInfo.Timing == expectedEventInfo.Timing, $"{messagePrefix}timing {eventInfo.Timing} - expected {expectedEventInfo.Timing}");
        Assert.True(eventInfo.RawCode == expectedEventInfo.RawCode, $"{messagePrefix}raw code {eventInfo.RawCode} - expected {expectedEventInfo.RawCode}");
        Assert.True(eventInfo.RawDescription == expectedEventInfo.RawDescription, $"{messagePrefix}raw description {eventInfo.RawDescription} - expected {expectedEventInfo.RawDescription}");
    }

    private static void ValidateEventInfo(string protocolCode, DeviceEventInfoV1ForTest expectedEventInfo, DeviceFirmwareVersion firmwareVersion, MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological)
    {
        DeviceEventInfoV1 eventInfo = DeviceEventsMapper.GetInfo(protocolCode, expectedEventInfo.Code, queue, firmwareVersion);

        string messagePrefix = $"Fail with protocol code {protocolCode} and Code {expectedEventInfo.Code}: ";

        Assert.True(eventInfo.HesProtocolCode == protocolCode, $"{messagePrefix}value {protocolCode} - expected {expectedEventInfo.HesProtocolCode}");
        Assert.True(eventInfo.Value == expectedEventInfo.Value, $"{messagePrefix}value {eventInfo.Value} - expected {expectedEventInfo.Value}");
        Assert.True(eventInfo.Timing == expectedEventInfo.Timing, $"{messagePrefix}timing {eventInfo.Timing} - expected {expectedEventInfo.Timing}");
        Assert.True(eventInfo.RawCode == expectedEventInfo.RawCode, $"{messagePrefix}raw code {eventInfo.RawCode} - expected {expectedEventInfo.RawCode}");
        Assert.True(eventInfo.RawDescription == expectedEventInfo.RawDescription, $"{messagePrefix}raw description {eventInfo.RawDescription} - expected {expectedEventInfo.RawDescription}");
    }

    private static void ValidateEventInfoByCia(string cia, DeviceEventInfoV1ForTest expectedEventInfo, MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological)
    {
        DeviceEventInfoV1 eventInfo = DeviceEventsMapper.GetCtrMapperByCia(cia).FindInfo(expectedEventInfo.Code, queue);

        string messagePrefix = $"Fail with protocol cia {cia} and Code {expectedEventInfo.Code}: ";

        Assert.True(eventInfo.Value == expectedEventInfo.Value, $"{messagePrefix}value {(uint)eventInfo.Value} - expected {expectedEventInfo.Value}");
        Assert.True(eventInfo.Timing == expectedEventInfo.Timing, $"{messagePrefix}timing {eventInfo.Timing} - expected {expectedEventInfo.Timing}");
        Assert.True(eventInfo.RawCode == expectedEventInfo.RawCode, $"{messagePrefix}raw code {eventInfo.RawCode} - expected {expectedEventInfo.RawCode}");
        Assert.True(eventInfo.RawDescription == expectedEventInfo.RawDescription, $"{messagePrefix}raw description {eventInfo.RawDescription} - expected {expectedEventInfo.RawDescription}");
    }
}