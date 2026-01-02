using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class CtrV8PfModusDataManager : CtrV8PfModslimsgDataManager
    {

        public CtrV8PfModusDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
            this.ofg = ofgc;

            //Email di Gianluca Piga
            //Nella nostra applicazione viene inviato con lo stato dei digitali bit 0 = DI3 .. bit 7 = DI9. 
            //In realtà sono 10 DIN
            //Sul bit 0 è mappato l'ingresso digitale 3
            DinOffset = 3;
        }

        public override byte[] FormatValue(CtrObj id, string value)
        {
            byte[] bytes = null;
            string[] valueParts = value.Split(';');

            CtrObjProps props = CtrObjsInfo.GetObjProps((ushort)id);
            if (props == null)
                throw new ArgumentException("Unknown object id.", "id");

            switch (id)
            {
                case CtrObj.Custom8003Object:
                case CtrObj.Custom8004Object:
                    byte status = GetStatusFromArgument(valueParts[1]);
                    bytes = new byte[2];
                    bytes[0] = 0; //qlf
                    bytes[1] = status;
                    break;

                case CtrObj.InboundDataCommunicationParameters:
                    if (valueParts.Length == 1)
                        return GetBytesForCustomAutoconnect(valueParts[0]);
                    return base.FormatValue(id, value);

                default:
                    bytes = base.FormatValue(id, value);
                    break;
            }
            return bytes;
        }

        private byte GetStatusFromArgument(string argument)
        {
            byte retVal = 0xFF;
            if (byte.TryParse(argument, out byte tmpStatus))
            {
                if ((tmpStatus == 0) || (tmpStatus == 1))
                    retVal = tmpStatus;
            }
            else
            {
                switch (argument.ToLower())
                {
                    case "on":
                        retVal = 1;
                        break;

                    case "off":
                        retVal = 0;
                        break;
                }
            }
            return retVal;
        }


        //14-08-2024
        //Gianluca Piga di FAST ci aveva detto che per far chiamare il MODUS ogni due ore 
        //era necessario mettere il valore decimale 130 nel campo p_mese dell'oggetto E.0.1
        //In realtà non è esattamente così.

        //All'inizio messo il valore 0xFFFF nel campo delay. Questo, secondo specifica indica un ritardo random,
        //ed in effetti il meter chiamava ad intervalli random in un intorno delle due ore. Nelle prove avevo
        //riscontrato intervalli di chiamata che andavano dai 48 minuti alle 2 ore e 24 minuti.

        //Poi ho provato a mettere 0x0000 nel campo delay: secondo la specifica indica il ritardo fisso
        //rispetto a OFG. Il meter chiamava con ritardo 0 rispetto all'intervallo di 2 ore e quindi
        //chiamava esattamente ogni 2 ore

        //Ho fatto una terza prova metterdo il valore 0d3600 (1 ora) nel campo delay.
        //Mi aspettavo che il meter chiamasse ogni 3 ore, ed in effetti, la chiamata successiva alla
        //ricezione del comando l'ha fatta dopo 3 ore, ma le altre chiamate le ha fatte dopo due ore.

        //Per essere sicuro di non aver fatto errori ho ripetuto la prova ed ho inviato di nuovo un
        //comando mettendo  0d3600 (1 ora) nel campo delay. Questa volta il meter non ha preso in
        //considerazione il valore di delay ed ha chiamato dopo due ore.

        //Pertanto, non è ben chiaro quanto il valore di delay influisca effettivamente sull'intervallo
        //di chiamata. Non può essere usato per impostare intervalli diversi dalle due ore, quindi lo 
        //imposto sempre a zero.
        private byte[] GetBytesForCustomAutoconnect(string argument)
        {
            byte value;
            if (!byte.TryParse(argument, out value))
            {
                LoggerManager.Error($"Wrong argument {argument} for custom Modus command");
                return null;
            }

            byte[] bytes = new byte[1 + 5];
            bytes[0] = 0;//qlf
            bytes[1] = value; //p_mese
            //Se metto 0xFF e 0xFF chiama con un intervallo random in un intorno delle due ore. 
            //bytes[2] = 0xFF;
            //bytes[3] = 0xFF;

            //Se metto 0x00 0x00 chiama ogni due ore.
            bytes[2] = 0x00;
            bytes[3] = 0x00;

            //Metodo (0:Seriale 1:Ciclico): metto SERIALE da codice Come suggerito a voce da Piga.
            bytes[4] = 0;

            //Numero di tentativi: metto 3 da codice
            bytes[5] = 3;

            return bytes;
        }
    }
}
