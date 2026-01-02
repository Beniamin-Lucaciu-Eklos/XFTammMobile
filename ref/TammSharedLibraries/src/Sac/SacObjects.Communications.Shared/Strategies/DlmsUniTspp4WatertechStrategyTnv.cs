using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using static SACObjects.Communications.Strategies.DlmsUniTspp4ElsterThemisUnoStrategyTnv;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4WatertechStrategyTnv : DlmsUniTspp4StrategyTnv
    {
        public DlmsUniTspp4WatertechStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            AssociationReleaseRequest = ReleaseRequestReason.normal;
            BaseDataMan = new DlmsUniTspp4WatertechDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
            GestoreClock = new ClockHandlerDateTimeTnv(this);  //La TMZ non viene aggiustata se viene trovata errata
            ConfigurationRequired = false;
            ForceAskStatusValve = true;
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new ElsterThemisUnoUniTsCommandsFromMdmTnv(this);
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
            ClockHandler customClockHandler = new ClockHandlerWatertechTnv(this);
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
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Image block size is fixed for Watertech devices");
            return 180;
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd3(KDL, Hash, ActivationDate);
        }

        protected override string FirmwareActivationDate(DateTime ActivationDate)
        {
            byte UNITS_day_of_week = DlmsDataManagerTnv.GetUniTsDayOfWeek(ActivationDate.DayOfWeek);
            return DlmsDataManagerTnv.DateToCosemString(ActivationDate.Year, ActivationDate.Month, ActivationDate.Day, UNITS_day_of_week);
        }

        #endregion

    }
}


