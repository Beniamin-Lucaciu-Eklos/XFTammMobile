using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension
{
    public class InternalTriggerConfigurationCoreTablesExtension<T> where T : ICoreTablesSynchronizationFields
    {
        public InternalTriggerConfigurationCoreTablesExtension() { }

        public T NewFields { get; set; }

        public T OldFields { get; set; }

    }
}
