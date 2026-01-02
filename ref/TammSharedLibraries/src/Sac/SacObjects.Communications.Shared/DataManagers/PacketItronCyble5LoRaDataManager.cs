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
    public class PacketItronCyble5LoRaDataManager : PacketItronLoRaDataManager
    {
        public PacketItronCyble5LoRaDataManager(string Idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG, string configValue)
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

        private static void ExtractObjectId01(ItronDataRecord result, PacketStream myStream)
        {
            result.DateTime = ExtractionLibrary.ExtractDateTime(myStream.ReadUInt32());
        }

        private static void ExtractObjectId02(ItronDataRecord result, PacketStream myStream)
        {
            // Register Obj2 For Cyble5
            result.MetRegConfig = ExtractionLibrary.ExtractMeterAndRegisterConfig(result, myStream, ItronLoraModel.Cyble5);
        }

        private static void ExtractObjectId03(ItronDataRecord result, PacketStream myStream)
        {
            // Meter Id
            result.MetInfo.MeterId = ExtractionLibrary.ExtractMeterId(myStream);
        }

        private static void ExtractObjectId07(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 7 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(7, 2, myStream));
        }

        private static void ExtractObjectId18(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 18 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(18, 16, myStream));
        }

        private static void ExtractObjectId24(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 24 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(24, 1, myStream));
        }

        private static void ExtractObjectId25(ItronDataRecord result, PacketStream myStream)
        {
            // Fdr Config Short Cyble 5
            ExtractionLibrary.ExtractFdrConfig(result, myStream);
        }

        private static void ExtractObjectId26(ItronDataRecord result, PacketStream myStream)
        {
            result.MetRegConfig.PulseOrUnitValue = ExtractionLibrary.ExtractPulse(myStream.ReadByte());
        }

        private static void ExtractObjectId30(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 30 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(30, 1, myStream));
        }

        private static void ExtractObjectId31(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 31 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(31, 1, myStream));
        }

        private static void ExtractObjectId32(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 32 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(32, 3, myStream));
        }

        private static void ExtractObjectId33(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 33 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(34, 1, myStream));
        }

        private static void ExtractObjectId61(ItronDataRecord result, PacketStream myStream)
        {
            result.MetInfo.ProductVersion = ExtractionLibrary.ProductVersion(myStream.ReadBytes(6));
        }

        private static void ExtractObjectId64(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 64 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(64, 11, myStream));
        }

        private static void ExtractObjectId66(ItronDataRecord result, PacketStream myStream)
        {
            // Battery Lifetime
            result.MetInfo.BatteryLifeTime = ExtractionLibrary.ExtractBatteryLifeTime(myStream);
        }

        private static void ExtractObjectId71(ItronDataRecord result, PacketStream myStream)
        {
            // Radio Status
            result.MetInfo.BatteryLifeTime = ExtractionLibrary.ExtractBatteryLifeTime(myStream);
            // Reserved
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(71, 41, myStream));
        }

        private static void ExtractObjectId100(ItronDataRecord result, PacketStream myStream)
        {
            // Volume Index
            result.MeterReadingCol.VolumeIndex = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream);
        }

        private static void ExtractObjectId101(ItronDataRecord result, PacketStream myStream)
        {
            // Backflow Index
            result.MeterReadingCol.BackflowIndex = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream);
        }

        private static void ExtractObjectId106(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 106 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(106, 7, myStream));
        }

        private static void ExtractObjectId107(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 107 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(107, 7, myStream));
        }

        private static void ExtractObjectId108(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 108 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(108, 30, myStream));
        }

        private static void ExtractObjectId109(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 109 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(109, 8, myStream));
        }

        private static void ExtractObjectId110(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 110 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(110, 8, myStream));
        }

        private static void ExtractObjectId112(ItronDataRecord result, PacketStream myStream)
        {
            // Permanente Alarms
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractPermanentAlarms(myStream));
        }

        private static void ExtractObjectId113(ItronDataRecord result, PacketStream myStream)
        {
            // Daily Alarms
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractDailyAlarms(myStream));
        }

        private static void ExtractObjectId114(ItronDataRecord result, PacketStream myStream)
        {
            // Montly Alarms
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractMonthlyAlarms(myStream));
        }

        private static void ExtractObjectId120(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 120 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(120, 3, myStream));
        }

        private static void ExtractObjectId122(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 122 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(122, 7, myStream));
        }

        private static void ExtractObjectId123(ItronDataRecord result, PacketStream myStream)
        {
            // Reserved 123 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(123, 7, myStream));
        }

        private static void ExtractObjectId148(ItronDataRecord result, PacketStream myStream)
        {
            // Fdr 12 Delta St24 S24
            result.MetRegConfig = ExtractionLibrary.ExtractMeterAndRegisterConfig(result, myStream, ItronLoraModel.Cyble5); // Register
            result.MeterReadingCol.VolumeGlobalLast = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream); // Volume Global Index
            ExtractionLibrary.ExtractFdrConfig(result, myStream); // Fdr Config Short
            //ExtractLast12Step24S24Trace
            result.MeterReadingCol.Trace.StepTrace = 24;
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 12, ExtractionLibrary.ByteSize.Signed24);
        }

        private static void ExtractObjectId149(ItronDataRecord result, PacketStream myStream)
        {
            // Fdr 12 Delta St4 S16
            result.MetRegConfig = ExtractionLibrary.ExtractMeterAndRegisterConfig(result, myStream, ItronLoraModel.Cyble5); // Register
            result.MeterReadingCol.VolumeGlobalLast = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream); // Volume Global Index
            ExtractionLibrary.ExtractFdrConfig(result, myStream); // Fdr Config Short
            //ExtractLast12Step4S16Trace
            result.MeterReadingCol.Trace.StepTrace = 4;
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 12, ExtractionLibrary.ByteSize.Signed16);
        }

        private static void ExtractObjectId150(ItronDataRecord result, PacketStream myStream)
        {
            // Fdr 12 Delta S16
            result.MeterReadingCol.VolumeGlobalLast = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream); // Volume Global Index
            ExtractionLibrary.ExtractFdrConfig(result, myStream); // Fdr Config Short
            //ExtractLast12Step1S16Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 12, ExtractionLibrary.ByteSize.Signed16);
        }

        private static void ExtractObjectId151(ItronDataRecord result, PacketStream myStream)
        {
            // Fdr 24 Delta S8
            result.MeterReadingCol.VolumeGlobalLast = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream); // Volume Global Index
            ExtractionLibrary.ExtractFdrConfig(result, myStream); // Fdr Config Short
            //ExtractLast24Step1S8Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 24, ExtractionLibrary.ByteSize.Signed8);
        }

        private static void ExtractObjectId152(ItronDataRecord result, PacketStream myStream)
        {
            // Fdr 12 Delta St1 S24
            result.MeterReadingCol.VolumeGlobalLast = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream); // Volume Global Index
            ExtractionLibrary.ExtractFdrConfig(result, myStream); // Fdr Config Short
            //ExtractLast12Step1S24Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 12, ExtractionLibrary.ByteSize.Signed24);
        }

        private static void ExtractObjectId153(ItronDataRecord result, PacketStream myStream)
        {
            // Fdr 2 Delta S1 S32
            result.MeterReadingCol.VolumeGlobalLast = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream); // Volume Global Index
            ExtractionLibrary.ExtractFdrConfig(result, myStream); // Fdr Config Short
            //ExtractLast2Step1S32Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 2, ExtractionLibrary.ByteSize.Signed32);
        }

        private static void ExtractObjectId154(ItronDataRecord result, PacketStream myStream)
        {
            // Fdr 12 Delta S1 S16
            result.MetRegConfig = ExtractionLibrary.ExtractMeterAndRegisterConfig(result, myStream, ItronLoraModel.Cyble5); // Register
            result.MeterReadingCol.VolumeGlobalLast = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream); // Volume Global Index
            ExtractionLibrary.ExtractFdrConfig(result, myStream); // Fdr Config Short
            //ExtractLast12Step1S16Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 12, ExtractionLibrary.ByteSize.Signed16);
        }

        private static void ExtractObjectId155(ItronDataRecord result, PacketStream myStream)
        {
            // FNET1
            // Permanent Alarms
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractPermanentAlarms(myStream));
            // Daily Alarms
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractDailyAlarms(myStream));
            // Reserved 155 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(155, 9, myStream));
        }

        private static void ExtractObjectId156(ItronDataRecord result, PacketStream myStream)
        {
            // FNET2
            // Reserved 156 Cyble5
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(156, 36, myStream));
        }

        private static void ExtractObjectId158(ItronDataRecord result, PacketStream myStream)
        {
            // FNET4
            result.MetRegConfig = ExtractionLibrary.ExtractMeterAndRegisterConfig(result, myStream, ItronLoraModel.Cyble5); // Register
            result.MetInfo.MeterId = ExtractionLibrary.ExtractMeterId(myStream);
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(158, 2, myStream));
            result.MetInfo.ProductVersion = ExtractionLibrary.ProductVersion(myStream.ReadBytes(6));
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(1581, 2, myStream));
        }

        private static void ExtractObjectId159(ItronDataRecord result, PacketStream myStream)
        {
            // FNET5
            //ExtractLast10Step24S32Trace
            result.MeterReadingCol.Trace.StepTrace = 24;
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 10, ExtractionLibrary.ByteSize.Signed32);
            ExtractionLibrary.ExtractFdrConfig(result, myStream); // Register
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractPermanentAlarms(myStream));
        }

        private static void ExtractObjectId161(ItronDataRecord result, PacketStream myStream)
        {
            // FNET7
            result.MeterReadingCol.VolumeIndex = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream);
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractPermanentAlarms(myStream));
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractDailyAlarms(myStream));
        }

        private static void ExtractObjectId164(ItronDataRecord result, PacketStream myStream)
        {
            // FNET10
            result.MeterReadingCol.VolumeGlobalLast = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream);
            //ExtractLast4Step1S8Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 4, ExtractionLibrary.ByteSize.Signed8);
        }

        private static void ExtractObjectId165(ItronDataRecord result, PacketStream myStream)
        {
            // FNET11
            result.MetRegConfig = ExtractionLibrary.ExtractMeterAndRegisterConfig(result, myStream, ItronLoraModel.Cyble5); // Register
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(165, 2, myStream));
        }

        private static void ExtractObjectId166(ItronDataRecord result, PacketStream myStream)
        {
            // FNET12
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(166, 8, myStream));
        }

        private static void ExtractObjectId167(ItronDataRecord result, PacketStream myStream)
        {
            // FNET13
            result.MeterReadingCol.VolumeGlobalLast = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream);
            //ExtractLast2Step1S16Trace
            result.MeterReadingCol.Trace.Values = ExtractionLibrary.ExtractLastTraceValues(myStream, 2, ExtractionLibrary.ByteSize.Signed16);
        }

        private static void ExtractObjectId168(ItronDataRecord result, PacketStream myStream)
        {
            // FNET14
            // metodo per pulse da solo 1byte
            result.MeterReadingCol.VolumeGlobalLast = ExtractionLibrary.ExtractVolumeOrBackflowIndex(myStream);
            result.MetRegConfig = ExtractionLibrary.ExtractMeterAndRegisterConfig(result, myStream, ItronLoraModel.Cyble5); // Register
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractPermanentAlarms(myStream));
            result.ListMeterDiag.AddRange(ExtractionLibrary.ExtractDailyAlarms(myStream));
        }

        private static void ExtractObjectId171(ItronDataRecord result, PacketStream myStream)
        {
            // FNET17
            // metodo per pulse da solo 1byte
            result.MetRegConfig = ExtractionLibrary.ExtractMeterAndRegisterConfig(result, myStream, ItronLoraModel.Cyble5); // Register
            result.MetInfo.MeterId = ExtractionLibrary.ExtractMeterId(myStream); // Register
            result.MetInfo.ProductVersion = ExtractionLibrary.ProductVersion(myStream.ReadBytes(6));
            result.ListReservedObject.Add(ExtractionLibrary.AddReservedObject(171, 4, myStream));
        }

        #endregion

        public static readonly ReadOnlyDictionary<int, ObjectInfo> DictObjectInformation = new ReadOnlyDictionary<int, ObjectInfo>(new Dictionary<int, ObjectInfo>()
        {
            [0] = new ObjectInfo("Reserved", false, ExtractObjectId00),
            [1] = new ObjectInfo("Date Time", false, ExtractObjectId01),
            [2] = new ObjectInfo("Register", false, ExtractObjectId02),
            [3] = new ObjectInfo("Meter ID", false, ExtractObjectId03),
            [7] = new ObjectInfo("Reserved", false, ExtractObjectId07),
            [18] = new ObjectInfo("Reserved", false, ExtractObjectId18),
            [24] = new ObjectInfo("Reserved", false, ExtractObjectId24),
            [25] = new ObjectInfo("FDR Config Short", false, ExtractObjectId25),
            [26] = new ObjectInfo("Pulse Value", false, ExtractObjectId26),
            [30] = new ObjectInfo("Reserved", false, ExtractObjectId30),
            [31] = new ObjectInfo("Reserved", false, ExtractObjectId31),
            [32] = new ObjectInfo("Reserved", false, ExtractObjectId32),
            [33] = new ObjectInfo("Reserved", false, ExtractObjectId33),
            [61] = new ObjectInfo("Product Version", false, ExtractObjectId61),
            [64] = new ObjectInfo("Reserved", false, ExtractObjectId64),
            [66] = new ObjectInfo("Battery Lifetime", false, ExtractObjectId66),
            [71] = new ObjectInfo("Radio Stat", false, ExtractObjectId71),
            [100] = new ObjectInfo("Volume Index", false, ExtractObjectId100),
            [101] = new ObjectInfo("Backflow Index", false, ExtractObjectId101),
            [106] = new ObjectInfo("Reserved", false, ExtractObjectId106),
            [107] = new ObjectInfo("Reserved", false, ExtractObjectId107),
            [108] = new ObjectInfo("Reserved", false, ExtractObjectId108),
            [109] = new ObjectInfo("Reserved", false, ExtractObjectId109),
            [110] = new ObjectInfo("Reserved", false, ExtractObjectId110),
            [112] = new ObjectInfo("Permanent Alarm", false, ExtractObjectId112),
            [113] = new ObjectInfo("Daily Alarm", false, ExtractObjectId113),
            [114] = new ObjectInfo("Montly Alarm", false, ExtractObjectId114),
            [120] = new ObjectInfo("Reserved", false, ExtractObjectId120),
            [122] = new ObjectInfo("Reserved", false, ExtractObjectId122),
            [123] = new ObjectInfo("Reserved", false, ExtractObjectId123),
            [148] = new ObjectInfo("FDR 12 Delta Step24 S24", true, ExtractObjectId148),
            [149] = new ObjectInfo("FDR 12 Delta Step4 S16", true, ExtractObjectId149),
            [150] = new ObjectInfo("FDR 12 Delta S16", true, ExtractObjectId150),
            [151] = new ObjectInfo("FDR 24 Delta S8", true, ExtractObjectId151),
            [152] = new ObjectInfo("FDR 12 Delta S24", true, ExtractObjectId152),
            [153] = new ObjectInfo("FDR 2 Delta S32", true, ExtractObjectId153),
            [154] = new ObjectInfo("FDR 12 Delta S16 R2", true, ExtractObjectId154),
            [155] = new ObjectInfo("FNet 1", false, ExtractObjectId155),
            [156] = new ObjectInfo("FNet 2", false, ExtractObjectId156),
            [158] = new ObjectInfo("FNet 4", false, ExtractObjectId158),
            [159] = new ObjectInfo("FNet 5", true, ExtractObjectId159),
            [161] = new ObjectInfo("FNet 7", false, ExtractObjectId161),
            [164] = new ObjectInfo("FNet 10", true, ExtractObjectId164),
            [165] = new ObjectInfo("FNet 11", false, ExtractObjectId165),
            [166] = new ObjectInfo("FNet 12", false, ExtractObjectId166),
            [167] = new ObjectInfo("FNet 13", true, ExtractObjectId167),
            [168] = new ObjectInfo("FNet 14", false, ExtractObjectId168),
            [171] = new ObjectInfo("FNet 17", false, ExtractObjectId171),
        });

        protected override OutType GetOutTypeForTraces(int objectIdTrace)
        {
            switch (objectIdTrace)
            {
                case 148: // FDR 12 Delta S24 S24
                case 159: // FNet5 Delta Last10 Step24 S32
                    return OutType.Tot_Vm;   //OutType.Tot_Vm_g Sono giornaliere solo d'inverno, d'estate sarebbero campionate all'01:00
                case 149: // FDR 12 Delta S4 S16
                    return OutType.Tot_Vm;
                case 152: // FDR 12 Delta S1 S24
                case 153: // FDR 2 Delta Step1 S32               
                case 164: // FNet10 Delta Last4 Step1 S8
                case 167: // FNet13 Delta Last2 Step1 S16                    
                case 150: // FDR 12 Delta S16
                case 151: // FDR 24 Delta S8
                case 154: // FDR 12 Delta S16 R2
                    return OutType.Tot_Vm_h;
                default:
                    return OutType.None;
            }
        }       
    }
}

