using CoreBluetooth;
using System;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Tsm.Comm;

namespace TammMobile.iOS
{
    [DataContract]
    public class TMBleCommDevice : ICommDevice
    {
        internal CBPeripheral _realDevice;
        public CBCentralManager manager;

        public TMBleCommDevice(CBCentralManager manager, CBPeripheral device)
        {
            _realDevice = device;
            Id = device.Identifier.ToString();
            Name = device.Name;
            this.manager = manager;
        }

        public bool CanChangeSpeed => true;

        public int SwitchDelayMsecs => 0;

        [DataMember]
        public string Id { get; protected set; }

        [DataMember]
        public string Name { get; protected set; }

        public CommInterface Interface => CommInterface.BlueTooth;

        public static bool IsDeviceCompatible(CBPeripheral bd)
        {
            return bd.Name is not null;
        }

        public async Task<IUartConnection> OpenAsync(TimeSpan openTimeout, TimeSpan closeTimeout, CancellationToken cancellationToken)
        {
            var connection = new TMBleCommConnection(manager, this, closeTimeout);

            await connection.OpenAsync(openTimeout, cancellationToken).ConfigureAwait(false);

            return connection;
        }

        public bool Equals(ICommDevice other)
        {
            return other.Id.Equals(Id) && other.Name.Equals(Name);
        }
    }
}
