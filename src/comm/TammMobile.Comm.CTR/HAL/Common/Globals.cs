namespace TammMobile.Comm.Ctr.HAL.Common
{
    public static class Globals
    {
        public const string NETWORK_MANAGERS_IDENTIFIER = "NetworkManager";  //Nome unico per tutti i Network Managers per semplificare la vita al Writing Service

        //public static Dictionary<Costruttore, CostruttoreMetadata> dictCostruttori = new Dictionary<Costruttore, CostruttoreMetadata>
        //{
        //    { Costruttore.FIORENTINI_EXPLORER, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "FIO") },
        //    { Costruttore.ITRON_CORUS, new CostruttoreMetadata(Classe.B, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "ITR") },
        //    { Costruttore.CPL_ECOR, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "CPL") },
        //    { Costruttore.ELSTER_MTU155, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "ELS") },
        //    { Costruttore.ELSTER_EK280, new CostruttoreMetadata(Classe.B, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "ELS") },
        //    { Costruttore.DeD_IMPFC, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "ELS") },
        //    { Costruttore.FLONIDAN_UNIFLO, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "ELS") },
        //    { Costruttore.IGS, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "IGS") },
        //    { Costruttore.FAST, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "IGS") },
        //    { Costruttore.TECNOSYSTEM_ECOCUBO, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "FIO") },
        //    { Costruttore.TECNOSYSTEM_PITAGORA, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.SENECA, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.AIMAG, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.GASNATURAL, new CostruttoreMetadata(Classe.B, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.FIMIGAS_UNIGAS300, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "ELS") },
        //    { Costruttore.METRIX_MX3000, new CostruttoreMetadata(Classe.B, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "ELS") },
        //    { Costruttore.FIORENTINI_FLOWEB, new CostruttoreMetadata(Classe.C, Protocollo.SNAM, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },

        //    { Costruttore.ITRON_ECORA, new CostruttoreMetadata(Classe.A, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "ITR") },
        //    { Costruttore.ITRON_SMARTCOMPACT, new CostruttoreMetadata(Classe.A, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "ITR") },
        //    { Costruttore.SACOFGAS, new CostruttoreMetadata(Classe.A, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "CPL") },
        //    { Costruttore.CPL_EG, new CostruttoreMetadata(Classe.A, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "CPL") },

        //    { Costruttore.METERSIT, new CostruttoreMetadata(Classe.A1, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.ELSTER_THEMIS, new CostruttoreMetadata(Classe.A1, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.ELGAS_PICOELCOR, new CostruttoreMetadata(Classe.A1, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.FIORENTINI_HM, new CostruttoreMetadata(Classe.A1, Protocollo.CTR3, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },

        //    { Costruttore.LANDISGYR, new CostruttoreMetadata(Classe.C, Protocollo.DLMS, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.SIEMENS, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.PAFAL, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.FIORENTINI_FIO, new CostruttoreMetadata(Classe.C, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.Remi, "DEF") },
        //    { Costruttore.FIORENTINI_FIO2, new CostruttoreMetadata(Classe.C, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.Remi, "DEF") },
        //    { Costruttore.FIORENTINI_SMARTLOGDL, new CostruttoreMetadata(Classe.C, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.Remi, "DEF") },
        //    { Costruttore.ISKRA, new CostruttoreMetadata(Classe.C, Protocollo.IEC62056, OutboundPolicyMode.GSMPrimary,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.FIORENTINI_DL, new CostruttoreMetadata(Classe.C, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.FIORENTINI_MINIDL, new CostruttoreMetadata(Classe.C, Protocollo.MODBUS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.ELCON, new CostruttoreMetadata(Classe.C, Protocollo.ELCON, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },

        //    { Costruttore.WEBDYN_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.WEBD, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.Concentratore, "DEF") },
        //    { Costruttore.TERRANOVA_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.Concentratore, "DEF") },
        //    { Costruttore.OLIVETTI_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.Concentratore, "DEF") },
        //    { Costruttore.DIGICOM_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.Concentratore, "DEF") },
        //    { Costruttore.TELEREADING_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.Concentratore, "DEF") },
        //    { Costruttore.URMET_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.Concentratore, "DEF") },
        //    { Costruttore.EDMI_GW, new CostruttoreMetadata(Classe.Gateway, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.Concentratore, "DEF") },

        //    { Costruttore.SAMGAS_RSE_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.SAMGAS_RSE_GSM, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.METERITALIA_F4, new CostruttoreMetadata(Classe.A2, Protocollo.CTR3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.ITRON_GALLUS, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.ALFACENTAURI, new CostruttoreMetadata(Classe.A2, Protocollo.CTR3, OutboundPolicyMode.SMSPrimary, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.EDMI_PP4, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.AEM_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.AEM_GSM, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.METERSIT_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.MultiPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.DRESSER_GSM, new CostruttoreMetadata(Classe.A2, Protocollo.CTR3, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.WEBDYN, new CostruttoreMetadata(Classe.A2, Protocollo.WEBD, OutboundPolicyMode.NoOutbound,InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.METERITALIA_F4_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, Apparato.GdM, "DEF") },
        //    { Costruttore.EDMI_169, new CostruttoreMetadata(Classe.A2, Protocollo.DLMS, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.MultiPunto, Apparato.GdM, "DEF") },

        //    { Costruttore.TecnosystemNext, new CostruttoreMetadata(Classe.C, Protocollo.TECNOSYSTEM, OutboundPolicyMode.NoOutbound, InboundCommunicationMode.PuntoPunto, Apparato.GdM, "DEF") },
        //};
    }
}
