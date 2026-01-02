using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Tsm;
using Tsm.TShield;

namespace SACObjects.Communications.Protocols
{
    public class EnigmaProtocol : IDisposable
    {

        TShieldChannel chan;
        public EnigmaDeviceType deviceType;

        public EnigmaProtocol(ILowerLayer ll, uint maxPdu, uint retryTimeout, uint maxRetries)
        {
            chan = TShieldChannel.Create(ll, maxPdu, retryTimeout, maxRetries);
        }

        //Si inizializza con la chiave di default, ma dopo l'identificazione il SocketProtocol la aggiorna con la chiave letta in anagrafica.
        public byte[] Key = TShieldChannel.DefaultKey;

        public void Dispose()
        {
            chan.Dispose();
        }

        #region letture 

        //Metodo di lettura di un singolo oggetto
        public void AskForEnigmaObject(EnigmaObject enigmaObject, byte channel, IStrategyResult sr)
        {
            //la getEnigmaStruct può restituire EnigmaStructID.None, sarà compito della 
            //askForEnigmaStruct segnalare che la struttura richiesta non è valida
            AskForEnigmaStruct(EnigmaObjectInfo.GetEnigmaStruct(new EnigmaObjectChannelCouple(enigmaObject, channel)), sr);
        }

        public void AskForEnigmaObject(EnigmaObjectChannelCouple objectChannelCouple, IStrategyResult sr)
        {
            //la getEnigmaStruct può restituire EnigmaStructID.None, sarà compito della 
            //askForEnigmaStruct segnalare che la struttura richiesta non è valida
            AskForEnigmaStruct(EnigmaObjectInfo.GetEnigmaStruct(objectChannelCouple), sr);
        }


        //Metodo di lettura di un array di oggetti
        public void AskForEnigmaObjects(EnigmaObjectChannelCouple[] objectChannelCouples, IStrategyResult sr)
        {
            List<EnigmaStructID> structsToGet = new List<EnigmaStructID>();
            EnigmaStructID currStruct;
            foreach (EnigmaObjectChannelCouple occ in objectChannelCouples)
            {
                //la getEnigmaStruct può restituire EnigmaStructID.None, sarà compito della 
                //askForEnigmaStruct segnalare che la struttura richiesta non è valida
                currStruct = EnigmaObjectInfo.GetEnigmaStruct(occ);
                if (!structsToGet.Contains(currStruct))
                {
                    structsToGet.Add(currStruct);
                }
            }

            foreach (EnigmaStructID enigmaStruct in structsToGet)
            {
                AskForEnigmaStruct(enigmaStruct, sr);
            }
        }

        public void AskForEnigmaStruct(EnigmaStructID enigmaStruct, IStrategyResult sr)
        {
            if (enigmaStruct == EnigmaStructID.None)
                throw new Exception("Invalid structure ID");

            EnigmaStructure es = EnigmaStructure.CreateEnigmaStructure(enigmaStruct, deviceType);
            AskForEnigmaStruct(es, sr);
        }

        //TODO (Simone) Al momento non si prevede recupero da errori, ci affidiamo esclusivamente alla gestione delle eccezioni.
        //Se la Exchange ritorna un errore senza lanciare eccezione non siamo coperti
        private void AskForEnigmaStruct(EnigmaStructure es, IStrategyResult sr)
        {
            EnigmaStructure retVal = chan.Exchange((byte)TShieldFunction.Poll, (byte)es.structureID, Key, false, null, es);
            retVal.ExtractData(sr);
        }

        #endregion

        #region letture speciali 
        public void AskForDailyLog(byte requestMode, DateTime startDate, DateTime endDate, IStrategyResult sr)
        {
            DailyLogStructure dls = EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.DailyReport, deviceType) as DailyLogStructure;

            //Popolo la richiesta
            dls.requestMode = requestMode;
            dls.startDateTime = (uint)ConvertDateTimeToSeconds(startDate, deviceType);
            dls.endDateTime = (uint)ConvertDateTimeToSeconds(endDate, deviceType);

