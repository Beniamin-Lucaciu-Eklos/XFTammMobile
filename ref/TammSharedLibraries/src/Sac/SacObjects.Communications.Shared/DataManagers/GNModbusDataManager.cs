using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.GnModbusInfo;

namespace SACObjects.Communications.DataManagers
{
    public class GNModbusDataManager : MeasureStorageDataManager
    {
        public List<GNModbusPostPorcessGroup> postPorcessGroups = new List<GNModbusPostPorcessGroup>();

        public delegate ModuleDescriptor GetModuleDescriptorDelegate(Module module);
        public delegate GNModbusObjectDescriptor GetObjectDescriptorDelegate(ModuleDescriptor md, GNObjName objName);

        public GetModuleDescriptorDelegate getModuleDescriptorMethod;
        public GetObjectDescriptorDelegate getObjectDescriptorMethod;

        //public DateTime[] LastAlarmDates = new DateTime[5];
        public uint[] LastAlarmCodeves = new uint[5];

        //Utile per la conversione da modulo a canale. Suppongo che nel meter ci sia sempre il modulo global e che ci sia un logger per ogni linea.
        public int modulesNumber;

        public GNModbusDataManager(TimeSpan OFG)
        {
            BaseTime = new TimeZoneHelper();
        }

        public override bool EstraiDati(object dataPacket, IStrategyResult sr)
        {
            return true;
        }

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            foreach (GNModbusPostPorcessGroup ppg in postPorcessGroups)
            {
                extractModuleData(ppg, sr);
            }
            ReadingsAggregation(sr);
            UpdateTraceMeasures(sr, Dtm);
        }

        private void extractModuleData(GNModbusPostPorcessGroup ppg, IStrategyResult sr)
        {
            //Come clock displacement uso quello della lineaA. Non è detto che sia la scelta giusta.
            if (ppg.moduleDesc.module == Module.LineA)
            {
                extractLineData(ppg, sr);
            }

            if (ppg.moduleDesc.module == Module.LoggerA)
            {
                extractLoggerData(ppg, sr);
            }
        }

        private void extractLineData(GNModbusPostPorcessGroup ppg, IStrategyResult sr)
        {
            //Come clock displacement uso quello della lineaA. Non è detto che sia la scelta giusta.
            if (ppg.moduleDesc.module == Module.LineA)
            {
                sr.MeterInfo.ClockDisplacement = ppg.clockDisplacement;
            }
            foreach (GNModbusPostPorcessUnit ppu in ppg.ppUnits)
            {
                extractMeasure(sr, ppg.moduleDesc.module, ppg.timeStamp, ppu);
            }
        }


        private void extractLoggerData(GNModbusPostPorcessGroup ppg, IStrategyResult sr)
        {
            //qui prevedo che nel ppg ci siano solo dei ppu che contengono un campione.
            foreach (GNModbusPostPorcessUnit ppu in ppg.ppUnits)
            {
                extractLoggerPPU(ppg.moduleDesc, ppu, sr);
            }
        }


        private bool extractLoggerPPU(ModuleDescriptor md, GNModbusPostPorcessUnit ppu, IStrategyResult sr)
        {
            if (ppu.answer == null)
            {
                LoggerManager.Warn("Answer not present: cannot extract data {0}", ppu.objDesc.objName);
            }
            else
            {
                if (ppu.objDesc.objName == GNObjName.M_Logger)
                {
                    if (!ExtractSingleSample(md, ppu, sr))
                    {
                        LoggerManager.Warn("Error in extracting sample");
                    }
                }
                else
                {
                    LoggerManager.Warn($"Found a ppu of {ppu.objDesc.objName}. Can not process it");
                    return false;
                }
            }
            return true;
        }


        #region metodi di estrazione di un singolo campione

        private bool ExtractSingleSample(ModuleDescriptor md, GNModbusPostPorcessUnit ppu, IStrategyResult sr)
        {
            //Estraggo il tipo di campione: orario o giornaliero)
            LoggerPeriod loggerPeriod = extractSampleType(md, ppu.answer);
            if (loggerPeriod == LoggerPeriod.None)
            {
                LoggerManager.Error("Invalid logger loggerPeriod");
                return false;
            }

            //Estraggo la data del campione.
            DateTime timeStamp = extractSampleDate(md, ppu.answer);
            if ((timeStamp.Minute != 0) || (timeStamp.Second != 0) || (timeStamp.Millisecond != 0))
            {
                //L'istante di campionamento non è un cambio d'ora.
                //probabilmente questo è un campione campionato all'istante di accensione dell'apparato.
                //lo butto via.
                LoggerManager.Error($"Invalid timestamp: {timeStamp}");
                return false;
            }

            //Estraggo la validita del campione
            ValidityCheck sampleValidity = extractSampleValidity(md, ppu.answer);

            //Estraggo il valore di Vm
            extractSampleVmValue(md, ppu.answer, timeStamp, sampleValidity, loggerPeriod);

            //Estraggo il valore di Vb
            extractSampleVbValue(md, ppu.answer, timeStamp, sampleValidity, loggerPeriod);

            //Questo è l'ultimo allarme che si è alzato. Lo tratto come un evento.
            extractSampleLastAlarm(md, ppu.answer, sr);

            //Estraggo le portate misurate
            extractSampleMeasuredValues(md, ppu.answer, timeStamp, sampleValidity, loggerPeriod);

            //Estraggo le portate corrette
            extractSampleCorrectedValues(md, ppu.answer, timeStamp, sampleValidity, loggerPeriod);

            //Estraggo le P_h
            extractSamplePressureValue(md, ppu.answer, timeStamp, sampleValidity, loggerPeriod);

            //Estraggo le T_h
            extractSampleTemperatureValue(md, ppu.answer, timeStamp, sampleValidity, loggerPeriod);

            return true;
        }

