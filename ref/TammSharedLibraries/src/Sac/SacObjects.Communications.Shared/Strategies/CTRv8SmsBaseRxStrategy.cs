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
    public class CtrV8SmsBaseRxStrategy : CtrBaseStrategy
    {
        public CtrV8SmsBaseRxStrategy(CtrV8SmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8DataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            return Execute(communicationMode, new CtrFunctions[] { CtrFunctions.IDENT_ANSW_V8, CtrFunctions.VOLUNTARY_V8 }, CtrFunctions.IDENT_ANSW_V8);
        }

        protected IStrategyResult Execute(CommunicationMode communicationMode, CtrFunctions[] tipiAttesi, CtrFunctions ctrFunct)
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
                    LoggerManager.Warn($"ID {sr.IDTLT} password non trovata");
                    sr.CommunicationResult = MeterCommunicationResult.KO_UnknownDevice;
                    return sr;
                }

                byte[] passw = StringByteHelper.StringToByteArray(strPwd);

                //Acquisisce il pacchetto SMS (gia' ricevuto), verifica che sia un Voluntary, 
                //in caso affermativo, ne estrae i dati memorizzandoli nella struttura StrategyResult
                CtrPacket smsPack;
                int nRx = ctrBaseProtocol.ReceiveUnpack(out smsPack, 10);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(smsPack, tipiAttesi, CtrStructs.S_IGNORE);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        if (smsPack.ByFunct == (byte)ctrFunct)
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
                DateTime now = DateTime.Now;

                CtrV8ExecuteData reqData = new CtrV8ExecuteData();
                reqData.byPASSW = passw;
                byte[] bytesDV = new byte[] { (byte)(now.Year - 2000), (byte)now.Month, (byte)now.Day };
                reqData.byDV = bytesDV;

                reqData.byWDB = 0;
                reqData.wIdObj = UintHelper.SwapUshort((ushort)CtrObj.VisualizzaStampaMessaggio);
                //Allocato nel costruttore e secondo me dovrebbero essere 114
                //reqData.byFData = new byte[115];

                CtrObj ctrObj = CtrObj.VisualizzaStampaMessaggio;
                string valueToSend = "0;255;10110100;10123123;" + message;
                byte[] value = mDataManager.FormatValue(ctrObj, valueToSend);
                if (value == null)
                {
                    throw new ArgumentException($"Unsupported value type for object 0x{(ushort)ctrObj:X4}");
                }

                reqData.SetFData(value);
                CtrPacket pckE = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData);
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
