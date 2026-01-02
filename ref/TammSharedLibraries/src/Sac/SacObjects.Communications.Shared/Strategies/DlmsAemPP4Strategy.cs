using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsAemPP4Strategy : Dlms_UNITS_Strategy
    {
        #region Private Member

        private XmlDocument xml = null;

        #endregion

        #region Constructor

        public DlmsAemPP4Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new Dlms_AEMpp4_DataManager();
            _Protocol.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Clock);
            //base.GetDlmsFullObjectForActualDevice = DlmsObjectInfo_UNITS.GetDlmsFullObject;
            //base.MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 13;
            //base.IsGetWithListSupported = true;
            this.ConfigurationRequired = false;
            this.ManSecLvl = ManagementSecurityLevel.Low;
            ForceAskStatusValve = true;
        }

        #endregion

        public new Dlms_AEMpp4_DataManager ThisDataManager { get { return (Dlms_AEMpp4_DataManager)BaseDataMan; } }

        #region Public Method

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            bool someDataCollected = false;
            try
            {
                sr.IDTLT = anagrafica.IDTLT;
                sr.CommMode = communicationMode;

                xml = ((DlmsAemProtocol)_Protocol).XmlReadOut;

                if (xml != null)    //Questo test dovrebbe essere superfluo perchè dal Readout viene effettuata l'identificazione, se fosse vuoto non sarebbe partita la strategia.
                {
                    someDataCollected = ThisDataManager.Extract_Readout(xml, sr, anagrafica.USERCODE, ref executeResult);
                }
                else
                {
                    LoggerManager.Warn("ID {0} - Readout is empty", anagrafica.IDTLT);
                }

                if ((sr.CommunicationResult = AssociateForManagement()) != MeterCommunicationResult.OK_OK)
                    return sr;

                #region Meter information and configuration ===================================================================

                AskForPeriodicData(sr, ref someDataCollected);

                #endregion

                #region DBases ================================================================================================

                //Faccio richiesta solamente se manca almeno un gg del mese precedente
                if (!PreviousMonthIsComplete())
                    someDataCollected |= AskDbases(sr);

                #endregion

                #region Adjust Clock ==========================================================================================

                //Aggiorno il clock nel caso in cui questo differisce di + 2 minuti
                if (sr.DiagnosticInformation.Contains(MeterDiag.Disallineamento_clock))
                {
                    DateTime dt = ThisDataManager.BaseTime.ConvertLocalToDeviceTime(DateTime.UtcNow);
                    DlmsResult dr = SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, dt);
                    LoggerManager.Info("ID {0} - Adjust Clock: DlmsResult {1}", anagrafica.IDTLT, dr.ToString());
                }
                else
                {
                    LoggerManager.Debug("ID {0} - Adjust Clock OK", anagrafica.IDTLT);
                }

                #endregion

                #region Commands ==============================================================================================

                someDataCollected |= SendCommands(sr, new AEM_DLMSCommandsFromMDM(this));

                #endregion

                if ((!someDataCollected) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
                {
                    LoggerManager.Info("ID {0} - No new data acquired", anagrafica.IDTLT);
                    sr.CommunicationResult = MeterCommunicationResult.OK_OK;
                }
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info("ID {0} - Terminating strategy: {1}", anagrafica.IDTLT, ex.Message);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && executeResult == MeterCommunicationResult.OK_OK)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error("ID {0} - Strategy terminated for {1}", anagrafica.IDTLT, executeResult);
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        public override void End()
        {
            _Protocol.CloseCommunication();
        }

        #endregion

        #region Protected Method

        private bool PreviousMonthIsComplete()
        {
            DateTime PreviousMonth = DateTime.Now.AddMonths(-1);
            DateTime interval_start = new DateTime(PreviousMonth.Year, PreviousMonth.Month, 1);
            DateTime interval_end = interval_start.AddMonths(1).AddDays(-1);
            return anagrafica.Parameters.GetMissings(OutType.Tot_Vb_g, interval_start, interval_end).CountDays == 0;
        }

        protected override MeterCommunicationResult AssociateForManagement()
        {
            ushort CUSTOM_CLIENT_PROFILE = 65;
            ushort LOGICAL_DEVICE_ADDRESS = 0x01;
            ushort PHYSICAL_DEVICE_ADDRESS = 0x50;
            return _Protocol.AssociationWithSecurityLevelLow(anagrafica, CUSTOM_CLIENT_PROFILE, LOGICAL_DEVICE_ADDRESS, PHYSICAL_DEVICE_ADDRESS, false);
        }

        #region Periodiche

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK || executeResult == MeterCommunicationResult.OK_WarningUserCode)
            {
                LoggerManager.Debug("ID {0} - Reading meter information", anagrafica.IDTLT);
                try
                {
                    bResultFilled |= LoadValue(sr, DlmsObjectId.AEMBatteryLifeTime, DlmsAttributeId.Attr2);
                    bResultFilled |= LoadValue(sr, DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr2);
                    bResultFilled |= LoadValue(sr, DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr3);
                    //Eventi: gestione momentanea fintanto ché non arriva nuovo FW che permetterà la specializzazione per periodo degli eventi
                    object valore;
                    if (AskValue(DlmsObjectId.Event_Log_Std, DlmsAttributeId.Attr7, out valore))
                    {
                        UInt32 nEventi = (UInt32)valore;
                        if (Int32.Parse(anagrafica.CODEVE1) < nEventi)
                        {
                            AskEventLogs(sr);
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
                }
            }
            else
            {
                LoggerManager.Warn("ID {0} - Method not executed for previous error {1}", sr.IDTLT, executeResult);
            }
        }

        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.ActiveFirmwareIdentifier1, DlmsAttributeId.Attr2));
        }

        #endregion

        protected override List<DlmsDataParameter> BuildInitiateParameter(string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate)
        {
            DataParametersBuilder parameterBuilder = new DataParametersBuilder();
            parameterBuilder.OpenStructure();
            parameterBuilder.AddOctetString(StringByteHelper.EncodeAsciiStringAsOctetString(firmwareSignature));
            parameterBuilder.AddDoubleLongUnsigned(firmwareFileLength);
            parameterBuilder.CloseStructure();
            return parameterBuilder.Lista;
        }

        public override StatoComando DownloadFirmware(string sIDTLT, string firmwareFileName, string firmwareSignature, DateTime ActivationDate, string RealSize)
        {
            return DownloadFirmware(sIDTLT, firmwareFileName, firmwareSignature, ActivationDate, DlmsDownloadMode.WithBlockStatusCheck, RealSize);
        }

        #endregion
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class AEM_DLMSCommandsFromMDM : DLMSCommandsFromMDM
    {
        public AEM_DLMSCommandsFromMDM(DlmsAemPP4Strategy strategy)
            : base(strategy)
        {
        }

        public override List<DlmsRequestData> Command_DisconnectControl(PreProtected_DisconnectControl mcr)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            try
            {
                switch (mcr.Operation.ToUpper())
                {
                    case "CC":
                        //Comando Chiusura
                        //Date and time for valve disconnection
                        DataParametersBuilder parametersList = new DataParametersBuilder();
                        parametersList.AddOctetString(Dlms_DataManager.DateTimeToCosemString(mcr.ActivationDate));
                        lRequests.Add(new DlmsSetRequestData(DlmsObjectId.TimeOfDisconnectionAEM, DlmsAttributeId.Attr2, parametersList.Lista));
                        break;
                    case "AR":
                        //Abilita riapertura
                        DateTime dateEnd = mcr.ActivationDate.AddHours(mcr.OpenValidityTime);
                        //Beginning date and time for the time interval of the valve reconnection
                        DataParametersBuilder parametersListStart = new DataParametersBuilder();
                        parametersListStart.AddOctetString(Dlms_DataManager.DateTimeToCosemString(mcr.ActivationDate));
                        lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ReconnectionWindowBeginAEM, DlmsAttributeId.Attr2, parametersListStart.Lista));

                        //Ending date and time for the time interval of the valve reconnection
                        DataParametersBuilder parametersListEnd = new DataParametersBuilder();
                        parametersListEnd.AddOctetString(Dlms_DataManager.DateTimeToCosemString(dateEnd));
                        lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ReconnectionWindowEndAEM, DlmsAttributeId.Attr2, parametersListEnd.Lista));

                        //Remote reconnection  of the valve
                        DataParametersBuilder paramBuilder = new DataParametersBuilder();
                        paramBuilder.AddInteger(0);
                        lRequests.Add(new DlmsActionRequestData(DlmsObjectId.DisconnectControlObject, DlmsMethodId.Method2, paramBuilder.Lista));
                        break;
                    default:
                        ErrorMessage = string.Format("Command '{0}' not implemented", mcr.Operation.ToUpper());
                        lRequests = null;
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception {0} - Message {1}", ex, ex.Message);
            }
            return lRequests;
        }

        protected override List<DlmsRequestData> Command_AutoConnect(CallingWindow[] cwArray)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            try
            {
                DataParametersBuilder listaParametri = composeAutoConnectParametersList(cwArray);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AutoConnectAEM, DlmsAttributeId.Attr5, listaParametri.Lista));
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception {0} - Message {1}", ex, ex.Message);
            }
            return lRequests;
        }
    }
}
