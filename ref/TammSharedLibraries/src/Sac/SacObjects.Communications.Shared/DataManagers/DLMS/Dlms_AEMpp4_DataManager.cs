using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_AEMpp4_DataManager : Dlms_UNITSpxx_DataManager
    {
        static DlmsProfileElement AEM_UNITSday_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.LoadProfileWithInterval1, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,        DlmsDataType.OctetString),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,        DlmsDataType.NullData),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,        DlmsDataType.Unsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
            new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g,   DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
        });

        public Dlms_AEMpp4_DataManager()
            : base()
        {
            BaseTime = new TimeZoneHelper();
            ActualDBases = new DlmsDBasess();
            ActualDBases.Add(AEM_UNITSday_ProfileElement);
            ActualLogSources = new LogSources();
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.standard);
            ElementsForPostProcess = new List<DlmsPostProcessUnit>();
            EventsForPostProcess = new List<DlmsPostProcessUnit>();
        }

        public bool Extract_Readout(XmlDocument xDoc, IStrategyResult sr, string sRegistryUserCode, ref MeterCommunicationResult cr)
        {
            try
            {
                //In alternativa poteva essere usato
                //object ReadOut = Dlms_DataManager.ExtractObjectValueFromNormalResponse(xDoc, "//Data");
                //e poi usato il cast per le strutture/tipi attesi
                XmlNodeList structure = xDoc.SelectNodes("//GetResponse/GetResponsenormal/Result/Data/Structure");
                XmlNodeList nodes = null;
                if (structure.Count == 1)
                {
                    nodes = structure[0].ChildNodes;
                }
                if (nodes != null)
                {
                    //0:
                    //Package
                    //1:
                    //Data about the meter
                    if (nodes[1].ChildNodes.Count == 2)
                    {
                        //Controllo lo USERCODE
                        string sDeviceUserCode = StringByteHelper.DecodeOctetStringAsAsciiString(nodes[1].ChildNodes[1].Attributes[0].Value, true);
                        if (!string.IsNullOrEmpty(sRegistryUserCode) && sRegistryUserCode != sDeviceUserCode)
                        {
                            Store_Pdr(sr, sDeviceUserCode);
                            cr = MeterCommunicationResult.OK_WarningUserCode;
                        }
                    }
                    //2:
                    //Last self-reading
                    //3:
                    //Instantaneous value at the time of connection
                    if (nodes[3].ChildNodes.Count == 8)
                    {
                        //Controllo se la data e ora istantanea differisce di al + 2 minuti dall'orario del SAC
                        TimeSpan tSI = BaseTime.ConvertDeviceToUTC(CosemOctetStringToDateTime(nodes[3].ChildNodes[6].Attributes[0].Value)) - DateTime.UtcNow;
                        sr.MeterInfo.ClockDisplacement = tSI.TotalSeconds;
                        if (tSI.Duration() > TimeSpan.FromMinutes(2))
                        {
                            LoggerManager.Info($"ID {sr.IDTLT} - Time difference ({tSI.Duration().TotalMinutes:0.0} minutes) in range to be set");
                            sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
                        }
                    }
                    //4:
                    //Last record load profile
                    if (nodes[4].ChildNodes.Count == 5)
                    {
                        bool[] statuswordbit = CosemBitStringToArray(nodes[4].ChildNodes[3].Attributes[0].Value);

                        //È un consumo giornaliero, non un totalizzatore
                        ////Misura
                        //MeterReading mt = new MeterReading();
                        //mt.Check = (statuswordbit[3] || statuswordbit[5] || statuswordbit[6] || statuswordbit[7] || statuswordbit[10] || statuswordbit[11] || statuswordbit[12] || statuswordbit[13]) ?
                        //    ValidityCheck.Invalid : ValidityCheck.Ok;
                        //mt.PhysicalQuantity = OutType.Tot_Vb_g;
                        //mt.Valore = (double)CosemHexStringToUlong(nodes[4].ChildNodes[1].Attributes[0].Value) / 1000.0;
                        //mt.Timestamp = CosemOctetStringToDateTime(nodes[4].ChildNodes[0].Attributes[0].Value);
                        //sr.Readings.Add(mt);

                        //È un consumo giornaliero, non un totalizzatore
                        ////Misura Errore
                        //MeterReading mte = new MeterReading();
                        //mte.Check = mt.Check;
                        //mte.PhysicalQuantity = OutType.Tot_Vme_g;
                        //mte.Valore = (double)CosemHexStringToUlong(nodes[4].ChildNodes[2].Attributes[0].Value) / 1000.0;
                        //mte.Timestamp = mt.Timestamp;
                        //sr.Readings.Add(mte);

                        //Diagnostica
                        if (statuswordbit[0] || statuswordbit[1])
                        {
                            sr.DiagnosticInformation.Add(MeterDiag.Low_battery);
                        }

                        if (statuswordbit[3])
                        {
                            sr.DiagnosticInformation.Add(MeterDiag.Allarme_generico);
                        }

                        if (statuswordbit[4])
                        {
                            sr.DiagnosticInformation.Add(MeterDiag.Registro_eventi_pieno);
                        }

                        //A cosa serve queste bit
                        //if (statuswordbit[5])
                        //{
                        //    sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
                        //}

                        if (statuswordbit[6])
                        {
                            sr.DiagnosticInformation.Add(MeterDiag.Errore_attuazione);
                        }

                        if (statuswordbit[8])
                        {
                            sr.DiagnosticInformation.Add(MeterDiag.Errore_valvola_in_chiusura);
                        }

                        if (statuswordbit[9])
                        {
                            sr.DiagnosticInformation.Add(MeterDiag.Errore_valvola_in_apertura);
                        }

                        if (statuswordbit[10] || statuswordbit[11])
                        {
                            sr.DiagnosticInformation.Add(MeterDiag.Temperatura_fuori_range);
                        }

                        if (statuswordbit[12])
                        {
                            sr.DiagnosticInformation.Add(MeterDiag.Portata_contatore_fuori_limite);
                        }

                        if (statuswordbit[13])
                        {
                            sr.DiagnosticInformation.Add(MeterDiag.Flusso_inverso);
                        }

                    }
                    //5:
                    //Meter Status: tensioni ed intensità GSM
                    if (nodes[5].ChildNodes.Count == 4)
                    {
                        sr.MeterInfo.BatteryVoltage2 = (double)CosemHexStringToUshort(nodes[5].ChildNodes[1].Attributes[0].Value) / 1000.0;

                        byte CampoGSM = CosemHexStringToByte(nodes[5].ChildNodes[2].Attributes[0].Value);
                        //MeterTableDEC mt = new MeterTableDEC();         //TODO ma vale la pena creare una Table per il solo campo GSM?
                        //mt.Tipo = TipoTable.TableDEC;
                        //mt.DataS = DateTime.Now;
                        //mt.CampoGSM = (double)CampoGSM * 2 - 113;
                        //sr.StTable.Add(mt);
                        sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertCSQ(CampoGSM);
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception: {0}", ex, ex.Message);
                return false;
            }
            return true;
        }

        protected override bool Store_Autoconnect(IStrategyResult sr, object oResult)
        {
            LoggerManager.Warn("ID {0} - Autoconnect reading not implemented yet!", sr.IDTLT);
            return false;
        }

        #region OBJECTVALUES ====================================================================================================

        //protected override bool Store_BatteryLifeTime(IStrategyResult sr, object oResult)
        //{
        //    UInt32 BatteryResidualInSeconds = (UInt32)oResult;
        //    sr.MeterInfo.BatteryCharge2 = 87648 - BatteryResidualInSeconds; //Tempo residuo in ore
        //    LoggerManager.Debug("ID {0} - Support battery estimated residual time: {1} hours", sr.IDTLT, sr.MeterInfo.BatteryCharge2);
        //    return true;
        //}

        protected override bool Store_BatteryResidual(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            UInt32 BatteryResidualInSeconds = (UInt32)oResult;
            sr.MeterInfo.BatteryDataLogger = 87648 - BatteryResidualInSeconds; //Tempo residuo in ore
            LoggerManager.Debug("ID {0} - Support battery estimated residual time: {1} hours", sr.IDTLT, sr.MeterInfo.BatteryDataLogger);
            return true;
        }

        #endregion

        #region DBASE ==========================================================================================================

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            //Last two bits equal to 0
            if ((status[0] & 0x03) == 0)
                return ValidityCheck.Ok;
            else
                return ValidityCheck.Invalid;
        }

        #endregion

        #region EVENTS ==========================================================================================================

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            UNITS_GdMEventLog eventLog = new UNITS_GdMEventLog();
            try
            {
                XmlNodeList xmlElementsList = nodeStructure.SelectNodes("*");

                //Time stamp
                eventLog.DateTime = CosemOctetStringToDateTime(xmlElementsList[0].Attributes[0].Value);
                eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);

                //Events counter
                eventLog.Counter = CosemHexStringToUshort(xmlElementsList[1].Attributes[0].Value);

                //Current status

                //Extended status

                //Type of the event

                //Volume at the occurrence of the event
                eventLog.TotVb = CosemHexStringToUint(xmlElementsList[5].Attributes[0].Value);

                //The index of the user that made the parameterization
                eventLog.User = CosemHexStringToByte(xmlElementsList[6].Attributes[0].Value).ToString();

                //Current status
                //Extended status
                //Type of the event
                //Parameterization type
                eventLog.IdEvent = GetEventID(xmlElementsList[2].Attributes[0].Value, xmlElementsList[3].Attributes[0].Value, xmlElementsList[4].Attributes[0].Value, xmlElementsList[7].Attributes[0].Value);

                //Old value of the parameter

                //New value of the parameter

                //Number of seconds that clock was behind before resynchronization

                //Number of seconds that clock was ahead before resynchronization

                //Number of resynchronizations
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Error while extracting event logs: {0}", ex.Message);
                return null;
            }
            return eventLog;
        }

        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.StandardAEM_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        private ushort GetEventID(string currentStatus, string extendedStatus, string typeOfEvent, string parameterizationType)
        {
            ushort ret;
            string key;
            try
            {
                switch (typeOfEvent)
                {
                    case "00":  // event occurred
                    case "55":  // event finished
                        key = typeOfEvent + currentStatus + extendedStatus;
                        break;
                    case "AA":  //change of a parameter
                    case "BB":  //attempt to change a parameter, rejected
                        key = typeOfEvent + parameterizationType;
                        break;
                    //case "5A":  //attempt of DLMS access with an inappropriate password
                    //case "A5":  //the firmware of the communication board was updated
                    default:
                        key = typeOfEvent;
                        break;
                }
                AemEventDiz.TryGetValue(key, out ret);  //Se 'key' non è presente nel diz 'ret' assume il valore di default (0)
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Error while extracting event ID: " + ex.Message, ex);
                ret = 0;
            }
            return ret;
        }

        protected static readonly ReadOnlyDictionary<string, ushort> AemEventDiz = new ReadOnlyDictionary<string, ushort>(new Dictionary<string, ushort>()
        {
            // event has occurred
            ["00800000"] = 1,
            ["00400000"] = 2,
            ["00200000"] = 3,
            ["00100000"] = 4,
            ["00080000"] = 5,
            ["00040000"] = 6,
            ["00020000"] = 7,
            ["00010000"] = 8,
            ["00008000"] = 9,
            ["00004000"] = 10,
            ["00002000"] = 11,
            ["00001000"] = 12,
            ["00000800"] = 13,
            ["00000400"] = 14,
            ["00000200"] = 15,
            ["00000100"] = 16,
            ["00000001"] = 17,
            ["00000002"] = 18,
            ["00000004"] = 19,
            ["00000008"] = 20,
            ["00000010"] = 21,
            ["00000020"] = 22,
            ["00000040"] = 23,

            ["55800000"] = 24,
            ["55400000"] = 25,
            ["55200000"] = 26,
            ["55100000"] = 27,
            ["55080000"] = 28,
            ["55040000"] = 29,
            ["55020000"] = 30,
            ["55010000"] = 31,
            ["55008000"] = 32,
            ["55004000"] = 33,
            ["55002000"] = 34,
            ["55001000"] = 35,
            ["55000800"] = 36,
            ["55000400"] = 37,
            ["55000200"] = 38,
            ["55000100"] = 39,
            ["55000001"] = 40,
            ["55000002"] = 41,
            ["55000004"] = 42,
            ["55000008"] = 43,
            ["55000010"] = 44,
            ["55000020"] = 45,
            ["55000040"] = 46,

            //change of a parameter
            ["AA0000"] = 47,
            ["AA5462"] = 48,
            ["AA5062"] = 49,
            ["AA5077"] = 50,
            ["AA8900"] = 51,
            ["AA8901"] = 52,
            ["AA8902"] = 53,
            ["AA9800"] = 54,
            ["AA9400"] = 55,
            ["AAFFF2"] = 56,
            ["AAFFF0"] = 57,

            //attempt to change a parameter, rejected
            ["BB0000"] = 58,
            ["BB5462"] = 59,
            ["BB5062"] = 60,
            ["BB5077"] = 61,
            ["BB8900"] = 62,
            ["BB8901"] = 63,
            ["BB8902"] = 64,
            ["BB9800"] = 65,
            ["BB9400"] = 66,
            ["BBFFF2"] = 67,
            ["BBFFF0"] = 58,

            //attempt of DLMS access with an inappropriate password
            ["5A"] = 69,

            //the firmware of the communication board was updated
            ["A5"] = 70
        });


       

        #endregion
    }
}
