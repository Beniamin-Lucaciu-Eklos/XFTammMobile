using SACObjects.Communications;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsMetersitHlsStrategy : Dlms_Metersit_Strategy  // Clyde CS
    {
        public DlmsMetersitHlsStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
            ManSecLvl = ManagementSecurityLevel.Pre_established;

        }

        protected override bool AskDiagnostic(IStrategyResult sr)
        {
            //Load Device Status (diagnostic)
            return LoadValue(sr, DlmsObjectId.AbstractDeviceStatus, DlmsAttributeId.Attr2);
        }
    }
}

