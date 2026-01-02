using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations
{
    public static class CsvSeparators
    {
        public const string SemicolonSeparator = ";";
        public const string CommaSeparator = ",";
        public const string DotSeparator = ".";
    }

    public static class SwMassiveOperationV1Helper
    {
        public static Dictionary<int, List<KeyValuePair<string, object>>> ImportedFileReader(UserFileV1 file)
        {
            Dictionary<int, List<KeyValuePair<string, object>>> readedRows = new();

            int rowCount = 0;

            switch (file.Kind.Value)
            {
                case TrnWebApiFileKind.Excel:
                    {
                        int headerposition = -1;
                        int maxcolumns = 0;

                        IRow rowHeader = null;
                        IWorkbook workbook = new XSSFWorkbook(file.ContentStream);

                        var sheet = workbook.GetSheetAt(0);

                        for (int header = 0; header <= sheet.LastRowNum; header++)
                        {
                            var row = sheet.GetRow(header);

                            if (row != null && row.GetCell(0) != null && !string.IsNullOrEmpty(row.GetCell(0).ValueToString()))
                            {
                                headerposition = header;
                                maxcolumns = row.LastCellNum;
                                rowHeader = row;
                                ThrowExceptionIfHeaderCellsAreEmpty(row, maxcolumns, headerposition);
                                break;
                            }
                        }

                        if (headerposition == -1)
                            throw new InvalidOperationException("Header not found: all columns must be volorized");

                        for (int row = headerposition + 1; row <= sheet.LastRowNum; row++)
                        {
                            List<KeyValuePair<string, object>> rowColumns = new();
                            
                            IRow currentRow = sheet.GetRow(row);

                            if (IsValidRow(currentRow, maxcolumns))
                            {
                                bool allCellsEmpty = true;

                                for (int column = 0; column < maxcolumns; column++)
                                {
                                    object value = string.Empty;

                                    if (currentRow.GetCell(column) is XSSFCell currentCell)
                                    {
                                        switch (currentCell.CellType)
                                        {
                                            case CellType.Numeric:

                                                if (DateUtil.IsCellDateFormatted(currentCell))
                                                {
                                                    value = currentCell.DateCellValue.ToString("yyyy-MM-dd");
                                                }
                                                else
                                                {
                                                    if (long.TryParse(currentCell.NumericCellValue.ToString(CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out long result))
                                                    {
                                                        value = result;
                                                    }
                                                    else
                                                    {
                                                        value = currentCell.NumericCellValue;
                                                    }
                                                }
                                                break;

                                            case CellType.Boolean:

                                                value = currentCell.BooleanCellValue;
                                                break;

                                            default:

                                                value = currentCell.ValueToString();
                                                break;
                                        }

                                        allCellsEmpty &= string.IsNullOrEmpty(currentCell.ValueToString());
                                    }

                                    if (rowHeader != null)
                                        rowColumns.Add(new KeyValuePair<string, object>(rowHeader.GetCell(column).StringCellValue, value));
                                }

                                if (!allCellsEmpty)
                                    readedRows.Add(rowCount, rowColumns);

                                rowCount++;
                            }
                        }

                        static bool IsValidRow(IRow row, int maxcolumns)
                        {
                            if (row == null) return false;

                            for (int column = 0; column < maxcolumns; column++)
                                if (row.GetCell(column) is XSSFCell currentCell && !string.IsNullOrEmpty(currentCell.ValueToString())) return true;

                            return false;
                        }

                        static void ThrowExceptionIfHeaderCellsAreEmpty(IRow row, int maxcolumns, int rowheader)
                        {
                            for (int column = 0; column < maxcolumns; column++)
                            {
                                if (row.GetCell(column) is not XSSFCell currentCell || string.IsNullOrEmpty(currentCell.ValueToString()))
                                {
                                    throw new InvalidOperationException($"Header cell {column} index in row header {rowheader} index must be valorized ");
                                }
                            }
                        }
                    }
                    break;
            }

            return readedRows;
        }

        public static List<string> CsvRows(IEnumerable<byte> content)
        {
            var result = new List<string>();

            StreamReader reader = new(new MemoryStream(content.ToArray()), Encoding.UTF8);

            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();

                if (!string.IsNullOrEmpty(line))
                {
                    result.Add(line);
                }
            }
            return result;
        }

        public static List<string> CsvHeaderColumns(List<string> contentRows)
        {
            var result = new List<string>();

            string header = contentRows.Count() > 0 ? contentRows.FirstOrDefault() : string.Empty;

            if (string.IsNullOrEmpty(header))
            {
                throw new Exception("Header not found: all columns must be volorized");
            }

            List<string> columns = CsvSplitter(header);
            columns.ForEach(el => result.Add(el));

            return result;
        }

        public static List<string> CsvCells(string row)
        {
            var result = new List<string>();

            if (!string.IsNullOrEmpty(row))
            {
                result = CsvSplitter(row).ToList();
            }

            return result;
        }

        private static List<string> CsvSplitter(string row)
        {
            var result = new List<string>();

            string stringPattern = @"(""((?:\\.|[^""\\])*)"")";

            Regex regex = new(stringPattern);

            if (regex.IsMatch(row))
            {
                var matchedWordsByPattern = regex.Matches(row);
                var regexRow = regex.Replace(row, CsvSeparators.DotSeparator);
                var regexColumns = regexRow.Split(';').ToList();

                int counter = 0;

                regexColumns.ForEach(col =>
                {
                    if (col.Contains(CsvSeparators.DotSeparator))
                    {
                        col = matchedWordsByPattern[counter].Value.Replace(@"""", "");
                        counter++;
                    }
                    result.Add(col.Trim());
                });
            }
            else
            {
                var columns = row.Split(CsvSeparators.SemicolonSeparator.ToCharArray()).ToList();
                columns.ForEach(col => result.Add(col.Trim()));
            }

            return result;
        }
    }
}