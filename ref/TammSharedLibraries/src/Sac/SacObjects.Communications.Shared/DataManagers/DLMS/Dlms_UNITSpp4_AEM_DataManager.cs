using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpp4_AEM_DataManager : Dlms_UNITSpxx_DataManager
    {
        public Dlms_UNITSpp4_AEM_DataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone) : base(OFG, RemoteZone) { }

        #region Estrazioni ------------------------------------------------------------------------

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            //Alcuni AEM hanno la versione firmware in formato VisibleString mentre altri in OctectString
            //Finora si conosceva solo il caso VisibleString

            if (oResult is byte[])  //OctetString 
            {
                return Store_VF_asAsciiString(sr, oResult as byte[], objId);
            }
            else
                return Store_VF(sr, oResult as string, objId);
        }

        protected override bool Store_PushScheduler3(IStrategyResult sr, object oResult)
        {
            object[] oVector = (object[])oResult;
            if (oVector.Length > 0)
            {
                List<string> windows = new List<string>(oVector.Length);
                for (int i = 0; i < oVector.Length; i++)
                {
                    object oVectorElement = oVector[i];
                    object[] oVectorElementArray = (object[])oVectorElement;
                    object eltTimeOn = oVectorElementArray[0];
                    object eltDateOn = oVectorElementArray[1];

                    byte[] TimeOn = (byte[])eltTimeOn;
                    byte[] DateOn = (byte[])eltDateOn;

                    if (TimeOn.Length != 4 || DateOn.Length != 5)
                        return false;

                    List<string> autoconnect_timestamp = AutoconnectDate(DateOn);
                    windows.Add($"F;300;{string.Join(";", autoconnect_timestamp)};{TimeOn[0]};{TimeOn[1]};{TimeOn[2]}");
                }
                string stringData = string.Join("-", windows);
                sr.CurrentDeviceConfiguration.AutoConnect = stringData;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got AUTOCONNECT (PUSH SCHEDULER 3): {stringData}");
            }
            return true;
        }

        //protected override bool Store_FirmwareVersionNonMetrological(StrategyResult sr, object oResult, DlmsObjectId objId)
        //{
        //    return Store_VF(sr, oResult as string, objId);
        //}

        #endregion

        //AEM implementa un modo strano (fuori norma BlueBook) per ritornare gli elementi di un profile generic dopo un accesso selettivo
        protected override XmlNodeList GetDataNodes(XmlDocument xDoc)
        {
            XmlNodeList nodi = base.GetDataNodes(xDoc);
            if (nodi.Count == 0)
                nodi = xDoc.SelectNodes("//Data/CompactArray/Array/Structure");
            return nodi;
        }

        #region EVENTS ==========================================================================================================

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            UNITS_GdMEventLog eventLog = new UNITS_GdMEventLog();
            try
            {

                XmlNodeList xmlElementsList = nodeStructure.SelectNodes("*");

                //UNIX Time stamp: Double long unsigned
                eventLog.DateTime = EpochLibrary.Unix.ToDateTime(CosemHexStringToInt(xmlElementsList[0].Attributes[0].Value));
                eventLog.DateTime = BaseTime.ConvertUTCToRemoteTime(eventLog.DateTime);

                //Events counter: Long unsigned
                eventLog.Counter = CosemHexStringToUshort(xmlElementsList[1].Attributes[0].Value);

                //Current status: Long unsigned, as described in table from chapter 6.8.1.

                //Extended status: Unsigned, only two bits are meaningful, see 9.8.8 

                //Type of the event: Unsigned, see 9.8.8

                //Volume at the occurrence of the event: Double long, liters
                eventLog.TotVb = CosemHexStringToUint(xmlElementsList[5].Attributes[0].Value);

                //The index of the user that made the parameterization: Unsigned
                eventLog.User = CosemHexStringToByte(xmlElementsList[6].Attributes[0].Value).ToString();

                //Parameterization type: Long unsigned; see 9.8.8

                eventLog.IdEvent = GetEventID(xmlElementsList[2].Attributes[0].Value, xmlElementsList[3].Attributes[0].Value, xmlElementsList[4].Attributes[0].Value, xmlElementsList[7].Attributes[0].Value);

                //Old value of the parameter: Double long unsigned that represents the value

                //New value of the parameter: Double long unsigned that represents the value

                //Number of seconds that clock was behind before resynchronization: Double Long unsigned

                //Number of seconds that clock was ahead before resynchronization: Double Long unsigned

                //Total number of resynchronizations: Double Long unsigned
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Error while extracting event logs: {0}", ex.Message);
                return null;
            }
            return eventLog;
        }

        private ushort GetEventID(string currentStatus, string extendedStatus, string typeOfEvent, string parameterizationType)
        {

            // currentStatus
            /*  B15: Upper lid open  (Coperchio superiore aperto)
                B14: Lower lid open  (Coperchio inferiore aperto)
                B13: Reversed flow   (Flusso invertito)
                B12: The flow rate is above the value of 7200 liters / hour (Portata superiore al valore di 7200 litri/ora)
                B11: The temperature is above the + 55 Celsius  (Temperatura sopra a +55° Celsius)
                B10: The temperature is below the - 25 Celsius  (Temperatura sotto a -25° Celsius)
                B09: Failure when trying to open the valve  (Fallimento tentativo apertura valvola)
                B08: Failure when trying to close the valve  (Fallimento tentativo chiusura valvola)
                B07: Corrupt database       (Database corrotto)
                B06: Error in volume calculation  (Errore nel calcolo del volume)
                B05: The internal clock is unsynchronized  (Orologio interno non sincronizzato)
                B04: The event buffer is full   (Buffer eventi pieno)
                B03: Generic alarm  (Allarme generico)
                B02: The buffer of events is 90 % full  (Buffer eventi 90% pieno)
                B01: The battery is 90 % consumed   (Batteria 90% consumata)
                B00: No battery  (No batteria)
            */

            // extendedStatus
            // B0 – failure of the US sensor  17
            // B1 – voltage under 3.3 V  18

            /*
             * Questi codici non appaiono in nessun documento in mio possesso, li considero validi, al limite non si presenteranno mai
             B2 - Errore sensore di temperatura  
             B3 - Portata superiore al valore nominale 
             B4 - Portata superiore al valore massimo di 7200 litri/ora
             B5 - Temperatura sotto a -25° Celsius
             B6 - Temperatura sopra a +55° Celsius                                                         
             /*

            //  typeOfEvent
            /* o 0x00 – event has occurred
               o 0x55 – event has disappeared
               o 0xAA – change of a parameter
               o 0xBB – attempt to change a parameter, rejected
               o 0x5A – attempt of DLMS access with an inappropriate password
               o 0xA5 – the firmware of the communication board was updated
             */

            // parameterizationType
            /*     o 0x0000 – resynchronization of the clock
                   o 0x5462 – base temperature changed
                   o 0x5062 – base pressure changed
                   o 0x5077 – working pressure changed
                   o 0x8900 – valve closed
                   o 0x8901 – valve opened
                   o 0x8902 – authorization for the valve operation
                   o 0x9800 – gas day changed
                   o 0x9400 – tariff plan changed
                   o 0xFFF2 – meter went into service mode
                   o 0xFFF0 – meter went into normal mode
               */

            UInt32 current_status, extended_status, type_of_event, parameterization_type;
            if (!UInt32.TryParse(currentStatus, System.Globalization.NumberStyles.HexNumber, null, out current_status))
                return 0;
            if (!UInt32.TryParse(extendedStatus, System.Globalization.NumberStyles.HexNumber, null, out extended_status))
                return 0;
            if (!UInt32.TryParse(typeOfEvent, System.Globalization.NumberStyles.HexNumber, null, out type_of_event))
                return 0;
            if (!UInt32.TryParse(parameterizationType, System.Globalization.NumberStyles.HexNumber, null, out parameterization_type))
                return 0;

            UInt32 status = (current_status << 8) + extended_status;
            try
            {
                switch (type_of_event)
                {
                    #region event has occurred
                    case 0x00:
                        switch (status)
                        {
                            case 0x800000: return 1;
                            case 0x400000: return 2;
                            case 0x200000: return 3;
                            case 0x100000: return 4;
                            case 0x080000: return 5;
                            case 0x040000: return 6;
                            case 0x020000: return 7;
                            case 0x010000: return 8;
                            case 0x008000: return 9;
                            case 0x004000: return 10;
                            case 0x002000: return 11;
                            case 0x001000: return 12;
                            case 0x000800: return 13;
                            case 0x000400: return 14;
                            case 0x000200: return 15;
                            case 0x000100: return 16;
                            case 0x000001: return 17;
                            case 0x000002: return 18;
                            case 0x000004: return 19;
                            case 0x000008: return 20;
                            case 0x000010: return 21;
                            case 0x000020: return 22;
                            case 0x000040: return 23;
                        }
                        break;
                    #endregion

                    #region event has disappeared
                    case 0x55:
                        switch (status)
                        {
                            case 0x800000: return 24;
                            case 0x400000: return 25;
                            case 0x200000: return 26;
                            case 0x100000: return 27;
                            case 0x080000: return 28;
                            case 0x040000: return 29;
                            case 0x020000: return 30;
                            case 0x010000: return 31;
                            case 0x008000: return 32;
                            case 0x004000: return 33;
                            case 0x002000: return 34;
                            case 0x001000: return 35;
                            case 0x000800: return 36;
                            case 0x000400: return 37;
                            case 0x000200: return 38;
                            case 0x000100: return 39;
                            case 0x000001: return 40;
                            case 0x000002: return 41;
                            case 0x000004: return 42;
                            case 0x000008: return 43;
                            case 0x000010: return 44;
                            case 0x000020: return 45;
                            case 0x000040: return 46;
                        }
                        break;
                    #endregion

                    #region change of a parameter
                    case 0xAA:
                        switch (parameterization_type)
                        {
                            case 0x0000: return 47;
                            case 0x5462: return 48;
                            case 0x5062: return 49;
                            case 0x5077: return 50;
                            case 0x8900: return 51;
                            case 0x8901: return 52;
                            case 0x8902: return 53;
                            case 0x9800: return 54;
                            case 0x9400: return 55;
                            case 0xFFF2: return 56;
                            case 0xFFF0: return 57;
                        }
                        break;
                    #endregion

                    #region attempt to change a parameter, rejected
                    case 0xBB:
                        switch (parameterization_type)
                        {
                            case 0x0000: return 58;
                            case 0x5462: return 59;
                            case 0x5062: return 60;
                            case 0x5077: return 61;
                            case 0x8900: return 62;
                            case 0x8901: return 63;
                            case 0x8902: return 64;
                            case 0x9800: return 65;
                            case 0x9400: return 66;
                            case 0xFFF2: return 67;
                            case 0xFFF0: return 68;
                        }
                        break;
                    #endregion

                    #region attempt of DLMS access with an inappropriate password
                    case 0x5A: return 69;
                    #endregion

                    #region the firmware of the communication board was updated
                    case 0xA5: return 70;
                    #endregion
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Error while extracting event ID: {0}", ex.Message, ex);
            }
            return 0;
        }

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.Aem_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }
     
        #endregion

    }
}
