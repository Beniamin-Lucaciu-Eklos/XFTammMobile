using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsPP4EdmiNbiotStrategyTnv : DlmsUniTspp4StrategyTnv
    {
        public DlmsPP4EdmiNbiotStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new SACObjects.Communications.DataManagers.DLMS.DlmsPP4EdmiNbiotDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 24;
            SetProtocolBehaviourForNbiotDevice();
            GestoreClock = new ClockHandlerDateTimeTnv(this);
        }

        protected override bool ExecuteStandardStrategy(IStrategyResult sr)
        {
            if (!RequiredInfoAvailable(sr))
                return false;

            return true;
        }

        protected override bool MeasureTraceUpdateByCF(DlmsObjectId CFObjectID)
        {
            //Per la CF25 non proseguiamo con la normale strategia ma usciamo immediatamente
            return CFObjectID != DlmsObjectId.CompactFrame25;
        }


        public override void End()
        {
            dlmsProtocolTnv.EndSession(false);
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTsEdmiNbIoTCommandsFromMdmTnv(this);
            }
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTsEdmiNbIoTCommandsFromMdmTnv : UniTs12CommandsFromMdmTnv  // Clyde CS
    {
        public UniTsEdmiNbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy, true, false, UNITSType.UDP_NBIOT)
        { }

        protected override List<DlmsRequestData> CommandResetDiagnostic()
        {
            /* Prevedere anche la lettura. ne parliamo con Cosimo.
                 Note: bit 0 is the most significant bit in the nibble(e.g. 1000) and default is set to disabled for all alams.
                 Obis: 0.0.99.198.22.0, Class1, Attr2,
                 value bitstring Value
                 bit 0 – flow with valve closed
                 bit 1 – max flow exceeded
                 bit 2 – battery tamper
                 bit 3 – reverse flow */
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddInteger(15);
            DlmsRequestData tmp = new DlmsActionRequestData(DlmsObjectId.Diagnostic_longformat, DlmsMethodId.Method1, dpb.Lista);
            lRequests.Add(tmp);
            return lRequests;
        }
        protected override byte GetTransport_service(UNITSType type)
        {
            return 0xFF;
        }
    }
}
