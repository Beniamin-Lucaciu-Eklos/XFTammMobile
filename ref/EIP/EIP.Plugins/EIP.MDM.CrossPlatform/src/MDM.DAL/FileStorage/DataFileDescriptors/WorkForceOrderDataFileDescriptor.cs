using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.FileStorage.DataFileDescriptors
{
    public class WorkForceOrderDataFileDescriptor : DataFileDescriptor
    {
        public WorkForceOrderDataFileDescriptor()
        {
            FirstDataRowNumber = 6;
            ColumnsCount = 46;

            ColumnDescriptors = new List<DataFileColumnDescriptor>()
            {
                new DataFileColumnDescriptor(TypeCode.DateTime, (int)MdmWorkForceOrderImportDataFileProperty.DueDate),
                new DataFileColumnDescriptor(TypeCode.DateTime, (int)MdmWorkForceOrderImportDataFileProperty.DeviceDisplaySupplyContractStartDate),
                new DataFileColumnDescriptor(TypeCode.DateTime, (int)MdmWorkForceOrderImportDataFileProperty.SupplyStartDate),
            }.AsReadOnly();
        }
    }
}