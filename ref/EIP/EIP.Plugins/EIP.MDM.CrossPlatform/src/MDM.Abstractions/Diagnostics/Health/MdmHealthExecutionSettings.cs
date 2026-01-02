using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmHealthExecutionSettings
    {
        private readonly ConcurrentDictionary<string, int> _taskDelaysSec = new ConcurrentDictionary<string, int>();

        public MdmHealthExecutionSettings()
        {
            foreach (string taskName in MdmHealthTaskExecutionKeys.KnownTaskNames)
            {
                if (!_taskDelaysSec.ContainsKey(taskName))
                    _taskDelaysSec.TryAdd(taskName, 0);
            }
        }

        public void TryUpdateTaskDelayIfExists(string taskName, int delaySec)
        {
            if (_taskDelaysSec.ContainsKey(taskName))
            {
                try
                {
                    _taskDelaysSec[taskName] = delaySec;
                }
                catch
                {
                }
            }
        }

        public int? GetTaskDelaySecIfExists(string taskName)
        {
            if (_taskDelaysSec.ContainsKey(taskName))
            {
                try
                {
                    return _taskDelaysSec[taskName];
                }
                catch
                {
                    return null;
                }
            }

            return null;
        }
    }
}
