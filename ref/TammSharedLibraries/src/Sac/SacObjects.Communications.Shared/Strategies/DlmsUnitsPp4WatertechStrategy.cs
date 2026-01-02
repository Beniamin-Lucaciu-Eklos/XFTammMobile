using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUnitsPp4WatertechStrategy : Dlms_UNITSpp4_Strategy
    {
        public DlmsUnitsPp4WatertechStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            AssociationReleaseRequest = ReleaseRequestReason.normal;
            BaseDataMan = new Dlms_UNITSpp4_Watertech_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            GestoreClock = new ClockHandlerDateTime(this);  //La TMZ non viene aggiustata se viene trovata errata
            ConfigurationRequired = false;
            ForceAskStatusValve = true;
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new Dlms_UNITSpp4_Elster_ThemisUno_Strategy.Elster_ThemisUno_UniTs_CommandsFromMDM(this);
            }
        }

        protected override UInt32? GetFrameCounter()
        {
            //Per i Watertech è stato deciso di chiedere il Frame counter tutte le volte in seguito alla telefonata di 
            //Daniele Di Stefano di D&D (il programmatore) il 01/12/2022
             return FrameCounterReadRemote();
        }

        protected override bool ExecuteStandardStrategy(IStrategyResult sr)
        {
            bool someDataCollected = false;

            // Prima di tutto leggo le misure giornaliere
            sr.Bookmark = BookMarks.Readings;
            someDataCollected |= AskDbases(sr);

            // Aggiusto il clock
            sr.Bookmark = BookMarks.Clock;
            ClockHandler customClockHandler = new ClockHandlerWatertech(this);
            someDataCollected |= customClockHandler.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeededLimited, false);

            // Periodiche    
            sr.Bookmark = BookMarks.Periodics;
            AskForPeriodicData(sr, ref someDataCollected);

            return someDataCollected;
        }

        #region Periodiche

        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica veloce (ogni PUPD giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
            EntitiesToRead.AddRange(ValveInfoGroup);
        }

        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(PgvInfoGroup);           
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK || executeResult == MeterCommunicationResult.OK_WarningUserCode)
            {
                base.AskForMeterInformation(sr, ref bResultFilled);
                try
                {
                    if (AskValue(DlmsObjectId.EventCounter, DlmsAttributeId.Attr2, out object valore))
                    {
                        bResultFilled |= CheckNonMetrologicalEvents(sr, (UInt16)valore);
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception: {ex.Message}", ex);
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Meter information not collected for {executeResult}");
            }
        }

        #endregion

        #region firmware
        protected override uint GetImageBlockSize()
        {
            LoggerManager.Debug("ID {0} - Image block size is fixed for Watertech devices", anagrafica.IDTLT);
            return 180; 
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd3(KDL, Hash, ActivationDate);
        }

        protected override string FirmwareActivationDate(DateTime ActivationDate)
        {
            byte UNITS_day_of_week = Dlms_DataManager.GetUniTsDayOfWeek(ActivationDate.DayOfWeek);
            return Dlms_DataManager.DateToCosemString(ActivationDate.Year, ActivationDate.Month, ActivationDate.Day, UNITS_day_of_week);
        }

        #endregion

    }
}


