using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Devices;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class UnaRetiProtocol : FtpCoreProtocol
    {
        public UnaRetiProtocol(IFileDevice fileDevice) : base(fileDevice)
        {
            protoc = Protocolli.UNARETI; // Check Clyde
            OutboundMode = OutboundPolicyMode.NoOutbound;   //Assegnazione non necessaria, potrebbe essere Primary ma così evito un test ed una riga di log nel SessionManager.Run

            anagrafica = new StrategyRegistryEnhanced();
            //Per ora è sufficiente fornire l'indicazione che permetterà la selezione della strategia corretta
            anagrafica.Registry.COST = Costruttore.TERRANOVA_NMS;
            anagrafica.Registry.IDTLT = PersistentStoreGlobals.NETWORK_MANAGERS_IDENTIFIER;                //Nome unico per tutti i Network Managers per semplificare la vita al Writing Service
            anagrafica.Registry.Profile = new ProfileEntry();  //Necessario per non far fallire la decodifica delle chiavi (che però potrebbero non esistere)
            anagrafica.Registry.DST = DSTValue.Europe;
            anagrafica.Registry.OFGC = 6;
            anagrafica.Registry.TMZ = (byte)TimeZoneHelper.Zone.West_Europe_Standard_Time;
        }

        protected override IdentifyData IdentifyByFile()
        {
            return new IdentifyData(PersistentStoreGlobals.NETWORK_MANAGERS_IDENTIFIER, Costruttore.TERRANOVA_NMS);
        }
    }
}
