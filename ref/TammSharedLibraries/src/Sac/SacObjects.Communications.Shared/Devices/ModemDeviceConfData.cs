using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Devices
{
    public class ModemDeviceConfData : DeviceBaseConfData
    {
        public readonly string COMport;
        public string phone_number { get; protected set; }
        public string SMS_center { get; protected set; }
        public string PIN { get; protected set; }
        public int portSpeed { get; protected set; }
        public string sInitString { get; protected set; }  //Stringa inserita per permettere di inviare comandi di inizializzazione al modem
        public string sDISCO { get; protected set; }       //Identifica il distributore (o lista di distributori) a cui è dedicato il modem
        public bool bEnableOutbound { get; protected set; }

        public ModemDeviceConfData(string key)
        {
            this.COMport = key;
        }
        public bool DecodeParams(string config)
        {
            string[] values = config.Split(';').Select(t => t.Trim()).ToArray();
            LoggerManager.Debug($"[{COMport}] - Parameters found: {values.Length}");

            try
            {
                sInitString = string.Empty;
                sDISCO = string.Empty;
                bEnableOutbound = true;

                PIN = values[0];
                phone_number = values[1];
                SMS_center = values[2];
                portSpeed = int.Parse(values[3]);

                switch (values.Length)
                {
                    case 4:
                        //Mancano i 3 parametri opzionali
                        bEnableOutbound = true;
                        break;
                    case 5:
                        //C'è uno solo dei 3 parametri opzionali. 
                        //Non puo' essere sLimitation perchè quello è presente (non obbligatoriamente) solo se è presente anche sInitString
                        //Puo' essere solo sInitstring o sDISCO. Se è sInitString inizia per "AT" o per "at"
                        bEnableOutbound = true; //Questo è certo.
                        if (values[4].ToLower().StartsWith("at"))
                            sInitString = values[4];                    //si tratta del parametro sInitString
                        else
                            sDISCO = values[4];                         //si tratta del parametro sDisco
                        break;
                    case 6:
                        //Ci sono 2 dei 3 parametri opzionali.  Il primo di sicuro è il comando di inizializzazione modem.
                        //Il secondo puo' essere sLimitation o sDISCO.
                        sInitString = values[4];
                        if ((values[5].ToLower() == "true") || (values[5].ToLower() == "false"))
                            bEnableOutbound = bool.Parse(values[5]);    //si tratta del parametro sLimitation
                        else
                            sDISCO = values[5];                         //si tratta del parametro sDisco
                        break;
                    case 7:
                        //Ci sono tutti e tre i parametri opzionali.
                        sInitString = values[4];
                        bEnableOutbound = bool.Parse(values[5]);
                        sDISCO = values[6];
                        break;
                    default:
                        return false;
                }
            }
            catch(Exception)
            {
                LoggerManager.Error($"[{COMport}] - Wrong configuration parameters for outbound modem");
                portSpeed = 9600;
                return false;
            }
            LoggerManager.Debug($"[{COMport}] - Modem configuration: sInitString='{sInitString}', sLimitation='{bEnableOutbound}', sDISCO='{sDISCO}'");
            return true;
        }
    }
}