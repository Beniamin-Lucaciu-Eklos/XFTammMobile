using System;
using System.Threading;
using System.Threading.Tasks;
using Tsm.Comm;

namespace TammMobile.Comm.Physical
{
    public class TMBleCommDevice : ICommDevice
    {
        private readonly ICommDevice _realDevice;
        private const string GenericName = "";

        public TMBleCommDevice(string name, ICommDevice realDevice)
        {
            _realDevice = realDevice;
        }

        public string Id => _realDevice?.Id;

        public string Name => _realDevice?.Name;

        public CommInterface Interface => CommInterface.Ble;

        public bool CanChangeSpeed => _realDevice?.CanChangeSpeed ?? true;

        public int SwitchDelayMsecs => _realDevice?.SwitchDelayMsecs ?? 0;

        public bool Equals(ICommDevice other) => _realDevice?.Equals(other) ?? false;

        public override int GetHashCode() => _realDevice?.GetHashCode() ?? 1;

        public Task<IUartConnection> OpenAsync(TimeSpan openTimeout, TimeSpan closeTimeout, CancellationToken cancellationToken)
        {
            return _realDevice?.OpenAsync(openTimeout, closeTimeout, cancellationToken) ?? Task.FromResult<IUartConnection>(null);
        }
    }
}