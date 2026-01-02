using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketSiconiaEf4LoraDataManager : MBusDataManager
    {
        public PacketSiconiaEf4LoraDataManager(string Idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG)
        {
            SetStandardDataRetention(Idtlt, OutType.Tot_Vm_h);
        }

        public override bool EstraiCompactDati(object dataPack, IStrategyResult sr)
        {
            byte[] dataMessage = ((PushMessage)dataPack).Payload;
            byte[] newDataMessage = ComposeBuffer(dataMessage);
            LoggerManager.Debug($"ID {sr.IDTLT} - Trama Composta {StringByteHelper.ByteArrayToString(newDataMessage)}");
            ((PushMessage)dataPack).Payload = newDataMessage;
            return EstraiDati(dataPack, sr);
        }

        protected override void StoreCustomSManufactureString(Drh DataRecordHeader, IStrategyResult sr)
        {
            if (DataRecordHeader.VIB.Id == MBusOutType.NFW)
            {
                byte[] fmw = StringByteHelper.StringToByteArray(DataRecordHeader.DIB.DATA_FIELD.ToString());
                Array.Reverse(fmw);
                sr.MeterInfo.VF = System.Text.Encoding.ASCII.GetString(fmw);
            }
            else
                LoggerManager.Warn($"ID {sr.IDTLT} - Unknown Custom Manufacturer Data Record: " + DataRecordHeader.DIB.DATA_FIELD);
        }

        protected override DateTime SetDateTimeRemoteValue(DateTime timestamp)
        {
            return BaseTime.ConvertUTCToRemoteTime(timestamp);
        }

        #region Compose Buffer Compact Frame

        private static byte[] ComposeBuffer(byte[] buffer)  //  tipi (Beacon, Alarm, Install, Unisntall, Data, Status)
        {
            UInt16 fos = BitConverter.ToUInt16(buffer, 0);
            if (CompactFrameItems.TryGetValue(fos, out HBe[] tmp))
            {
                return GetBufferList(buffer, tmp);
            }
            return new byte[0];
        }

        private static byte[] GetBufferList(byte[] buffer, HBe[] dictionary)
        {
            List<byte> BufferList = buffer.ToList();
            foreach (HBe element in dictionary)
            {
                BufferList.InsertRange(element.Head, element.Body);
            }
            // Remove FOS and FFC
            return BufferList.Skip(4).ToArray();
        }

        class HBe   //Head-Body element
        {
            public int Head { get; private set; }
            public byte[] Body { get; private set; }
            public HBe(int head, byte[] body)
            {
                Head = head;
                Body = body;
            }
        }

        static ReadOnlyDictionary<int, HBe[]> CompactFrameItems = new ReadOnlyDictionary<int, HBe[]>(new Dictionary<int, HBe[]>()
        {
            //Beacon    FOS = 0x28, 0x04
            [1064] = new HBe[]
            {
                new HBe( 4, new byte[] { 0x04, 0xFD, 0X97, 0x1d }),
            },
            //Alarm     FOS = 0xD9, 0x0B
            [3033] = new HBe[]
            {
                new HBe( 4, new byte[] { 0x06, 0x6D } ),
                new HBe(12, new byte[] { 0x0C, 0x93, 0x3A } ),
                new HBe(19, new byte[] { 0x04, 0xFD, 0x97, 0x1D } )
            },
            //Install   FOS = 0x82, 0x5E
            [24194] = new HBe[]
            {
                new HBe( 4, new byte[] { 0x44, 0x6D }),
                new HBe(10, new byte[] { 0x0C, 0x93, 0x3A }),
                new HBe(17, new byte[] { 0x0C, 0x78})
            },
            //Uninstall FOS = 0x65, 0xFA
            [64101] = new HBe[]
            {
                new HBe( 4, new byte[] { 0x44, 0x6D }),
                new HBe(10, new byte[] { 0x0C, 0x93, 0x3A }),
                new HBe(14, new byte[] { 0x0C, 0x78 })
            },
            //Data      FOS = 0xEA, 0x60
            [24810] = new HBe[]
            {
                new HBe( 4, new byte[] { 0x04, 0xFD, 0x97, 0x1D } ),
                new HBe(12, new byte[] { 0x01, 0xFD, 0x1F } ),
                new HBe(16, new byte[] { 0x01, 0xFD, 0X1A } ),
                new HBe(20, new byte[] { 0x44, 0x6D } ),
                new HBe(26, new byte[] { 0x44, 0x93, 0x3A } ),
                new HBe(33, new byte[] { 0x4D, 0x93, 0xBA, 0x13 } )
                //new HeaderChunk() { Head = 33, Body = new byte[] { 0x4D, 0x93, 0x3A, 0x13} },
                //new HeaderChunk() { Head = 37, Body = new byte[] { 0x62, 0x01} }
            },
            //Status    FOS = 0x11, 0x08
            [2065] = new HBe[]
            {
                new HBe( 4, new byte[] { 0x0C, 0x93, 0x3A } ),
                new HBe(11, new byte[] { 0x04, 0xFD, 0x97, 0x1D } ),
                new HBe(19, new byte[] { 0x0A, 0xFD, 0X74 } ),
                new HBe(24, new byte[] { 0x01, 0xFD, 0x1F } ),
                new HBe(28, new byte[] { 0x01, 0xFD, 0x1A } ),
                new HBe(32, new byte[] { 0x01, 0xFD, 0x09 } ),
                new HBe(36, new byte[] { 0x0D, 0xFD, 0x0F, 0x1E } )
            }
        });

        #endregion

        protected override bool CheckDiagnosticValue(Drh[] meterDiagDiagnostic, IStrategyResult sr)
        {
            try
            {
                foreach (var drh in meterDiagDiagnostic)
                {
                    UInt32 sWord = Convert.ToUInt32(drh.DIB.DATA_FIELD);
                    List<MeterDiag> mInsDiag = StringBitHelper.BitmappedFlagsToList(sWord, MeterDiagFromSiconiaLora);
                    sr.DiagnosticInformation = sr.DiagnosticInformation.Union(mInsDiag).ToList();
                    LoggerManager.Debug($"ID {sr.IDTLT} - Add meter diagnostic data of storage: {drh.DIB.STORAGE_NUMBER} : {Convert.ToString(sWord, 2).PadLeft(8, '0')}");
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return true;
        }

        private static readonly MeterDiag?[] MeterDiagFromSiconiaLora = new MeterDiag?[]  // Da Sistemare . Chiedere a Giorgio Blasini
        {
            MeterDiag.Frode_Meccanica,          		    //0  Set in case of meter opening the front cover. 
            MeterDiag.Low_battery,                          //1  Set in case of predicted end of Life Metrological battery < 5% Communication battery < 10% 
            null,    		                                //2  Not used for LoRa model Fixed to 0 
            null,     		                                //3  Not used for LoRa model Fixed to 0 
            MeterDiag.Allarme_hardware, 		            //4  Set in case of checksum error of internal memory, watchdog timer error, stack overflow error 
            null,                        		            //5  Not used for LoRa model Fixed to 0 
            MeterDiag.Frode_Magnetica,     		            //6  Set in case of detecting magnetic manipulation 3 reeds simultaneously closed 
            MeterDiag.Allarme_generico,    		            //7  Fixed to 1 
            MeterDiag.Tentativo_di_accesso_non_autorizzato,                               //8  Unauthorised access attempt Set in case of attempt of non-authorized access via local or remote interface wrong key, wrong counter or wrong password 
            null,                                           //9  Not used for LoRa model  Fixed to 0 
            MeterDiag.Perdita_rilevata,                     //10 Set in case of detection of continuous flow for a long time 10 minutes starting from valve opening or valve closing action 
            MeterDiag.No_Consumption,                       //11 Set in case of no flow detection for a long time 30 days of no flow 
            MeterDiag.Portata_contatore_fuori_limite,       //12 Meter not used appropriate e.g. overflow (> Qmax) If for 30secs the volume is over 4m^3. No underflow set 
            MeterDiag.Allarme_generico,                     //13 Set in case of detection of wrong input values like backward flow or temperature out of range Detection of lack of communication From temperature sensor or temperature measurement out of range (-25°C ÷ +55°C) 
            MeterDiag.Errore_Sincronizzazione,              //14 Set in case of reception of non-corrected time format and values Date/Time < 01/01/1970 or not-valid field values 
            MeterDiag.Allarme_generico,                     //15 Fixed to 1 
            MeterDiag.Frode_Meccanica,                      //16  Historical mechanical tamper Set in case of past meter opening events 
            MeterDiag.Frode_Magnetica,                      //17 Historical magnetic tamper In case of past magnetic manipulation events 
            null,                                           //18 Not used for LoRa model  Fixed to 0 
            null,                                           //19 Not used for LoRa model  Fixed to 0 
            MeterDiag.Perdita_rilevata,                     //20 Historical leakage  Set in case of past detection of continuous flow for a long time 
            MeterDiag.No_Consumption,                       //21 Historical no flow Set in case of past no-flow detection for a long time 
            MeterDiag.Portata_contatore_fuori_limite,       //22 Historical sensor out of range Set in case of past detection of wrong input values like backward flow or temperature out of range 
            MeterDiag.Allarme_generico,                     //23 Error Extension bit Fixed to 1 
            null,                                           //24 Meter set to Vb. Set when the meter has been changed from Vc to Vb 
            MeterDiag.Local_Communication_Success,          //25 Local operator menu accessed Set when the operator pincode is used to enter the menu locally on the meter 
            null,                                           //26 Prepayment active Bit set to 1 if prepayment is enabled and set to 0 if prepayment is disabled. 
            null,                                           //27 Prepayment display active. Bit set to 1 if the credit information is displayed (timestamp, normal credit, emergency credit), and set to 0 if credit information is not displayed. 
            MeterDiag.Disallineamento_clock,                //28 Clock sync over hour  Bit set to 1 if a sync that made the device skips an hourly profile registration is performed. 
            MeterDiag.Passaggio_a_modalita_classe_B_fallito,//29 Switch class B mode failure Bit set to 1 if the switch to class B fails. 
            null,                                           //30 Not used for LoRa model Fixed to 0 
            MeterDiag.Allarme_generico,                     //31 Error Extension bitFixed to 0
        };

    }
}
