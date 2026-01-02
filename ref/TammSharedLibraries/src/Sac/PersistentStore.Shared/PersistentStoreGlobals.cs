using SharedDataStore;
using System;
using System.Collections.Generic;

namespace PersistentStore
{
    public static class PersistentStoreGlobals
    {
        public const string NETWORK_MANAGERS_IDENTIFIER = "NetworkManager";  //Nome unico per tutti i Network Managers per semplificare la vita al Writing Service
        public const string UNKNOWN_IDENTIFIER = "Unknown";                 //Nome unico per i device che non si sono identificati

        public readonly static TimeSpan TraceMeasureLastDateTime_DEPTH = TimeSpan.FromDays(20);

        /// <summary>
        /// Numero massimo di mesi memorizzati nel device e per cui è lecito chiedere i dati di fatturazione
        /// </summary>
        public const int MEASURE_RANGE_MAX_MONTHS_STORED = 2; //Sono costretto (per il momento) a forzare i mesi a 2 perché nell'elettrico i DFA vengono memorizzati come letture e le letture vengono verificate al massimo per 2 mesi

        /// <summary>
        /// Numero massimo di giorni memorizzati nel device e per cui è lecito chiedere le letture
        /// </summary>
        public const int MEASURE_RANGE_MAX_DAYS_STORED = 70;

        /// <summary>
        /// Separatore del campo ARGS per includere un eventuale progressivo
        /// </summary>
        public const char ARGS_SEPARATOR = '.';

