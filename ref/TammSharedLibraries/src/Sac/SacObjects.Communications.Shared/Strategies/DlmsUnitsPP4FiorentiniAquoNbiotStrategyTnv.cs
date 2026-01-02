using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUnitsPP4FiorentiniAquoNbiotStrategyTnv : DlmsUniTspp4SamgasNbIoTStrategyTnv
    {
        public DlmsUnitsPP4FiorentiniAquoNbiotStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            DeviceFirmwareVersion = new FiorentiniAquoNBioTFirmwareVersion(anagrafica.VF);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Assuming VF is {DeviceFirmwareVersion}");
            BaseDataMan = new DlmsUnitsPP4FiorentiniAquoNbiotDataManagerTnv(anagrafica.IDTLT, TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ, DeviceFirmwareVersion);
            HourlyLoadProfiles.IsImplemented = false;
            GestoreClock = new ClockHandlerUnixShiftTnv(this);
            protocol.UpdateFCFromExceptionResponse = true;
            blockRequestHelper.maxDaysNumberPerRequestOfDay = 4;
        }

        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vm_g:
                    return 0;
                case OutType.Qm_1h:
                    return 1;
                case OutType.Tot_Vm_h:
                    return 2;
                case OutType.Tot_Vmr_g:
                    return 3;
                case OutType.T_max_g:
                    return 4;
                case OutType.T_min_g:
                    return 5;
                default:
                    return -1;
            }
        }

        private IEnumerable<OutType>[] GetTracesFamilies()
        {
            OutType[] Family_1 = new OutType[] { OutType.Qm_1h };
            OutType[] Family_2 = new OutType[] { OutType.Tot_Vm_h };
            return new OutType[][] { Family_1, Family_2 };
        }


        protected override void InsertTmOrRemoveMeasures(IStrategyResult sr)
        {
            if (sr.Trace?.Count > 0)
            {
                CheckTmForTraces(sr.Trace, GetTracesFamilies());
            }
        }

        private void CheckTmForTraces(List<MeterTrace> traces, params IEnumerable<OutType>[] sisterEntities)
        {
            foreach (IEnumerable<OutType> Collection in sisterEntities)
            {
                TraceMeasureUpdater.InsertTmOrRemoveTrace(anagrafica.IDTLT, traces, Collection.ToArray(), anagrafica.Parameters);
            }
        }

        public override void ApplyModule(IStrategyResult sr)
        {
            NetworkMonitoringHandle(sr);
            return;
        }


        protected override void TraceMeasuresUpdate()
        {
            TraceMeasuresUpdate(new OutType[] {
                OutType.Tot_Vm_g,
                OutType.Tot_Vmr_g,
                OutType.Qm_max_g,
                OutType.Qm_min_g,
                OutType.T_max_g,
                OutType.T_min_g,
            });

            if (HourlyLoadProfiles.IsAuthorized)
                TraceMeasuresUpdateSubDay(OutType.Qm_1h, TimeSpan.FromHours(1));
        }


        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler => new UniTsFiorentiniAquoNbiotCommandsFromMdmTnv(this);

        protected override bool RequiredInfoAvailable(IStrategyResult sr)
        {
            if (DeviceFirmwareVersion?.IsUnknown == true)
            {
                sr.Bookmark = BookMarks.Configuration;
                LoadValue(sr, DlmsObjectId.Firmware_version_Fio_Aquo_NBioT, DlmsAttributeId.Attr2);
                DeviceFirmwareVersion.Renew(sr.MeterInfo.VF);
                return !DeviceFirmwareVersion.IsUnknown;
            }
            return true;
        }

        public override void UpdateTraceMeasureDTM(IStrategyResult sr)
        {
            InsertTmOrRemoveMeasures(sr);
            base.UpdateTraceMeasureDTM(sr);
        }

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodica (breve)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            //This method is intentionally left blank because for this meter we don't read periodicals informations yet
        }

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodica (lunga)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            //This method is intentionally left blank because for this meter we don't read periodicals configurations yet
        }

        protected override bool DBaseReadRequired => true;

        protected override bool DBCustomAcquisition()
        {
            //Su richiesta di Marco Librandi / Cosimo non richiediamo lo storico orario (mail di giovedì 30/01/2025 11:24)
            return false;
        }


        protected override void UpdateTraceMeasures(DlmsProfileElement profileElement, DateTime dtStart, DateTime dtEnd)
        {
            // Conversione in Ora Del dispositivo.
            dtStart = this.ThisDataManager.BaseTime.ConvertUTCToRemoteTime(dtStart);
            dtEnd = this.ThisDataManager.BaseTime.ConvertUTCToRemoteTime(dtEnd);
            base.UpdateTraceMeasures(profileElement, dtStart, dtEnd);
        }

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class UniTsFiorentiniAquoNbiotCommandsFromMdmTnv : UniTs12CommandsFromMdmTnv
        {
            public UniTsFiorentiniAquoNbiotCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy, true, false, PersistentStore.UNITSType.UDP_NBIOT)
            { }

            protected override byte GetTransport_service(PersistentStore.UNITSType type)
            {
                return 0xFF;
            }

            public override byte[] GetOBIS(ushort CF_Number)
            {
                //L'OBIS delle CF3, 4, 5, 6 del FIORENTINI_AQUO_NBIOT non è standard
                //CF3=0-0:66.0.128.3  CF4=0-0:66.0.128.4  CF5=0-0:66.0.128.5  CF6=0-0:66.0.128.6
                return new byte[] { 0x00, 0x00, 0x42, 0x00, 0x80, (byte)CF_Number };
            }

            protected override List<DlmsRequestData> CommandResetDiagnostic()
            {
                List<DlmsRequestData> lRequests = new();
                DataParametersBuilder dpb = new();
                dpb.AddLongUnsigned(268);  // Reset Client Flags 0x10C
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AlarmReset, DlmsAttributeId.Attr2, dpb.Lista));
                return lRequests;
            }

            protected override List<DlmsRequestData> Command_NightConsumption(byte liters, byte startHours, byte stopHours, byte remainingDay)  // To Check
            {
                DataParametersBuilder dpb = new();
                dpb.OpenStructure();
                dpb.AddUnsigned(liters);  // litri
                dpb.AddUnsigned(startHours);
                dpb.AddUnsigned(stopHours);
                dpb.AddUnsigned(remainingDay);  // 255 Per l'attivazione del modo permanente / 0 per disattivare il controllo
                dpb.CloseStructure();

                return new()
                {
                    new DlmsSetRequestData(DlmsObjectId.Night_Consumption, DlmsAttributeId.Attr2, dpb.Lista)
                };
            }

            protected override List<DlmsRequestData> Command_FlowThresholdSettings(byte leak, byte inverseFlow)
            {
                DataParametersBuilder dpb = new();
                dpb.OpenStructure();
                dpb.AddUnsigned(leak);
                dpb.AddUnsigned(inverseFlow);
                dpb.CloseStructure();

                return new()
                {
                    new DlmsSetRequestData(DlmsObjectId.Threshold_Settings, DlmsAttributeId.Attr2, dpb.Lista)
                };
            }


            protected override List<DlmsRequestData> Command_WaterConsumption(ushort maxLiterHourConsumtion, ushort maxDaysAtZeroConsumption)
            {
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.OpenStructure();
                dpb.AddLongUnsigned(maxLiterHourConsumtion);
                dpb.AddLongUnsigned(maxDaysAtZeroConsumption);
                dpb.CloseStructure();

                return new List<DlmsRequestData>()
                {
                    new DlmsSetRequestData(DlmsObjectId.Water_Consumption, DlmsAttributeId.Attr2, dpb.Lista)
                };
            }

            protected override List<DlmsRequestData> Command_WaterFreezingGuardTemp(double airfreeguard, double waterfreeguard)
            {
                // Da interfaccia arriva in Kelvin e va convertita in centesimi di grado celsius
                // Volendo scrivere 10°C dobbiamo indicare un valore long 10 * 100 = 1000

                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.OpenStructure();
                dpb.AddLong((short)((airfreeguard - 273.15) * 100));
                dpb.AddLong((short)((waterfreeguard - 273.15) * 100));
                dpb.CloseStructure();

                return new()
                {
                    new DlmsSetRequestData(DlmsObjectId.Water_FreezingGuardTemp, DlmsAttributeId.Attr2, dpb.Lista)
                };
            }

            protected override List<DlmsRequestData> CommandAutoConnect(CallingWindow[] cwArray)
            {
                if (cwArray.Length > 2)
                    throw new ArgumentException("Wrong array length for this device", "cwArray");

                if (!IsAllowed())
                    throw new InvalidOperationException("AutoConnect not allowed for this meter");

                foreach (var cw in cwArray)
                {
                    if (cw.start_day != 0xFF || cw.start_weekDay != 0xFF)
                        throw new ArgumentException("Wrong parameter for this device (Start Day or Start Week Day)", "cwArray");
                }

                DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41 pushSetup = new DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41(new TimeZoneHelper());

                //programmiamo solo il PushScheduler 1
                pushSetup.PushSchedulerA.ExecutionTime = ScheduleWindowsForPush(cwArray);
                pushSetup.PushSchedulerA.RandomisationStartInterval = RandomisationStartInterval(cwArray);

                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                DataParametersBuilder TmpListaParametri;

                //Finestre ExecutionTime
                TmpListaParametri = pushSetup.BuildParametersForScheduler(DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41.SchedulerType.PushSchedulerA);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushScheduler1, DlmsAttributeId.Attr4, TmpListaParametri.Lista));
                //Random start interval
                TmpListaParametri = pushSetup.BuildParametersForRandomisationStartInterval(DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41.SchedulerType.PushSchedulerA);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushSetup1, DlmsAttributeId.Attr5, TmpListaParametri.Lista));

                return lRequests;
            }

            protected override PreProtected_CF10 BuildScheduler(IEnumerable<DlmsDateTime> ddti)
            {
                //Nel FiorentiniAquoNBioT dobbiamo ripulire le finestre dello scheduler non utilizzate.
                PreProtected_CF10 result = base.BuildScheduler(ddti);

                for (int i = ddti.Count(); i < 2; i++)
                {
                    PropertyInfo PI = result.GetType().GetProperty($"Scheduler1ExecutionTime{i + 1}");
                    PI.SetValue(result, new DlmsDateTime());
                }
                return result;
            }

            protected override void UpdateDays(DlmsDateTime dt)
            {
                if (dt.day == 0xFF && dt.dayofweek == 0xFF)
                {
                    dt.day = 1;
                    dt.dayofweek = 0xD8;
                }
                else
                {
                    // Check su giorno e giorno settimana
                    if (dt.day > 3 && dt.day != 7)
                        throw new ArgumentException("Invalid Day number parameters");
                    if (dt.dayofweek != 0xD8)
                        throw new ArgumentException("Invalid Day of Week number parameters");
                }
            }
        }
    }
}
