using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmHealthInfo
    {
        void UpdateLastExecutionIfExists(string taskKey, DateTime? when = null);

        bool IsHealthOk(string serviceName);
    }

    [ExcludeFromCodeCoverage]
    public class MdmHealthInfo : IMdmHealthInfo
    {
        private ConcurrentDictionary<string, MdmHealthTaskExecutionInfo> _tasksInfo;

        private int _taskDelayThresholdDeltaSec;

        public MdmHealthInfo(MdmHealthExecutionSettings settings, bool initializeKnownTasks, int taskDelayThresholdDeltaSec)
        {
            Settings = TrnGuard.ThrowIfNull(settings, nameof(settings));
            _taskDelayThresholdDeltaSec = taskDelayThresholdDeltaSec;

            _tasksInfo = new ConcurrentDictionary<string, MdmHealthTaskExecutionInfo>();

            DateTime? lastExecution = null;
            if (initializeKnownTasks)
                lastExecution = DateTime.Now;

            foreach (string taskExecutionKey in MdmHealthTaskExecutionKeys.KnownTaskNames)
            {
                _tasksInfo.TryAdd(taskExecutionKey, new MdmHealthTaskExecutionInfo(lastExecution));
            }
        }

        protected MdmHealthExecutionSettings Settings { get; }

        public void UpdateLastExecutionIfExists(string taskKey, DateTime? when = null)
        {
            if (_tasksInfo.ContainsKey(taskKey))
            {
                var taskInfo = _tasksInfo[taskKey];
                if (taskInfo != null)
                {
                    if (when == null)
                        when = DateTime.Now;

                    taskInfo.LastExecution = when;
                }
            }
        }

        public bool IsHealthOk(string serviceName)
        {
            if (!MdmHealthServiceKeys.ServiceTasks.ContainsKey(serviceName))
                return false;

            var serviceTasks = MdmHealthServiceKeys.ServiceTasks[serviceName];
            if (serviceTasks.IsNullOrEmpty())
                return false;

            foreach (var taskName in serviceTasks)
            {
                if (taskName.IsNullOrEmpty())
                    return false;

                var taskDelaySec = Settings?.GetTaskDelaySecIfExists(taskName);

                if (taskDelaySec == null)
                    return false;

                var taskLastExecution = _tasksInfo[taskName]?.LastExecution;
                if (taskLastExecution == null)
                    return false;

                var healthThresholdSec = taskDelaySec + _taskDelayThresholdDeltaSec;
                if (DateTime.Now.Subtract(taskLastExecution.Value).TotalSeconds > healthThresholdSec)
                    return false;
            }

            return true;
        }
    }
}
