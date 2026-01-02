using PersistentStore;
using SACObjects.Communications.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SharedDataStore;

namespace SACObjects.Communications.Protocols
{
    public class DlmsHdlcIskraProtocol : DlmsHdlcLNDynamicProtocol
    {
        public DlmsHdlcIskraProtocol(string IDTLT, IBaseDevice device, byte ClientProfile, UInt16 usLogicalDeviceServer, UInt16 usPhysicalDeviceServer, HDLC_Connector.AddressSize serverAddrSize)
            : base(device, ClientProfile, usLogicalDeviceServer, usPhysicalDeviceServer, serverAddrSize) 
        {
    
        }


        public override MeterCommunicationResult AssociationWithSecurityLevelNone()
        {
            //Conrollo se in anagrafica c'è l'indirizzo fisico, se no lo cerco su redis, se no lascio il default

            //Valore di default calcolato in base alla matricola
            SERVER_SAP_PHYSICALDEVICE = PhysicalDeviceServerFromIDTLT(IDTLT);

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
            return AssociationWithSecurityLevelLow(anagrafica, 0x01, 0x01, SERVER_SAP_PHYSICALDEVICE,false);
        }

        /// <summary>
        /// Permette di prendere solo una parte dell'LDN ricevuto (la matrice nel caso dei GME è solo una parte dell'LDN)
        /// </summary>
        /// <param name="ldn"></param>
        /// <returns></returns>
        protected override string FormatLDN(string ldn)
        {
            return FormatIskraLDN(ldn);
        }

        public static string FormatIskraLDN(string ldn)
        {
            //Per l'Iskra MT880 la matricola sono solo le ultime 8 cifre
            if (ldn?.Length == 16 && ldn.StartsWith("ISK"))
            {
                ldn = ldn.Substring(8, 8);
            }
            // Se non ho ricevuto un LDN valido, non faccio niente ma uso i normali meccanismi che porteranno a 
            // scoprire che il dispositivo non è in anagrafica
            return ldn;
        }

        /// <summary>
        /// Ricava il PhysicalDeviceAddress a partire dall'IDTLT secondo la formula: ultime 2 cifre + 16
        /// </summary>
        /// <param name="idtlt"></param>
        /// <returns></returns>
        public static UInt16 PhysicalDeviceServerFromIDTLT(string idtlt)
        {
            return (UInt16) (UInt16.Parse(idtlt.Substring(idtlt.Length - 2, 2)) + 16);
        }
     
    }
}
