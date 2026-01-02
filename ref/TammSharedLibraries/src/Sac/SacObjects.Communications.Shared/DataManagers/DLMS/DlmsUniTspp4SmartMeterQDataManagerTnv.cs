using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTspp4SmartMeterQDataManagerTnv : DlmsUniTsPxxDataManagerTnv
    {
        public DlmsUniTspp4SmartMeterQDataManagerTnv()
            : base()
        {
            //Nothing custom for now
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF(sr, oResult as string, objId);
        }

        //Override inserito solo per correggere il primo byte della CF17, da rimuovere quando avranno corretto
        public override bool StoreObject(IStrategyResult sr, DlmsObjectId oID, DlmsAttributeId attrIDforLog, object oResult)
        {
            if (oResult == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - No object to extract for {oID}/{attrIDforLog}");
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
                LoggerManager.Error($"ID {sr.IDTLT} - Exception retrieving value for {oID} - Possible different implementation: {ex.Message}");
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
        protected override void ExtractEventLogsFromStruct(DlmsValueAndType dlmsValueAndType, List<EventLog> eventLogs)
        {
            UniTsGdmEventLog eventLog = new UniTsGdmEventLog();
            try
            {
                DlmsValueAndType[] ElementsList = dlmsValueAndType.GetAllChildren();

                //Identificare il tipo di log dal numero di campi
                //5 -> Metrologico
                //4 -> Non metrologico

                eventLog.DateTime = EpochLibrary.Unix.ToDateTime((uint)ElementsList[0].value);
                eventLog.DateTime = BaseTime.ConvertUTCToRemoteTime(eventLog.DateTime);
                if (ElementsList.Length > 4)
                {
                    //Eventi metrologici
                    eventLog.Counter = (ushort)ElementsList[1].value;
                    eventLog.IdEvent = (byte)ElementsList[2].value;
                    eventLog.Diagnostic = (uint)ElementsList[3].value;
                    eventLog.TotVb = (uint)ElementsList[4].value;
                    eventLog.User = string.Empty;
                }
                else
                {
                    //Eventi NON metrologici
                    eventLog.Counter = (ushort)ElementsList[1].value;
                    eventLog.IdEvent = (byte)ElementsList[2].value;
                    eventLog.Diagnostic = (uint)ElementsList[3].value;
                    eventLog.User = string.Empty;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Error while extracting event logs: " + ex.Message, ex);
                return;
            }
            eventLogs.Add(eventLog);
        }

        protected override bool Store_Autoconnect(IStrategyResult sr, object oResult)
        {
            LoggerManager.Debug("Store Autoconnect not implemented yet");
            return true;
        }
    }
}
