using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using static SACObjects.Communications.DataManagers.DlmsUniTsDataManagerTnv.CompactFrames;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUnitsPP4FiorentiniAquoNbiotDataManagerTnv : DlmsUniTspp4SamgasDataManagerTnv
    {
        public readonly static DlmsProfileElement Daily_AquoNbiotProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day_FiorentiniAquoNBioT, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Diagnostica,      OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vm_g,         OutType.Tot_Vm_g,  DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vmr_g,        OutType.Tot_Vmr_g, DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Qm_max_g,         OutType.Qm_max_g,  DlmsDataType.LongUnsigned),  // Flow Max
            new CapturedEntityDescriptor(OutType.Qm_min_g,         OutType.Qm_min_g,  DlmsDataType.LongUnsigned),  // Flow min
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.Integer),       // H2O Temp Avg
            new CapturedEntityDescriptor(OutType.T_max_g,          OutType.T_max_g,   DlmsDataType.Integer),
            new CapturedEntityDescriptor(OutType.T_min_g,          OutType.T_min_g,   DlmsDataType.Integer),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.Integer),  // Air Temp Avg
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.Integer),  // Air Temp max
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.Integer),  // Air Temp min
        });

        public readonly static DlmsProfileElement Hourly_AquoNbiotProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour_FiorentinAquoNBioT, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Diagnostica,      OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vm,           OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vmr,          OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.Qm_max_g,         OutType.Qm_max_g,  DlmsDataType.LongUnsigned),  // Flow Max
            new CapturedEntityDescriptor(OutType.Qm_min_g,         OutType.Qm_min_g,  DlmsDataType.LongUnsigned),  // Flow min
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.Integer),       // H2O Temp Avg
            new CapturedEntityDescriptor(OutType.T_max_g,          OutType.T_max_g,   DlmsDataType.Integer),
            new CapturedEntityDescriptor(OutType.T_min_g,          OutType.T_min_g,   DlmsDataType.Integer),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.Integer),  // Air Temp Avg
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.Integer),  // Air Temp max
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.Integer),  // Air Temp min
        });


        //public new DeviceFirmwareVersion CurrentVersion;
        //readonly DeviceParameters InternalDeviceParameters;
       // readonly string IDTLT;

        public DlmsUnitsPP4FiorentiniAquoNbiotDataManagerTnv(string idtlt, TimeSpan ofg, TimeZoneHelper.Zone remoteZone, DeviceFirmwareVersion version) : base(ofg, remoteZone, version)
        {
            //CurrentVersion = Version;
            ActualDBases = new DlmsDBasess();
            ActualDBases.Add(Daily_AquoNbiotProfileElement);
            SetDiagConverter(FioAquoNBioT_Client_Flag);
            SetStandardDataRetention(idtlt, OutType.Tot_Vm_h);
            //InternalDeviceParameters = Parameters;
            //IDTLT = Idtlt;
        }

        protected override DataPush ExtractCf(byte[] buffer)
        {
            if (buffer == null || buffer.Length == 0)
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
                    DateTime slot = timestampRemoteBase.AddDays(i);
                    double? value = archives[i];
                    ValidityCheck validity = value.HasValue ? ValidityCheck.Ok : ValidityCheck.Null;

                    if (slot.TimeOfDay == BaseTime.OFG)
                    {
                        StoreMeasure(slot, OutType.Tot_Vm_g, value ?? 0, validity, 0, sr.CommunicationStartTime);
                        LoggerManager.Debug($"ID {sr.Id} - Acquired measure {OutType.Tot_Vm_g} for {slot}");
                    }
                }

                return true;
            }

            var baseUtc = BaseTime.ConvertRemoteToUTC(timestampRemoteBase);
            bool receivedAmbiguity = false;

            for (int i = 0; i < archives.Length; i++)
            {
                DateTime slotUtc = baseUtc.AddHours(i);
                DateTime slotRemote = BaseTime.ConvertUTCToRemoteTime(slotUtc);

                if (BaseTime.Remote.IsAmbiguousTime(slotRemote))
                {
                    if (receivedAmbiguity)
                        slotRemote = slotRemote.AddSeconds(1); //Alla seconda misura aggiungo un secondo nel timestamp
                    receivedAmbiguity = true;
                }

                ValidityCheck validity = archives[i].HasValue ? ValidityCheck.Ok : ValidityCheck.Null;
                double rounded = Math.Round(archives[i] ?? 0, 3);

                if (slotRemote.TimeOfDay == BaseTime.OFG)
                {
                    StoreMeasure(slotRemote, OutType.Tot_Vm_g, rounded, validity, 0, sr.CommunicationStartTime);
                    LoggerManager.Debug($"ID {sr.Id} - Acquired measure {OutType.Tot_Vm_g} for {slotRemote}");
                }
                StoreMeasure(slotRemote, OutType.Tot_Vm_h, rounded, validity, 0, sr.CommunicationStartTime);
            }

            return true;
        }


        //protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        //{
        //    byte[] versione = (oResult as byte[]).Take(2).ToArray();
        //    sr.MeterInfo.VF = $"{versione[0]:X2}.{versione[1]:X2}";
        //    LoggerManager.Debug($"ID {sr.IDTLT} - Got {objId} firmware version: {sr.MeterInfo.VF}");
        //    return true;
        //}

        protected override void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnitTnv item)
        {
            DBStandardExtraction(sIDTLT, Hourly_AquoNbiotProfileElement, item);
        }

        protected override List<MeasureDescriptor> AutoEstrazioneValori(CapturedEntityDescriptor[] elemento, DlmsValueAndType[] fields, DateTime dtTimeStamp_R, ValidityCheck vStato)
        {
            List<MeasureDescriptor> result = base.AutoEstrazioneValori(elemento, fields, dtTimeStamp_R, vStato);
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


