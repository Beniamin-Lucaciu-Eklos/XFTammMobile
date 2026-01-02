using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using PersistentStore;
using SACObjects.Communications;
using SACObjects.Communications.Devices;
using SharedDataStore;


namespace SACObjects.Communications.Protocols
{
    public class DlmsIskraProtocolTnv : DlmsSocketProtocolTnv
    {
        public DlmsIskraProtocolTnv(IBaseDevice device) 
            : base(device)
        {
            cmod = StrategyMode.GPRS_Outbound;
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
            return AssociationWithSecurityLevelLow(anagrafica, 0x01, 0x01, SERVER_SAP_PHYSICALDEVICE, false);
        }

        /// <summary>
        /// Ricava il PhysicalDeviceAddress a partire dall'IDTLT secondo la formula: ultime 2 cifre + 16
        /// </summary>
        /// <param name="idtlt"></param>
        /// <returns></returns>
        public static UInt16 PhysicalDeviceServerFromIDTLT(string idtlt)
        {
            return (UInt16)(UInt16.Parse(idtlt.Substring(idtlt.Length - 2, 2)) + 16);
        }

        /// <summary>
        /// Permette di prendere solo una parte dell'LDN ricevuto (la matrice nel caso dei GME è solo una parte dell'LDN)
        /// </summary>
        /// <param name="ldn"></param>
        /// <returns></returns>
        protected override string FormatLDN(string ldn)
        {
            return DlmsHdlcIskraProtocolTnv.FormatIskraLDN(ldn);
        }
    }
}
