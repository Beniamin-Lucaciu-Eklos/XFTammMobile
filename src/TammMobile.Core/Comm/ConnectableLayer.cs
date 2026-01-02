using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using Terranova.CrossPlatform.Core.Diagnostics;
using Xamarin.Forms;

namespace TammMobile.Core.Comm
{
    public interface IConnectableLayer<TIdentityData, TSettings> : IAsyncDisposable
        where TIdentityData : IDeviceIdentityData
        where TSettings : ICommLayerSettings
    {
        Task DisconnectAsync(bool forced, CancellationToken cancellationToken);

        TIdentityData IdentityData { get; }

        TSettings Settings { get; }

        IPhysicalLayer PhysicalLayer { get; }
    }

    public abstract class ConnectableLayer<TIdentityData, TSettings> : IConnectableLayer<TIdentityData, TSettings>
        where TIdentityData : IDeviceIdentityData
        where TSettings : ICommLayerSettings
    {
        public ConnectableLayer(TIdentityData identityData, TSettings settings, IPhysicalLayer physicalLayer, ITrnLogger logger)
        {
            IdentityData = identityData;
            Settings = settings;
            PhysicalLayer = physicalLayer;
            Logger = logger;
        }

        public abstract Task DisconnectAsync(bool forced, CancellationToken cancellationToken);

        public TIdentityData IdentityData { get; }

        public TSettings Settings { get; }

        public IPhysicalLayer PhysicalLayer { get; }

        protected ITrnLogger Logger { get; }

        public async ValueTask DisposeAsync()
        {
            try
            {
                await DisposeCoreAsync().ConfigureAwait(false);

#pragma warning disable CA1816 // Dispose methods should call SuppressFinalize
                GC.SuppressFinalize(this);
#pragma warning restore CA1816 // Dispose methods should call SuppressFinalize
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        protected virtual async ValueTask DisposeCoreAsync()
        {
            try
            {
                using (var ctsDisconnection = new CancellationTokenSource(Settings.CloseTimeout))
                {
                    await DisconnectAsync(true, ctsDisconnection.Token).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }
    }
}
