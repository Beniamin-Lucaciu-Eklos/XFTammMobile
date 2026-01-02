using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Protocols.EnigmaProtoStructs;
using SharedDataStore;
using System;
using System.IO;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies
{
    public class EnigmaSmsStregy : BaseStrategy
    {
        protected EnigmaSmsProtocol _Protocol { get { return (EnigmaSmsProtocol)baseProtocol; } }

        public EnigmaDataManager enigmaDataManager;
        public EnigmaDeviceType deviceType;

        public TimeZoneHelper.Zone remoteZoneCode;
        public TimeZoneHelper.Zone deviceZoneCode;

        public EnigmaSmsStregy(EnigmaSmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            //BaseDataMan = new TecnosystemDataManager(TimeZoneHelper.OFG_STANDARD_ELE, (TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DST != DSTValue.Disabled);  //Riga completa generica
            remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            deviceZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ; //Solo per il Next
            BaseDataMan = null;
            enigmaDataManager = new EnigmaDataManager(anagrafica.OFGC, remoteZoneCode, remoteZoneCode);
            deviceType = EnigmaDeviceType.NXT;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.Drone);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;

            SMSPduInfo pduInfo = _Protocol.GetReceivedSMSPduInfo();
            if (pduInfo.bySMSData != null)
                return ExecutePduSms(pduInfo.bySMSData, sr);
            else if (!string.IsNullOrEmpty(pduInfo.TextMessage))
                return ExecuteTextSms(pduInfo.TextMessage, sr);
            else
                throw new Exception("Invalid SMS type");
        }


        #region Execute sms PDU

        private IStrategyResult ExecutePduSms(byte[] smsData, IStrategyResult sr)
        {
            //Attenzione: in caso di SMS da apparato non censito qui cosa ci finisce?
            //Ci finisce il costruttore ricavato dal numero di matricola contenuto nell'SMS. Quindi va bene.
            //Ricordo che l'unico SMS gestibile anche quando arriva da un device non censito è l'SMS di cartolina
            //perchè contiene la matricola che consente di stabilire il tipo di device.
            if (anagrafica.COST == Costruttore.FIORENTINI_DK)
                deviceType = EnigmaDeviceType.DK;

            //Se l'SMS è arrivato da un apparato non censito devo fare in modo che nell'IDTLT della 
            //StrategyResult ci sia il numero di telefono del mittente dell'SMS altrimenti il Writing service
            //cerca l'anagrafica nel DB, non la trova e non porcessa la strategyResult. 
            //Se invece metto il numero di telefono nell'IDTLT della StrategyResult il WritingService la processa perchè 
            //nel WritingService c'è un controllo per cui, se l'IDTLT è un indirizzo IP o comincia per '+' come un numero 
            //di telefono, la strategyresult viene processata senza cercare l'anagrafica nel database.
            if (anagrafica.KPDR == "DEFAULT")
                sr.IDTLT = anagrafica.NFON;

            //Estraggo sempre il contenuto dell'SMS
            EnigmaDatagram datagram = new EnigmaDatagram(smsData, deviceType);
            datagram.enigmaStruct.ReadFrom(datagram.datagramStream);
            datagram.enigmaStruct.ExtractData(sr);
            LoggerManager.Debug("Ricevuto da {0} un messaggio contenente una struttura di tipo {1}", anagrafica.IDTLT, datagram.structId.ToString());

            //In alcuni casi, oltre alla estrazione sono necessarie anche altre azioni.
            switch (datagram.structId)
            {
                case EnigmaStructID.SyncroStruct:
                    //Se l'SMS ricevuto è una cartolina devo mandare un SMS di ack
                    ExecuteSyncroStrategy(sr);
                    break;

                case EnigmaStructID.ActionChangeStatus:
                    //Qui devo creare una strategyresult con una cartolina. Devo farlo perchè l'ack dovrebbe arrivare 
                    //in risposta ad un ack che io ho inviato dopo aver ricevuto la cartolina. 
                    //In realtà ho visto molti ack arrivare senza che io abbia inviato niente: perciò dobbiamo
                    //verificare se la cartolina va creata sempre.
                    ExecuteAckStrategy(sr);
                    break;

                default:
                    break;
            }

            return sr;
        }

        public void ExecuteSyncroStrategy(IStrategyResult sr)
        {
            LoggerManager.Debug("Ricevuto messaggio contenente una cartolina");
            //Devo creare una struttura di cambio stato per massare il device a stato configurato.
            EnigmaStructure actionStruct = EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.ActionChangeStatus, deviceType);
            ((ActionChangeStatus)actionStruct).newDeviceStatus = 1;

            try
            {
                _Protocol.ExecEnigmaAction(actionStruct, SacApplication.Current.CreateStrategyResult());
            }
            catch (Exception)
            {
                //Qui ho sempre una eccezione dovuta ad un timeout perchè la Channel.exec si aspetta una risposta 
                //che non arriva via SMS. Non faccio niente.
            }
            sr.BusinessCard.TelephoneNumber = anagrafica.NFON;
            sr.BusinessCard.ReceivingMode = BusinessCardCommMode.SMS;
        }

        public void ExecuteAckStrategy(IStrategyResult sr)
        {
            //Nella estrazione della struttura ActionChangeStatus devo creare una cartolina in cui popolo ACK o NACK
            //Qui devo popolare il resto della cartolina con i valori letti da anagrafica.

            //Attenzione!! Se il dispositivo da cui arriva l'SMS non è gestito si usa la anagrafica di default creata nel protocollo.
            LoggerManager.Debug("Ricevuto messaggio di Ack");
            if (sr.BusinessCard == null)
                sr.BusinessCard = new BusinessCardInfo();
            sr.BusinessCard.SerialNumber = anagrafica.IDTLT;
            sr.BusinessCard.TelephoneNumber = anagrafica.NFON;
            sr.BusinessCard.ReceivingTime = DateTime.Now;
            sr.BusinessCard.ReceivingMode = BusinessCardCommMode.SMS;
            sr.BusinessCard.DeviceMaker = anagrafica.COST;

            //Questo è necessario perchè, quendo ricevo un SMS contenente un ACK al cambio di stato, non ho nessuna informazione 
            //sul tipo di device: Drone o Next. Perciò se lasciassi la EnigmaDeviceConfiguration non potrei valorizzarne il campo 
            //deviceType, e in fase di scrittura della StrategyResult avrei una eccezione.
            sr.CurrentDeviceConfiguration = new DeviceConfiguration();
        }

        #endregion


        #region Execute sms di testo

        private IStrategyResult ExecuteTextSms(string text, IStrategyResult sr)
        {
            //Alarm DKT1
            //2018-03-19 11:21:50
            //CH6 MAX ON 10.00V

            if (anagrafica.COST == Costruttore.FIORENTINI_DK)
                deviceType = EnigmaDeviceType.DK;

            LoggerManager.Debug($"Received an SMS from {anagrafica.IDTLT} containing message {Environment.NewLine}\"{text}\"");
            StringReader sReader = new StringReader(text);

            try
            {
                string tmpStr = sReader.ReadLine();
                string[] tmpStrArray = tmpStr.Split(' ');
                if ((tmpStrArray == null) || (tmpStrArray.Length != 2))
                {
                    LoggerManager.Warn($"SMS from {anagrafica.IDTLT}. Error in parsing first line \"{tmpStr}\"");
                    sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                    return sr;
                }

                if (string.Compare(tmpStrArray[0], "Alarm", true) != 0)
                {
                    LoggerManager.Warn($"SMS from {anagrafica.IDTLT}. Error in parsing first line \"{tmpStr}\"");
                    sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                    return sr;
                }


                if (tmpStrArray[1] != anagrafica.IDTLT)
                {
                    LoggerManager.Warn($"SMS sender {anagrafica.IDTLT} not found in cache");
                    sr.CommunicationResult = MeterCommunicationResult.KO_UnknownDevice;
                    return sr;
                }

                tmpStr = sReader.ReadLine();
                DateTime alarmDT;
                if (!DateTime.TryParse(tmpStr, out alarmDT))
                {
                    LoggerManager.Warn($"SMS from {anagrafica.IDTLT}. Error in parsing date time \"{tmpStr}\"");
                    sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                    return sr;
                }

                tmpStr = sReader.ReadLine();
                tmpStrArray = tmpStr.Split(' ');
                if ((tmpStrArray == null) || (tmpStrArray.Length != 4))
                {
                    LoggerManager.Warn($"SMS from {anagrafica.IDTLT}. Error in parsing third line \"{tmpStr}\"");
                    sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                    return sr;
                }
                enigmaDataManager.AddEvent(sr.Events, alarmDT, tmpStrArray, deviceType);
            }
            catch (Exception e)
            {
                LoggerManager.Debug($"Error in parsing SMS from {anagrafica.IDTLT}. Error: \"{e.Message}\"");
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
            }
            return sr;
        }

        #endregion

        public override void Terminate()
        {
            //LoggerManager.Info("ID {0} - Terminated", anagrafica.IDTLT);
        }
    }
}
