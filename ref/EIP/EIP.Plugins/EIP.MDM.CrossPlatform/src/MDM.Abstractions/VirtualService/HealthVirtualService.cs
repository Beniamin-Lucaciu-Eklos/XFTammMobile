using DBEnum;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.EIP.Plugin.MDM.Abstractions.VirtualService
{
    public interface IHealthVirtualService
    {
        HealthItemVirtualService this[string code] { get; }
    }

    public class HealthVirtualServiceSingleton : IHealthVirtualService
    {
        private static readonly Lazy<ConcurrentDictionary<string, HealthItemVirtualService>> _health = new Lazy<ConcurrentDictionary<string, HealthItemVirtualService>>(() => new ConcurrentDictionary<string, HealthItemVirtualService>());

        public HealthItemVirtualService this[string code]
        {
            get
            {
                if (!_health.Value.ContainsKey(code))
                {
                    _health.Value.TryAdd(code, new HealthItemVirtualService());
                }
                return _health.Value[code];
            }
        }
        public Dictionary<string, HealthItemVirtualService> GetHealths()
        {
            return _health.Value.ToDictionary(tt => tt.Key, tt => tt.Value);
        }
    }
    public class HealthItemVirtualService
    {
        public string ActivityId { get; set; }
        public string VirtualServiceName { get; set; }
        public string HostId { get; set; }
        public string TaskName { get; set; }
        public DateTime LastRefresh { get; set; }
        public HealthItemStatus Status { get; set; }
        public string Configuration { get; set; }
        public string Message { get; set; }

        public void SetStatus(HealthItemStatus status, string activityId, string message = "")
        {
            SetStatus(status, message);
            ActivityId = activityId;
        }

        public void SetStatus(HealthItemStatus status, string message = "")
        {
            Status = status;
            LastRefresh = DateTime.Now;
            Message = message;
        }

        public void SetBaseInfo(string virtualServiceName, string hostId, string taskName)
        {
            VirtualServiceName = virtualServiceName;
            HostId = hostId;
            TaskName = taskName;
            LastRefresh = DateTime.Now;
        }

        public enum HealthItemStatus
        {
            [DBValue("R")]
            Running,
            [DBValue("D")]
            Delay,
            [DBValue("S")]
            Stopped,
            [DBValue("E")]
            Error,
            [DBValue("I")]
            Disabled,
        }
    }
}