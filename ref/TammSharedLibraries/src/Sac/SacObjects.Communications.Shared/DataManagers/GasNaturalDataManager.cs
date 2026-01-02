using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class GasNaturalDataManager : MeasureStorageDataManager
    {
        public GasNaturalDataManager()
        {
            BaseTime = new TimeZoneHelper(TimeZoneHelper.OFG_STANDARD_ELE, TimeZoneHelper.Zone.West_Europe_Standard_Time, true);
        }

        public override bool EstraiDati(object dataPacket, IStrategyResult sr)
        {
            bool retVal = true;
            GasNaturalInfo.GNPacket packet = (GasNaturalInfo.GNPacket)dataPacket;
            string messageType = packet.msgType;
            DateTime timeStamp = getTimeStamp(packet.dateTime);
            if (timeStamp != DateTime.MinValue)
            {
                foreach (KeyValuePair<string, string> kvp in packet.dataDict)
                {
                    if (EstraiDato(messageType, kvp.Key, kvp.Value, timeStamp) == DataExtractionResult.ERROR)
                    {
                        retVal = false;
                    }
                }
            }
            else
            {
                LoggerManager.Warn("Missing timeStamp");
                retVal = false;
            }

            return retVal;
        }



        private DataExtractionResult EstraiDato(string messageType, string attributo, string valore, DateTime timeStamp)
        {
            DataExtractionResult result = DataExtractionResult.OK;
            OutType grandezza = GasNaturalInfo.GetOutType(messageType, attributo);
            if (grandezza != OutType.None)
            {
                LoggerManager.Debug($"messageType: {messageType}, attributo {attributo}, mappato sulla grandezza {grandezza}");
                if (!double.TryParse(valore, out double Valore))
                {
                    result = DataExtractionResult.ERROR;
                    LoggerManager.Warn($"messageType: {messageType}, attributo {attributo}, errore nell'estrazione del valore {valore}");
                }
                MeasureDescriptor md = new MeasureDescriptor();
                md.Timestamp_R = timeStamp;  //attenzione, per adesso è in UTC
                md.Grandezza = grandezza;
                md.Valore = Valore;
                md.Check = ValidityCheck.Ok;
                MeasuresContainer.Add(md);
                md.Dump();
            }
            else
            {
                LoggerManager.Warn($"messageType: {messageType}, attributo {attributo}, non mappato");
                result = DataExtractionResult.UNMAPPED;
            }
            return result;
        }


        private DateTime getTimeStamp(string strDate)
        {
            //Per adesso non uso il tipo di messaggio. 
            //Se mi accorgo che la stringa che rappresenta la data è formattata in maniera diversa per alcuni tipi di messaggio farò delle discriminazioni.
            //Per adesso suppongo che tutte le stringhe siano di questo formato:
            //AA GGG HH MM
            DateTime date = DateTime.MinValue;
            if (!string.IsNullOrEmpty(strDate))
            {
                string AA = strDate.Substring(0, 2);
                string GGG = strDate.Substring(2, 3);
                string HH = strDate.Substring(5, 2);
                string MM = strDate.Substring(7, 2);
                date = new DateTime(2000 + int.Parse(AA), 1, 1);//primo gennaio dell'anno
                TimeSpan daysHoursMinsSecs = new TimeSpan(int.Parse(GGG), int.Parse(HH), int.Parse(MM), 0);
                date = date.Add(daysHoursMinsSecs);
            }
            return date;
        }

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            ReadingsAggregation(sr);
        }

        public enum DataExtractionResult
        {
            OK,
            ERROR,
            UNMAPPED
        }

    }
}