            EnigmaStructure retVal = chan.Exchange((byte)TShieldFunction.ReadDailyLog, (byte)dls.structureID, Key, false, dls, dls);
            retVal.ExtractData(sr);
        }

        //Valido solo per il next
        public void AskForStatLog(byte channel, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            EnigmaStructID structId = (EnigmaStructID)((byte)EnigmaStructID.ReadingsLogStatChannel1 + channel - 1);
            EnigmaStructure dls;

            int oldLen = 0;
            foreach (byte settore in ((EnigmaDeviceConfiguration)(sr.CurrentDeviceConfiguration)).NxtStatLogSectors)
            {
                dls = EnigmaStructure.CreateEnigmaStructure(structId, deviceType);

                (dls as ReadStatLogsStructNxt).requestStartDate = startDate.HasValue ? (uint)ConvertDateTimeToSeconds(startDate.Value, deviceType) : 0;
                (dls as ReadStatLogsStructNxt).requestEndDate = endDate.HasValue ? (uint)ConvertDateTimeToSeconds(endDate.Value, deviceType) : 0xFFFFFFFF;
                (dls as ReadStatLogsStructNxt).SectorNumber = settore;

                EnigmaStructure retVal = chan.Exchange((byte)TShieldFunction.ReadExtendedStatLog, (byte)dls.structureID, Key, false, dls, dls);
                retVal.ExtractData(sr);

                if (sr.CTCList.Count == 0)
                {
                    continue;
                }

                if (sr.CTCList.Last().DAT == null || sr.CTCList.Last().DAT[0] == 255)
                {
                    continue;
                }

                if (oldLen == sr.CTCList.Last().DAT.Length)
                {
                    continue;
                }
                oldLen = sr.CTCList.Last().DAT.Length;
            }
        }

        //Valido solo per il NEXT
        public void AskForContLog(byte channel, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            EnigmaStructID structId = (EnigmaStructID)((byte)EnigmaStructID.ReadingsLogContChannel1 + channel - 1);
            ReadContLogsStructNxt dls = EnigmaStructure.CreateEnigmaStructure(structId, deviceType) as ReadContLogsStructNxt;

            int oldLen = 0;
            foreach (byte settore in ((EnigmaDeviceConfiguration)(sr.CurrentDeviceConfiguration)).NxtContLogSectors)
            {
                dls.requestStartDate = startDate.HasValue ? (uint)ConvertDateTimeToSeconds(startDate.Value, deviceType) : 0;
                dls.requestEndDate = endDate.HasValue ? (uint)ConvertDateTimeToSeconds(endDate.Value, deviceType) : 0xFFFFFFFF;
                dls.SectorNumber = settore;

                EnigmaStructure retVal = chan.Exchange((byte)TShieldFunction.ReadExtendedContinousLog, (byte)dls.structureID, Key, false, dls, dls);
                retVal.ExtractData(sr);

                if (sr.CTCList.Count == 0)
                {
                    continue;
                }

                if (sr.CTCList.Last().DAT == null || sr.CTCList.Last().DAT[0] == 255)
                {
                    continue;
                }

                if (oldLen == sr.CTCList.Last().DAT.Length)
                {
                    continue;
                }
                oldLen = sr.CTCList.Last().DAT.Length;
            }
        }


        //public void AskForStatLogSummary(byte channel, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        //{
        //    DateTime start = startDate.HasValue ? startDate.Value : DateTime.MinValue;
        //    DateTime end = endDate.HasValue ? endDate.Value : DateTime.MaxValue;
        //    EnigmaStructID structId = (EnigmaStructID)((byte)EnigmaStructID.LogStatChannel1Summary + channel - 1);
        //    EnigmaStructure es = EnigmaStructure.createEnigmaStructure(structId, deviceType);

