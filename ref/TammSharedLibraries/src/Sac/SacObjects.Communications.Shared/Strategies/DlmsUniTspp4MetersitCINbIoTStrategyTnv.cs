using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4MetersitCINbIoTStrategyTnv : DlmsUniTspp4MetersitNbIoTStrategyTnv
    {
        public DlmsUniTspp4MetersitCINbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUniTspp4MetersitCINbIoTDataManagerTnv();
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
            IsGetWithListSupported = true;
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTsMetersitCINbIoTCommandsFromMdmTnv(this, true);
            }
        }

        protected override bool DBCustomAcquisition()
        {
            // Occorre leggere l'OBIS 0-0:99.1.4.255  (Load profile with diagnostic and recording period 1 hour)

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Skipping procedure for communication error ({executeResult})");
                return false;
            }

            if (anagrafica.DTI.Date >= DateTime.Today)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Skipping procedure for invalid start date ({anagrafica.DTI.Date})");
                return false;
            }

            bool DataAcquired = false;
            DlmsDataManagerHelper.DlmsProfileElement profileElement = DlmsUniTspp4MetersitCINbIoTDataManagerTnv.MetersitCIHourly_ProfileElement;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Custom read for obis {profileElement.Obis}");

            //Il selettore, per MetersitCIHourly_ProfileElement, deve essere Clock e non Unix, alla fine lo riportiamo ad Unix
            dlmsProtocolTnv.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Clock);
            int ReceivedDays = 0;    //numero di richieste totali: da limitare per non allungare la comunicazione

            IEnumerable dbIterator = GetDBIterator(profileElement.Periodo);
            OutType[] lGrandezzeLoggate = profileElement.CapturedEntity.Select(ot => ot.GrandezzaTM).ToArray();

            foreach (DateTime dt in dbIterator)
            {
                if (lGrandezzeLoggate.Where(t => t != OutType.None).All(k => IsMeasurePresent(k, dt)))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Data available for {dt:d}");
                    continue;
                }

                DateTime dtCoreTimeRemote, StartTime, EndTime, EndOfGasDayRemote;

                //Lettura del load profile di un giorno in 4 step

                const int numeroOreRichieste = 6;

                //L'ora nel MetersitCIHourly_ProfileElement è il classico clock in octetstring quindi
                //suppongo sia in ora remota del meter e non in UTC. Da verificare

                dtCoreTimeRemote = dt + dlmsBaseDataManagerTnv.BaseTime.OFG;
                EndOfGasDayRemote = dt.AddDays(1) + ThisDataManager.BaseTime.OFG;

                bool DoIt = true;
                int Step = 0;
                //Memorizzo le date delle richieste effettuate per facilitare il rollback nel caso di acquisizione parziale a causa di errore
                List<string> RequestDate = new List<string>();

                //Se manca il giorno 03/05 devo chiedere da 03/05 ore 07:00 a 04/05 ore 06:00
                //perchè il giorno gas 03/05 inizia alle ore 07:00 e finisce il 04/05 alle ore 06:00

                while (DoIt)
                {
                    //Esempio per (TMZ=4 estivo) 
                    //Remote time                           
                    //07:00 -> 13:00                        
                    //14:00 -> 20:00                        
                    //21:00 -> 03:00                       
                    //04:00 -> 06:00


                    StartTime = dtCoreTimeRemote + TimeSpan.FromHours(1 + Step * numeroOreRichieste);
                    EndTime = dtCoreTimeRemote + TimeSpan.FromHours((Step + 1) * numeroOreRichieste);

                    //Mi fermo alla fine del giorno gas. Dopo la prossima richiesta uscirò dal while
                    if (EndTime >= EndOfGasDayRemote)
                    {
                        EndTime = EndOfGasDayRemote;
                        DoIt = false;
                    }

                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking {profileElement.Obis} for records between {StartTime} and {EndTime}");
                    try
                    {
                        DataAcquired = ReadSelection(profileElement.Obis, StartTime, EndTime);
                        RequestDate.Add(StartTime.ToString());
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error($"ID {anagrafica.IDTLT} - {ex.Message}");
                        //Serve solo per non saltare troppo lontano prima di fare la cancellazione dei dati parziali relativi al giorno gas chiesto
                        DataAcquired = false;
                    }

                    if (!DataAcquired)
                    {
                        //Rimuovo i dati parziali che fino ad adesso ho ricevuto correttamente
                        dlmsBaseDataManagerTnv.ElementsForPostProcess.RemoveAll(t => RequestDate.Contains(t.Request.lParamList[0].value));

                        if (executeResult != MeterCommunicationResult.OK_OK)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Skipping procedure for communication error ({executeResult})");
                        }
                        dlmsProtocolTnv.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Unix);
                        return DataAcquired;
                    }
                    Step++;
                }

                //Uscita senza errori. Se sono qui, significa che ho recuperato correttamente i dati.
                //Posso aggiornare le TM e il numero di giorni correttamente ricevuti
                UpdateTraceMeasures(profileElement, dt, dt.AddDays(1).AddSeconds(-1));
                ReceivedDays++;

                //Per limitare il traffico giornaliero interrompo le letture dopo un certo numero
                if (ReceivedDays >= MAX_NUMBER_OF_TRACEDAYS_PER_SESSION)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Interrupt requests to save time after {ReceivedDays} days received");
                    break;
                }
            }
            dlmsProtocolTnv.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Unix);
            return DataAcquired;
        }


        #region periodiche
        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica veloce (ogni PUPD giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
            EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr3));
        }

        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica lenta (ogni PUPP giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            //Nella SetCustomEntitiesForPeriodicConfigurationRead della classe padre DlmsUniTspp4MetersitNbIoTStrategyTnv c'è la PGV
            //che per questo meter non esiste quindi ristabilisco la configurazione originale.
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.Pdr, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2));
        }

        #endregion


        protected override bool LoadSnapshot(IStrategyResult sr)
        {
            return LoadValue(sr, DlmsObjectId.CompactFrame49, DlmsAttributeId.Attr2);
        }

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class UniTsMetersitCINbIoTCommandsFromMdmTnv : UniTs12CommandsFromMdmTnv
        {
            //Derivando direttamente da UniTs12CommandsFromMdmTnv evitiamo i controlli sulla versione firmware che per il METERSIT_CI non dovrebbero avere senso
            public UniTsMetersitCINbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy, bool isUniTs) : base(strategy, isUniTs, false, UNITSType.UDP_NBIOT)
            { }

            protected override void NullifyAuthenticationCredentials(DataParametersBuilder data) // Ovveride per Username e Password con lunghezza 0
            {
                data.OpenStructure();
                data.AddOctetString(string.Empty);
                data.AddOctetString(string.Empty);
                data.CloseStructure();
            }

        }
    }
}
