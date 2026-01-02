using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpm1_Samgas_Strategy : Dlms_UNITSpm1_FiorentiniSsm_Strategy
    {
        public Dlms_UNITSpm1_Samgas_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica) : base(protocol, anagrafica)
        {
            BaseDataMan = new Dlms_UNITSpm1_Samgas_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ, DeviceFirmwareVersion);
        }

        // i nuovi Fiorentini sono a norma quindi non è invertito il significato del B6
        protected override UInt16 UpdatePGVbit(UInt16 x)
        {
            return (UInt16)(x ^ 0x40);
        }
    }
}
