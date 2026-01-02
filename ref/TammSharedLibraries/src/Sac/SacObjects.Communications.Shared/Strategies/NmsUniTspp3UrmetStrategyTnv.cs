using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class NmsUniTspp3UrmetStrategyTnv : NmsUniTspp3StrategyTnv
    {
        public NmsUniTspp3UrmetStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            base.BaseDataMan = new NmsDlmsUrmetDataManagerTnv(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DST != DSTValue.Disabled);
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(200); //Tempo indicato da Scarano Nazario con mail del 8/10/2015 12:09
            dlmsProtocolTnv.InactivityTimeouts.WaitingBody = TimeSpan.FromSeconds(150);   //Timeout incrementato (20->45->150) perché sono stati rilevati alcuni casi in cui non è sufficiente (mail del 12/06/2017 11:26 di Angela Becattini su GEI) (Richiesta 11/2017 di Gabriele per prove Fiorentini)
            ManSecLvl = ManagementSecurityLevel.Pre_established;
            Option_MaintenanceWindow = MaintenanceWindowOptions.ConfigForV1FAQ;
            PUBLIC_ASSOCIATION_ACTIVE_DURING_PRESTABILISHED = true;
            Broadcast_Options.MAX_NUMBER_OF_ELEMENTS_PER_SET = 1;

            DeviceFirmwareVersion = new UrmetFirmwareVersion(anagrafica.VF);
            UpdateStrategyOptionsWithVersion();
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Assuming VF is {DeviceFirmwareVersion}");
        }

        protected override UInt32 BlackListCapacity(UInt32 WhiteList) => WhiteList;  //Per l'Urmet la Black list ha le stesse dimensioni della White list, se si supera la sua capacità non si può più rileggere il contenuto
        protected override void UpdateStrategyOptionsWithVersion()
        {
            if (DeviceFirmwareVersion.IsAtLeast(6, 3, 1))                                        //Compact almeno (6).3.1
            {
                // Da prove effettuate su versione 6.5.2 abbiamo visto che Urmet si aspetta
                // ancora la maintanceWindow all'interno di un array
                // anche se nella loro documentazione dicono di averla cambiata. Da valutare le successive versioni firmware
                Option_MaintenanceWindow.WindowsArray = true;
                Option_CommandExpirationTimeInsteadOfTimeToLive = true;
                Option_AutoconnectDestinationListType = DlmsDataType.OctetString;
            }
            else if (DeviceFirmwareVersion.IsConformTo(3) && DeviceFirmwareVersion.IsAtLeast(3, 6, 1))    //Universal almeno (3).6.1
            {
                //Option_MaintenanceWindow.WindowsArray = false;                        Da verificare dopo mail da Scarano Nazario
                Option_CommandExpirationTimeInsteadOfTimeToLive = true;
                //Option_AutoconnectDestinationListType = DlmsDataType.OctetString;     Da verificare dopo mail da Scarano Nazario
            }
        }

        protected override bool SelectiveAccessToDetection { get { return DeviceFirmwareVersion.IsAtLeast(2, 5, 6); } }

        protected override UInt32? FrameCounterReadLocal()
        {
            return null;    //Il dispositivo non rsponde con i NAK quindi meglio procedere con la lettura da remoto
        }

        protected override DlmsObjectId[] VfObjects => new DlmsObjectId[] { DlmsObjectId.ActiveFirmwareIdentifier0 };

        protected override byte[] GetDeviceSysT
        {
            get
            {
                //La versione HW 03 usa un System Title come da norma per i meter
                //Se la versione firmware non è nota si suppone che sia un concentratore recente per cui il ST è a norma
                if (DeviceFirmwareVersion.IsUnknown || DeviceFirmwareVersion.IsAtLeast(3, 0, 0))
                    return DlmsProtocol.GetSysT(anagrafica.IDTLT);
                else
                    return Encoding.ASCII.GetBytes("CONCLATO");
            }
        }

        #region Opzioni

        protected override int MAX_Command_Buffer_Size
        {
            get
            {
                return dlmsProtocolTnv.ContextInfo.NegotiatedMaxPduSize / 20;     //TODO: Definire meglio quando è in produzione il nuovo FW + veloce
            }
        }

        #endregion

        #region BROADCAST

        //Se ci fosse bisogno di un Array per i GW occorre virtualizzare
        protected override DataParametersBuilder BuildParametersForMaintenanceWindows(PreProtected_MaintenanceWindow mcr)
        {
            int number_of_transmission_window = mcr.WindowStartTimes.Length;
            if (number_of_transmission_window > 4)
                throw new FormatException($"Superato il massimo numero di finestre di trasmissione in una finestra di manutenzione {number_of_transmission_window} invece di 4 ");

            DataParametersBuilder MaintenanceWindowsParameters = new DataParametersBuilder();
            MaintenanceWindowsParameters.OpenArray();
            PrepareParametersForMaintenanceWindow(MaintenanceWindowsParameters, mcr, Option_MaintenanceWindow);
            MaintenanceWindowsParameters.CloseArray();
            return MaintenanceWindowsParameters;
        }

        #endregion

        #region Periodiche

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodiche veloci (ogni PUPD giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Clear();
        }

        #endregion

        #region Arruolamenti

        public override List<IStatusCommand> CheckEnrollmentFailure(List<INetworkDetections> newDetections)
        {
            List<IStatusCommand> result = new List<IStatusCommand>();
            //Capita che non si riesca ad arruolare perchè la WhiteList contiene elementi extra e si superi così il max degli
            //arruolamenti, in questi casi il result è OtherReason e può valere la pena fare una verifica
            if (Enrollment_Result == DlmsResult.OtherReason && AskValue(DlmsObjectId.WhiteList, DlmsAttributeId.Attr2, out object WhiteList))
            {
                try
                {
                    //Verifica che i MAC address arruolati siano quelli segnalati nelle detections
                    List<MacAddress> enrolled = DlmsUniTsPxxDataManagerTnv.ExtractWhiteListEnrolled(WhiteList);
                    List<MacAddress> intrusi = enrolled.Except(newDetections.Where(t => t.FSA == FSAType.Enrolled).Select(k => k.mID)).ToList();
                    if (intrusi.Count > 0)
                    {
                        return DismissRequest(intrusi);
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception during intrusion check: {ex.Message}");
                }
            }
            return result;
        }

        protected override byte Build_WhiteListControlInformation(MacAddress mac)
        {
            if (mac.Indirizzo[0] == 0x93 && mac.Indirizzo[1] == 0x36) //ldn(MTS) -> mac(0x9336) Metersit
                return LIGHT_SYNC_ENABLED;
            else
                return WHITE_LIST_CONTROL_INFORMATION_DEFAULT;
        }
        #endregion

        #region Aggiornamento Firmware

        protected override uint GetImageBlockSize()
        {
            if (DeviceFirmwareVersion.IsAtLeast(3, 2, 5))        //Questa condizione è valida per la Universal, non so nulla della Compact
            {
                return AskImageBlockSize();
            }
            else
                return 64000;   //Come da mail di Scarano Nazario di mercoledì 01/02/2017 10:17
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            if (DeviceFirmwareVersion.IsAtLeast(6))
            {
                //Compact
                if (DeviceFirmwareVersion.IsAtLeast(6, 3, 1))
                    return BuildImageIdentifierStd3(KDL, Hash, ActivationDate); //Da 6.3.1 l'interpretazione è concatenazione di stringhe (senza BER)
                else
                    return BuildImageIdentifierStd2(KDL, Hash, ActivationDate); //Prima è concatenazione di stringhe codificate in BER
            }
            else
            {
                //Universal
                if (DeviceFirmwareVersion.IsAtLeast(3, 6, 0))
                    return BuildImageIdentifierStd3(KDL, Hash, ActivationDate); //Da 3.6.0 l'interpretazione è concatenazione di stringhe (senza BER)
                else
                    return BuildImageIdentifierStd2(KDL, Hash, ActivationDate); //Prima è concatenazione di stringhe codificate in BER
            }
        }

        //Nella VF 3.2.10 la numerazione dei blocchi è 1-based
        //Anche nella VF 3.2.11 abbiamo notato (AP 19/05/2020) che la numerazione è 1-based
        //Dalla 3.6.1 in poi per Universal e 6.3.1 in poi per il Compact dovrebbero tutte avere numerazione 0-based (mail Scarano 19/05/20 11:32)
        protected override DlmsReceivedData ImageBlockTransfer(uint uiCurrentBlockID, byte[] blockdata)
        {
            //base.GetFirstNonTransferredBlockNumber();   //Per log di debug
            if (DeviceFirmwareVersion.IsAtLeast(6))
            {
                //Compact
                if (!DeviceFirmwareVersion.IsAtLeast(6, 3, 1))
                    uiCurrentBlockID++;
            }
            else
            {
                //Universal
                if (!DeviceFirmwareVersion.IsAtLeast(3, 6, 1))
                    uiCurrentBlockID++;
            }
            return base.ImageBlockTransfer(uiCurrentBlockID, blockdata);
        }

        //Nella VF 6.3.1 la numerazione dei blocchi è 0-based (a norma)
        //Nella VF 3.2.11 abbiamo notato (AP 19/05/2020) che la numerazione è 1-based
        //Nella VF 3.2.10 beta la numerazione dei blocchi è 1-based
        //Nella VF 3.2.3 la numerazione dei blocchi è 1-based ma la richiesta di ultimo blocco può tornare 0
        //da verificare come si comporta in caso di interruzione (cioè se mette 0 solo all'avvio o se invece
        //lo gestisce sempre correttamente)
        //Dalla 3.6.1 in poi per Universal e 6.3.1 in poi per il Compact dovrebbero tutte avere numerazione 0-based (mail Scarano 19/05/20 11:32)
        protected override uint GetFirstNonTransferredBlockNumber()
        {
            uint result = base.GetFirstNonTransferredBlockNumber();
            if (result > 0)
            {
                if (DeviceFirmwareVersion.IsAtLeast(6))
                {
                    //Compact
                    if (!DeviceFirmwareVersion.IsAtLeast(6, 3, 1))
                        --result;
                }
                else
                {
                    //Universal
                    if (!DeviceFirmwareVersion.IsAtLeast(3, 6, 1))
                        --result;
                }
            }
            return result;
        }

        //La VF 3.2.10 genera una risposta DLMS malformata se la verifica è in corso.
        protected override StatoComando ImageVerify()
        {
            LoggerManager.Debug("ID {0} - Explicit verify not available on URMET device", anagrafica.IDTLT);
            return StatoComando.Ok;
            //try
            //{
            //    return base.ImageVerify();
            //}
            //catch (Exception ex)
            //{
            //    if (ex.Message == "XmlPdu._ActionResult: case range")
            //    {
            //        LoggerManager.Info("ID {0} - Exception reading verification result: assuming still pending", anagrafica.IDTLT);
            //        return StatoComando.InProgress;
            //    }
            //    throw;
            //}
        }

        protected override StatoComando ImageActivate()
        {
            LoggerManager.Debug("ID {0} - Explicit activation not available on URMET device", anagrafica.IDTLT);
            return StatoComando.Ok;
        }

        #endregion
    }
}