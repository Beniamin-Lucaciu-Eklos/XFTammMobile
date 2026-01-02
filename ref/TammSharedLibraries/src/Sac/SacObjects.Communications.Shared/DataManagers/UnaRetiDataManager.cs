using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class UnaRetiDataManager : FtpCoreDataManager
    {
        public UnaRetiDataManager(byte tzi) : base(tzi) { }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            string[] lines = (string[])dataPack;

            if (BuildIndex(sr.IDTLT, lines[0], ';'))
                return ExtractDataLines(lines.Skip(1), sr);
            return false;
        }

        bool BuildIndex(string id, string header, char separator)
        {
            try
            {
                string[] hp = header.Split(separator);
                index = (Enum.GetValues(typeof(HeaderField)) as HeaderField[]).Select(t => Array.IndexOf(hp, t.ToString())).ToArray();
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {id} - Exception: " + ex.Message, ex);
            }
            return false;
        }

        //Elementi che corrispondono alla intestazione del file trasmesso dal concentratore
        enum HeaderField
        {
            PDR,
            MATRICOLA_MSU,
            MATRICOLA_CORRETTORE,
            GIORNO_GAS,
            LETTURA_MSU,
            LETTURA_CONV,
            VALIDITA_LETTURA,
        }

        private int[] index;

        private string Read(string[] fields, HeaderField h)
        {
            return fields[index[(int)h]];
        }

        #region Estrazione

        private bool ExtractDataLines(IEnumerable<string> lines, IStrategyResult sr)
        {
            try
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - File with {lines.Count()} to parse");

                //In realtà non mi aspetto che la sequenza possa cambiare ma così facendo mi metto al sicuro
                foreach (string line in lines)
                {
                    (string Idtlt, DateTime Timestamp, IStrategyResultLite Srl)? x = ExtractSingleDataLine(sr.IDTLT, line);
                    if (x.HasValue)
                        sr.InnerResultsAdapter.AddInnerResult(x.Value.Idtlt, x.Value.Timestamp, x.Value.Srl);
                }
                return true;
            }
            catch (Exception ex)
            {
                //Segnalo il grave errore che mi impedisce di leggere
                LoggerManager.Error($"ID {sr.IDTLT} - Exception parsing file data: {ex.Message}");
            }
            return false;
        }

        private (string, DateTime, IStrategyResultLite)? ExtractSingleDataLine(string id, string line)
        {
            //Questo modo di procedere nn è adatto al nuovo SAC con progetti separati
            //Andrebbero preparati dei PushMessage da ritornare al Session manager
            //In modo che poi sia lui a verificare le identità dei songoli mittenti e
            //poi possa procedere alla costruzione delle singole StrategyResultLite
            //
            // Troppo lavoro da fare per un meccanismo che non usa nessuno, da rivedere in caso di bisogno
            //
            try
            {
                string[] lineValues = line.Split(';');
                StrategyRegistryEnhanced result = IdentifyMeter(id, lineValues);
                if (result == null)
                    return null;
                return ExtractReading(id, result, lineValues);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {id} - Exception reading meter data: {ex.Message}");
            }
            return null;
        }

        private StrategyRegistryEnhanced IdentifyMeter(string id, string[] fields)
        {
            //StrategyRegistryEnhanced result;
            //IdentifyData identifyData = new IdentifyData();

            ////MATRICOLA_CORRETTORE
            //identifyData.idtlt = Read(fields, HeaderField.MATRICOLA_CORRETTORE);
            //if (!string.IsNullOrEmpty(identifyData.idtlt) && Identify(identifyData, out result))
            //{
            //    LoggerManager.Debug($"ID {id} - Device identified by MATRICOLA_CORRETTORE: {identifyData.idtlt}");
            //    return result;
            //}

            ////MATRICOLA_MSU
            //identifyData.idtlt = Read(fields, HeaderField.MATRICOLA_MSU);
            //if (!string.IsNullOrEmpty(identifyData.idtlt) && Identify(identifyData, out result))
            //{
            //    LoggerManager.Debug($"ID {id} - Device identified by MATRICOLA_MSU: {identifyData.idtlt}");
            //    return result;
            //}

            ////PDR
            //identifyData.idtlt = Read(fields, HeaderField.PDR);
            //if (!string.IsNullOrEmpty(identifyData.idtlt) && Identify(identifyData, out result))
            //{
            //    LoggerManager.Debug($"ID {id} - Device identified by PDR: {identifyData.idtlt}");
            //    return result;
            //}

            //LoggerManager.Warn($"ID {id} - Device not identified: {Read(fields,HeaderField.MATRICOLA_CORRETTORE)},{Read(fields,HeaderField.MATRICOLA_MSU)},{Read(fields,HeaderField.PDR)}");
            return null;
        }

        //private static bool Identify(IdentifyData identifyData, out StrategyRegistryEnhanced meterRegistry)
        //{
        //IPdrInfoSourceEx pdrInfoSource = SacApplication.Current.GetPdrInfoSourceEx();

        //    return pdrInfoSource.GetRegistryByIDTLT(identifyData, out meterRegistry) && (meterRegistry != null);
        //}

        private (string, DateTime, IStrategyResultLite) ExtractReading(string id, StrategyRegistryEnhanced meterRegistry, string[] fields)
        {
            IStrategyResultLite srl = SacApplication.Current.CreateStrategyResultLite();
            string idtlt = meterRegistry.IDTLT;
            DateTime readingDate = Convert.ToDateTime(Read(fields, HeaderField.GIORNO_GAS)).AddHours(6);
            ValidityCheck isValid = (Read(fields, HeaderField.VALIDITA_LETTURA).ToUpper() == "V") ? ValidityCheck.Ok : ValidityCheck.Invalid;

            MeterReading mr = new MeterReading
            {
                Timestamp = readingDate,
                Value = Convert.ToDouble(Read(fields, HeaderField.LETTURA_MSU)), // nella RV abbiamo il totalizzatore in m3
                PhysicalQuantity = OutType.Tot_Vm_g,
                Check = isValid
            };
            srl.Readings.Add(mr);

            mr = new MeterReading
            {
                Timestamp = readingDate,
                Value = Convert.ToDouble(Read(fields, HeaderField.LETTURA_CONV)),
                PhysicalQuantity = OutType.Tot_Vb_g,
                Check = isValid
            };
            srl.Readings.Add(mr);
            LoggerManager.Debug($"ID {id} - Got measures for {meterRegistry.IDTLT}: Tot_Vb_g={srl.Readings[1].Value}, Tot_Vm_g={srl.Readings[0].Value}, {isValid} for {readingDate}");
            return (idtlt, mr.Timestamp, srl);
        }

        #endregion

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            //Nothing to do
        }
    }
}