using SACObjects.Communications.Devices;
using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class DlmsHdlcActarisProtocolTnv : DlmsHdlcLNDynamicProtocolTnv
    {
        public DlmsHdlcActarisProtocolTnv(string idtlt, IBaseDevice device, byte ClientProfile, ushort usLogicalDeviceServer, ushort usPhysicalDeviceServer, HDLC_Connector.AddressSize serverAddrSize)
            : base(device, ClientProfile, usLogicalDeviceServer, usPhysicalDeviceServer, serverAddrSize) 
        {

        }

        public override MeterCommunicationResult AssociationWithSecurityLevelNone()
        {
            //Conrollo se in anagrafica c'è l'indirizzo fisico, se no lo cerco su redis, se no lascio il default
            if (anagrafica.Registry.PHYSICALADDRESS != null)
            {
                //In anagrafica è presente solo se preso da una direttiva di un test di comunicazione in cui sono indicati
                //tutti i valori di connessione, compreso l'eventuale indirizzo fisico. 
                SERVER_SAP_PHYSICALDEVICE = anagrafica.Registry.PHYSICALADDRESS.Value;
            }
            else
            {
                ushort PhysicAddress;
                if (MultiDrop.Instance.GetPhysicalAddress(anagrafica.IDTLT, out PhysicAddress))
                    SERVER_SAP_PHYSICALDEVICE = PhysicAddress;
            }

            return base.AssociationWithSecurityLevelNone();
        }

        public MeterCommunicationResult AssociationWithSecurityLevelLow()
        {
            return AssociationWithSecurityLevelLow(anagrafica, 3, 17, SERVER_SAP_PHYSICALDEVICE, false);
        }
    }
}
