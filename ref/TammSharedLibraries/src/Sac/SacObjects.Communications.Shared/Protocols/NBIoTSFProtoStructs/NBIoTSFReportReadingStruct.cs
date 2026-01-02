using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    //La composizione del pacchetto descritta qui deriva da un pacchetto vero inviato dal device
    //313830333034323630303030303130303030303030303030  LDN
    //01 report type manuale
    //61 external battery voltage
    //80 internal battery charge
    //DDFDFFFF
    //2C010000
    //1F
    //02 Operating mode
    //0402 Firmware version 0402
    //01 Configure version number
    //08 numero di records
    //201B4B5B 90999909 00100000 55AA
    //30294B5B 90999909 00100000 55AA
    //40374B5B 90999909 00100000 55AA
    //50454B5B 90999909 00100000 55AA
    //60534B5B 90999909 00100000 55AA
    //70614B5B 90999909 00100000 55AA
    //806F4B5B 90999909 00100000 55AA
    //424FD169 90999909 00000000 9600

    public class NBIoTSFReportReadingStruct : NBIoTSFStruct
    {
        private uint dataTimeStampSeconds;
        public DateTime dataTimeStamp;   //Pubblico per la creazione del pacchetto di ACK

        private string LDN;
        private byte protocolVersion; //se 0 la versione firmware è su 2 bytes sevale 1 è su 4 bytes
        private byte fwVersionLen = 2;
        private byte reportType;
        private byte extBatteryVoltage;
        private byte intBatteryPercCharge;
        private int rsrp;
        private int snr;
        private byte csq;
        private byte ecl;
        private byte operatingMode;
        private byte[] firmwareVersion;
        private byte configVersionNumber;
        private NBIoTSFRecords records;

        private DateTime dataTimeForDisplacement;

        #region per l'invio
        public NBIoTSFReportReadingStruct() : base(NBIoTSFObjId.ReportReading)
        {
        }

        protected override void writeOnStream()
        {
            dataTimeStampSeconds = EpochLibrary.Unix.FromDateTime(dataTimeStamp);
            byte[] timeBa = BitConverter.GetBytes(dataTimeStampSeconds);
            structMs.Write(timeBa, 0, timeBa.Length);
        }

        #endregion

        #region per la ricezione

        public NBIoTSFReportReadingStruct(byte[] completePacket) : base(completePacket)
        {
            dataTimeForDisplacement = DateTime.Now;

            uint index = NBIoTSFGeneralPacket.dataStartIndex;
            LDN = Encoding.ASCII.GetString(completePacket, (int)index, 23);
            index += 23;

            protocolVersion = completePacket[index++];
            if (protocolVersion != 0)
                fwVersionLen = 4;

            reportType = completePacket[index++];

            extBatteryVoltage = completePacket[index++];

            intBatteryPercCharge = completePacket[index++];

            rsrp = BitConverter.ToInt32(completePacket, (int)index);
            index += 4;

            snr = BitConverter.ToInt32(completePacket, (int)index);
            index += 4;

            csq = completePacket[index++];

            ecl = completePacket[index++];

            operatingMode = completePacket[index++];

            firmwareVersion = new byte[fwVersionLen];
            Array.Copy(completePacket, index, firmwareVersion, 0, fwVersionLen);
            index += fwVersionLen;

            configVersionNumber = completePacket[index++];

            records = new NBIoTSFRecords(completePacket, index);
        }


        public override bool ExtractData(IStrategyResult sr)
        {
            //Aggiungo il serial number
            sr.CurrentDeviceConfiguration.SerialNumber = LDN.Replace('\0', ' ').Trim();

            //Aggiungo le batterie
            sr.MeterInfo.BatteryVoltage2 = (double)NBIoTSFDataManager.bcdByteToByte(extBatteryVoltage) / 10;
            sr.MeterInfo.BatteryDataLogger = NBIoTSFDataManager.bcdByteToByte(intBatteryPercCharge);

            //Aggiungo il segnale GSM
            sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertCSQ(csq);

            //Aggiungo lo stato
            sr.CurrentDeviceConfiguration.DeviceStatus = operatingMode;

            //Aggiungo la versione firmware
            sr.MeterInfo.VF = NBIoTSFDataManager.ExtractFWVersion(firmwareVersion);

            //Nell'MDM il Tot_Vb_h non c'è. Uso il Tot_Vb
            bool retVal = records.ExtractAsMeterReading(sr, OutType.Tot_Vb);

            //Prendo il più recente dei totalizzatori e lo metto nel config per poterlo usare per calcolare il comando di prepagato.
            updateConfigInfo(sr);

            return retVal;
        }

        //Credo di poter buttare questo metodo che si basa su una ipotesi sbagliata.
        //Nella documentazione si dice che il primo campione è istantaneo. Nel pacchetto vero non è così, e in una 
        //email del 24/10/2018 05:26 Henry Louise dice che il campione non è istantaneo. Perciò per estrarre i record
        //chiamo il metodo records.ExtractAsMeterReading.
        private bool recordsExtract(IStrategyResult sr)
        {
            if (records == null)
                return true;

            NBIoTSFRecord[] recordsArray = records.getRecordsArray();

            if ((recordsArray == null) || (recordsArray.Length == 0))
                return true;

            try
            {
                //Devo estrarre il primo record come un istantaneo. 
                NBIoTSFDataManager.extractRecordToMeterReading(sr, recordsArray[0], OutType.Tot_Vb);
                NBIoTSFDataManager.updateClockDisplacement(sr, recordsArray[0], dataTimeForDisplacement);

                //Estraggo tutti gli altri come Tot_Vb_h.
                //Nell'MDM il Tot_Vb_h non c'è. Uso il Tot_Vb
                for (int i = 1; i < recordsArray.Length; i++)
                    NBIoTSFDataManager.extractRecordToMeterReading(sr, recordsArray[0], OutType.Tot_Vb); //Nell'MDM il Tot_Vb_h non c'è. Uso il Tot_Vb
            }
            catch
            {
                return false;
            }
            return true;
        }

        private void updateConfigInfo(IStrategyResult sr)
        {
            DateTime maxTimestamp = sr.Readings.Where(l => l.PhysicalQuantity == OutType.Tot_Vb).Max(ll => ll.Timestamp);
            MeterReading mr = sr.Readings.Where(l => l.PhysicalQuantity == OutType.Tot_Vb && l.Timestamp == maxTimestamp).First();

            if (mr.Value.HasValue)
            {
                if (sr.CurrentDeviceConfiguration.PrePayment == null)
                    sr.CurrentDeviceConfiguration.PrePayment = new PrePaymentGroup();

                sr.CurrentDeviceConfiguration.PrePayment.totTimeStamp = mr.Timestamp;
                sr.CurrentDeviceConfiguration.PrePayment.lastTotalizer = (double)mr.Value;
            }
        }

        #endregion
    }
}