        //    ((StatLogsSummaryStructNXT)es).requestStartDate = (uint)(EnigmaHelper.convertDateTimeToSeconds(start, deviceType));
        //    ((StatLogsSummaryStructNXT)es).requestEndDate = (uint)(EnigmaHelper.convertDateTimeToSeconds(end, deviceType));
        //    ((StatLogsSummaryStructNXT)es).ProgressiveNumber = 0;

        //    EnigmaStructure retVal = chan.Exchange((byte)Function.ReadExtendedStatLog, (byte)es.structureID, Key, false, es, es);
        //    retVal.ExtractData(sr);
        //}

        public void AskForStatLogSummary(EnigmaStructID structId, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            StatLogsSummaryStructNxt es = EnigmaStructure.CreateEnigmaStructure(structId, deviceType) as StatLogsSummaryStructNxt;

            es.requestStartDate = (uint)ConvertDateTimeToSeconds(startDate ?? DateTime.MinValue, deviceType);
            es.requestEndDate = (uint)ConvertDateTimeToSeconds(endDate ?? DateTime.MaxValue, deviceType);
            es.ProgressiveNumber = 0;

            EnigmaStructure retVal = chan.Exchange((byte)TShieldFunction.ReadExtendedStatLog, (byte)es.structureID, Key, false, es, es);
            retVal.ExtractData(sr);
        }

        //Valido solo per il NEXT
        //public void AskForContLogSummary(byte channel, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        //{
        //    DateTime start = startDate.HasValue ? startDate.Value : DateTime.MinValue;
        //    DateTime end = endDate.HasValue ? endDate.Value : DateTime.MaxValue;
        //    EnigmaStructID structId = (EnigmaStructID)((byte)EnigmaStructID.LogContChannel1Summary + channel - 1);
        //    EnigmaStructure es = EnigmaStructure.createEnigmaStructure(structId, deviceType);

        //    ((ContLogsSummaryStructNXT)es).requestStartDate = (uint)(EnigmaHelper.convertDateTimeToSeconds(start, deviceType));
        //    ((ContLogsSummaryStructNXT)es).requestEndDate = (uint)(EnigmaHelper.convertDateTimeToSeconds(end, deviceType));
        //    ((ContLogsSummaryStructNXT)es).ProgressiveNumber = 0;

        //    EnigmaStructure retVal = chan.Exchange((byte)Function.ReadExtendedContinousLog, (byte)es.structureID, Key, false, es, es);
        //    retVal.ExtractData(sr);
        //}

        public void AskForContLogSummary(EnigmaStructID structId, DateTime? startDate, DateTime? endDate, IStrategyResult sr)
        {
            ContLogsSummaryStructNxt es = EnigmaStructure.CreateEnigmaStructure(structId, deviceType) as ContLogsSummaryStructNxt;
            es.requestStartDate = (uint)ConvertDateTimeToSeconds(startDate ?? DateTime.MinValue, deviceType);
            es.requestEndDate = (uint)ConvertDateTimeToSeconds(endDate ?? DateTime.MaxValue, deviceType);
            es.ProgressiveNumber = 0;

            EnigmaStructure retVal = chan.Exchange((byte)TShieldFunction.ReadExtendedContinousLog, (byte)es.structureID, Key, false, es, es);
            retVal.ExtractData(sr);
        }




        public void AskForExtendedLog(byte requestMode, byte channel, DateTime startDate, DateTime endDate, IStrategyResult sr)
        {
            EnigmaStructure dls = EnigmaStructure.CreateEnigmaStructure(EnigmaStructID.ReadExtendedLogs, deviceType);
            (dls as ReadExtendedLogsDk).ExtendedLogsRequestMode = requestMode;
            (dls as ReadExtendedLogsDk).ExtendedLogsChannel = channel;
            (dls as ReadExtendedLogsDk).ExtendedLogsStartDateTime = EpochLibrary.Unix.FromDateTime(startDate);
            (dls as ReadExtendedLogsDk).ExtendedLogsEndDateTime = EpochLibrary.Unix.FromDateTime(endDate);
            EnigmaStructure retVal = chan.Exchange((byte)TShieldFunction.ReadExtendedStatLog, (byte)dls.structureID, Key, false, dls, dls);

            //Le due date mi saranno utili poi nella estrazione
            (retVal as ReadExtendedLogsDk).ExtendedLogsStartDateTime = (dls as ReadExtendedLogsDk).ExtendedLogsStartDateTime;
            (retVal as ReadExtendedLogsDk).ExtendedLogsEndDateTime = (dls as ReadExtendedLogsDk).ExtendedLogsEndDateTime;
            retVal.ExtractData(sr);
            sr.CTCList.RemoveAll(ctc => ctc.DAT == null); //Forse sarebbe meglio metterlo dentro un blocco "finally"? 
        }





