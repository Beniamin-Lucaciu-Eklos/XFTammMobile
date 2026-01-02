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
    public class DlmsUnitsPP4MetersitNbiotStrategy : Dlms_UNITSpp4_Strategy  // Clyde CS
    {
        public DlmsUnitsPP4MetersitNbiotStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new Dlms_UNITSpp4_Metersit_NBIoT_DataManager();
            DeviceFirmwareVersion = new MetersitNbiotFirmwareVersion(anagrafica.VF);
            SetProtocolBehaviourForNbiotDevice();
            ConfigurationRequired = false;
            IsGetWithListSupported = DeviceFirmwareVersion.IsAtLeast('O', 0x702);
            GestoreClock = new ClockHandlerUnixShift(this);
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 7;
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTsMetersitNbiotCommandsFromMdm(this, !DeviceFirmwareVersion.IsConformTo('O', 0x701));
            }
        }

        public override void End()
        {
            _Protocol.EndSession(false);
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

        protected override DlmsResult image_block_transfer(uint uiCurrentBlockID, byte[] blockdata)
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
            return image_transfer_initiate(sIDTLT, firmwareSignature, firmwareFileLength, ActivationDate);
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

        //protected override StatoComando ImageActivate()
        //{
        //    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit activation not available on {anagrafica.COST}");
        //    return StatoComando.Ok;
        //}

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class UniTsMetersitNbiotCommandsFromMdm : UniTs12CommandsFromMdm
        {
            public UniTsMetersitNbiotCommandsFromMdm(DlmsBaseStrategy strategy, bool isUniTs) : base(strategy, isUniTs, false, UNITSType.UDP_NBIOT)
            { }

            protected override void NullifyAuthenticationCredentials(DataParametersBuilder data) // Ovveride per Username e Password con lunghezza 0
            {
                data.OpenStructure();
                data.AddOctetString(string.Empty);
                data.AddOctetString(string.Empty);
                data.CloseStructure();
            }

            public override List<DlmsRequestData> Command_DisconnectControl(PreProtected_DisconnectControl mcr)
            {
                if (currentStrategy.DeviceFirmwareVersion.IsAtLeast('O', 0x702))
                {
                    return base.Command_DisconnectControl(mcr);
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
                                    Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", (UInt16)(mcr.ClosingWithSnapshot ? 3 : 1));
                                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));
                                    List<DlmsDataParameter> x = Dlms_UNITS_Strategy.BuildParametersForActivationDate(mcr.ActivationDate);
                                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x));
                                }
                                break;
                            case "AR":
                                //Abilita riapertura
                                {
                                    //Remote reconnection  of the valve
                                    Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", 2);
                                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));

                                    List<DlmsDataParameter> x = Dlms_UNITS_Strategy.BuildParametersForActivationDate(mcr.ActivationDate);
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
        }
    }
}
