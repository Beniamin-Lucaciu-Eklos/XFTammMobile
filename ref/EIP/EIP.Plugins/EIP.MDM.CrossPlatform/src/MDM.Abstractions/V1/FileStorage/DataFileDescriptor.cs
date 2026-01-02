using System;
using System.Collections.ObjectModel;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage
{
    public interface IDataFileDescriptor
    {
        int FirstDataRowNumber { get; }
        int ColumnsCount { get; }
        ReadOnlyCollection<DataFileColumnDescriptor> ColumnDescriptors { get; }
    }

    public abstract class DataFileDescriptor : IDataFileDescriptor
    {
        public int FirstDataRowNumber { get; protected set; }

        public int ColumnsCount { get; protected set; }

        public ReadOnlyCollection<DataFileColumnDescriptor> ColumnDescriptors { get; protected set; }
    }

    public class DataFileColumnDescriptor
    {
        public DataFileColumnDescriptor()
            : this(TypeCode.Empty, 0)
        {
        }

        public DataFileColumnDescriptor(TypeCode typeCode, int indexProperty)
        {
            TypeCode = typeCode;
            IndexProperty = indexProperty;
        }

        public TypeCode TypeCode { get; protected set; }
        public int IndexProperty { get; protected set; }
    }
}
