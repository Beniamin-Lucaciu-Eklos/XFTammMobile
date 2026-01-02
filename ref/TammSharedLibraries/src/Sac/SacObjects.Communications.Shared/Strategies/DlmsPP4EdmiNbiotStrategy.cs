using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers.DLMS;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsPP4EdmiNbiotStrategy : Dlms_UNITSpp4_Strategy
    {
        public DlmsPP4EdmiNbiotStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsPP4EdmiNbiotDataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 24;
            SetProtocolBehaviourForNbiotDevice();
            GestoreClock = new ClockHandlerDateTime(this);
        }

        protected override bool ExecuteStandardStrategy(IStrategyResult sr)
        {
            if (!RequiredInfoAvailable(sr))
                return false;

            return true;
        }

        protected override bool MeasureTraceUpdateByCF(bool result, DlmsObjectId CFObjectID)
        {
            //Per la CF25 non proseguiamo con la normale strategia ma usciamo immediatamente
            return CFObjectID != DlmsObjectId.CompactFrame25;
        }

        public override void End()
        {
            _Protocol.EndSession(false);
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTsEdmiNbiotCommandsFromMdm(this);
            }
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTsEdmiNbiotCommandsFromMdm : UniTs12CommandsFromMdm
    {
        public UniTsEdmiNbiotCommandsFromMdm(DlmsBaseStrategy strategy) : base(strategy, true, false, UNITSType.UDP_NBIOT)
        { }

        protected override byte GetTransport_service(UNITSType type)
        {
            return 0xFF;
        }

        protected override List<DlmsRequestData> Command_Reset_Diagnostic()
        {
            /* Prevedere anche la lettura. ne parliamo con Cosimo.
               Note: bit 0 is the most significant bit in the nibble(e.g. 1000) and default is set to disabled for all alams.
               Obis: 0.0.99.198.22.0, Class1, Attr2, value bitstring 
               bit 0 – flow with valve closed
               bit 1 – max flow exceeded
               bit 2 – battery tamper
               bit 3 – reverse flow */
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.OpenStructure();
            dpb.AddLongUnsigned(15);  // Reset Client Flags 0x15
            dpb.CloseStructure();
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushNotification, DlmsAttributeId.Attr2, dpb.Lista));
            return lRequests;
        }

    }
}
