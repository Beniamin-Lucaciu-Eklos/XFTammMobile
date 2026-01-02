using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Comm.IEC21.Types;
using TammMobile.Core;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm.Iec;
using Tsm.Iec.Authentication;
using Tsm.Iec.Mode;

namespace TammMobile.Comm.IEC21.Layers
{
    public class IEC21Layer : ConnectableLayer<IIEC21IdentityData, IEC21Settings>, IIEC21Layer
    {
        private IecChannel _iecChannel;
        private IProgrammingMode _modeCProgramming;
        private bool _isConnected = false;

        public IEC21Layer(IIEC21IdentityData identityData, IEC21Settings settings, IPhysicalLayer physicalLayer, ITrnLogger logger)
            : base(identityData, settings, physicalLayer, logger)
        {
        }

        public async Task ConnectAsync(CancellationToken cancellationToken)
        {
            if (_isConnected)
            {
                Logger.WriteWarning("Connection is already opened.", TMLogTag.DeviceCommFlow);
                return;
            }

            using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

            try
            {
                await CommHelper.ConnectRetryAsync(async ct =>
                {
                    await DisconnectAsync(true, ct).ConfigureAwait(false);

                    await ConnectModeCAsync(ct).ConfigureAwait(false);
                },
                Settings.Retries, IdentityData.Model.CommParameters.FirstHdlcConnectionTimeout, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await DisconnectAsync(true, cancellationToken).ConfigureAwait(false);

                throw;
            }
        }

        private async Task ConnectModeCAsync(CancellationToken cancellationToken)
        {
            try
            {
                ModeCProgrammingBuilder modCBuilder;

                if (IdentityData.Model.ProtocolVersion == ProtocolVersion.IEC21_METERSIT)
                    _iecChannel = await IEC21Helper.ConnectIecAt9600BaudAsync(PhysicalLayer, Settings.ResponseTimeout, sendBreakOnDisconnect: false, cancellationToken).ConfigureAwait(false);
                else
                    _iecChannel = await IEC21Helper.ConnectIecAt300BaudAsync(PhysicalLayer, Settings.ResponseTimeout, sendBreakOnDisconnect: true, cancellationToken).ConfigureAwait(false);

                TimeSpan interCommandDelay = IdentityData.Model.CommParameters.InterCommandDelay;

                if (IdentityData.Model.ProtocolVersion == ProtocolVersion.IEC21_ELSTER)
                {
                    ElsterEncryptedAuthentication auth = new ElsterEncryptedAuthentication(Settings.PasswordTypeId, Settings.Password);

                    modCBuilder = new ModeCProgrammingBuilder()
                    {
                        WantedBaudrate = IdentityData.CurrentBaudRate,
                        Authentication = auth,
                        SendAuthentication = true,
                    };
                }
                else
                {
                    IecPlainAuthentication auth = new IecPlainAuthentication(Settings.PasswordTypeId, Settings.Password);
                    bool withAuthentication = (IdentityData.Model.ProtocolVersion == ProtocolVersion.IEC21_SIEMENS) ? true : Settings.WithAuthentication;
                    bool sendSwitch = IdentityData.Model.ProtocolVersion == ProtocolVersion.IEC21_METERSIT ? false : true;

                    modCBuilder = new ModeCProgrammingBuilder()
                    {
                        WantedBaudrate = IdentityData.CurrentBaudRate,
                        Authentication = auth,
                        SendAuthentication = withAuthentication,
                        SendSwitch = sendSwitch,
                        InterCommandDelay = interCommandDelay
                    };
                }

                _modeCProgramming = await modCBuilder.EnterModeAsync(_iecChannel, cancellationToken).ConfigureAwait(false);

                _isConnected = true;
            }
            catch (Exception ex) when (ex.IsDeviceTimeoutException())
            {
                _isConnected = false;

                throw new DeviceAuthenticationFailException(ex);
            }
            catch (Exception ex)
            {
                _isConnected = false;

                _ = ex;
                throw;
            }
        }

        public Task<string> ReadAsync(string address, char commandTypeId, CancellationToken cancellationToken)
        {
            return _modeCProgramming.ReadAsync(address, commandTypeId, cancellationToken);
        }

        public Task WriteAsync(string addressAndData, char commandTypeId, CancellationToken cancellationToken)
        {
            return _modeCProgramming.WriteAsync(addressAndData, commandTypeId, cancellationToken);
        }

        public override async Task DisconnectAsync(bool forced, CancellationToken cancellationToken)
        {
            using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

            if (forced || !Settings.KeepConnectionOpened)
            {

                if (IdentityData.Model.ProtocolVersion == ProtocolVersion.IEC21_ELSTER)
                {
                    //TMBL [CR_INT] to be removed or parametrized
                    await Task.Delay(2000).ConfigureAwait(false);
                }

                try
                {
                    if (_iecChannel is not null)
                    {
                        await _iecChannel.CloseAsync(Settings.CloseTimeout, cancellationToken).ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex);
                }

                try
                {
                    if (_modeCProgramming is not null)
                    {
                        await _modeCProgramming.DisposeAsync().ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex);
                }

                _iecChannel = null;
                _modeCProgramming = null;

                _isConnected = false;
            }
            else
            {
                Logger.WriteWarning("Connection is kept opened.", TMLogTag.DeviceCommFlow);
            }
        }
    }
}