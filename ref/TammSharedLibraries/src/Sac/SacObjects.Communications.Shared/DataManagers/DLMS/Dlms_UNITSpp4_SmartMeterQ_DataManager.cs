using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpp4_SmartMeterQ_DataManager : Dlms_UNITSpxx_DataManager
    {
        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF(sr, oResult as string, objId);
        }

        //Override inserito solo per correggere il primo byte della CF17, da rimuovere quando avranno corretto
        public override bool StoreObject(IStrategyResult sr, DlmsObjectId oID, DlmsAttributeId attrIDforLog, object oResult)
        {
            if (oResult == null)
            {
                LoggerManager.Warn("ID {0} - No object to extract for {1}/{2}", sr.IDTLT, oID, attrIDforLog);
                return false;
            }
            try
            {
                //In caso di necessità switchare ulteriormente per attributo
                switch (oID)
                {
                    case DlmsObjectId.CompactFrame17:
                        (oResult as byte[])[0] = 17;
                        return Store_CompactFrame(sr, oResult as byte[]);

                    case DlmsObjectId.CompactFrame18:
                    case DlmsObjectId.CompactFrame19:
                    case DlmsObjectId.CompactFrame20:
                    case DlmsObjectId.CompactFrame41:
                    case DlmsObjectId.CompactFrame47:
                    case DlmsObjectId.CompactFrame48:
                    case DlmsObjectId.CompactFrame49:
                    case DlmsObjectId.CompactFrame51:
                        return Store_CompactFrame(sr, oResult as byte[]);
                    default:
                        return base.StoreObject(sr, oID, attrIDforLog, oResult);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception retrieving value for {1} - Possible different implementation: {2}", ex, sr.IDTLT, oID, ex.Message);
            }
            return false;
        }

        /*
         * La struttura dell'evento è diversa dalla UNI/TS:
         *
         * Mail di Gardini 13/6/19 9.22 e 10.43
         * 
         * Le differenze sono:
         *  * logbook eventi metrologici:
         *      - Event counter e event code (secondo e terzo elemento)sono scambiati di posizione
         *      - manca il quarto elemento (Current Application Association)
         *      - quinto e sesto elemento sono invertiti di poizione tra loro
         *  * logbook eventi non metrologici:
         *      - manca l'ultimo elemento (Current Application Association)
         *      
         */
        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            UNITS_GdMEventLog eventLog = new UNITS_GdMEventLog();
            try
            {
                XmlNodeList xmlElementsList = nodeStructure.SelectNodes("*");

                //Identificare il tipo di log dal numero di campi
                //5 -> Metrologico
                //4 -> Non metrologico

                eventLog.DateTime = EpochLibrary.Unix.ToDateTime(CosemHexStringToInt(xmlElementsList[0].Attributes[0].Value));
                eventLog.DateTime = BaseTime.ConvertUTCToRemoteTime(eventLog.DateTime);
                if (xmlElementsList.Count > 4)
                {
                    //Eventi metrologici
                    eventLog.Counter = CosemHexStringToUshort(xmlElementsList[1].Attributes[0].Value);
                    eventLog.IdEvent = CosemHexStringToByte(xmlElementsList[2].Attributes[0].Value);
                    eventLog.Diagnostic = CosemHexStringToUint(xmlElementsList[3].Attributes[0].Value);
                    eventLog.TotVb = CosemHexStringToUint(xmlElementsList[4].Attributes[0].Value);
                    eventLog.User = string.Empty;
                }
                else
                {
                    //Eventi NON metrologici
                    eventLog.Counter = CosemHexStringToUshort(xmlElementsList[1].Attributes[0].Value);
                    eventLog.IdEvent = CosemHexStringToByte(xmlElementsList[2].Attributes[0].Value);
                    eventLog.Diagnostic = CosemHexStringToUint(xmlElementsList[3].Attributes[0].Value);
                    eventLog.User = string.Empty;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Error while extracting event logs: " + ex.Message, ex);
                return null;
            }
            return eventLog;
        }

        protected override bool Store_Autoconnect(IStrategyResult sr, object oResult)
        {
            LoggerManager.Debug("Store Autoconnect not implemented yet");
            return true;
        }
    }
}
