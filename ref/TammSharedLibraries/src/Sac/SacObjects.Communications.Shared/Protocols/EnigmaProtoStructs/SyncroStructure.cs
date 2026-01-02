using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SharedDataStore;
using System;
using System.IO;
using System.Linq;
using System.Text;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class SyncroStructure : EnigmaStructure
    {
        byte qualifier;
        string AuthorityCode;
        byte EndOfMetrologicDay;
        ushort DelayModemBeforeStart;
        byte LastGSMLevel;
        byte[] ReadingsStatus = new byte[18];
        uint DeviceDateTime;   // UTC drone  Data.zip per il Next
        public string SerialNumber;
        uint Battery1;  //l’oggetto assume un significato differente da un dispositivo a un altro???? e quindi?
        uint Battery2;
        byte[] unused = new byte[7];
        byte CurrentStatus;
        byte MeterAttribute;
        byte ShuntInterno;
        byte ShuntEsterno;
        ushort Diagnostic;
        byte[] GeoLat = new byte[3];
        byte[] GeoLong = new byte[4];
        byte[] CustomerCode;                       //FAMIGLIA NXT : QUESTO CAMPO NON E’ IMPLEMENTATO IN TUTTI I DISPOSITIVI
        byte[] ReadingStatusCH10 = new byte[2];  //FAMIGLIA NXT : QUESTO CAMPO NON E’ IMPLEMENTATO IN TUTTI I DISPOSITIVI


        public SyncroStructure(EnigmaDeviceType devType) : base(EnigmaStructID.SyncroStruct, devType)
        {
        }

        //Promemoria:
        //Dobbiamo ricordarci di aggiungere nella StrategyResult due informazioni
        //che non arrivano dal device ma sono necessarie nel DB 

        //Se la cartolina è ricevuta tramite comunicazione GPRS; 
        //    sr.BusinessCard.ReceivingMode = "GPRS";
        //    sr.BusinessCard.DEV_ANSWER = BusinessCardInfo.BUSINESS_CARD_ANSWER.ACK;

        //Se invece è ricevuta tramite comunicazione SMS
        //    sr.BusinessCard.ReceivingMode = "SMS";
        //    sr.BusinessCard.DEV_ANSWER = BusinessCardInfo.BUSINESS_CARD_ANSWER.ND;  // in SMS chi lo mette in ACK??

        public override void ReadFrom(Stream src)
        {

            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            qualifier = (byte)temp;

            AuthorityCode = src.ReadString(25);

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            EndOfMetrologicDay = (byte)temp;

            DelayModemBeforeStart = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            LastGSMLevel = (byte)temp;

            ReadingsStatus = src.ReadBytes(18);

            DeviceDateTime = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            SerialNumber = src.ReadString(8);

            if (deviceType == EnigmaDeviceType.NXT)
            {
                Battery1 = src.ReadUInt(Endianess.Big); //Era ReadBEUInt
                Battery2 = src.ReadUInt(Endianess.Big); //Era ReadBEUInt
            }

            if (deviceType == EnigmaDeviceType.DK)
            {
                temp = src.ReadByte();
                if (temp == -1)
                    throw new EndOfStreamException();
                Battery1 = (byte)temp;

                unused = src.ReadBytes(7, Endianess.Big); //Era ReadBEBytes
                Battery2 = 0;
            }


            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            CurrentStatus = (byte)temp;


            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            MeterAttribute = (byte)temp;

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            ShuntInterno = (byte)temp;

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            ShuntEsterno = (byte)temp;


            Diagnostic = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            GeoLat = src.ReadBytes(3);
            GeoLong = src.ReadBytes(4);

            try
            {
                CustomerCode = src.ReadBytes(4);
                ReadingStatusCH10 = src.ReadBytes(2);
            }
            catch (EndOfStreamException)
            {
                //optional field
            }
        }

        public override void WriteTo(Stream dst)
        {
            dst.WriteByte(qualifier);
            dst.WriteString(25, AuthorityCode);
            dst.WriteByte(EndOfMetrologicDay);
            dst.WriteUShort(DelayModemBeforeStart, Endianess.Big); //Era WriteBEUShort

            dst.WriteByte(LastGSMLevel);
            dst.WriteBytes(ReadingsStatus, 18);
            dst.WriteUInt(DeviceDateTime, Endianess.Big); //Era WriteBEUInt
            dst.WriteString(8, SerialNumber);

            if (deviceType == EnigmaDeviceType.NXT)
            {
                dst.WriteUInt(Battery1, Endianess.Big); //Era WriteBEUInt
                dst.WriteUInt(Battery2, Endianess.Big); //Era WriteBEUInt
            }

            if (deviceType == EnigmaDeviceType.DK)
            {
                dst.WriteByte((byte)Battery1);
                unused = new byte[7];
                dst.WriteBytes(unused, 7);
            }


            dst.WriteByte(CurrentStatus);
            dst.WriteByte(MeterAttribute);
            dst.WriteByte(ShuntInterno);
            dst.WriteByte(ShuntEsterno);
            dst.WriteUShort(Diagnostic, Endianess.Big); //Era WriteBEUShort

            dst.WriteBytes(GeoLat, 3);
            dst.WriteBytes(GeoLong, 4);

            dst.WriteBytes(CustomerCode, 4);        //FAMIGLIA NXT : QUESTO CAMPO NON E’ IMPLEMENTATO IN TUTTI I DISPOSITIVI
            dst.WriteBytes(ReadingStatusCH10, 2);    //FAMIGLIA NXT : QUESTO CAMPO NON E’ IMPLEMENTATO IN TUTTI I DISPOSITIVI

        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            if (sr.BusinessCard == null)
                sr.BusinessCard = new BusinessCardInfo();

            sr.BusinessCard.ReceivingTime = DateTime.Now;

            sr.BusinessCard.AEEGCode = string.IsNullOrEmpty(AuthorityCode) ? string.Empty : AuthorityCode.Replace('\0', ' ').Trim();
            sr.BusinessCard.EndOfMetrologicDay = EndOfMetrologicDay;

            sr.MeterInfo.RadioSignal1 = EnigmaDataManager.ExtractGsmLevelIndbm(LastGSMLevel, deviceType);

            ExtractReading(ReadingsStatus, sr);

            sr.BusinessCard.DeviceDateTime = EnigmaProtocol.ConvertSecondsToDateTime(DeviceDateTime, deviceType) ?? DateTime.MinValue;
            // Per il Next è l'ora zip contenente l'ora dispositivo (UTC+2 se DST=1 e TMZ=1)
            if (deviceType == EnigmaDeviceType.NXT)
            {
                sr.MeterInfo.BatteryCorrector = Battery1 / 3600;  // informazioni prese dalla vecchia implementazione del protocollo
                sr.MeterInfo.BatteryDataLogger = Battery2 / 3600;
            }
            else
            {
                //In una telefonata del 31-01-2018 Igor mi ha detto che questa, nel Drone, è la percentuale di batteria RIMANENTE.
                //Mi ha anche detto che una batteria dura 8 anni, (in realtà sono 3) quindi, facendo la dovuta proporzione, posso 
                //ricavare il tempo di vita rimanente della batteria espresso in ore.
                //Invece nella struttura Diagnostica 0x61 c'è il valore percentuale di batteria CONSUMATA.
                //sr.MeterInfo.BatteryCharge2 = Battery1;
                ExtractBattery1DK(sr);
            }

            //Array.Reverse(SerialNumber);
            //sr.BusinessCard.SerialNumber = Encoding.ASCII.GetString(SerialNumber).Replace('\0', ' ').Trim();  //migliorare l'eliminazione di caratteri non ascii
            sr.BusinessCard.SerialNumber = string.IsNullOrEmpty(SerialNumber) ? string.Empty : SerialNumber.Replace('\0', ' ').Trim();
            sr.CurrentDeviceConfiguration.SerialNumber = sr.BusinessCard.SerialNumber;

            //Qui ho una informazione ridondante: conosco il device type perchè è noto ad ogni struttura di comunicazione, 
            //ma allo stesso tempo posso ricavarlo dalla matricola del device. Ricavo il device type dalla matricola e 
            //verifico che sia uguale a quello che è stato passato alla struttura
            EnigmaDeviceType currDeviceType;
            if (!EnigmaDataManager.GetDeviceTypeFromDeviceID(sr.BusinessCard.SerialNumber, out currDeviceType))
            {
                throw new Exception("Cannot identify device type)");
            }

            if (currDeviceType != deviceType)
                throw new Exception(string.Format("Device type mismatch: for device {0} of type {1}", sr.BusinessCard.SerialNumber, currDeviceType.ToString()));
            ((EnigmaDeviceConfiguration)sr.CurrentDeviceConfiguration).deviceType = currDeviceType;


            if (currDeviceType == EnigmaDeviceType.NXT)
            {
                sr.BusinessCard.DeviceMaker = Costruttore.FIORENTINI_NEXT;
            }
            else if (currDeviceType == EnigmaDeviceType.DK)
            {
                sr.BusinessCard.DeviceMaker = Costruttore.FIORENTINI_DK;
            }
            else
            {
                throw new Exception("Invalod device type)");
            }

            sr.CurrentDeviceConfiguration.DeviceStatus = CurrentStatus;
            if (deviceType == EnigmaDeviceType.NXT)
            {
                //Nel Next considero MeterAttribute come un carattere. Lo converto ad un numero.
                sr.BusinessCard.Attribute = MeterAttribute == 0 ? 0 : Convert.ToUInt32(MeterAttribute - '0');
            }
            else
            {
                //Nel Drone considero MeterAttribute come un byte. che va da 0 a 255;
                sr.BusinessCard.Attribute = MeterAttribute;
            }

            if (deviceType == EnigmaDeviceType.NXT)
            {
                sr.BusinessCard.Shunt1 = ShuntInterno == 0 ? 0 : Convert.ToUInt32(ShuntInterno - '0');
            }
            else
            {
                //Nel Drone considero ShuntInterno come un byte. che va da 0 a 255;
                sr.BusinessCard.Shunt1 = ShuntInterno;
            }

            if (deviceType == EnigmaDeviceType.NXT)
            {
                sr.BusinessCard.Shunt2 = ShuntEsterno == 0 ? 0 : Convert.ToUInt32(ShuntEsterno - '0');
            }
            else
            {
                //Nel Drone considero ShuntEsterno come un byte. che va da 0 a 255;
                sr.BusinessCard.Shunt2 = ShuntEsterno;
            }

            //Metto la diagnostica anche nel campo AUX in modo che poi, alla chiamata successiva, possa ritrovarmela nel campo AUX di anagrafica
            sr.CurrentDeviceConfiguration.Address = Diagnostic.ToString();
            sr.AUX = sr.CurrentDeviceConfiguration.Address;
            //La diagnostica è presente nella DiagnosticStruct e nella SyncroStruct ed in molte chiamate chiedo ed estraggo ambedue le strutture.
            //Per non fare una diagnostica doppia o degli eventi doppi estraggo la diagnostica e creo gli eventi solo se non sono già presenti nella StrategyResult
            if (sr.DiagnosticInformation.Count == 0)
                sr.BusinessCard.DiagnosticInformation = DataManagers.EnigmaDataManager.ExtractDiag(Diagnostic, deviceType);
            if (sr.Events.Count == 0)
                DataManagers.EnigmaDataManager.ExtractEventsFromDiag(Diagnostic, sr.InternalInfo.DiagnosticaRidotta, sr.Events, deviceType);

            sr.BusinessCard.Latitude = ConvertDegreeAngleToDouble(GeoLat);
            sr.BusinessCard.Longitude = ConvertDegreeAngleToDouble(GeoLong);
            sr.BusinessCard.CustomerCode = ExtractCustomerCode(CustomerCode);

            return true;
        }

        private double ConvertDegreeAngleToDouble(byte[] geo)
        {
            // Es 2D1000 00090D00 =>  N 45° 16' 00''     E 9° 13' 00''

            double degrees;
            double minutes;
            double seconds;

            if (geo.Length == 3)
            {  //Latitudine
                minutes = Convert.ToDouble(geo[1]);
                seconds = Convert.ToDouble(geo[2]);
                degrees = Convert.ToDouble(geo[0]);
                if (degrees > 0x80)
                {
                    degrees = 256 - degrees;
                    return -(degrees + (minutes / 60) + (seconds / 3600));
                }
            }
            else
            {   //Longitudine

                minutes = Convert.ToDouble(geo[2]);
                seconds = Convert.ToDouble(geo[3]);
                degrees = Convert.ToDouble(geo[0] * 256 + geo[1]);
                if (degrees > 0x8000)
                {
                    degrees = 65536 - degrees;
                    return -(degrees + (minutes / 60) + (seconds / 3600));
                }
            }
            return degrees + (minutes / 60) + (seconds / 3600);
        }

        private void ExtractReading(byte[] src, IStrategyResult sr)
        {
            Single x;
            x = MinifloatHelper.HalfToSinglePrecision(src, 0);
            if (!Single.IsNaN(x))
            {
                sr.BusinessCard.V1 = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(src, 2);
            if (!Single.IsNaN(x))
            {
                sr.BusinessCard.V2 = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(src, 4);
            if (!Single.IsNaN(x))
            {
                sr.BusinessCard.V3 = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(src, 6);
            if (!Single.IsNaN(x))
            {
                sr.BusinessCard.V4 = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(src, 8);
            if (!Single.IsNaN(x))
            {
                sr.BusinessCard.V5 = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(src, 10);
            if (!Single.IsNaN(x))
            {
                sr.BusinessCard.V6 = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(src, 12);
            if (!Single.IsNaN(x))
            {
                sr.BusinessCard.V7 = x;
            }
            x = MinifloatHelper.HalfToSinglePrecision(src, 14);
            if (!Single.IsNaN(x))
            {
                sr.BusinessCard.V8 = x;
            }
        }

        //Messo public per il metodo di test
        public string ExtractCustomerCode(byte[] customerCode)
        {
            string retVal = "0000";

            //Controllo inutile: l'array deriva dalla readFrom ed è sempre di 4 bytes
            if (customerCode.Length != 4)
                return retVal;

            uint tmpUi = UintHelper.ByteArrToUInt(customerCode, 0, 4);
            if ((tmpUi == 0xFFFFFFFF) || (tmpUi == 0))
                return retVal;

            //Accetto solo cifre e lettere
            if (customerCode.Where(b => (!((b > 47 && b < 58) ||
                                          (b > 64 && b < 91) ||
                                          (b >= 96 && b < 123)))).ToArray().Length > 0)
                return retVal;

            string tmpString = Encoding.ASCII.GetString(customerCode);
            if (!tmpString.Contains('?'))
                retVal = tmpString;

            return retVal;
        }

        public void ExtractBattery1DK(IStrategyResult sr)
        {
            //In una telefonata del 31-01-2018 Igor mi ha detto che questa, nel Drone, è la percentuale di batteria RIMANENTE.
            //Mi ha anche detto che una batteria dura 8 anni, (in realtà sono 3) quindi, facendo la dovuta proporzione, posso 
            //ricavare il tempo di vita rimanente della batteria espresso in ore.
            if (deviceType == EnigmaDeviceType.DK)
            {
                uint totalHours = 26280;  //3 anni

                if (Battery1 > 100)
                    throw new Exception($"Invalid value {Battery1} for remaining battery percentage");

                //Prima moltiplico e poi divido: in questo modo riduco le approssimazioni dovute alla divisione.
                //Posso farlo perchè il massimo numero di ore rimanenti, quello che ho quando la batteria è 
                //totalmente carica, moltiplicato per 100 rientra abbondantemente nel range degli uint e dei double.
                sr.MeterInfo.BatteryCorrector = (uint)(((double)totalHours * 100) / (double)Battery1);
            }
        }
    }
}