using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.DAL.FileStorage.DataFileDescriptors;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public void ValidateDataRow(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem)
        {
            IDataFileDescriptor dataFileDescriptor;

            switch (massiveOperation.DataType)
            {
                case MdmOperationDataType.ImportMassiveWorkForceOrder:

                    dataFileDescriptor = new WorkForceOrderDataFileDescriptor();

                    break;

                default:
                    throw new ArgumentException($"{nameof(massiveOperation.DataType)}: {massiveOperation.DataType}");
            }

            var file = massiveOperationItem.File;

            var dict = file.Select((ele, index) => new KeyValuePair<int, string>(index, ele.Value)).ToDictionary(f => f.Key, f => f.Value);
            foreach (var item in dataFileDescriptor.ColumnDescriptors)
            {
                var columnValue = dict[item.IndexProperty];
                try
                {
                    if (string.IsNullOrEmpty(columnValue))
                    {
                        continue;
                    }
                    //string dtFormat = "yyyy-MM-ddTHH:mm:ss.fffzzz";
                    string dtFormat = "yyyy-MM-dd";
                    switch (item.TypeCode)
                    {
                        case TypeCode.DateTime:

                            if (!DateTime.TryParseExact(columnValue, dtFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                            {
                                throw new TrnDataItemException(String.Empty, $"invalid dateTime format: {columnValue}");
                            }
                            break;
                    }
                }
                catch (Exception ex)
                {
                    throw new TrnDataItemException(String.Empty, $"Column is not of expected type: { ex.Message }");
                }
            }

        }
    }
}