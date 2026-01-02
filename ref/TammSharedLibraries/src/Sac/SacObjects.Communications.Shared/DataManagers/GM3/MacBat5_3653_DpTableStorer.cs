using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers.GM3;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Gm3ObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class MacBat5_3653_DpTableStorer : DpTableStorer
    {
        public MacBat5_3653_DpTableStorer(PlumDeviceType plumDeviceType, int ofgc, TimeZoneHelper timeZoneHelper) :
            base(plumDeviceType, ofgc, timeZoneHelper)
        {
            dpTableIndex = new MacBat5_3653_DpTableIndex();
        }

        public override bool StoreValues(IStrategyResult sr)
        {
            bool stored = base.StoreValues(sr);

            DpTableValue[] dpTableValues = ((Gm3ExtraInfo)sr.InternalInfo).DpTableValueList.ToArray();

            stored &= StoreGasParameters(dpTableValues, sr);

            return stored;
        }

        protected override bool StoreInstantTotalizers(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            try
            {
                //Se mi manca il DateTime (nel MACBAT5 è possibile che non venga inviato, lo settiamo noi alla data attuale
                DpTableValue dpTableValueTime = GetDpTableValue(dpTableValues, Gm3ObjectId.DateTime);
                if (!GetDateTime(dpTableValueTime, out DateTime timestamp))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} - Device didn't send DP table clock entry. Setting timestamp for instant totalizer to NOW");
                    timestamp = DateTime.Now;
                }

                DpTableValue DpTableValueTotVb = GetDpTableValue(dpTableValues, Gm3ObjectId.Tot_Vb);
                if (DpTableValueTotVb != null)
                {
                    MeterReading Mr = GetMeterReading(DpTableValueTotVb, OutType.Tot_Vb, timestamp);
                    sr.Readings.Add(Mr);
                }

                DpTableValue DpTableValueTotVm = GetDpTableValue(dpTableValues, Gm3ObjectId.Tot_Vm);
                if (DpTableValueTotVm != null)
                {
                    MeterReading Mr = GetMeterReading(DpTableValueTotVm, OutType.Tot_Vm, timestamp);
                    sr.Readings.Add(Mr);
                }

                DpTableValue DpTableValueTotVme = GetDpTableValue(dpTableValues, Gm3ObjectId.Tot_Vme);
                if (DpTableValueTotVme != null)
                {
                    MeterReading Mr = GetMeterReading(DpTableValueTotVme, OutType.Tot_Vme, timestamp);
                    sr.Readings.Add(Mr);
                }

                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Exception retrieving instant totalizers: {ex}");
                return false;
            }
        }

        /// <summary>
        /// Effettua lo store dei parametri del gas forniti dal misuratore
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">IStrategyResult</param>
        /// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        private bool StoreGasParameters(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            DpTableValue DpTableValueGasDensity = GetDpTableValue(dpTableValues, Gm3ObjectId.GASDENSITY);
            DpTableValue DpTableValueRelDensity = GetDpTableValue(dpTableValues, Gm3ObjectId.RELDENSITY);
            DpTableValue DpTableValueH2C = GetDpTableValue(dpTableValues, Gm3ObjectId.H2C);
            DpTableValue DpTableValueN2C = GetDpTableValue(dpTableValues, Gm3ObjectId.N2C);
            DpTableValue DpTableValueCO2C = GetDpTableValue(dpTableValues, Gm3ObjectId.CO2C);
            DpTableValue DpTableValueCOC = GetDpTableValue(dpTableValues, Gm3ObjectId.COC);
            DpTableValue DpTableValueCH4C = GetDpTableValue(dpTableValues, Gm3ObjectId.CH4C);
            DpTableValue DpTableValueZ = GetDpTableValue(dpTableValues, Gm3ObjectId.Z);
            DpTableValue DpTableValueZb = GetDpTableValue(dpTableValues, Gm3ObjectId.Zb);

            if (sr.CurrentDeviceConfiguration == null)
            {
                sr.CurrentDeviceConfiguration = new GasMeterConfiguration()
                {
                    VolumeConversion = new VolumeConversionGroup()
                };
            }

            try
            {
                if (DpTableValueGasDensity != null)
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VolumeConversion.GASDENSITY = (float)DpTableValueGasDensity.ExtractedObject;
                if (DpTableValueRelDensity != null)
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VolumeConversion.RELDENSITY = (float)DpTableValueRelDensity.ExtractedObject;
                if (DpTableValueH2C != null)
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VolumeConversion.H2C = (float)DpTableValueH2C.ExtractedObject;
                if (DpTableValueN2C != null)
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VolumeConversion.N2C = (float)DpTableValueN2C.ExtractedObject;
                if (DpTableValueCO2C != null)
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VolumeConversion.CO2C = (float)DpTableValueCO2C.ExtractedObject;
                if (DpTableValueCOC != null)
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VolumeConversion.COC = (float)DpTableValueCOC.ExtractedObject;
                if (DpTableValueCH4C != null)
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VolumeConversion.CH4C = (float)DpTableValueCH4C.ExtractedObject;
                if (DpTableValueZ != null)
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VolumeConversion.Z_i = (float)DpTableValueZ.ExtractedObject;
                if (DpTableValueZb != null)
                    ((GasMeterConfiguration)sr.CurrentDeviceConfiguration).VolumeConversion.Zb_i = (float)DpTableValueZb.ExtractedObject;
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Error storing GasParameters from DP Table for device {plumDeviceType}: {e}");
                return false;
            }
            return true;
        }


        /// <summary>
        /// Effettua lo store di APN, PIN, Username, Password della sim
        /// </summary>
        /// <param name="dpTableValues">DP Table values</param>
        /// <param name="sr">IStrategyResult</param>
        /// <returns>True se effettua correttamente lo store, false altrimenti.</returns>
        protected override bool StoreApn(DpTableValue[] dpTableValues, IStrategyResult sr)
        {
            //Effettua store di APN e PIN, il resto si fa in questo metodo
            base.StoreApn(dpTableValues, sr);

            DpTableValue dpTableValueApnUserName = GetDpTableValue(dpTableValues, Gm3ObjectId.ApnUserName);
            DpTableValue dpTableValueApnPassword = GetDpTableValue(dpTableValues, Gm3ObjectId.ApnPassword);

            try
            {
                if (dpTableValueApnUserName != null)
                    sr.CurrentDeviceConfiguration.SimData.Username = (string)dpTableValueApnUserName.ExtractedObject;
                if (dpTableValueApnPassword != null)
                    sr.CurrentDeviceConfiguration.SimData.Password = (string)dpTableValueApnPassword.ExtractedObject;
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Error storing ApnUsername/ApnPassword from DP Table for device {plumDeviceType}: {e}");
                return false;
            }
            return true;
        }


        #region Metodi per store dei Registered Data

        protected override bool StoreRegisteredSamplesGroup(RegisteredSamplesGroup registeredSamplesGroup, IStrategyResult sr)
        {
            if (registeredSamplesGroup.DpTableValues.Count == 0)
                return true;

            DpTableEntry dpTableEntry = registeredSamplesGroup.DpTableValues[0].DpTableEntry;

            string Idtlt = sr.IDTLT;

            //Estraggo l'oggetto a cui fanno riferimento i RegisteredData
            Gm3ObjectId Id = dpTableIndex.GetObjectIdFor(dpTableEntry.IndexInTable);

            //Sulla base dell'oggetto, decido se salvare come Trace, oppure come singole Readings
            switch (Id)
            {
                case Gm3ObjectId.Tot_Vb:
                    return ExtractSampleGroupAsReadings(registeredSamplesGroup, sr, Idtlt, OutType.Tot_Vb_h);
                case Gm3ObjectId.Tot_Vm:
                    return ExtractSampleGroupAsReadings(registeredSamplesGroup, sr, Idtlt, OutType.Tot_Vm_h);
                case Gm3ObjectId.Tot_Vme:
                    return ExtractSampleGroupAsReadings(registeredSamplesGroup, sr, Idtlt, OutType.Tot_Vme_h);

                case Gm3ObjectId.Qb:
                    return ExtractSampleGroupAsTrace(registeredSamplesGroup, sr, Idtlt, OutType.Qb_h);
                case Gm3ObjectId.Qm:
                    return ExtractSampleGroupAsTrace(registeredSamplesGroup, sr, Idtlt, OutType.Qm_1h);

                case Gm3ObjectId.T:
                    return ExtractSampleGroupAsTrace(registeredSamplesGroup, sr, Idtlt, OutType.T_h);

                case Gm3ObjectId.P1:
                    return ExtractSampleGroupAsTrace(registeredSamplesGroup, sr, Idtlt, OutType.P_h);

                default:
                    LoggerManager.Debug($"ID {sr.IDTLT} - Not storing readings or trace for Gm3ObjectID:{Id} ({dpTableEntry.Name})");
                    break;
            }

            return true;
        }


        private bool ExtractSampleGroupAsTrace(RegisteredSamplesGroup registeredSamplesGroup, IStrategyResult sr, string serialNumber, OutType type)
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

                if (type == OutType.T_h)
                    Value += 273.15;

                ValidityCheck Check = GetValidityCheckFromStatus(DpTableValue.Status);

                MeasureDescriptor Md = new MeasureDescriptor
                {
                    Check = Check,
                    FirstTimeRead = DateTime.Now,
                    Timestamp_R = TimeStamp,
                    Grandezza = type,
                    Valore = Value
                };

                //Aggiungiamo nelle InternalInfo
                MdList.Add(Md);

                //Aggiornamento del timestamp per la creazione del prossimo MeasureDescriptor
                TimeStamp = TimeStamp.AddMinutes(registeredSamplesGroup.SamplingPeriod);
            }

            return true;
        }

        private bool ExtractSampleGroupAsReadings(RegisteredSamplesGroup registeredSamplesGroup, IStrategyResult sr, string serialNumber, OutType type)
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

                ValidityCheck check = GetValidityCheckFromStatus(dpTableValue.Status);

                MeterReading Mr = new MeterReading
                {
                    PhysicalQuantity = type,
                    Value = value,
                    Check = check,
                    Timestamp = timeStamp,
                };

                sr.Readings.Add(Mr);

                timeStamp = timeStamp.AddMinutes(registeredSamplesGroup.SamplingPeriod);
            }

            return true;
        }


        #endregion




        #region Metodi di appoggio alle store

        protected override bool GetDateTime(DpTableValue dpTableValue, out DateTime dt)
        {
            dt = DateTime.MinValue;
            try
            {
                uint unix = BitConverter.ToUInt32(dpTableValue.Field, 0);
                dt = EpochLibrary.Unix.ToDateTime(unix);
            }
            catch (Exception ex)
            {
                _ = ex;
                return false;
            }
            return true;
        }

        #endregion Metodi di appoggio alle store

    }
}
