using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class CtrV2SmsPfRxStrategy : CtrBaseStrategy
    {
        public CtrV2SmsPfRxStrategy(CtrV2SmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV2PfDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());
            TraceCString = "TraceQ";
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            try
            {
                //Recupero la password di profilo 0
                string strPwd = CtrKeyHelper.GetPassword(anagrafica, 0);
                if (string.IsNullOrEmpty(strPwd))
                {
                    //Password non presenti in anagrafica
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} password non trovata");
                    sr.CommunicationResult = MeterCommunicationResult.KO_UnknownDevice;
                    return sr;
                }

                byte[] passw = StringByteHelper.StringToByteArray(strPwd);

                //Acquisisce il pacchetto SMS (gia' ricevuto), verifica che sia un Voluntary o
                //un Voluntary_CNF e, in caso affermativo, ne estrae i dati memorizzandoli nella
                //struttura StrategyResult
                CtrPacket smsPack;
                int nRx = ctrBaseProtocol.ReceiveUnpack(out smsPack, 10);
                if (nRx > 0)
                {
                    CtrFunctions[] tipiAttesi = { CtrFunctions.IDENTIF, CtrFunctions.VOLUNTARY, CtrFunctions.VOLUNT_CNF, CtrFunctions.ANSWER };
                    StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(smsPack, tipiAttesi, CtrStructs.S_IGNORE);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        if (smsPack.ByFunct == (byte)CtrFunctions.IDENTIF)
                        {
                            SendDisplayString(channel, passw, StringToDisplayInIndentificationResponse);
                        }
                        else
                        {
                            if (!EstraiDatiAndMeasureAcquire(smsPack, sr))
                            {
                                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Estrazione dati fallita");
                                //N.B. Qui non e' necessario usare la variabile di appoggio executeResult, ma e' piu' sicuro 
                                //per evitare problemi in caso di future modifiche
                                executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                            }
                            else
                            {
                                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Estrazione dati riuscita");
                            }
                        }
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo non atteso");
                        //N.B. Qui non e' necessario usare la variabile di appoggio executeResult, ma e' piu' sicuro 
                        //per evitare problemi in caso di future modifiche
                        executeResult = MeterCommunicationResult.NOK_MalformedPacket;
                    }

                    // se si trattava di una Voluntary_CNF, invia anche il relativo ACK
                    if (smsPack.ByFunct == (byte)CtrFunctions.VOLUNT_CNF)
                    {
                        CtrV2AckNackData ackData = new CtrV2AckNackData();
                        ackData.byFncCode = smsPack.ByFunct;
                        ackData.byAckCode = (byte)CtrAckNackCodes.ACK;
                        CtrPacket ackPck = ctrBaseProtocol.CreateCtrPacket(smsPack.Address, 0, smsPack.ByChan, ackData);
                        ((CtrV2SmsProtocol)ctrBaseProtocol).PackSend(ackPck, false);
                    }
                }
                else
                {
                    executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Errore: {ex.Message} {Environment.NewLine} {ex.StackTrace}", ex);
                executeResult = MeterCommunicationResult.NOK_MalformedPacket;
            }
            sr.CommunicationResult = executeResult;
            LoggerManager.Debug($"ID {anagrafica.IDTLT}: sr.CommunicationResult: {sr.CommunicationResult}");
            return sr;
        }

        protected override void SendDisplayString(byte byChannel, byte[] passw, string message)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrV2ExecuteData reqData = new CtrV2ExecuteData();
                reqData.byPASSW = passw;
                reqData.byPSES = 0;
                reqData.wIdObj = UintHelper.SwapUshort((ushort)CtrObj.VisualizzaStampaMessaggio);
                //Allocato nel costruttore e secondo me dovrebbero essere di 120
                //reqData.byFData = new byte[129];

                CtrObj ctrObj = CtrObj.VisualizzaStampaMessaggio;
                string valueToSend = "0;255;10110100;10123123;" + message;
                byte[] value = mDataManager.FormatValue(ctrObj, valueToSend);
                if (value == null)
                {
                    throw new ArgumentException($"Unsupported value type for object 0x{(ushort)ctrObj:X4}");
                }

                reqData.SetFData(value);

                CtrExecutePacket pckE = new CtrExecutePacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData.StructToByteArray());

                ctrBaseProtocol.PackSend(pckE, false);
            }
            else
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        //Per default non fa nulla (usare in caso di cicli, attese, etc.)
        public override void Terminate()
        {
        }
    }
}
