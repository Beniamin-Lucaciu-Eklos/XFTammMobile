using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Gas;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public static class DeviceEventsMapper
    {
        public const int GenericEventRetiAmmEgid = 0;

        public delegate DeviceEventsInfoMapper MapperFactory(DeviceFirmwareVersion firmwareVersion = null);

        private static readonly Dictionary<string, MapperFactory> _mappers = new Dictionary<string, MapperFactory>
        {
            //ELETTRICI
            { $"{Costruttore.ACTARIS}", _ => ACTARIS_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.CEWE}", _ => CEWE_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ELSTER_A1700}", _ => ELSTER_A1700_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.EMH}", _ => EMH_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.EMH_DLMS}", _ => EMH_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.EMH_MODE_E_DLMS}", _ => EMH_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.DPEE}", _ => DPEE_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.SIEMENS}", _ => SIEMENS_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.PAFAL}", _ => PAFAL_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ISKRA_DLMS}", _ => ISKRA_DLMS_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ISKRA_IEC62056}", _ => ISKRA_IEC62056_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ISKRA_DLMS_HDLC}", _ => ISKRA_DLMS_HDLC_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.LANDISGYR}", _ => LANDISGYR_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.LANDISGYR_IEC62056}", _ => LANDISGYR_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.CHINT}", _ => CHINT_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.LEVERTECH}", _ => LEVERTECH_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.DRESSER_GSM_UNITS}", _ => DRESSER_DeviceEventsInfoMapper.Instance },

            //EDMI
            { $"{Costruttore.EDMI_NBIOT}", _ => EDMI_NBIOT_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.EDMI_169}", _ => EDMI_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.EDMI_PP4}", _ => EDMI_DeviceEventsInfoMapper.Instance },

            //AEM
            { $"{Costruttore.AEM_GSM}", _ => AEM_GPRS_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.AEM_GSM_UNITS}", _ => AEM_GPRS_DeviceEventsInfoMapper.Instance },

            //CTR
            //CTR Elenco costruttori CTR con Ctrv8ElsterDataManager
            { $"{Costruttore.ELSTER_MTU155}", _ => CTRV8_CUSTOM_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.DeD_IMPFC}", _ => CTRV8_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.DED_IMPFR}", _ => CTRV8_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.FIMIGAS_UNIGAS300}", _ => CTRV8_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.FLONIDAN_UNIFLO}", _ => CTRV8_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.METRIX_MX3000}", _ => CTRV8_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ELGAS_PICOELCOR}", _ => CTRV8_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.WATERTECH_WTGS}", _ => CTRV8_DeviceEventsInfoMapper.Instance },

            //CTR Elenco costruttori con CtrV8CplDataManager
            { $"{Costruttore.METERITALIA_F4_CTR}", _ => CTRV8_CUSTOM_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.CPL_EG}", _ => CTRV8_CUSTOM_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.CPL_ECOR}", _ => CTRV8_CUSTOM_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.SICONIA_EG}", _ => CTRV8_CUSTOM_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.SACOFGAS}", _ => CTRV8_CUSTOM_DeviceEventsInfoMapper.Instance },

            //CTR Elenco costruttori con CtrV8ApkDataManager
            { $"{Costruttore.MADDALENA_APK_NBIOT}", _ => APK_CTRV8_DeviceEventsInfoMapper.Instance },

            //CTR Elenco costruttori con CtrV8DresserDataManager
            { $"{Costruttore.DRESSER_GSM_CTR}", _ => CTRV8_DeviceEventsInfoMapper.Instance },

            //CTR Elenco costruttori con CtrV8EgiconDataManager 
            { $"{Costruttore.AIMAG}", _ => CTRV8_CUSTOM_DeviceEventsInfoMapper.Instance },

            //CTR Elenco costruttori con CtrV8IgsDataManager ed i suoi derivati CtrV8PfModslimsgDataManager e CtrV8PfModusDataManager
            { $"{Costruttore.IGS}", _ => IGS_CTRV8_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.FAST}", _ => IGS_CTRV8_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.FIORENTINI_MODUS}", _ => IGS_CTRV8_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.FIORENTINI_MODUS_SG}", _ => IGS_CTRV8_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.FIORENTINI_MODUSSLIM_SG}", _ => IGS_CTRV8_DeviceEventsInfoMapper.Instance },

            //CTR Elenco costruttori con CtrV8PfDataManager 
            { $"{Costruttore.FIORENTINI_HM}", _ => PF_CTRV8_DeviceEventsInfoMapper.Instance },

            //CTR Elenco costruttori gestiti dal CtrV8TecnosystemDataManager
            { $"{Costruttore.TECNOSYSTEM_PITAGORA}", _ => TECNOSYSTEM_CTRV8_DeviceEventsInfoMapper.Instance },

            //CTR Elenco costruttori gestiti dal CtrV8ZennerDataManager
            { $"{Costruttore.ZENNER}", _ => CTRV8_DeviceEventsInfoMapper.Instance },

            //CTR Elenco costruttori gestiti dal CtrV2PfDataManager
            { $"{Costruttore.FIORENTINI_EXPLORER}", _ => PF_CTRV2_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.TECNOSYSTEM_ECOCUBO}", _ => PF_CTRV2_DeviceEventsInfoMapper.Instance },

            //CTR Elenco costruttori gestiti dal CtrV3CplDataManager
            { $"{Costruttore.SENECA}", _ => CTR_DeviceEventsInfoMapper.Instance },

            //ELSTER
            { $"{Costruttore.ELSTER_THEMISUNO}", _ => ELSTER_THEMIS_UNO_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ELSTER_THEMISPLUS}", _ => ELSTER_THEMISPLUS_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ELSTER_EK280}", _ => ELSTER_EK280_DeviceEventsInfoMapper.Instance },

            //FIORENTINI 
            { $"{Costruttore.FIORENTINI_SSM_ICON250_LTE}", _ => FIORENTINI_SSM_ICON250_LTE_DeviceEventsInfoMapper.Instance },

            //ITRON
            { $"{Costruttore.ITRON_CORUS}", _ => ITRON_CORUS_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ITRON_ECORA}", _ => ITRON_CORUS_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ITRON_SMARTCOMPACT}", _ => ITRON_CORUS_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ITRON_GALLUS}", firmwareVersion => GetItronGallusMapper($"{Costruttore.ITRON_GALLUS}", firmwareVersion) },
            { $"{Costruttore.ITRON_ISMP}", _ => ITRON_ISMP_DeviceEventsInfoMapper.Instance },

            //METERSIT
            { $"{Costruttore.METERSIT_GSM_LLS}", firmwareVersion => GetMetersitMapper($"{Costruttore.METERSIT_GSM_LLS}", firmwareVersion) },
            { $"{Costruttore.METERSIT_GSM_LLST}", firmwareVersion => GetMetersitMapper($"{Costruttore.METERSIT_GSM_LLST}", firmwareVersion) },
            { $"{Costruttore.METERSIT_GSM_HLS}", firmwareVersion => GetMetersitMapper($"{Costruttore.METERSIT_GSM_HLS}", firmwareVersion) },
            { $"{Costruttore.METERSIT_169}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.METERSIT_NBIOT}",_ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },

            //FIORENTINI (condizionati da versione firmware)
            { $"{Costruttore.FIORENTINI_AQUO_NBIOT}", firmwareVersion => GetFiorentiniMapper($"{Costruttore.FIORENTINI_AQUO_NBIOT}", firmwareVersion) },
            { $"{Costruttore.FIORENTINI_HME_GPRS}", firmwareVersion => GetFiorentiniMapper($"{Costruttore.FIORENTINI_HME_GPRS}", firmwareVersion) },
            { $"{Costruttore.FIORENTINI_RSE_169}", firmwareVersion => GetFiorentiniMapper($"{Costruttore.FIORENTINI_RSE_169}", firmwareVersion) },
            { $"{Costruttore.FIORENTINI_SSM_169}", firmwareVersion => GetFiorentiniMapper($"{Costruttore.FIORENTINI_SSM_169}", firmwareVersion) },
            { $"{Costruttore.FIORENTINI_RSE_GSM}", firmwareVersion => GetFiorentiniMapper($"{Costruttore.FIORENTINI_RSE_GSM}", firmwareVersion) },
            { $"{Costruttore.FIORENTINI_SSM_ICON_NBIOT}", firmwareVersion => GetFiorentiniMapper($"{Costruttore.FIORENTINI_SSM_ICON_NBIOT}", firmwareVersion) },
            { $"{Costruttore.FIORENTINI_RSE_NBIOT}", firmwareVersion => GetFiorentiniMapper($"{Costruttore.FIORENTINI_RSE_NBIOT}", firmwareVersion) },

            //TEXNOPARK
            { $"{Costruttore.TEXNOPARK_GPRS}", firmwareVersion => GetFiorentiniMapper($"{Costruttore.TEXNOPARK_GPRS}", firmwareVersion) },

            //GATEWAY
            { $"{Costruttore.OLIVETTI_GW}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.TELEREADING_GW}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.DIGICOM_GW}", _ => DIGICOM_DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.TERRANOVA_GW}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.URMET_GW}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.EDMI_GW}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.INFOSOLUTION_GW}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.TIESSE_GW}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.MENOWATT_GW}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },

            //UNITS-11
            { $"{Costruttore.ITRON_GALLUS_169}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ITRON_GALLUS_169_OLD}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.METERITALIA_F4_169}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.AEM_169}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.LANDISGYR_169}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.METERITALIA_F4_UNITS}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.SONATA_NBIOT}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.MESURA_NBIOT}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.MESURA_GPRS}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.MESURA_169}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.SICONIA_NBIOT_H2O}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.METERITALIA_F4_CST0}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.SMARTMETERQ}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.WATERTECH_OCTAVE_NBIOT}", _ => DLMS_UNITS_11_DeviceEventsInfoMapper.Instance },
            
            //UNITS-12
            { $"{Costruttore.HPMITALIA_GSM}", _ => DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.WATERTECH_NTC_NBIOT}", _ => DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.SICONIA_NTC_NBIOT}", _ => DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.SICONIA_NBIOT}", _ => DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.WATERTECH_WTGS_NBIOT}", _ => DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ZENNER_NBIOT_UNITS}", _ => DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.ZENNER_GPRS_UNITS}", _ => DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.METERSIT_CI_NBIOT}", _ => DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.WATERTECH_WTGS_DLMS}", _ => DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },

            //UNITS-12 FIORENTINI
            { $"{Costruttore.FIORENTINI_RSV_NBIOT}", _ => FIORENTINI_DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.FIORENTINI_SSM_NTC_NBIOT}", _ => FIORENTINI_DLMS_UNITS_12_DeviceEventsInfoMapper.Instance },

            //UNITS-13
            { $"{Costruttore.FIORENTINI_HM_ICON_NBIOT}", _ => FIORENTINI_DLMS_UNITS_13_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.SACOFGAS_EG_NBIOT}", _ => DLMS_UNITS_13_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.FIORENTINI_HM_ICON_GPRS}", _ => DLMS_UNITS_13_DeviceEventsInfoMapper.Instance },
            { $"{Costruttore.METERSIT_CI_UNITS13_NBIOT}", _ => DLMS_UNITS_13_DeviceEventsInfoMapper.Instance },
        };

        /// <summary>
        /// Creates a <see cref="DeviceEventsInfoMapper"/> instance based on the specified constructor and optional
        /// firmware version.
        /// </summary>
        /// <param name="cost">The constructor used to determine the mapping configuration. Cannot be null.</param>
        /// <param name="firmwareVersion">The optional firmware version used to refine the mapping. If null, the default mapping is applied.</param>
        /// <returns>A <see cref="DeviceEventsInfoMapper"/> instance configured according to the provided parameters.</returns>
        public static DeviceEventsInfoMapper GetEventsInfoMapper(Costruttore cost, DeviceFirmwareVersion firmwareVersion = null)
        {
            return GetEventsInfoMapper(cost.ToString(), firmwareVersion);
        }

        public static DeviceEventsInfoMapper GetEventsInfoMapper(string hesProtocolCode, DeviceFirmwareVersion firmwareVersion = null)
        {
            if (hesProtocolCode.IsNullOrWhiteSpace())
                throw new ArgumentNullException(nameof(hesProtocolCode), $"Invalid {nameof(hesProtocolCode)}");
            if (!_mappers.ContainsKey(hesProtocolCode))
                return null;

            return _mappers[hesProtocolCode](firmwareVersion);
        }

        /// <summary>
        /// Retrieves the appropriate <see cref="DeviceEventsInfoMapper"/> instance based on the specified constructor code
        /// and optional firmware version.
        /// </summary>
        /// <remarks>The method selects a mapper based on the provided constructor code and, if applicable,
        /// the firmware version. For certain constructor codes, the firmware version is evaluated to determine
        /// compatibility and select the appropriate mapper. The default returned mapper is <see cref="DLMS_UNITS_11_DeviceEventsInfoMapper"/></remarks>
        /// <returns>A <see cref="DeviceEventsInfoMapper"/> instance that corresponds to the specified constructor code and firmware
        /// version.</returns>
        private static DeviceEventsInfoMapper GetFiorentiniMapper(string cost, DeviceFirmwareVersion firmwareVersion = null)
        {
            if (cost == $"{Costruttore.FIORENTINI_RSE_NBIOT}" || cost == $"{Costruttore.FIORENTINI_SSM_ICON_NBIOT}")
            {
                if ((firmwareVersion?.IsAtLeast(10, 4) ?? false))
                {
                    return FIORENTINI_DLMS_UNITS_12_DeviceEventsInfoMapper.Instance;
                }
                else if ((firmwareVersion?.IsAtLeast(8, 2) ?? false))
                {
                    return FIORENTINI_DLMS_UNITS_12_DeviceEventsInfoMapper.Instance;
                }
                else
                    return FIORENTINI_DLMS_UNITS_11_DeviceEventsInfoMapper.Instance;
            }
            if (cost == $"{Costruttore.FIORENTINI_RSE_GSM}" || cost == $"{Costruttore.TEXNOPARK_GPRS}" || cost == $"{Costruttore.FIORENTINI_HME_GPRS}" || cost == $"{Costruttore.FIORENTINI_AQUO_NBIOT}")
            {
                if ((firmwareVersion?.IsAtLeast(8, 2) ?? false))
                    return FIORENTINI_DLMS_UNITS_12_DeviceEventsInfoMapper.Instance;
                else
                    return FIORENTINI_DLMS_UNITS_11_DeviceEventsInfoMapper.Instance;
            }
            else if (cost == $"{Costruttore.FIORENTINI_RSE_169}" || cost == $"{Costruttore.FIORENTINI_SSM_169}")
            {
                if ((firmwareVersion?.IsAtLeast(9, 2) ?? false))
                    return FIORENTINI_DLMS_UNITS_12_DeviceEventsInfoMapper.Instance;
                else
                    return FIORENTINI_DLMS_UNITS_11_DeviceEventsInfoMapper.Instance;
            }
            return FIORENTINI_DLMS_UNITS_11_DeviceEventsInfoMapper.Instance;
        }

        /// <summary>
        /// Retrieves the appropriate <see cref="DeviceEventsInfoMapper"/> instance for ITRON GALLUS devices
        /// based on the specified constructor code and optional firmware version.
        /// </summary>
        /// <param name="_">The constructor code as a string.</param>
        /// <param name="firmwareVersion">The optional firmware version used to determine the correct mapper.</param>
        /// <returns>
        /// An instance of <see cref="ITRON_GALLUS_CIG_DeviceEventsInfoMapper"/> if the firmware version is at least 2.16;
        /// otherwise, an instance of <see cref="ITRON_GALLUS_DeviceEventsInfoMapper"/>.
        /// </returns>
        private static DeviceEventsInfoMapper GetItronGallusMapper(string _, DeviceFirmwareVersion firmwareVersion)
        {
            if ((firmwareVersion?.IsAtLeast(2, 16) ?? false))
                return ITRON_GALLUS_CIG_DeviceEventsInfoMapper.Instance;
            else
                return ITRON_GALLUS_DeviceEventsInfoMapper.Instance;
        }

        /// <summary>
        /// Retrieves the appropriate <see cref="DeviceEventsInfoMapper"/> instance based on the specified constructor code
        /// and optional firmware version.
        /// </summary>
        /// <remarks>The method selects a mapper based on the provided constructor code and, if applicable,
        /// the firmware version. For certain constructor codes, the firmware version is evaluated to determine
        /// compatibility and select the appropriate mapper. If the constructor code does not match any predefined values,
        /// the returned mapper is <see cref="METERSIT_DeviceEventsInfoMapper"/></remarks>
        /// <returns>A <see cref="DeviceEventsInfoMapper"/> instance that corresponds to the specified constructor code and firmware
        /// version.</returns>
        private static DeviceEventsInfoMapper GetMetersitMapper(string hesProtocolCode, DeviceFirmwareVersion firmwareVersion = null)
        {
            if (hesProtocolCode == $"{Costruttore.METERSIT_GSM_LLS}"
                || hesProtocolCode == $"{Costruttore.METERSIT_GSM_HLS}"
                || hesProtocolCode == $"{Costruttore.METERSIT_GSM_LLST}")
            {
                if ((firmwareVersion?.IsAtLeast('O', 4, 0, 1) ?? false)
                    && (!firmwareVersion?.IsConformTo('O', 4, 0, 4) ?? false))
                {
                    return DLMS_UNITS_11_DeviceEventsInfoMapper.Instance;
                }
                else
                {
                    return METERSIT_DeviceEventsInfoMapper.Instance;
                }
            }
            else
                return METERSIT_DeviceEventsInfoMapper.Instance;
        }


        #region Ricerca sulla base del tipo di Itron 

        public static DeviceEventsInfoMapper GetEventsInfoMapperByItronDevice(string itronDevice)
        {
            switch (itronDevice)
            {
                case "Corus_CIG":
                    return ITRON_CORUS_DeviceEventsInfoMapper.Instance;
                case "Corus_Compact":
                    return ITRON_COMPACT_DeviceEventsInfoMapper.Instance;
                case "Gallus":
                    return ITRON_GALLUS_DeviceEventsInfoMapper.Instance;
                case "Ismp":
                    return ITRON_ISMP_DeviceEventsInfoMapper.Instance;
                default:
                    return null;
            }
        }

        #endregion Ricerca sulla base del tipo di Itron

        #region Ricerca per CIA

        public static DeviceEventsInfoMapper GetCtrMapperByCia(string cia)
        {
            switch (cia)
            {
                case "MX-3K": //MX3000
                case "2yA":   //EK155
                    return ELSTER_CTRV8_EK155_MX3000_DeviceEventsInfoMapper.Instance;
                case "DL155":  //MTU155
                    return CTRV8_CUSTOM_DeviceEventsInfoMapper.Instance;
                case "ECOR4":
                    return CPL_CTRV8_ECOR4_DeviceEventsInfoMapper.Instance;
                default:
                    return null;
            }
        }

        #endregion Ricerca per CIA

        public static DeviceEventInfoV1 GetInfo(string hesProtocolCode, int eventCode, MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological, DeviceFirmwareVersion firmwareVersion = null)
        {
            DeviceEventInfoV1 eventInfo = null;

            if (!hesProtocolCode.IsNullOrWhiteSpace() && _mappers.ContainsKey(hesProtocolCode))
            {
                eventInfo = _mappers[hesProtocolCode](firmwareVersion).FindInfo(eventCode, queue);
            }

            if (eventInfo is null)
            {
                eventInfo = CreateUnknownEventInfo(eventCode.ToHexString(), queue);
            }

            eventInfo.HesProtocolCode = hesProtocolCode;

            return eventInfo;
        }

        public static DeviceEventInfoV1 GetInfo(Costruttore cost, int eventCode, MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological, DeviceFirmwareVersion firmwareVersion = null)
        {
            return GetInfo(cost.ToString(), eventCode, queue, firmwareVersion);
        }

        public static string GetLocalizedResourceOrDefault(string hesProtocolCode,
                                                            int eventCode,
                                                            MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological,
                                                            DeviceFirmwareVersion firmwareVersion = null,
                                                            CultureInfo culture = null)
        {
            culture = culture ?? CultureInfo.CurrentCulture;

            string localizedResource = GetLocalizedResource(hesProtocolCode, eventCode, queue, firmwareVersion, culture);

            if (localizedResource.IsNullOrWhiteSpace())
            {
                DeviceEventInfoV1 eventInfo = CreateUnknownEventInfo(eventCode.ToString(culture), queue);
                localizedResource = eventInfo.RawDescription;
            }

            return localizedResource;
        }

        public static string GetLocalizedResource(string hesProtocolCode,
                                                    int eventCode,
                                                    MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological,
                                                    DeviceFirmwareVersion firmwareVersion = null,
                                                    CultureInfo culture = null)
        {
            if (hesProtocolCode.IsNullOrWhiteSpace())
                throw new ArgumentNullException(nameof(hesProtocolCode), $"Invalid {nameof(hesProtocolCode)}");

            if (!_mappers.ContainsKey(hesProtocolCode))
                throw new ArgumentException($"Unknown {nameof(hesProtocolCode)} {hesProtocolCode}");

            if (eventCode.IsNullOrWhiteSpace())
                throw new ArgumentNullException(nameof(eventCode), $"Invalid {nameof(eventCode)}");

            culture = culture ?? CultureInfo.CurrentCulture;

            DeviceEventsInfoMapper mapper = _mappers[hesProtocolCode](firmwareVersion);

            DeviceEventInfoV1 eventInfo = mapper.FindInfo(eventCode, queue);

            string localizedResource = null;

            if (eventInfo is not null)
            {
                string resourceKey;

                string hexEventCode = eventCode.ToHexString();

                if (mapper.UseOneQueueOnly)
                    resourceKey = $"{eventInfo.ResourceKeyPrefix}_AllEventsQueue_Code{hexEventCode}";
                else
                    resourceKey = $"{eventInfo.ResourceKeyPrefix}_{queue}Queue_Code{hexEventCode}";

                localizedResource = EventsResource.ResourceManager.GetString(resourceKey, culture);
            }

            return localizedResource;
        }

        internal static IReadOnlyDictionary<string, MapperFactory> GetAllMappers()
        {
            return _mappers;
        }

        internal static DeviceEventInfoV1 CreateUnknownEventInfo(string rawCode, MdmDeviceEventQueue queue)
        {
            return new DeviceEventInfoV1
            {
                RawCode = rawCode,
                RawDescription = $"Unknown event {rawCode}",
                Value = MdmDeviceEvent.Generic,
                Timing = MdmDeviceEventTiming.SnapshotDate,
                Queue = queue
            };
        }



    }
}