        #endregion

        #region Scrittura

        #region Scrittura di un singolo oggetto

        //La scrittura di un solo parametro potrebbe essere fatta con lo stesso metodo usato
        //per la scrittura di un array di parametri usando un array contenente un solo parametro
        //Ma se si sa che si deve scrivere un solo parametro convine usare questo metodo perchè 
        //c'e molta elaborazione in meno.
        public EnigmaStructure WriteEnigmaObject(EnigmaObject enigmaObject, byte channel, object value, IStrategyResult sr)
        {
            EnigmaObjectChannelValueTriple toWrite = new EnigmaObjectChannelValueTriple(new EnigmaObjectChannelCouple(enigmaObject, channel), value);
            return WriteEnigmaObject(toWrite, sr);
        }

        //La scrittura di un solo parametro potrebbe essere fatta con lo stesso metodo usato 
        //per la scrittura di un array di parametri usando un array contenente un solo parametro.
        //Ma se si deve scrivere un solo parametro convine usare questo metodo perchè c'e molta elaborazione in meno.
        public EnigmaStructure WriteEnigmaObject(EnigmaObjectChannelValueTriple parameter, IStrategyResult sr)
        {
            EnigmaStructID enigmaStructId = EnigmaObjectInfo.GetEnigmaStruct(parameter.objectChannelCouple);

            if (enigmaStructId == EnigmaStructID.None)
                throw new Exception("Invalid structure ID");

            EnigmaStructure es = EnigmaStructure.CreateEnigmaStructure(enigmaStructId, deviceType);
            es.SetValue(parameter.objectChannelCouple.enigmaObject, parameter.objectChannelCouple.channel, parameter.value);
            return WriteEnigmaStructure(es, sr);
        }

        #endregion

        #region Scrittura di array di oggetti

        //Scrittura di un array di oggetti. Gli oggetti possono appartenere a diverse strutture.
        public List<EnigmaStructure> WriteEnigmaObjects(List<EnigmaObjectChannelValueTriple> parameters, IStrategyResult sr)
        {
            EnigmaStructID currStruct;
            List<EnigmaObjectChannelValueTriple> currParamList;
            List<EnigmaStructure> retVal = new List<EnigmaStructure>();

            if ((parameters == null) || (parameters.Count == 0))
            {
                return retVal;
            }

            Dictionary<EnigmaStructID, List<EnigmaObjectChannelValueTriple>> paramsDict = new Dictionary<EnigmaStructID, List<EnigmaObjectChannelValueTriple>>();
            foreach (EnigmaObjectChannelValueTriple param in parameters)
            {
                currStruct = EnigmaObjectInfo.GetEnigmaStruct(param.objectChannelCouple);
                if (!paramsDict.ContainsKey(currStruct))
                {
                    currParamList = parameters.ToList().Where(ovc => (EnigmaObjectInfo.GetEnigmaStruct(ovc.objectChannelCouple) == currStruct)).ToList();
                    paramsDict.Add(currStruct, currParamList);
                }
            }

            foreach (KeyValuePair<EnigmaStructID, List<EnigmaObjectChannelValueTriple>> kvp in paramsDict)
            {
                retVal.Add(WriteStructParameters(kvp.Key, kvp.Value, sr));
            }

            return retVal;
        }

