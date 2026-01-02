using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class SensusCatDataManager : FtpCoreDataManager
    {
        public SensusCatDataManager(byte tzi) : base(tzi)
        {
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            List<string> lines = (List<string>)dataPack;
            string[] Header = lines[0].Split(',').Select(t => t.Trim()).ToArray();
            // Controllo prima riga per differenziare il sensus ftp (decodificato) dal sensus oms e diehl con pachetti cifrati
            if (Header[2] == "RAW_TELEGRAM")
            {
                EstraiDatiCifrati(lines.Skip(1), sr);
                return true;
            }
            else
            {
                return EstraiDatiChiaro(lines.Skip(1), Header, sr);
            }
        }

        #region Estrazione dati in chiaro

        //Elementi che corrispondono alla intestazione del file trasmesso dal concentratore
        enum HeaderField
        {
            //Per efficienza di codice metto prima i campi dedicati allo stato (che sono 9)
            APP_BUSY_ALR,
            ANY_APP_ERROR_ALR,
            //ABNORMAL_CONDITION_ALR,
            LOW_POWER_BATERY_ALR,
            PERMANET_ERROR_ALR,
            TEMPORARY_ERROR_ALR,
            SPECIFIC_ERROR_1_ALR,
            SPECIFIC_ERROR_2_ALR,
            SPECIFIC_ERROR_3_ALR,

            METER_ADDRESS,
            READING_DATE,
            READING_VALUE,
            VIB_READING_VALUE,
            FLOW_RATE_VALUE,
            VIB_FLOW_RATE_VALUE,
        }

        private bool EstraiDatiChiaro(IEnumerable<string> lines, string[] Header, IStrategyResult sr)
        {
            MeterReading mr;
            double ConversionFactor;
            //Gestione del Sensus con protocolo proprietario. Sensus_RF
            try
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - File with {lines.Count()} to parse");

                //In realtà non mi aspetto che la sequenza possa cambiare ma così facendo mi metto al sicuro
                int[] index = (Enum.GetValues(typeof(HeaderField)) as HeaderField[]).Select(t => Array.IndexOf(Header, t.ToString())).ToArray();

                //Adesso posso parsare le rimanenti righe con l'informazione sull'ordine appena estratta
                foreach (string line in lines)
                {
                    try
                    {
                        string[] lineValues = line.Split(','); //Potrebbe servire un Trim?

                        IStrategyResultLite srl = SacApplication.Current.CreateStrategyResultLite();
                        string idtlt = "SEN" + lineValues[index[(int)HeaderField.METER_ADDRESS]];
                        //Attenzione non viene fatta alcuna verifica sulla presenza dell'IDTLT tra i dispositivi censiti (ci pensa il WS)
                        DateTime readingDate = Convert.ToDateTime(lineValues[index[(int)HeaderField.READING_DATE]]);

                        mr = new MeterReading();
                        mr.Timestamp = readingDate;
                        ConversionFactor = ExtractConversionFactor(lineValues[index[(int)HeaderField.VIB_READING_VALUE]]);
                        mr.Value = (ConversionFactor * Convert.ToDouble(lineValues[index[(uint)HeaderField.READING_VALUE]])); // nella RV abbiamo il totalizzatore in m3
                        mr.PhysicalQuantity = OutType.Tot_Vm;
                        mr.Check = ValidityCheck.Ok;
                        srl.Readings.Add(mr);

                        mr = new MeterReading();
                        mr.Timestamp = readingDate;
                        ConversionFactor = ExtractConversionFactor(lineValues[index[(int)HeaderField.VIB_FLOW_RATE_VALUE]]);
                        mr.Value = (ConversionFactor * Convert.ToDouble(lineValues[index[(uint)HeaderField.FLOW_RATE_VALUE]])); // nella FRV abbiamo la portata in m3/h
                        mr.PhysicalQuantity = OutType.Qbc;
                        mr.Check = ValidityCheck.Ok;
                        srl.Readings.Add(mr);

                        //Nota: il seguente ciclo potrebbe essere semplificato con una Zip()?
                        for (int i = 0; i < SensusMeterDiag.Length; i++)
                        {
                            try
                            {
                                if (SensusMeterDiag[i].HasValue && lineValues[index[i]] == "1")
                                    srl.DiagnosticInformation.Add(SensusMeterDiag[i].Value);
                            }
                            catch (Exception ex)
                            {
                                //Segnalo l'errore nella raccolta dello stato ma porto a casa il più possibile
                                LoggerManager.Warn($"ID {sr.IDTLT} - Exception reading status of {idtlt}: {ex.Message}");
                            }
                        }
                        sr.InnerResultsAdapter.AddInnerResult(idtlt, mr.Timestamp, srl);    //Nota: è stato fatto un controllo sulla presenza in anagrafica dei misuratori?
                    }
                    catch (Exception ex)
                    {
                        //Segnalo l'errore ma proseguo con le altre righe
                        LoggerManager.Error($"ID {sr.IDTLT} - Exception reading meter data: {ex.Message}");
                    }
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

        public static double ExtractConversionFactor(string value)
        {
            string key = value.Replace(" ", string.Empty);
            int index = key.TakeWhile(c => !Char.IsLetter(c)).Count();
            double uValue = double.Parse(key.Substring(0, index), System.Globalization.CultureInfo.InvariantCulture);
            return uValue * GetConversionForMeasureUnit(key.Substring(index));
        }

        private static double GetConversionForMeasureUnit(string unit)
        {
            double value;
            if (!ConverterMultiplierTableDiz.TryGetValue(unit, out value))
                LoggerManager.Warn("Detected unknown multiplier value: " + unit);
            return value;
        }

        private static readonly Dictionary<string, double> ConverterMultiplierTableDiz = new Dictionary<string, double>()
        {
            //Volume: x => m3
            ["m3"] = 1,
            ["l"] = 0.001, // da litri lo converto in m3

            //Volume flow: x => [m3/h]
            ["m3/h"] = 1,

            // Aggiungere altri quando sarà necessario
        };

        #endregion

        #region Estrazione dati cifrati

        public override PushMessage GetPushMessage(string line)
        {
            string[] stmp = line.Split(',');
            return new PushMessage() { IDTLT = base.GetIDTLTByPayload(stmp[2]), Payload = StringByteHelper.StringToByteArray(stmp[2]), UtcTimestamp = DateTime.Parse(stmp[1], GwCulture) };
        }

        #endregion

        public static readonly MeterDiag?[] SensusMeterDiag = new MeterDiag?[]
        {
            null,                                                       //b0
            MeterDiag.Allarme_generico,                                 //b1
            MeterDiag.Low_battery,                                      //b2
            null,                                                       //b3 Permanent
            null,                                                       //b4 Temporary
            MeterDiag.Flusso_inverso,    // Empty pipe                  //b5
            MeterDiag.Tampering,                                        //b6
            MeterDiag.Perdita_rilevata,  // BrokenPipeAlarm,            //b7
        };

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            //Nothing to do
        }

    }
}


