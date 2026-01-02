using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    class NMS_UNITSpp3_InfoSolutions_Strategy : NMS_UNITSpp3_Strategy
    {
        public NMS_UNITSpp3_InfoSolutions_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            ManSecLvl = ManagementSecurityLevel.Custom;
        }

        protected override MeterCommunicationResult ManagementAssociation_Custom()
        {
            //L'associazione prestabilita è ad alto livello di sicurezza quindi occorre usare il frame counter
            //In UNI/TS il FC viene letto tramite associazione pubblica che quindi deve essere effettuata per permetterne la lettura
            if ((executeResult = CheckPublicAssociation()) != MeterCommunicationResult.OK_OK)
                return executeResult;

            ////Lettura FC
            //object obj;
            //if (!AskValue(DlmsObjectId.ManagementFrameCounter, DlmsAttributeId.Attr2, out obj))
            //    return executeResult;
            //UInt32 unused = (UInt32)obj;

            if (!_Protocol.PresetManagementAssociation(anagrafica, 0, CipheringType.None, new byte[] { 0x43, 0x50, 0x4C, 0x30, 0x30, 0x30, 0x30, 0x31 }, GetSacSysT, PresetContext))
                return MeterCommunicationResult.KO_SecurityMissing;
            return MeterCommunicationResult.OK_OK;
        }
    }
}
