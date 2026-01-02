using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class DiehlUzbDataManager : FtpCoreDataManager
    {
        public DiehlUzbDataManager(byte tzi) : base(tzi)
        {
        }

        //Elementi che corrispondono alla intestazione del file trasmesso dal concentratore
        enum HeaderNetUzbField
        {
            ID, // IDENTIFICATIVO  // Identificativo
            Medium, // Tipo
            ZeitstempelMesswert, //Zeitstempel, // Data Ora
            Volumen, // Totalizzatore (m³),
            Geräteschlüssel, // Nome GW
            Temperatur, // Temperatura (°C),
            KundenkontaktStadt, // Contatto Cliente Stadt,
            AktuelleKategorien, // Cattegoria Attuale,
            KontaktGruppenname, // - Gruppo
        }

        enum HeaderAriesUzbField
        {
            ID, // Identificativo
            Medium, // Tipo
            TimestampMeasurement, //Zeitstempel, // Data Ora
            Volume, // Totalizzatore (m³),
            Devicekey,  // Chiave device
            Temperature, // Temperatura (°C),
            Consumercontactcity, // Consumo
            Currentcategories, // Categotia
            Groupname, // gruppo
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {

            List<string> lines = (List<string>)dataPack;

            string[] Header = lines[0].Split(';').Select(t => t.Trim()).ToArray();
            // Controllo prima riga per differenziare il diehl ftp (decodificato) dal diehl con pachetti cifrati
            if (Header.Count() > 1)
                return EstraiDatiChiaro(dataPack, sr);
            else
            {
                base.EstraiDatiCifrati(lines, sr);
                return true;
            }
        }

        private bool EstraiDatiChiaro(object dataPack, IStrategyResult sr)
        {
            List<string> lines = (List<string>)dataPack;
            string firstLine = lines[0];
            // pulisco l'Header
            new List<string> { "-", "(", ")", "m³", "°C", "?", " " }.ForEach(m => firstLine = firstLine.Replace(m, ""));
            string[] Header = firstLine.Split(';').Select(t => t.Trim()).ToArray();

            int[] index;
            if (CheckHeaderType<HeaderNetUzbField>(Header, out index))
                return EstraiDatiChiaro<HeaderNetUzbField>(lines.Skip(1), index, sr);
            if (CheckHeaderType<HeaderAriesUzbField>(Header, out index))
                return EstraiDatiChiaro<HeaderAriesUzbField>(lines.Skip(1), index, sr);
            return false;
        }

        private bool CheckHeaderType<T>(string[] Header, out int[] index)
        {
            index = (Enum.GetValues(typeof(T)) as T[]).Select(t =>
            {
                return Array.IndexOf(Header, t.ToString());
            }).ToArray();
            return index.All(x => x != -1);
        }

        #region Estrazione dati

        private bool EstraiDatiChiaro<T>(IEnumerable<string> lines, int[] index, IStrategyResult sr)
        {
            MeterReading mr;
            try
            {
                foreach (string line in lines)
                {
                    try
                    {
                        Type tipe = typeof(T);
                        if (tipe == typeof(HeaderNetUzbField))
                        {
                            string[] lineValues = line.Split(';');
                            IStrategyResultLite srl = SacApplication.Current.CreateStrategyResultLite();
                            string idtlt = "DME" + lineValues[index[(int)HeaderNetUzbField.ID]];
                            DateTime readingDate = Convert.ToDateTime(lineValues[index[(int)HeaderNetUzbField.ZeitstempelMesswert]]);

                            mr = new MeterReading
                            {
                                Timestamp = readingDate,
                                Value = Convert.ToDouble((lineValues[index[(int)HeaderNetUzbField.Volumen]]).Replace(".", ",")), // Totalizzatore in m3
                                PhysicalQuantity = OutType.Tot_Vm,
                                Check = ValidityCheck.Ok
                            };
                            srl.Readings.Add(mr);
                            sr.InnerResultsAdapter.AddInnerResult(idtlt, mr.Timestamp, srl);
                        }
                        else if (tipe == typeof(HeaderAriesUzbField))
                        {
                            string[] lineValues = line.Split(';');
                            IStrategyResultLite srl = SacApplication.Current.CreateStrategyResultLite();
                            string idtlt = "DME" + lineValues[index[(int)HeaderAriesUzbField.ID]];
                            DateTime readingDate = Convert.ToDateTime(lineValues[index[(int)HeaderAriesUzbField.TimestampMeasurement]]);

                            mr = new MeterReading
                            {
                                Timestamp = readingDate,
                                Value = Convert.ToDouble((lineValues[index[(uint)HeaderAriesUzbField.Volume]]).Replace(".", ",")), // Totalizzatore in m3
                                PhysicalQuantity = OutType.Tot_Vm,
                                Check = ValidityCheck.Ok
                            };
                            srl.Readings.Add(mr);
                            sr.InnerResultsAdapter.AddInnerResult(idtlt, mr.Timestamp, srl);
                        }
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

        public override PushMessage GetPushMessage(string line)
        {
            return new PushMessage() { IDTLT = base.GetIDTLTByPayload(line), Payload = StringByteHelper.StringToByteArray(line), UtcTimestamp = DateTime.Now };
        }

        #endregion
    }
}


