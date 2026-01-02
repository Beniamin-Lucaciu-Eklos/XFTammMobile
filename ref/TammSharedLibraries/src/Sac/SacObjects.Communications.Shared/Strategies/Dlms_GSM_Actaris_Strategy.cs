using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_GSM_Actaris_Strategy : Dlms_GME_Strategy
    {
        public List<MaximumDemand> LoggedMeasure { get; set; }

        public Dlms_GSM_Actaris_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new Dlms_Actaris_DataManager((TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DTI);
            // altrimenti va in timeout la richiesta di associazione con password AssociationWithSecurityLevelLow che impiega anche 40 secondi

            if (_Protocol != null)
            {
                _Protocol.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Null);
                _Protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(40);
                _Protocol.InactivityTimeouts.WaitingBody = TimeSpan.FromSeconds(40);
            }
            blockRequestHelper = new DlmsAktarisBlockRequestHelper(anagrafica, (Dlms_DataManager)BaseDataMan, LOAD_TODAY_UNCOMPLETE_TRACES);

            LoggedMeasure = new List<MaximumDemand>();
        }

        //TMBL [SHARED_SAC] Public for Tamm Mobile
        public bool IsMaximumDemandProgrammed()
        {
            //Controllo molto semplice: mi aspetto di avere almeno 2 grandezze loggate nei MaximumDemand
            return (LoggedMeasure.Where(t => t.IsProgrammed).Count() > 1);
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.PowerMeter);
            try
            {
                if (!PrepareStartingInfo(communicationMode, sr))
                {
                    return sr;
                }

                //Se è un test di chiamata e il set del clock è disabilitato  o la password è vuota esco
                if (ImmediateExit(anagrafica.Registry.NCLK, anagrafica.PSW0))
                {
                    //Esco
                    SetCommunicationResultForCallWithParameters(sr);
                }
                else
                {
                    //Qui devo rilasciare la associazione senza password
                    _Protocol.RequestRelease();

                    executeResult = (_Protocol as DlmsHdlcActarisProtocol).AssociationWithSecurityLevelLow();

                    if (executeResult != MeterCommunicationResult.OK_OK)
                    {
                        sr.CommunicationResult = executeResult;
                        return sr;
                    }

                    bool someDataCollected = false;

                    if (AskScaler())
                    {
                        #region Adjust Clock and TMZ ==================================================================================

                        sr.Bookmark = BookMarks.Clock;
                        GestoreClock.AdjustClock(sr, Policy, false);

                        #endregion


                        if (ExecuteNormalStrategy) //Per evitare di leggere misure nel caso di direttiva anonima
                        {
                            #region Meter information and configuration ===================================================================

                            AskForPeriodicData(sr, ref someDataCollected);

                            #endregion

                            #region DBases ================================================================================================

                            someDataCollected |= AskDbases(sr);

                            // gestione separata perchè l'EndOfBilling più recente è sull'oggetto 0.1.98.1.0.101 ed ha un xml molto strutturato
                            MaximunDemandHandle();

                            someDataCollected |= AskDbaseBilling(sr);

                            someDataCollected |= AskCurrentValues(sr);

                            #endregion


                            #region Events ================================================================================================

                            AskEventLogs(sr);

                            #endregion

                            #region Comandi

                            someDataCollected |= SendCommands(sr, new ACTARIS_DLMSCommandsFromMDM(this));

                            #endregion
                        }
                        else
                        {
                            SetCommunicationResultForCallWithParameters(sr);
                        }
                    }
                    else
                    {
                        sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
                    }
                    if ((!someDataCollected) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
                    {
                        LoggerManager.Info("ID {0} - No new data acquired", anagrafica.IDTLT);
                        sr.CommunicationResult = MeterCommunicationResult.OK_OK;
                    }
                }
            }
            catch (System.IO.IOException ex)
            {
                LoggerManager.Error("ID {0} - IO-Exception {1}", anagrafica.IDTLT, ex.Message);
                sr.CommunicationResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info("ID {0} - Terminating strategy: {1}", anagrafica.IDTLT, ex.Message);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && executeResult == MeterCommunicationResult.OK_OK)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error("ID {0} - Strategy terminated for {1}", anagrafica.IDTLT, executeResult);
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        private bool AskScaler()
        {
            try
            {
                sbyte ScalerLoadProfile = AskScaler(DlmsObjectId.LoadProfileInformation_ACTARIS, DlmsAttributeId.Attr2, out bool IsDemand);

                (BaseDataMan as Dlms_Actaris_DataManager).SetScaler(ScalerLoadProfile);
                (BaseDataMan as Dlms_Actaris_DataManager).IsDemand = IsDemand;

                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Error reading scaler from the device: {ex.Message}");
                return false;
            }
        }

        private sbyte AskScaler(DlmsObjectId obis, DlmsAttributeId Attr, out bool IsDemand)
        {
            object obj;
            string[] OBISAspected = new string[] { "0101011B00FF", "0101051B00FF", "0101081B00FF", "0101021B00FF", "0101061B00FF", "0101071B00FF", "0101031B00FF", "0101041B00FF" };
            string[] OBISAspectedForDemands = new string[] { "0101011D00FF", "0101051D00FF", "0101081D00FF", "0101021D00FF", "0101061D00FF", "0101071D00FF", "0101031D00FF", "0101041D00FF" };

            AskValue(obis, Attr, out obj);

            object[] oVector = (object[])obj;

            if (oVector.Length == 1)
            {
                object[] oVector1 = (object[])oVector[0];

                byte[] ObisGet = (byte[])oVector1[0];

                string OBISFromMeter = StringByteHelper.ByteArrayToString(ObisGet);

                if (OBISAspected.Contains(OBISFromMeter))
                    IsDemand = false;
                else if (OBISAspectedForDemands.Contains(OBISFromMeter))
                {
                    IsDemand = true;
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - QuarterHour load profile contains demand values (Wh)");
                }
                else
                {
                    LoggerManager.Error($"Object {OBISFromMeter} get from LoadProfileInformation is not aspected");
                    throw new Exception();
                }

                object[] oScalerUnit = (object[])oVector1[1];
                sbyte scaler = (sbyte)oScalerUnit[0];
                LoggerManager.Debug($"Load Profile scaler = {scaler} get from LoadProfileInformation, object {OBISFromMeter} ");
                return scaler;
            }
            else
            {
                LoggerManager.Error("Received a LoadProfileInformation not valid");
                throw new Exception();
            }

        }

        protected override bool Syncronize(TimeSpan offset)
        {
            ClockValue TimeToSet = GetTimeForSync(offset);

            if ((TimeToSet.When.Date == CalendarHelper.GetEndOfDaylightSaving(TimeToSet.When.Year).Date) || (TimeToSet.When.Date == CalendarHelper.GetStartOfDaylightSaving(TimeToSet.When.Year).Date))
            {
                LoggerManager.Info("ID {0} - Set clock is not permitted today for change DST", anagrafica.IDTLT);
                return false;
            }
            return (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, TimeToSet) == DlmsResult.Success);
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                LoadValue(sr, DlmsObjectId.VF_ACTARIS, DlmsAttributeId.Attr2);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - method not executed for '{executeResult}' error");
            }
        }

        //Simile alla virtual solo che non effettua l'accesso selettivo ma li chiede tutti (500)
        protected override int AskEventsByTime(DlmsObjectId logProfileId, DateTime dtSelectiveAccessStart, DateTime dtSelectiveAccessEnd, out XmlDocument docResponse)
        {
            //Non sempre il dispositivo Actaris supporta l'accesso selettivo: dipende dalle VF
            //Al momento la maggior parte non la supporta quindi evitiamo di usarla su tutti (per semplicità)
            docResponse = AskXmlResponse(logProfileId, DlmsAttributeId.Attr2);
            return Dlms_DataManager.CheckXmlArrayDataRequest(docResponse);
        }

        public override void OffLineExecute(IStrategyResult sr) //Inserita per non dover chiamare le funzioni di Post Process del Datamanger
        {
            base.OffLineExecute(sr);
            // Solo ora che abbiamo estratto gli eventi posso aggiornare i codeve
            codeves.UpdateAnagrafica(sr.Events);
        }

        public override void End()
        {
            LoggerManager.Info("ID {0} - End session", anagrafica.IDTLT); //In realtà la sessione non finisce qui, finisce solo la strategia
            this._Protocol.EndSession(true);
        }

        protected override bool CheckTMZ(ClockValue cvDeviceTime)
        {
            if (cvDeviceTime.Gmt == Dlms_DataManager.NOT_SPECIFIED_GMT_DEVIATION)
            {
                LoggerManager.Debug("ID {0} - Device clock deviation undefined: assuming the anagrafica value", anagrafica.IDTLT);
                cvDeviceTime.Gmt = ThisDataManager.BaseTime.TMZ;
            }
            else
            {
                if (cvDeviceTime.Gmt != ThisDataManager.BaseTime.TMZ)
                {
                    LoggerManager.Info("ID {0} - Incorrect device timezone found: {1}. Setting the anagrafica value {2} is not possible for ACTARIS meters", anagrafica.IDTLT, cvDeviceTime.Gmt, ThisDataManager.BaseTime.TMZ);
                    cvDeviceTime.Gmt = ThisDataManager.BaseTime.TMZ;
                    // dal manuale LogicalDevices_SL7000_7.26_7.26_2016_02_08_120537.pdf pp 713: "Attribute 3: time_zone Not used. DAtatype NULL"
                    //SetTMZ(cvDeviceTime);
                }
            }
            return true;
        }

        #region Load Profile

        //protected override DaysIntervalsCollection ForceReadDTI(DaysIntervalsCollection diMissingDays, DateTime EndCollection)
        //{
        //    if (diMissingDays.CountDays != 0)
        //    {
        //        //Se tra i missing c'è la DTI allora non faccio niente
        //        if (diMissingDays.Contains(anagrafica.DTI.Date))  // Attenzione, l'ora della DTI é sempre 00:00
        //        {
        //        }
        //        else
        //        {
        //            // Se MissingDays non è vuoto e il più vecchio mancante è il giorno dopo la DTI chiedo anche la DTI    
        //            if (diMissingDays.Oldest == anagrafica.DTI.AddDays(1))
        //                diMissingDays.InsertSingleDay(anagrafica.DTI.Date);
        //        }
        //    }
        //    else
        //    {
        //        //Se MissingDays è vuoto controllo la EndDate e se è il giorno della DTI chiedo comunque la DTI
        //        if (EndCollection == anagrafica.DTI)
        //            diMissingDays.InsertSingleDay(anagrafica.DTI.Date);
        //    }
        //    return diMissingDays;

        //}

        #endregion



        private List<MeterReading> ExtractValues(XmlDocument xmlDocResponse, bool isCurrent, DateTime dt)
        {
            List<MeterReading> list = new List<MeterReading>();
            MeterReading mr;

            // tutte le misure nel dispositivo sono in W o var, come per lo StrategyResult
            List<string[]> lDati = new List<string[]>
            {
                new string[] { ((isCurrent) ? OutType.Tot_EP : OutType.Tot_EP_pf).ToString(), "0101010800FF", "DoubleLongUnsigned" },
                new string[] { ((isCurrent) ? OutType.Tot_EPexp: OutType.Tot_EPexp_pf).ToString(), "0101020800FF", "DoubleLongUnsigned" },
                new string[] { ((isCurrent) ? OutType.Tot_EQInd : OutType.Tot_EQInd_pf).ToString(), "0101050800FF", "DoubleLongUnsigned" },
                new string[] { ((isCurrent) ? OutType.Tot_EQexpCap : OutType.Tot_EQexpCap_pf).ToString(), "0101080800FF", "DoubleLongUnsigned" },
                new string[] { ((isCurrent) ? OutType.Tot_EQexpInd : OutType.Tot_EQexpInd_pf).ToString(), "0101070800FF", "DoubleLongUnsigned" },
                new string[] { ((isCurrent) ? OutType.Tot_EQCap: OutType.Tot_EQCap_pf).ToString(), "0101060800FF", "DoubleLongUnsigned" },
            };

            foreach (string[] dato in lDati)
            {
                double scaler;
                string value = getValueByInstanceID(ref xmlDocResponse, dato[1], dato[2], out scaler);
                mr = new MeterReading();
                mr.Timestamp = dt;
                mr.PhysicalQuantity = (OutType)Enum.Parse(typeof(OutType), dato[0]);
                if (value != null)
                {
                    mr.Value = (double)(Dlms_DataManager.CosemHexStringToUint(value)) * scaler;
                    mr.Check = ValidityCheck.Ok;
                }
                else
                {
                    mr.Value = 0;
                    mr.Check = ValidityCheck.Null;
                }
                list.Add(mr);
            }
            return list;
        }


        #region Max

        public class MaximumDemand
        {
            /// <summary>
            /// E' l'OBIS della misura loggata in questo MaximumDemand, se null non è programmato 
            /// </summary>
            private DlmsObjectId? OBISMeasure;

            public MaximumDemand(DlmsObjectId Max, DlmsObjectId? Measure)
            {
                MaxDemand = Max;
                OBISMeasure = Measure;
            }

            public override string ToString()
            {
                return $"{MaxDemand}->{OBISMeasure}";
            }

            public DlmsObjectId MaxDemand { get; }
            public string MaxDemandHex { get { return DlmsObject.LogicalNameHexadecimal(MaxDemand); } }
            public OutType? OutType_PF { get { return GetOutType_PF(); } }
            public OutType? OutType_Curr { get { return GetOutType_Curr(); } }
            public bool IsProgrammed { get { return OBISMeasure != null; } }

            private OutType? GetOutType_PF()
            {
                return GetOutType(true);
            }
            private OutType? GetOutType_Curr()
            {
                return GetOutType(false);
            }

            private OutType? GetOutType(bool isPF)
            {
                if (OBISMeasure == null)
                    return null;

                switch (OBISMeasure)
                {
                    case DlmsObjectId.ElectricalMaxEPF1:
                    case DlmsObjectId.ElectricalMaxEPF2:
                    case DlmsObjectId.ElectricalMaxEPF3:
                        return isPF ? OutType.PiccoPotAtt_pf : OutType.PiccoPotAtt;
                    case DlmsObjectId.ElectricalMaxEPExpF1:
                    case DlmsObjectId.ElectricalMaxEPExpF2:
                    case DlmsObjectId.ElectricalMaxEPExpF3:
                        return isPF ? OutType.PiccoPotAttExp_pf : OutType.PiccoPotAttExp;
                    default:
                        return null;
                }
            }
        }



        /// <summary>
        /// Ricava la corrispondenza tra MaximumDemand e misure loggate leggendola direttamente dal meter
        /// I MaximimDemand in realtà sono 24 ma limitiamo la ricerca ai primi 6
        /// </summary>
        public void MaximunDemandHandle()
        {
            Insert(DlmsObjectId.MaximumDemand1);
            Insert(DlmsObjectId.MaximumDemand2);
            Insert(DlmsObjectId.MaximumDemand3);
            Insert(DlmsObjectId.MaximumDemand4);
            Insert(DlmsObjectId.MaximumDemand5);
            Insert(DlmsObjectId.MaximumDemand6);

            if (!IsMaximumDemandProgrammed())
                LoggerManager.Info("ID {0} - Maximum Demand not programmed", anagrafica.IDTLT);
        }

        /// <summary>
        /// Lettura dell'attributo 3 dei primi 6 MaximumDemand per ricavare la corrispondenza con le misure loggate
        /// </summary>
        /// <param name="Max"></param>
        private void Insert(DlmsObjectId Max)
        {
            MaximumDemand MD = ReadLoggedMeasure(Max);
            if (MD != null)
                LoggedMeasure.Add(MD);
        }


        public MaximumDemand ReadLoggedMeasure(DlmsObjectId MaximumDemand)
        {
            //Deve sempre restituire un MaximumDemand
            AskValue(MaximumDemand, DlmsAttributeId.Attr3, out object obj);
            DlmsObjectId? Measure = Extract(obj);
            MaximumDemand result = new MaximumDemand(MaximumDemand, Measure);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - {MaximumDemand} ->  {Measure}");
            return result;
        }

        public DlmsObjectId? Extract(object obj)
        {
            DlmsObjectId[] OBISAspected = new DlmsObjectId[] { DlmsObjectId.ElectricalMaxEPF1, DlmsObjectId.ElectricalMaxEPF2, DlmsObjectId.ElectricalMaxEPF3, DlmsObjectId.ElectricalMaxEPExpF1, DlmsObjectId.ElectricalMaxEPExpF2, DlmsObjectId.ElectricalMaxEPExpF3 };

            object[] oVector = (object[])obj;

            if (oVector.Length == 3)
            {
                object[] oVector1 = (object[])oVector[0];

                byte[] ObisGet = (byte[])oVector1[1];

                string OBISFromMeter = StringByteHelper.ByteArrayToString(ObisGet);

                DlmsObjectId result = OBISAspected.FirstOrDefault(t => DlmsObject.LogicalNameHexadecimal(t) == OBISFromMeter);

                if (result != DlmsObjectId.DUMMY)
                    return result;
                else
                {
                    LoggerManager.Error($"Received OBIS {OBISFromMeter} was not aspected");
                    return null;
                }
            }
            else if (oVector.Length == 0)
            {
                LoggerManager.Debug($"Maximum Demand not programmed");
                return null;
            }
            else
            {
                LoggerManager.Error("Received a MaximumDemand not valid");
                return null;
            }


        }


        public MeterReading ExtractMaxValue(XmlDocument xmlDocResponse, MaximumDemand Max, DateTime dt, bool isPF)
        {
            //Il controllo se è programmato è inutile perchè fatto prima della chiamata
            MeterReading mr = new MeterReading();

            //DateTime maxPeakDate = DateTime.MinValue;
            double maxPeakValue = -1;

            string xpath;

            if (isPF)
                xpath = "//OctetString[@Value='" + Max.MaxDemandHex + "']/following-sibling::Array[1]/Structure";
            else
                xpath = "//Array[1]/Structure";

            XmlNodeList structures = xmlDocResponse.SelectNodes(xpath);
            //xpath = "//Structure//Integer";

            if (structures != null && structures.Count > 0)
            {
                foreach (XmlNode structure in structures)
                {
                    double scaler = Math.Pow(10, Dlms_DataManager.CosemHexStringToUint(structure["Structure"].ChildNodes[0].Attributes["Value"].Value));
                    double peakValue = Dlms_DataManager.CosemHexStringToUint(structure["LongUnsigned"].Attributes["Value"].Value) * scaler;
                    if (peakValue > maxPeakValue)
                    {
                        maxPeakValue = peakValue;
                        //maxPeakDate = Dlms_DataManager.CosemOctetStringToDateTime(structure["OctetString"].Attributes["Value"].Value);
                    }
                }
            }

            mr.PhysicalQuantity = isPF ? Max.OutType_PF.Value : Max.OutType_Curr.Value;
            mr.Timestamp = dt;
            if (maxPeakValue != -1)
            {
                mr.Value = maxPeakValue;
                mr.Check = ValidityCheck.Ok;
            }
            else
            {
                mr.Value = 0;
                mr.Check = ValidityCheck.Null;
            }

            return mr;
        }

        /// <summary>
        /// Estrae il massimo tra i MaximumDemand dall'xml letto, può restituire null
        /// </summary>
        /// <param name="xmlDocResponse"></param>
        /// <param name="Maxs"></param>
        /// <param name="dt"></param>
        /// <returns></returns>
        public MeterReading ExtractMaxValuePF(XmlDocument xmlDocResponse, List<MaximumDemand> Maxs, DateTime dt)
        {
            List<MeterReading> result = new List<MeterReading>();
            foreach (MaximumDemand MD in Maxs)
            {
                MeterReading mr = ExtractMaxValue(xmlDocResponse, MD, dt, true);
                if (mr != null)
                    result.Add(mr);
            }
            return result.OrderByDescending(t => t.Value).FirstOrDefault();
        }


        /// <summary>
        /// Lettura valori massimi correnti. può restituire null
        /// </summary>
        /// <param name="Maxs"></param>
        /// <returns></returns>
        private MeterReading ReadMaxValueCurr(IEnumerable<MaximumDemand> Maxs)
        {
            MeterReading result = null;
            DateTime dt = DateTime.Now;
            foreach (MaximumDemand MD in Maxs)
            {
                XmlDocument xmlDocResponse = AskXmlResponse(MD.MaxDemand, DlmsAttributeId.Attr2);
                if (xmlDocResponse == null)
                {
                    return null; //Siccome il MaxDemand è sicuramente corretto può essere solo un problema di connessione, meglio non registrare nulla
                }
                MeterReading tmp = ExtractMaxValue(xmlDocResponse, MD, dt, false);
                if (result == null || tmp?.Value > result.Value)
                    result = tmp;
            }
            return result;
        }

        #endregion

        private bool AskCurrentValues(IStrategyResult sr)
        {
            DateTime dt = DateTime.Now;

            // Ask Totalizers
            XmlDocument xmlDocResponse = AskXmlResponse(DlmsObjectId.TotalEnergyCurrent_ACTARIS, DlmsAttributeId.Attr2);
            if (xmlDocResponse == null)
            {
                LoggerManager.Error("ID {0} - ERROR Current Values response is NULL", sr.IDTLT);
                return false;
            }
            sr.Readings.AddRange(ExtractValues(xmlDocResponse, true, dt));

            if (IsMaximumDemandProgrammed())
            {
                //Lettura del Max Imported
                MeterReading MaxImported = ReadMaxValueCurr(LoggedMeasure.Where(t => t.IsProgrammed && t.OutType_Curr == OutType.PiccoPotAtt));
                if (MaxImported != null)
                    sr.Readings.Add(MaxImported);

                //Lettura del Max Exported
                MeterReading MaxExported = ReadMaxValueCurr(LoggedMeasure.Where(t => t.IsProgrammed && t.OutType_Curr == OutType.PiccoPotAttExp));
                if (MaxExported != null)
                    sr.Readings.Add(MaxExported);
            }
            return true;
        }



        public bool AskDbaseBilling(IStrategyResult sr)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug("Method not executed due to previous error {0}", executeResult);
                return false;
            }
            DateTime Now = DateTime.Now;
            DateTime dtStart = new DateTime(Now.Year, Now.Month, 1);
            dtStart = dtStart.AddMonths(-MAX_MONTHS_STORED);
            if (dtStart < anagrafica.DTI)
                dtStart = anagrafica.DTI;

            List<DaysInterval> lMissing = anagrafica.Parameters.GetMissings(OutType.DFA, dtStart, Now).Split(ushort.MaxValue);
            if (lMissing == null)
                return false;
            if (lMissing.Count == 0)
                return false;

            //Se la TraceMeasuresRange fosse costruita ad hoc (ed aggiornata ad hoc) il seguente test sarebbe superfluo
            //In realtà (poche righe più sotto) può capitare che venga segnato solo il giorno della lettura anziché tutto il mese
            //quindi questo controllo si rende necessario
            //if (lMissing[0].Start.Day > 1 && lMissing[0].Start.Month == DateTime.Now.Month)
            //return false;

            //A questo punto è appurato che manca qualcosa che dovrebbe essere nel dispositivo
            //Procedo con il recupero

            XmlDocument xmlDocResponse = AskXmlResponse(DlmsObjectId.Dbase_Billing_Period_ACTARIS, DlmsAttributeId.Attr2);
            if (xmlDocResponse == null)
            {
                LoggerManager.Error("ID {0} - ERROR Billing info response is NULL", sr.IDTLT);
                return false;
            }

            // Extract billing Date
            string dataOctetString = getValueByInstanceID(ref xmlDocResponse, "0100628601FF", "OctetString");
            if (dataOctetString.Equals(""))
            {
                LoggerManager.Error("ID {0} - ERROR Billing info date is empty", sr.IDTLT);
                return false;
            }
            DateTime dt = Dlms_DataManager.CosemOctetStringToDateTime(dataOctetString);

            // Extract Billing Values
            sr.Readings.AddRange(ExtractValues(xmlDocResponse, false, dt));


            if (IsMaximumDemandProgrammed())
            {
                // Extract Max Import
                MeterReading mr = ExtractMaxValuePF(xmlDocResponse, LoggedMeasure.Where(t => t.IsProgrammed && t.OutType_PF == OutType.PiccoPotAtt_pf).ToList(), dt);
                if (mr != null)
                    sr.Readings.Add(mr);

                //Extract Max Export
                mr = ExtractMaxValuePF(xmlDocResponse, LoggedMeasure.Where(t => t.IsProgrammed && t.OutType_PF == OutType.PiccoPotAttExp_pf).ToList(), dt);
                if (mr != null)
                    sr.Readings.Add(mr);
            }
            //In caso di periodo mensile segno come ricevuti tutti i giorni del mese
            DaysInterval di = GetMensile(dt);
            anagrafica.Parameters.MeasureAcquired(OutType.DFA, di);


