using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTsPp4FiorentiniHmIconNbIoTStrategyTnv : DlmsUniTs13StrategyTnv
    {
        public DlmsUniTsPp4FiorentiniHmIconNbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUniTs13Pp4HmIconDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);

            BaseDataMan.EventsInfoMapper = EventInfoMapper;

            //Gestione della versione FW
            DeviceFirmwareVersion = new SamgasFirmwareVersion(anagrafica.VF);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Assuming VF is {DeviceFirmwareVersion}");
        }


        #region Firmware dowload


        protected double MaxDefaultConnectionLenghtInSecondsWithSuperCap { get { return 115; } }  //Da mail di Federico Bruni del lunedì 27/02/2023 11:30 (e successivo colloquio telefonico)


        protected override void PreSetFirmwareUpdateParameters()
        {
            MaxConnectionLengthInSeconds = (int)GetMaxConnectionLength();
            MaxNumberOfMessagesPerDownloadSession = GetMaxNumberOfBlocks();
        }

        //TMBL [SHARING ConfigurationManager]
        protected int GetMaxNumberOfBlocks()
        {
            return SacApplication.Current.Options.MaxBlocksDownloadSession ?? 2500;  //Disabilitiamo per default la limitazione del numero di pacchetti, rimane solo quella sulla lunghezza della comunicazione
            //int? maxBlocksDownloadSession = SacApplication.Current.Options.MaxBlocksDownloadSession;

            //if (maxBlocksDownloadSession is null)
            //    maxBlocksDownloadSession = 2500;  //Disabilitiamo per default la limitazione del numero di pacchetti, rimane solo quella sulla lunghezza della comunicazione 

            //return maxBlocksDownloadSession.Value;
        }

        //TMBL [SHARING ConfigurationManager]
        protected double GetMaxConnectionLength()
        {
            return SacApplication.Current.Options.MaxConnectionLengthInSeconds ?? 115;  //Da mail di Federico Bruni del lunedì 27/02/2023 11:30 (e successivo colloquio telefonico)
            //var maxConnectionLength = SacApplication.Current.Options.MaxConnectionLengthInSeconds;

            //if (maxConnectionLength is null)
            //    maxConnectionLength =   MaxDefaultConnectionLenghtInSecondsWithSuperCap; //Diverso per GPRS ed NB-IoT

            //return maxConnectionLength.Value;
        }

        #endregion Firmware download



        #region Eventi

        //Nel FIORENTINI_HM_ICON_NBIOT il metrological event logbook è zero-based, perciò anche se il counter ha valore X,
        //per accedere all'ultimo evento si deve usare l'indice (X-1).
        protected override bool CheckMetrologicalEvents(IStrategyResult sr, ushort cnt)
        {
            if (cnt == 0)
                return false;
            return base.CheckMetrologicalEvents(sr, (ushort)(cnt - 1));
        }

        #endregion Eventi



        #region Periodiche

        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            base.SetCustomEntitiesForPeriodicInformationRead(EntitiesToRead);

            EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr2));
        }

        #endregion Periodiche



        #region COMANDI FIORENTINI_HM_ICON_NBIOT ==============================================================================================================

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get { return new UniTsHmIconNbIoTCommandsFromMdmTnv(this, false, false, UNITSType.UDP_NBIOT); }
        }


        public class UniTsHmIconNbIoTCommandsFromMdmTnv : UniTs13CommandsFromMdmTnv
        {
            public UniTsHmIconNbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy, bool Use_UNITS_Strategy, bool useCF41, UNITSType type) : base(strategy, Use_UNITS_Strategy, useCF41, type)
            {
            }

            #region Override usati nel setting dei PushScheduler

            //TODO: questo ovverride è identico a quello del FIORENTINI_SSM_250ICON_LTE ma le gerarchie di derivazione sono diverse.
            //Cercare di evitare la duplicazione di codice
            protected override IEnumerable<DlmsDateTime> ConvertDateTime(IEnumerable<string> Par, bool useUtcTime)
            {
                //Il FIORENTINI_HM_ICON_NBIOT non ripulisce in automatico le finestre dello scheduler non utilizzate
                //per cui dobbiamo farlo noi settando le parti non specificate a FFFFFFFF FFFFFFFFFF
                return base.ConvertDateTime(Par, useUtcTime).Concat(Enumerable.Repeat(new DlmsDateTime(), 7 - Par.Count()));
            }

            #endregion Override usati nel setting dei PushScheduler
        }

        #endregion COMANDI FIORENTINI_HM_ICON_NBIOT =========================================================================================

    }
}
