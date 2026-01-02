#if DEBUG_TEST_FEATURES
using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Shared.Layers;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm.Comm;

namespace TammMobile.Comm.Physical
{
    public class TMCommDeviceFake : ICommDevice
    {
        public TMCommDeviceFake(string name, CommInterface @interface, ITrnLogger logger)
        {
            Name = name;
            Interface = @interface;
            Logger = logger;
        }

        public string Id => Name;

        public string Name { get; }

        public CommInterface Interface { get; }

        public bool CanChangeSpeed => true;

        public int SwitchDelayMsecs => 0;

        public ITrnLogger Logger { get; }

        public async Task<IUartConnection> OpenAsync(TimeSpan openTimeout, TimeSpan closeTimeout, CancellationToken cancellationToken)
        {
            var connection = new TMLowerLayerFake(this, closeTimeout);

            await connection.OpenAsync(openTimeout, cancellationToken).ConfigureAwait(false);

            return connection;
        }

        public static bool operator ==(TMCommDeviceFake a, TMCommDeviceFake b)
        {
            if (object.ReferenceEquals(a, b))
                return true;

            if (((object)a is null) || ((object)b is null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(TMCommDeviceFake a, TMCommDeviceFake b)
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

            var stronglyTypedObj = obj as TMCommDeviceFake;

            if ((object)stronglyTypedObj is null)
                return false;

            return Equals(stronglyTypedObj);
        }

        public bool Equals(ICommDevice other)
        {
            var stronglyTypedObj = other as TMCommDeviceFake;

            if ((object)stronglyTypedObj is null)
                return false;

            return Equals(stronglyTypedObj);
        }

        /// <summary>
        /// Equals
        /// </summary>
        /// <param name="other"></param>
        public bool Equals(TMCommDeviceFake other)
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
#endif