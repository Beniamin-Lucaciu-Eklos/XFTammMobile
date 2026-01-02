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
    public class Dlms_Metersit_DataManager : Dlms_DataManager
    {
        static DlmsProfileElement MetersitDay_ProfileElement_V1 = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.LoadProfilePeriod1_2, new CapturedEntityDescriptor[]
            {
                new CapturedEntityDescriptor(OutType.Clock,            OutType.None,     DlmsDataType.OctetString),
                new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g, DlmsDataType.Long64Unsigned,      MillimateUnitConverter), //litri da passare a mc
            });
        static DlmsProfileElement MetersitDay_ProfileElement_V2 = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.LoadProfilePeriod1_4, new CapturedEntityDescriptor[]
            {
                new CapturedEntityDescriptor(OutType.Clock,            OutType.None,     DlmsDataType.OctetString),
                new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g, DlmsDataType.Long64Unsigned,      MillimateUnitConverter), //litri da passare a mc
                new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,     DlmsDataType.LongUnsigned),
            });
        static DlmsProfileElement MetersitDay_ProfileElement_V3 = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
            {
                new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
                new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,  DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
                new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
            });
        static DlmsProfileElement MetersitHourly_ProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.MetersitHourlyProfile, new CapturedEntityDescriptor[]
            {    //0-0:99.1.2.255 -> 0x0000630102FF -> MetersitHourlyProfile
                new CapturedEntityDescriptor(OutType.Clock,        OutType.None,  DlmsDataType.DoubleLongUnsigned),
                new CapturedEntityDescriptor(OutType.Qb_h,         OutType.Qb_h,  DlmsDataType.Long64Unsigned, MillimateUnitConverter),
            });

        //static DlmsProfileElement MetersitBilling_ProfileElement = new DBasess.ProfileElement(DBasess.Period.Billing, DlmsObjectId.Dbase_Billing_Period_Schema1, new CapturedEntityDescriptor[]
        //    {
        //        new CapturedEntityDescriptor(OutType.Clock,            OutType.None,     DlmsDataType.OctetString),
        //        new CapturedEntityDescriptor(OutType.Tot_Vb_pf,        OutType.DFA,      DlmsDataType.Long64Unsigned,   DecimateUnitConverter), //litri da passare a mc
        //        new CapturedEntityDescriptor(OutType.Tot_Vcor_f1,      OutType.DFA,      DlmsDataType.Long64Unsigned,   DecimateUnitConverter), //         "
        //        new CapturedEntityDescriptor(OutType.Tot_Vcor_f2,      OutType.DFA,      DlmsDataType.Long64Unsigned,   DecimateUnitConverter), //         "
        //        new CapturedEntityDescriptor(OutType.Tot_Vcor_f3,      OutType.DFA,      DlmsDataType.Long64Unsigned,   DecimateUnitConverter), //         "
        //    });

        readonly DeviceFirmwareVersion meterVersion;

        public Dlms_Metersit_DataManager(DeviceFirmwareVersion meterVF, bool LLS, bool HourlyProfile, TimeSpan OFG, TimeZoneHelper.Zone Zona, bool DSTenabled)
            : base()
        {
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.standard);
            this.meterVersion = meterVF;

            //Il load profile MetersitDay_ProfileElement_V3 è presente solo per i profili HLS come confermato da Metersit (04/08/2021 Daniele Paganini)
            if (!LLS && (meterVF.IsAtLeast('A', 4, 0, 0) || meterVF.IsAtLeast('O', 4, 0, 0)))
            {
                ActualDBases.Add(MetersitDay_ProfileElement_V3);
            }
            else if (meterVF.IsAtLeast('A', 1, 9, 2) ||
                meterVF.IsAtLeast('O', 1, 9, 2) ||
                meterVF.IsAtLeast('L', 1, 9, 2))
            {
                ActualDBases.Add(MetersitDay_ProfileElement_V2);
            }
            else
            {
                ActualDBases.Add(MetersitDay_ProfileElement_V1);
            }

            //Profilo orario (solo LLS e solo per industriali)
            //Da mail di Amati del 11/06/2020 (girata da Cosimo il 07/06/2021): In HLS c’è solo questo: 7-0:99:99.1.255 (vi restituisce gli indici correnti dei volumi ) 
            //Da mail di Amati del 05/07/2021: a partire dalla rel A402 i meter C&I espongono i dati di consumo
            //Provato su un O404 ed ha funzionato anche lì 
            if (LLS && HourlyProfile && meterVF.IsAtLeast('A', 4, 0, 2))
            {
                ActualDBases.Add(MetersitHourly_ProfileElement);
            }
            BaseTime = new TimeZoneHelper(OFG, Zona, DSTenabled);
        }

        //Fonte mail di Metersit del 14/07/2021
        // Il Metersit ci da il timestamp in ora locale se la versione è O400, 0404 o O421, mentre in 
        // UTC se è O401, O403, O423, A402, A404 o A408
        // Nelle mail intercorse in quel periodo con Metersit Amati ha fatto confusione. Verificato dai log per i meter industriali
        public static bool IsUnixButLocal(DeviceFirmwareVersion v)
        {
            return v.IsConformTo('O', 4, 0, 0) || v.IsConformTo('O', 4, 0, 4) || v.IsConformTo('O', 4, 2, 1);
        }

        protected override DateTime FixTimeStamp(DlmsProfileElement elemento, DateTime dttimeStamp)
        {
            // Siccome nell'Autoestrazione lo abbiamo convertito in Remote pensando fosse in UTC
            // nel caso di O400, 0404 e O421 occorre fare la conversione inversa per rimettere l'orario giusto.
            // Si applica solo al Dbase_Day (dice Metersit)
            if (elemento.Obis == DlmsObjectId.Dbase_Day && IsUnixButLocal(meterVersion))
                return BaseTime.ConvertRemoteToUTC(dttimeStamp);
            return dttimeStamp;
        }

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
                    case DlmsObjectId.BatteryChargeDisplay:
                        return Store_BatteryChargeDisplay(sr, oResult);
                    case DlmsObjectId.CommunicationSoftwareVersion:
                        return Store_Firmware_version(sr, oResult as byte[], FirmwareCategory.non_metrological);
                    case DlmsObjectId.AutoConnect:
                        return Store_Autoconnect(sr, oResult);
                    case DlmsObjectId.GasDeviceStatus:
                        return Store_GasDeviceStatus(sr, oResult);
                    case DlmsObjectId.MetersitProprietaryEvents:
                        return Store_MetersitProprietaryEvents(sr, oResult, attrIDforLog);
                    case DlmsObjectId.MetersitVtotErrCondCurrVal:
                        return Store_Tot_Vme(sr, oResult);
                    default:
                        return base.StoreObject(sr, oID, attrIDforLog, oResult);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception retrieving value for {oID} - Possible different implementation: {ex.Message}", ex);
            }
            return false;
        }

        protected bool Store_MetersitProprietaryEvents(IStrategyResult sr, object oResult, DlmsAttributeId DlmsAattrID)
        {
            //L'attributo 7 (entry in use) nel Blue_Book è definito double-long-unsigned
            // Attenzione che non è il Metrological Event Counter 0-0:96.15.1.255 dell'UNITS perchè Metersit non lo implementa
            // Per ora basta scrivere nel log quanti eventi sono presenti.
            UInt32 EntryInUse = (UInt32)oResult;
            LoggerManager.Info($"ID {sr.IDTLT} - Number of entries stored in Proprietary_Event_Log: {EntryInUse}");
            return true;
        }

        protected bool Store_GasDeviceStatus(IStrategyResult sr, object oResult)
        {
            //oResult è un integer8 in cui contano solo gli ultimi 2 bit
            byte b = (byte)((sbyte)(oResult) & 0x03);
            sr.CurrentDeviceConfiguration.DeviceStatus = b;
            LoggerManager.Debug($"ID {sr.IDTLT} - The reported device status is {sr.CurrentDeviceConfiguration.DeviceStatus}");
            return true;
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            return Store_VF_asAsciiString(sr, oResult as byte[], objId);
        }

        protected bool Store_BatteryChargeDisplay(IStrategyResult sr, object oResult)
        {
            //Restituisce un valore in percentuale (0-100) della batteria rimanente. Lo riporto in ore.
            int retValInt = (sbyte)oResult;
            sr.MeterInfo.BatteryModem = retValInt * 5 * 365 * 24 / 100; //Ipotesi che al 100% duri 5 anni
            LoggerManager.Debug($"ID {sr.IDTLT} - Got Battery Charge Display: {sr.MeterInfo.BatteryModem}");
            return true;
        }

        protected override bool Store_Autoconnect(IStrategyResult sr, object oResult)
        {
            object[] oVector = (object[])oResult;
            if (oVector.Length > 0)
            {
                object oVectorElement = oVector[0];
                byte[] DateTimeOn = (byte[])oVectorElement;

                if (DateTimeOn.Length != 12)
                    return false;
                int year = DateTimeOn[0] * 256 + DateTimeOn[1];
                TimeSpan Frequency = TimeSpan.FromSeconds(Convert.ToInt32(oVector[1]));

                string stringData = string.Format("F;{0};{1};{2};{3};{4};{5};{6};{7};{5};{6};{7}-F;{0};{1};{2};{8};{4};{9};{10};{11};{9};{10};{11}",
                    "300",
                    (year == 0xFFFF) ? "AAAA" : year.ToString(),
                    (DateTimeOn[2] == 255) ? "MM" : DateTimeOn[2].ToString(),
                    (DateTimeOn[3] == 255) ? "GG" : DateTimeOn[3].ToString(),
                    (DateTimeOn[4] == 255) ? "W" : DateTimeOn[4].ToString(),
                    DateTimeOn[5],
                    DateTimeOn[6],
                    DateTimeOn[7],
                    ((DateTimeOn[3] == 255) ? "GG" : (DateTimeOn[3] + Frequency.Days).ToString()),
                    DateTimeOn[5] + Frequency.Hours,
                    DateTimeOn[6] + Frequency.Minutes,
                    DateTimeOn[7] + Frequency.Seconds
                    );

                if (sr.CurrentDeviceConfiguration == null)
                    sr.CurrentDeviceConfiguration = new DeviceConfiguration();

                sr.CurrentDeviceConfiguration.AutoConnect = stringData;
                LoggerManager.Debug("ID {0} - Got AUTOCONNECT: {1}", sr.IDTLT, stringData);
            }
            else
                LoggerManager.Debug("ID {0} - Got no data for AUTOCONNECT", sr.IDTLT);
            return true;
        }

        protected bool Store_Tot_Vme(IStrategyResult sr, object oResult)
        {
            UInt64 Val = (UInt64)oResult;
            MeterReading Misura = new MeterReading
            {
                Value = (double?)Val,
                Timestamp = DateTime.Now,
                Check = ValidityCheck.Ok,
                PhysicalQuantity = OutType.Tot_Vme
            };
            sr.Readings.Add(Misura);
            return true;
        }


        protected override void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnit item)
        {
            LoggerManager.Debug("ID {0} - Specific PostProcessUnit for Metersit", sIDTLT);
            if (item.GetType() == typeof(MetersitDlmsPostProcessUnit))
            {
                if (item.Request.ObjectId == DlmsObjectId.Dbase_Billing_Period_Schema1)
                {
                    //MeasuresContainer.AddRange(postProcessDFA(sIDTLT, (MetersitDlmsPostProcessUnit)item));
                    List<MeasureDescriptor> lmd = postProcessDFA(sIDTLT, (MetersitDlmsPostProcessUnit)item);
                    //MeasuresContainer.AddRange(lmd);
                    AcquireMeasures(lmd);
                    LoggerManager.Debug("ID {0} - Inserite {1} voci speciali", sIDTLT, lmd.Count);
                }
                else
                {
                    LoggerManager.Warn("ID {0} - Error in DBaseBilling extraction: the MetersitDlmsPostProcessUnit is not the answer to Dbase_Billing_Period_Schema1", sIDTLT);
                }
            }
            else
                LoggerManager.Warn("ID {0} - Ma che roba è????", sIDTLT);
        }

        #region DbaseBilling ====================================================================================================


        /// <summary>
        /// Estrazione dei dati Billing e dei soli Totalizzatori in errore richiesti
        /// </summary>
        /// <param name="sIDTLT"></param>
        /// <param name="ppu"></param>
        /// <returns>Lista misure da usare in seguito per la costruzione delle tabelle</returns>
        private List<MeasureDescriptor> postProcessDFA(string sIDTLT, MetersitDlmsPostProcessUnit ppu)
        {
            List<DateTime> dtBillingTimestamp_R;
            List<MeasureDescriptor> dbaseBillingsComponents;
            //---------------  Prima Parte  --------------------------------------------
            try
            {
                if (!ExtractDbaseBillingFromXmlContent(ppu.docXmlResponses[0], ppu.monthPresences, out dbaseBillingsComponents, out dtBillingTimestamp_R))
                    return new List<MeasureDescriptor>();   //TODO ci potrebbe essere qualcosa da ritornare? Se la Billing non ha valori credo sia il caso di riprovare ancora
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception during extraction of first part of Billing Components", sIDTLT, ex);
                return new List<MeasureDescriptor>();
            }
            //--------------- Seconda Parte --------------------------------------------
            try
            {
                int nSamples = dtBillingTimestamp_R.Count;  //I campioni registrati potrebbero essere di meno dei 3 previsti
                for (int i = 0; i < nSamples; i++)          //Normale gestione dei valori presenti
                {
                    if (!ppu.monthPresences[i])
                    {
                        MeasureDescriptor mdTemp;
                        mdTemp = ExtractErrorTotalizerFromXmlContent(ppu.docXmlResponses[i + 1], dtBillingTimestamp_R[i]);
                        if (mdTemp != null)
                            dbaseBillingsComponents.Add(mdTemp);
                    }
                }
                for (int i = nSamples; i < 3; i++)          //Eventuale gestione degli assenti
                {
                    if (!ppu.monthPresences[i])
                    {
                        //Un TotAl non è presente nella memoria del meter quindi deve avere validità null per impedire che venga richiesto nuovamente
                        dbaseBillingsComponents.Add(new MeasureDescriptor() { Check = ValidityCheck.Null, Grandezza = OutType.Tot_Vme_pf, Valore = 0, Timestamp_R = dtBillingTimestamp_R[0].AddMonths(i) });
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("ID {0} - Exception during extraction of VtotAl", sIDTLT, ex);
            }
            return dbaseBillingsComponents;
        }

        /// <summary>
        /// Esrtrazione billing da XML. Vengono riportati anche i 3 (max) timestamp rilevati
        /// </summary>
        /// <param name="docResponse"></param>
        /// <param name="RequestedMonth">Vettore indicante i mesi richiesti</param>
        /// <param name="Results"></param>
        /// <param name="BillingTimestamps"></param>
        /// <returns></returns>
        protected bool ExtractDbaseBillingFromXmlContent(XmlDocument docResponse, bool[] MonthPresent, out List<MeasureDescriptor> Results, out List<DateTime> BillingTimestamps_R)
        {
            if (docResponse == null)
            {
                Results = new List<MeasureDescriptor>();
                BillingTimestamps_R = new List<DateTime>();
                return false;
            }
            DlmsProfileElement elemento = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing_Period_Schema1, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,     DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.Tot_Vb_pf,        OutType.DFA,      DlmsDataType.Long64Unsigned,   MillimateUnitConverter), //litri da passare a mc
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f1,      OutType.DFA,      DlmsDataType.Long64Unsigned,   MillimateUnitConverter), //         "
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f2,      OutType.DFA,      DlmsDataType.Long64Unsigned,   MillimateUnitConverter), //         "
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f3,      OutType.DFA,      DlmsDataType.Long64Unsigned,   MillimateUnitConverter), //         "
                });
            Results = AutoEstrazione(elemento, docResponse);
            BillingTimestamps_R = Results.Select(r => r.Timestamp_R).Distinct().OrderByDescending(o => o.Ticks).ToList(); //Ordinati decrscenti (dal più recente al più vecchio)
            DateTime timestamp_R = BaseTime.ConvertLocalToRemoteTime(DateTime.Now);  //Non dovrebbe essere convenzionale?? §§§
            timestamp_R = new DateTime(timestamp_R.Year, timestamp_R.Month, 1);
            for (int i = 0; i < BillingTimestamps_R.Count; i++)
            {
                timestamp_R = BillingTimestamps_R[i];
                if (MonthPresent[i])
                    Results.RemoveAll(r => r.Timestamp_R == timestamp_R);
            }
            //TODO Simone - Può succedere che ci sia un 'buco' nel Buffer del ProfileGeneric? Ipotizzo di NO ma è da verificare!!!!
            //Se i mesi precedenti erano richiesti ma non sono disponibili inserisco misure nulle
            for (int i = BillingTimestamps_R.Count; i < 3; i++)
            {
                timestamp_R = timestamp_R.AddMonths(1);
                if (!MonthPresent[i])
                {
                    Results.Add(new MeasureDescriptor() { Check = ValidityCheck.Null, Grandezza = OutType.Tot_Vb_pf, Timestamp_R = timestamp_R, Valore = 0 });
                    Results.Add(new MeasureDescriptor() { Check = ValidityCheck.Null, Grandezza = OutType.Tot_Vcor_f1, Timestamp_R = timestamp_R, Valore = 0 });
                    Results.Add(new MeasureDescriptor() { Check = ValidityCheck.Null, Grandezza = OutType.Tot_Vcor_f2, Timestamp_R = timestamp_R, Valore = 0 });
                    Results.Add(new MeasureDescriptor() { Check = ValidityCheck.Null, Grandezza = OutType.Tot_Vcor_f3, Timestamp_R = timestamp_R, Valore = 0 });
                }
            }
            return true;
        }

        /// <summary>
        /// Estrazione del totalizzatore in errore come Misura
        /// </summary>
        /// <param name="docResponse">Risposta XML con il valore cercato</param>
        /// <param name="timestamp">Orario della misura ricavato dalla Billing</param>
        /// <returns>Descrittore della misura</returns>
        protected MeasureDescriptor ExtractErrorTotalizerFromXmlContent(XmlDocument docResponse, DateTime timestamp)
        {
            if (docResponse == null)
            {
                return null;
            }
            MeasureDescriptor mdResult = new MeasureDescriptor();
            string sValue = Dlms_DataManager.ExtractValueFromNormalResponse(docResponse, "//Data/Long64Unsigned");
            if (!string.IsNullOrEmpty(sValue))
            {
                mdResult.Check = ValidityCheck.Ok;
                mdResult.Valore = (double)CosemHexStringToUlong(sValue);
            }
            else
            {
                mdResult.Check = ValidityCheck.Null;
                mdResult.Valore = 0;
            }
            mdResult.Grandezza = OutType.Tot_Vme_pf;
            mdResult.Timestamp_R = timestamp;
            return mdResult;
        }

        protected override List<MeterReading> BuildBillingMeterReadings(DateTime dtRef, IEnumerable<MeasureDescriptor> letture)
        {

            var vb_pf = letture.Where(q => q.Grandezza == OutType.Tot_Vb_pf);

            if (vb_pf.Count() == 0)
                return null;

            List<MeterReading> result = new List<MeterReading>();

            result.Add(new MeterReading()
            {
                Value = vb_pf.First().Valore,
                Check = ValidityCheck.Ok,
                //in LET viene salvata come Tot_Vb_g e TLE chiusura mese
                PhysicalQuantity = OutType.Tot_Vb_pf,
                Timestamp = BaseTime.ConvertConventionalToRemoteTime(dtRef)
            });

            //VALORE VUOTO PER VM_PF (comportamento uguale a come quando c'era la MeterTable: veniva messo in LET una lettura Tot_Vm_g con valore 0 
            result.Add(new MeterReading()
            {
                Check = ValidityCheck.Ok,
                //in LET viene salvata come Tot_Vm_g e TLE chiusura mese
                PhysicalQuantity = OutType.Tot_Vm_pf,
                Timestamp = BaseTime.ConvertConventionalToRemoteTime(dtRef)
            });

            return result;

        }

        //protected override MeterTable BuildBillingTable(DateTime dtRef, IEnumerable<MeasureDescriptor> letture)
        //{
        //    //MeterTable di tipo BillingTable sono salvate con MeterReadings.
        //    return null;
        //
        //    /*
        //    BillingTable billing = new BillingTable();
        //
        //    billing.DataS = BaseTime.ConvertConventionalToRemoteTime(dtRef);
        //    billing.Tipo = TipoTable.TableDatiFatt;
        //
        //    HashSet<OutType> hsPresences = new HashSet<OutType>();
        //
        //    foreach (var item in letture)
        //    {
        //        switch (item.Grandezza)
        //        {
        //            case OutType.Tot_Vb_pf:
        //                billing.Tot_Vb = item.Valore;
        //                break;
        //            case OutType.Tot_Vme_pf:                    //Questo valore viene letto fuori dalla ProfileGeneric con metodo Custom
        //                billing.Tot_VmAl = item.Valore;
        //                break;
        //            case OutType.Tot_Vcor_f1:
        //                billing.Tot_Vb_F1 = item.Valore;
        //                break;
        //            case OutType.Tot_Vcor_f2:
        //                billing.Tot_Vb_F2 = item.Valore;
        //                break;
        //            case OutType.Tot_Vcor_f3:
        //                billing.Tot_Vb_F3 = item.Valore;
        //                break;
        //            default:
        //                continue;
        //        }
        //        hsPresences.Add(item.Grandezza);
        //        billing.Stato = BillingValidity(billing.Stato, item.Check);
        //    }
        //    return (hsPresences.Count == 5) ? billing : null;    //Se qualche campione manca all'appello la richiesta dovrà essere ripetuta
        //    */
        //   
        //    
        //}

        #endregion

        #region Readings validation ================================================================================================

        [Flags]
        protected enum Status : ushort
        {
            Clock_Synchronization_Failure = 0x0001,
            Metro_Event_Log_full = 0x0002,
            Metro_Event_Log_90 = 0x0004,
            Error_On_Measuring_Algorithm = 0x0008,
            General_Error = 0x0010,
            Flow_Error_Overflow = 0x0020,
            Memory_Error = 0x0040,
            UNI_TS_Device_Status_LSB = 0x0080,
            Battery_Level_Less_Then_10 = 0x0100,
            Critic_Battery_Level = 0x0200,
            Fraud_Detect_Tamper = 0x0400,
            DST_Active = 0x0800,
            Valve_Error = 0x1000,
            ReservedBit13 = 0x2000,
            ReservedBit14 = 0x4000,
            ReservedBit15 = 0x8000
        }

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            if (obisId == DlmsObjectId.LoadProfilePeriod1_4 || obisId == DlmsObjectId.Dbase_Day)
            {
                ushort diag = BitConverter.ToUInt16(status, 0);

                //B00: Sincronizzazione orologio fallita        0x01
                //B03: Algoritmo di misura in errore            0x08
                //B04: Errore generico apparato                 0x10
                //B05: Errore portata: rilevato overflow        0x20    RIMOSSO 16/3/2021 a seguito di chiarimenti da parte di Vergani sul concetto di overflow
                ushort byFailure = (ushort)(Status.Clock_Synchronization_Failure | Status.Error_On_Measuring_Algorithm | Status.General_Error);
                byFailure &= (ushort)(0xFF00 + Dlms_UNITSpxx_DataManager.ValidationMask.Mask);
                if ((diag & byFailure) != 0)
                {
                    return ValidityCheck.Invalid;
                }
                return ValidityCheck.Ok;
            }
            return ValidityCheck.SkipSavingForBug;   //Tanto per mettere qlcsa
        }

        #endregion

        public static void Store_ClientServerData(MetersitClientServerData clientServerData, IStrategyResult sr)
        {
            Store_MetersitGPRSAPN(sr, clientServerData.apn, clientServerData.apnUserName, clientServerData.apnPassword);
            Store_MetersitRiftel(sr, clientServerData.ipAddress, clientServerData.usPort);
        }


        public static MetersitClientServerData ExtractClientServerData(XmlDocument docResponse)
        {
            MetersitClientServerData clientServerData = new MetersitClientServerData();

            XmlNode structNode = docResponse.SelectSingleNode("//Data/Structure");
            if (structNode == null)
            {
                return null;
            }

            XmlNodeList octetStringNodes = structNode.SelectNodes("OctetString/@Value");

            clientServerData.apn = octetStringNodes[0].Value;
            clientServerData.apnUserName = octetStringNodes[1].Value;
            clientServerData.apnPassword = octetStringNodes[2].Value;
            clientServerData.ipAddress = octetStringNodes[3].Value;
            clientServerData.strPin = octetStringNodes[4].Value;

            XmlNode longNode = structNode.SelectSingleNode("Long/@Value");
            clientServerData.usPort = CosemHexStringToUshort(longNode.Value);

            XmlNode dateTimeNode = structNode.SelectSingleNode("DateTime/@Value");
            clientServerData.dtActivationTime = CosemOctetStringToDateTime(dateTimeNode.Value);
            //clientServerData.dump();
            return clientServerData;
        }

        // Essendo solo per i metersit lo mettiamo qui. 
        // Se dovesse essere chiesto la rilettura di questi valori per altri meter lo spotiamo nella base class
        private static void Store_MetersitGPRSAPN(IStrategyResult sr, string apn, string user, string psw)
        {
            sr.CurrentDeviceConfiguration.SimData = new SIMDataGroup
            {
                APN = StringByteHelper.DecodeOctetStringAsAsciiString(apn, false),
                Username = StringByteHelper.DecodeOctetStringAsAsciiString(user, false),
                Password = StringByteHelper.DecodeOctetStringAsAsciiString(psw, false)
            };
        }

        // Essendo solo per i metersit lo mettiamo qui. 
        // Se dovesse essere chiesto la rilettura di questi valori per altri meter lo spotiamo nella base class
        private static void Store_MetersitRiftel(IStrategyResult sr, string ip, long port)
        {
            SACReferenceGroup srg = new SACReferenceGroup();
            srg.Entries.Add(new SACReferenceGroupEntry
            {
                IP = StringByteHelper.DecodeOctetStringAsAsciiString(ip, false),
                Porta = port.ToString()
            });
            sr.CurrentDeviceConfiguration.SacReferences = srg;
        }

        protected override bool Store_AbstractDeviceStatus(IStrategyResult sr, object oResult)
        {
            UInt64 StatusWord = (UInt64)oResult;
            sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList(StatusWord, MeterDiagFromMetersitCode));
            sr.MeterInfo.BatteryModem = sr.DiagnosticInformation.Contains(MeterDiag.Low_battery) ? -1 : 999999;   //Workaround inserito per far scattare gli allarmi di batteria bassa
            return true;
        }

        private static readonly MeterDiag?[] MeterDiagFromMetersitCode = new MeterDiag?[] {
            null,                                     //0   battery missing   Rimosso come da tkt#2019032001000858 mail di Gabriele Amati del 7/6/19 15:40      B10
            null,                                     //1   battery very low  Rimosso come da tkt#2019032001000858 mail di Gabriele Amati del 7/6/19 15:40      B9
            MeterDiag.Registro_eventi_90,             //2   log register almost full                                                                            B2
            MeterDiag.Allarme_generico,               //3   generic alarm                                                                                       B4
            MeterDiag.Registro_eventi_pieno,          //4   log register full                                                                                   B1
            MeterDiag.Disallineamento_clock,          //5   invalid clock
            null,                                     //6   volume registers inconsistency
            null,                                     //7   invalid database                                                                                    B6  
            MeterDiag.Errore_valvola_in_chiusura,     //8   valve closing interception                                                                          B12
            MeterDiag.Errore_valvola_in_apertura,     //9   valve opening interception                                                                          B12
            null,                                     //10  database creation
            null,                                     //11  metrological subsystem NVM failure
            null,                                     //12  profile activated
            null,                                     //13  NVM writing failure
            null,                                     //14  NVM reading failure
            null,                                     //15  too different time synchronization                                                                  B0
            MeterDiag.Sensor_Failure,                 //16  sensor failure
            MeterDiag.Flusso_inverso,                 //17  reverse flow                                                                                        B5
            MeterDiag.Portata_contatore_fuori_limite, //18  overflow (flow above maximum failure)                                                               B5
            null,                                     //19  metrological subsystem checksum error                                                               B4
            null,                                     //20  metrological subsystem RTC error                                                                    B4
            MeterDiag.Errore_valvola_bloccata,        //21  valve short move                                                                                    B12
            MeterDiag.Low_battery,                    //22  battery low                                                                                         B8
            null,                                     //23  configuration lost
            null,                                     //24  metrological subsystem restarted
            MeterDiag.Errore_valvola_bloccata,        //25  valve stuck                                                                                         B12
            null,                                     //26  open valve
            null,                                     //27  close valve
            null,                                     //28  time synchronized
            null,                                     //29  image downloaded
            null,                                     //30  image activated
            null,                                     //31  RF comunication failure                                                    
            null,                                     //32  IR decryption failure
            //MeterDiag.No_connessione_convertitore,    //33  metrological subsystem unavailable
            null,                                     //33  evento debug 34 (come da mail di Gabriele Amati di venerdì 10 maggio 2019 10:00 ad Andrea Conti)
            null,                                     //34  invalid rate in current profile
            null,                                     //35  invalid daytype in current profile
            MeterDiag.Temperatura_fuori_range,        //36  allarme temperatura gas (mail di Scandolo di AP del 24/02/21)
            MeterDiag.Algoritmo_in_errore,            //37  allarme temperatura gas (mail di Scandolo di AP del 24/02/21)                                       B3
            MeterDiag.Low_battery,                    //38 battery very low
        };

        //| byte7 | byte6 | byte5 | byte4 | byte3 | byte2 | byte1 | byte0 |
        //| unused| action| param | param | param | param | code  | exec  |
        //
        //- execution code: for internal analysis, debug
        //- event code: the code of the particolar event, values from 1 to 39 are currently possible
        //- event param: 4 bytes that can be used in a custom way for every event, on some indicates the
        //    total volume when the events occurs, on others some more details for internal debug
        //- event action: only for ON/OFF events, like overflow or out of range temperature, 1 for indicating
        //    the start of the error condition (ON) and 0 to indicate the end (OFF).

        protected override void ProcessEventi(IStrategyResult sr)
        {
            byte action;
            byte eventCode;
            ulong eventParam;

            bool bEventiTuttiEsplicitati = true;

            LoggerManager.Debug("ID {0}: Ho letto {1} eventi", sr.IDTLT, sr.Events.Count);
            for (int i = 0; i < sr.Events.Count; i++)
            {
                //Questo non dovrebbe accadere mai
                if (string.IsNullOrEmpty(sr.Events[i].HexEvento) || sr.Events[i].HexEvento.Length < 14)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: indice = {i}, data = {sr.Events[i].DataEvento}, Unknown Hex Event: '{sr.Events[i].HexEvento}'");
                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: indice = {i}, data = {sr.Events[i].DataEvento}, sr.Events[{i}].HexEvento = {sr.Events[i].HexEvento.Substring(12, 2)}");
                    action = Dlms_DataManager.CosemHexStringToByte(sr.Events[i].HexEvento.Substring(2, 2));
                    eventCode = Dlms_DataManager.CosemHexStringToByte(sr.Events[i].HexEvento.Substring(12, 2));
                    eventParam = Dlms_DataManager.CosemHexStringToUlong(sr.Events[i].HexEvento.Substring(4, 8));

                    //In base allo statusChange devo modificare l'hex dell'evento
                    bEventiTuttiEsplicitati &= UpdateEventDescription(sr.Events[i], eventCode, eventParam, action);
                }
            }

            if (bEventiTuttiEsplicitati)
            {
                LoggerManager.Debug("All events described");
            }
            else
            {
                LoggerManager.Warn("One or more event(s) unknown");
            }
        }

        private bool UpdateEventDescription(MeterEvent me, byte eventCode, ulong eventParam, byte action)
        {
            me.HexEvento = me.HexEvento.Substring(12, 2);
            switch (action)
            {
                case 0: me.InizioFine = EventStartEnd.Fine; break;
                case 1: me.InizioFine = EventStartEnd.Inizio; break;
                default: me.InizioFine = EventStartEnd.NonDefinito; break;
            }
            return (meterVersion.IsAtLeast('O', 4, 0, 1) && !meterVersion.IsConformTo('O', 4, 0, 4)) ? UpdateNewVersionEventDescription(me, eventCode, eventParam) : UpdateOldVersionEventDescription(me, eventCode, eventParam);
        }

        // Dal documento Metersit_GPRS_Diagnostic&Event.xlsx su NAS ricavato da documenti Metersit si evince che:
        // I meter con versione <= 400 hanno la descrizione proprietaria Metersit
        // I meter con versione >= 401 hanno la descrizione UNITS

        // versione <= 0400 eventi proprietari
        private bool UpdateOldVersionEventDescription(MeterEvent me, byte eventCode, ulong eventParam)
        {
            bool Val = true;

            EgId.EInfoBase Info = GetEventDescriptionOld(eventCode);
            me.Descrizione = Info.description;
            me.GlobalID = Info.globalID;
            me.InfoAggiuntive1 = string.Format("Info Param: {0}", eventParam);

            switch (eventCode)
            {         
                case 12:
                    me.InfoAggiuntive1 = string.Format("Total volume (in liters): {0}", eventParam);
                    break;
                case 13:
                    me.InfoAggiuntive1 = string.Format("Timestamp in seconds since 1/1/2010: {0}", eventParam);
                    break;               
                case 16:
                    me.InfoAggiuntive1 = string.Format("Time difference in seconds (always positive): {0}", eventParam);
                    break;            
                case 19:
                    me.InfoAggiuntive1 = string.Format("Total volume (in liters): {0}", eventParam);
                    break;        
                case 29:
                    me.InfoAggiuntive1 = string.Format("Time difference in seconds (always positive): {0}", eventParam);
                    break;             
                case 42:
                    me.InfoAggiuntive1 = string.Empty;
                    break;
                case 43:
                    me.InfoAggiuntive1 = string.Empty;
                    break;
                case 44:
                    switch (eventParam)
                    {
                        case 0: me.InfoAggiuntive1 = "Operation start"; break;
                        case 1: me.InfoAggiuntive1 = "Battery removed"; break;
                        case 2: me.InfoAggiuntive1 = "Battery reconnected"; break;
                        default: me.InfoAggiuntive1 = string.Empty; break;
                    }
                    break;            
            }
            if (me.GlobalID == EgId.Unknown)
            {
                Val = false;
                me.InfoAggiuntive1 = string.Format("Debug code: {0}", eventParam);
                LoggerManager.Info("Evento sconosciuto: {0}", eventCode);
            }

            LoggerManager.Debug("Event: Descrizione = {0}, InfoAggiuntive1 = {1}, InfoAggiuntive2 = {2}", me.Descrizione, me.InfoAggiuntive1, me.InfoAggiuntive2);
            return Val;
        }

        // versione >= 0401 Standard UNITS
        private bool UpdateNewVersionEventDescription(MeterEvent me, byte eventCode, ulong eventParam)
        {
            EgId.EInfoBase EventInformation = GetEventDescription(eventCode);
            me.Descrizione = EventInformation.description;
            me.InfoAggiuntive1 = string.Format("Info Param: {0}", eventParam);
            me.GlobalID = EventInformation.globalID;
            return true;
        }

        private EgId.EInfoBase GetEventDescription(ushort id)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.StandardUniTs_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        private EgId.EInfoBase GetEventDescriptionOld(ushort id)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.MetersitOld_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

    }


    public class MetersitClientServerData
    {
        //Parametri del server
        public string apn;
        public string apnUserName;
        public string apnPassword;
        public string strPin;

        //Parametri del client
        public string ipAddress;
        public long usPort;

        //Data di attivazione
        public DateTime dtActivationTime;

        public void dump()
        {
            LoggerManager.Debug("apn = {0}", apn);
            LoggerManager.Debug("apnUserName = {0}", apnUserName);
            LoggerManager.Debug("apnPassword = {0}", apnPassword);
            LoggerManager.Debug("strPin = {0}", strPin);
            LoggerManager.Debug("ipAddress = {0}", ipAddress);
            LoggerManager.Debug("longPort = {0}", usPort);
            LoggerManager.Debug("dtActivationTime = {0}", dtActivationTime);
        }
    }

    public class MetersitDlmsPostProcessUnit : DlmsPostProcessUnit
    {
        public readonly System.Xml.XmlDocument[] docXmlResponses;
        public bool[] monthPresences; //Vedere se serve davvero. Si, si è rivelato necessaario.
        public MetersitDlmsPostProcessUnit(DlmsBaseRequestData Request, System.Xml.XmlDocument[] docXmlResponses, bool[] monthPresences)
            : base(Request, docXmlResponses[0])
        {
            this.docXmlResponses = docXmlResponses;
            this.monthPresences = monthPresences;
        }

        public void dump()
        {
            //Dump delle risposte
            if (docXmlResponses != null)
            {
                System.IO.StringWriter sw;
                XmlTextWriter xmlWriter;
                for (int i = 0; i < docXmlResponses.Length; i++)
                {
                    sw = new System.IO.StringWriter();
                    xmlWriter = new XmlTextWriter(sw);
                    if (docXmlResponses[i] != null)
                    {
                        docXmlResponses[i].WriteTo(xmlWriter);
                        xmlWriter.Flush();
                        LoggerManager.Debug("docXmlResponses[{0}] = {1}", i, sw.ToString());
                    }
                    else
                    {
                        LoggerManager.Debug("docXmlResponses[{0}] = null", i);
                    }
                }
            }
            else
            {
                LoggerManager.Debug("docXmlResponses == null");
            }
            //Dump delle presenze mensili
            if (monthPresences != null)
            {
                for (int i = 0; i < monthPresences.Length; i++)
                {
                    LoggerManager.Debug("monthPresences[{0}] = {1}", i, monthPresences[i]);
                }
            }
            else
            {
                LoggerManager.Debug("monthPresences == null");
            }
        }
    }
}