        public EnigmaStructure WriteStructParameters(EnigmaStructID enigmaStructId, List<EnigmaObjectChannelValueTriple> parameters, IStrategyResult sr)
        {
            if (enigmaStructId == EnigmaStructID.None)
                throw new Exception("Invalid structure ID");

            EnigmaStructure es = EnigmaStructure.CreateEnigmaStructure(enigmaStructId, deviceType);
            return WriteStructParams(es, parameters, sr);
        }

        //Qui l'informazione sul canale non serve più. Ma la lascio, altrimenti 
        //dovrei creare un'altra classe e la confisione aumenterebbe
        private EnigmaStructure WriteStructParams(EnigmaStructure es, List<EnigmaObjectChannelValueTriple> parameters, IStrategyResult sr)
        {
            foreach (EnigmaObjectChannelValueTriple param in parameters)
            {
                es.SetValue(param.objectChannelCouple.enigmaObject, param.objectChannelCouple.channel, param.value);
            }
            return WriteEnigmaStructure(es, sr);
        }

        public EnigmaStructure WriteEnigmaStructure(EnigmaStructure es, IStrategyResult sr)
        {
            EnigmaStructure retVal = EnigmaStructure.CreateEnigmaStructure(es.structureID, deviceType);
            EnigmaStructure retVal1 = chan.Exchange((byte)TShieldFunction.Program, (byte)es.structureID, Key, false, es, retVal);
            //retVal1.ExtractData(sr); //TODO Giusto retVal1 o ci vuole retVal??? In fin dei conti RetVal è anche il response holder.
            return retVal;
        }

        #endregion

        #endregion

        #region Esecuzioni

        public EnigmaStructure ExecEnigmaAction(EnigmaStructure es, IStrategyResult sr)
        {
            EnigmaStructure retVal = EnigmaStructure.CreateEnigmaStructure(es.structureID, deviceType);
            EnigmaStructure retVal1 = chan.Exchange((byte)TShieldFunction.Exec, (byte)es.structureID, Key, false, es, retVal);
            //retVal1.ExtractData(sr); //TODO Giusto retVal1 o ci vuole retVal??? In fin dei conti RetVal è anche il response holder.
            return retVal;
        }

        #endregion

        #region Upload del firmware

        public EnigmaStructure ExecUploadFirmwareAction(EnigmaStructure es, IStrategyResult sr)
        {
            EnigmaStructure retVal = EnigmaStructure.CreateEnigmaStructure(es.structureID, deviceType);
            EnigmaStructure retVal1 = chan.Exchange((byte)TShieldFunction.UploadFirmware, (byte)es.structureID, Key, false, es, retVal);
            retVal1.ExtractData(sr);
            return retVal;
        }

        #endregion

        #region Fine sessione
        public void AskForEndSession()
        {
            NoneStructure es = new NoneStructure(deviceType);
            _ = chan.Exchange((byte)TShieldFunction.EndOfSession, 0, Key, false, null, es);
        }

        #endregion

        public static DateTime? ConvertSecondsToDateTime(double numbOfSeconds, EnigmaDeviceType devType)
        {
            if ((numbOfSeconds == 0xFFFFFFFF) || (numbOfSeconds == 0x00))
            {
                return null;
            }
            return (devType == EnigmaDeviceType.NXT) ? EpochLibrary.ZigBee.ToDateTime(numbOfSeconds) : EpochLibrary.Unix.ToDateTime(numbOfSeconds);
        }

        public static double ConvertDateTimeToSeconds(DateTime dateTime, EnigmaDeviceType devType)
        {
            if (dateTime == DateTime.MaxValue || dateTime < EpochLibrary.Unix.Value)
            {
                return -1;
            }
            return (devType == EnigmaDeviceType.NXT) ? EpochLibrary.ZigBee.FromDateTime(dateTime) : EpochLibrary.Unix.FromDateTime(dateTime);
        }

    }
}