        private uint getUintSampleValue(ModuleDescriptor md, byte[] sampleBuffer, GNObjName objName)
        {
            GNModbusObjectDescriptor currObjDesc = getObjectDescriptorMethod(md, objName);
            return UintHelper.ByteArrToUInt(sampleBuffer, (uint)(currObjDesc.offsetAddress * 2), currObjDesc.size);
        }

        private byte[] getByteArraySampleValue(ModuleDescriptor md, byte[] sampleBuffer, GNObjName objName)
        {
            GNModbusObjectDescriptor currObjDesc = getObjectDescriptorMethod(md, objName);
            byte[] singleAnwer = new byte[currObjDesc.size];
            Array.Copy(sampleBuffer, (uint)(currObjDesc.offsetAddress * 2), singleAnwer, 0, currObjDesc.size);
            return singleAnwer;
        }

        private MeasureDescriptor prepareMeasDesc(ModuleDescriptor md, DateTime timeStamp, ValidityCheck sampleValidity, OutType grandezza)
        {
            MeasureDescriptor measDesc = new MeasureDescriptor();
            measDesc.Timestamp_R = timeStamp;
            measDesc.Check = sampleValidity;
            measDesc.Grandezza = grandezza;
            return measDesc;
        }

        private LoggerPeriod extractSampleType(ModuleDescriptor md, byte[] sampleBuffer)
        {
            uint uintVal = getUintSampleValue(md, sampleBuffer, GNObjName.RegType);
            return (LoggerPeriod)Enum.Parse(typeof(LoggerPeriod), Enum.GetName(typeof(LoggerPeriod), uintVal));
        }

        private DateTime extractSampleDate(ModuleDescriptor md, byte[] sampleBuffer)
        {
            uint uintVal = getUintSampleValue(md, sampleBuffer, GNObjName.Date);
            return uintVal == 0xFFFFFFFF ? EpochLibrary.Unix.ToDateTime(0) : EpochLibrary.Unix.ToDateTime((int)uintVal);  //0 4
        }

        private ValidityCheck extractSampleValidity(ModuleDescriptor md, byte[] sampleBuffer)
        {
            uint uintVal = getUintSampleValue(md, sampleBuffer, GNObjName.Status);

            return getSampleValidity(uintVal);
        }

        private void extractSampleVmValue(ModuleDescriptor md, byte[] sampleBuffer, DateTime timeStamp, ValidityCheck sampleValidity, LoggerPeriod loggerPeriod)
        {
            uint uintVal = getUintSampleValue(md, sampleBuffer, GNObjName.Tot_Vm_INT);
            MeasureDescriptor measDesc = prepareMeasDesc(md, timeStamp, sampleValidity, OutType.Tot_Vm_h);
            if (loggerPeriod == LoggerPeriod.Day)
            {
                measDesc.Grandezza = OutType.Tot_Vm_g;
            }
            measDesc.Valore = uintVal;
            MeasuresContainer.Add(measDesc);
        }


        private void extractSampleVbValue(ModuleDescriptor md, byte[] sampleBuffer, DateTime timeStamp, ValidityCheck sampleValidity, LoggerPeriod loggerPeriod)
        {
            uint uintVal = getUintSampleValue(md, sampleBuffer, GNObjName.Tot_Vb_INT);
            MeasureDescriptor measDesc = prepareMeasDesc(md, timeStamp, sampleValidity, OutType.Tot_Vb_h);
            if (loggerPeriod == LoggerPeriod.Day)
            {
                measDesc.Grandezza = OutType.Tot_Vb_g;
            }
            measDesc.Valore = uintVal;
            MeasuresContainer.Add(measDesc);
        }

        private void extractSampleLastAlarm(ModuleDescriptor md, byte[] sampleBuffer, IStrategyResult sr)
        {
            uint eventWord = getUintSampleValue(md, sampleBuffer, GNObjName.LastAlarm);
            uint eventDate = getUintSampleValue(md, sampleBuffer, GNObjName.LastAlarmTime);
            AddMeterEvent(eventWord, eventDate, md.module, sr);
        }


