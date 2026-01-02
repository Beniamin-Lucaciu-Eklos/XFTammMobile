using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpp4_Mesura_Strategy : DlmsUnits12Strategy
    {
        public Dlms_UNITSpp4_Mesura_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 10;
            AutoconnectWindowTimeUTC = false;
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 5; // Valore trovato durante i test
            _Protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(20);
            protocol.InvokeIdCheck = true;
            BaseDataMan = new DlmsUnitsPP4MesuraDataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            ConfigurationRequired = false;
            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY;
        }

        protected override bool? image_transfer_initiate(string sIDTLT, string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate, string RealSize)
        {
            return image_transfer_initiate(sIDTLT, firmwareSignature, Convert.ToUInt32(RealSize, 10), ActivationDate);
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd1(KDL, Hash, ActivationDate);
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTs12CommandsFromMdm(this, false, false, UNITSType.TCP_GPRS);
            }
        }
    }
}

