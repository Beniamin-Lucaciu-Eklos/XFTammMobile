using Newtonsoft.Json;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        internal static MemoryStream ToMemoryStream(List<KeyValuePair<string, string>> fileContent, int rowIndex = 0)
        {
            XSSFWorkbook workbook = new XSSFWorkbook();
            ISheet sheet = workbook.CreateSheet();

            if (fileContent.Count > 0)
            {
                IRow headerRow = sheet.CreateRow(rowIndex);

                for (int i = 0; i < fileContent.Count; i++)
                {
                    ICell cell = headerRow.CreateCell(headerRow.Cells.Count);
                    string value = fileContent[i].Key;
                    cell.SetCellValue(value);
                }
            }

            rowIndex += 1;

            IRow row = sheet.CreateRow(rowIndex);

            for (int i = 0; i < fileContent.Count; i++)
            {
                ICell cell = row.CreateCell(row.Cells.Count);
                string value = fileContent[i].Value;
                cell.SetCellValue(value);
            }

            MemoryStream msTempWorkbook = new MemoryStream();
            workbook.Write(msTempWorkbook);

            return msTempWorkbook;
        }

        internal static MemoryStream ToMemoryStream(string content)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(content);

            var result = new MemoryStream(bytes);

            return result;
        }

        internal static class MassiveImport
        {
            public static MemoryStream BuildImportMassiveWorkForceOrder(string activity)
            {
                MemoryStream stream;

                var fileContent =

                JsonConvert.DeserializeObject<List<KeyValuePair<string, string>>>(

                "[{ \"Key\":\"Attività\",\"Value\":\"" + activity + "\"}," +
                "{ \"Key\":\"Tipo di comando\",\"Value\":\"\"}," +
                "{ \"Key\":\"PdM\",\"Value\":\"" + SampleORM.SampleCODUTE + "\"}," +
                "{ \"Key\":\"Matricola \",\"Value\":\"" + SampleORM.SampleCODMSE + "\"}," +
                "{ \"Key\":\"E-mail Operatore\",\"Value\":\"auth@terranovasoftware.eu\"}," +
                "{ \"Key\":\"Data Scadenza (aaaa-mm-gg)\",\"Value\":\"2099-06-12\"}," +
                "{ \"Key\":\"Nota per Operatore\",\"Value\":\"va bene così\"}," +
                "{ \"Key\":\"Validità Token (gg)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Tipo Lettura\",\"Value\":\"Totalizers\"}," +
                "{ \"Key\":\"Criterio\",\"Value\":\"Billing\"}," +
                "{ \"Key\":\"Periodo di billing\",\"Value\":\"1\"}," +
                "{ \"Key\":\"Tipologia connessione rete\",\"Value\":\"ThreePhase230VWithNeutralNetwork\"}," +
                "{ \"Key\":\"KAPI\",\"Value\":\"5\"},{ \"Key\":\"KASI\",\"Value\":\"125\"}," +
                "{ \"Key\":\"Potenza contrattuale F1 (kW)\",\"Value\":\"3.0\"}," +
                "{ \"Key\":\"Potenza contrattuale F2 (kW)\",\"Value\":\"3.0\"}," +
                "{ \"Key\":\"Potenza contrattuale F3 (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Potenza contrattuale F4 (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Potenza contrattuale F5 (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Potenza contrattuale F6 (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Potenza disponibile F1 (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Potenza disponibile F2 (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Potenza disponibile F3 (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Potenza disponibile F4 (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Potenza disponibile F5 (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Potenza disponibile F6 (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Fornitura interrompibile\",\"Value\":\"true\"}," +
                "{ \"Key\":\"Codice tariffa\",\"Value\":\"455\"}," +
                "{ \"Key\":\"Fornitura bidirezionale\",\"Value\":\"true\"}," +
                "{ \"Key\":\"Potenza massima erogata (kW)\",\"Value\":\"3\"}," +
                "{ \"Key\":\"Data Inizio fornitura\",\"Value\":\"\"}," +
                "{ \"Key\":\"Data fine fornitura\",\"Value\":\"\"}," +
                "{ \"Key\":\"Display - Codice\",\"Value\":\"0001\"}," +
                "{ \"Key\":\"Codice PEGI\",\"Value\":\"\"}," +
                "{ \"Key\":\"Display - Nome venditore\",\"Value\":\"\"}," +
                "{ \"Key\":\"Display - Numero telefono Venditore\",\"Value\":\"\"}," +
                "{ \"Key\":\"Display - Codice cliente\",\"Value\":\"\"}," +
                "{ \"Key\":\"Display - Data attivazione contratto\",\"Value\":\"\"}," +
                "{ \"Key\":\"Display - Messaggio (1)\",\"Value\":\"\"}," +
                "{ \"Key\":\"Display - Messaggio (2)\",\"Value\":\"\"}," +
                "{ \"Key\":\"Display - Messaggio (3)\",\"Value\":\"\"}," +
                "{ \"Key\":\"Display - Messaggio (4)\",\"Value\":\"\"}," +
                "{ \"Key\":\"Display - Messaggio (5)\",\"Value\":\"\"}," +
                "{ \"Key\":\"Codice cliente alternativo\",\"Value\":\"2619HHHOnhh?*\"}," +
                "{ \"Key\":\"Display - Lingua\",\"Value\":\"it_IT\"}," +
                "{ \"Key\":\"Fattore di riduzione\",\"Value\":\"2\"}," +
                "{ \"Key\":\"Inizio periodo di billing\",\"Value\":\"2099-01-01\"}," +
                "{ \"Key\":\"Stato della fornitura\",\"Value\":\"\"}," +
                "{ \"Key\":\"Fornitura corrente bidirezionale\",\"Value\":\"\"}," +
                "{ \"Key\":\"MondayTariff\",\"Value\":\"0-45-2|16-30-1|18-30-4|19-30-5|20-30-6|23-59-3\"}," +
                "{ \"Key\":\"TuesdayTariff\",\"Value\":\"7-40-2|15-29-1|23-59-3\"}," +
                "{ \"Key\":\"WednesdayTariff\",\"Value\":\"0-45-2|16-30-1|18-30-4|19-30-5|20-30-6|23-59-3\"}," +
                "{ \"Key\":\"ThursdayTariff\",\"Value\":\"6-00-2|13-58-1|23-59-3\"}," +
                "{ \"Key\":\"FridayTariff\",\"Value\":\"7-33-2|14-08-1|23-59-3\"}," +
                "{ \"Key\":\"SaturdayTariff\",\"Value\":\"6-34-2|12-42-1|23-59-3\"}," +
                "{ \"Key\":\"SundayTariff\",\"Value\":\"5-0-2|11-33-1|23-59-3\"}," +
                "{ \"Key\":\"HolidayTariff\",\"Value\":\"5-32-2|10-27-1|23-59-3\"}]");

                stream = ToMemoryStream(fileContent, 6);

                return stream;
            }

            private static List<KeyValuePair<string, string>> DeafultDeviceSecurityKeysRow()
            {
                List<KeyValuePair<string, string>> row = new()
                {
                    new KeyValuePair<string, string>("IDTLT", "03141418"),
                    new KeyValuePair<string, string>("PROF", "0"),
                    new KeyValuePair<string, string>("KEY_MANAGEMENT", "1901"),
                    new KeyValuePair<string, string>("KEY_INSTALLER", "1902"),
                    new KeyValuePair<string, string>("KEY_NETWORK", "1903"),
                    new KeyValuePair<string, string>("KEY_GARANTE", "1904"),
                    new KeyValuePair<string, string>("KEY_BROADCAST", "1905"),
                    new KeyValuePair<string, string>("USN0", "01"),
                    new KeyValuePair<string, string>("PSW0", "pswd;;;01"),
                    new KeyValuePair<string, string>("USN1", "01"),
                    new KeyValuePair<string, string>("PSW1", "pswd;;;01")
                };

                return row;
            }

            private static List<KeyValuePair<string, string>> DeafultMassiveWorkForceDataReadingOrderRow()
            {
                List<KeyValuePair<string, string>> row = new()
                {
                    new KeyValuePair<string, string>("MATRICOLA", "AXIR071005414980"),
                    new KeyValuePair<string, string>("CHIAVE_MISURATORE", "AACA24104A4E2582C704B8DE09FF6010"),
                    new KeyValuePair<string, string>("PDM", "IT250E60034769"),
                    new KeyValuePair<string, string>("INDIRIZZO", "Viale Europa, 56"),
                    new KeyValuePair<string, string>("COMUNE", "Firenze"),
                };

                return row;
            }

            internal static string DeviceSecurityKeysRowToCsv(List<KeyValuePair<string, string>> importedFile)
            {
                var content = new StringBuilder();

                content.Append(
                    @"IDTLT; PROF; KEY_MANAGEMENT; KEY_INSTALLER; KEY_NETWORK; KEY_GARANTE; KEY_BROADCAST; USN0;PSW0; USN1; PSW1" + "\n" +
                    @$"{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.Idtlt].Value};" +
                    @$"{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.Prof].Value};" +
                    @$"{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.KeyManagement].Value};" +
                    @$"{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.KeyInstaller].Value};" +
                    @$"{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.KeyNetwork].Value};" +
                    @$"{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.KeyGarante].Value};" +
                    @$"{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.KeyBroadcast].Value};" +
                    @$"{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.Usn0].Value};" +
                    @$"""{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.Psw0].Value}"";" +
                    @$"{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.Usn1].Value};" +
                    @$"""{importedFile[(int)MdmDeviceSecurityKeysImportDataFileProperty.Psw1].Value}""");

                return content.ToString();
            }

            internal static List<KeyValuePair<string, string>> BuildMassiveImportWorkForceDataReading()
            {
                List<KeyValuePair<string, string>> fileContent = DeafultMassiveWorkForceDataReadingOrderRow();

                return fileContent;
            }

            internal static List<KeyValuePair<string, string>> BuildMassiveImportWorkForceDataReading_Update()
            {
                List<KeyValuePair<string, string>> fileContent = DeafultMassiveWorkForceDataReadingOrderRow();

                fileContent[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.PositionMunicipality] = new KeyValuePair<string, string>(fileContent[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.PositionMunicipality].Key, "Pisa");

                fileContent[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.SupplyPointCode] = new KeyValuePair<string, string>(fileContent[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.SupplyPointCode].Key, "IT300E60034700");

                fileContent[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.SupplyPointCode] = new KeyValuePair<string, string>(fileContent[(int)MdmWorkForceDataReadingOrderImportDataFileProperty.DeviceSecurityKey].Key, "JJPR071005419875");

                return fileContent;
            }

            internal static List<KeyValuePair<string, string>> BuildMassiveImportDeviceSecurityKeys()
            {
                List<KeyValuePair<string, string>> fileContent = DeafultDeviceSecurityKeysRow();

                return fileContent;
            }

            internal static List<KeyValuePair<string, string>> BuildMassiveImportDeviceSecurityKeys_InvalidIdtlt()
            {
                List<KeyValuePair<string, string>> fileContent = DeafultDeviceSecurityKeysRow();

                fileContent[(int)MdmDeviceSecurityKeysImportDataFileProperty.Idtlt] =
                    new KeyValuePair<string, string>(fileContent[(int)MdmDeviceSecurityKeysImportDataFileProperty.Idtlt].Key, "111222333");

                return fileContent;
            }

            internal static List<KeyValuePair<string, string>> BuildMassiveImportDeviceSecurityKeys_NoIdtlt()
            {
                List<KeyValuePair<string, string>> fileContent = DeafultDeviceSecurityKeysRow();

                fileContent[(int)MdmDeviceSecurityKeysImportDataFileProperty.Idtlt] =
                    new KeyValuePair<string, string>(fileContent[(int)MdmDeviceSecurityKeysImportDataFileProperty.Idtlt].Key, "");

                return fileContent;
            }

            internal static List<KeyValuePair<string, string>> BuildMassiveImportDeviceSecurityKeys_IvalidFile()
            {
                List<KeyValuePair<string, string>> fileContent = new();

                fileContent.Add(
                    new KeyValuePair<string, string>(
                        DeafultDeviceSecurityKeysRow()[(int)MdmDeviceSecurityKeysImportDataFileProperty.Idtlt].Key,
                        DeafultDeviceSecurityKeysRow()[(int)MdmDeviceSecurityKeysImportDataFileProperty.Idtlt].Value));

                return fileContent;
            }

            internal static List<KeyValuePair<string, string>> BuildMassiveImportDeviceSecurityKeys_InvalidCredential()
            {
                List<KeyValuePair<string, string>> fileContent = DeafultDeviceSecurityKeysRow();

                fileContent[(int)MdmDeviceSecurityKeysImportDataFileProperty.Idtlt] =
                    new KeyValuePair<string, string>(fileContent[(int)MdmDeviceSecurityKeysImportDataFileProperty.Usn0].Key, "A01");

                return fileContent;
            }
        }
    }
}