        private void extractSampleMeasuredValues(ModuleDescriptor md, byte[] sampleBuffer, DateTime timeStamp, ValidityCheck sampleValidity, LoggerPeriod loggerPeriod)
        {
            uint uintVal = getUintSampleValue(md, sampleBuffer, GNObjName.Vm_ACC_hd);
            MeasureDescriptor measDesc = prepareMeasDesc(md, timeStamp, sampleValidity, OutType.Qm_1h);
            if (loggerPeriod == LoggerPeriod.Day)
            {
                measDesc.Grandezza = OutType.Vm_g;
            }
            measDesc.Valore = uintVal;
            MeasuresContainer.Add(measDesc);
        }

        private void extractSampleCorrectedValues(ModuleDescriptor md, byte[] sampleBuffer, DateTime timeStamp, ValidityCheck sampleValidity, LoggerPeriod loggerPeriod)
        {
            uint uintVal = getUintSampleValue(md, sampleBuffer, GNObjName.Vb_ACC_hd);
            MeasureDescriptor measDesc = prepareMeasDesc(md, timeStamp, sampleValidity, OutType.Qb_h);
            if (loggerPeriod == LoggerPeriod.Day)
            {
                measDesc.Grandezza = OutType.Vb_g;
            }
            measDesc.Valore = uintVal;
            MeasuresContainer.Add(measDesc);
        }

        private void extractSamplePressureValue(ModuleDescriptor md, byte[] sampleBuffer, DateTime timeStamp, ValidityCheck sampleValidity, LoggerPeriod loggerPeriod)
        {
            if (loggerPeriod == LoggerPeriod.Hour)
            {
                byte[] singleAnwer = getByteArraySampleValue(md, sampleBuffer, GNObjName.P_AVG_hd);
                byte[] swappedSingleAnwer = singleAnwer.Reverse().ToArray();
                double val = BitConverter.ToSingle(swappedSingleAnwer, 0);
                MeasureDescriptor measDesc = prepareMeasDesc(md, timeStamp, sampleValidity, OutType.P_h);
                measDesc.Valore = val;
                MeasuresContainer.Add(measDesc);
            }
        }

        private void extractSampleTemperatureValue(ModuleDescriptor md, byte[] sampleBuffer, DateTime timeStamp, ValidityCheck sampleValidity, LoggerPeriod loggerPeriod)
        {
            if (loggerPeriod == LoggerPeriod.Hour)
            {
                byte[] singleAnwer = getByteArraySampleValue(md, sampleBuffer, GNObjName.T_AVG_hd);
                byte[] swappedSingleAnwer = singleAnwer.Reverse().ToArray();
                double val = BitConverter.ToSingle(swappedSingleAnwer, 0);
                MeasureDescriptor measDesc = prepareMeasDesc(md, timeStamp, sampleValidity, OutType.T_h);
                measDesc.Valore = val + 273.15; //La temperatura deve essere in Kelvin mentre il meter la restituisce in Celsius
                MeasuresContainer.Add(measDesc);
            }
        }


        private void AddMeterEvent(uint alarmsWord, uint alarmsDate, Module module, IStrategyResult sr)
        {
            if (!((alarmsWord == 0x00000000) || (alarmsWord == 0xFFFFFFFF)))
            {
                DateTime lastAlarmTime = alarmsDate == 0xFFFFFFFF ? EpochLibrary.Unix.ToDateTime(0) : EpochLibrary.Unix.ToDateTime(alarmsDate);
                //Nel codeve presto non ci sarà più  la data, ma il progressivo che io popolo col Milleniumtime.
                //Anticipo la modifica e considero i codeve come degli uint e non come delle date. Genero l'uint partendo dalla data dell'ultimo allarme 
                //if (lastAlarmTime > LastAlarmDates[moduleToChannel(md.module)])
                if (EpochLibrary.Millenniumm.FromDateTime(lastAlarmTime) > LastAlarmCodeves[moduleToChannel(module)])
                {
                    //uint[] enumValues = (uint[])Enum.GetValues(typeof(LineAndLoggerStatus));
                    LineAndLoggerStatus[] enumValues = (LineAndLoggerStatus[])Enum.GetValues(typeof(LineAndLoggerStatus));

                    foreach (LineAndLoggerStatus alarm in enumValues)
                    {
                        if ((alarmsWord & (uint)alarm) > 0)
                        {
                            //L'allarme è presente
                            MeterEvent me = new MeterEvent();
                            // me.IdLinea = moduleToChannel(module);  TODO LINEE  eliminare moduleToChannel
                            me.HexEvento = ((uint)alarm).ToString();
                            me.Descrizione = getLineStatusDescription(alarm);
                            me.DataEvento = lastAlarmTime;
                            me.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(lastAlarmTime);
                            if (!sr.Events.Contains(me))
                            {
                                sr.Events.Add(me);
                            }

                            break; //Suppongo che ci possa essere un solo bit alto. Del resto questo campo indica l'ultimo allarme che si è sollevato.
                        }
                    }
                }
            }
        }