        public static Dictionary<Costruttore, CostruttoreMetadata> dictCostruttori = new Dictionary<Costruttore, CostruttoreMetadata>
        {
            { Costruttore.FIORENTINI_EXPLORER, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.ITRON_CORUS, new CostruttoreMetadata(Classe.B, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.CPL_ECOR, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.ELSTER_MTU155, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.ELSTER_EK280, new CostruttoreMetadata(Classe.B, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.DeD_IMPFC, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.DED_IMPFR, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.FLONIDAN_UNIFLO, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.IGS, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.FAST, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.TECNOSYSTEM_ECOCUBO, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.TECNOSYSTEM_PITAGORA, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.SENECA, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.AIMAG, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.GASNATURAL, new CostruttoreMetadata(Classe.B, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIMIGAS_UNIGAS300, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.METRIX_MX3000, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.FIORENTINI_SNAM, new CostruttoreMetadata(Classe.C, Protocollo.SNAM, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.TARTARINI_SNAM, new CostruttoreMetadata(Classe.C, Protocollo.SNAM, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.WATERTECH_WTGS, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },

            { Costruttore.ITRON_ECORA, new CostruttoreMetadata(Classe.A, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.ITRON_SMARTCOMPACT, new CostruttoreMetadata(Classe.A, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.SACOFGAS, new CostruttoreMetadata(Classe.A, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.CPL_EG, new CostruttoreMetadata(Classe.A1, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            //I meter SICONIA_EG sono di classe AB1. Nella appendice B al CTR si dice che un apparato è di classe AB1 quando 
            //è un "apparato di classe A1 che non gestisce i volumi alle condizioni di misura" Quindi qui metto classe A1.
            { Costruttore.SICONIA_EG, new CostruttoreMetadata(Classe.A1, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },

            { Costruttore.METERSIT_GSM_LLS, new CostruttoreMetadata(Classe.A1, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.ELSTER_THEMISPLUS, new CostruttoreMetadata(Classe.A1, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.ELGAS_PICOELCOR, new CostruttoreMetadata(Classe.A1, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.FIORENTINI_HM, new CostruttoreMetadata(Classe.A1, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },

            { Costruttore.LANDISGYR, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.SIEMENS, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.PAFAL, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.ISKRA_IEC62056, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.ISKRA_DLMS, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.ACTARIS, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.ELSTER_A1700, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.CEWE, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.DPEE, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.CHINT, new CostruttoreMetadata(Classe.C, Protocollo.CHINT, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.LEVERTECH, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.EMH, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.ISKRA_DLMS_HDLC, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.GSMPrimary, InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.LANDISGYR_IEC62056, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.EMH_DLMS, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.EMH_MODE_E_DLMS, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },

            { Costruttore.FIORENTINI_FIO, new CostruttoreMetadata(Classe.C, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_FIO2, new CostruttoreMetadata(Classe.C, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_SMARTLOGDL, new CostruttoreMetadata(Classe.C, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_DL, new CostruttoreMetadata(Classe.C, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_MINIDL, new CostruttoreMetadata(Classe.C, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },

            { Costruttore.TERRANOVA_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, null) },
            { Costruttore.OLIVETTI_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, null) },
            { Costruttore.DIGICOM_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, null) },
            { Costruttore.TELEREADING_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, null) },
            { Costruttore.URMET_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, null) },
            { Costruttore.EDMI_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, null) },
            { Costruttore.TIESSE_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, null) },
            { Costruttore.INFOSOLUTION_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, null) },
            { Costruttore.MENOWATT_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, null) },
            { Costruttore.SENSUS_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},

            { Costruttore.FIORENTINI_RSE_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_RSE_GSM, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.METERITALIA_F4_CTR, new CostruttoreMetadata(Classe.A2, Protocollo.CTR3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.ITRON_GALLUS, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.ITRON_ISMP, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.ZENNER, new CostruttoreMetadata(Classe.A2, Protocollo.CTR3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.EDMI_PP4, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.AEM_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.AEM_GSM, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.AEM_GSM_UNITS, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.METERSIT_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.DRESSER_GSM_CTR, new CostruttoreMetadata(Classe.A2, Protocollo.CTR3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.METERITALIA_F4_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.EDMI_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.METERITALIA_F4_UNITS, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.DRESSER_GSM_UNITS, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.ELSTER_THEMISUNO, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.LANDISGYR_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.ITRON_GALLUS_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.ITRON_GALLUS_169_OLD, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.HPMITALIA_GSM, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.METERSIT_GSM_HLS, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.DIGICOM_TLOG, new CostruttoreMetadata(Classe.A2, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.SMARTMETERQ, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.METERITALIA_F4_CST0, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_SSM_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },

            { Costruttore.MADDALENA_ARROW_868, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.MADDALENA_ARROW_169, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.DIEHL_CORONA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.DIEHL_SHARKY, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.WATERTECH_169_393, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.WATERTECH_169, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.TELEREADING_169, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.WATERTECH_SONATA_169, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.SENSUS, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.CONTAZARA_HUB, new CostruttoreMetadata(Classe.A2, Protocollo.CZBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},
            { Costruttore.CONTAZARA_WIRED_METER, new CostruttoreMetadata(Classe.A2, Protocollo.CZBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},
            { Costruttore.CONTAZARA_NBMETER, new CostruttoreMetadata(Classe.A2, Protocollo.CZBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},

            { Costruttore.SONATA_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},
            { Costruttore.WATERTECH_OCTAVE_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},

            { Costruttore.AXIOMA_QALCOSONIC_NBIOT , new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},
            { Costruttore.WIT_REDY, new CostruttoreMetadata(Classe.A2, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Water) },
            { Costruttore.SICONIA_NBIOT_H2O, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},
            { Costruttore.MIDOMET_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},
            { Costruttore.FIORENTINI_AQUO_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},
            { Costruttore.KAMSTRUP_FLOWIQ_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water)},

            { Costruttore.TECHNOLOG_NEWLOG, new CostruttoreMetadata(Classe.A2, Protocollo.E5565, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },

            { Costruttore.FIORENTINI_RSE_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_SSM_ICON_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_SSM_ICON250_LTE, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.EDMI_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.SF_CTJ188_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.CJT188, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.NBIoT, true, ServiceType.Gas) },
            { Costruttore.JANZ_NBIOT, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.GPRSPrimary, InboundCommunicationMode.NBIoT, true,ServiceType.Electric) },
            { Costruttore.METERSIT_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.METERSIT_CI_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.SICONIA_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.WATERTECH_WTGS_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.MESURA_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.WATERTECH_NTC_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.SICONIA_NTC_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },


            { Costruttore.FIORENTINI_NEXT, new CostruttoreMetadata(Classe.C, Protocollo.TECNOSYSTEM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Cathodic) },
            { Costruttore.FIORENTINI_DK, new CostruttoreMetadata(Classe.C, Protocollo.TECNOSYSTEM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Cathodic) },

            { Costruttore.MENOWATT_CAU_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Noise) },
            { Costruttore.MENOWATT_IP_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Electric) },

            { Costruttore.ENEL_LVC_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.ENEL_MSC_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Electric) },
            { Costruttore.ENEL_1G_GISM, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Electric) },
            { Costruttore.ENEL_1G_GISS, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Electric) },
            { Costruttore.ENEL_1G_GIST, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Electric) },
            { Costruttore.ENEL_2G_GEMIS, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Electric) },
            { Costruttore.ENEL_2G_GETIS, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Electric) },            

            //Utile?
            { Costruttore.EXTERNAL, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.SENSUS_OMS, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.WATERTECH_WTGS_DLMS, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.DIEHL_OMS, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.SENSUS_RF,  new CostruttoreMetadata(Classe.A2, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.G2_ABP_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.MADDALENA_ARROW_ABP_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.MADDALENA_ARROW_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },

            { Costruttore.AXIOMA_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.FIORENTINI_AQUO_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.SONATA_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.ITRON_INTELIS_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.GREINER_ABP_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.GREINER_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.CONTHIDRA_MYWATER_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.CONTHIDRA_EREGISTER_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.ITRON_CYBLE5_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.HIDROCONTA_ATLANTIS_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },
            { Costruttore.CONTHIDRA_SMARTIO_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },

            { Costruttore.SICONIA_EF4_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.MADDALENA_ELECTOSONIC_OTAA_LORA, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },

            { Costruttore.IZAR_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water) },
            //{ Costruttore.DIEHL_868_RF,  new CostruttoreMetadata(Classe.A2, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Water) },

            { Costruttore.TEXNOPARK_GPRS, new CostruttoreMetadata(Classe.B, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.METERSIT_GSM_LLST, new CostruttoreMetadata(Classe.B, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },

            { Costruttore.MESURA_GPRS, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.MESURA_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_HME_GPRS, new CostruttoreMetadata(Classe.B, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.ZENNER_GPRS_UNITS, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.ZENNER_NBIOT_UNITS, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FAST_EPLOG, new CostruttoreMetadata(Classe.A2, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_MLOGPLUS, new CostruttoreMetadata(Classe.A2, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_MODUSSLIM_SG, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.FIORENTINI_MODUS_SG, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.FIORENTINI_MODUS, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },

            { Costruttore.FIORENTINI_SSM_ICONUSA, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.NBIoT, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_SSM_NTC_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_RSV_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },

            { Costruttore.PANASONIC_DLMS_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.AUSY_XLEAF_1CH, new CostruttoreMetadata(Classe.A2, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.AUSY_XLEAF_2CH, new CostruttoreMetadata(Classe.A2, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },

            { Costruttore.DED_IMPFC_GPN, new CostruttoreMetadata(Classe.C, Protocollo.ACTFULL, OutboundPolicyMode.SMSPrimary,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.DED_IMPFC_GPN_2, new CostruttoreMetadata(Classe.C, Protocollo.ACTFULL, OutboundPolicyMode.SMSPrimary,InboundCommunicationMode.PuntoPunto, false, ServiceType.Gas) },
            { Costruttore.MADDALENA_APK_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.CTR3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Water) },
            { Costruttore.FIORENTINI_HM_ICON_NBIOT, new CostruttoreMetadata(Classe.A1, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },

            { Costruttore.PLUM_MACR6_NBIOT, new CostruttoreMetadata(Classe.A1, Protocollo.GM3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.PLUM_MACBAT5, new CostruttoreMetadata(Classe.A1, Protocollo.GM3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },

            { Costruttore.FIORENTINI_HM_ICON_GPRS, new CostruttoreMetadata(Classe.A1, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },

            { Costruttore.KAMSTRUP_MULTICAL_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.DistrictHeating)},
            { Costruttore.SIEMENS_UH50_NBIOT, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.DistrictHeating)},
            { Costruttore.WINCCOA_MQTT, new CostruttoreMetadata(Classe.A2, Protocollo.CUSTOM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.DistrictHeating)},

            { Costruttore.SACOFGAS_EG_NBIOT, new CostruttoreMetadata(Classe.A1, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
            { Costruttore.FIORENTINI_DCI868_OMS, new CostruttoreMetadata(Classe.A2, Protocollo.MBUS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, true, ServiceType.Gas) },
            { Costruttore.METERSIT_CI_UNITS13_NBIOT, new CostruttoreMetadata(Classe.A1, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, true, ServiceType.Gas) },
        };


        public static bool NeedIDTLTForCostruttore(Costruttore cost)
        {
            CostruttoreMetadata tmp;
            if (PersistentStoreGlobals.dictCostruttori.TryGetValue(cost, out tmp))
                return tmp.NeedIDTLT;
            throw new NotSupportedException($"Costruttore {cost} non implementato in needIDTLTForCostruttore!");
        }
        public static ServiceType? GetServiceForCostruttore(Costruttore cost)
        {
            CostruttoreMetadata tmp;
            if (PersistentStoreGlobals.dictCostruttori.TryGetValue(cost, out tmp))
                return tmp.Service;
            throw new NotSupportedException($"Costruttore {cost} non implementato in GetServiceForCostruttore!");
        }
        public static DeviceConfiguration.tExtension DetDeviceTypeForCostruttore(Costruttore cost)
        {
            switch (GetServiceForCostruttore(cost))
            {
                case ServiceType.Water:
                    return DeviceConfiguration.tExtension.WaterMeter;
                case ServiceType.Electric:
                case ServiceType.DistrictHeating:
                    return DeviceConfiguration.tExtension.PowerMeter;
                default:
                    return DeviceConfiguration.tExtension.GasMeter;
            }
        }
    }
}
