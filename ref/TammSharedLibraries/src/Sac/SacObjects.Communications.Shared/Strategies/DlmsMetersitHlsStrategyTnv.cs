using SACObjects.Communications.Protocols;
using SharedDataStore;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsMetersitHlsStrategyTnv : DlmsMetersitStrategyTnv
    {
        public DlmsMetersitHlsStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            ManSecLvl = ManagementSecurityLevel.Pre_established;
        }

        protected override bool AskDiagnostic(IStrategyResult sr)
        {
            //A differenza della DLmsMetersitStrategyTnv, questa termina in caso ritorni false
            return LoadValue(sr, DlmsObjectId.AbstractDeviceStatus, DlmsAttributeId.Attr2);
        }
    }
}

