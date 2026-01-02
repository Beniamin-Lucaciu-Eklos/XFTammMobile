using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Gm3ObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public abstract class DpTableStorer
    {
        protected readonly int ofgc;
        protected readonly TimeZoneHelper timeZoneHelper;

        protected readonly PlumDeviceType plumDeviceType;
        protected DpTableIndex dpTableIndex;

        public DpTableStorer(PlumDeviceType plumDeviceType, int ofgc, TimeZoneHelper timeZoneHelper)
        {
            this.plumDeviceType = plumDeviceType;
            this.ofgc = ofgc;

            this.timeZoneHelper = timeZoneHelper;
        }


        #region Metodi di Store

        /// <summary>
        /// Metodo che effettua lo store di tutti i valori ottenibili dalla DP Table
        /// </summary>
        /// <param name="sr">IStrategyResult in cui salvare i valori</param>
        /// <returns></returns>
        public virtual bool StoreValues(IStrategyResult sr)
        {
            DpTableValue[] dpTableValues = ((Gm3ExtraInfo)sr.InternalInfo).DpTableValueList.ToArray();

            bool Result = StoreClockDisplacement(dpTableValues, sr);
            Result &= StoreSacReference(dpTableValues, sr);
            Result &= StoreApn(dpTableValues, sr);
            Result &= StoreBatteries(dpTableValues, sr);
            Result &= StoreImp(dpTableValues, sr);
            Result &= StoreVF(dpTableValues, sr);
            Result &= StoreCSQ(dpTableValues, sr);
            Result &= StoreInstantTotalizers(dpTableValues, sr);

            return Result;
        }

        /// <summary>
        /// Estrae e salva in Sr i totalizzatori istantenei.
        /// </summary>
        /// <param name="dpTableValues"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        /// <remarks>Nel base (per gli addOn) salva nelle InnerResult</remarks>
        protected virtual bool StoreInstantTotalizers(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            return StoreInnerResults(dpTableValues, sr);
        }

        /// <summary>
        /// Effettua lo store dei valori che devono andare nelle InnerResults, ovvero le misure ricavate dalla chiamata
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">IStrategyResult dell'Add-on</param>
        /// <returns>True se effettua lo store correttamente, false altrimenti</returns>
        private bool StoreInnerResults(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            (string SN1, string SN2) = GetSerialNumbers(sr);

            bool Result = StoreTotVb(dpTableValues, sr, SN1, SN2);
            Result &= StoreTotBilling(dpTableValues, sr, SN1, SN2);

            return Result;
        }

        /// <summary>
        /// Effettua lo store della versione FW nel formato xx/yy
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">IStrategyResult</param>
        /// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        private bool StoreVF(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            DpTableValue dpTableValuePv = GetDpTableValue(dpTableValues, Gm3ObjectId.ProgramVersion);
            DpTableValue dpTableValueBv = GetDpTableValue(dpTableValues, Gm3ObjectId.BootLoaderVersion);

            string pv = string.Empty;
            if (dpTableValuePv != null)
                pv = (string)dpTableValuePv.ExtractedObject;

            string bv = string.Empty;
            if (dpTableValueBv != null)
                bv = (string)dpTableValueBv.ExtractedObject;

            sr.MeterInfo.VF = $"{pv}/{bv}";

            //Se la concatenazione di ProgramVersion e BootLoader eccede i 25 caratteri
            //di spazio diponibili nella tabella, allora metto solo la ProgramVersion.
            if (sr.MeterInfo.VF.Length > 25)
            {
                sr.MeterInfo.VF = pv;
                //Se anche la programVersion è troppo lunga la taglio.
                if (sr.MeterInfo.VF.Length > 25)
                    sr.MeterInfo.VF = sr.MeterInfo.VF.Substring(0, 25);
            }

            return true;
        }


        /// <summary>
        /// Effettua lo store di APN e PIN della sim
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">IStrategyResult</param>
        /// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        protected virtual bool StoreApn(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            DpTableValue dpTableValueApn = GetDpTableValue(dpTableValues, Gm3ObjectId.Apn);
            DpTableValue dpTableValuePin = GetDpTableValue(dpTableValues, Gm3ObjectId.Pin);

            try
            {
                sr.CurrentDeviceConfiguration.SimData = new SIMDataGroup();

                if (dpTableValueApn != null)
                    sr.CurrentDeviceConfiguration.SimData.APN = (string)dpTableValueApn.ExtractedObject;
                if (dpTableValuePin != null)
                    sr.CurrentDeviceConfiguration.SimData.PIN = (string)dpTableValuePin.ExtractedObject;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error storing APN/PIN from DP Table for device {plumDeviceType}: {e}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Effettua lo store del CSQ (signal level).
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">IStrategyResult</param>
        /// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        private bool StoreCSQ(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            DpTableValue dpTableValue = GetDpTableValue(dpTableValues, Gm3ObjectId.CSQ);
            if (dpTableValue == null)
                return false;

            try
            {
                ushort CSQ = (ushort)dpTableValue.ExtractedObject;
                sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertCSQ((byte)CSQ);
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error storing CSQ from DP Table for device {plumDeviceType} at index {dpTableValue.DpTableEntry.IndexField}: {e}");
                return false;
            }

            return true;
        }


        /////// <summary>
        /////// Effettua lo store del livello della batteria.
        /////// </summary>
        /////// <param name="dpTableValues">DP Table values</param>
        /////// <param name="sr">IStrategyResult</param>
        /////// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        ////private bool StoreBatteries(DpTableValue[] dpTableValues, IStrategyResult sr)
        ////{
        ////    DpTableValue dpTableValueBl = GetDpTableValue(dpTableValues, Gm3ObjectId.BatteryLevel);
        ////    DpTableValue dpTableValueBc = GetDpTableValue(dpTableValues, Gm3ObjectId.BatteryCounter);

        ////    try
        ////    {
        ////        //TODO: Trasformare in ore di utilizzo rimanenti. Dovremmo sapere la durata stimata
        ////        //Il BatteryLevel sta su un byte
        ////        //Il counter su 4

        ////        if (dpTableValueBl != null)
        ////            sr.MeterInfo.BatteryModem = (byte)dpTableValueBl.ExtractedObject;
        ////        if (dpTableValueBc != null)
        ////            sr.MeterInfo.BatteryDataLogger = (uint)dpTableValueBc.ExtractedObject;

        ////        return true;
        ////    }
        ////    catch (Exception e)
        ////    {
        ////        LoggerManager.Warn($"Error storing BatteryLevel/BatteryCounter from DP Table for device {plumDeviceType} at index {dpTableValueBl.DpTableEntry.IndexField}/{dpTableValueBc.DpTableEntry.IndexField}: {e}");
        ////        return false;
        ////    }
        ////}
        ///

        /// <summary>
        /// Effettua lo store del livello della batteria.
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">StrategyResult</param>
        /// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        private bool StoreBatteries(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            DpTableValue dpTableValueBl = GetDpTableValue(dpTableValues, Gm3ObjectId.BatteryLevel);
            DpTableValue dpTableValueMbl = GetDpTableValue(dpTableValues, Gm3ObjectId.ModemBatteryLevel);

            try
            {
                if (dpTableValueBl != null)
                    sr.MeterInfo.BatteryDataLogger = RemainingHoursFromBatteryLevel(dpTableValueBl, 12);

                if (dpTableValueMbl != null)
                    sr.MeterInfo.BatteryModem = RemainingHoursFromBatteryLevel(dpTableValueMbl, 12);

                return true;
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Error storing BatteryLevel/BatteryCounter from DP Table for device {plumDeviceType} at index {dpTableValueBl.DpTableEntry.IndexField}/{dpTableValueMbl.DpTableEntry.IndexField}: {e}");
                return false;
            }
        }

        private double RemainingHoursFromBatteryLevel(DpTableValue dpTableValueBl, double totalLifeYears)
        {
            byte bBatteryLevel = (byte)dpTableValueBl.ExtractedObject;

            //Calcolo il numero di anni rimanenti
            //double bRemainingYears = totalLifeYears * ((double)Math.Max(0, 100 - bBatteryLevel) / (double)100);
            double bRemainingYears = totalLifeYears * ((double)bBatteryLevel / (double)100);

            //Calcolo il numero di ore rimanenti
            double bRemainingHours = bRemainingYears * 8760;
            return Math.Round(bRemainingHours);
        }

        /// <summary>
        /// Effettua lo store dei riferimenti del SAC (IP:porta), prelevando dalla DP table, all'indice passatogli.
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">IStrategyResult</param>
        /// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        private bool StoreSacReference(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            DpTableValue dpTableValue = GetDpTableValue(dpTableValues, Gm3ObjectId.SacReference);
            if (dpTableValue == null)
                return false;

            try
            {
                string RefString = Encoding.UTF8.GetString(dpTableValue.Field);

                SACReferenceGroup RefGroup = new SACReferenceGroup();
                RefGroup.Entries.Add(new SACReferenceGroupEntry
                {
                    IP = RefString.Split(':')[0],
                    Porta = RefString.Split(':')[1]
                });

                sr.CurrentDeviceConfiguration.SacReferences = RefGroup;

                return true;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error storing SacReference from DP Table for device {plumDeviceType} at index {dpTableValue.DpTableEntry.IndexField}: {e}");
                return false;
            }
        }

        /// <summary>
        /// Effettua lo store del clock, prelevando dalla DP table, all'indice passatogli.
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="clockIndex">Indice del campo clock</param>
        /// <param name="sr">IStrategyResult</param>
        /// <returns>True se effettua correttamente lo store, false altriementi.</returns>
        private bool StoreClockDisplacement(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            DpTableValue dpTableValue = GetDpTableValue(dpTableValues, Gm3ObjectId.DateTime);
            if (dpTableValue == null)
                return false;

            try
            {
                //Prendo il clock all'indice indicato
                //Formato del tipo: 2017.03.29 07:51:04 Wed
                //Andrà convertito in qualche modo????
                if (!GetDateTime(dpTableValue, out DateTime ReportedTimestamp))
                    return false;

                //Converto da orario del meter ad orario del luogo dove si trova il meter.
                //In questo caso coincidono e la conversione non fa nulla
                ReportedTimestamp = timeZoneHelper.ConvertDeviceToRemoteTime(ReportedTimestamp);
                DateTime remoteNow = timeZoneHelper.ConvertLocalToRemoteTime(DateTime.Now);

                //Calcolo e store della differenza
                TimeSpan TimeDifference = ReportedTimestamp - remoteNow;
                sr.MeterInfo.ClockDisplacement = TimeDifference.TotalSeconds;

                sr.InternalInfo.clockValue = new ClockValue();
                sr.InternalInfo.clockValue.When = ReportedTimestamp;
                sr.InternalInfo.clockValue.IsLegal = ReportedTimestamp.IsDaylightSavingTime();
                sr.InternalInfo.clockValue.Gmt = timeZoneHelper.TMZ; //Metto il TMZ del device. Preso da anagrafica
                return true;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error storing ClockDisplacement from DP Table for device {plumDeviceType} at index {dpTableValue.DpTableEntry.IndexField}: {e}");
                return false;
            }
        }

        /// <summary>
        /// Effettua lo store dei Totalizzatori di fine periodo, nelle InnerResult dei meter, prelevando totalizzatore e timestamp e salvando una meter reading
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">IStrategyResult</param>
        /// <param name="sn1">SerialNumber del Meter 1</param>
        /// <param name="sn2">SerialNumber del Meter 2</param>
        /// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        private bool StoreTotBilling(DpTableValue[] dpTableValues, IStrategyResult sr, string sn1, string sn2)
        {
            DpTableValue dpTableValueTime = GetDpTableValue(dpTableValues, Gm3ObjectId.TotBilling1Time);

            //Se mi manca il DateTime non salvo nessuno dei due billing ed esco con false
            if (dpTableValueTime == null)
                return false;

            DpTableValue dpTableValueTotBilling1 = GetDpTableValue(dpTableValues, Gm3ObjectId.TotBilling1);
            DpTableValue dpTableValueTotBilling2 = GetDpTableValue(dpTableValues, Gm3ObjectId.TotBilling2);

            //Se mi mancano tutti e due i billing esco con false
            if (dpTableValueTotBilling1 == null && dpTableValueTotBilling2 == null)
                return false;

            try
            {
                //Prendo il "Time billing period" di indice timestampIndex
                //2017.03.29 07:51:04 Wed
                if (!GetDateTime(dpTableValueTime, out DateTime TimeStamp))
                    return false;

                //Converto da orario del meter ad orario del luogo dove si trova il meter.
                //In questo caso coincidono e la conversione non fa nulla
                TimeStamp = timeZoneHelper.ConvertDeviceToRemoteTime(TimeStamp);

                //prendo il totalizzatore di fine periodo 1 (solo se è presente il serial number del meter, altrimenti non ha senso)
                if (!string.IsNullOrEmpty(sn1) && dpTableValueTotBilling1 != null)
                {
                    MeterReading Mr = GetMeterReading(dpTableValueTotBilling1, OutType.Tot_Vb_pf, TimeStamp);
                    sr.InnerResultsAdapter.AddInnerResultMeterReading(sn1, sr.CommunicationStartTime, Mr);
                }

                //prendo il totalizzatore di fine periodo 2 (solo se è presente il serial number del meter, altrimenti non ha senso)
                if (!string.IsNullOrEmpty(sn2) && dpTableValueTotBilling2 != null)
                {
                    MeterReading Mr = GetMeterReading(dpTableValueTotBilling2, OutType.Tot_Vb_pf, TimeStamp);
                    sr.InnerResultsAdapter.AddInnerResultMeterReading(sn2, sr.CommunicationStartTime, Mr);
                }

                return true;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error storing TotBilling1/TotBilling2/Timestamp from DP Table for device {plumDeviceType} at index {dpTableValueTotBilling1?.DpTableEntry?.IndexField}/{dpTableValueTotBilling2?.DpTableEntry?.IndexField}/{dpTableValueTime.DpTableEntry?.IndexField}: {e}");
                return false;
            }
        }

        /// <summary>
        /// Effettua lo store dei Totalizzatori, nelle InnerResult dei meter, prelevando totalizzatore e timestamp e salvando una meter reading
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">IStrategyResult</param>
        /// <param name="sn1">SerialNumber del Meter 1</param>
        /// <param name="sn2">SerialNumber del Meter 2</param>
        /// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        protected bool StoreTotVb(DpTableValue[] dpTableValues, IStrategyResult sr, string sn1, string sn2)
        {
            DpTableValue dpTableValueTime = GetDpTableValue(dpTableValues, Gm3ObjectId.DateTime);

            //Se mi manca il DateTime non salvo nessuno dei due billing ed esco con false
            if (dpTableValueTime == null)
                return false;

            DpTableValue dpTableValueTot1 = GetDpTableValue(dpTableValues, Gm3ObjectId.Tot1);
            DpTableValue dpTableValueTot2 = GetDpTableValue(dpTableValues, Gm3ObjectId.Tot2);

            //Se mi mancano tutti e due esco con false
            if (dpTableValueTot1 == null && dpTableValueTot2 == null)
                return false;

            try
            {
                //Prendo la data che ha il seguente formato:
                //2017.03.29 07:51:04 Wed
                if (!GetDateTime(dpTableValueTime, out DateTime dateTime))
                    return false;

                //Converto da orario del meter ad orario del luogo dove si trova il meter.
                //In questo caso coincidono e la conversione non fa nulla
                dateTime = timeZoneHelper.ConvertDeviceToRemoteTime(dateTime);

                //prendo il totalizzatore 1 (solo se è presente il serial number del meter, altrimenti non ha senso)
                if (!string.IsNullOrEmpty(sn1) && dpTableValueTot1 != null)
                {
                    MeterReading Mr = GetMeterReading(dpTableValueTot1, OutType.Tot_Vb, dateTime);
                    sr.InnerResultsAdapter.AddInnerResultMeterReading(sn1, sr.CommunicationStartTime, Mr);
                }

                //prendo il totalizzatore 2 (solo se è presente il serial number del meter, altrimenti non ha senso)
                if (!string.IsNullOrEmpty(sn2) && dpTableValueTot2 != null)
                {
                    MeterReading Mr = GetMeterReading(dpTableValueTot2, OutType.Tot_Vb, dateTime);
                    sr.InnerResultsAdapter.AddInnerResultMeterReading(sn2, sr.CommunicationStartTime, Mr);
                }

                return true;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error storing Totalizer1/Totalizer2/Timestamp from DP Table for device {plumDeviceType} at index {dpTableValueTot1?.DpTableEntry?.IndexField}/{dpTableValueTot2?.DpTableEntry?.IndexField}/{dpTableValueTime.DpTableEntry?.IndexField}: {e}");
                return false;
            }
        }


        /// <summary>
        /// Effettua lo store del Totalizzatore istantaneo, prelevando totalizzatore e timestamp e salvando una meter reading
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">IStrategyResult</param>
        /// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        private bool StoreImp(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            DpTableValue dpTableValueImp = GetDpTableValue(dpTableValues, Gm3ObjectId.ImpLF);
            DpTableValue dpTableValueImp2 = GetDpTableValue(dpTableValues, Gm3ObjectId.ImpLF2);

            try
            {
                double? ImpLF = null;
                double? ImpLF2 = null;

                if (dpTableValueImp != null)
                {
                    ImpLF = (uint)dpTableValueImp.ExtractedObject;
                    double Multiplier = GetMultiplierForImpLF(dpTableValueImp.DpTableEntry.Description);
                    ImpLF *= Multiplier;
                }

                if (dpTableValueImp2 != null)
                {
                    ImpLF2 = (uint)dpTableValueImp2.ExtractedObject;
                    double Multiplier = GetMultiplierForImpLF(dpTableValueImp2.DpTableEntry.Description);
                    ImpLF *= Multiplier;
                }

                if (sr.CurrentDeviceConfiguration is GasMeterConfiguration gmc)
                {
                    if (gmc.ConfigParameters == null)
                        gmc.ConfigParameters = new ConfigParametersGroup();

                    gmc.ConfigParameters.Imp_Vm = ImpLF;
                    gmc.ConfigParameters.Imp_Vbs = ImpLF2;
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error storing ImpLF/ImpLF2 from DP Table for device {plumDeviceType} at index {dpTableValueImp?.DpTableEntry?.IndexInTable}/{dpTableValueImp2?.DpTableEntry?.IndexInTable}: {e}");
                return false;
            }
        }

        private double GetMultiplierForImpLF(string description)
        {
            //Sono dm3, devo dividere per 1000
            if (description.Contains("dm3"))
                return Math.Pow(10, -3);
            else
                return 1;
        }


        #region Registered Data

        public bool StoreRegisteredValuesValues(IStrategyResult sr)
        {
            if (!((Gm3ExtraInfo)sr.InternalInfo).DpTableValueList.Any())
            {
                //Se siamo qui abbiamo un problema: il meter ha mandato i registered data (ad esempio una curva dei valori dV1) ma se non ho la DP Table, come
                //faccio a capire quale è il serial number del meter a cui corrispondono i dati in dV1???
                //==> Capire il prima possibile se è possibile che vengano mandati i registered data senza la DP Table
                LoggerManager.Warn($"ID {sr.IDTLT} - Il meter ha mandato dei registered data, ma non i valori della DP Table.");
                return false;
            }

            //Qui eventualmente posso fare il merge dei vari samplesGroup.
            //Se, come nell'esempio, ho tre samplesGroup relativi allo stesso oggetto ed allo stesso periodo di campionamento
            //potrei tentare di concatenarli.
            //Per farlo potrei usare il sampleIndex: ossia Indice del campione nella memoria dell'apparato, ma potrebbe essere 
            //soggetto ad overflow quindi conviene usare la data.

            bool stored = true;
            foreach (RegisteredSamplesGroup registeredSamplesGroup in ((Gm3ExtraInfo)sr.InternalInfo).RegisteredSamplesGroups)
                stored &= StoreRegisteredSamplesGroup(registeredSamplesGroup, sr);
            return stored;
        }

        /// <summary>
        /// Effettua lo store di un gruppo di campioni di RegisteredData. Sulla base del tipo di campione, vengono salvati come Readings o come Traces
        /// </summary>
        /// <param name="registeredSamplesGroup">Gruppo di Samples inviati dal dispositivo</param>
        /// <param name="sr">IStrategyResult in cui salvare</param>
        /// <returns>True se i samples vengono salvati correttamente</returns>
        protected virtual bool StoreRegisteredSamplesGroup(RegisteredSamplesGroup registeredSamplesGroup, IStrategyResult sr)
        {
            if (registeredSamplesGroup.DpTableValues.Count == 0)
                return true;

            DpTableEntry dpTableEntry = registeredSamplesGroup.DpTableValues[0].DpTableEntry;

            //Estraggo i numeri seriali dai valori della DP Table.
            //Se sono qui sicuramente la DP Table è popolata
            (string Sn1, string Sn2) = GetSerialNumbers(sr);

            //Estraggo l'oggetto a cui fanno riferimento i RegisteredData
            Gm3ObjectId Id = dpTableIndex.GetObjectIdFor(dpTableEntry.IndexInTable);

            //Sulla base dell'oggetto, decido se salvare come Trace, oppure come singole Readings
            switch (Id)
            {
                case Gm3ObjectId.Tot1:
                    return ExtractSampleGroupAsReadings(registeredSamplesGroup, sr, Sn1);
                case Gm3ObjectId.Tot2:
                    return ExtractSampleGroupAsReadings(registeredSamplesGroup, sr, Sn2);
                case Gm3ObjectId.dV1:
                    return ExtractSampleGroupAsTrace(registeredSamplesGroup, sr, Sn1);
                case Gm3ObjectId.dV2:
                    return ExtractSampleGroupAsTrace(registeredSamplesGroup, sr, Sn2);
                default:
                    break;
            }

            return true;
        }

        /// <summary>
        /// Estrae dei Samples trattandoli come singoli MeasureDescriptor, per provare a comporre una Trace. Vengono salvati temporaneamente nelle ExtraInfo
        /// </summary>
        /// <param name="registeredSamplesGroup">Gruppo di Samples da estrarre come MeasureDescriptors</param>
        /// <param name="sr">IStrategyResult in cui memorizzare i campioni</param>
        /// <param name="serialNumber">IDTLT del meter che ha generato i campioni</param>
        /// <returns></returns>
        private bool ExtractSampleGroupAsTrace(RegisteredSamplesGroup registeredSamplesGroup, IStrategyResult sr, string serialNumber)
        {
            //Se non ho un serial number, è inutile estrarre
            if (string.IsNullOrEmpty(serialNumber))
                return false;

            //Per utilizzare DataRetention dovremmo essere nel datamanager. Si mettono i MeasureDescriptor nelle InternalInfo.
            //Il DataManager potrà estrarli da lì, quindi prendo la lista associata al SerialNumber 
            List<MeasureDescriptor> MdList = ((Gm3ExtraInfo)sr.InternalInfo).MeasureDescriptorsForDataRetention.GetOrCreateWithLock(serialNumber);

            //Timestamp di partenza della curva. Relativo solo al primo campione
            DateTime TimeStamp = registeredSamplesGroup.TimeStamp;

            foreach (DpTableValue DpTableValue in registeredSamplesGroup.DpTableValues)
            {
                double Value = (double)(float)DpTableValue.ExtractedObject;

                //Il campo "index" indica la potenza usata nella unità di misura:
                //Dalla documentazione leggo che:
                //"3, when unit is Pa, and value is given in kPa"
                //Quindi se io ho index pari a 3 ed unità di misura pari a m3
                //vuol dire che il valore è espresso in migliaia di m3 e quindi, visto che il SAC
                //deve emettere i valori in metri cubi devo MOLTIPLICARE il valore dato per 1000
                int multiplier = GetMultiplier(DpTableValue.DpTableEntry.IndexField, DpTableValue.DpTableEntry.MeterUnit);
                Value *= multiplier;

                //NOTA: l'OutType è sempre Q, perchè se sto leggendo dei dV1 o dv2, sono consumi
                //Quale Q_ sia, va decido sulla base del periodo di campionamento. (per ora non gestito, si assume = 60)
                //Scelgo l'outType in base allo status
                DataOrigin Origin = GetDataOriginFromStatus(DpTableValue.Status);
                OutType PhysicalQuantity = OutType.Qb_h;
                if (Origin == DataOrigin.Measured || Origin == DataOrigin.MeasuredUnderAlarm)
                    PhysicalQuantity = OutType.Qm_1h;

                ValidityCheck Check = GetValidityCheckFromStatus(DpTableValue.Status);

                MeasureDescriptor Md = new MeasureDescriptor
                {
                    Check = Check,
                    FirstTimeRead = DateTime.Now,
                    Timestamp_R = TimeStamp,
                    Grandezza = PhysicalQuantity,
                    Valore = Value
                };

                //Aggiungiamo nelle InternalInfo
                MdList.Add(Md);

                //Aggiornamento del timestamp per la creazione del prossimo MeasureDescriptor
                TimeStamp = TimeStamp.AddMinutes(registeredSamplesGroup.SamplingPeriod);
            }

            return true;
        }

        /// <summary>
        /// Estrae dei Samples trattandoli come Readings. Vengono salvati direttamente nelle InnerResults
        /// </summary>
        /// <param name="registeredSamplesGroup">Gruppo di Samples da estrarre come Readings</param>
        /// <param name="sr">IStrategyResult in cui memorizzare i campioni</param>
        /// <param name="serialNumber">IDTLT del meter che ha generato i campioni</param>
        /// <returns></returns>
        private bool ExtractSampleGroupAsReadings(RegisteredSamplesGroup registeredSamplesGroup, IStrategyResult sr, string serialNumber)
        {
            //Se non ho un serial number, è inutile estrarre
            if (string.IsNullOrEmpty(serialNumber))
                return false;

            DateTime timeStamp = registeredSamplesGroup.TimeStamp;

            foreach (DpTableValue dpTableValue in registeredSamplesGroup.DpTableValues)
            {
                Double value = (double)dpTableValue.ExtractedObject;

                //Il campo "index" indica la potenza usata nella unità di misura:
                //Dalla documentazione leggo che:
                //"3, when unit is Pa, and value is given in kPa"
                //Quindi se io ho index pari a 3 ed unità di misura pari a m3
                //vuol dire che il valore è espresso in migliaia di m3 e quindi, visto che il SAC
                //deve emettere i valori in metri cubi devo MOLTIPLICARE il valore dato per 1000
                int multiplier = GetMultiplier(dpTableValue.DpTableEntry.IndexField, dpTableValue.DpTableEntry.MeterUnit);
                value *= multiplier;

                //Scelgo l'outType
                DataOrigin Origin = GetDataOriginFromStatus(dpTableValue.Status);
                OutType physicalQuantity = OutType.Tot_Vb_h;
                if (Origin == DataOrigin.Measured)
                    physicalQuantity = OutType.Tot_Vm_h;
                else if (Origin == DataOrigin.MeasuredUnderAlarm)
                    physicalQuantity = OutType.Tot_Vme_h;

                ValidityCheck check = GetValidityCheckFromStatus(dpTableValue.Status);

                MeterReading Mr = new MeterReading
                {
                    PhysicalQuantity = physicalQuantity,
                    Value = value,
                    Check = check,
                    Timestamp = timeStamp,
                };

                sr.InnerResultsAdapter.AddInnerResultMeterReading(serialNumber, sr.CommunicationStartTime, Mr);

                timeStamp = timeStamp.AddMinutes(registeredSamplesGroup.SamplingPeriod);
            }

            return true;
        }

        #endregion Registered Data


        #endregion  Metodi di Store


        #region Metodi di appoggio alle store


        protected DpTableValue GetDpTableValue(DpTableValue[] dpTableValues, Gm3ObjectId objId)
        {
            int index = dpTableIndex.GetTableIndexFor(objId);
            return dpTableValues.FirstOrDefault(dptv => dptv.DpTableEntry.IndexInTable == index);
        }


        //private DpTableValue GetDpTableValueFromIndex(DpTableValue[] dpTableValues, int index)
        //{
        //    return dpTableValues.FirstOrDefault(dptv => dptv.DpTableEntry.IndexInTable == index);
        //}

        /// <summary>
        /// Estrae i SerialNumber dei meter dell'Add-on che sta chiamando
        /// </summary>
        /// <param name="dpTableValues"></param>
        /// <returns>I due SerialNumber se sono popolati, stringhe vuote altrimenti</returns>
        public (string, string) GetSerialNumbers(IStrategyResult sr)
        {
            string Sn1 = string.Empty;
            string Sn2 = string.Empty;
            try
            {
                //Estrazione del primo SerialNumber: Se è già popolato, non lo estarggo.
                if (!string.IsNullOrEmpty(((Gm3ExtraInfo)sr.InternalInfo).SerialNumber1))
                    Sn1 = ((Gm3ExtraInfo)sr.InternalInfo).SerialNumber1;
                else
                {
                    //Se non lo è, provo a ricavarlo dalla DPTable
                    DpTableValue[] dpTableValues = ((Gm3ExtraInfo)sr.InternalInfo).DpTableValueList.ToArray();
                    DpTableValue dpTableValueSn1 = GetDpTableValue(dpTableValues, Gm3ObjectId.SerialNumber1);
                    if (dpTableValueSn1 == null)
                        Sn1 = string.Empty;
                    else
                        Sn1 = Encoding.UTF8.GetString(dpTableValueSn1.Field);
                }

                //Estrazione del secondo SerialNumber: Se è già popolato, non lo estarggo.
                if (!string.IsNullOrEmpty(((Gm3ExtraInfo)sr.InternalInfo).SerialNumber2))
                    Sn2 = ((Gm3ExtraInfo)sr.InternalInfo).SerialNumber2;
                else
                {
                    //Se non lo è, provo a ricavarlo dalla DPTable
                    DpTableValue[] dpTableValues = ((Gm3ExtraInfo)sr.InternalInfo).DpTableValueList.ToArray();
                    DpTableValue dpTableValueSn2 = GetDpTableValue(dpTableValues, Gm3ObjectId.SerialNumber2);
                    if (dpTableValueSn2 == null)
                        Sn2 = string.Empty;
                    else
                        Sn2 = Encoding.UTF8.GetString(dpTableValueSn2.Field);
                }

                //////SOLO PER DEBUG: LEVARE
                ////if (Sn1 == "-----")
                ////    Sn1 = "METER_FAKE001";
                ////if (Sn2 == "-----")
                ////    Sn2 = "METER_FAKE002";

                //Prima di ritornare, memorizzo in ExtraInfo
                ((Gm3ExtraInfo)sr.InternalInfo).SerialNumber1 = Sn1;
                ((Gm3ExtraInfo)sr.InternalInfo).SerialNumber2 = Sn2;
                return (Sn1, Sn2);
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error storing SN1/SN2 from DP Table for device {plumDeviceType}: {e}");
                return (string.Empty, string.Empty);
                //////DEBUG
                ////return ("METER_FAKE001", "METER_FAKE002");
            }
        }


        /// <summary>
        /// Ritorna il moltiplicatore da applicare al valore del totalizzatore
        /// </summary>
        /// <param name="indexField"></param>
        /// <param name="meterUnit"></param>
        /// <returns></returns>
        public static int GetMultiplier(byte indexField, string meterUnit)
        {
            //Se la unità di misura è dm3 ed index è uguale ad 1 allora vuol dire che il valore è espresso 
            //in decimetri cubi, per riportarlo a metri cubi devo DIVIDERE per 1000.
            //Perciò diminuisco index di 3
            if (meterUnit.ToLower().Equals("dm3"))
                indexField -= 3;
            return (int)Math.Pow(10, indexField);
        }

        /// <summary>
        /// Sulla base dello stato del campione, estrae il il ValidityCheck
        /// </summary>
        /// <param name="status">Stato del campione</param>
        /// <returns></returns>
        protected ValidityCheck GetValidityCheckFromStatus(byte status)
        {
            //verifico che sia alto uno dei bytes b1, b2, b5
            if ((status & 0x26) > 0)
                return ValidityCheck.Invalid;

            return ValidityCheck.Ok;
        }

        /// <summary>
        /// Sulla base dello stato, ritorna il tipo di misura (misurata, calcolata, in errore)
        /// </summary>
        /// <param name="status">Stato del campione</param>
        /// <returns></returns>
        public static DataOrigin GetDataOriginFromStatus(byte status)
        {
            //b0 Parameter as a result of measurement
            //b1 Parameter as a result of measurement, exceeded range – process alarm
            //b2 Parameter as a result of measurement, exceeded range – system alarm

            //verifico che sia alto b1
            if ((status & 0x01) > 0)
                return DataOrigin.Measured;

            if ((status & 0x02) > 0 || (status & 0x04) > 0)
                return DataOrigin.MeasuredUnderAlarm;

            return DataOrigin.Calculated;
        }

        protected MeterReading GetMeterReading(DpTableValue dpTableValue, OutType outType, DateTime timestamp)
        {
            double Totalizer = (double)dpTableValue.ExtractedObject;
            int Multiplier = GetMultiplier(dpTableValue.DpTableEntry.IndexField, dpTableValue.DpTableEntry.MeterUnit);
            Totalizer = Totalizer * Multiplier;
            ValidityCheck Validity = GetValidityCheckFromStatus(dpTableValue.Status);

            MeterReading mr = new MeterReading()
            {
                PhysicalQuantity = outType,
                Value = Totalizer,
                Check = Validity,
                Timestamp = timestamp,
            };

            return mr;
        }

        protected virtual bool GetDateTime(DpTableValue dpTableValue, out DateTime dt)
        {
            //La data è una stringa ed ha il seguente formato:
            //2017.03.29 07:51:04 Wed
            string dateStr = ((string)dpTableValue.ExtractedObject);
            string[] dateValues = dateStr.Split(new char[] { '.', ' ', ':' });

            dt = DateTime.MinValue;
            try
            {
                dt = new DateTime(int.Parse(dateValues[0]), int.Parse(dateValues[1]), int.Parse(dateValues[2]),
                    int.Parse(dateValues[3]), int.Parse(dateValues[4]), int.Parse(dateValues[5]));
            }
            catch (Exception)
            {
                return false;
            }
            return true;
        }

        #endregion Metodi di appoggio alle store


        public enum DataOrigin
        {
            Measured,
            MeasuredUnderAlarm,
            Calculated,
        }

    }
}
