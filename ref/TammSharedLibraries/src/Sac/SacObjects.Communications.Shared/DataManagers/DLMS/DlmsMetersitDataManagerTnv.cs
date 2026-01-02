using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    #region DataManager

    public class DlmsMetersitDataManagerTnv : DlmsDataManagerTnv
    {
        static DlmsProfileElement MetersitDay_ProfileElement_V1 = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.LoadProfilePeriod1_2, new CapturedEntityDescriptor[]
            {
                new CapturedEntityDescriptor(OutType.Clock,            OutType.None,     DlmsDataType.OctetString),
                new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g, DlmsDataType.Long64Unsigned,      -3), //litri da passare a mc
            });
        static DlmsProfileElement MetersitDay_ProfileElement_V2 = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.LoadProfilePeriod1_4, new CapturedEntityDescriptor[]
            {
                new CapturedEntityDescriptor(OutType.Clock,            OutType.None,     DlmsDataType.OctetString),
                new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g, DlmsDataType.Long64Unsigned,      -3), //litri da passare a mc
                new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,     DlmsDataType.LongUnsigned),
            });
        public static DlmsProfileElement MetersitDay_ProfileElement_V3 = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
            {
                new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
                new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
                new CapturedEntityDescriptor(OutType.Tot_Vb_g,         OutType.Tot_Vb_g,  DlmsDataType.DoubleLongUnsigned, -3),
                new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned, -3),
            });
        static DlmsProfileElement MetersitHourly_ProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.MetersitHourlyProfile, new CapturedEntityDescriptor[]
            {    //0-0:99.1.2.255 -> 0x0000630102FF -> MetersitHourlyProfile
                new CapturedEntityDescriptor(OutType.Clock,        OutType.None,  DlmsDataType.DoubleLongUnsigned),
                new CapturedEntityDescriptor(OutType.Qb_h,         OutType.Qb_h,  DlmsDataType.Long64Unsigned, -3),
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

        public DlmsMetersitDataManagerTnv(DeviceFirmwareVersion meterVF, bool LLS, bool HourlyProfile, TimeSpan OFG, TimeZoneHelper.Zone Zona, bool DSTenabled)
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
            // Il Metersit ci da il timestamp in ora locale se la versione è O400, 0404 e O421, mentre in 
            // UTC se O401, O403 e O423 e per  release industriali A402, A404 e A408
            // Siccome nell'Autoestrazione lo abbiamo convertito in Remote pensando fosse in UTC
            // nel caso di O400 occorre fare la conversione inversa. Si applica solo al Dbase_Day (dice Metersit)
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
                        return Store_MetersitProprietaryEvents(sr, oResult);
                    case DlmsObjectId.MetersitVtotErrCondCurrVal:
                        return StoreTotVme(sr, oResult);
                    case DlmsObjectId.GSM_Diagnostic:
                        if (attrIDforLog == DlmsAttributeId.Attr2)
                        {
                            //In caso di GSM Diagostic, dipende dall'attributo. Metersit infatti risponde all'attributo 2 con i ClientServerData
                            //mentre all'attributo 6 con il GSM_Diagnostic classico
                            MetersitClientServerDataTnv GsmDiagnostic = ExtractClientServerData(oResult);
                            Store_ClientServerData(GsmDiagnostic, sr);
                            return true;
                        }
                        else
                            return base.StoreObject(sr, oID, attrIDforLog, oResult);

                    default:
                        return base.StoreObject(sr, oID, attrIDforLog, oResult);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception retrieving value for {oID}/{attrIDforLog} - Possible different implementation: {ex.Message}", ex);
            }
            return false;
        }

        protected bool Store_MetersitProprietaryEvents(IStrategyResult sr, object oResult)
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
            DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;
            if (oVector.Length > 0)
            {
                DlmsValueAndType oVectorElement = oVector[0];
                byte[] DateTimeOn = (byte[])oVectorElement.value;

                if (DateTimeOn.Length != 12)
                    return false;
                int year = DateTimeOn[0] * 256 + DateTimeOn[1];
                TimeSpan Frequency = TimeSpan.FromSeconds((uint)oVector[1].value);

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
                LoggerManager.Debug($"ID {sr.IDTLT} - Got AUTOCONNECT: {stringData}");
            }
            else
                LoggerManager.Debug("$ID {sr.IDTLT} - Got no data for AUTOCONNECT");
            return true;
        }

        protected bool StoreTotVme(IStrategyResult sr, object oResult)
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


        protected override void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnitTnv item)
        {
            LoggerManager.Debug($"ID {sIDTLT} - Specific PostProcessUnit for Metersit");
            if (item.GetType() == typeof(MetersitDlmsPostProcessUnitTnv))
            {
                if (item.Request.ObjectId == DlmsObjectId.Dbase_Billing_Period_Schema1)
                {
                    //MeasuresContainer.AddRange(postProcessDFA(sIDTLT, (MetersitDlmsPostProcessUnit)item));
                    List<MeasureDescriptor> lmd = postProcessDFA(sIDTLT, (MetersitDlmsPostProcessUnitTnv)item);
                    //MeasuresContainer.AddRange(lmd);
                    AcquireMeasures(lmd);
                    LoggerManager.Debug($"ID {sIDTLT} - Inserite {lmd.Count} voci speciali");
                }
                else
                {
                    LoggerManager.Warn($"ID {sIDTLT} - Error in DBaseBilling extraction: the MetersitDlmsPostProcessUnit is not the answer to Dbase_Billing_Period_Schema1");
                }
            }
            else
                LoggerManager.Warn("ID {sIDTLT} - Ma che roba è????");
        }

        #region DbaseBilling ====================================================================================================


        /// <summary>
        /// Estrazione dei dati Billing e dei soli Totalizzatori in errore richiesti
        /// </summary>
        /// <param name="sIDTLT"></param>
        /// <param name="ppu"></param>
        /// <returns>Lista misure da usare in seguito per la costruzione delle tabelle</returns>
        private List<MeasureDescriptor> postProcessDFA(string sIDTLT, MetersitDlmsPostProcessUnitTnv ppu)
        {
            List<DateTime> dtBillingTimestamp_R;
            List<MeasureDescriptor> dbaseBillingsComponents;
            //---------------  Prima Parte  --------------------------------------------
            try
            {
                if (!ExtractDbaseBillingFromStruct(ppu.dlmsReceivedDatas[0], ppu.monthPresences, out dbaseBillingsComponents, out dtBillingTimestamp_R))
                    return new List<MeasureDescriptor>();   //TODO ci potrebbe essere qualcosa da ritornare? Se la Billing non ha valori credo sia il caso di riprovare ancora
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sIDTLT} - Exception during extraction of first part of Billing Components: {ex.Message}");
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
                        mdTemp = ExtractErrorTotalizerFromStruct(ppu.dlmsReceivedDatas[i + 1], dtBillingTimestamp_R[i]);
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
                LoggerManager.Debug($"ID {sIDTLT} - Exception during extraction of VtotAl: {ex.Message}");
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
        protected bool ExtractDbaseBillingFromStruct(DlmsReceivedData dlmsReceivedData, bool[] MonthPresent, out List<MeasureDescriptor> Results, out List<DateTime> BillingTimestamps_R)
        {
            if (dlmsReceivedData == null)
            {
                Results = new List<MeasureDescriptor>();
                BillingTimestamps_R = new List<DateTime>();
                return false;
            }
            DlmsProfileElement elemento = new DlmsProfileElement(DataHelper.Period.Billing, DlmsObjectId.Dbase_Billing_Period_Schema1, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,     DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.Tot_Vb_pf,        OutType.DFA,      DlmsDataType.Long64Unsigned,   -3), //litri da passare a mc
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f1,      OutType.DFA,      DlmsDataType.Long64Unsigned,   -3), //         "
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f2,      OutType.DFA,      DlmsDataType.Long64Unsigned,   -3), //         "
                    new CapturedEntityDescriptor(OutType.Tot_Vcor_f3,      OutType.DFA,      DlmsDataType.Long64Unsigned,   -3), //         "
                });
            Results = AutoEstrazione(elemento, dlmsReceivedData);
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
        /// <param name="docResponse">Risposta DlmsReceivedData con il valore cercato</param>
        /// <param name="timestamp">Orario della misura ricavato dalla Billing</param>
        /// <returns>Descrittore della misura</returns>
        protected MeasureDescriptor ExtractErrorTotalizerFromStruct(DlmsReceivedData dlmsReceivedData, DateTime timestamp)
        {
            if (dlmsReceivedData == null)
            {
                return null;
            }
            MeasureDescriptor mdResult = new MeasureDescriptor();

            DlmsValueAndType[] StructNodes = (DlmsValueAndType[])dlmsReceivedData.dlmsValueAndType.value;
            object Valore = null;
            foreach (DlmsValueAndType Tag in StructNodes)
            {
                if (Tag.dlmsDataType == DlmsDataType.Long64Unsigned)
                {
                    Valore = Tag.value;
                    break;
                }
            }

            if (Valore != null)
            {
                mdResult.Check = ValidityCheck.Ok;
                mdResult.Valore = (double)Valore;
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

            if (!vb_pf.Any())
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

        #endregion

        #region Readings validation =============================================================================================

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
                byFailure &= (ushort)(0xFF00 + DlmsUniTsPxxDataManagerTnv.ValidationMask.Mask);
                if ((diag & byFailure) != 0)
                {
                    return ValidityCheck.Invalid;
                }
                return ValidityCheck.Ok;
            }
            return ValidityCheck.SkipSavingForBug;   //Tanto per mettere qlcsa
        }

        #endregion

        #region Elaborazione parametri di comunicazione ========================================================================= 

        public static void Store_ClientServerData(MetersitClientServerDataTnv clientServerData, IStrategyResult sr)
        {
            if (clientServerData != null)
            {
                Store_MetersitGPRSAPN(sr, clientServerData.apn, clientServerData.apnUserName, clientServerData.apnPassword);
                Store_MetersitRiftel(sr, clientServerData.ipAddress, clientServerData.usPort);
            }
            else
                LoggerManager.Error("Error storing MetersitClientServerData because reiceived data is not correct");
        }

        public static MetersitClientServerDataTnv ExtractClientServerData(DlmsReceivedData dlmsReceivedData)
        {
            return ExtractClientServerData(dlmsReceivedData.dlmsValueAndType.value);
        }

        public static MetersitClientServerDataTnv ExtractClientServerData(object gsmDiagnostic)
        {
            MetersitClientServerDataTnv clientServerData = new MetersitClientServerDataTnv();
            DlmsValueAndType _Tmp = new DlmsValueAndType(DlmsDataType.Structure, gsmDiagnostic);
            try
            {
                DlmsValueAndType[] OctetStringTags = _Tmp.SelectNodes(DlmsDataType.OctetString);
                clientServerData.apn = StringByteHelper.ByteArrayToString((byte[])OctetStringTags[0].value);
                clientServerData.apnUserName = StringByteHelper.ByteArrayToString((byte[])OctetStringTags[1].value);
                clientServerData.apnPassword = StringByteHelper.ByteArrayToString((byte[])OctetStringTags[2].value);
                clientServerData.ipAddress = StringByteHelper.ByteArrayToString((byte[])OctetStringTags[3].value);
                clientServerData.strPin = StringByteHelper.ByteArrayToString((byte[])OctetStringTags[4].value);

                DlmsValueAndType Tag = _Tmp.SelectSingleNode(DlmsDataType.Long);
                clientServerData.usPort = (short)Tag.value;

                Tag = _Tmp.SelectSingleNode(DlmsDataType.DateTime);
                DlmsDateTimeValue Dtv = new DlmsDateTimeValue(Tag.value);
                clientServerData.dtActivationTime = Dtv.GetDateTime();
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Eccezione in codifica stringhe: {e.Message}");
                return null;
            }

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

        #endregion Elaborazione parametri di comunicazione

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

        #region Gestione eventi ========================================================================

        protected override void ProcessEventi(IStrategyResult sr)
        {
            byte action;
            byte eventCode;
            ulong eventParam;

            bool bEventiTuttiEsplicitati = true;

            LoggerManager.Debug($"ID {sr.IDTLT} - Retrieved {sr.Events.Count} eventi");
            for (int i = 0; i < sr.Events.Count; i++)
            {
                //Questo non dovrebbe accadere mai
                if (string.IsNullOrEmpty(sr.Events[i].HexEvento) || sr.Events[i].HexEvento.Length < 14)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: indice: {i}, data: {sr.Events[i].DataEvento}, Unknown Hex Event: '{sr.Events[i].HexEvento}'");
                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: indice: {i}, data: {sr.Events[i].DataEvento}, sr.Events[{i}].HexEvento: {sr.Events[i].HexEvento.Substring(12, 2)}");
                    action = CosemHexStringToByte(sr.Events[i].HexEvento.Substring(2, 2));
                    eventCode = CosemHexStringToByte(sr.Events[i].HexEvento.Substring(12, 2));
                    eventParam = CosemHexStringToUlong(sr.Events[i].HexEvento.Substring(4, 8));

                    //In base allo statusChange devo modificare l'hex dell'evento
                    bEventiTuttiEsplicitati &= UpdateEventDescription(sr.Events[i], eventCode, eventParam, action);
                }
            }

            if (bEventiTuttiEsplicitati)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - All events described");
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

        #endregion Gestione eventi
    }

    #endregion DataManager


    public class MetersitClientServerDataTnv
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

        public override string ToString()
        {
            return $"apn: {apn} | apnUserName:{apnUserName} | apnPassword: {apnPassword} | strPin: {strPin} | ipAddress: {ipAddress} | longPort: {usPort} | dtActivationTime: {dtActivationTime}";
        }
    }

    public class MetersitDlmsPostProcessUnitTnv : DlmsPostProcessUnitTnv
    {
        public readonly DlmsReceivedData[] dlmsReceivedDatas;
        public bool[] monthPresences; //Vedere se serve davvero. Si, si è rivelato necessario.
        public MetersitDlmsPostProcessUnitTnv(DlmsBaseRequestData Request, DlmsReceivedData[] dlmsReceivedDatas, bool[] monthPresences)
            : base(Request, dlmsReceivedDatas[0])
        {
            this.dlmsReceivedDatas = dlmsReceivedDatas;
            this.monthPresences = monthPresences;
        }

        ////NOTA: Per ora mai utilizzato
        //public void Dump()
        //{
        //    //Dump delle risposte
        //    if (dlmsReceivedDatas != null)
        //    {
        //        for (int i = 0; i < dlmsReceivedDatas.Length; i++)
        //        {
        //            if (dlmsReceivedDatas[i] != null)
        //            {
        //                LoggerManager.Debug($"dlmsReceivedDatas[{i}]: {dlmsReceivedDatas[i]}");
        //            }
        //            else
        //            {
        //                LoggerManager.Debug($"dlmsReceivedDatas[{i}] = null");
        //            }
        //        }
        //    }
        //    else
        //    {
        //        LoggerManager.Debug("The array dlmsReceivedDatas is null");
        //    }
        //    //Dump delle presenze mensili
        //    if (monthPresences != null)
        //    {
        //        for (int i = 0; i < monthPresences.Length; i++)
        //        {
        //            LoggerManager.Debug($"monthPresences[{i}]: {monthPresences[i]}");
        //        }
        //    }
        //    else
        //    {
        //        LoggerManager.Debug("The array monthPresences is null");
        //    }
        //}
    }
}