#if false
            MeterReading meterReading;

            // MAXIMUM DEMANDS FROM 1 TO 24 (obis code 0;0;98;133;61;255 to 0;0;98;133;84;255) , stop on first that has only nulldata (no Structure child node)
            // il software di itron, ACEPilot, prende solo il primo MaximumDemand1 che contiene 5 valori, di questi prendo solo il più alto
            // (da alcuni test sembrano essere già in ordine decrescente, 1 il picco più alto, per sicurezza li confronto comunque)
            DateTime maxPeakDate = DateTime.MinValue;
            double maxPeakValue = -1;

            string xpath = "//OctetString[@Value='000062853DFF']/following-sibling::Array[1]/Structure";
            XmlNodeList structures = xmlDocResponse.SelectNodes(xpath);
            if (structures != null && structures.Count > 0)
            {
                foreach (XmlNode structure in structures)
                {
                    double peakValue = ((double)Dlms_DataManager.CosemHexStringToUint(structure["LongUnsigned"].Attributes["Value"].Value));
                    if (peakValue > maxPeakValue)
                    {
                        maxPeakValue = peakValue;
                        maxPeakDate = Dlms_DataManager.CosemOctetStringToDateTime(structure["OctetString"].Attributes["Value"].Value);
                    }
                }
            }

            if (maxPeakDate != DateTime.MinValue)
            {
                meterReading = new MeterReading()
                {
                    Channel = 1,
                    Fascia = 1,
                    Valore = maxPeakValue,
                    Grandezza = OutType.PPA_pf,
                    Timestamp = dt            // si forza la data di fine periodo invece di quella del picco maxPeakDate
                };
                sr.Letture.Add(meterReading);
            }

            maxPeakDate = DateTime.MinValue;
            maxPeakValue = -1;

            xpath = "//OctetString[@Value='000062853EFF']/following-sibling::Array[1]/Structure";
            structures = xmlDocResponse.SelectNodes(xpath);
            if (structures != null && structures.Count > 0)
            {
                foreach (XmlNode structure in structures)
                {
                    double peakValue = ((double)Dlms_DataManager.CosemHexStringToUint(structure["LongUnsigned"].Attributes["Value"].Value));
                    if (peakValue > maxPeakValue)
                    {
                        maxPeakValue = peakValue;
                        maxPeakDate = Dlms_DataManager.CosemOctetStringToDateTime(structure["OctetString"].Attributes["Value"].Value);
                    }
                }
            }

            if (maxPeakDate != DateTime.MinValue)
            {
                meterReading = new MeterReading()
                {
                    Channel = 1,
                    Fascia = 1,
                    Valore = maxPeakValue,
                    Grandezza = OutType.PPQ_pf,
                    Timestamp = dt            // si forza la data di fine periodo invece di quella del picco maxPeakDate
                };
                sr.Letture.Add(meterReading);
            }
