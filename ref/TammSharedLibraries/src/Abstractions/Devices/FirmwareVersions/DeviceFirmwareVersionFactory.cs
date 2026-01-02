using SharedDataStore;

namespace Terranova.Tamm.Abstractions.Devices;

/// <summary>
/// Factory class for creating instances of <see cref="DeviceFirmwareVersion"/> based on device model kind and firmware versions.
/// </summary>
public static class DeviceFirmwareVersionFactory
{
    public static DeviceFirmwareVersion Create(string metrologicalVersion, string nonMetrologicalVersion, Costruttore hesProtocolCode)
    {
        string versions = $"{metrologicalVersion}{DeviceFirmwareVersion.Separator}{nonMetrologicalVersion}";
        return Create(versions, hesProtocolCode);
    }

    public static DeviceFirmwareVersion Create(string versions, Costruttore hesProtocolCode)
    {
        return hesProtocolCode switch
        {
            Costruttore.AEM_169
            or Costruttore.AEM_GSM_UNITS => new AemFirmwareVersion(versions),

            Costruttore.DRESSER_GSM_UNITS => new DresserFirmwareVersion(versions),

            Costruttore.ITRON_GALLUS => new ItronGallusFirmwareVersion(versions),

            Costruttore.METERITALIA_F4_169
            or Costruttore.METERITALIA_F4_UNITS => new MeteritaliaFirmwareVersion(versions),

            Costruttore.METERSIT_169 => new Metersit169FirmwareVersion(versions),

            Costruttore.METERSIT_GSM_LLS
            or Costruttore.METERSIT_GSM_LLST => new MetersitFirmwareVersion(versions),

            Costruttore.METERSIT_NBIOT => new MetersitNbiotFirmwareVersion(versions),

            Costruttore.FIORENTINI_AQUO_NBIOT => new FiorentiniAquoNBioTFirmwareVersion(versions),

            Costruttore.FIORENTINI_RSE_GSM
            or Costruttore.FIORENTINI_SSM_169
            or Costruttore.FIORENTINI_RSE_NBIOT
            or Costruttore.FIORENTINI_SSM_ICON_NBIOT
            or Costruttore.FIORENTINI_HME_GPRS
            or Costruttore.FIORENTINI_SSM_ICON250_LTE
            or Costruttore.FIORENTINI_SSM_NTC_NBIOT
            or Costruttore.FIORENTINI_RSV_NBIOT
            or Costruttore.FIORENTINI_SSM_169
            or Costruttore.FIORENTINI_HM_ICON_GPRS
            or Costruttore.FIORENTINI_HM_ICON_NBIOT => new SamgasFirmwareVersion(versions),

            Costruttore.SICONIA_NTC_NBIOT => new SiconiaVmNbiotFirmwareVersion(versions),

            Costruttore.URMET_GW => new UrmetFirmwareVersion(versions),

            _ => new DeviceFirmwareVersion(versions)
        };
    }
}
