using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Fiorentini.Nfc.Attributes;
using TammMobile.Comm.Fiorentini.Nfc.Settings;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Helpers;
using TammMobile.Core.App;
using TammMobile.Core.Comm;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm;
using Tsm.Comm;
using Tsm.St25Dv;
using Tsm.WaterPf;

namespace TammMobile.Comm.Fiorentini.Nfc.Layers
{
    public class FiorentiniNfcLayer : ConnectableLayer<IFiorentiniNfcIdentityData, FiorentiniNfcSettings>, IFiorentiniNfcLayer
    {
        private WaterPfChannel _waterChannel;

        private St25DvChannel _st25DvChannel;

        private IUartConnection _nfcConnection;

        private ITMPlatformService _platformService;

        public FiorentiniNfcLayer(IFiorentiniNfcIdentityData identityData, FiorentiniNfcSettings settings, IPhysicalLayer physicalLayer, ITMPlatformService platformService, ITrnLogger logger)
            : base(identityData, settings, physicalLayer, logger)
        {
            _platformService = platformService;
        }

        public virtual async Task ConnectAsync(CancellationToken cancellationToken, string key)
        {
            try
            {
                if (IsConnected) 
                    return;

                var password = FiorentiniAquoHelper.ConvertNumericPasswordToByteArray(key);

                var device = await _platformService.AcquireNfcDevice(cancellationToken).ConfigureAwait(false);

                _nfcConnection = await device.OpenAsync(Settings.OpenTimeout, Settings.CloseTimeout, cancellationToken)
                                        .ConfigureAwait(false);

                _st25DvChannel = new St25DvBuilder() { TimeoutMS = (int) Settings.ResponseTimeout.TotalMilliseconds }.CreateChannel(_nfcConnection);

                _waterChannel = await new WaterPfBuilder() { TimeoutMS = (int)Settings.ResponseTimeout.TotalMilliseconds }
                                            .CreateChannel(_st25DvChannel, password, CancellationToken.None)
                                            .ConfigureAwait(false);
                IsConnected = true;
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }

        public virtual async Task<TrnTaskOutcome<List<FiorentiniNfcDeviceField>>> ReadAsync(FiorentiniNfcDeviceField attribute)
        {
            try
            {
                var res = await _waterChannel.SendCommandAsync(attribute.Command, null, CancellationToken.None)
                                                .ConfigureAwait(false);

                if (res is not null)
                {
                    attribute.AcquireValue(res.Data);
                }

                await Task.Delay(Settings.AfterReadingDelay).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }

            return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>();
        }

        public virtual async Task WriteAsync(FiorentiniNfcDeviceField attribute, CancellationToken cancellationToken)
        {
            try
            {
                byte[] data = null;

                if (attribute is FiorentiniAquoDeviceField deviceField && deviceField.TypedValue is not null)
                {
                    var typedValue = deviceField.TypedValue;

                    if (!typedValue.TryGetValue(attribute.Command, out data))
                        throw new InvalidOperationException("Cannot find the command");
                }

                var res = await _waterChannel?.SendCommandAsync(attribute.Command, data, CancellationToken.None);

                if (res is not null)
                {
                    attribute.AcquireValue(res.Data);
                }

                await Task.Delay(Settings.AfterWritingDelay).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        private async Task CloseWaterChannelAsync()
        {
            if (_waterChannel is null)
                return;

            try
            {
                await _waterChannel.DisposeAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _ = ex;
            }
            finally
            {
                _waterChannel = null;
            }
        }

        private async Task CloseNfcConnectionAsync()
        {
            if (_nfcConnection is null)
                return;

            try
            {
                await _nfcConnection.DisposeAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _ = ex;
            }
            finally
            {
                _nfcConnection = null;
            }
        }

        private async Task CloseSt25DvChannelAsync()
        {
            if (_st25DvChannel is null)
                return;

            try
            {
                await _st25DvChannel.DisposeAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _ = ex;
            }
            finally
            {
                _st25DvChannel = null;
            }
        }

        public override async Task DisconnectAsync(bool force, CancellationToken cancellationToken)
        {
            try
            {
                _platformService.ReleaseNfcDevice();

                await CloseWaterChannelAsync().ConfigureAwait(false);

                await CloseSt25DvChannelAsync().ConfigureAwait(false);

                await CloseNfcConnectionAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                // silent fail
            }
            finally
            {
                IsConnected = false;
            }
        }

        public bool IsConnected { get; protected set; }
    }
}
