using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.SnamInfo;

namespace SACObjects.Communications.DataManagers
{
    public class SnamDataManager : MeasureStorageDataManager
    {
        protected int ofg = 6;
        protected SnamDeviceType mySnamDeviceType = SnamDeviceType.None;
        protected bool smartGridExtraction = false;

        private static SnamTableEntry[] systemTable;
        private static SnamTableEntry[] currentControlTable;


        public SnamDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode, bool smartGridExtraction)
        {
            //Questa parte di creazione del Basetime si potrebbe spostare nel nel BaseDataManager
            if ((ofgc < 0) || (ofgc > 23))
            {
                LoggerManager.Error($"OFG {ofgc} is out of range", ofgc);
                throw new ArgumentOutOfRangeException($"OFG {ofgc} is out of range");
            }
            TimeSpan ofgSpan = new TimeSpan(ofgc, 0, 0);
            BaseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, deviceZoneCode);
            ofg = ofgc;
            this.smartGridExtraction = smartGridExtraction;
        }

        public static SnamDataManager GetSpecializedDataManager(SnamDeviceType snamDeviceType, int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode, bool smartGridExtraction)
        {
            SnamDeviceFamily snamDeviceFamily = SnamObjectInfo.GetDeviceFamily(snamDeviceType);

            switch (snamDeviceFamily)
            {
                case SnamDeviceFamily.Fiorentini:
                    return new SnamFiorentiniDataManager(snamDeviceType, ofgc, remoteZoneCode, deviceZoneCode, smartGridExtraction);

                case SnamDeviceFamily.Igs:
                    return new SnamIgsDataManager(snamDeviceType, ofgc, remoteZoneCode, deviceZoneCode, smartGridExtraction);
            }
            return null;
        }

        //DateTime deviceTime;
        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            //Prevedo dei pacchetti custom che non sono degli SnamPacket.
            //In tal caso posso estrarre dati da pacchetti custom verificandone prima il tipo
            //Per adesso non ci sono pacchetti custom quindi non faccio la verifica del tipo 
            //ma faccio subito il cast a SnamPacket
            //if(dataPack.GetType() != typeof(SnamPacket))
            //{
            //    throw new InvalidCastException("This is not a SnamPacket");
            //}

            bool retVal = false;
            SnamPacket receivedPacket = (SnamPacket)dataPack;

            switch (receivedPacket.msgCode)
            {
                case SnamMsgCode.DailyCurrentMonth:
                case SnamMsgCode.DailyLastMonth:
                    retVal = EstraiDatiGiornalieri(receivedPacket, sr);
                    break;

                case SnamMsgCode.MontlyCurrentMonth:
                case SnamMsgCode.MontlyLastMonth:
                    LoggerManager.Warn($"ID {sr.IDTLT}: extraction for message {receivedPacket.msgCode} not implemented");
                    break;

                case SnamMsgCode.TraceQLastDay:
                case SnamMsgCode.TraceQCurrentDay:
                    retVal = EstraiDatiQTraces(receivedPacket, sr);
                    break;

                case SnamMsgCode.ComputedData:
                    retVal = EstraiDatiCalcolati(receivedPacket, sr);
                    break;

                case SnamMsgCode.ProgrammedData:
                    retVal = EstraiDatiProgrammati(receivedPacket, sr);
                    break;

                case SnamMsgCode.Traces:
                    retVal = EstraiDatiTraces(receivedPacket, sr);
                    break;

                case SnamMsgCode.Daily:
                    retVal = EstraiDatiDaily(receivedPacket, sr);
                    break;

                case SnamMsgCode.CurrentControl:
                    retVal = EstraiDatiCorrentiPerControllo(receivedPacket, sr);
                    break;
            }

            return retVal;
        }

        #region Estrazione dati trace messaggio 0x0A

        private bool EstraiDatiTraces(SnamPacket packet, IStrategyResult sr)
        {
            //Codice 0x0A;
            if (packet.msgCode != SnamMsgCode.Traces)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: wrong extraction method for message {packet.msgCode}");
                return false;
            }

            byte[] packetByteArray = packet.StructToByteArray();

            //Estraggo i parametri che avevo inviato nella richiesta
            byte par1 = packetByteArray[6];
            byte par2 = packetByteArray[7];

            //Tento l'estrazione della tabella dati impianto
            int index = 8;
            if (!EstraiTabellaDatiImpianto(packetByteArray, sr, ref index))
            {
                return false;
            }

            //Ritorno indietro ed estraggo il device time perchè mi serve anche quando non estraggo la tabella dati impianto
            index = 13;

            //Estraggo il device time
            int newIndex = EstraiSnamDeviceDateTime(packetByteArray, index, out DateTime deviceTime);
            if (newIndex == index)
            {
                return false;
            }
            index = newIndex;

            //Estraggo ofg. No, per estrarre i dati uso la OFG salvata nel DataManager.  
            //index = estraiOFG(packetByteArray, sr, index);
            index += 2;

            //Per estrarre i dati uso la OFG salvata nel DataManager. 
            //Questa OFG è stata passata al DataManager nel costruttore nel momento in cui è stato creato.
            //Prima di creare il DataManager la strategia ha letto la OFG dall'apparato ed ha verificato che fosse
            //uguale a quella di anagrafica. Se la OFG dell'apparato dovesse essere diversa da quella di anagrafica
            //al DataManager viene passata la OFG di apparato. 
            //Mi ricavo il numero di campioni presenti nella trace
            int numbOfSamples = GetTraceNumbOfSamplesInTrace(packet.msgCode, par1, deviceTime, ofg);
            if (numbOfSamples < 0)
            {
                return false;
            }

            byte shiftDay = 1;

            if (IsATodayTrace(packet.msgCode, par1))
            {
                shiftDay = 0;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: numbOfSamples: {numbOfSamples}");
            return EstraiTraceValuesToMeasureContainer(packet, deviceTime, shiftDay, par2, numbOfSamples);
        }

        private bool EstraiTraceValuesToMeasureContainer(SnamPacket packet, DateTime deviceTime, byte shiftDay, byte par2, int numbOfSamples)
        {
            byte[] packetByteArray = packet.StructToByteArray();

            OutType traceOutType = DecodeGrandezzaTrace(packet.msgCode, par2);
            if (traceOutType == OutType.None)
            {
                return false;
            }

            int index = 22;

            int kmolt = 1;
            SnamObjectDescriptor snamObjDesc = SnamObjectInfo.FindDescriptor(traceOutType);
            if (snamObjDesc != null)
            {
                kmolt = snamObjDesc.kmolt;
            }

            MeasureDescriptor measDesc;

            //Per estrarre i dati uso la OFG salvata nel DataManager. 
            //Questa OFG è stata passata al DataManager nel costruttore nel momento in cui è stato creato.
            //Prima di creare il DataManager la strategia ha letto la OFG dall'apparato ed ha verificato che fosse
            //uguale a quella di anagrafica. Se la OFG dell'apparato dovesse essere diversa da quella di anagrafica
            //al DataManager viene passata la OFG di apparato. 

            //Ricavo il timestamp del primo campione della trace
            // 1) Prendo la data corrente e tolgo OFG per riportarmi al giorno di riferimento
            // 2) Uso il metodo Date per prendere la data del giorno di riferimento alle 00:00
            // 3) Aggiungo lo shift del giorno determinato dal codice del messaggio (giorno corrente o precedente)
            //    In questo modo mi trovo alle ore 00:00 del giorno di riferimento della trace
            // 4) Aggiungo OFG per ripirtarmi al timestamp del primo campione
            DateTime startDateTime = deviceTime.AddHours(-ofg).Date.AddDays(-shiftDay).AddHours(ofg);

            int newIndex;
            for (int i = 0; i < numbOfSamples; i++)
            {
                newIndex = EstraiValore(packetByteArray, index, out ushort valore);

                measDesc = new MeasureDescriptor
                {
                    Grandezza = traceOutType,

                    //Assegno ad ogni measure descriptor il giusto timestamp. Considerando anche OFG.
                    Timestamp_R = startDateTime.AddMinutes(15 * (i + 1))
                };

                if (newIndex == index)
                {
                    measDesc.Check = ValidityCheck.Invalid;
                    measDesc.Valore = ushort.MaxValue;
                    index += 2;
                }
                else
                {
                    if (valore == 0xFFFF)
                    {
                        measDesc.Check = ValidityCheck.Invalid;
                        measDesc.Valore = ushort.MaxValue;
                    }
                    else
                    {
                        measDesc.Check = ValidityCheck.Ok;
                        measDesc.Valore = (double)valore / (double)kmolt;
                    }
                    index = newIndex;
                }
                MeasuresContainer.Add(measDesc);
            }
            return true;
        }

        #endregion


        #region Estrazione valori giornalieri mese corrente e precedente 0x0B

        private bool EstraiDatiDaily(SnamPacket packet, IStrategyResult sr)
        {
            //Codice 0x0B;
            if (packet.msgCode != SnamMsgCode.Daily)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: wrong extraction method for message {packet.msgCode}");
                return false;
            }

            byte[] packetByteArray = packet.StructToByteArray();

            //Estraggo i parametri che avevo inviato nella richiesta
            byte shiftMonth = packetByteArray[6];  //mese
            byte dayStart = packetByteArray[7];  //dayStart
            byte dayEnd = packetByteArray[8];  //dayEnd
            byte objectType = packetByteArray[9];  //object
            LoggerManager.Debug($"ID {sr.IDTLT}: shiftMonth:{shiftMonth} dayStart:{dayStart} dayEnd:{dayEnd} objectType:{objectType}");

            //Tento l'estrazione della tabella dati impianto
            int index = 10;
            if (!EstraiTabellaDatiImpianto(packetByteArray, sr, ref index))
            {
                return false;
            }

            //Ritorno indietro ed estraggo il device time perchè mi serve anche quando non estraggo la tabella dati impianto
            index = 15;

            //Estraggo il device time
            int newIndex = EstraiSnamDeviceDateTime(packetByteArray, index, out DateTime deviceTime);
            if (newIndex == index)
            {
                return false;
            }
            index = newIndex;


            //Mi ricavo il numero di campioni presenti nel pacchetto
            int numbOfSamples = dayEnd - dayStart;
            if (numbOfSamples < 0)
            {
                return false;
            }


            LoggerManager.Debug($"ID {sr.IDTLT}: numbOfSamples: {numbOfSamples}");
            EstraiDailyValuesToMeterReadings(packet, deviceTime, shiftMonth, dayStart, dayEnd, objectType, sr);
            return true;
        }


        private void EstraiDailyValuesToMeterReadings(SnamPacket packet, DateTime deviceTime, byte shiftMonth, byte dayStart, byte dayEnd, byte objectType, IStrategyResult sr)
        {
            byte[] packetByteArray = packet.StructToByteArray();

            //Estraggo la data del primo dei valori inviati nel pacchetto
            DateTime currentDay = deviceTime.AddDays(-deviceTime.Day + 1); //mi riporto al primo giorno del mese
            currentDay = currentDay.AddMonths(-shiftMonth); //aggiusto il mese
            currentDay = currentDay.AddDays(dayStart - 1).Date; //mi riporto alla data che c'era in dayStart

            int index = 24;
            OutType maxOutType = DecodeGrandezzaDaily(sr.IDTLT, true, objectType);
            OutType minOutType = DecodeGrandezzaDaily(sr.IDTLT, false, objectType);
            int maxKmolt = 1;
            SnamObjectDescriptor snamObjDesc = SnamObjectInfo.FindDescriptor(maxOutType);
            if (snamObjDesc != null)
            {
                maxKmolt = snamObjDesc.kmolt;
            }

            int minKmolt = 1;
            snamObjDesc = SnamObjectInfo.FindDescriptor(minOutType);
            if (snamObjDesc != null)
            {
                minKmolt = snamObjDesc.kmolt;
            }

            while ((currentDay.Day >= dayStart) && (currentDay.Day <= dayEnd))
            {
                EstraiMisuraDaily(packetByteArray, packet.addrLev3, maxOutType, maxKmolt, ref index, currentDay, sr);
                EstraiMisuraDaily(packetByteArray, packet.addrLev3, minOutType, minKmolt, ref index, currentDay, sr);
                currentDay = currentDay.AddDays(1);
            }
        }

        //Per estrarre i dati uso la OFG salvata nel DataManager. 
        //Questa OFG è stata passata al DataManager nel costruttore nel momento in cui è stato creato.
        //Prima di creare il DataManager la strategia ha letto la OFG dall'apparato ed ha verificato che fosse
        //uguale a quella di anagrafica. Se la OFG dell'apparato dovesse essere diversa da quella di anagrafica
        //al DataManager viene passata la OFG di apparato. 
        //Mi ricavo il numero di campioni presenti nella trace
        private void EstraiMisuraDaily(byte[] packetByteArray, byte addrLev3, OutType outType, int kmolt, ref int index, DateTime currentDay, IStrategyResult sr)
        {
            int hours;
            int minutes;

            MeterReading meterReading = new MeterReading
            {
                //Channel = addrLev3;
                PhysicalQuantity = outType
            };
            int newIndex = EstraiValore(packetByteArray, index, out ushort usResult);
            if (newIndex == index)
            {
                meterReading.Check = ValidityCheck.Invalid;
                meterReading.Value = ushort.MaxValue;
                meterReading.Timestamp = currentDay.AddHours(ofg);
                index += 2;
            }
            else
            {
                index = newIndex;
                if (usResult == 0xFFFF)
                {
                    meterReading.Value = ushort.MaxValue;
                    meterReading.Check = ValidityCheck.Invalid;
                    meterReading.Timestamp = currentDay.AddHours(ofg);
                    index += 2;
                }
                else
                {
                    //meterReading.Valore = usResult == 0 ? usResult : (float)usResult / kmolt;
                    meterReading.Value = usResult == 0 ? usResult : (double)usResult / (double)kmolt;
                    //meterReading.Valore = usResult;
                    meterReading.Check = ValidityCheck.Ok;
                    hours = packetByteArray[index++];
                    minutes = packetByteArray[index++];
                    meterReading.Timestamp = currentDay.AddHours(hours);
                    meterReading.Timestamp = meterReading.Timestamp.AddMinutes(minutes);
                }
            }
            sr.Readings.Add(meterReading);
        }


        private OutType DecodeGrandezzaDaily(string id, bool max, byte objectType)
        {
            OutType retVal = OutType.None;
            switch (objectType)
            {
                case 1:
                    retVal = max ? OutType.Pu_max : OutType.Pu_min;
                    break;

                case 2:
                    retVal = max ? OutType.P_max : OutType.P_min;
                    break;

                case 3:
                    retVal = max ? OutType.T_max : OutType.T_min;
                    break;

                default:
                    LoggerManager.Warn($"ID {id}: Invalid value for parameter \"object type\" {objectType}");
                    break;
            }
            return retVal;
        }

        #endregion


        #region Estrazione dati traceQ messaggi 0x05 e 0x06

        private bool EstraiDatiQTraces(SnamPacket packet, IStrategyResult sr)
        {
            //Codice 0x05, 0x06
            if (!((packet.msgCode == SnamMsgCode.TraceQLastDay) || (packet.msgCode == SnamMsgCode.TraceQCurrentDay)))
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: wrong extraction method for message {packet.msgCode}");
                return false;
            }

            byte[] packetByteArray = packet.StructToByteArray();

            //Estraggo i parametri che avevo inviato nella richiesta
            byte par1 = packetByteArray[6];
            byte par2 = packetByteArray[7];

            //Tento l'estrazione della tabella dati impianto
            int index = 8;
            if (!EstraiTabellaDatiImpianto(packetByteArray, sr, ref index))
            {
                return false;
            }

            //Ritorno indietro ed estraggo il device time perchè mi serve anche quando non estraggo la tabella dati impianto
            index = 13;

            //Estraggo il device time
            int newIndex = EstraiSnamDeviceDateTime(packetByteArray, index, out DateTime deviceTime);
            if (newIndex == index)
            {
                return false;
            }
            index = newIndex;

            //Mi ricavo il numero di campioni presenti nella traceQ
            int numbOfSamples = GetTraceNumbOfSamplesInTraceQ(packet.msgCode, par1, par2);
            if (numbOfSamples < 0)
            {
                return false;
            }

            byte shiftDay = 1;

            if (IsATodayTrace(packet.msgCode, par1))
            {
                shiftDay = 0;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: numbOfSamples: {numbOfSamples}");
            EstraiTraceQValuesToMeasureContainer(packet, deviceTime, shiftDay, par1, numbOfSamples);
            return true;
        }


        private bool EstraiTraceQValuesToMeasureContainer(SnamPacket packet, DateTime deviceTime, byte shiftDay, byte par1, int numbOfSamples)
        {
            byte[] packetByteArray = packet.StructToByteArray();

            int index = 22;

            int kmolt = 1;
            SnamObjectDescriptor snamObjDesc = SnamObjectInfo.FindDescriptor(OutType.Qb_15);
            if (snamObjDesc != null)
            {
                kmolt = snamObjDesc.kmolt;
            }

            MeasureDescriptor measDesc;

            //Per estrarre i dati uso la OFG salvata nel DataManager. 
            //Questa OFG è stata passata al DataManager nel costruttore nel momento in cui è stato creato.
            //Prima di creare il DataManager la strategia ha letto la OFG dall'apparato ed ha verificato che fosse
            //uguale a quella di anagrafica. Se la OFG dell'apparato dovesse essere diversa da quella di anagrafica
            //al DataManager viene passata la OFG di apparato. 

            //Ricavo il timestamp del primo campione della trace
            // 1) Prendo la data corrente e tolgo OFG per riportarmi al giorno di riferimento
            // 2) Uso il metodo Date per prendere la data del giorno di riferimento alle 00:00
            // 3) Aggiungo lo shift del giorno determinato dal codice del messaggio (giorno corrente o precedente)
            //    In questo modo mi trovo alle ore 00:00 del giorno di riferimento della trace
            // 4) Aggiungo OFG per riportarmi al timestamp del primo campione
            DateTime startDateTime = deviceTime.AddHours(-ofg).Date.AddDays(-shiftDay).AddHours(ofg);

            int newIndex;
            for (int i = 0; i < numbOfSamples; i++)
            {
                newIndex = EstraiValore3Bytes(packetByteArray, index, out uint valore);

                measDesc = new MeasureDescriptor
                {
                    Grandezza = OutType.Qb_15,

                    //Assegno ad ogni measure descriptor il giusto timestamp. Considerando anche OFG.
                    Timestamp_R = startDateTime.AddMinutes(15 * (i + par1))
                };

                if (newIndex == index)
                {
                    measDesc.Check = ValidityCheck.Invalid;
                    measDesc.Valore = 0xFFFFFF;
                    index += 3;
                }
                else
                {
                    if (valore == 0xFFFFFF)
                    {
                        measDesc.Check = ValidityCheck.Invalid;
                        measDesc.Valore = 0xFFFFFF;
                    }
                    else
                    {
                        measDesc.Check = ValidityCheck.Ok;
                        measDesc.Valore = (double)valore / (double)kmolt;
                    }
                    index = newIndex;
                }
                MeasuresContainer.Add(measDesc);
            }
            return true;
        }
        #endregion


        #region Estrazione dati giornalieri messaggi 0x01 e 0x02

        private bool EstraiDatiGiornalieri(SnamPacket packet, IStrategyResult sr)
        {
            //Codice 0x01, 0x02
            if (!((packet.msgCode == SnamMsgCode.DailyCurrentMonth) || (packet.msgCode == SnamMsgCode.DailyLastMonth)))
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: wrong extraction method for message {packet.msgCode}");
                return false;
            }

            DateTime firstDayOfMonth = DateTime.Today;
            firstDayOfMonth = firstDayOfMonth.AddDays(-firstDayOfMonth.Day + 1);
            if (packet.msgCode == SnamMsgCode.DailyLastMonth)
            {
                firstDayOfMonth = firstDayOfMonth.AddMonths(-1);
            }

            byte[] packetByteArray = packet.StructToByteArray();

            //Estraggo i parametri che avevo inviato nella richiesta
            byte par1 = packetByteArray[6];
            byte par2 = packetByteArray[7];

            //Tento l'estrazione della tabella dati impianto
            int index = 8;
            if (!EstraiTabellaDatiImpianto(packetByteArray, sr, ref index))
            {
                return false;
            }

            DateTime currentDay;
            for (byte i = par1; i < par2; i++)
            {
                currentDay = firstDayOfMonth.AddDays(i - 1);  //Devo forse aggiungere un giorno?? Il solito problema della assegnazione della data                
                EstraiDatiGiornoToMeterReadings(packetByteArray, packet.addrLev3, ref index, currentDay, sr);
            }

            return true;
        }

        #region Estrazione dati giornalieri in MeasureContainer (non usato)

        //Estrae i valori e li inserisce nel measure container dove possono venire post-processati prima di creare le meterReadings
        //Almeno per adesso non serve, quindi scrivo dei metodi omolighi che estraggono il dato e li mettono direttamente nelle MeterReadings
        private bool EstraiDatiGiornoToMeasureContainer(byte[] packetByteArray, byte addrLev3, ref int index, DateTime currentDay)
        {
            //Salto la diagnostica e mi sposto sul primo volume
            index += 2;

            //Estrazione Volume non corretto
            EstraiVolumeGiornalieroToMeasureContainer(packetByteArray, addrLev3, ref index, currentDay, OutType.Vm_g);


            //Estrazione Volume corretto
            EstraiVolumeGiornalieroToMeasureContainer(packetByteArray, addrLev3, ref index, currentDay, OutType.Vb_g);


            //Estrazione Portata massima ed orario della portata massima
            EstrazionePortataMaxMinGiornalieraToMeasureContainer(packetByteArray, addrLev3, ref index, currentDay, OutType.Qbc_max_g);


            //Salto il volume oltre la soglia massima ed il numero di superamenti del limite
            index += 5;

            //Estrazione Portata minima
            EstrazionePortataMaxMinGiornalieraToMeasureContainer(packetByteArray, addrLev3, ref index, currentDay, OutType.Qbc_min_g);


            //Salto il volume oltre la soglia minima ed il numero di superamenti del limite
            index += 5;

            return true;
        }

        private bool EstraiVolumeGiornalieroToMeasureContainer(byte[] packetByteArray, byte addrLev3, ref int index, DateTime currentDay, OutType outType)
        {
            MeasureDescriptor measDesc;
            measDesc = new MeasureDescriptor
            {
                Grandezza = outType,
                Timestamp_R = currentDay
            };

            //Il timestamp dei volumi giornalieri deve essere ad OFG.
            measDesc.Timestamp_R = measDesc.Timestamp_R.AddHours(ofg);
            int newIndex = EstraiValore(packetByteArray, index, out uint uiVal);
            measDesc.Valore = uiVal;
            if (newIndex == index + 4)
            {
                measDesc.Check = ValidityCheck.Ok;
            }
            else
            {
                measDesc.Check = ValidityCheck.Invalid;
                measDesc.Valore = uint.MaxValue;
                newIndex = index + 4;
            }
            MeasuresContainer.Add(measDesc);
            index = newIndex;
            return true;
        }

        private bool EstrazionePortataMaxMinGiornalieraToMeasureContainer(byte[] packetByteArray, byte addrLev3, ref int index, DateTime currentDay, OutType outType)
        {
            MeasureDescriptor measDesc;
            measDesc = new MeasureDescriptor
            {
                Grandezza = outType,
                Timestamp_R = currentDay
            };

            int newIndex = EstraiValore3Bytes(packetByteArray, index, out uint uiVal);
            measDesc.Valore = uiVal;
            if (newIndex == index + 3)
            {
                measDesc.Check = ValidityCheck.Ok;
            }
            else
            {
                measDesc.Check = ValidityCheck.Invalid;
                measDesc.Valore = 0xFFFFFF;
                newIndex = index + 3;
            }
            index = newIndex;

            //Estrazione Ora di portata massima
            byte numbOfQuarters = packetByteArray[index++];
            int hours = numbOfQuarters / 4;
            int minutes = (numbOfQuarters % 4) * 15;
            //Il conteggio dei quarti d'ora per l'orario dei picchi di portata deve essere fatto dalla mezzanotte e non da OFG
            measDesc.Timestamp_R = measDesc.Timestamp_R.AddHours(hours);
            measDesc.Timestamp_R = measDesc.Timestamp_R.AddMinutes(minutes);
            MeasuresContainer.Add(measDesc);

            return true;
        }

        #endregion

        #region Estrazione dati giornalieri in MeterReadings

        //Estrae i valori e li inserisce direttamente nelle meterReading della IStrategyResult. Se venisse fuori il bisogno di
        //qualche post-process posso usare i metodi omologhi che estraggono il dato e li mettono nel measure container.
        private bool EstraiDatiGiornoToMeterReadings(byte[] packetByteArray, byte addrLev3, ref int index, DateTime currentDay, IStrategyResult sr)
        {
            //Salto la diagnostica e mi sposto sul primo volume
            index += 2;

            //Estrazione Volume non corretto
            EstraiVolumeGiornalieroToMeterReadings(packetByteArray, addrLev3, ref index, currentDay, OutType.Vm_g, sr);


            //Estrazione Volume corretto
            EstraiVolumeGiornalieroToMeterReadings(packetByteArray, addrLev3, ref index, currentDay, OutType.Vb_g, sr);


            //Estrazione Portata massima ed orario della portata massima
            EstrazionePortataMaxMinGiornalieraToMeterReadings(packetByteArray, addrLev3, ref index, currentDay, OutType.Qbc_max_g, sr);


            //Salto il volume oltre la soglia massima ed il numero di superamenti del limite
            index += 5;

            //Estrazione Portata minima
            EstrazionePortataMaxMinGiornalieraToMeterReadings(packetByteArray, addrLev3, ref index, currentDay, OutType.Qbc_min_g, sr);


            //Salto il volume oltre la soglia minima ed il numero di superamenti del limite
            index += 5;

            return true;
        }

        private bool EstraiVolumeGiornalieroToMeterReadings(byte[] packetByteArray, byte addrLev3, ref int index, DateTime currentDay, OutType outType, IStrategyResult sr)
        {
            MeterReading mr = new MeterReading
            {
                PhysicalQuantity = outType,
                Timestamp = currentDay
            };

            //Il timestamp dei volumi giornalieri deve essere ad OFG.
            mr.Timestamp = mr.Timestamp.AddHours(ofg);
            //mr.Channel = addrLev3;
            int newIndex = EstraiValore(packetByteArray, index, out uint uiVal);
            mr.Value = uiVal;
            if (newIndex == index + 4)
            {
                mr.Check = ValidityCheck.Ok;
            }
            else
            {
                mr.Check = ValidityCheck.Invalid;
                mr.Value = uint.MaxValue;
                newIndex = index + 4;
            }
            sr.Readings.Add(mr);
            index = newIndex;
            return true;
        }

        private bool EstrazionePortataMaxMinGiornalieraToMeterReadings(byte[] packetByteArray, byte addrLev3, ref int index, DateTime currentDay, OutType outType, IStrategyResult sr)
        {
            MeterReading mr = new MeterReading
            {
                PhysicalQuantity = outType,
                Timestamp = currentDay
                //Channel = addrLev3
            };

            int newIndex = EstraiValore3Bytes(packetByteArray, index, out uint uiVal);
            mr.Value = uiVal;
            if (newIndex == index + 3)
            {
                mr.Check = ValidityCheck.Ok;
            }
            else
            {
                mr.Check = ValidityCheck.Invalid;
                mr.Value = 0xFFFFFF;
                newIndex = index + 3;
            }
            //MeasuresContainer.Add(measDesc);
            index = newIndex;

            //Estrazione Ora di portata massima
            byte numbOfQuarters = packetByteArray[index++];
            int hours = numbOfQuarters / 4;
            int minutes = (numbOfQuarters % 4) * 15;
            //Il conteggio dei quarti d'ora per l'orario dei picchi di portata deve essere fatto dalla mezzanotte e non da OFG
            //Vedi nota 5 pag 5 documentazione FIOMEC COMPUTER
            mr.Timestamp = mr.Timestamp.AddHours(hours);
            mr.Timestamp = mr.Timestamp.AddMinutes(minutes);
            sr.Readings.Add(mr);

            return true;
        }

        #endregion

        #endregion


        #region Estrazione tabella dati calcolati (o istantanei): messaggio 0x07

        //Attenzione: questa tabella varia da apparato ad apparato.
        private bool EstraiDatiCalcolati(SnamPacket packet, IStrategyResult sr)
        {
            if (packet.msgCode != SnamMsgCode.ComputedData)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: wrong extraction method for message {packet.msgCode}");
                return false;
            }

            byte[] packetByteArray = packet.StructToByteArray();

            //Tento l'estrazione della tabella dati impianto
            int index = 6;
            if (!EstraiTabellaDatiImpianto(packetByteArray, sr, ref index))
            {
                return false;
            }

            return EstraiTabellaDatiCalcolati(packetByteArray, sr, ref index);
        }
        #endregion


        #region Estrazione tabella dati programmati: messaggio 0x08

        //Attenzione: questa tabella varia da apparato ad apparato e nei floweb è diversa da quella descritta nella documentazione in mio possesso.
        private bool EstraiDatiProgrammati(SnamPacket packet, IStrategyResult sr)
        {
            if (packet.msgCode != SnamMsgCode.ProgrammedData)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: wrong extraction method for message {packet.msgCode}");
                return false;
            }

            byte[] packetByteArray = packet.StructToByteArray();

            //Tento l'estrazione della tabella dati impianto
            int index = 6;
            if (!EstraiTabellaDatiImpianto(packetByteArray, sr, ref index))
            {
                return false;
            }

            return EstraiTabellaDatiProgrammati(packetByteArray, sr, ref index);
        }
        #endregion

        #region Estrazione tabella dati correnti per controllo: messaggio 0x0C

        /// <summary>
        /// estrazione tabella dati correnti per controllo: messaggio 0x0C
        /// </summary>
        /// <returns></returns>
        private bool EstraiDatiCorrentiPerControllo(SnamPacket packet, IStrategyResult sr)
        {
            if (packet.msgCode != SnamMsgCode.CurrentControl)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: wrong extraction method for message {packet.msgCode}");
                return false;
            }

            byte[] packetByteArray = packet.StructToByteArray();
            int index = 6;

            return EstraiTabellaDatiCorrentiPerControllo(packetByteArray, sr, ref index);
        }
        #endregion


        #region Metodi di ausilio

        private bool IsATraceMessage(SnamMsgCode msgCode)
        {
            return ((msgCode == SnamMsgCode.Traces) || (msgCode == SnamMsgCode.TraceQLastDay) || (msgCode == SnamMsgCode.TraceQCurrentDay));
        }


        private bool IsATodayTrace(SnamMsgCode msgCode, byte day)
        {
            if (msgCode == SnamMsgCode.TraceQLastDay)
                return false;

            //day: 0 == oggi   1 = ieri
            if ((msgCode == SnamMsgCode.Traces) && (day != 0))
                return false;

            return true;
        }

        private int GetTraceNumbOfSamplesInTrace(SnamMsgCode msgCode, byte day, DateTime deviceTime, int oraInizioGiorno)
        {
            //Codice 0x0A;
            if (msgCode != SnamMsgCode.Traces)
            {
                LoggerManager.Warn($"Wrong mathod to calculate numb of samples for message {msgCode}");
                return -1;
            }

            byte retVal = 96;

            //Trace generica giornaliera giorno corrente
            //Anche in questo caso potrei considerare tutti i 96 campioni perchè la specifica
            //dice che "Il sistema risponde con i dati di tutto il giorno" 
            if ((msgCode == SnamMsgCode.Traces) && (day == 0))
            {
                //DateTime ofgDateTime = deviceTime.Date.AddHours(oraInizioGiorno);
                //Ricavo il timestamp del primo campione della trace
                // 1) Prendo la data corrente e tolgo OFG per riportarmi al giorno di riferimento
                // 2) Uso il metodo Date per prendere la data del giorno di riferimento alle 00:00
                // 3) Aggiungo lo shift del giorno determinato dal codice del messaggio (giorno corrente o precedente)
                //    In questo modo mi trovo alle ore 00:00 del giorno di riferimento della trace
                // 4) Aggiungo OFG per riportarmi al timestamp del primo campione
                DateTime ofgDateTime = deviceTime.AddHours(-oraInizioGiorno).Date/*.AddDays(-shiftDay)*/.AddHours(oraInizioGiorno);
                TimeSpan interval = deviceTime - ofgDateTime;
                retVal = (byte)(interval.TotalMinutes / 15);
            }

            return retVal;
        }

        private int GetTraceNumbOfSamplesInTraceQ(SnamMsgCode msgCode, byte par1, byte par2)
        {
            //Codice 0x05, 0x06
            if (!((msgCode == SnamMsgCode.TraceQLastDay) || (msgCode == SnamMsgCode.TraceQCurrentDay)))
            {
                LoggerManager.Warn($"Wrong mathod to calculate numb of samples for message {msgCode}");
                return -1;
            }

            return par2 - par1 + 1;
        }

        //Se dovessi ampliare ed usare questo metodo anche per altri messaggi potrebbe valer la pena metterlo 
        //statico nella classe SnamObjectInfo
        private OutType DecodeGrandezzaTrace(SnamMsgCode msgCode, byte grandezza)
        {
            OutType retVal = OutType.None;
            switch (msgCode)
            {
                case SnamMsgCode.TraceQCurrentDay:
                case SnamMsgCode.TraceQLastDay:
                    retVal = OutType.Qb_15; //Q media in sm3/h
                    break;

                case SnamMsgCode.Traces:
                    switch (grandezza)
                    {
                        case 1:
                            //Pressione di consegna
                            retVal = OutType.Pu_15;
                            break;

                        case 2:
                            //Pressione di misura
                            retVal = OutType.P_15;
                            break;

                        case 3:
                            //Temperatura di misura
                            retVal = OutType.T_15;
                            break;
                    }
                    break;

                default:
                    break;
            }
            return retVal;
        }

        #endregion

        #region Tabella dati correnti per controllo

        /// <summary>
        /// Crea SnamTableEntry che rappresenta una Lettura test box 0x0C
        /// </summary>
        /// <returns></returns>
        private static SnamTableEntry[] GetCurrentControlTable()
        {
            if (currentControlTable == null)
                CreateCurrentControlTable();
            return currentControlTable;
        }

        /// <summary>
        /// popolazione SnamTableEntry per Lettura TestBox 0x0C
        /// </summary>
        private static void CreateCurrentControlTable()
        {
            currentControlTable = new SnamTableEntry[]
            {
                new SnamTableEntry(SnamObjectCode.PressMisura, 2, 100), // ?? Pressione misurata bar (centesimi di bar)
                new SnamTableEntry(SnamObjectCode.TempKelvin, 2, 100), // temperatura kelvin (centesimi di grado)
                new SnamTableEntry(SnamObjectCode.None, 2, 100),//ignorato (pressione differenziale)
                new SnamTableEntry(SnamObjectCode.TotalizzatoreCorretto, 4, 1),
                new SnamTableEntry(SnamObjectCode.TotalizzatoreMisurato, 4, 1)
            };
        }

        /// <summary>
        /// Estrazione pacchetto Lettura TestBox 0x0C
        /// </summary>
        /// <returns> True se andato a buon fine</returns>
        private bool EstraiTabellaDatiCorrentiPerControllo(byte[] packetByteArray, IStrategyResult sr, ref int index)
        {
            SnamTableEntry[] tableDescription = GetCurrentControlTable();
            if ((tableDescription == null) || (tableDescription.Length == 0))
                return false;


            foreach (SnamTableEntry te in tableDescription)
            {
                ExtractTableEntry(packetByteArray, sr, ref index, te);
            }

            return true;
        }
        #endregion

        #region Tabella dati impianto

        private static SnamTableEntry[] GetSystemTable()
        {
            if (systemTable == null)
                CreateSystemTable();
            return systemTable;
        }

        private static void CreateSystemTable()
        {
            systemTable = new SnamTableEntry[]
            {
                new SnamTableEntry(SnamObjectCode.CodiceRemi, 4, 1),
                new SnamTableEntry(SnamObjectCode.SysConfig, 1, 1),
                new SnamTableEntry(SnamObjectCode.CallDateTime, 5, 1),
                new SnamTableEntry(SnamObjectCode.None, 2, 1), //Salto l'intervallo di stampa
                new SnamTableEntry(SnamObjectCode.CurrDiag, 2, 1),
            };
        }

        private bool EstraiTabellaDatiImpianto(byte[] packetByteArray, IStrategyResult sr, ref int index)
        {
            //Il clock lo estraggo nel primo pacchetto e non lo sovrascrivo più.
            //così facendo non scrivo mai nemmeno il PDR che non viene salvato in config e così evita
            //scritture nella tabella ad ogni chiamata
            if (sr.InternalInfo.clockValue != null)
            {
                index += 14;
                return true;
            }

            SnamTableEntry[] tableDescription = GetSystemTable();

            if ((tableDescription == null) || (tableDescription.Length == 0))
                return false;

            foreach (SnamTableEntry te in tableDescription)
            {
                ExtractTableEntry(packetByteArray, sr, ref index, te);
            }

            return true;
        }

        #endregion Tabella dati impianto

        #region Tabella dati calcolati

        protected virtual SnamTableEntry[] GetComputedDataTable()
        {
            LoggerManager.Warn("Base method was called");
            return null;
        }


        private bool EstraiTabellaDatiCalcolati(byte[] packetByteArray, IStrategyResult sr, ref int index)
        {
            SnamTableEntry[] tableDescription = GetComputedDataTable();

            if ((tableDescription == null) || (tableDescription.Length == 0))
                return false;

            foreach (SnamTableEntry te in tableDescription)
            {
                ExtractTableEntry(packetByteArray, sr, ref index, te);
            }

            return true;
        }

        #endregion tabella dati calcolati


        #region Tabella dati programmati

        protected virtual SnamTableEntry[] GetProgrammedDataTable()
        {
            LoggerManager.Warn("Base method was called");
            return null;
        }


        VolumeConversionGroup VolumeConversion;
        private bool EstraiTabellaDatiProgrammati(byte[] packetByteArray, IStrategyResult sr, ref int index)
        {
            SnamTableEntry[] tableDescription = GetProgrammedDataTable();

            if ((tableDescription == null) || (tableDescription.Length == 0))
                return false;

            VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            foreach (SnamTableEntry te in tableDescription)
            {
                ExtractTableEntry(packetByteArray, sr, ref index, te);
            }

            return true;
        }

        #endregion Tabella dati programmati


        #region Estrazioni table entry

        private bool ExtractTableEntry(byte[] packetByteArray, IStrategyResult sr, ref int index, SnamTableEntry te)
        {
            int newIndex;
            double dVal = 0;
            switch (te.snamObj)
            {
                case SnamObjectCode.None:
                    index += te.length;
                    return true;

                case SnamObjectCode.CallDateTime:
                    EstraiClock(packetByteArray, sr, ref index);
                    break;

                case SnamObjectCode.CurrDiag:
                    ushort diagCorr;
                    newIndex = EstraiValore(packetByteArray, index, out diagCorr);
                    if (newIndex == index)
                    {
                        return false;
                    }
                    index = newIndex;
                    EstraiDiagnostica(diagCorr, sr);
                    break;

                default:
                    if (!ExtractDefault(packetByteArray, ref index, ref dVal, te))
                    {
                        return false;
                    }
                    StoreValueDefault(dVal, sr, te);
                    break;
            }
            LoggerManager.Warn($"Extracted value {dVal} for {te.snamObj} ");

            return true;
        }

        private bool ExtractDefault(byte[] packetByteArray, ref int index, ref double dVal, SnamTableEntry te)
        {
            uint uiVal;
            int newIndex;
            switch (te.length)
            {
                case 1:
                    uiVal = packetByteArray[index];
                    newIndex = index + 1;
                    break;

                case 2:
                    ushort usVal;
                    newIndex = EstraiValore(packetByteArray, index, out usVal);
                    uiVal = usVal;
                    break;

                case 3:
                    newIndex = EstraiValore3Bytes(packetByteArray, index, out uiVal);
                    break;

                case 4:
                    newIndex = EstraiValore(packetByteArray, index, out uiVal);
                    break;

                default:
                    return false;
            }
            dVal = (double)uiVal / te.kmolt;
            if (newIndex != index + te.length)
                return false;

            index = newIndex;
            LoggerManager.Warn($"Extracted double value {dVal} for {te.snamObj} ");
            return true;
        }

        /// <summary>
        /// Aggiunge alla IStrategyResult un meter reading
        /// </summary>
        private void StoreMeterReading(double dVal, OutType readingType, IStrategyResult sr)
        {
            sr.Readings.Add(new MeterReading() { Value = dVal, PhysicalQuantity = readingType, Check = ValidityCheck.Ok, Timestamp = DateTime.Now });
        }

        private void StoreValueDefault(double dVal, IStrategyResult sr, SnamTableEntry te)
        {
            bool stored = true;
            switch (te.snamObj)
            {
                case SnamObjectCode.OFG:
                    if (!sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour.HasValue)
                    {
                        sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour = (int)dVal;
                    }
                    break;

                case SnamObjectCode.ZS:
                    VolumeConversion.Z_i = dVal;
                    break;

                case SnamObjectCode.RhoS:
                    VolumeConversion.RELDENSITY = dVal;
                    break;

                case SnamObjectCode.CO2:
                    VolumeConversion.CO2C = dVal;
                    break;

                case SnamObjectCode.N2:
                    VolumeConversion.N2C = dVal;
                    break;

                case SnamObjectCode.PC:
                    VolumeConversion.PCS = dVal;
                    break;

                case SnamObjectCode.CodiceRemi:
                    sr.CurrentDeviceConfiguration.PDR = ((uint)dVal).ToString("D8");
                    break;

                case SnamObjectCode.TotalizzatoreCorretto:
                    StoreMeterReading(dVal, OutType.Tot_Vb, sr);
                    break;

                case SnamObjectCode.TotalizzatoreMisurato:
                    StoreMeterReading(dVal, OutType.Tot_Vm, sr);
                    break;

                //case SnamObjectCode.SysConfig:
                //    if (Enum.IsDefined(typeof(SnamDeviceType), ((byte)fVal)))
                //    {
                //        mySnamDeviceType = (SnamDeviceType)((byte)fVal);
                //        LoggerManager.Debug($"ID {sr.IDTLT}: Device type: {fVal} that is: {mySnamDeviceType.ToString()}");
                //    }
                //    else
                //    {
                //        mySnamDeviceType = SnamDeviceType.None;
                //        LoggerManager.Debug($"ID {sr.IDTLT}: Device type: {fVal} is unknown");
                //    }
                //    break;

                default:
                    stored = false;
                    break;
            }
            string storedS = stored ? string.Empty : "NOT";
            LoggerManager.Debug($"ID {sr.IDTLT}: SnamObject: {te.snamObj}  Value: {dVal} {storedS} stored");
        }

        #endregion

        #region PostProcess

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            if (smartGridExtraction)
            {
                GroupMeasuresInSingleSample(sr);
            }
            else
            {
                GroupMeasuresInMeterTrace(sr, OutType.Qb_15, OutType.Qb_h);
                GroupMeasuresInMeterTrace(sr, OutType.T_15, OutType.T_h);
                GroupMeasuresInMeterTrace(sr, OutType.Pu_15, OutType.Pu_h);
                GroupMeasuresInMeterTrace(sr, OutType.P_15, OutType.P_h);
            }
        }


        #region Raggruppamento dei Measures Descriptors in MeterTrace

        //Attenzione! La gestione delle date va bene solo per trace quartorarie o orarie.
        private void GroupMeasuresInMeterTrace(IStrategyResult sr, OutType samplesOutType, OutType traceOutType)
        {
            DataHelper.Period period = DataHelper.GetPeriodFromOutType(traceOutType);
            int traceLen = 25;
            if (period == DataHelper.Period.QuarterHour)
                traceLen = 100;

            ////Nel caso di trace quartorarie devo produrre una metertrace per ogni giorno in cui ho dei campioni.
            //List<DateTime> dates = new List<DateTime>();
            //foreach (MeasureDescriptor smd in MeasuresContainer.Where(smd => (smd.Grandezza == samplesOutType) && (!dates.Contains(smd.Timestamp_R))))
            //{
            //    dates.Add(smd.Timestamp_R);
            //}

            //List<DateTime> dates = MeasuresContainer.Where(smd => (smd.Grandezza == samplesOutType)).Select(smd1 => smd1.Timestamp_R).Distinct().ToList();
            List<DateTime> dates = MeasuresContainer.Where(smd => (smd.Grandezza == samplesOutType)).Select(smd1 => smd1.Timestamp_R.AddHours(-ofg).AddMinutes(-15).Date).Distinct().ToList();

            List<MeasureDescriptor> samplesOfDay = new List<MeasureDescriptor>();
            if (dates.Count == 0)
                return;

            DateTime earliestDay = dates.Min(date => date);
            foreach (DateTime d in dates)
            {
                LoggerManager.Debug(d.ToString());
                samplesOfDay = MeasuresContainer.OfType<MeasureDescriptor>().Where((smd) => (smd.Grandezza == samplesOutType) && (smd.Timestamp_R.AddHours(-ofg).AddMinutes(-15).Date == d)).OrderBy(smd1 => smd1.Timestamp_R).ToList();
                MeterTrace meterTrace = new MeterTrace();

                meterTrace.TraceReadingTime = DateTime.Now; //Oppure deviceTime? NO. In CTR è DateTime.Now.
                meterTrace.SummerTime = false;
                meterTrace.Period = (byte)period;
                meterTrace.ReferenceDate = d;
                meterTrace.PhysicalQuantity = traceOutType;

                meterTrace.Check = Enumerable.Repeat(ValidityCheck.Null, traceLen).ToArray();
                meterTrace.TariffId = new byte[traceLen];
                meterTrace.Values = new double[traceLen];

                //Nel protocollo SNAM posso richiedere il giorno corrente o il giorno precedente,
                //quindi l'array dates sarà composto da due date: quelle del giorno corrente e
                //quella del giorno precedente. Se la data delle meterTrace su cui sto lavorando è
                //la data più vecchia allora significa che sto lavorando alla meterTrace del giorno 
                //precedente e devo mettere ForceWriting a true.
                if (d == earliestDay)
                    meterTrace.ForceWriting = true;

                if ((samplesOutType == OutType.Qb_15) && (traceOutType == OutType.Qb_h))
                {
                    //Dal momento che le portate quartorarie sono espresse in Smc/h per ottenere 
                    //il campione orario dai quattro campioni quartorari devo fare la media dei 4
                    //campioni, ossia sommarli e poi dividere per 4 il risultato della somma.
                    BuildHourlyTraceFromQuarters_AvarageMode(meterTrace, samplesOfDay);
                    LoggerManager.Debug($"ID {sr.IDTLT}: result:{LogHelper.DumpObject(meterTrace)}\n");

                    sr.Trace.Add(meterTrace);
                }
                else if (((samplesOutType == OutType.T_15) && (traceOutType == OutType.T_h)) ||
                          ((samplesOutType == OutType.P_15) && (traceOutType == OutType.P_h)) ||
                          ((samplesOutType == OutType.Pu_15) && (traceOutType == OutType.Pu_h)))
                {
                    //In questi casi come faccio ad estrarre il campione orario sulla base dei quatro campioni
                    //quartorari? 
                    //Se ogni campione quartorario fosse il risultato della media sul quarto d'ora allora,
                    //per ottenere il campione orario dovrei fare una media dei quattro campioni quartorari.
                    //Se invece il campione quartorario fosse solo il campionamento della grandezza istantanea
                    //presa allo scadere del quarto d'ora allora dovrei semplicemente prendere considerare solo
                    //i campioni presi allo scadere dell'ora.

                    ////Anche se forse non è il modo piu' giusto, per adesso provo a fare la media
                    //buildHourlyTraceFromQuarters_AvarageMode(meterTrace, samplesOfDay);
                    BuildHourlyTraceFromQuarters_SamplingMode(meterTrace, samplesOfDay);
                    LoggerManager.Debug($"ID {sr.IDTLT}: result:{LogHelper.DumpObject(meterTrace)}\n");
                    sr.Trace.Add(meterTrace);
                }

                MeasuresContainer.RemoveAll(md => samplesOfDay.Contains(md));
            }
        }

        private void BuildHourlyTraceFromQuarters_AvarageMode(MeterTrace meterTrace, List<MeasureDescriptor> samplesOfDay)
        {
            List<MeasureDescriptor> samplesInHour;
            int hourlySampleIndex = 0;  //Hourly Sample Index: indice nell'array di campioni orari
            ValidityCheck hourlySampleCheck = ValidityCheck.Null;
            MeasureDescriptor currentQuarterSample = null;

            uint valueForInvalidSample = uint.MaxValue;
            if (meterTrace.PhysicalQuantity == OutType.Qb_h)
                valueForInvalidSample = 0xFFFFFF;


            //Calcolo il timestamp del campione più vecchio. 
            //Auspicabilmente è quello di OFG + 15 minuti ma non è detto.
            //I primi campioni del giorno potrebbero mancare.
            DateTime firstSampleTime = samplesOfDay.Min(s => s.Timestamp_R);
            //Risalgo alla data di riferimento del primo campione che ho.
            firstSampleTime = firstSampleTime.AddHours(-ofg).AddMinutes(-15).Date;
            //Da questa ricavo il timestamp del primo campione del giorno.
            firstSampleTime = firstSampleTime.AddHours(ofg).AddMinutes(15);
            //Calcolo anche il timestamp dell'ultimo campione del giorno
            DateTime lastSampleTime = firstSampleTime.AddMinutes(-15).AddDays(1);

            DateTime firstSampleTimeInHour = firstSampleTime;

            double hourlySampleValue;
            while (firstSampleTimeInHour < lastSampleTime)
            {
                //Recupero i quattro campioni dell'ora
                samplesInHour = new List<MeasureDescriptor>();
                for (int i = 0; i <= 3; i++)
                {
                    //samplesInHour.Add(samplesOfDay.FirstOrDefault(smd => smd.Timestamp_R == firstSampleTimeInHour.AddMinutes(i * 15)));
                    currentQuarterSample = samplesOfDay.FirstOrDefault(smd => smd.Timestamp_R == firstSampleTimeInHour.AddMinutes(i * 15));
                    if (currentQuarterSample != null)
                        samplesInHour.Add(currentQuarterSample);
                }

                if (samplesInHour.Count == 4)
                {
                    //Se ci sono tutti e quattro i campioni dell'ora allora estraggo valore e validità
                    if (samplesInHour.All(sample => sample.Check == ValidityCheck.Ok))
                    {
                        hourlySampleValue = samplesInHour.Sum(sample => sample.Valore / 4);
                        hourlySampleCheck = ValidityCheck.Ok;
                    }
                    else
                    {
                        hourlySampleValue = valueForInvalidSample;
                        hourlySampleCheck = ValidityCheck.Invalid;
                    }
                }
                else if (samplesInHour.Count == 0)
                {
                    //Se non c'è nessun campione, allora il pacchetto ricevuto è stato più corto. 
                    //capita con le richieste del giorno corrente. 
                    //Non ho nessun campione per questa ora indico che il campione orario non è stato ricevuto.
                    //Lascio la trace con valore 0 e check a null.
                    hourlySampleValue = 0;
                    hourlySampleCheck = ValidityCheck.Null;
                }
                else //if ((samplesInHour.Count > 0) && (samplesInHour.Count < 4))
                {
                    //Se ho solo alcuni dei quattro campioni quartorari non posso calcolare il campione
                    //orario. Questo capita quando sto chiedendo i dati del giorno corrente e la richiesta 
                    //è stata fatta un un momento in cui l'ultima ora non era ancora conclusa, quindi ho solo 
                    //alcuni dei campioni dell'ultia ora. Indico che il campione orario non è stato ricevuto 
                    //e lascio la trace con valore 0 e check a null. Non lo devo mettere invalido perchè nella
                    //richiesta di domani il campione ci sarà.
                    hourlySampleValue = 0;
                    hourlySampleCheck = ValidityCheck.Null;

                    //Per segnalare quale campione manca
                    for (int i = 0; i <= 3; i++)
                    {
                        DateTime missingSampleDt = firstSampleTimeInHour.AddMinutes(i * 15);
                        if (!samplesInHour.Any(sample => sample.Timestamp_R == missingSampleDt))
                        {
                            LoggerManager.Warn($"Missing quarter sample for {missingSampleDt}");
                        }
                    }
                }

                meterTrace.Values[hourlySampleIndex] = hourlySampleValue;
                meterTrace.Check[hourlySampleIndex] = hourlySampleCheck;
                hourlySampleIndex++;
                firstSampleTimeInHour = firstSampleTimeInHour.AddHours(1);
            }
        }


        private void BuildHourlyTraceFromQuarters_SamplingMode(MeterTrace meterTrace, List<MeasureDescriptor> samplesOfDay)
        {
            List<MeasureDescriptor> samples;

            //Calcolo il timestamp del campione più vecchio. Auspicabilmente è queli di OFG + 15 minuti ma non è detto.
            //I primi campiomi del giorno potrebero mancare.
            DateTime firstSampleTime = samplesOfDay.Min(s => s.Timestamp_R);
            //Risalgo alla data di riferimento del primo campione che ho.
            firstSampleTime = firstSampleTime.AddHours(-ofg).AddMinutes(-15).Date;
            //Da questa ricavo il timestamp del primo campione del giorno 
            firstSampleTime = firstSampleTime.AddHours(ofg).AddMinutes(15);

            int hourlySampleIndex;  //Hourly Sample Index: indice nell'array di campioni orari
            for (int i = 0; i < samplesOfDay.Count; i++)
            {
                //hourlySampleIndex = i / 4;
                samples = samplesOfDay.FindAll(smd => smd.Timestamp_R == firstSampleTime.AddMinutes(i * 15));

                if (i % 4 != 3)
                {
                    continue;
                }

                hourlySampleIndex = i / 4;

                //Aggiorno il valore del campione orario con il valore del campione quartorario
                if (samples.Count == 1)
                {
                    meterTrace.Values[hourlySampleIndex] = samples[0].Valore;
                    meterTrace.Check[hourlySampleIndex] = samples[0].Check;
                }
                else
                {
                    //Campione quartorario mancante o campione quartorario duplicato.
                    //dichiaro invalido il campione orario
                    meterTrace.Check[hourlySampleIndex] = ValidityCheck.Invalid;
                    if (meterTrace.PhysicalQuantity == OutType.Qb_h)
                        meterTrace.Values[hourlySampleIndex] = 0xFFFFFF;
                    else
                        meterTrace.Values[hourlySampleIndex] = uint.MaxValue;

                    if (samples.Count == 0)
                        LoggerManager.Warn($"Missinig {i}-th quarter sample");
                    else
                        LoggerManager.Warn($"Double {i}-th quarter sample");
                }
            }
        }

        #endregion Raggruppamento dei Measures Descriptors in MeterTrace

        #region Raggruppamento dei Measures Descriptors in SingleSample

        private void GroupMeasuresInSingleSample(IStrategyResult sr)
        {
            OutType[] quarterOutTypes = new OutType[] { OutType.Qb_15, OutType.Pu_15, OutType.P_15, OutType.T_15 };

            List<DateTime> dates = MeasuresContainer.Select(smd1 => smd1.Timestamp_R.AddHours(-ofg).AddMinutes(-15).Date).Distinct().ToList();

            foreach (MeasureDescriptor md in MeasuresContainer.Where(smd => (quarterOutTypes.Contains(smd.Grandezza))))
            {
                sr.SamplesList.Add(new SingleSample()
                {
                    TimeStamp = md.Timestamp_R,
                    PhysicalQuantity = DataHelper.GetOutTypeForSingleSample(md.Grandezza),
                    Value = md.Valore
                });
            }
        }
        #endregion Raggruppamento dei Measures Descriptors in SingleSample

        #endregion

        #region Metodi di estrazione di valori semplici riutilizzabili o riutilizzati

        private static int EstraiSnamDeviceDateTime(byte[] buffer, int iOffset, out DateTime dtResult)
        {

            int error = iOffset;
            if (buffer == null || buffer.Length < iOffset + 5)
            {
                dtResult = DateTime.MaxValue;
                return error;
            }
            int iYear, iMonth, iDay, iHour, iMinute;
            iDay = buffer[iOffset++];
            iMonth = buffer[iOffset++];
            iYear = buffer[iOffset++] + 2000;
            iHour = buffer[iOffset++];
            iMinute = buffer[iOffset++];
            if (!CalendarHelper.IsAValidDate(iYear, iMonth, iDay, iHour, iMinute, 00))
            {
                dtResult = DateTime.MaxValue;
                return error;
            }
            dtResult = new DateTime(iYear, iMonth, iDay, iHour, iMinute, 00);

            return iOffset;
        }

        private bool EstraiClock(byte[] packetByteArray, IStrategyResult sr, ref int index)
        {
            int newIndex = EstraiSnamDeviceDateTime(packetByteArray, index, out DateTime deviceTime);
            if (newIndex == index)
            {
                return false;
            }
            index = newIndex;

            if (sr.InternalInfo.clockValue == null)
            {
                //Salvo il clock nella InternalInfo
                sr.InternalInfo.clockValue = new ClockValue();
                sr.InternalInfo.clockValue.When = deviceTime;
                sr.InternalInfo.clockValue.Gmt = 1;
                //La cabina Remi gestisce l'ora legale?
                sr.InternalInfo.clockValue.IsLegal = false;
            }
            else
                LoggerManager.Debug($"Clock already present");

            return true;
        }

        public bool EstraiClockFromQtraceMessage(SnamPacket receivedPacket, IStrategyResult sr)
        {
            if ((receivedPacket.msgCode != SnamMsgCode.TraceQCurrentDay) && (receivedPacket.msgCode != SnamMsgCode.TraceQLastDay))
                return false;

            byte[] packetByteArray = receivedPacket.StructToByteArray();
            int index = 13;
            return EstraiClock(packetByteArray, sr, ref index);
        }


        public static bool EstraiCodiceRemiFromQtraceMessage(byte[] packetByteArray, out string remiCode)
        {
            int index = 2;
            //Se index non cambia l'estrazione è fallita
            return EstraiCodiceRemi(packetByteArray, index, out remiCode) != index;
        }


        private static int EstraiCodiceRemi(byte[] packetByteArray, int index, out string remiCode)
        {
            if (EstraiValore(packetByteArray, index, out uint usRemiCode) == index)
            {
                remiCode = null;
            }
            else
            {
                remiCode = usRemiCode.ToString("D8");
                index += 4;
            }
            return index;
        }

        public static bool EstraiInitDataFromQtraceMessage(byte[] packetByteArray, out byte bDevType, out SnamDeviceType deviceType, out byte deviceOfg)
        {
            deviceOfg = packetByteArray[12];
            return EstraiDeviceType(packetByteArray, 6, out bDevType, out deviceType);
        }

        private static bool EstraiDeviceType(byte[] packetByteArray, int index, out byte bDevType, out SnamDeviceType deviceType)
        {
            deviceType = SnamDeviceType.None;

            bool extracted = EstraiDeviceType(packetByteArray, index, out bDevType);
            if (!extracted)
                return false;

            if (Enum.IsDefined(typeof(SnamDeviceType), bDevType))
            {
                deviceType = ((SnamDeviceType)bDevType);
            }
            return true;
        }


        private static bool EstraiDeviceType(byte[] packetByteArray, int index, out byte deviceType)
        {
            deviceType = 0xFF;
            if ((packetByteArray == null) || (packetByteArray.Length < 5))
                return false;

            deviceType = packetByteArray[index];
            return true;
        }

        //Uso un array per prevedere il caso in cui lu stesso tipo di apparato possa essere censito con due diversi 
        //costruttori. Ad esempio gli IGS: per adesso sono censiti solo con il costruttore TARTARINI_SNAM, ma in futuro 
        //potrebbero essere censiti anche con un costruttore dedicato ad IGS (IGS_SNAM).
        public static bool FindCostruttoreFromQtraceMessage(byte[] packetByteArray, out Costruttore[] possibleCosts, out SnamDeviceType deviceType)
        {
            possibleCosts = new Costruttore[] { Costruttore.FIORENTINI_SNAM };
            bool extracted = EstraiDeviceType(packetByteArray, 6, out byte bDevType, out deviceType);
            SnamDeviceFamily family = SnamObjectInfo.GetDeviceFamily(deviceType);

            switch (family)
            {
                case SnamDeviceFamily.Igs:
                    possibleCosts = new Costruttore[] { Costruttore.TARTARINI_SNAM };
                    break;

                default:
                    break;
            }
            return extracted;
        }

        protected virtual MeterDiag?[] GetDiagnosticWord()
        {
            LoggerManager.Warn("Base method was called");
            return null;
        }

        private bool EstraiDiagnostica(ushort diag, IStrategyResult sr)
        {
            //Se la diagnostica è 0 non c'è niente da estrarre.
            if (diag == 0)
                return true;

            MeterDiag?[] diagnosticWord = GetDiagnosticWord();
            if (diagnosticWord == null)
                return false;

            if (diag > 0)
            {
                ushort mask = 0x0001;
                for (int i = 0; i < 15; i++)
                {
                    mask = (ushort)(mask << 1);
                    if ((diag & mask) >= 0 && diagnosticWord[i] != null)
                    {
                        sr.DiagnosticInformation.Add((MeterDiag)diagnosticWord[i]);
                    }
                }
            }
            return true;
        }

        private static int EstraiValore3Bytes(byte[] buffer, int iOffset, out uint uiResult)
        {
            if (buffer == null || buffer.Length < iOffset + 3)
            {
                uiResult = 0;
                return iOffset;
            }
            //uiResult = buffer[iOffset++];
            uiResult = 0;
            uiResult = (uiResult << 8) + buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            return iOffset;
        }

        #region A comune con FIO_ECUDataManager

        private static int EstraiValore(byte[] buffer, int iOffset, out ushort usResult)
        {
            if (buffer == null || buffer.Length < iOffset + 2)
            {
                usResult = 0;
                return iOffset;
            }
            usResult = buffer[iOffset++];
            usResult = (ushort)((usResult << 8) + buffer[iOffset++]);
            return iOffset;
        }

        private static int EstraiValore(byte[] buffer, int iOffset, out uint uiResult)
        {
            if (buffer == null || buffer.Length < iOffset + 4)
            {
                uiResult = 0;
                return iOffset;
            }
            uiResult = buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            return iOffset;
        }

        #endregion

        #endregion

    }
}
