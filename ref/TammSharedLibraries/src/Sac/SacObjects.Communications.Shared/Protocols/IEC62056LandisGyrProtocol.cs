using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Devices;
using System.Text;

namespace SACObjects.Communications.Protocols
{
    public class IEC62056LandisGyrProtocol : IEC62056Protocol
    {
        public IEC62056LandisGyrProtocol(IBaseDevice device) : base(device)
        {

        }

        public IEC62056LandisGyrProtocol(IBaseDevice device, StrategyMode SM, string idtlt) : base(device, SM, idtlt)
        {

        }

        public IEC62056LandisGyrProtocol(IBaseDevice device, string idtlt) : base(device, idtlt)
        {
        }

        protected override int GetDelay()
        {
            //Il ritardo standard di 1500 non sempre va bene, alcune volte sembra troppo corto e il meter non distingue il comando da quello precedente
            //e va in modalità readout
            //Messo in app.config per essere più flessibile in fase di taratura sul campo. 
            //TMBL [SHARING Configuration]
            int? delay = SacApplication.Current.Options.DelayForSwitchLandis;

            return delay is not null ? delay.Value : 2500;
        }

        protected override void GetCommandForIdentification(string DeviceType, out char CommandValue, out string serialEdis)
        {
            CommandValue = '5';
            serialEdis = "0.0.0()";
        }

        #region Message Builder =================================================================================================


        protected override byte[] BuildRequestMessage()
        {

            // Per il Landis il deviceAddress è il Physical IEC address (che corrisponde all'LDN DLMS) che non è detto che corrisponda alla matricola letta in fase 
            // di identificazione con l'obis 0.0.0.
            // Siccome per il SAC esiste solo l'IDTLT dovremmo fare la richiesta senza il deviceAddress e usare il campo IDTLT = matricola per fare l'identificazione
            // Purtroppo sembra che alcuni Landis non rispondano in IEC se non si inserisce il deviceAddress e quindi siamo fregati!
            // Ci sono dei casi in cui la matricola coincide con il Physical IEC address, altri no.
            //In questo contesto Physical IEC address = LDN DLMS = Matricola costruttore 


            //Soluzione: siccome il Physical IEC address è esattamente l'indirizzo che andrebbe usato nel caso di multidrop possiamo usare
            // la cartella multidrop su Redis per legare la matricola (cioè l'IDTLT) al Physical IEC address
            // Quindi si entra su Redis con l'idtlt e si esce con il deviceAddress, se non è presente si usa la matricola
            //Il flag IECRequestWithoutDeviceAddress in app.config per il Landis non viene usato in quanto la presenza o meno dell'IEC Physical address non è opzionale
            //Invece il flag RequestWithIECPhysicalAddress semplicemente viene messo a false al primo fallimento di richiesta per poter ritentare senza IEC Physical address

            if (RequestWithIECPhysicalAddress)
            {
                if (MultiDrop.Instance.GetPhysicalAddress(anagrafica.IDTLT, out string PhysicAddress))
                    return Encoding.ASCII.GetBytes($"/?{PhysicAddress}!\r\n");
                else
                    return Encoding.ASCII.GetBytes($"/?{IDTLT}!\r\n");
            }
            else
            {
                return Encoding.ASCII.GetBytes($"/?!\r\n");
            }
        }


        #endregion
    }
}
