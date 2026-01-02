function copyCsvContentsIntoTable(csvFilePath, varTable)
{
  let currentCSVDDT = DDT.CSVDriver(csvFilePath);
  var rowCount = 0;
  while (!currentCSVDDT.EOF())
  {
    rowCount += 1;
    currentCSVDDT.Next();
  }
  varTable.RowCount = rowCount;

  let record = 0;
  currentCSVDDT.First(); // comeback to first line
  while (!currentCSVDDT.EOF())
  { 
    for(i = 0; i < currentCSVDDT.ColumnCount; i++)
    {
      varTable.$set(currentCSVDDT.ColumnName(i), record, currentCSVDDT.Value(i));
    }
    record += 1;
    currentCSVDDT.Next();
  }

  DDT.CloseDriver(currentCSVDDT.Name);
}