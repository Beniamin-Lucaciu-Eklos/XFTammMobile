using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension
{
    public class InternalCoreTablesExtension<T> where T : ICoreTablesSynchronizationFields
    {
        public InternalCoreTablesExtension() { }

        public string Id { get; set; }

        public string SupplyPointCode { get; set; }

        public string CompanyId { get; set; }

        public T ActualFields { get; set; }

        public T StoredFields { get; set; }

        public DateTime? LastUpdate { get; set; }

        public bool HasChanged()
        {
            var hasChanged = !IsNewRow() && !IsDeletedRow() && !StoredFields.ConvertToLiteral().Equals(ActualFields.ConvertToLiteral());
            return hasChanged;
        }

        public bool IsNewRow()
        {
            var isNewRow = !LastUpdate.HasValue || LastUpdate == DateTime.MinValue;
            return isNewRow;
        }

        public bool IsDeletedRow()
        {
            var isDeletedRow = StoredFields != null && ActualFields == null;
            return isDeletedRow;
        }
    }
}