        private ValidityCheck getSampleValidity(uint alarmsWord)
        {
            ValidityCheck retVal = ValidityCheck.Ok;
            if (alarmsWord != 0x00000000 && alarmsWord != 0xFFFFFFFF)
            {
                LineAndLoggerStatus mask = LineAndLoggerStatus.PressureAlarm | LineAndLoggerStatus.TemperatureAlarm |
                    LineAndLoggerStatus.ZOutOfRangeAlarm | LineAndLoggerStatus.HiFlowAlarm;

                if (((uint)mask & alarmsWord) > 0)
                {
                    retVal = ValidityCheck.Invalid;
                }
            }
            return retVal;
        }

        #endregion


        #region Metodi di extract generali o della linea

        private void extractMeasure(IStrategyResult sr, Module module, DateTime timeStamp, GNModbusPostPorcessUnit ppu)
        {
            if (ppu.answer == null)
            {
                LoggerManager.Info("Answer not present: cannot extract data {0}", ppu.objDesc.objName);
            }

            switch (ppu.objDesc.objName)
            {
                case GNObjName.M_Tot_V:
                    extractMTotV(sr, module, timeStamp, ppu);
                    break;

                //case GNObjName.M_prev_hour:
                //    extractMPrevHour(sr, module, timeStamp, ppu);
                //    break;

                //case GNObjName.M_prev_day:
                //    extractMPrevDay(sr, module, timeStamp, ppu);
                //    break;

                case GNObjName.M_PandT:
                    extractMPandT(sr, module, timeStamp, ppu);
                    break;

                case GNObjName.M_Gas_params:
                    extractMGasParams(sr, module, timeStamp, ppu);
                    break;

                case GNObjName.Status:
                    extractStatus(sr, module, timeStamp, ppu);
                    break;

                //case GNObjName.M_LastAlarm:
                //    extractMLastAlarm(sr, module, timeStamp, ppu);
                //    break;

                //case GNObjName.M_V_ACC_hd:
                //    extractMVACChd(sr, module, timeStamp, ppu);
                //    break;
            }

            //LINEA
            //MTotVBytes 
            //MPrevHourBytes
            //MPrevDayBytes
            //MPandTBytes
            //MPnmBytes SOLO LOG
            //MGasParamsBytes
            //StatusBytes SOLO LOG
            //MLastAlarmBytes  SOLO LOG
        }

        private void extractMTotV(IStrategyResult sr, Module module, DateTime timeStamp, GNModbusPostPorcessUnit ppu)
        {
            if (GnModbusInfo.IsLine(module))
            {
                //GNObjName.Tot_Vm_INT, GNObjName.Tot_Vb_INT, GNObjName.Tot_E_INT, GNObjName.Tot_Vme_INT, GNObjName.Tot_Vm_DEC, GNObjName.Tot_Vb_DEC, GNObjName.Tot_E_DEC, GNObjName.Tot_Vme_DEC
                double[] values = getValues(module, ppu);
                double Tot_vm = joinIntAndDecimal(GNObjName.Tot_Vm_INT, GNObjName.Tot_Vm_DEC, ppu.objDesc.linkedObjects, values);
                double Tot_vb = joinIntAndDecimal(GNObjName.Tot_Vb_INT, GNObjName.Tot_Vb_DEC, ppu.objDesc.linkedObjects, values);
                double Tot_E = joinIntAndDecimal(GNObjName.Tot_E_INT, GNObjName.Tot_E_DEC, ppu.objDesc.linkedObjects, values);
                double Tot_Vme = joinIntAndDecimal(GNObjName.Tot_Vme_INT, GNObjName.Tot_Vme_DEC, ppu.objDesc.linkedObjects, values);


                int channel = moduleToChannel(module);
                if (channel > 1)
                    //Con la modifica delle linee i canali non sono più disponibili. Se fosse necessario portare a casa queste misure occorre definire ed usare nuovi OutType
                    LoggerManager.Warn($"ID {sr.IDTLT} - Channels are not available any more: readings on channel {channel} has been rejected (Tot_Vm={Tot_vm} Tot_Vb={Tot_vb} at {timeStamp})");
                else
                {
                    MeterReading mr;
                    //Meter reading per il Tot_vm
                    mr = new MeterReading();
                    mr.Value = Tot_vm;
                    mr.Check = ValidityCheck.Ok;
                    mr.Timestamp = timeStamp;
                    mr.PhysicalQuantity = OutType.Tot_Vm;
                    sr.Readings.Add(mr);

                    //Meter reading per il Tot_vb
                    mr = new MeterReading();
                    mr.Value = Tot_vb;
                    mr.Check = ValidityCheck.Ok;
                    mr.Timestamp = timeStamp;
                    mr.PhysicalQuantity = OutType.Tot_Vb;
                    sr.Readings.Add(mr);

                    ////Meter reading per il Tot_Vme
                    //mr.Channel = moduleToChannel(module);
                    //mr = new MeterReading();
                    //mr.Value = Tot_Vme;
                    //mr.Check = ValidityCheck.Ok;
                    //mr.Timestamp = timeStamp;
                    //mr.PhysicalQuantity = OutType.Tot_Vme;
                    //sr.Readings.Add(mr);
                }
            }
            else
            {
                throw new Exception($"Invalid module for object {ppu.objDesc.objName}");
            }
        }

