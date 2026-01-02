using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4MetersitNbIoTStrategyTnv : DlmsUniTspp4StrategyTnv  // Clyde CS
    {
        public DlmsUniTspp4MetersitNbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUniTspp4MetersitNbIoTDataManagerTnv();
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
            DeviceFirmwareVersion = new MetersitNbiotFirmwareVersion(anagrafica.VF);
            SetProtocolBehaviourForNbiotDevice();
            ConfigurationRequired = false;
            IsGetWithListSupported = DeviceFirmwareVersion.IsAtLeast('O', 0x702);
            GestoreClock = new ClockHandlerUnixShiftTnv(this);

            //I METERSIT_NBIOT mandano una ActionResponse malformata, con un byte in meno. Con questa nuance, il decoder 
            //la accetta lo stesso, senza generare eccezioni
            dlmsProtocolTnv.AddDecoderNuance(DlmsNuanceTsmMap.AcceptActionResponseIncompleted);
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 7;
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTsMetersitNbIoTCommandsFromMdmTnv(this, !DeviceFirmwareVersion.IsConformTo('O', 0x701));
            }
        }

        public override void End()
        {
            dlmsProtocolTnv.EndSession(false);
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
            //Nella versione O731 l'ECL non può essere letto da remoto
            //(mail da Amirhossein Omidvar <amir.omidvar@metersit.com> di lunedì 15/05/2023 10:49)
            if (!DeviceFirmwareVersion.IsUnknown && !DeviceFirmwareVersion.IsConformTo('O', 0x731))
                EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr3));
            //EntitiesToRead.Add((DlmsObjectId.EventCounter, DlmsAttributeId.Attr2));
        }

        //Parametri di configurazione da leggere ogni PUPP giorni con le periodiche (lunghe)
        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica lenta (ogni PUPP giorni)
        /// </summary>
        /// <param name="EntityToRead"></param>
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            //Rispetto al vecchio ho aggiunto PDR e OFG
            base.SetCustomEntitiesForPeriodicConfigurationRead(EntitiesToRead);
            EntitiesToRead.Add((DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2));
        }

        #endregion

        #region Firmware download

        protected override bool LoadSnapshot(IStrategyResult sr)
        {
            if (DeviceFirmwareVersion.IsAtLeast('O', 0x702))
            {
                return LoadValue(sr, DlmsObjectId.CompactFrame49, DlmsAttributeId.Attr2);
            }
            return true;
        }

        protected override StatoComando NotTranferredBlockDownloadProgress(string firmwareFileName, ref string DownloadStep, uint imageBlockSize, uint firmwareFileChunks, uint firstNonTransferredBlock)
        {
            ImageTransferProgress = new DownloadProgress(firstNonTransferredBlock - 1, firmwareFileChunks);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - {DownloadStep}: first non trasferred Image block is #{firstNonTransferredBlock}");
            DownloadStep = "Image blocks transfer";
            return TrasferimentoBlocchi(firstNonTransferredBlock - 1, firmwareFileChunks, imageBlockSize, firmwareFileName);
        }

        protected override DlmsReceivedData ImageBlockTransfer(uint uiCurrentBlockID, byte[] blockdata)
        {
            DataParametersBuilder methodParamList = new DataParametersBuilder();
            methodParamList.OpenStructure();
            methodParamList.AddDoubleLongUnsigned(uiCurrentBlockID + 1); // Primo Blocco con id 0 corrisponde a <ITEM_NBR>1</ITEM_NBR>
            methodParamList.AddOctetString(blockdata);
            methodParamList.CloseStructure();
            return MethodInvoke(ImageTransferID, DlmsMethodId.Method2, methodParamList.Lista);
        }

        protected override bool? image_transfer_initiate(string sIDTLT, string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate, string RealSize)
        {
            firmwareFileLength = 184320; // Valore fisso per Metersit.
            return ImageTransferInitiate(firmwareSignature, firmwareFileLength, ActivationDate);
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd3(KDL, Hash, ActivationDate);  // BLOCK_SIZE = 183;
        }

        protected override StatoComando ImageVerify()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit verification not available on {anagrafica.COST}");
            return StatoComando.InProgress;
        }

        #endregion Firmware download

        public override void PostExecutionActions(StrategyCommand Sc, ref StatoComando tmpEsito, ref string ErrorMsg)
        {
            //La struttura NBIoT_Setup non è possibile leggerla nella stessa comunicazione del comando che l'ha modificata
            //per cui non possiamo fare il controllo dei dati effettivamente scritti
            ;
        }

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class UniTsMetersitNbIoTCommandsFromMdmTnv : UniTs12CommandsFromMdmTnv
        {
            public UniTsMetersitNbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy, bool isUniTs) : base(strategy, isUniTs, false, UNITSType.UDP_NBIOT)
            { }

            protected override void NullifyAuthenticationCredentials(DataParametersBuilder data) // Ovveride per Username e Password con lunghezza 0
            {
                data.OpenStructure();
                data.AddOctetString(string.Empty);
                data.AddOctetString(string.Empty);
                data.CloseStructure();
            }

            public override List<DlmsRequestData> CommandDisconnectControl(PreProtected_DisconnectControl mcr)
            {
                if (currentStrategy.DeviceFirmwareVersion.IsAtLeast('O', 0x702))
                {
                    return base.CommandDisconnectControl(mcr);
                }
                else
                {
                    List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                    try
                    {
                        switch (mcr.Operation.ToUpper())
                        {
                            case "CC":
                                //Comando Chiusura
                                //Date and time for valve disconnection
                                {
                                    //L'ordine in cui devono essere inviati i comandi è:
                                    //prima settare l'attributo 2 che invoca lo script
                                    //poi l'attributo 4 che imposta la data di chiusura 
                                    DlmsUniTsDataManagerTnv.DlmsScript script = new DlmsUniTsDataManagerTnv.DlmsScript("0.0.10.0.106.255", (UInt16)(mcr.ClosingWithSnapshot ? 3 : 1));
                                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));
                                    List<DlmsDataParameter> x = DlmsUnitsStrategyTnv.BuildParametersForActivationDate(mcr.ActivationDate);
                                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x));
                                }
                                break;
                            case "AR":
                                //Abilita riapertura
                                {
                                    //Remote reconnection  of the valve
                                    DlmsUniTsDataManagerTnv.DlmsScript script = new DlmsUniTsDataManagerTnv.DlmsScript("0.0.10.0.106.255", 2);
                                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));

                                    List<DlmsDataParameter> x = BuildParametersForActivationDate(mcr.ActivationDate);
                                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x));

                                    //Ending date and time for the time interval of the valve reconnection
                                    DataParametersBuilder dpb = new DataParametersBuilder();
                                    dpb.Add((UInt16)(mcr.OpenValidityTime == 0 ? 0xFFFF : mcr.OpenValidityTime));
                                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.OpeningCommandDurationValidity, DlmsAttributeId.Attr2, dpb.Lista));
                                }
                                break;
                            default:
                                LoggerManager.Warn($"ID {mcr.IDTLT} - Command '{mcr.Operation.ToUpper()}' not implemented");
                                lRequests = null;
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error($"ID {mcr.IDTLT} - Exception: {ex.Message}", ex);
                        lRequests = null;
                    }
                    return lRequests;
                }
            }

            protected override byte[] GetDestination_for_SendDestinationAndMethod(string address, UInt16 port)
            {
                //mail G. Amati di Metersit del 14/04/2023 15:13
                //Per la sola release O701 è richiesto in scrittura per l’attributo di SendDestinationand&Method
                //di introdurre degli spazi in fondo al nuovo IP, se quello attuale è più corto rispetto al nuovo
                //esempio:   IP 88.63.177.204:5102-> 13.95.192.36 :5110

                if (currentStrategy.DeviceFirmwareVersion.IsConformTo('O', 0x701))
                {
                    return Encoding.ASCII.GetBytes($"{address,-15}:{port}");
                }
                else
                {
                    return base.GetDestination_for_SendDestinationAndMethod(address, port);
                }
            }

            /// <summary>
            /// Read the NBIoT setup and change the parameters
            /// </summary>
            /// <param name="plmn"></param>
            /// <param name="t_3412"></param>
            /// <param name="t_3324"></param>
            ///  <param name="StructureLenght"></param>
            /// <returns></returns>
            protected override DataParametersBuilder ReadAndChangeNbiotSetup(DlmsObjectId Obis, uint? plmn, ushort? earfcn, uint? t_3412, ushort? t_3324, byte? energy_strategy, int StructureLenght)
            {

                //Metersit ha cambiato il tipo del parametro t_3412 da long-unsigned a doublelong-unsigned

                //PLMN_setting: double-long - unsigned
                //PDP: visible - string(length 8 max)
                //EARFCN: long-unsigned
                //eDRX_cycle length: enum
                //t_3412 : Doublelong-unsigned – corrisponde al timer di tipo 3 3GPP 24.008 tabella 10.5.163
                //t_3324: long-unsigned – corrisponde al timer di tipo 2 3GPP 24.008 tabella 10.5.163
                //PTW: enum
                //energy_strategy : enum

                // La versione -13 ha un campo in più rispetto alla -12
                //band: enum identifica la banda su cui il GdM deve operare

                if (!currentStrategy.AskValue(Obis, DlmsAttributeId.Attr2, out object oResult))
                {
                    LoggerManager.Error("Error reading NBIoT_Setup");
                    return null;
                }
                DlmsValueAndType[] Vobject = (DlmsValueAndType[])oResult;
                if (Vobject.Length != StructureLenght)
                {
                    LoggerManager.Error($"The lenght of NBIoT_Setup structure is not correct: aspected 8, received {Vobject.Length}");
                    return null;
                }
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.OpenStructure();
                dpb.AddDoubleLongUnsigned((plmn is null) ? (uint)Vobject[0].value : plmn.Value); //PLMN
                dpb.AddVisibleString((string)Vobject[1].value);    //PDP
                dpb.AddLongUnsigned((earfcn is null) ? (ushort)Vobject[2].value : earfcn.Value); //EARFCN
                dpb.AddEnum((byte)Vobject[3].value);               //eDRX_cycle
                dpb.AddDoubleLongUnsigned((t_3412 is null) ? (uint)Vobject[4].value : t_3412.Value); //t_3412
                dpb.AddLongUnsigned((t_3324 is null) ? (ushort)Vobject[5].value : t_3324.Value);  //t_3324
                dpb.AddEnum((byte)Vobject[6].value);               //PTW
                dpb.AddEnum((energy_strategy is null) ? (byte)Vobject[7].value : energy_strategy.Value); //energy_strategy
                if (StructureLenght > 8)
                    dpb.AddEnum((byte)Vobject[8].value);           //band
                dpb.CloseStructure();
                return dpb;
            }




        }
    }
}
