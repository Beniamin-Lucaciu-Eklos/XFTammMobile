namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public class SupplyPointDataDefaults
    {
        public string Code { get; set; }

        public MdmSupplyPointDataStorageKind StorageKind { get; set; }

        public MdmSupplyPointDataCategory Category { get; set; }

        public static SupplyPointDataDefaults Build(string code, MdmSupplyPointDataStorageKind storageKind, MdmSupplyPointDataCategory category)
        {
            return new SupplyPointDataDefaults()
            {
                Code = code,
                StorageKind = storageKind,
                Category = category
            };
        }
    }
}
