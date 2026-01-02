using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Dlms_UNITS_DataManager.CompactFrames;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUnitsPP4FiorentiniAquoNbiotDataManager : Dlms_UNITSpp4_Samgas_DataManager
    {
        public readonly static DlmsProfileElement Daily_AquoNbiotProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day_FiorentiniAquoNBioT, new CapturedEntityDescriptor[]
        {
                    new CapturedEntityDescriptor(OutType.Clock,         OutType.None,      DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Diagnostica,   OutType.None,      DlmsDataType.LongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vm_g,      OutType.Tot_Vm_g,  DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.None,          OutType.None,      DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vmr_g,     OutType.Tot_Vmr_g, DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Qm_max_g,      OutType.Qm_max_g,  DlmsDataType.LongUnsigned),  // Flow Max
                    new CapturedEntityDescriptor(OutType.Qm_min_g,      OutType.Qm_min_g,  DlmsDataType.LongUnsigned),  // Flow min
                    new CapturedEntityDescriptor(OutType.None,          OutType.None,      DlmsDataType.Integer),       // H2O Temp Avg
                    new CapturedEntityDescriptor(OutType.T_max_g,       OutType.T_max_g,   DlmsDataType.Integer),
                    new CapturedEntityDescriptor(OutType.T_min_g,       OutType.T_min_g,   DlmsDataType.Integer),
                    new CapturedEntityDescriptor(OutType.None,          OutType.None,      DlmsDataType.Integer),  // Air Temp Avg
                    new CapturedEntityDescriptor(OutType.None,          OutType.None,      DlmsDataType.Integer),  // Air Temp max
                    new CapturedEntityDescriptor(OutType.None,          OutType.None,      DlmsDataType.Integer),  // Air Temp min

        });

        public readonly static DlmsProfileElement Hourly_AquoNbiotProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour_FiorentinAquoNBioT, new CapturedEntityDescriptor[]
        {
                    new CapturedEntityDescriptor(OutType.Clock,          OutType.None,      DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.Diagnostica,    OutType.None,      DlmsDataType.LongUnsigned),
                    new CapturedEntityDescriptor(OutType.Tot_Vm_h,       OutType.None,      DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.None,           OutType.None,      DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.None,           OutType.None,      DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.None,           OutType.None,      DlmsDataType.LongUnsigned),  // Flow Max
                    new CapturedEntityDescriptor(OutType.None,           OutType.None,      DlmsDataType.LongUnsigned),  // Flow min
                    new CapturedEntityDescriptor(OutType.None,           OutType.None,      DlmsDataType.Integer),       // H2O Temp Avg
                    new CapturedEntityDescriptor(OutType.T_max,          OutType.T_max,     DlmsDataType.Integer),
                    new CapturedEntityDescriptor(OutType.T_min,          OutType.T_min,     DlmsDataType.Integer),
                    new CapturedEntityDescriptor(OutType.None,           OutType.None,      DlmsDataType.Integer),  // Air Temp Avg
                    new CapturedEntityDescriptor(OutType.None,           OutType.None,      DlmsDataType.Integer),  // Air Temp max
                    new CapturedEntityDescriptor(OutType.None,           OutType.None,      DlmsDataType.Integer),  // Air Temp min

        });

        public new DeviceFirmwareVersion CurrentVersion;
        private readonly DeviceParameters InternalDeviceParameters;
        readonly string IDTLT;

        public DlmsUnitsPP4FiorentiniAquoNbiotDataManager(string Idtlt, TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, DeviceFirmwareVersion Version, DeviceParameters Parameters) : base(OFG, RemoteZone, Version)
        {
            CurrentVersion = Version;
            ActualDBases = new DlmsDBasess();
            ActualDBases.Add(Daily_AquoNbiotProfileElement);
            SetDiagConverter(FioAquoNBioT_Client_Flag);
            SetStandardDataRetention(Idtlt, OutType.Tot_Vm_h);
            InternalDeviceParameters = Parameters;
            IDTLT = Idtlt;
        }

        protected override CompactFrames.DataPush ExtractCf(byte[] buffer)
        {
            if (buffer.Length == 0)
                return null;

            if (buffer[0] is >= 3 and <= 6)
            {
                var compactFrame = new DataPushFiorentiniAquoNbioTCf03040506(BaseTime, CurrentVersion);
                return compactFrame.Extract(buffer) ? compactFrame : null;
            }

            return null;
        }


        protected override bool StoreAndBuildHourlyConsumptionTraces(DateTime timestampRemoteBase, int cfId, double?[] archives, IStrategyResult sr)
        {
            if (archives is null || archives.Length == 0)
                return false;

            if (cfId == 6)
            {
                for (int i = 0; i < archives.Length; i++)
                {
                    var slot = timestampRemoteBase.AddDays(i);
                    var value = archives[i];
                    var validity = value.HasValue ? ValidityCheck.Ok : ValidityCheck.Null;

                    if (slot.TimeOfDay == BaseTime.OFG && InternalDeviceParameters.MeasureAcquired(OutType.Tot_Vm_g, slot))
                    {
                        StoreDailyTotalizer(sr, slot, value, validity);
                        LoggerManager.Debug($"ID {IDTLT} - Acquired measure {OutType.Tot_Vm_g} for {slot}");
                    }
                }

                return true;
            }

            var baseUtc = BaseTime.ConvertRemoteToUTC(timestampRemoteBase);
            bool receivedAmbiguity = false;

            for (int i = 0; i < archives.Length; i++)
            {
                var slotUtc = baseUtc.AddHours(i);
                var slotRemote = BaseTime.ConvertUTCToRemoteTime(slotUtc);

                if (BaseTime.Remote.IsAmbiguousTime(slotRemote))
                {
                    if (receivedAmbiguity) slotRemote = slotRemote.AddSeconds(1);
                    receivedAmbiguity = true;
                }

                var rawValue = archives[i];
                var value = rawValue ?? 0;
                var validity = rawValue.HasValue ? ValidityCheck.Ok : ValidityCheck.Null;
                var rounded = Math.Round(value, 3);

                if (slotRemote.TimeOfDay == BaseTime.OFG && InternalDeviceParameters.MeasureAcquired(OutType.Tot_Vm_g, slotRemote))
                {
                    StoreDailyTotalizer(sr, slotRemote, rawValue, validity);
                    Terranova.CrossPlatform.Core.Diagnostics.TUF.LoggerManager.Debug($"ID {IDTLT} - Acquired measure {OutType.Tot_Vm_g} for {slotRemote}");
                }

                StoreMeasure(slotRemote, OutType.Tot_Vm_h, rounded, validity, 0, sr.CommunicationStartTime);
            }

            return true;
        }

        private static void StoreDailyTotalizer(IStrategyResult sr, DateTime slot, double? value, ValidityCheck validity)
        {
            sr.Readings.Add(new MeterReading
            {
                PhysicalQuantity = OutType.Tot_Vm_g,
                Value = value ?? 0,
                Check = validity,
                Timestamp = slot
            });
        }

        protected override void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnit item)
        {
            DBStandardExtraction(sIDTLT, Hourly_AquoNbiotProfileElement, item);
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            byte[] versione = (oResult as byte[]).Take(2).ToArray();
            sr.MeterInfo.VF = $"{versione[0]:X2}.{versione[1]:X2}";
            LoggerManager.Debug($"ID {sr.IDTLT} - Got {objId} firmware version: {sr.MeterInfo.VF}");
            return true;
        }

        protected override List<MeasureDescriptor> AutoEstrazioneValori(CapturedEntityDescriptor[] elemento, XmlNodeList nodeList, DateTime dtTimeStamp_R, ValidityCheck vStato)
        {
            List<MeasureDescriptor> result = base.AutoEstrazioneValori(elemento, nodeList, dtTimeStamp_R, vStato);
            foreach (MeasureDescriptor MD in result)
            {
                switch (MD.Grandezza)
                {
                    case OutType.Tot_Vm:
                    case OutType.Tot_Vmr:
                    case OutType.Tot_Vm_h:
                    case OutType.Tot_Vm_g:
                    case OutType.Tot_Vmr_g:
                    case OutType.Qm_max_g:
                    case OutType.Qm_min_g:
                        MD.Valore = ConvertToM3(MD.Valore);
                        break;
                    case OutType.T_max:
                    case OutType.T_min:
                    case OutType.T_max_g:
                    case OutType.T_min_g:
                    case OutType.T_h:
                        //Il dato che arriva è in gradi celcius
                        MD.Valore += 273.15;
                        break;
                }
            }
            return result;
        }

        private readonly MeterDiag?[] FioAquoNBioT_Client_Flag = new MeterDiag?[] {
            MeterDiag.Perdita_rilevata,                //B0 MASK_ERR1_LEAKAGE
            MeterDiag.Burst,                           //B1 MASK_ERR1_BURST
            MeterDiag.HighConsumption,                 //B2 MASK_ERR1_OVERFLOW
            MeterDiag.Flusso_inverso,                  //B3 MASK_ERR1_INVERSE_FLUX
            MeterDiag.Tampering,                       //B4 MASK_ERR1_TAMPER
            MeterDiag.Reverse_Installation,            //B5 MASK_ERR1_REVERSE
            MeterDiag.Low_battery,                     //B6 Errore di memoria
            MeterDiag.Allarme_generico,                //B7 MASK_ERR1_BATTERY
            MeterDiag.Temperatua_Acqua_Bassa,          //B8 MASK_ERR1_ICE 
            MeterDiag.No_Water,                        //B9 MASK_ERR1_NO_WATER
            null,                                      //B10 MASK_ERR1_RESERVED
            null,                                      //B11 MASK_ERR1_NIGHT_CONS_ACT
            MeterDiag.NightTimeVolume,                 //B12 MASK_ERR1_NIGHT_CONS_ERR
        };

    }
}
