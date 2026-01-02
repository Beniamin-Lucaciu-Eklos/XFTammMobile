using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    public interface ISwMassiveOperationsPreProcessData : IDictionary<string, object>
    {
    }

    public class SwMassiveOperationsPreProcessData : Dictionary<string, object>, ISwMassiveOperationsPreProcessData
    {
        public T TryGetValue<T>(string key)
        {
            if (this.TryGetValue(key, out object value) && value is T)
            {
                return (T)value;
            }

            return default;
        }
    }
}