#endif


            return true;
        }


        public string getValueByInstanceID(ref XmlDocument xDoc, string instanceID, string sibling)
        {
            // seleziona l'OctectString con obis code instanceID e recupera il valore del sibling che contiene il valore della data stessa
            // mettere try catch se NullException

            //Estrazione del valore della misura
            string xpath = "//OctetString[@Value='" + instanceID + "']/following-sibling::" + sibling + "/@Value";
            XmlNode node = xDoc.SelectSingleNode(xpath);

            return (node == null) ? null : node.InnerText;
        }

        public string getValueByInstanceID(ref XmlDocument xDoc, string instanceID, string sibling, out double scaler)
        {
            //Estrazione del valore della misura
            string Value = getValueByInstanceID(ref xDoc, instanceID, sibling);
            if (Value == null)
            {
                scaler = 0;
                return null;
            }
            else
            {
                //Estrazione dello scaler 
                string xpath = "//OctetString[@Value='" + instanceID + "']/following-sibling::" + "Structure/Integer" + "/@Value";
                XmlNode NodeScaler = xDoc.SelectSingleNode(xpath);
                if (NodeScaler == null)
                {
                    //Se non si riesce ad estrarlo si annulla la misura
                    scaler = 0;
                    return null;
                }
                else
                {
                    scaler = Math.Pow(10, Dlms_DataManager.CosemHexStringToUint(NodeScaler.InnerText));
                    return Value;
                }
            }
        }

        /// <summary>
        /// per normalizzare l'xml per il datamanager sostituisco le Structure che compaiono al posto dei campi di solito NullData
        /// </summary>
        /// <param name="node"></param>
        /// <param name="xdoc"></param>
        protected void NodeNormalize(XmlNode node, ref XmlDocument xdoc)
        {
            XmlNode newNode = null;
            switch (node.Name)
            {
                case "Structure":
                    newNode = node.SelectSingleNode("OctetString").Clone();
                    break;
            }

            if (newNode != null)
            {
                xdoc.ReplaceChild(newNode, node);
            }
        }

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class ACTARIS_DLMSCommandsFromMDM : GME_DLMSCommandsFromMDM
        {
            public ACTARIS_DLMSCommandsFromMDM(Dlms_GSM_Actaris_Strategy strategy)
                : base(strategy)
            {
            }

            public override List<DlmsRequestData> AddRequestForTimezone(ClockValue TimeToSet)
            {
                //L'Actaris non permette di impostare la timezone
                return new List<DlmsRequestData>();
            }

        }


    }

    #region block request helper
    public class DlmsAktarisBlockRequestHelper : DlmsBlockRequestHelper
    {
        public DlmsAktarisBlockRequestHelper(StrategyRegistryEnhanced anagrafica, Dlms_DataManager dataManager, bool loadUncomplete) : base(anagrafica, dataManager, loadUncomplete)
        {
        }

        protected override DaysIntervalsCollection ForceReadDTI(DaysIntervalsCollection diMissingDays, DateTime dtBeginCollection)
        {
            if (diMissingDays.CountDays != 0)
            {
                //Se tra i missing c'è la DTI allora non faccio niente
                if (diMissingDays.Contains(anagrafica.DTI.Date))  // Attenzione, l'ora della DTI é sempre 00:00
                {
                }
                else
                {
                    // Se MissingDays non è vuoto e il più vecchio mancante è il giorno dopo la DTI chiedo anche la DTI    
                    if (diMissingDays.Oldest == anagrafica.DTI.AddDays(1))
                        diMissingDays.InsertSingleDay(anagrafica.DTI.Date);
                }
            }
            else
            {
                //Se MissingDays è vuoto controllo la EndDate e se è il giorno della DTI chiedo comunque la DTI
                if (dtBeginCollection == anagrafica.DTI)
                    diMissingDays.InsertSingleDay(anagrafica.DTI.Date);
            }
            return diMissingDays;
        }
    }
    #endregion block request helper
}
