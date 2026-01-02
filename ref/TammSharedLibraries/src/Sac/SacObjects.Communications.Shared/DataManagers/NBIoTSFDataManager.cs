using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.DataManagers
{
    //Questo dataManager e quello di Enigma sono molto simili. Hanno molti metodi in comune ed uno è
    //uguale nelle due classi. Porei fare una gerarchia di dataManage "Shared". Per non tirare dentro 
    //tutti i vecchi DataManager

    //Qui non derivo da BaseDataManager altrimenti dovrei includere tutto nella 
    //SharedLibrary. Eventualmente facciamo una gerarchia a parte
    public class NBIoTSFDataManager
    {
        public TimeZoneHelper BaseTime;

        public NBIoTSFDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            if ((ofgc < 0) || (ofgc > 23))
            {
                throw new ArgumentOutOfRangeException(string.Format("OFG {0} is out of range", ofgc));
            }
            createBaseTimeZoneHelper(ofgc, remoteZoneCode, deviceZoneCode);
        }

        protected void createBaseTimeZoneHelper(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            TimeSpan ofgSpan = new TimeSpan(ofgc, 0, 0);
            BaseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, deviceZoneCode);
        }

        #region diagnostica

        static MeterDiag?[] DiagnosticaNBIoTSF = {
                MeterDiag.Disallineamento_clock,    //Synk
                MeterDiag.Registro_eventi_pieno,    //Logbook full //è il registro delle misure o degli eventi?
                MeterDiag.Registro_eventi_90,       //Logbook Memory level anomalies //è il registro delle misure o degli eventi?
                MeterDiag.Allarme_hardware,         //Dead meter
                MeterDiag.Errore_attuazione,        //Meter error
                MeterDiag.Allarme_non_gestito,      //Overdraft (scoperto)
                MeterDiag.Allarme_hardware_SD,      //Second-level memory anomaly
                MeterDiag.Stato_non_previsto,       //Meter's state error

                MeterDiag.Low_battery,              //Lower internal voltage
                MeterDiag.Low_battery,              //Lowest internal voltage
                MeterDiag.Allarme_non_gestito,      //Anti-temper
                MeterDiag.Allarme_non_gestito,      //DST enable
                MeterDiag.Errore_valvola_bloccata,  //Valve failure
                MeterDiag.Allarme_non_gestito,      //Time updating
                MeterDiag.Allarme_non_gestito,      //
                MeterDiag.Allarme_non_gestito,      //

                MeterDiag.Guasto_alimentazione,     //Lower external voltage
                MeterDiag.Allarme_non_gestito,      //
                MeterDiag.Guasto_alimentazione,     //Lowest external voltage
                MeterDiag.Allarme_non_gestito,      //balance is not enough
                MeterDiag.Flusso_inverso,           //Flow  exception
                MeterDiag.Allarme_non_gestito,      //
                MeterDiag.Allarme_non_gestito,      //Strong magnetic (SAM)
                MeterDiag.Allarme_non_gestito,      //

                MeterDiag.Errore_valvola_bloccata,  //Valve exception
                MeterDiag.Allarme_non_gestito,      //
                MeterDiag.Allarme_non_gestito,      //
                MeterDiag.Allarme_non_gestito,      //
                MeterDiag.Allarme_non_gestito,      //
                MeterDiag.Allarme_non_gestito,      //
                MeterDiag.Allarme_non_gestito,      //
                MeterDiag.Allarme_non_gestito,      //
        };

        public static List<MeterDiag> ExtractDiag(uint diag)
        {
            return StringBitHelper.BitmappedFlagsToList(diag, DiagnosticaNBIoTSF);
        }

        #endregion


        #region validità del campione su base diagnostica

        private static NBIoTSFDiagFlags[] invalidityFlags = new NBIoTSFDiagFlags[] 
        {
            NBIoTSFDiagFlags.LogbookMemAnomaly, NBIoTSFDiagFlags.DeadMeter, NBIoTSFDiagFlags.MeterError, NBIoTSFDiagFlags.MeterStateError, NBIoTSFDiagFlags.AntiTamper, NBIoTSFDiagFlags.StrongMagnetic
        };
        public static ValidityCheck getSampleValidity(uint diag)
        {
            foreach(NBIoTSFDiagFlags flag in invalidityFlags)
            {
                if ((diag & (uint)flag) > 0)
                    return ValidityCheck.Invalid;
            }
            return ValidityCheck.Ok;
        }

        #endregion


        #region estrazioni 

        public static void extractRecordToMeterReading(IStrategyResult sr, Protocols.NBIoTSFProtoStructs.NBIoTSFRecord record, OutType oType)
        {
            ValidityCheck check;
            DateTime timeStamp;

            check = record.recordValidity;
            timeStamp = record.recordTimeStamp;

            //Aggiungo la lettura per il totalizzatore
            MeterReading mr = new MeterReading();
            mr.PhysicalQuantity = oType;
            mr.Value = record.recordValue;
            mr.Check = check;
            mr.Timestamp = timeStamp;
            sr.Readings.Add(mr);


            //Aggiungo la lettura per la temperatura
            mr = new MeterReading();
            mr.PhysicalQuantity = OutType.T;
            mr.Value = record.celsiusTemp / 10 + 273;
            mr.Check = check;
            mr.Timestamp = timeStamp;
            sr.Readings.Add(mr);
        }

        public static void updateClockDisplacement(IStrategyResult sr, Protocols.NBIoTSFProtoStructs.NBIoTSFRecord record, DateTime dataTimeForDisplacement)
        {
            DateTime timeStamp;

            timeStamp = record.recordTimeStamp;
            sr.MeterInfo.ClockDisplacement = (timeStamp - dataTimeForDisplacement).TotalSeconds;
        }


        public static string ExtractFWVersion(byte[] fwVersion)
        {
            string strFw = string.Empty;
            for (int i = fwVersion.Length - 1; i >= 0; i--)
            {
                strFw = strFw + fwVersion[i].ToString();
                if (i != 0)
                    strFw = strFw + ".";
            }
            return strFw;
        }

        #endregion

        //Per adesso metto qui questi metodi. Dovrò spostare il BCDHelper negli sharedHelpers ed usare lui
        #region BCDHelper
        public static uint bcdArrayToUint(byte[] bcdBytes)
        {
            uint result = 0;
            foreach (byte bcd in bcdBytes)
            {
                result *= 100;
                result += (uint)(10 * (bcd >> 4));
                result += (uint)(bcd & 0xF);
            }

            return result;
        }

        public static uint bcdArrayToUint(byte[] bcdBytes, uint off, uint nByte)
        {
            uint result = 0;
            for (uint i = off; i < off + nByte; i++)
            {
                result *= 100;
                result += (uint)(10 * (bcdBytes[i] >> 4));
                result += (uint)(bcdBytes[i] & 0xF);
            }

            return result;
        }

        public static uint bcdArrayToUintAndSwap(byte[] bcdBytes, uint off, uint nByte)
        {
            uint result = 0;
            for (int i = (int)(off + nByte); i > off; i--)
            {
                result *= 100;
                result += (uint)(10 * (bcdBytes[i -1] >> 4));
                result += (uint)(bcdBytes[i -1] & 0xF);
            }

            return result;
        }

        public static byte bcdByteToByte(byte bcdByte)
        {
            byte result = (byte)(10 * (bcdByte >> 4));
            result += (byte)(bcdByte & 0xF);
            return result;
        }

        public static byte[] uintToBcdArray(uint uintVal)
        {
            uint tmp = uintVal;
            int ncifre = 1;
            byte cifra;
            while (tmp > 10)
            {
                tmp = tmp / 10;
                ncifre++;
            }
            int nbytes = ncifre % 2 == 0 ? ncifre / 2 : ncifre / 2 + 1;

            byte[] bytes = new byte[nbytes];
            for (int i = 0; i < ncifre; i++)
            {
                cifra = (byte)(uintVal % 10);
                if (i % 2 != 0)
                {
                    cifra = ((byte)(cifra << 4));
                }
                bytes[i / 2] = (byte)(bytes[i / 2] | cifra);
                uintVal = uintVal / 10;
            }
            return bytes;
        }

        public static byte[] uintToBcdArrayAndSwap(uint uintVal)
        {
            uint tmp = uintVal;
            int ncifre = 1;
            byte cifra;
            while (tmp > 10)
            {
                tmp = tmp / 10;
                ncifre++;
            }
            int nbytes = ncifre % 2 == 0 ? ncifre / 2 : ncifre / 2 + 1;

            byte[] bytes = new byte[nbytes];
            for (int i = 0; i < ncifre; i++)
            {
                cifra = (byte)(uintVal % 10);
                if (i % 2 != 0)
                {
                    cifra = ((byte)(cifra << 4));
                }
                bytes[nbytes - 1 - i / 2] = (byte)(bytes[nbytes - 1 - i / 2] | cifra);
                uintVal = uintVal / 10;
            }
            return bytes;
        }
        #endregion

    }

    public enum NBIoTSFDiagFlags : uint
    {
        ClockSynk =         0x00000001,
        LogbookFull =       0x00000002,
        LogbookMemAnomaly = 0x00000004,
        DeadMeter =         0x00000008,
        MeterError =        0x00000010,
        Overdraft =         0x00000020,
        SecondLevelMemAnomaly = 0x00000040,
        MeterStateError =   0x00000080,

        LowerInternalVoltage =  0x00000100,
        LowestInternalVoltage = 0x00000200,
        AntiTamper =        0x00000400,
        DSTEnable =         0x00000800,
        ValveFailure =      0x00001000,
        TimeUpdating =      0x00002000,
        //                  0x00004000
        //                  0x00008000

        LowerExternalVoltage =  0x00010000,
        //                      0x00020000
        LowestExternalVoltage = 0x00040000,
        NotEnoughBalance =      0x00080000,
        FlowException =         0x00100000,
        //                      0x00200000
        StrongMagnetic =        0x00400000,
        //                      0x00800000
        
        ValveException =        0x01000000,
    }
}
