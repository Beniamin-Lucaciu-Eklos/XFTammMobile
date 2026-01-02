using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Comm.IEC21.Layers;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.Tamm.Abstractions.Devices.TammMobile;
using Tsm.Comm;
using Tsm.Iec;

namespace TammMobile.Comm.IEC21
{
    public class IEC21DeviceAdapter : DeviceAdapter<IIEC21IdentityData, IEC21TMDeviceField, IEC21Settings>
    {
        public IEC21DeviceAdapter(ITMDevice device, ITMContext context)
            : base(device, context)
        {
            Initialize();
        }

        protected virtual void Initialize()
        {
            Iec21Layer = new IEC21Layer(new IEC21IdentityData(Device), Settings, PhysicalLayer, Logger);
        }

        public Task ConnectAsync(string password,
                                 char passwordTypeId,
                                 bool withAuthentication,
                                 CancellationToken cancellationToken)
        {
            return ConnectAsync(password,
                                passwordTypeId,
                                withAuthentication,
                                StopBits.One,
                                false,
                                IEC21Settings.DefaultOpenTimeout,
                                IEC21Settings.DefaultResponseTimeout,
                                IEC21Settings.DefaultCloseTimeout,
                                IEC21Settings.DefaultRetries,
                                cancellationToken
                                );
        }

        public virtual async Task ConnectAsync(string password,
                                               char passwordTypeId,
                                               bool withAuthentication,
                                               StopBits stopBits,
                                               bool hardFlowControlMode,
                                               TimeSpan openTimeout,
                                               TimeSpan responseTimeout,
                                               TimeSpan closeTimeout,
                                               int retries,
                                               CancellationToken cancellationToken)
        {
            using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

            try
            {
                PrepareLayersSettings(password,
                                      passwordTypeId,
                                      withAuthentication,
                                      stopBits,
                                      hardFlowControlMode,
                                      openTimeout,
                                      responseTimeout,
                                      closeTimeout,
                                      retries);

                await DisconnectAsync(cancellationToken).ConfigureAwait(false);

                await PhysicalLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

                cancellationToken.ThrowIfCancellationRequested();

                await Iec21Layer.ConnectAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _ = ex;

                await DisconnectAsync(force: true, cancellationToken).ConfigureAwait(false);

                throw;
            }
        }

        private void PrepareLayersSettings(string password,
                                           char passwordTypeId,
                                           bool withAuthentication,
                                           StopBits stopBits,
                                           bool hardFlowControlMode,
                                           TimeSpan openTimeout,
                                           TimeSpan responseTimeout,
                                           TimeSpan closeTimeout,
                                           int retries
                                           )
        {
            PhysicalLayer.Settings.Initialize(AppOptions.SerializedCommDevice, Device.Model, Device.CommSessionData.CurrentBaudRate);

            switch (Device.Model.ProtocolVersion)
            {
                case ProtocolVersion.IEC21_METERSIT:
                    PhysicalLayer.Settings.Parity = Parity.None;
                    break;

                default:
                    PhysicalLayer.Settings.BaudRate = 300;
                    PhysicalLayer.Settings.Parity = IEC21Settings.DefaultParity;
                    break;
            }

            PhysicalLayer.Settings.StopBits = stopBits;
            PhysicalLayer.Settings.HardFlowControlMode = hardFlowControlMode;
            PhysicalLayer.Settings.KeepConnectionOpened = Device.Model.CommParameters.KeepConnectionOpened;

            Settings.Password = password;
            Settings.PasswordTypeId = passwordTypeId;
            Settings.WithAuthentication = withAuthentication;
            Settings.OpenTimeout = openTimeout;
            Settings.ResponseTimeout = responseTimeout;
            Settings.CloseTimeout = closeTimeout;
            Settings.Retries = retries;
            Settings.KeepConnectionOpened = Device.Model.CommParameters.KeepConnectionOpened;
        }

        public override async Task<TrnTaskOutcome<List<IEC21TMDeviceField>>> ReadAsync(List<IEC21TMDeviceField> attributes, CancellationToken cancellationToken)
        {
            using (var tRead = new IEC21ReadTask(Iec21Layer, attributes, cancellationToken, Logger))
            {
                var outcome = await tRead.RunAsync().ConfigureAwait(false);
                return outcome;
            }
        }

        public virtual async Task<TrnTaskOutcome<string>> ReadOutAsync(CancellationToken cancellationToken)
        {
            await DisconnectAsync(force: true, cancellationToken).ConfigureAwait(false);

            try
            {
                PhysicalLayer.Settings.BaudRate = 300;
                PhysicalLayer.Settings.MustSwitchBaudRate = false;
                PhysicalLayer.Settings.StopBits = StopBits.One;
                PhysicalLayer.Settings.DataBits = 7;
                PhysicalLayer.Settings.Parity = Parity.Even;
                PhysicalLayer.Settings.HardFlowControlMode = false;

                await PhysicalLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

                IecBuilder builder = new IecBuilder()
                {
                    RxMaxPDUSize = uint.MaxValue,
                    ResponseTimeout = Device.Model.CommParameters.LongOperationResponseTimeout,
                    InterCharacterTimeout = TimeSpan.Zero,
                    SendBreakOnDisconnect = true
                };

                string outcome = await builder.ReadoutModeAsync(PhysicalLayer.LowerLayer, PhysicalLayer.Settings.Model.CommParameters.BeforeBaudRateSwitchDelay, cancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<string>(outcome);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                return new TrnTaskOutcome<string>(ex);
            }
            finally
            {
                try
                {
                    await PhysicalLayer.DisconnectAsync(true, cancellationToken).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex);
                }
            }
        }

        public override async Task<TrnTaskOutcome<List<IEC21TMDeviceField>>> WriteAsync(List<IEC21TMDeviceField> attributes, CancellationToken cancellationToken)
        {
            using (var tWrite = new IEC21WriteTask(Iec21Layer, attributes, cancellationToken, Logger))
            {
                var outcome = await tWrite.RunAsync().ConfigureAwait(false);
                return outcome;
            }
        }

        public override async Task DisconnectAsync(bool force, CancellationToken cancellationToken)
        {
            using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

            try
            {
                await Iec21Layer.DisconnectAsync(force, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }

            try
            {
                await PhysicalLayer.DisconnectAsync(force, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        public override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, IEC21TMDeviceField taskProperty, IDeviceValues values)
        {
            string detailedDescription = null;
            return detailedDescription;
        }

        public override TammMobileDeviceProtocolKind Protocol { get { return TammMobileDeviceProtocolKind.Iec; } }

        public IIEC21Layer Iec21Layer { get; private set; }
    }
}