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
    public class NBIoTSFReportRegistrationStruct : NBIoTSFStruct
    {
        private uint dataTimeStampSeconds;
        public DateTime dataTimeStamp;   //Pubblico per la creazione del pacchetto di ACK
        private DateTime dataTimeForDisplacement;
        private string LDN;
        private string ICCID;
        private byte protocolVersion;  //se 0 la versione firmware è su 2 bytes sevale 1 è su 4 bytes
        private byte fwVersionLen = 2;
        private string telNum;
        private uint gasConsumption;
        private uint systemStatus;
        private byte extBatteryVoltage;
        private byte intBatteryPercCharge;
        private int rsrp;
        private int snr;
        private byte csq;
        private byte ecl;
        private byte operatingMode;
        private byte[] firmwareVersion;
        private byte configVersionNumber;

        
        #region per l'invio
        public NBIoTSFReportRegistrationStruct() : base(NBIoTSFObjId.ReportRegistration)
        {
        }

        protected override void writeOnStream()
        {
            dataTimeStampSeconds = EpochLibrary.Unix.FromDateTime(dataTimeStamp);
            //byte[] timeBa = BitConverter.GetBytes(UintHelper.SwapUint(dataTimeStampSeconds));
            byte[] timeBa = BitConverter.GetBytes(dataTimeStampSeconds);
            structMs.Write(timeBa, 0, timeBa.Length);
        }

        #endregion

        #region per la ricezione

        public NBIoTSFReportRegistrationStruct(byte[] completePacket) : base(completePacket)
        {
            int index = (int)NBIoTSFGeneralPacket.dataStartIndex;
            dataTimeStampSeconds = BitConverter.ToUInt32(completePacket, index);

            dataTimeStamp = EpochLibrary.Unix.ToDateTime(dataTimeStampSeconds);
            dataTimeForDisplacement = DateTime.Now;
            index += 4;

            LDN = Encoding.ASCII.GetString(completePacket, index, 23);
            index += 23;

            protocolVersion = completePacket[index++];
            if (protocolVersion != 0)
                fwVersionLen = 4;

            ICCID = Encoding.ASCII.GetString(completePacket, index, 20);
            index += 20;

            telNum = Encoding.ASCII.GetString(completePacket, index, 11);
            index += 11;

            gasConsumption = NBIoTSFDataManager.bcdArrayToUintAndSwap(completePacket, (uint)index, 4);
            index += 4;

            systemStatus = UintHelper.ByteArrToUInt(completePacket, (uint)index, 4);
            index += 4;

            extBatteryVoltage = completePacket[index++];

            intBatteryPercCharge = completePacket[index++];

            rsrp = BitConverter.ToInt32(completePacket, index);
            index += 4;

            snr = BitConverter.ToInt32(completePacket, index);
            index += 4;

            csq = completePacket[index++];

            ecl = completePacket[index++];

            operatingMode = completePacket[index++];

            firmwareVersion = new byte[fwVersionLen];
            Array.Copy(completePacket, index, firmwareVersion, 0, fwVersionLen);
            index += fwVersionLen;

            configVersionNumber = completePacket[index++];
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            //Aggiungo la lettura
            MeterReading mr = new MeterReading();
            mr.PhysicalQuantity = OutType.Tot_Vb;
            mr.Value = (double)gasConsumption / 100; //Ci vuole la divisione per 100?
            mr.Check = NBIoTSFDataManager.getSampleValidity(systemStatus);
            mr.Timestamp = dataTimeStamp;
            sr.Readings.Add(mr);

            //Calcolo il clock displacement, ma qui c'è compreso anche il tempo di transito.
            sr.MeterInfo.ClockDisplacement = (dataTimeStamp - dataTimeForDisplacement).TotalSeconds;

            //Aggiungo il serial number
            sr.CurrentDeviceConfiguration.SerialNumber = LDN.Replace('\0', ' ').Trim();

            //Aggiungo il numero di telefono
            if (sr.CurrentDeviceConfiguration.SimData == null)
                sr.CurrentDeviceConfiguration.SimData = new SIMDataGroup();
            sr.CurrentDeviceConfiguration.SimData.TelephoneNumber = telNum.Replace('\0', ' ').Trim();

            //Aggiungo la diagnostica
            sr.DiagnosticInformation.AddRange(NBIoTSFDataManager.ExtractDiag(systemStatus));

            //Aggiungo le batterie
            sr.MeterInfo.BatteryVoltage2 = (double)NBIoTSFDataManager.bcdByteToByte(extBatteryVoltage) / 10;
            sr.MeterInfo.BatteryDataLogger = NBIoTSFDataManager.bcdByteToByte(intBatteryPercCharge);

            //Aggiungo il segnale GSM
            sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertCSQ(csq);

            //Aggiungo lo stato
            sr.CurrentDeviceConfiguration.DeviceStatus = operatingMode;

            //Aggiungo la versione firmware
            sr.MeterInfo.VF = NBIoTSFDataManager.ExtractFWVersion(firmwareVersion);

            updateConfigInfo(sr);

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
