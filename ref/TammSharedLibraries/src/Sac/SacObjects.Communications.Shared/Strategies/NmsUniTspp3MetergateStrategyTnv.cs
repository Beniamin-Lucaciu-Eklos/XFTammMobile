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
    public class NmsUniTspp3MetergateStrategyTnv : NmsUniTspp3StrategyTnv
    {
        public NmsUniTspp3MetergateStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            //Inizializzazione informazioni specifiche --------------------------------------------------------------
            base.BaseDataMan = new NmsDlmsMetergateDataManagerTnv(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DST != DSTValue.Disabled);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;

            base.MaxNumberOfMessagesPerDownloadSession = 100;

            PresetContext.NegotiatedMaxPduSize = 1024;
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(30);    //Abbasso il valore di default perché il concentratore Digicom ha un timeout di (forse) 30 secondi
            GestoreClock = new ClockHandlerMetergateTnv(this);
            GestoreClock.LimitToSkipSetClock.Upper = TimeSpan.MaxValue;
            SINGLE_ENROLLMENT_REQUEST_SIZE = 20;    //Simone//Molto probabilmente è un limite dato dal tempo di esecuzione piuttosto che da limiti di memoria. Provare ad aumentare il tempo di TimeOut ed il numero di Arruolamenti?
            Broadcast_Options.PDU_PER_ENTRY_IN_BROADCAST_COMMAND_QUEUE = 1;  //è così in Metergate, per la norma è 100
            Broadcast_Options.PAD_ARRAY_ELEMENT_TO_MAX = false;
            //INIT
            DeviceFirmwareVersion = new DeviceFirmwareVersion(anagrafica.VF);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Assuming VF is {DeviceFirmwareVersion}");
            Option_MaintenanceWindow.WindowsArray = false;
            Option_MaintenanceWindow.OffsetInSeconds = false;
        }

        /// <summary>
        /// Inserisce un ritardo tra un blocco di comandi e l'altro per dare tempo al GW di memorizzarli nella propria Command Queue (usato per Metergate)
        /// </summary>
        public override void DelayBetweenCommandBlocks()
        {
            //LoggerManager.Debug("ID {0} - Aspetto 7 secondi...", anagrafica.IDTLT);
            System.Threading.Thread.Sleep(7000);
        }


        //Modifica inserita per evitare che gli errori del Metergate facciano interrompere il treasferimento
        //Fare attenzione che così facendo non si hanno più esiti KO!!!!
        protected override DlmsReceivedData ImageBlockTransfer(uint uiCurrentBlockID, byte[] blockdata)
        {
            DlmsReceivedData ReceivedData = base.ImageBlockTransfer(uiCurrentBlockID, blockdata);
            if (ReceivedData.DlmsResult == DlmsResult.OtherReason)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error of type 'OtherReason' converted to TimeOut to allow resume");
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                ReceivedData.DlmsResult = DlmsResult.NoAnswer;
            }
            return ReceivedData;
        }

        protected override UInt16? GetEventEnd()
        {
            UInt16? result = base.GetEventEnd();
            if (result.HasValue)
                return (UInt16)(result.Value - 1);
            return null;
        }

        protected override List<INetworkDetections> ImportDetections(DlmsObjectId ObjId, FSAType DetectionType, UInt32? lowLimit, UInt32? uppLimit, out bool CompleteRead)
        {
            if (!(DeviceFirmwareVersion.IsAtLeast(1, 11)))
                return base.ImportDetections(ObjId, DetectionType, lowLimit, uppLimit, out CompleteRead);

            const int BUFFER_SIZE = 17; //questa è una dimensione presunta, potrebbe dipendere dalla RAM a disposizione del device?
            object Obj;
            List<INetworkDetections> Result = new List<INetworkDetections>();

            AskValue(ObjId, DlmsAttributeId.Attr7, out Obj);
            UInt32 Detections = (uint)Obj;
            UInt32 MaxReads = (uint)(Detections / BUFFER_SIZE + ((Detections % BUFFER_SIZE != 0) ? 1 : 0)) + 1;   //Uso questo valore come massimo
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - There are '{Detections}' elements in {ObjId}: max {MaxReads} parts required");
            //Ripeto la lettura finché non sono stati letti tutti gli elementi, ovvero:
            //Limite 1: il numero di elementi ottenuto è 0
            //Limite 2: il numero di elementi ottenuto è minore del precedente
            //Limite 3: sono stati letti tutti gli elementi presenti nel Profile Generic
            //Limite 4: è stato raggiunto il limite massimo di iterazioni prima calcolato
            uint AlreadyRead = 0;
            int LastRead = 0;
            int i = 0;
            bool TotalRequest = (lowLimit == null || uppLimit == null);
            while (true)
            {
                bool result = (TotalRequest) ?
                    AskValue(ObjId, DlmsAttributeId.Attr2, out Obj) :
                    AskValue(ObjId, DlmsObjectId.UNIXtime, DlmsAttributeId.Attr2, lowLimit, uppLimit, out Obj);

                List<INetworkDetections> TmpResult;
                if (result)
                {
                    TmpResult = NmsDlmsUniTsDataManagerTnv.ExtractDetectionsList(Obj, DetectionType);
                    CompleteRead = true;
                }
                else
                {
                    TmpResult = new List<INetworkDetections>(0);
                    CompleteRead = false;
                }
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Received part {i + 1} for '{ObjId}' of {TmpResult.Count} element(s)");
                //Limitazione 1
                if (TmpResult.Count == 0)
                    break;
                foreach (INetworkDetections Item in TmpResult)
                    Item.cID = anagrafica.IDTLT;
                Result.AddRange(TmpResult);
                //Limitazione 2
                if (TmpResult.Count < LastRead)
                    break;
                LastRead = TmpResult.Count;
                AlreadyRead += (uint)TmpResult.Count;
                //Limitazione 3
                if (AlreadyRead >= Detections)
                    break;
                i++;
                //Limitazione 4
                if (i >= MaxReads)
                    break;
                if (!TotalRequest)
                {
                    DateTime lastDetection = (Result.Any()) ? Result.Max(t => t.LastDetection) : new DateTime(1970, 1, 1);
                    lowLimit = EpochLibrary.Unix.FromDateTime(dlmsBaseDataManagerTnv.BaseTime.ConvertDeviceToUTC(lastDetection));
                }
            }
            CompleteRead &= TotalRequest;
            return Result.Distinct().ToList();
        }

        protected override bool ReadPushDataQueue(IStrategyResult sr)
        {
            //if (string.IsNullOrEmpty(anagrafica.VF) || VFvalue(anagrafica.VF) < MULTIQUERY_VERSION_VALUE)
            if (!(DeviceFirmwareVersion.IsAtLeast(1, 11)))
            {
                return base.ReadPushDataQueue(sr);
            }

            LoggerManager.Debug("ID {0} - Reading PUSH DATA QUEUE", anagrafica.IDTLT);
            const int BUFFER_SIZE = 70; //questa è una dimensione presunta, purtroppo potrebbe dipendere dalla RAM a disposizione del device
            AskValue(PUSH_DATA_QUEUE, DlmsAttributeId.Attr7, out object Obj);
            uint Pushes = (uint)Obj;
            if (Pushes == 0)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Read of PUSH DATA QUEUE reports no elements");
                return false;
            }
            uint MaxReads = (uint)(Pushes / BUFFER_SIZE + ((Pushes % BUFFER_SIZE != 0) ? 1 : 0));
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - There are '{Pushes}' elements in {PUSH_DATA_QUEUE}: max {MaxReads} parts required");

            //Ripeto la lettura finché non sono stati letti tutti gli elementi, ma comunque c'è un limite alle richieste
            int TotalRead = 0;
            for (int i = 0; i < MaxReads && TotalRead < Pushes; i++)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Reading part {i}");
                int n = AskArrayForImmediateProcess(PUSH_DATA_QUEUE, DlmsAttributeId.Attr2, sr);
                if (n > 0)
                    TotalRead += n;
                else
                    break;
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Read a PUSH DATA QUEUE of {TotalRead} element(s)");
            return TotalRead > 0;
        }

        protected override DlmsObjectId[] VfObjects => new DlmsObjectId[] { DlmsObjectId.ActiveFirmwareIdentifier0 };

        protected override void ClearResponseQueue()
        {
            //La cancellazione della EPROM è LEEENTA nel metergate
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(45);  //??? check valido
            base.ClearResponseQueue();
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(30);
        }

        #region Broadcast

        protected override bool ClearBroadcastCommandQueueBuffer()
        {
            //#if DEBUG
            //            LoggerManager.Debug("Cancellazione saltata per comodità");
            //            return true;
            //#endif
            LoggerManager.Debug("Switching to a TO of 45\" and NO retries");
            TimeSpan old_value = dlmsProtocolTnv.InactivityTimeouts.WaitingHeader;
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(50);
            dlmsProtocolTnv.MAX_TRIES = 1;
            base.ClearBroadcastCommandQueueBuffer();
            //Quel che segue serve per evitare il timeout da parte del GW
            executeResult = MeterCommunicationResult.OK_OK;
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = old_value;
            dlmsProtocolTnv.MAX_TRIES = 3;
            LoggerManager.Debug("Back to standard");
            AskValue(DlmsObjectId.COSEMLogicalDeviceName, DlmsAttributeId.Attr2, out _);
            return true;    //Pericolo! se l'esito non fosse OK?
        }

        protected override int FillBrodcastCommandQueueBuffer(List<byte[]> packets, int beginningId)
        {
            //#if DEBUG
            //            LoggerManager.Debug("Caricamento super rapido!");
            //            return packets.Count;
            //#endif
            if (DeviceFirmwareVersion.IsAtLeast(1, 15))
                return Fast_FillBrodcastCommandQueueBuffer(packets, beginningId);
            else
                return Slow_FillBrodcastCommandQueueBuffer(packets, beginningId);
        }

        private int Slow_FillBrodcastCommandQueueBuffer(List<byte[]> packets, int beginning)
        {
            for (int i = 0; i < packets.Count; i++)
            {
                DataParametersBuilder pb = new DataParametersBuilder();
                pb.OpenStructure();
                pb.AddDoubleLongUnsigned(0);
                pb.AddDoubleLongUnsigned((UInt32)(beginning + i));
                pb.AddOctetString(packets[i]);
                pb.CloseStructure();
                LoggerManager.Debug("ID {0} - Sending frame #{1}", anagrafica.IDTLT, beginning + i);

                DlmsReceivedData ReceivedData = MethodInvoke(DlmsObjectId.BroadcastCommandQueue, DlmsMethodId.MethodMeno4, pb.Lista);
                if (ReceivedData.DlmsResult != DlmsResult.Success)
                {
                    LoggerManager.Warn("ID {0} - Failed to load broadcast command queue with frame #{1}", anagrafica.IDTLT, beginning + i);
                    return i;
                }
                //§§§
                if (i == Broadcast_Options.MAX_NUMBER_OF_BROADCAST_PDU_PER_SESSION - 1)
                    return Broadcast_Options.MAX_NUMBER_OF_BROADCAST_PDU_PER_SESSION;
            }
            return packets.Count;
        }
        private int Fast_FillBrodcastCommandQueueBuffer(List<byte[]> packets, int beginning)
        {
            int size = 8 * packets[0].Length;
            for (int i = 0; i < packets.Count; i += 8)
            {
                List<byte> tmp = new List<byte>(size);
                IEnumerable<byte[]> part = packets.Skip(i).Take(8);
                foreach (byte[] item in part)
                {
                    tmp.AddRange(new List<byte>(item));
                }
                DataParametersBuilder pb = new DataParametersBuilder();
                pb.OpenStructure();
                pb.AddDoubleLongUnsigned(0);
                pb.AddDoubleLongUnsigned((UInt32)(beginning + i));
                pb.AddOctetString(tmp.ToArray());
                pb.CloseStructure();
                LoggerManager.Debug("ID {0} - Sending superframe #{1}", anagrafica.IDTLT, beginning + i);

                DlmsReceivedData ReceivedData = MethodInvoke(DlmsObjectId.BroadcastCommandQueue, DlmsMethodId.MethodMeno5, pb.Lista);
                if (ReceivedData.DlmsResult != DlmsResult.Success)
                {
                    LoggerManager.Warn("ID {0} - Failed to load broadcast command queue with frame #{1}", anagrafica.IDTLT, beginning + i);
                    return i;
                }
                if (i + 8 >= Broadcast_Options.MAX_NUMBER_OF_BROADCAST_PDU_PER_SESSION - 1)
                    return i + 8;
            }
            return packets.Count;
        }

        #endregion

        #region TEST

        //public override void ManageGdM(StrategyResult sr)
        //{
        //    LoggerManager.Warn("ID {0} - GdM management skipped for TEST", IDTLT);
        //}

        #endregion

        #region Aggiornamento FW

        protected override string FirmwareActivationDate(DateTime ActivationDate)
        {
            return DlmsDataManagerTnv.DateTimeToCosemString(ActivationDate.Date);
        }

        protected override uint GetImageBlockSize()
        {
            //O ci possiamo fidare di un valore fisso di 1980?
            return AskImageBlockSize();
        }

        #endregion
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                      C U S T O M      C L O C K     H A N D L E R                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    // == il Metergate non accetta cambi maggiori delle 2 ore quando non è in in modalità Manutenzione
    // ==========================================================================================================================
    public class ClockHandlerMetergateTnv : ClockHandlerUnixTnv
    {
        public ClockHandlerMetergateTnv(DlmsBaseStrategyTnv ActiveStrategy) : base(ActiveStrategy) { }

        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            if (tsDifference.Duration() >= TimeSpan.FromHours(2))
            {
                //switch to MANUTENZIONE
                LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} - changing MODE to NON CONFIGURATO");
                //const UInt16 DA_NORMALE_A_MANUTENZIONE = 2;
                const UInt16 PASSSA_A_NON_CONFIGURATO = 128;
                DlmsActiveStrategy.MethodInvoke(DlmsObjectId.GlobalScript, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList(PASSSA_A_NON_CONFIGURATO));
            }

            bool result = base.SetClock(NetLag, tsDifference);

            if (tsDifference.Duration() >= TimeSpan.FromHours(2))
            {
                //switch to NORMALE
                LoggerManager.Debug($"ID {ActiveStrategy.IDTLT} - changing MODE to NORMALE");
                //const UInt16 DA_MANUTENZIONE_A_NORMALE = 3;
                const UInt16 DA_NON_CONFIGURATO_A_NORMALE = 1;
                DlmsActiveStrategy.MethodInvoke(DlmsObjectId.GlobalScript, DlmsMethodId.Method1, DataParametersBuilder.SingleElementList(DA_NON_CONFIGURATO_A_NORMALE));
            }
            return result;
        }
    }
}