        private void extractMPandT(IStrategyResult sr, Module module, DateTime timeStamp, GNModbusPostPorcessUnit ppu)
        {
            if (!GnModbusInfo.IsLogger(module))
            {
                //GNObjName.P, GNObjName.T
                double[] values = getValues(module, ppu);

                int channel = moduleToChannel(module);
                if (channel > 1)
                    //Con la modifica delle linee i canali non sono più disponibili. Se fosse necessario portare a casa queste misure occorre definire ed usare nuovi OutType
                    LoggerManager.Warn($"ID {sr.IDTLT} - Channels are not available any more: readings on channel {channel} has been rejected (P={values[0]} T={values[1] + 273.15} at {timeStamp})");
                else
                {
                    MeterReading mr;

                    //Meter reading per il P  
                    mr = new MeterReading();
                    mr.Value = values[0];
                    mr.Check = ValidityCheck.Ok;
                    mr.Timestamp = timeStamp;
                    mr.PhysicalQuantity = OutType.P;
                    sr.Readings.Add(mr);

                    //Meter reading per il T  
                    mr = new MeterReading();
                    mr.Value = values[1] + 273.15;
                    mr.Check = ValidityCheck.Ok;
                    mr.Timestamp = timeStamp;
                    mr.PhysicalQuantity = OutType.T;
                    sr.Readings.Add(mr);
                }
            }
            else
            {
                throw new Exception($"Invalid module for object {ppu.objDesc.objName}");
            }
        }

        private void extractMGasParams(IStrategyResult sr, Module module, DateTime timeStamp, GNModbusPostPorcessUnit ppu)
        {
            if (GnModbusInfo.IsLine(module))
            {
                VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
                if (VolumeConversion == null)
                    return;

                ConfigParametersGroup ConfigParameters = GetSrConfigParameters(sr);
                if (ConfigParameters == null)
                    return;

                //GNObjName.PesoImp_m3, GNObjName.Tot_Vm_ff, GNObjName.Tot_Vb_ff, GNObjName.Tot_E_ff, GNObjName.PCS, GNObjName.CO2, GNObjName.N2, GNObjName.H2, GNObjName.RELDENSITY, GNObjName.Zequation
                double[] values = getValues(module, ppu);

                ConfigParameters.Imp_Vm = values[0];

                VolumeConversion.PCS = values[4];
                VolumeConversion.CO2C = values[5];
                VolumeConversion.N2C = values[6];
                VolumeConversion.H2C = values[7];
                VolumeConversion.RELDENSITY = values[8];
            }
            else
            {
                throw new Exception($"Invalid module for object {ppu.objDesc.objName}");
            }
        }

        private void extractStatus(IStrategyResult sr, Module module, DateTime timeStamp, GNModbusPostPorcessUnit ppu)
        {
            if (GnModbusInfo.IsGlobal(module))
            {
                //Questo è il global device status
                uint uintStatus = UintHelper.ByteArrToUInt(ppu.answer, 0, 4);
                if (!((uintStatus == 0x00000000) || (uintStatus == 0xFFFFFFFF)))
                {
                    //Qualunque sia l'allarme di device metto Allarme generico
                    sr.DiagnosticInformation.Add(MeterDiag.Allarme_generico);
                }
            }
            else if (GnModbusInfo.IsLine(module))
            {
                //Questo è lo status di linea o di logger
                uint uintStatus = UintHelper.ByteArrToUInt(ppu.answer, 0, 4);

                if ((uintStatus != 0x00000000) && (uintStatus != 0xFFFFFFFF))
                {
                    //NON uso la MeterReading per gli allarmi. Vuol dire che mi perdo l'informazione sull'ID di linea.
                    MeterDiag newAlarm;
                    LineAndLoggerStatus status = (LineAndLoggerStatus)uintStatus;
                    LoggerManager.Info("status = 0x{0:X}", status);
                    foreach (LineAndLoggerStatus statusValue in Enum.GetValues(typeof(LineAndLoggerStatus)))
                    {
                        if (status.HasFlag(statusValue))
                        {
                            newAlarm = getLineStatusMeterDiag(statusValue);
                            if (!sr.DiagnosticInformation.Contains(newAlarm))
                            {
                                sr.DiagnosticInformation.Add(newAlarm);
                            }
                        }
                    }
                }
            }
            else
            {
                throw new Exception($"Invalid module for object {ppu.objDesc.objName}");
            }
        }

        //UNUSED
        //private void extractMLastAlarm(IStrategyResult sr, Module module, DateTime timeStamp, GNModbusPostPorcessUnit ppu)
        //{
        //    if (GnModbusInfo.IsLine(module))
        //    {
        //        //GNObjName.LastAlarm, GNObjName.LastAlarmTime
        //        double[] values = getValues(module, ppu);
        //        //AddMeterEvent((uint)values[0], (uint)values[1], module, sr);
        //    }
        //    else
        //    {
        //        throw new Exception($"Invalid module for object {ppu.objDesc.objName}");
        //    }
        //}

