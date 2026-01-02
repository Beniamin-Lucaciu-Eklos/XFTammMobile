using System;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Tsm.Comm;

namespace TammMobile.Comm
{
    [DataContract]
    public class TMBleVirtualCommDevice : ICommDevice
    {
        private readonly ICommDevice _realDevice;

        public TMBleVirtualCommDevice(ICommDevice realDevice)
        {
            _realDevice = realDevice;
            VirtualId = nameof(TMBleVirtualCommDevice);
            VirtualName = Resources.Client.Resources.BLEDevice;
            Interface = CommInterface.Ble;
        }

        public string Id => _realDevice?.Id ?? VirtualId;

        public string Name => _realDevice?.Name ?? VirtualName;

        [DataMember(Name = nameof(Id))]
        public string VirtualId { get; protected set; }

        [DataMember(Name = nameof(Name))]
        public string VirtualName { get; protected set; }

        [DataMember]
        public CommInterface Interface { get; protected set; }

        public bool CanChangeSpeed => _realDevice?.CanChangeSpeed ?? true;

        public int SwitchDelayMsecs => _realDevice?.SwitchDelayMsecs ?? 0;

        public Task<IUartConnection> OpenAsync(TimeSpan openTimeout, TimeSpan closeTimeout, CancellationToken cancellationToken)
        {
            return _realDevice.OpenAsync(openTimeout, closeTimeout, cancellationToken) ?? throw new NotImplementedException();
        }

        public static bool operator ==(TMBleVirtualCommDevice a, TMBleVirtualCommDevice b)
        {
            if (object.ReferenceEquals(a, b))
                return true;

            if (((object)a is null) || ((object)b is null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(TMBleVirtualCommDevice a, TMBleVirtualCommDevice b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Equals
        /// </summary>
        /// <param name="obj"></param>
        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;

            var stronglyTypedObj = obj as TMBleVirtualCommDevice;

            if ((object)stronglyTypedObj is null)
                return false;

            return Equals(stronglyTypedObj);
        }

        public bool Equals(ICommDevice other)
        {
            var stronglyTypedObj = other as TMBleVirtualCommDevice;

            if ((object)stronglyTypedObj is null)
                return false;

            return Equals(stronglyTypedObj);
        }

        /// <summary>
        /// Equals
        /// </summary>
        /// <param name="other"></param>
        public bool Equals(TMBleVirtualCommDevice other)
        {
            if ((object)other is null)
                return false;

            bool isEqual = Id == other.Id && Name == other.Name;

            return isEqual;
        }

        /// <summary>
        /// Serves as the default hash function.
        /// </summary>
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}