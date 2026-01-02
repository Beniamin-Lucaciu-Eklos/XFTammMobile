using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTsPp4WatertechNbiotStrategyTnv : DlmsUniTspp4StrategyTnv  // Clyde CS
    {
        public DlmsUniTsPp4WatertechNbiotStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUniTspp4WatertechDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            CF_For_Billing = 49;
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 4;
            ConfigurationRequired = false;
            SetProtocolBehaviourForNbiotDevice();
            IsGetWithListSupported = true;
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTsWatertechNbIoTCommandsFromMdmTnv(this);
            }
        }

        protected override void UpdateTraceMeasures(DlmsProfileElement profileElement, DateTime dtStart, DateTime dtEnd)
        {
            //Siccome prima della richiesta ho tolto 1 giorno ora devo aggiungerlo per creare correttamente le trace measure
            dtStart = dtStart.AddDays(1);
            dtEnd = dtEnd.AddDays(1);
            base.UpdateTraceMeasures(profileElement, dtStart, dtEnd);
        }

        #region Firmware Update

        /// <summary>
        /// Introduce un ritardo artificiale per consentire al meter di cancellare correttamente l'aggiornamento precedente
        /// </summary>
        /// <param name="firmwareSignature"></param>
        /// <returns></returns>
        protected override bool ImageTransferInitiated()
        {
            LoggerManager.Debug("ID {0} - Start 12 seconds of sleep...", anagrafica.IDTLT);
            System.Threading.Thread.Sleep(12000);  //Ritardo di 12 secondi richiesto da Watertech
            LoggerManager.Debug("ID {0} - End sleep", anagrafica.IDTLT);
            return true;
        }

        /// <summary>
        /// Forza l'invio del primo pacchetto del firmware
        /// </summary>
        /// <returns></returns>
        protected override bool ForceSendFirstPacket(string firmwareFileName)
        {
            //Per il Watertech NBIOT non possiamo basarci sull'informazione del primo pacchetto mancante
            //per inviargli il primo pacchetto (loro bug) per cui dobbiamo forzare l'invio.

            //Recupero l'informazione che non abbiamo mai spedito il primo pacchetto
            //ovvero da ImageTransferProgress
            if (ImageTransferProgress.NextToTransfer != 0)
            {
                return true; //Se sono a qui il download è già in corso e non spedisco niente
            }

            return SendFirstBlock(firmwareFileName);

        }


        /// <summary>
        /// Forzatura dell'invio del primo pacchetto per ovviare al bug Watertech (mail U. Manzoli del 03/02/2025)
        /// </summary>
        /// <param name="firmwareSignature"></param>
        /// <returns>Se false termino il download perchè è avvenuto un errore grave</returns>
        protected bool SendFirstBlock(string firmwareFileName)
        {
            uint imageBlockSize = GetImageBlockSize();
            int readResult = availableCommands.FirmwareCache.Read(firmwareFileName, 0, imageBlockSize, out byte[] blockdata);
            if (readResult != 0)
            {
                // Impossibile leggere il file specificato (errore grave, bisogna interrompere)
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error reading block n. 0 from file {firmwareFileName}: image transfer aborted");
                return false;
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Downloading block n. 0");

            DlmsReceivedData TransferResult = ImageBlockTransfer(0, blockdata);
            if (TransferResult.DlmsResult == DlmsResult.NoAnswer || TransferResult.DlmsResult == DlmsResult.TemporaryFailure)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Exiting while downloading block n. 0, image transfer delayed");
                return true; // Fa continuare, step successivo deciderà come terminare
            }
            if (TransferResult.DlmsResult != DlmsResult.Success)
            {
                // l'apparato ha inviato una risposta negativa (errore grave, bisogna interrompere)
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error while downloading block n. 0, image transfer aborted");
                return false;
            }
            ImageTransferProgress++;
            return true;
        }


        protected override uint GetImageBlockSize()
        {
            LoggerManager.Debug("ID {0} - Image block size is fixed for Watertech devices", anagrafica.IDTLT);
            return 450;
        }

        protected override StatoComando ImageVerify()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit verification not available on {anagrafica.COST}");
            return StatoComando.InProgress;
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

        protected override StatoComando ImageActivate()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit activation not available on {anagrafica.COST}");
            return StatoComando.Ok;
        }

        #endregion

        #region periodiche

        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica veloce (ogni PUPD giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
            EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr3));
        }

        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica lenta (ogni PUPP giorni)
        /// </summary>
        /// <param name="EntityToRead"></param>
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            //Rispetto al vecchio aggiungo PDR e OFG
            base.SetCustomEntitiesForPeriodicConfigurationRead(EntitiesToRead);
            EntitiesToRead.Add((DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2));
        }

        #endregion

        public override void End()
        {
            //Per i meter Connection-less (UDP) la trasmissione non deve terminare con il Global Script 22
            //In questo caso viene fatta la chiusura del socket TCP di collegamento tra Receiving e NMRT
            //Valutare se può creare problemi al NMRT
            dlmsProtocolTnv.EndSession(false);
        }

    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTsWatertechNbIoTCommandsFromMdmTnv : UniTs12CommandsFromMdmTnv  // Clyde CS
    {
        public UniTsWatertechNbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy, true, false, UNITSType.UDP_NBIOT)
        { }

        protected override byte GetTransport_service(UNITSType type)
        {
            return 0xFF;
        }

        public override DataParametersBuilder composePushObjectList(ushort CF_Number)
        {
            //Attenzione, non c'è un controllo sulla CF scelta, c'è solo sul fatto se sia o meno un numero.

            byte[] OBIS = GetOBIS(CF_Number);
            DataParametersBuilder parametersList = new DataParametersBuilder();
            parametersList.OpenArray();
            parametersList.OpenStructure();

            parametersList.AddLongUnsigned(0x3E);       //Class_id 62
            parametersList.AddOctetString(OBIS);        //OBIS CF
            parametersList.AddInteger(0x02);            //Attribute
            parametersList.AddLongUnsigned(0x0000);     //0x0000 = identifies the whole attribute;

            parametersList.CloseStructure();

            //Watertech ha interpretato la norma come un array di 2 elementi di cui uno tutti zero
            //Mail di Watertech di Alessandro Polo del 12/09/2024

            parametersList.OpenStructure();

            parametersList.AddLongUnsigned(0x00);       //Class_id 62
            parametersList.AddOctetString(new byte[] { 0x00, 0x00, 0x00, 0x00, 00, 00 });        //OBIS CF
            parametersList.AddInteger(0x00);            //Attribute
            parametersList.AddLongUnsigned(0x0000);     //0x0000 = identifies the whole attribute;

            parametersList.CloseStructure();

            parametersList.CloseArray();

            return parametersList;
        }
    }
}
