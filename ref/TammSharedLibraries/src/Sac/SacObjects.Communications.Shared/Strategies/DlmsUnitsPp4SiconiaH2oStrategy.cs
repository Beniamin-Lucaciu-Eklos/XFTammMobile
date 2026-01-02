using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUnitsPP4SiconiaH2OStrategy : Dlms_UNITSpp4_Strategy  // Clyde CS
    {
        public DlmsUnitsPP4SiconiaH2OStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUniTsPP4SiconiaH2ODataManager(anagrafica.IDTLT, TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            GestoreClock = new ClockHandlerUnixShift(this);
            GestoreClock.LimitToSkipSetClock.Upper = TimeSpan.MaxValue;
            GestoreClock.LimitToSkipSetClock.Lower = TimeSpan.FromSeconds(120);
            ConfigurationRequired = false;
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 7;
        }

        protected override bool DBaseReadRequired
        {
            get { return false; }
        }

        protected override void InsertTmOrRemoveMeasures(IStrategyResult sr)
        {
            MeasureGroup MisureAggregate = new MeasureGroup(OutType.Tot_Vm_g, new List<OutType>() {
                OutType.Tot_Vm_g,
                OutType.Tot_Vme_g,
                OutType.Tot_Vm_h,
                OutType.T,
            });

            InsertTmOrRemoveMeasures(sr, MisureAggregate);
            if (sr.Trace?.Count > 0)
                InsertTmOrRemoveTrace(sr, OutType.Qm_1h);
        }

        protected override void TraceMeasuresUpdate()
        {
            TraceMeasuresUpdate(OutType.Tot_Vm_g);
            TraceMeasuresUpdate(OutType.Tot_Vme_g);
            if (HourlyLoadProfiles.IsAuthorized)
                TraceMeasuresUpdateSubDay(OutType.Qm_1h, TimeSpan.FromHours(1));
        }

        protected override List<MeterEvent> ReadEventsBlock(DlmsObjectId logProfileId, DlmsObjectId CounterId, object FromEventCode, object ToEventCode)
        {
            _ = AskRangedSelectiveAccess(
                DlmsObjectId.CompactFrame15,
                DlmsObjectId.MetrologicalEventCounter,
                DlmsAttributeId.Attr2,
                FromEventCode,
                ToEventCode,
                out XmlDocument docResponse);
            if (docResponse != null)
            {
                List<MeterEvent> lme = DlmsUniTsPP4SiconiaH2ODataManager.EventLogsImmediateExtract(logProfileId, docResponse);
                if (lme == null || !lme.Any())
                    return new List<MeterEvent>();
                return lme;
            }
            return new List<MeterEvent>();
        }


        protected override bool LoadSnapshot(IStrategyResult sr) // in attesa della fase 3 per gestione della CF49
        {
            return false;
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTsSiconiaNbiotCommandsFromMdm(this);
            }
        }

        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2));
        }

        protected override bool SetSecurityContext(string firmwareSignature)
        {
            //L'auth Tag deve essere conoscuito.
            //firmwareSignature = Tag(4byte) + KeyId(1byte-->0x00) + RandomKey(16byte)
            byte[] firSig = StringByteHelper.StringToByteArray(firmwareSignature);
            byte[] keyWrap = AESKW_Encode(StringByteHelper.StringToByteArray(anagrafica.Registry.Profile.KEY_GARANTE), firSig.Skip(5).ToArray());
            string SecurityC = StringByteHelper.ByteArrayToString(firSig.Take(5).Concat(keyWrap).ToArray());
            LoggerManager.Debug("ID {0} - Set Security Context {1}", anagrafica.IDTLT, SecurityC);
            DataParametersBuilder paramListBuilder = new DataParametersBuilder();
            paramListBuilder.AddOctetString(SecurityC);
            if (SendSetRequest(DlmsObjectId.SecurityContext, DlmsAttributeId.Attr2, paramListBuilder.Lista) != DlmsResult.Success)
                return false;
            return true;
        }


        private byte[] AESKW_Encode(byte[] KEK, byte[] key) // WrapEncode using Cryptography.Xml; 
        {
            return AESCryptoHelper.KeyWrap(key, KEK);
        }

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class UniTsSiconiaNbiotCommandsFromMdm : UniTs12CommandsFromMdm
        {
            public UniTsSiconiaNbiotCommandsFromMdm(DlmsBaseStrategy strategy) : base(strategy, true, false, UNITSType.UDP_NBIOT)
            { }

            /*
             * Gestion APN
             * RIFERIMENTI SAC IP E PORTA
             */
        }
    }
}