        //UNUSED
        //private void extractMPnm(IStrategyResult sr, Module module, DateTime timeStamp, GNModbusPostPorcessUnit ppu)
        //{
        //    if (GnModbusInfo.IsLine(module))
        //    {
        //        //GNObjName.P_nm, GNObjName.P_nm_max_h, GNObjName.P_nm_min_h, GNObjName.P_nm_avg_h
        //        double[] values = getValues(module, ppu);
        //        LoggerManager.Info("P_nm = 0x{0:X}", values[0]);
        //        LoggerManager.Info("P_nm_max_h = 0x{0:X}", values[1]);
        //        LoggerManager.Info("P_nm_min_h = 0x{0:X}", values[2]);
        //        LoggerManager.Info("P_nm_avg_h = 0x{0:X}", values[3]);
        //    }
        //    else
        //    {
        //        throw new Exception($"Invalid module for object {ppu.objDesc.objName}");
        //    }
        //}

        #endregion


        #region funzioni di utilità

        private double[] getValues(Module module, GNModbusPostPorcessUnit ppu)
        {
            uint index = 0;
            int i = 0;
            double[] values = null;
            byte[] singleAnwer;
            byte[] swappedSingleAnwer;
            ModuleDescriptor md = getModuleDescriptorMethod(module);
            if ((ppu.objDesc.linkedObjects != null) && (ppu.objDesc.linkedObjects.Length > 0))
            {
                values = new double[ppu.objDesc.linkedObjects.Length];
                for (i = 0; i < ppu.objDesc.linkedObjects.Length; i++)
                {
                    GNModbusObjectDescriptor currObjDesc = getObjectDescriptorMethod(md, ppu.objDesc.linkedObjects[i]);
                    singleAnwer = new byte[currObjDesc.size];
                    Array.Copy(ppu.answer, index, singleAnwer, 0, currObjDesc.size);
                    swappedSingleAnwer = singleAnwer.Reverse().ToArray();
                    switch (currObjDesc.dataType)
                    {
                        case GNModbusDataType.Float:
                            //values[i] = BitConverter.ToSingle(swappedSingleAnwer, 0);
                            try
                            {
                                values[i] = Double.Parse(BitConverter.ToSingle(swappedSingleAnwer, 0).ToString());
                            }
                            catch (Exception e)
                            {
                                LoggerManager.Error("Error on parsing singleAnwer {0}", StringByteHelper.ByteArrayToString(singleAnwer));
                                throw (e);
                            }
                            break;

                        case GNModbusDataType.LongUnsigned:
                            values[i] = BitConverter.ToUInt32(swappedSingleAnwer, 0);
                            break;

                        case GNModbusDataType.Short:
                            values[i] = BitConverter.ToUInt16(swappedSingleAnwer, 0);
                            break;
                    }
                    index = index + currObjDesc.size;
                }
            }
            return values;
        }

