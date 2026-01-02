using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using static SACObjects.Communications.DataManagers.ItronLoraObjectData;

namespace SACObjects.Communications.DataManagers
{
    public class PacketItronIntelisLoRaDataManager : PacketItronLoRaDataManager
    {
        public PacketItronIntelisLoRaDataManager(string Idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG, string configValue)
            : base (Idtlt, Zona, DSTenabled, OFG, configValue)
        {
            ItronObjectInformation = DictObjectInformation;
        }

        #region Extraction Method

        private static void ExtractObjectId00(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved. all remaining byte
            byte[] buffer = myStream.ReadAllRemainingBytes();
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(0, buffer.Length, new PacketStream(buffer)));
        }

        private static void ExtractObjectId02(ItronDataRecord result, PacketStream myStream)
        {
            result.ListReservedObject.Add(new ObjectReserved() { ObjectId = 2, ObjectData = myStream.ReadBytes(2) });
        }

        private static void ExtractObjectId04(ItronDataRecord result, PacketStream myStream)
        {
            //FDR Config
            ExtractionLibrary.ExtractFdrConfig(result, myStream);
        }

        private static void ExtractObjectId05(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 4
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(5, 3, myStream));
        }

        private static void ExtractObjectId06(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(6, 3, myStream));
        }

        private static void ExtractObjectId13(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 12
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(13, 16, myStream));
        }

        private static void ExtractObjectId16(ItronDataRecord result, PacketStream myStream)
        {
            //Date Time  Numero di secondi dall'1-1-2013)
            result.DateTime = new DateTime(2013, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(myStream.ReadUInt32());
        }

        private static void ExtractObjectId60(ItronDataRecord result, PacketStream myStream)
        {
            // Volume Index
            result.MeterReadingCol.VolumeIndex = myStream.ReadUInt32();
        }

        private static void ExtractObjectId61(ItronDataRecord result, PacketStream myStream)
        {
            // Backflow Index
            result.MeterReadingCol.BackflowIndex = myStream.ReadUInt32();
        }

        private static void ExtractObjectId66(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 22
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(66, 30, myStream));
        }

        private static void ExtractObjectId67(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 23
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(67, 8, myStream));
        }

        private static void ExtractObjectId68(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 24
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(68, 8, myStream));
        }

        private static void ExtractObjectId69(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 25
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(69, 36, myStream));
        }

        private static void ExtractObjectId70(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 26
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(70, 36, myStream));
        }

        private static void ExtractObjectId71(ItronDataRecord result, PacketStream myStream)
        {
            // Permanent Alarms
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractPermanentAlarms(myStream));
        }

        private static void ExtractObjectId72(ItronDataRecord result, PacketStream myStream)
        {
            // Daily Alarms
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractDailyAlarms(myStream));
        }

        private static void ExtractObjectId73(ItronDataRecord result, PacketStream myStream)
        {
            // Monthly Alarms
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractMonthlyAlarms(myStream));
        }

        private static void ExtractObjectId77(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 77
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(77, 8, myStream));
        }

        private static void ExtractObjectId80(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 80
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(80, 6, myStream));
        }

        private static void ExtractObjectId84(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 84
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(84, 41, myStream));
        }

        private static void ExtractObjectId85(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 85
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(85, 9, myStream));
        }

        private static void ExtractObjectId86(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 86
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(86, 4, myStream));
        }

        private static void ExtractObjectId87(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 87
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(87, 2, myStream));
        }

        private static void ExtractObjectId88(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 88
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(88, 8, myStream));
        }

        private static void ExtractObjectId89(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 89
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(89, 2, myStream));
        }

        private static void ExtractObjectId90(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 90
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(90, 1, myStream));
        }

        private static void ExtractObjectId101(ItronDataRecord result, PacketStream myStream)
        {
            // Extended Alarms
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractExtendedAlarms(myStream));
        }

        private static void ExtractObjectId130(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 65
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(130, 3, myStream));
        }

        private static void ExtractObjectId150(ItronDataRecord result, PacketStream myStream)
        {
            result.MetInfo.ProductVersion = ExtractionLibrary.ProductVersion(myStream.ReadBytes(6));
        }

        private static void ExtractObjectId151(ItronDataRecord result, PacketStream myStream)
        {
            /* Meter Config
            Unitary Value = 0000100(2) = 4(10) => Unitary Value = 4 = 1L
            Water Temperature Unit = 0(2) = 0(10) => Water Temperature Unit = 0 = Celcius */
            result.MetRegConfig = ExtractionLibrary.ExtractMeterAndRegisterConfig(result, myStream, ItronLoraModel.Intelis);
        }

        private static void ExtractObjectId152(ItronDataRecord result, PacketStream myStream)
        {
            // Register Digit
            result.MetInfo.MeterDigit = myStream.ReadByte();
        }

        private static void ExtractObjectId154(ItronDataRecord result, PacketStream myStream)
        {
            // Meter Product Info
            result.MetInfo.ProductVersion = ExtractionLibrary.ProductVersion(myStream.ReadBytes(6));
            ExtractObjectId77(result, myStream);
        }

        private static void ExtractObjectId155(ItronDataRecord result, PacketStream myStream)
        {
            // Battery Life
            result.MetInfo.BatteryLifeTime = myStream.ReadByte() * 720;
        }

        private static void ExtractObjectId158(ItronDataRecord result, PacketStream myStream)
        {
            // Meter Id
            result.MetInfo.MeterId = StringByteHelper.ByteArrayToString(myStream.ReadBytes(17));
        }

        private static void ExtractObjectId159(ItronDataRecord result, PacketStream myStream)
        {
            // Radio Product Info
            ExtractObjectId150(result, myStream);
            ExtractObjectId80(result, myStream);
        }

        private static void ExtractObjectId167(ItronDataRecord result, PacketStream myStream)
        {
            // Battery Life, Reserved 84
            ExtractObjectId155(result, myStream);
            ExtractObjectId84(result, myStream);
        }

        private static void ExtractObjectId170(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Volume Database Global Index, FDR Config, Interval Last12 Step24 S24 */
            ExtractObjectId151(result, myStream);
            ExtractionLibrary.ExtractVolumeGlobal(result, myStream);
            ExtractObjectId04(result, myStream);
            //ExtractionLibrary.ExtractLast12Step24S24Trace(result, myStream);
            result.MeterReadingCol.Trace.StepTrace = 24;
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 12, ExtractionLibrary.ByteSize.Signed24);
        }

        private static void ExtractObjectId171(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Volume Database Global Index, FDR Config, Interval Last12 Step4 S16 */
            ExtractObjectId151(result, myStream);
            ExtractionLibrary.ExtractVolumeGlobal(result, myStream);
            ExtractObjectId04(result, myStream);
            //ExtractLast12Step4S16Trace
            result.MeterReadingCol.Trace.StepTrace = 4;
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 12, ExtractionLibrary.ByteSize.Signed16);
        }

        private static void ExtractObjectId172(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Volume Database Global Index, FDR Config, Interval Last24 Step1 S8 */
            ExtractObjectId151(result, myStream);
            ExtractionLibrary.ExtractVolumeGlobal(result, myStream);
            ExtractObjectId04(result, myStream);
            //ExtractLast24Step1S8Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 24, ExtractionLibrary.ByteSize.Signed8);
        }

        private static void ExtractObjectId173(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Volume Database Global Index, FDR Config, Interval Last12 Step1 S24 */
            ExtractObjectId151(result, myStream);
            ExtractionLibrary.ExtractVolumeGlobal(result, myStream);
            ExtractObjectId04(result, myStream);
            //ExtractLast12Step1S24Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 12, ExtractionLibrary.ByteSize.Signed24);
        }

        private static void ExtractObjectId174(ItronDataRecord result, PacketStream myStream)
        {
            // FDR 2 Delta S32
            /*Meter Config, Volume Database Global Index, FDR Config, Interval Last2 Step1 S32 */
            ExtractObjectId151(result, myStream);
            ExtractionLibrary.ExtractVolumeGlobal(result, myStream);
            ExtractObjectId04(result, myStream);
            //ExtractionLibrary.ExtractLast2Step1S32Trace(result, myStream);
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 2, ExtractionLibrary.ByteSize.Signed32);
        }

        private static void ExtractObjectId175(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Volume Database Global Index, FDR Config, Interval Last12 Step1 S16 */
            ExtractObjectId151(result, myStream);
            ExtractionLibrary.ExtractVolumeGlobal(result, myStream);
            ExtractObjectId04(result, myStream);
            //ExtractLast12Step1S16Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 12, ExtractionLibrary.ByteSize.Signed16);
        }

        private static void ExtractObjectId176(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Permanent Alarms, Dayly Alarms, Reserved85 */
            ExtractObjectId151(result, myStream);
            ExtractObjectId71(result, myStream);
            ExtractObjectId72(result, myStream);
            ExtractObjectId85(result, myStream);
        }

        private static void ExtractObjectId177(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Interval last8 Step24 S32, Fdr Config, Permanent Alarms, Reserved 86 */
            ExtractObjectId151(result, myStream);
            //ExtractLast8Step24S32Trace
            result.MeterReadingCol.Trace.StepTrace = 24;
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 8, ExtractionLibrary.ByteSize.Signed32);
            ExtractObjectId04(result, myStream);
            ExtractObjectId71(result, myStream);
            ExtractObjectId86(result, myStream);
        }

        private static void ExtractObjectId178(ItronDataRecord result, PacketStream myStream)
        {
            /*Interval last8 Step1 S8 10Turns */
            //ExtractLast8Step1S8Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 8, ExtractionLibrary.ByteSize.Signed8);
        }

        private static void ExtractObjectId179(ItronDataRecord result, PacketStream myStream)
        {
            /*Vol Db Global, Interval last 4 Step 1 S8  */
            ExtractionLibrary.ExtractVolumeGlobal(result, myStream);
            //ExtractLast4Step1S8Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 4, ExtractionLibrary.ByteSize.Signed8);
        }

        private static void ExtractObjectId180(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Reserved 87 */
            ExtractObjectId151(result, myStream);
            ExtractObjectId87(result, myStream);
        }

        private static void ExtractObjectId181(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 88
            ExtractObjectId88(result, myStream);
        }

        private static void ExtractObjectId182(ItronDataRecord result, PacketStream myStream)
        {
            /*Vol Db Global, Interval last 2 Step 1 S16 */
            ExtractionLibrary.ExtractVolumeGlobal(result, myStream);
            //ExtractLast2Step1S16Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 2, ExtractionLibrary.ByteSize.Signed16);
        }

        private static void ExtractObjectId183(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Vol Db Global, Fdr Config, Permanent Alarms, Dayly Alarms */
            ExtractObjectId151(result, myStream);
            ExtractionLibrary.ExtractVolumeGlobal(result, myStream);
            ExtractObjectId04(result, myStream);
            ExtractObjectId71(result, myStream);
            ExtractObjectId72(result, myStream);
        }

        private static void ExtractObjectId184(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Vol index, Permanent Alarms, Dayly Alarms */
            ExtractObjectId151(result, myStream);
            ExtractObjectId60(result, myStream);
            ExtractObjectId71(result, myStream);
            ExtractObjectId72(result, myStream);
        }

        private static void ExtractObjectId185(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Meter ID, Product Version, Reserved 89 */
            ExtractObjectId151(result, myStream);
            ExtractObjectId158(result, myStream);
            ExtractObjectId150(result, myStream);
            ExtractObjectId89(result, myStream);
        }

        private static void ExtractObjectId186(ItronDataRecord result, PacketStream myStream)
        {
            /*Meter Config, Backflow, Product Version, Reserved 89 */
            ExtractObjectId151(result, myStream);
            ExtractObjectId61(result, myStream);
            ExtractObjectId90(result, myStream);
        }

        #endregion

        public static readonly ReadOnlyDictionary<int, ObjectInfo> DictObjectInformation = new ReadOnlyDictionary<int, ObjectInfo>(new Dictionary<int, ObjectInfo>()
        {
            [0] = new ObjectInfo("Reserved", false, ExtractObjectId00),
            [2] = new ObjectInfo("Reserved", false, ExtractObjectId02),
            [4] = new ObjectInfo("FDR Config", false, ExtractObjectId04),
            [5] = new ObjectInfo("Reserved", false, ExtractObjectId05),
            [6] = new ObjectInfo("Reserved", false, ExtractObjectId06),
            [13] = new ObjectInfo("Reserved", false, ExtractObjectId13),
            [16] = new ObjectInfo("Date Time", false, ExtractObjectId16),
            [60] = new ObjectInfo("Volume Index", false, ExtractObjectId60),
            [61] = new ObjectInfo("Backflow Index", false, ExtractObjectId61),
            [66] = new ObjectInfo("Reserved", false, ExtractObjectId66),
            [67] = new ObjectInfo("Reserved", false, ExtractObjectId67),
            [68] = new ObjectInfo("Reserved", false, ExtractObjectId68),
            [69] = new ObjectInfo("Reserved", false, ExtractObjectId69),
            [70] = new ObjectInfo("Reserved", false, ExtractObjectId70),
            [71] = new ObjectInfo("P Alarms", false, ExtractObjectId71),
            [72] = new ObjectInfo("D Alarms", false, ExtractObjectId72),
            [73] = new ObjectInfo("M Alarms", false, ExtractObjectId73),
            [77] = new ObjectInfo("Reserved 77", false, ExtractObjectId77),
            [101] = new ObjectInfo("E Alarms", false, ExtractObjectId101),
            [130] = new ObjectInfo("Reserved", false, ExtractObjectId130),
            [150] = new ObjectInfo("Product Version", false, ExtractObjectId150),
            [151] = new ObjectInfo("Meter Config", false, ExtractObjectId151),
            [152] = new ObjectInfo("Register Digit", false, ExtractObjectId152),
            [154] = new ObjectInfo("Meter Product Info", false, ExtractObjectId154),
            [155] = new ObjectInfo("Battery Lifetime", false, ExtractObjectId155),
            [158] = new ObjectInfo("Meter ID", false, ExtractObjectId158),
            [159] = new ObjectInfo("Radio Product Info", false, ExtractObjectId159),
            [167] = new ObjectInfo("Radio Status", false, ExtractObjectId167),
            [170] = new ObjectInfo("FDR 12 Delta S24 S24", true, ExtractObjectId170),
            [171] = new ObjectInfo("FDR 12 Delta S4 S16", true, ExtractObjectId171),
            [172] = new ObjectInfo("FDR 24 Delta S8", true, ExtractObjectId172),
            [173] = new ObjectInfo("FDR 12 Delta S24", true, ExtractObjectId173),
            [174] = new ObjectInfo("FDR 2 Delta S32", true, ExtractObjectId174),
            [175] = new ObjectInfo("FDR 12 Delta S16", true, ExtractObjectId175),
            [176] = new ObjectInfo("FNET 1", false, ExtractObjectId176),
            [177] = new ObjectInfo("FNET 6", true, ExtractObjectId177),
            [178] = new ObjectInfo("FNET 8", true, ExtractObjectId178),
            [179] = new ObjectInfo("FNET 10", true, ExtractObjectId179),
            [180] = new ObjectInfo("FNET 11", true, ExtractObjectId180),
            [181] = new ObjectInfo("Reserved", false, ExtractObjectId181),
            [182] = new ObjectInfo("FNET 13", false, ExtractObjectId182),
            [183] = new ObjectInfo("FNET 14", false, ExtractObjectId183),
            [184] = new ObjectInfo("FNET 15", false, ExtractObjectId184),
            [185] = new ObjectInfo("FNET 17", false, ExtractObjectId185),
            [186] = new ObjectInfo("FNET 18", false, ExtractObjectId186),
        });
      
        protected override OutType GetOutTypeForTraces(int objectIdTrace)
        {
            switch (objectIdTrace)
            {
                case 170://Last 12 Step24 S24
                case 177://Last 8 Step24 S32  
                    return OutType.Tot_Vm; //erano Tot_Vm_g ma sono giornalieri solo d'inverno, d'estate hanno timestamp 01:00
                case 171://Last 12 Step4 S16
                    return OutType.Tot_Vm;
                case 173://Last 12 Step1 S24
                case 174://Last 2 Step1 S32
                case 175://Last 12 Step1 S16,
                case 182://Last 2 Step1 S16
                    return OutType.Tot_Vm_h;
                default:
                    return OutType.None;
            }
        }
    }
}