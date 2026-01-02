using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_Janz_DataManager : Dlms_DataManager
    {
        public static readonly DlmsProfileElement JanzQuarter_ProfileElement = new DlmsProfileElement(DataHelper.Period.QuarterHour, DlmsObjectId.LoadProfileRecordingPeriod1, new CapturedEntityDescriptor[]
        {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,          DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,          DlmsDataType.Unsigned),
                    new CapturedEntityDescriptor(OutType.EP,               OutType.EP,            DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EPexp,            OutType.EPexp,         DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQInd,            OutType.EQInd,         DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQCap,            OutType.EQCap,         DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQexpInd,         OutType.EQexpInd,      DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.EQexpCap,         OutType.EQexpCap,      DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter)
        });
        public static readonly DlmsProfileElement JanzDaily_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Billing_2, new CapturedEntityDescriptor[]
        {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,           DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.Tot_EP_g,         OutType.Tot_EP_g,       DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_g,      OutType.Tot_EPexp_g,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQInd_g,      OutType.Tot_EQInd_g,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQCap_g,      OutType.Tot_EQCap_g,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_g,   OutType.Tot_EQexpInd_g, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpCap_g,   OutType.Tot_EQexpCap_g, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),

                    //new CapturedEntityDescriptor(OutType.Clock,            OutType.None,            DlmsDataType.OctetString),
                    //new CapturedEntityDescriptor(OutType.Tot_EP_g,         OutType.Tot_EP_g,        DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.Tot_EP_g,         OutType.Tot_EP_g, 1,     DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.Tot_EP_g,         OutType.Tot_EP_g, 2,     DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.Tot_EP_g,         OutType.Tot_EP_g, 3,     DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.PiccoPotAtt,      OutType.PiccoPotAtt,     DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.None,             OutType.None,            DlmsDataType.OctetString)
        });
        public static readonly DlmsProfileElement JanzDaily_BillingProfileElement = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing_Period_1_T1, new CapturedEntityDescriptor[]
        {
                    new CapturedEntityDescriptor(OutType.Clock,           OutType.None,               DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.Tot_EP_pf,       OutType.Tot_EP_pf, 1,       DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EP_pf,       OutType.Tot_EP_pf, 2,       DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EP_pf,       OutType.Tot_EP_pf, 3,       DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EP_pf,       OutType.Tot_EP_pf, 4,       DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_pf,    OutType.Tot_EPexp_pf, 1,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_pf,    OutType.Tot_EPexp_pf, 2,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_pf,    OutType.Tot_EPexp_pf, 3,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EPexp_pf,    OutType.Tot_EPexp_pf, 4,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.Tot_EQInd_pf,    OutType.Tot_EQInd_pf, 1,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQInd_pf,    OutType.Tot_EQInd_pf, 2,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQInd_pf,    OutType.Tot_EQInd_pf, 3,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQInd_pf,    OutType.Tot_EQInd_pf, 4,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQCap_pf,    OutType.Tot_EQCap_pf, 1,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQCap_pf,    OutType.Tot_EQCap_pf, 2,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQCap_pf,    OutType.Tot_EQCap_pf, 3,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQCap_pf,    OutType.Tot_EQCap_pf, 4,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_pf, OutType.Tot_EQexpInd_pf, 1, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_pf, OutType.Tot_EQexpInd_pf, 2, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_pf, OutType.Tot_EQexpInd_pf, 3, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpInd_pf, OutType.Tot_EQexpInd_pf, 4, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpCap_pf, OutType.Tot_EQexpCap_pf, 1, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpCap_pf, OutType.Tot_EQexpCap_pf, 2, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpCap_pf, OutType.Tot_EQexpCap_pf, 3, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    new CapturedEntityDescriptor(OutType.Tot_EQexpCap_pf, OutType.Tot_EQexpCap_pf, 4, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),

                    new CapturedEntityDescriptor(OutType.PiccoPotAtt,     OutType.PiccoPotAtt,        DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.None,            OutType.None,               DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.PiccoPotAttExp,  OutType.PiccoPotAttExp,     DlmsDataType.DoubleLongUnsigned),
                    new CapturedEntityDescriptor(OutType.None,            OutType.None,               DlmsDataType.OctetString),

                    //new CapturedEntityDescriptor(OutType.Clock,            OutType.None,            DlmsDataType.OctetString),
                    //new CapturedEntityDescriptor(OutType.Tot_EP_pf,        OutType.Tot_EP_pf,       DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.Tot_EP_pf,        OutType.Tot_EP_pf, 1,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.Tot_EP_pf,        OutType.Tot_EP_pf, 2,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.Tot_EP_pf,        OutType.Tot_EP_pf, 3,    DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.PiccoPotAtt_pf,   OutType.PiccoPotAtt_pf,  DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                    //new CapturedEntityDescriptor(OutType.None,             OutType.None,            DlmsDataType.OctetString)
        });

        public static readonly LogSources JanzLogSources = new LogSources(new Dlms_LogSourceInfo[]
          {
              new Dlms_LogSourceInfo(DlmsObjectId.EventLog1_ACTARIS, LogSource.standard),
              new Dlms_LogSourceInfo(DlmsObjectId.EventLogSubGroup11_CONTAR, LogSource.metrological),
              new Dlms_LogSourceInfo(DlmsObjectId.EventLogSubGroup12_CONTAR, LogSource.metrological_alarm),
              new Dlms_LogSourceInfo(DlmsObjectId.EventLogSubGroup13_CONTAR, LogSource.communication),
              new Dlms_LogSourceInfo(DlmsObjectId.EventLogSubGroup14_CONTAR, LogSource.commparameter),
              new Dlms_LogSourceInfo(DlmsObjectId.EventLogSubGroup20_CONTAR, LogSource.extra),
              new Dlms_LogSourceInfo(DlmsObjectId.EventLogSubGroup31_CONTAR, LogSource.Source6),
              new Dlms_LogSourceInfo(DlmsObjectId.EventLogSubGroup32_CONTAR, LogSource.Source7),
              new Dlms_LogSourceInfo(DlmsObjectId.EventLogSubGroup40_CONTAR, LogSource.Source8),
              new Dlms_LogSourceInfo(DlmsObjectId.EventLogSubGroup50_CONTAR, LogSource.Source9),
              new Dlms_LogSourceInfo(DlmsObjectId.EventLogSubGroup60_CONTAR, LogSource.Source10)
          });

        public Dlms_Janz_DataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
            : base(ofgc, remoteZoneCode, remoteZoneCode)
        {
            ActualLogSources = JanzLogSources;
            //ActualDBases.Add(JanzQuarter_ProfileElement);         Meglio leggerlo solo su richiesta esplicita? Sì, con estrazione Custom
            ActualDBases.Add(JanzDaily_ProfileElement);
            ActualDBases.Add(JanzDaily_BillingProfileElement);
        }

        public bool ExtractDeviceMessage(IStrategyResult sr, PushMessage dataMessage, XmlDocument xDoc)
        {
            //Distinguere CF118 da Evento/Allarme
            //------- CF118 -------
            //<GloGeneral>
            //  <OctetString Value='2F19059099164103' />
            //  <DataNotification>
            //    <LongInvokeIdAndPriority Value='00000020' />
            //    <TimeStamp Value='' />
            //    <NotificationBody>
            //      <Data>
            //        <OctetString Value='1259AF72C20000000009000000330000000059AF72C0008000000032000000000100' />
            //      </Data>
            //    </NotificationBody>
            //  </DataNotification>
            //</GloGeneral>
            //------- EVENTO ------
            //Vedi mail di jose.figueiredo@contar.pt di giovedì 30/11/2017 17:13
            //Il numero di elementi della struttura dovrebbe essere 3 anziché 2
            //Strana la presenza dell'array di un elemento nel campo 'Data'
            //Ci sarà da aspettarsi novità su questa codifica?????? 
            //<GloGeneral>
            //  <OctetString Value='2F19059099164103' />
            //  <EventNotificationRequest>
            //	  <AttributeDescriptor>
            //		<ClassId Value='0007' />
            //		<InstanceId Value='0000636206FF' />
            //		<AttributeId Value='02' />
            //	  </AttributeDescriptor>
            //	  <Data>
            //		<Array Qty='0001' >
            //		  <Structure Qty='0002' >
            //			<OctetString Value='07DA0B02020C000000000000' />
            //			<Unsigned Value='14' />
            //		  </Structure>
            //		</Array>
            //	  </Data>
            //	</EventNotificationRequest>
            //</GloGeneral>
            if (IsElementPresent(xDoc, "DataNotification"))
            {
                object CF = ExtractObjectValueFromNormalResponse(xDoc);
                StorePush(sr, CF as byte[]);
            }
            else if (IsElementPresent(xDoc, "EventNotificationRequest"))
            {
                MeterEvent me = ExtractEventNotification(sr.IDTLT, xDoc);
                if (me != null)
                    sr.AlarmEvent.Add(me);
                //Purtroppo non è detto che non si sia perso qualche evento precedente quindi, in ogni caso, occorrerà procedere con
                //letture selettive periodiche ed aggiornare il LKV in base a quelle letture
            }
            else
            {
                LoggerManager.Warn("ID {0} - wrong message type", sr.IDTLT);
                return false;
            }
            ReadingsCleanUp(sr.IDTLT);
            ReadingsAggregation(sr);
            return true;
        }
        bool IsElementPresent(XmlDocument xDoc, string element_name)
        {
            return (xDoc.SelectSingleNode("//" + element_name) != null);
        }

        #region Eventi

        //Metodo di estrazione che si basa sulla strittura XML come riportata poco sopra e 
        //descritta nella email jose.figueiredo@contar.pt di giovedì 30/11/2017 17:13
        protected override MeterEvent ExtractEventNotification(string id, XmlDocument xDoc)
        {
            XmlNode tmp = xDoc.SelectSingleNode("//InstanceId/@Value");
            if (tmp == null)
                return null;
            ulong obis = ulong.Parse(tmp.Value, System.Globalization.NumberStyles.HexNumber);
            foreach (Dlms_LogSourceInfo item in JanzLogSources)
            {
                if ((ulong)item.LogObjId == obis)
                {
                    XmlNode x = xDoc.SelectSingleNode("//Data/Array/Structure");
                    EventLog el = ExtractEventLogFromXmlNode(x);
                    List<MeterEvent> result_pre = new List<MeterEvent>(1);
                    if (FillStrategyResultWithEvent(el, result_pre, item.EventType))
                        return result_pre[0];
                }
            }
            return null;
        }

        protected class EventLog1a_Contar : EventLog     //Synchro & Finished quality
        {
            public DateTime timestamp2 { get; set; }

            public override bool FillInfoAggiuntive(MeterEvent me)
            {
                me.InfoAggiuntive1 = "Timestamp: " + timestamp2.ToString();
                return true;
            }
            static public EventLog Parse(XmlNodeList xmlElementsList)
            {
                try
                {
                    EventLog1a_Contar tmp = new EventLog1a_Contar();
                    tmp.timestamp2 = CosemOctetStringToDateTime(xmlElementsList[2].Attributes[0].Value);
                    return tmp;
                }
                catch (Exception)
                {
                    LoggerManager.Warn("Unknown event description error (4a)");
                    return new EventLog();
                }
            }
        }
        //Questo evento non appare nel manuale ... frutto di errore o qualche GdM loha davvero spedito?
        protected class EventLog1b_Contar : EventLog     //Demand
        {
            public UInt32 ApparentPowerThreshold { get; set; }
            public override bool FillInfoAggiuntive(MeterEvent me)
            {
                me.InfoAggiuntive1 = "Timestamp: " + ApparentPowerThreshold.ToString();
                return true;
            }
            static public EventLog Parse(XmlNodeList xmlElementsList)
            {
                try
                {
                    EventLog1b_Contar tmp = new EventLog1b_Contar();
                    tmp.ApparentPowerThreshold = CosemHexStringToUint(xmlElementsList[2].Attributes[0].Value);
                    return tmp;
                }
                catch (Exception)
                {
                    LoggerManager.Warn("Unknown event description error (4a)");
                    return new EventLog();
                }
            }
        }
        protected class EventLog2_Contar : EventLog     //PowerContract
        {
            public UInt32[] NewPowerContract { get; set; }
            public UInt32[] FormerPowerContract { get; set; }
            public override bool FillInfoAggiuntive(MeterEvent me)
            {
                me.InfoAggiuntive1 = "New power contract: " + string.Join(", ", NewPowerContract.Select(t => t.ToString()));
                me.InfoAggiuntive2 = "Former power contract: " + string.Join(", ", FormerPowerContract.Select(t => t.ToString()));
                return true;
            }
            static public EventLog Parse(XmlNodeList xmlElementsList)
            {
                try
                {
                    EventLog2_Contar tmp = new EventLog2_Contar();
                    tmp.NewPowerContract = new uint[6];
                    tmp.FormerPowerContract = new uint[6];
                    for (int i = 0; i < 6; i++)
                    {
                        tmp.NewPowerContract[i] = CosemHexStringToUint(xmlElementsList[i + 2].Attributes[0].Value);
                        tmp.FormerPowerContract[i] = CosemHexStringToUint(xmlElementsList[i + 6 + 2].Attributes[0].Value);
                    }
                    return tmp;
                }
                catch (Exception)
                {
                    LoggerManager.Warn("Unknown event description error (4a)");
                    return new EventLog();
                }
            }
        }
        protected class EventLog4a_Contar : EventLog        //Firmware
        {
            public string ActiveCoreFirmware { get; set; }
            public string ActiveApplicationFirmware { get; set; }
            public string CommunicationModuleFirmware { get; set; }
            public string FormerApplicationFirmware { get; set; }

            public override bool FillInfoAggiuntive(MeterEvent me)
            {
                me.InfoAggiuntive1 = "Active - core: " + ActiveCoreFirmware + ", application: " + ActiveApplicationFirmware + " communucation: " + CommunicationModuleFirmware;
                me.InfoAggiuntive2 = "Former application " + FormerApplicationFirmware;
                return true;
            }
            static public EventLog Parse(XmlNodeList xmlElementsList)
            {
                try
                {
                    EventLog4a_Contar tmp = new EventLog4a_Contar();
                    tmp.ActiveCoreFirmware = StringByteHelper.DecodeOctetStringAsAsciiString(xmlElementsList[2].Attributes[0].Value, false);
                    tmp.ActiveApplicationFirmware = StringByteHelper.DecodeOctetStringAsAsciiString(xmlElementsList[3].Attributes[0].Value, false);
                    tmp.CommunicationModuleFirmware = StringByteHelper.DecodeOctetStringAsAsciiString(xmlElementsList[4].Attributes[0].Value, false);
                    tmp.FormerApplicationFirmware = StringByteHelper.DecodeOctetStringAsAsciiString(xmlElementsList[5].Attributes[0].Value, false);
                    return tmp;
                }
                catch (Exception)
                {
                    LoggerManager.Warn("Unknown event description error (4a)");
                    return new EventLog();
                }
            }
        }
        protected class EventLog4b_Contar : EventLog        //Disconnect control
        {
            public bool PreviousDisconnectControlStatus { get; set; }
            public bool CurrentDisconnectControlStatus { get; set; }
            public UInt32 CurrentlyActivePowerThreshold { get; set; }
            public byte ICPPowerControlInhibitionValue { get; set; }

            static public EventLog Parse(XmlNodeList xmlElementsList)
            {
                try
                {
                    EventLog4b_Contar tmp = new DataManagers.Dlms_Janz_DataManager.EventLog4b_Contar();
                    tmp.CurrentDisconnectControlStatus = CosemHexStringToBool(xmlElementsList[2].Attributes[0].Value);
                    tmp.PreviousDisconnectControlStatus = CosemHexStringToBool(xmlElementsList[3].Attributes[0].Value);
                    tmp.CurrentlyActivePowerThreshold = CosemHexStringToUint(xmlElementsList[4].Attributes[0].Value);
                    tmp.ICPPowerControlInhibitionValue = CosemHexStringToByte(xmlElementsList[5].Attributes[0].Value);
                    return tmp;
                }
                catch (Exception)
                {
                    LoggerManager.Warn("Unknown event description error (4b)");
                    return new EventLog();
                }
            }
            public override bool FillInfoAggiuntive(MeterEvent me)
            {
                me.InfoAggiuntive1 = string.Format("Previoious status: {0} - Current: {1}", PreviousDisconnectControlStatus, CurrentDisconnectControlStatus);
                me.InfoAggiuntive2 = string.Format("Currently active power threshold: {0} - ICP Power Control Inhibition Value: {1}", CurrentlyActivePowerThreshold, ICPPowerControlInhibitionValue);
                return true;
            }
        }

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            EventLog result = null;
            //In base alla struttura della risposta occorre capire che tipo di evento è
            //Il numero di campi:
            // 2:  Standard, Configuration, Power Quality, Fraud Detection, Communication
            // 3a: Synchronization, Finished Quality
            // 3b: Demand management
            // 4:  Power Contract, 
            // 6a: Firmware,
            // 6b: Disconnect,
            try
            {
                XmlNodeList xmlElementsList = nodeStructure.SelectNodes("*");
                switch (xmlElementsList.Count)
                {
                    case 2:
                        result = new EventLog();
                        break;
                    case 3:
                        if (xmlElementsList[2].Name == "OctetString")
                            result = EventLog1a_Contar.Parse(xmlElementsList);
                        else
                            result = EventLog1b_Contar.Parse(xmlElementsList);
                        break;
                    case 14:
                        result = EventLog2_Contar.Parse(xmlElementsList);
                        break;
                    case 6:
                        if (xmlElementsList[2].Name == "OctetString")
                            result = EventLog4a_Contar.Parse(xmlElementsList);
                        else
                            result = EventLog4b_Contar.Parse(xmlElementsList);
                        break;
                    default:
                        LoggerManager.Error("Error while extracting event logs: unknown logbook");
                        return null;
                }
                result.DateTime = CosemOctetStringToDateTime(xmlElementsList[0].Attributes[0].Value);
                result.IdEvent = CosemHexStringToByte(xmlElementsList[1].Attributes[0].Value);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Error while extracting event logs: {0}", ex, ex.Message);
                return null;
            }
            return result;
        }

        //EventLog ExtractEventLog1a(XmlNodeList xmlElementsList)
        //{
        //    EventLog1a_Contar tmp = new EventLog1a_Contar();
        //    tmp.timestamp2 = CosemOctetStringToDateTime(xmlElementsList[2].Attributes[0].Value);
        //    return tmp;
        //}
        //EventLog ExtractEventLog1b(XmlNodeList xmlElementsList)
        //{
        //    EventLog1b_Contar tmp = new EventLog1b_Contar();
        //    tmp.ApparentPowerThreshold = CosemHexStringToUint(xmlElementsList[2].Attributes[0].Value);
        //    return tmp;
        //}
        //EventLog ExtractEventLog4b(XmlNodeList xmlElementsList)     //Disconnect control
        //{
        //    EventLog4b_Contar tmp = new EventLog4b_Contar();
        //    tmp.CurrentDisconnectControlStatus = CosemHexStringToBool(xmlElementsList[2].Attributes[0].Value);
        //    tmp.PreviousDisconnectControlStatus = CosemHexStringToBool(xmlElementsList[3].Attributes[0].Value);
        //    tmp.CurrentlyActivePowerThreshold = CosemHexStringToUint(xmlElementsList[4].Attributes[0].Value);
        //    tmp.ICPPowerControlInhibitionValue = CosemHexStringToByte(xmlElementsList[5].Attributes[0].Value);
        //    return tmp;
        //}

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            MeterEvent meterEvent = new MeterEvent();
            meterEvent.DataEvento = eventLog.DateTime;
            meterEvent.SourceQueue = (int)logSrc;
            meterEvent.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(meterEvent.DataEvento);
            meterEvent.HexEvento = eventLog.IdEvent.ToString("X4");
            EgId.EInfoBase x = ContarEventDescription.GetFor((int)logSrc, eventLog.IdEvent);
            meterEvent.Descrizione = x.description;
            meterEvent.InizioFine = x.fase;
            meterEvent.GlobalID = x.globalID;

            eventLog.FillInfoAggiuntive(meterEvent);

            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent grazie all'interfaccia IEquatable di MeterEvent
                return false;
            lme.Add(meterEvent);
            return true;
        }

        public override bool StoreObject(IStrategyResult sr, DlmsObjectId oID, DlmsAttributeId attrIDforLog, object oResult)
        {
            if (oResult == null)
            {
                LoggerManager.Warn("ID {0} - No object to extract for {1}/{2}", sr.IDTLT, oID, attrIDforLog);
                return false;
            }
            try
            {
                switch (oID)
                {
                    case DlmsObjectId.GPRSParameters:
                        return Store_GPRSParameters(sr, oResult);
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

        protected virtual bool Store_GPRSParameters(IStrategyResult sr, object oResult)
        {
            //Per adesso i limito ad estrarre il livello di segnale
            ushort connState = (ushort)((object[])oResult)[6];
            byte tmp = (byte)((connState & 0xFF00) >> 8);

            sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertCSQ(tmp);

            return true;
        }
        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            //oResult=8648514850 => ascii  V0103 => significato V1.3
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        private static class ContarEventDescription
        {
            #region Dizionari

            private static Dictionary<int, EgId.EInfoBase>[] EventDescriptionForCodeve;

            //Dizionario Billing End - CODEVE4 - Virtual log
            private static readonly Dictionary<int, EgId.EInfoBase> Billing_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 1, new EgId.EInfoBase("Billing period closure", EventStartEnd.NonDefinito) }
            };
            //Dizionario STANDARD - CODEVE1 - Subgroup 10
            private static readonly Dictionary<int, EgId.EInfoBase> Standard_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 1, new EgId.EInfoBase("Reboot with loss of data", EventStartEnd.NonDefinito) },
                { 2, new EgId.EInfo("Reboot without loss of data", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 3, new EgId.EInfo("Power Down", EventStartEnd.NonDefinito, EgId.LastGasp) },
                { 4, new EgId.EInfo("Power Down in phase 1", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 5, new EgId.EInfo("Power Down in phase 2", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 6, new EgId.EInfo("Power Down in phase 3", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 7, new EgId.EInfoBase("Neutral loss", EventStartEnd.Inizio) },
                { 8, new EgId.EInfo("Low Battery", EventStartEnd.NonDefinito, EgId.AlimentazioneLivelloBatteriaInferioreA10) },
                { 9, new EgId.EInfo("Critical Internal Error", EventStartEnd.NonDefinito, EgId.GraveErroreSoftware) },
                { 21, new EgId.EInfo("Power Up in phase 1", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 22, new EgId.EInfo("Power Up in phase 2", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 23, new EgId.EInfo("Power Up in phase 3", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 24, new EgId.EInfo("DST time change", EventStartEnd.Inizio, EgId.DSTOraLegale) },
                { 25, new EgId.EInfo("DST time change", EventStartEnd.Fine, EgId.DSTOraLegale) },
                { 26, new EgId.EInfoBase("Power up", EventStartEnd.NonDefinito) },
                { 27, new EgId.EInfoBase("Neutral loss", EventStartEnd.Fine) },
                { 28, new EgId.EInfoBase("Changes to ModBus Address or Baud rate", EventStartEnd.NonDefinito) },
                { 29, new EgId.EInfoBase("HAN access profile changed", EventStartEnd.NonDefinito) },
                { 30, new EgId.EInfo("Other parameters changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 31, new EgId.EInfo("Communication ports parameters change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 32, new EgId.EInfo("Reading password change", EventStartEnd.NonDefinito, EgId.PasswordModificata) },
                { 33, new EgId.EInfo("Parameterization password change", EventStartEnd.NonDefinito, EgId.PasswordModificata) },
                { 34, new EgId.EInfo("Firmware password change", EventStartEnd.NonDefinito, EgId.PasswordModificata) },
                { 36, new EgId.EInfo("Automatic daylight - saving time change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 38, new EgId.EInfo("Load profile capture period change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 39, new EgId.EInfo("Transform ratio changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 40, new EgId.EInfo("Clock synchronization mode changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 41, new EgId.EInfo("Active calendar name change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 44, new EgId.EInfo("Closure command prompted contract 1", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 45, new EgId.EInfo("Parameters contract 1 changed", EventStartEnd.NonDefinito, EgId.Unknown) },  // Clyde
                { 47, new EgId.EInfo("Special days table contract 1 passive change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 48, new EgId.EInfo("Seasons table contract 1 passive change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 49, new EgId.EInfo("Contract 1 passive cleared", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 50, new EgId.EInfo("Automatic billing end contract 1 passive change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 51, new EgId.EInfo("Activation date contract 1 passive change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 52, new EgId.EInfo("Closure command prompted contract 2", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 53, new EgId.EInfo("Parameters contract 2 changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 54, new EgId.EInfo("Special days table contract 2 passive change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 55, new EgId.EInfo("Seasons table contract 2 passive change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 56, new EgId.EInfo("Contract 2 passive cleared", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 57, new EgId.EInfo("Automatic billing end contract 2 passive change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 58, new EgId.EInfo("Activation date contract 2 passive change", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 90, new EgId.EInfo("Time threshold for voltage sags and swells changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 91, new EgId.EInfo("Time threshold for long power failures (T) changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 92, new EgId.EInfo("Nominal voltage (Vn) changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 93, new EgId.EInfo("Max voltage level changed (+V)", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 94, new EgId.EInfo("Min voltage level changed (-V)", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 95, new EgId.EInfo("Threshold for long power failures changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 99, new EgId.EInfo("Passwords reset to factory default", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 100, new EgId.EInfo("Reset to factory defaults", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 101, new EgId.EInfo("Season change contract 1", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 102, new EgId.EInfo("Season change contract 2", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 104, new EgId.EInfo("Manual billing", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 108, new EgId.EInfo("Reset power max contract1", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 109, new EgId.EInfo("Reset power max contract2", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 110, new EgId.EInfo("Reset load profile", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 111, new EgId.EInfo("Overflow", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 255, new EgId.EInfo("Standard Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            //Dizionario PowerContract - UNUSED - Subgroup 11
            private static readonly Dictionary<int, EgId.EInfoBase> PowerContract_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 96, new EgId.EInfoBase("Contract power changed", EventStartEnd.NonDefinito) },
                { 255, new EgId.EInfo("Power Contract Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            //Dizionario Firmware - UNUSED - Subgroup 12
            private static readonly Dictionary<int, EgId.EInfoBase> Firmware_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 97, new EgId.EInfoBase("Firmware update", EventStartEnd.NonDefinito) },
                { 119, new EgId.EInfoBase("Firmware comm update", EventStartEnd.NonDefinito) },
                { 255, new EgId.EInfo("Firmware Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            //Dizionario SYNCHRONIZATION - UNUSED - Subgroup 13
            private static readonly Dictionary<int, EgId.EInfoBase> Synchro_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 98, new EgId.EInfo("Clock synchronization", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 255, new EgId.EInfo("Synchronization Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            //Dizionario Configuration - UNUSED - Subgroup 14
            private static readonly Dictionary<int, EgId.EInfoBase> Configuration_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 118, new EgId.EInfo("ICP curve parameters", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 122, new EgId.EInfo("Load profile Config", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 123, new EgId.EInfo("Power max IP", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 124, new EgId.EInfo("Free registers", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 126, new EgId.EInfo("Auto scroll config", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 127, new EgId.EInfo("Manual scroll config", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 129, new EgId.EInfo("Time expose auto scroll changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 130, new EgId.EInfo("Return time to Auto scroll changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 131, new EgId.EInfo("Monthly billing config contract 1 changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 132, new EgId.EInfo("Monthly billing config contract 2 changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 133, new EgId.EInfo("Daily billing config contract 1 changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 134, new EgId.EInfo("Daily billing config contract 2 changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 255, new EgId.EInfo("Configuration Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            //Dizionario DISCONNECT - CODEVE3 - Subgroup 20
            private static readonly Dictionary<int, EgId.EInfoBase> Disconnection_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 1, new EgId.EInfo("Manual button connection", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 2, new EgId.EInfo("Remote disconnection", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 3, new EgId.EInfo("Remote connection", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 4, new EgId.EInfo("Power control disconnection", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 5, new EgId.EInfo("Manual DCP connection", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 6, new EgId.EInfo("ICP no trip current exceeded", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 7, new EgId.EInfo("Disconnect enabled", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 8, new EgId.EInfo("Disconnect disabled", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 9, new EgId.EInfo("Residual power disconnection", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 10, new EgId.EInfo("Reserved", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 11, new EgId.EInfo("Residual power connection", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 12, new EgId.EInfo("Critical demand period disconnection", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 13, new EgId.EInfo("Critical demand period connection", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 14, new EgId.EInfo("ICP control inhibition enabled", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 15, new EgId.EInfo("ICP control inhibition disabled", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 16, new EgId.EInfo("ICP control mode changed", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 255, new EgId.EInfo("Fraud Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            //Dizionario PowerFailing - UNUSED - Subgroup 31
            private static readonly Dictionary<int, EgId.EInfoBase> PowerFailing_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 1, new EgId.EInfoBase("Under limit voltage (average)", EventStartEnd.NonDefinito) },
                { 2, new EgId.EInfoBase("Under limit voltage L1", EventStartEnd.NonDefinito) },
                { 3, new EgId.EInfoBase("Under limit voltage L2", EventStartEnd.NonDefinito) },
                { 4, new EgId.EInfoBase("Under limit voltage L3", EventStartEnd.NonDefinito) },
                { 5, new EgId.EInfoBase("Over limit voltage (average)", EventStartEnd.NonDefinito) },
                { 6, new EgId.EInfoBase("Over limit voltage L1", EventStartEnd.NonDefinito) },
                { 7, new EgId.EInfoBase("Over limit voltage L2", EventStartEnd.NonDefinito) },
                { 8, new EgId.EInfoBase("Over limit voltage L3", EventStartEnd.NonDefinito) },
                { 9, new EgId.EInfoBase("Long power failure", EventStartEnd.NonDefinito) },
                { 10, new EgId.EInfoBase("Long power failure L1", EventStartEnd.NonDefinito) },
                { 11, new EgId.EInfoBase("Long power failure L2", EventStartEnd.NonDefinito) },
                { 12, new EgId.EInfoBase("Long power failure L3", EventStartEnd.NonDefinito) },
                { 255, new EgId.EInfo("Power Failing Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            //Dizionario QUALITY OF SERVICE - CODEVE5 - Subgroup 32
            private static readonly Dictionary<int, EgId.EInfoBase> Quality_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 13, new EgId.EInfo("Under limit voltage", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 14, new EgId.EInfo("Under limit voltage L1", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 15, new EgId.EInfo("Under limit voltage L2", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 16, new EgId.EInfo("Under limit voltage L3", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 17, new EgId.EInfo("Over limit voltage", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 18, new EgId.EInfo("Over limit voltage L1", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 19, new EgId.EInfo("Over limit voltage L2", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 20, new EgId.EInfo("Over limit voltage L3", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 21, new EgId.EInfo("Long power failure", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 22, new EgId.EInfo("Long power failure L1", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 23, new EgId.EInfo("Long power failure L2", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 24, new EgId.EInfo("Long power failure L3", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 255, new EgId.EInfo("Quality of Service Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            //Dizionario FRAUD - CODEVE2 - Subgroup 40
            private static readonly Dictionary<int, EgId.EInfoBase> Fraud_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 1, new EgId.EInfo("Cover open", EventStartEnd.Inizio, EgId.Unknown) },
                { 2, new EgId.EInfo("Cover close", EventStartEnd.Fine, EgId.Unknown) },
                { 5, new EgId.EInfo("Current without voltage", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 6, new EgId.EInfo("Communication Fraud detection", EventStartEnd.NonDefinito, EgId.Unknown) },
                { 255, new EgId.EInfo("Fraud Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            //Dizionario DEMAND - UNUSED - Subgroup 50
            private static readonly Dictionary<int, EgId.EInfoBase> Demand_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 2, new EgId.EInfoBase("Reception order: subscribed power % decrease critical demand period", EventStartEnd.NonDefinito) },
                { 3, new EgId.EInfoBase("Reception order: absolute value critical demand period", EventStartEnd.NonDefinito) },
                { 4, new EgId.EInfoBase("Reception order: residual power no critical demand period", EventStartEnd.NonDefinito) },
                { 13, new EgId.EInfoBase("Residual power changed", EventStartEnd.NonDefinito) },
                { 14, new EgId.EInfoBase("Residual power no critical demand period", EventStartEnd.Inizio) },
                { 15, new EgId.EInfoBase("Residual power no critical demand period", EventStartEnd.Fine) },
                { 16, new EgId.EInfoBase("Subscribed power % decrease critical demand period", EventStartEnd.Inizio) },
                { 17, new EgId.EInfoBase("Subscribed power % decrease critical demand period", EventStartEnd.Fine) },
                { 18, new EgId.EInfoBase("Absolute value critical demand period", EventStartEnd.Inizio) },
                { 19, new EgId.EInfoBase("Absolute value critical demand period", EventStartEnd.Fine) },
                { 21, new EgId.EInfoBase("Power limit changed during active demand period", EventStartEnd.NonDefinito) },
                { 255, new EgId.EInfo("Demand Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            //Dizionario COMMUNICATION - UNUSED - Subgroup 60
            private static readonly Dictionary<int, EgId.EInfoBase> Communication_EventDescription = new Dictionary<int, EgId.EInfoBase>()
            {
                { 1, new EgId.EInfo("Remote port communication", EventStartEnd.Inizio, EgId.Unknown) },
                { 2, new EgId.EInfo("Remote port communication", EventStartEnd.Fine, EgId.Unknown) },
                { 3, new EgId.EInfo("Optical port communication", EventStartEnd.Inizio, EgId.Unknown) },
                { 4, new EgId.EInfo("Optical port communication", EventStartEnd.Fine, EgId.Unknown) },
                { 5, new EgId.EInfo("HAN port communication", EventStartEnd.Inizio, EgId.Unknown) },
                { 6, new EgId.EInfo("HAN port communication", EventStartEnd.Fine, EgId.Unknown) },
                { 255, new EgId.EInfo("Communication Event Log has been cleared", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) }
            };
            ////Dizionario KEYS - UNUSED - Subgroup 80  Non Usato. Scommentare quando servirà
            //private static readonly Dictionary<int, EventHelper.EInfoBase> Key_EventDescription = new Dictionary<int, EventHelper.EInfoBase>()
            //{
            //    { 1, new EventHelper.EInfo("Key reset", EventStartEnd.Inizio, EventHelper.Unknown) },
            //    { 2, new EventHelper.EInfo("Master key updated", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 3, new EventHelper.EInfo("Secure general PLC client GUEK updated", EventStartEnd.Inizio, EventHelper.Unknown) },
            //    { 4, new EventHelper.EInfo("Secure broadcast PLC client GUEK updated", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 5, new EventHelper.EInfo("Secure General cclient GAK updated", EventStartEnd.Inizio, EventHelper.Unknown) },
            //    { 8, new EventHelper.EInfo("Secure General client LLS password updated", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 10, new EventHelper.EInfo("Secure reading optical port client LLS password updated", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 11, new EventHelper.EInfo("Secure management optical port client LLS password updated", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 12, new EventHelper.EInfo("Secure FW update optical port client LLS password updated", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 13, new EventHelper.EInfo("Secure general client security policy activated", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 15, new EventHelper.EInfo("FW update public key updated", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 17, new EventHelper.EInfo("Secure general client LLS password updated", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 255, new EventHelper.EInfo("Key Event Log has been cleared", EventStartEnd.NonDefinito, EventHelper.ResetRegistroEventiMetrologici) }
            //};
            ////Dizionario UPDATING - UNUSED - Subgroup 81 Scommentare quando servirà
            //private static readonly Dictionary<int, EventHelper.EInfoBase> Updating_EventDescription = new Dictionary<int, EventHelper.EInfoBase>()
            //{
            //    { 101, new EventHelper.EInfo("Error updating Master Key", EventStartEnd.Inizio, EventHelper.Unknown) },
            //    { 102, new EventHelper.EInfo("Error updating secure general client GUEK", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 104, new EventHelper.EInfo("Error updating secure general client GAK", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 105, new EventHelper.EInfo("Error updating secure broadcast PLC client GAK", EventStartEnd.Inizio, EventHelper.Unknown) },
            //    { 107, new EventHelper.EInfo("Error updating secure general client LLS password", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 109, new EventHelper.EInfo("Error updating Rreading optical client LLS password", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 110, new EventHelper.EInfo("Error updating mnagement optical client LLS password", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 111, new EventHelper.EInfo("Error updating FW Update optical client LLS password", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 112, new EventHelper.EInfo("Association error in secure general client with invalid LLS password", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 114, new EventHelper.EInfo("Association error in reading optical Port client with LLS password", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 115, new EventHelper.EInfo("Association error in management optical Port client with LLS password", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 116, new EventHelper.EInfo("Association error in FW update optical Port client with LLS password", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 117, new EventHelper.EInfo("Association error in secure general client (Bad Auth Tag)", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 118, new EventHelper.EInfo("Association error in secure general client (Bad Frame Counter)", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 121, new EventHelper.EInfo("Transport message error in secure general client with GUEK (Bad Auth Tag)", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 122, new EventHelper.EInfo("Transport message error in secure general client with GUEK (Bad Frame Counter)", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 123, new EventHelper.EInfo("Transport message error in secure general client with DED (Bad Auth Tag)", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 124, new EventHelper.EInfo("Transport message error in secure general client with DED (Bad Frame Counter)", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 131, new EventHelper.EInfo("Error activating secure general client Security", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 133, new EventHelper.EInfo("Error updating FW update public Key (error unwrapping ephemeral key)", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 134, new EventHelper.EInfo("Error updating FW update public Key (error in authentication tag)", EventStartEnd.Fine, EventHelper.Unknown) },
            //    { 255, new EventHelper.EInfo("Updfating Event Log has been cleared", EventStartEnd.NonDefinito, EventHelper.ResetRegistroEventiMetrologici) }
            //};
            #endregion Dizionari

            static ContarEventDescription()
            {
                Dictionary<DlmsObjectId, Dictionary<int, EgId.EInfoBase>> x = new Dictionary<DlmsObjectId, Dictionary<int, EgId.EInfoBase>>
                {
                    [DlmsObjectId.EventLog1_ACTARIS] = Standard_EventDescription,              //Standard
                    [DlmsObjectId.EventLogSubGroup11_CONTAR] = PowerContract_EventDescription, //Power contract
                    [DlmsObjectId.EventLogSubGroup12_CONTAR] = Firmware_EventDescription,      //Firmware
                    [DlmsObjectId.EventLogSubGroup13_CONTAR] = Synchro_EventDescription,       //Synchronization
                    [DlmsObjectId.EventLogSubGroup14_CONTAR] = Configuration_EventDescription, //Configuration
                    [DlmsObjectId.EventLogSubGroup20_CONTAR] = Disconnection_EventDescription, //Disconnect Control
                    [DlmsObjectId.EventLogSubGroup31_CONTAR] = PowerFailing_EventDescription,  //Power Failures
                    [DlmsObjectId.EventLogSubGroup32_CONTAR] = Quality_EventDescription,       //Quality of Service
                    [DlmsObjectId.EventLogSubGroup40_CONTAR] = Fraud_EventDescription,         //Fraud
                    [DlmsObjectId.EventLogSubGroup50_CONTAR] = Demand_EventDescription,        //Demand Management
                    [DlmsObjectId.EventLogSubGroup60_CONTAR] = Communication_EventDescription //Common
                };

                List<Dictionary<int, EgId.EInfoBase>> tmp = new List<Dictionary<int, EgId.EInfoBase>>(JanzLogSources.Count);
                foreach (Dlms_LogSourceInfo item in JanzLogSources)
                    tmp.Add(x[item.LogObjId]);
                EventDescriptionForCodeve = tmp.ToArray();
            }

            public static EgId.EInfoBase GetFor(int log_src, int iEventId)
            {
                EgId.EInfoBase ei;

                if (!EventDescriptionForCodeve[log_src].TryGetValue(iEventId, out ei))
                {
                    ei = new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
                }
                return ei;
            }

        }

        #endregion

        #region Push

        private bool StorePush(IStrategyResult sr, byte[] buffer)
        {
            CFelettrico compactFrame;
            switch (buffer[0])
            {
                case 118:
                    if (buffer.Length == 262)
                        compactFrame = new CF118v1();   //262
                    else
                        compactFrame = new CF118v2();   //194 oppure 179 secondo CONTAR
                    break;
                case 119:
                    compactFrame = new CF119();
                    break;
                default:
                    LoggerManager.Warn("ID {0} - Invalid CF{1} detected", sr.IDTLT, buffer[0]);
                    return false;
            }
            if (!compactFrame.Extract(buffer))
            {
                LoggerManager.Warn("Id {0} - Error decoding CompactFrame", sr.IDTLT);
                return false;
            }
            LoggerManager.Info("ID {0} - Extracting {1}", sr.IDTLT, compactFrame.GetType());
            if (sr.InternalInfo == null)
                sr.InternalInfo = new ExtraInfo();

            //Orologio
            sr.InternalInfo.clockValue = new ClockValue() { Gmt = 0, IsLegal = false, When = compactFrame.timestamp };
            sr.MeterInfo.ClockDisplacement = (BaseTime.ConvertRemoteToUTC(compactFrame.timestamp) - DateTime.UtcNow).TotalSeconds;
            //Informazioni valvola
            if (sr.CurrentDeviceConfiguration.ValveStatus == null)
                sr.CurrentDeviceConfiguration.ValveStatus = new ValveStatusGroup();
            sr.CurrentDeviceConfiguration.ValveStatus.valveStatus = compactFrame.disconnect_status;
            if (compactFrame.disconnect_status.HasValue)
                sr.CurrentDeviceConfiguration.ValveStatus.controlState = compactFrame.disconnect_status.Value == ValveStatus.CONNECTED ? ControlState.Connected : ControlState.Disconnected;

            //Non ho usato classi derivate perché dentro il metodo GotCF119 devo invocare un metodo di MeasureStorageDataManager per raccogliere le CTV.
            //Se in futoro servisse andrà inserito un parametro nel metodo di StoreMeasure per indicare se va nella CTV
            bool someDataCollected = false;
            if (compactFrame is CF118v1)
                someDataCollected |= GotCF118v1(sr, compactFrame as CF118v1);
            else if (compactFrame is CF118v2)
                someDataCollected |= GotCF118v2(sr, compactFrame as CF118v2);
            else if (compactFrame is CF119)
                someDataCollected |= GotCF119(sr, compactFrame as CF119);
            return someDataCollected;
        }

        bool GotCF119(IStrategyResult sr, CF119 compactFrame)
        {
            bool someDataCollected = false;
            OutType[] outype = new OutType[] { OutType.EP, OutType.EPexp, OutType.EQInd, OutType.EQCap, OutType.EQexpInd, OutType.EQexpCap };
            //Letture da inserire in CTV
            try
            {
                CollectForSingleSamples(true);
                for (int i = 0; i < 4; i++)
                {
                    if (compactFrame.sample_timestamp[i].HasValue)
                        for (int j = 0; j < 6; j++)
                            if (compactFrame.measure[i, j].HasValue)
                                someDataCollected |= StoreMeasure(compactFrame.sample_timestamp[i].Value, outype[j], compactFrame.measure[i, j].Value, CheckValidita(compactFrame.status[i]), 0, sr.CommunicationStartTime);
                }
            }
            finally
            {
                CollectForSingleSamples(false);
            }

            if (compactFrame.counter != null)
            {
                if (sr.InternalInfo == null)
                    sr.InternalInfo = new ExtraInfo();
                //sr.InternalInfo.MissingImageBlocks = (compactFrame as CF119).counter.Select(t => (int)(t??0)).ToArray();
                sr.InternalInfo.EventCounters = new uint?[11];
                sr.InternalInfo.EventCounters[0] = compactFrame.counter[0]; //standard             -> contar group 10 Standard Event Log
                sr.InternalInfo.EventCounters[1] = compactFrame.counter[3]; //metrological         -> contar group 11 Power Contract Events Log
                sr.InternalInfo.EventCounters[2] = compactFrame.counter[4]; //metrological_alarm   -> contar group 12 Firmware Events Log
                sr.InternalInfo.EventCounters[3] = compactFrame.counter[8]; //communication        -> contar group 13 Synchronization Events Log
                sr.InternalInfo.EventCounters[4] = compactFrame.counter[10];//commparameter        -> contar group 14 Configuration Events Log
                sr.InternalInfo.EventCounters[5] = compactFrame.counter[2]; //extra                -> contar group 20 Disconnect Control Log
                sr.InternalInfo.EventCounters[6] = compactFrame.counter[5]; //Source6              -> contar group 31 Power Quality Event Log
                sr.InternalInfo.EventCounters[7] = compactFrame.counter[9]; //Source7              -> contar group 32 Finished Quality Event Log
                sr.InternalInfo.EventCounters[8] = compactFrame.counter[1]; //Source8              -> contar group 40 Fraud Detection Log
                sr.InternalInfo.EventCounters[9] = compactFrame.counter[6]; //Source9              -> contar group 50 Demand management Log
                sr.InternalInfo.EventCounters[10] = 0; //compactFrame.counter[7]; //Source10       -> contar group 60 Common Events Log
                //sr.InternalInfo.MissingImageBlocks[11] = compactFrame.counter[12].Value; //      -> contar group 80 Correct Security Operations Events Log
                //sr.InternalInfo.MissingImageBlocks[12] = compactFrame.counter[13].Value; //      -> contar group 81 Failed Security Operations Events Log
            }
            return someDataCollected;
        }
        bool GotCF118v1(IStrategyResult sr, CF118v1 compactFrame)
        {
            //DiagnosticInformation: Error + Alarm
            /*
            if (compactFrame.diagnostic_alarm != null)
                sr.DiagnosticInformation.AddRange(Common.StringBitHelper.BitmappedFlagsToList<MeterDiag>(compactFrame.diagnostic_alarm.Value, alarm_flags));
            if (compactFrame.diagnostic_error != null)
                sr.DiagnosticInformation.AddRange(Common.StringBitHelper.BitmappedFlagsToList<MeterDiag>(compactFrame.diagnostic_error.Value, error_flags));
            */

            bool someDataCollected = false;
            OutType[] outype = new OutType[] { OutType.Tot_EP, OutType.Tot_EPexp, OutType.Tot_EQInd, OutType.Tot_EQCap, OutType.Tot_EQexpInd, OutType.Tot_EQexpCap };
            //Letture istantanee e giornaliere
            for (int i = 0; i < 6; i++)
                for (int j = 0; j < 4; j++)
                    if (compactFrame.measure[i, j].HasValue)
                        someDataCollected |= StoreMeasure(compactFrame.timestamp, outype[i], compactFrame.measure[i, j].Value, ValidityCheck.Ok, j, sr.CommunicationStartTime);
            for (int i = 6; i < 12; i++)
                for (int j = 0; j < 4; j++)
                    if (compactFrame.measure[i, j].HasValue)
                        someDataCollected |= StoreMeasure(compactFrame.timestamp.Date, outype[i - 6], compactFrame.measure[i, j].Value, ValidityCheck.Ok, j, sr.CommunicationStartTime);

            //EVENTI: Ultimo evento standard, evento Fraud, evento disconnect control, ultimo DataBilling - Memorizzati come millennium time
            if (sr.InternalInfo == null)
                sr.InternalInfo = new ExtraInfo();
            sr.InternalInfo.EventCounters = null;
            //new uint?[]
            //{
            //    GetMT((compactFrame as CF118).last_event),       //CODEVE1
            //    GetMT((compactFrame as CF118).last_fraud),       //CODEVE2
            //    GetMT((compactFrame as CF118).last_disconnect),  //CODEVE3
            //    null,
            //    null,
            //    null,
            //    null,
            //    null,
            //    null,
            //    null,
            //    null,
            //    null,
            //    null, //GetMT((compactFrame as CF118).last_billing),     //Per ora trascuro il last billing ma potrei usarlo per innescre una richiesta (APM)
            //    null
            //};
            return someDataCollected;
        }
        bool GotCF118v2(IStrategyResult sr, CF118v2 compactFrame)
        {
            bool someDataCollected = false;
            OutType[] outype = new OutType[] { OutType.Tot_EP, OutType.Tot_EPexp, OutType.Tot_EQInd, OutType.Tot_EQCap, OutType.Tot_EQexpInd, OutType.Tot_EQexpCap };
            //Letture istantanee
            for (int i = 0; i < 6; i++)
                for (int j = 0; j < 5; j++)
                    if (compactFrame.measure[i, j].HasValue)
                        someDataCollected |= StoreMeasure(compactFrame.timestamp, outype[i], compactFrame.measure[i, j].Value, ValidityCheck.Ok, j, sr.CommunicationStartTime);
            //Letture  giornaliere
            if (compactFrame.daily_timestamp.HasValue)
                for (int i = 0; i < 6; i++)
                    if (compactFrame.measure[i, 5].HasValue)
                        someDataCollected |= StoreMeasure(compactFrame.daily_timestamp.Value.Date, outype[i], compactFrame.measure[i, 5].Value, ValidityCheck.Ok, 0, sr.CommunicationStartTime);

            if (sr.InternalInfo == null)
                sr.InternalInfo = new ExtraInfo();
            sr.InternalInfo.EventCounters = null;
            //Valvola?
            //Snapshot?
            //DiagnosticInformation: Error + Alarm
            /*
            if (compactFrame.diagnostic_alarm != null)
                sr.DiagnosticInformation.AddRange(Common.StringBitHelper.BitmappedFlagsToList<MeterDiag>(compactFrame.diagnostic_alarm.Value, alarm_flags));
            if (compactFrame.diagnostic_error != null)
                sr.DiagnosticInformation.AddRange(Common.StringBitHelper.BitmappedFlagsToList<MeterDiag>(compactFrame.diagnostic_error.Value, error_flags));
            */
            return someDataCollected;
        }

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            if (obisId == DlmsObjectId.LoadProfileRecordingPeriod1)
                return CheckValidita(status[0]);
            return base.CheckRecordValidity(obisId, status);
        }

        private ValidityCheck CheckValidita(byte? status)
        {
            ////BIT 7 = Invalid Value
            ////BIT 6 = Clock Adj
            ////BIT 5 = Overflow
            ////BIT 4 = Clock Sincr
            ////BIT 3 = Parameters change
            ////BIT 2 = Load profile reset
            ////BIT 1 = Power down
            ////BIT 0 = Power up
            if (status == null)
                return ValidityCheck.Null;

            // Per ora l'unico che invalida la misura è il bit 7, da valutare gli altri
            if ((status & 0x80) != 0)
                return ValidityCheck.Null;

            return ValidityCheck.Ok;
        }

        abstract class CFelettrico : AbstractCompactFrame
        {
            public DateTime timestamp;
            public ValveStatus? disconnect_status;
            public uint?[,] measure;
        }

        class CF118v1 : CFelettrico
        {
            public uint? diagnostic_error;
            public uint? diagnostic_alarm;
            public DateTime? last_billing;
            public DateTime? last_event;
            public DateTime? last_fraud;
            public DateTime? last_disconnect;

            public override bool Extract(byte[] CompactFrame)
            {
                Init(CompactFrame, 118, 262);
                timestamp = Extract_DATETIMESTRING();
                measure = new uint?[12, 4];
                for (int i = 0; i < 12; i++)
                    for (int j = 0; j < 4; j++)
                        measure[i, j] = Extract_DOUBLELU();
                diagnostic_error = Extract_DOUBLELU();
                diagnostic_alarm = Extract_DOUBLELU();
                last_billing = Extract_DATETIMESTRING();
                last_event = Extract_DATETIMESTRING();
                last_fraud = Extract_DATETIMESTRING();
                last_disconnect = Extract_DATETIMESTRING();
                bool? tmp = Extract_BOOL();
                if (tmp.HasValue)
                    disconnect_status = tmp.Value ? ValveStatus.CONNECTED : ValveStatus.DISCONNECTED;
                return true;
            }
        }
        class CF118v2 : CFelettrico
        {
            public uint? diagnostic_error;
            public uint? diagnostic_alarm;

            public DateTime? daily_timestamp;

            public override bool Extract(byte[] CompactFrame)
            {
                Init(CompactFrame, 118, null);  //194
                timestamp = Extract_DATETIMEASOCTETSTRING().Value;
                measure = new uint?[6, 6];
                for (int i = 0; i < 6; i++)
                    for (int j = 0; j < 5; j++)
                        measure[i, j] = Extract_DOUBLELU();
                int x = Extract_UNSIGNED() ?? 0;
                if (x == 1)
                {
                    daily_timestamp = Extract_DATETIMEASOCTETSTRING();
                    for (int i = 0; i < 6; i++)
                        measure[i, 5] = Extract_DOUBLELU();
                }
                diagnostic_error = Extract_DOUBLELU();
                diagnostic_alarm = Extract_DOUBLELU();

                //last_billing = Extract_DATETIMESTRING();
                //bool? tmp = Extract_BOOL();
                //if (tmp.HasValue)
                //    disconnect_status = tmp.Value ? ValveStatus.CONNECTED : ValveStatus.DISCONNECTED;
                return true;
            }
        }
        class CF119 : CFelettrico
        {
            public DateTime?[] sample_timestamp;
            public uint?[] counter;
            public byte?[] status;
            const int LOG_COUNTERS = 14;

            public override bool Extract(byte[] CompactFrame)
            {
                //Lunghezza CF119 dipende da quanti record ci sono (al massimo 4) = 1 + 13 + 1 + 1 + (12 + 1 + 6 * 4) * Record_Size + 15
                Init(CompactFrame, 119, CompactFrame.Length);
                timestamp = Extract_DATETIMEASOCTETSTRING().Value;
                bool? disconnect = Extract_BOOL();
                disconnect_status = (disconnect.HasValue) ? ((disconnect.Value) ? ValveStatus.CONNECTED : ValveStatus.DISCONNECTED) : (ValveStatus?)null;

                //Misure (possibile da 0 a 4)
                byte? Record_Size = Extract_UNSIGNED();
                if ((Record_Size == null) || (Record_Size > 4))
                    return false;
                int Size = (int)Record_Size;
                sample_timestamp = new DateTime?[Size];
                measure = new uint?[Size, 6];
                status = new byte?[Size];
                for (int i = 0; i < Size; i++)
                {
                    sample_timestamp[i] = Extract_DATETIMEASOCTETSTRING();
                    status[i] = Extract_UNSIGNED();
                    for (int j = 0; j < 6; j++)
                    {
                        measure[i, j] = Extract_DOUBLELU();
                    }
                }
                //Log Counter (indipendentemente da quanti ce ne sono noi ne prendiamo solo LOG_COUNTERS)
                byte? LogSize = Extract_UNSIGNED();
                if ((LogSize == null) || (LogSize > LOG_COUNTERS))
                    return false;
                counter = new uint?[(int)LogSize];
                for (int i = 0; i < LogSize; i++)
                {
                    counter[i] = Extract_UNSIGNED();
                }
                return true;
            }
        }

        #endregion

        #region Estrazione Custom del Load Profile su SingleSamples

        protected override void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnit item)
        {
            LoggerManager.Debug("ID {0} - Specific PostProcessUnit for CONTAR Load Profile", sIDTLT);
            if (item.Request.ObjectId == JanzQuarter_ProfileElement.Obis)
            {
                try
                {
                    CollectForSingleSamples(true);
                    DBStandardExtraction(sIDTLT, JanzQuarter_ProfileElement, item);
                }
                finally
                {
                    CollectForSingleSamples(false);
                }
            }
            else
                throw new Exception("Ma che roba è????");
        }

        protected override List<MeasureDescriptor> ReadingsMissingValues(DlmsProfileElement element, List<DlmsDataParameter> lp, List<MeasureDescriptor> readings)
        {
            //nel caso generale questo metodo genera misure (nulle) per le misure che il meter dovrebbe avere e invece non ha
            //Serve per evitare che successive richieste vengano fatte per cercare di leggere misure che invece non sono disponibili
            //Nel caso specifico del Janz (in cui usiamo i valori di LKVT) non serve a niente: basta l'ultima misura valida (i 'buchi' non sono previsti)
            return new List<MeasureDescriptor>(0);
        }

        #endregion

        protected override void updateOutputState(bool outputState, IStrategyResult sr)
        {
            //Attenzione: Questa estrazione segue le indicazioni riportate nella versione 11+ del blue book in cui True significa Utenza CONNESSA. 
            //Per questo chiamo il metodo base che usa la logica del Blue Book 10 (con logica inversa per il gas) passandogli il booleano invertito.
            base.updateOutputState(!outputState, sr);
        }

    }
}