        private double joinIntAndDecimal(GNObjName intPartObjName, GNObjName decPartObjName, GNObjName[] linkedObjects, double[] values)
        {
            int index = 0;
            double intPart;
            double decPart;
            int i = 0;
            bool found = false;
            for (i = 0; i < linkedObjects.Length; i++)
            {
                if (linkedObjects.ElementAt(i) == intPartObjName)
                {
                    index = i;
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                throw new Exception(string.Format("Object {0} not found in linked objects", intPartObjName));
            }
            intPart = values[index];

            found = false;
            for (i = 0; i < linkedObjects.Length; i++)
            {
                if (linkedObjects.ElementAt(i) == decPartObjName)
                {
                    index = i;
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                throw new Exception(string.Format("Object {0} not found in linked objects", decPartObjName));
            }
            decPart = values[index];
            double retVal = intPart + decPart;
            return retVal;
        }

        public byte moduleToChannel(Module module)
        {
            byte retVal = Convert.ToByte(module);
            //Se è 0 il modulo è Global e va bene così. 
            //Faccio il confronto sul byte e non sul modulo per risparmiare una chiamata alla funzione is global
            if (retVal == 0)
            {
                return 0;
            }

            int linesNumber = (modulesNumber - 1) / 2;
            if (linesNumber == 1)
            {
                //Se c'è una sola linea devo usare il canale 0
                return 0;
            }

            //Il modulo non è global e c'è più di una linea: alla linea A devo assegnare il canale 1.
            //Se il modulo è una linea lascio inl valore inalterato.
            //Al logger A devo assegnare il canale 1 come alla linea A.
            //Se il modulo è un logger diminuisco il valore di 4 per riportare i dati del logger sulla linea corrispondente.
            if (GnModbusInfo.IsLogger(module))
            {
                //riporto i logger sulle linee
                retVal = (byte)(retVal - 4);
            }
            return retVal;
        }


        public enum LoggerPeriod
        {
            Hour = 0,
            Day = 1,
            None = 2
        }

        #endregion

        #region derivati dal MeasureStorageDatamanager

        protected override void ReadingsAggregation(IStrategyResult sr)
        {
            buildAllTraces(sr);
            buildAllReadings(sr);
        }

        public void buildAllTraces(IStrategyResult sr)
        {
            List<MeasureDescriptor> singleTypeMeasures;
            List<DateTime> singleTypeDays;

            //Costruisco le traces per le misura orarie
            OutType[] possibleTypes = new OutType[] { OutType.Tot_Vm_h, OutType.Tot_Vb_h, OutType.Qm_1h, OutType.Qb_h, OutType.P_h, OutType.T_h };
            foreach (OutType ot in possibleTypes)
            {
                singleTypeMeasures = MeasuresContainer.Where(md => md.Grandezza == ot).ToList();
                singleTypeDays = singleTypeMeasures.Select(mt => mt.Timestamp_R.Date).Distinct().ToList();

                foreach (DateTime dt in singleTypeDays)
                {
                    Func<MeasureDescriptor, bool> condition = mdd => mdd.Grandezza == ot && (mdd.Timestamp_R >= dt.Date.AddHours(BaseTime.OFG.TotalHours + 1) && mdd.Timestamp_R <= dt.Date.AddDays(1).Add(BaseTime.OFG));
                    List<MeasureDescriptor> measOfDay = singleTypeMeasures.Where(condition).Distinct().ToList();
                    sr.Trace.Add(buildTrace(measOfDay.OrderBy(mod => mod.Timestamp_R).ToList()));
                }
            }
            sr.Trace.RemoveAll(mt => mt.PhysicalQuantity == OutType.None);
        }

        public void buildAllReadings(IStrategyResult sr)
        {
            List<MeasureDescriptor> singleTypeMeasures;
            OutType[] possibleTypes = new OutType[] { OutType.Tot_Vm_g, OutType.Tot_Vb_g, OutType.Vm_g, OutType.Vb_g };
            foreach (OutType ot in possibleTypes)
            {
                //singleTypeMeasures = MeasuresContainer.Where(md => md.PhysicalQuantity == ot && md.IdLinea == moduleToChannel(Module.LoggerA)).ToList();
                singleTypeMeasures = MeasuresContainer.Where(md => md.Grandezza == ot).ToList();
                foreach (MeasureDescriptor md in singleTypeMeasures)
                {
                    sr.Readings.Add(buildReading(md));
                }
            }
        }

        private MeterTrace buildTrace(List<MeasureDescriptor> measOfDay)
        {
            MeterTrace mt = new MeterTrace();
            DataHelper.Period period;
            int measureCount;
            bool first = true;
            int index = 0;
            foreach (MeasureDescriptor md in measOfDay)
            {
                if (first)
                {
                    first = false;
                    string nomeParametro = md.Grandezza.ToString();

                    if (nomeParametro.EndsWith("_h") || nomeParametro.EndsWith("_1h"))
                    {
                        period = DataHelper.Period.Hour;
                        measureCount = 25;
                    }
                    else
                    {
                        throw new Exception("OutType '" + nomeParametro + "' non previsto per una trace");
                    }
                    mt.ReferenceDate = md.Timestamp_R.Date.Add(BaseTime.OFG);
                    mt.TraceReadingTime = DateTime.Now;
                    mt.SummerTime = BaseTime.DstRemoteDay(md.Timestamp_R);
                    mt.Period = (byte)period;
                    mt.PhysicalQuantity = md.Grandezza;
                    mt.Check = new ValidityCheck[measureCount];

                    for (int i = 0; i < measureCount; i++)
                        mt.Check[i] = ValidityCheck.Null;

                    mt.TariffId = new byte[measureCount];
                    mt.Values = new double[measureCount];
                }
                index = md.Timestamp_R.Hour - (int)BaseTime.OFG.TotalHours - 1;
                index = index < 0 ? index + 24 : index;
                mt.Values[index] = md.Valore;
                mt.Check[index] = md.Check;
            }

            return mt;
        }

        private MeterReading buildReading(MeasureDescriptor md)
        {
            MeterReading mr;
            mr = new MeterReading();
            // mr.Channel = (byte)md.IdLinea;
            mr.Value = md.Valore;
            mr.Check = md.Check;
            mr.Timestamp = md.Timestamp_R;
            mr.PhysicalQuantity = md.Grandezza;
            return mr;
        }


        /// <summary>
        /// Aggiornamento delle TraceMeasures per registrare le misure raccolte ed evitare di richiederle in seguito
        /// </summary>
        /// <param name="sr">Strategy result contenente la lista di Trace e di Readings raccolte</param>
        private void UpdateTraceMeasures(IStrategyResult sr, DeviceParameters Dtm)
        {
            foreach (MeterReading mr in sr.Readings)
            {
                OutType a = mr.PhysicalQuantity;
                DateTime b = BaseTime.ConvertRemoteToConventionalTime(mr.Timestamp).Date;
                Dtm.MeasureAcquired(a, b);
                LoggerManager.Debug($"ID {sr.IDTLT} - Measure acquired for {a} at {b} from readings");
            }

            foreach (MeterTrace mt in sr.Trace)
            {
                OutType a = mt.PhysicalQuantity;
                DateTime b = mt.ReferenceDate;
                Dtm.MeasureAcquired(a, b);
                LoggerManager.Debug($"ID {sr.IDTLT} - Measure acquired for {a} at {b} from traces");
            }
        }
        #endregion


        #region allarmi ed eventi

        private string getLineStatusDescription(LineAndLoggerStatus status)
        {
            string retVal = string.Empty;
            switch (status)
            {
                case LineAndLoggerStatus.NonMetPressTxDevAlarm:
                    retVal = "Non metrological pressure trasmitter from device (conected / not conected)";
                    break;

                case LineAndLoggerStatus.BatteryAlarm:  //MeterDiag.Low_battery
                    retVal = "Battery/power supply alarm";
                    break;

                case LineAndLoggerStatus.PressureAlarm:  //MeterDiag.Pressione_fuori_range
                    retVal = "Pressure alarm device";
                    break;
                case LineAndLoggerStatus.TemperatureAlarm:  //MeterDiag.Temperatura_fuori_range
                    retVal = "Temperature alarm device";
                    break;

                case LineAndLoggerStatus.ZOutOfRangeAlarm:
                    retVal = "Results Z, out of range for the compressibility equation device";
                    break;

                case LineAndLoggerStatus.PulseAlarm:
                    retVal = "Comparison pulse from counter alarm device";
                    break;

                case LineAndLoggerStatus.InputActiveAlarm:
                    retVal = "Alarm Input active device";
                    break;

                case LineAndLoggerStatus.NonMetPressTxAlarm:
                    retVal = "Non metrological pressure trasmitter alarm";
                    break;

                case LineAndLoggerStatus.HiFlowAlarm:  //MeterDiag.Perdita_rilevata
                    retVal = "Hi flow alarm, is taked from line conditions";
                    break;
            }
            return retVal;
        }

        private MeterDiag getLineStatusMeterDiag(LineAndLoggerStatus status)
        {
            MeterDiag retVal = MeterDiag.Allarme_generico;
            switch (status)
            {
                case LineAndLoggerStatus.NonMetPressTxDevAlarm:  //"Non metrological pressure trasmitter from device (conected / not conected)";
                    break;

                case LineAndLoggerStatus.BatteryAlarm:           //"Battery/power supply alarm";
                    retVal = MeterDiag.Low_battery;
                    break;

                case LineAndLoggerStatus.PressureAlarm:          //"Pressure alarm device";
                    retVal = MeterDiag.Pressione_fuori_range;
                    break;

                case LineAndLoggerStatus.TemperatureAlarm:       //"Temperature alarm device";
                    retVal = MeterDiag.Temperatura_fuori_range;
                    break;

                case LineAndLoggerStatus.ZOutOfRangeAlarm:       //"Results Z, out of range for the compressibility equation device";
                case LineAndLoggerStatus.PulseAlarm:             //"Comparison pulse from counter alarm device";
                case LineAndLoggerStatus.InputActiveAlarm:       //"Alarm Input active device";
                case LineAndLoggerStatus.NonMetPressTxAlarm:     //"Non metrological pressure trasmitter alarm";
                    break;

                case LineAndLoggerStatus.HiFlowAlarm:            //"Hi flow alarm, is taked from line conditions";
                    retVal = MeterDiag.Perdita_rilevata;
                    break;
            }
            return retVal;
        }

        public enum LineAndLoggerStatus : uint
        {
            NonMetPressTxDevAlarm = 0x00000001,     //Non metrological pressure trasmitter from device (conected / not conected)	
            BatteryAlarm = 0x00000002,              //Battery/power supply alarm
            PressureAlarm = 0x00000004,             //Pressure alarm device
            TemperatureAlarm = 0x00000008,          //Temperature alarm device
            ZOutOfRangeAlarm = 0x00000010,          //Results Z, out of range for the compressibility equation device
            PulseAlarm = 0x00000020,                //Comparison pulse from counter alarm device
            InputActiveAlarm = 0x00000040,          //Alarm Input active device
            NonMetPressTxAlarm = 0x00000080,        //Non metrological pressure trasmitter alarm
            HiFlowAlarm = 0x00000100,               //Hi flow alarm, is taked from line conditions
        }

        #endregion

    }

    public class GNModbusPostPorcessGroup
    {
        public ModuleDescriptor moduleDesc;
        public DateTime timeStamp;  //urile solo per la linea
        public double clockDisplacement;
        public List<GNModbusPostPorcessUnit> ppUnits = new List<GNModbusPostPorcessUnit>();

        public GNModbusPostPorcessGroup(ModuleDescriptor md)
        {
            moduleDesc = md;
        }
    }

    public class GNModbusPostPorcessUnit
    {
        public GNModbusObjectDescriptor objDesc;
        public byte[] answer;

        public GNModbusPostPorcessUnit(GNModbusObjectDescriptor desc, byte[] bytes)
        {
            objDesc = desc;
            answer = bytes;
        }
    }
}
