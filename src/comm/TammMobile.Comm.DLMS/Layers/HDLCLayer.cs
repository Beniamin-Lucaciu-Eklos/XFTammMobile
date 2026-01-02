using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Tsm;
using Tsm.Dlms;
using Tsm.Hdlc;
using Tsm.Iec;
using Tsm.Iec.Mode;
using Tsm.Iec.ModeProtocol;
using Tsm.Llc;

namespace TammMobile.Comm.Dlms.Layers
{
    public class HDLCLayer : ConnectableLayer<IDLMSIdentityData, HDLCSettings>, IHDLCLayer
    {
        private HdlcChannel _hdlcChannel;
        private LlcChannel _llcChannel;
        private IecChannel _iecChannel;
        private ModeEProgrammingProtocol _modeEProgramming;

        public event EventHandler<DataEventArgs> DataReceived;

        public HDLCLayer(IDLMSIdentityData identityData, HDLCSettings settings, IPhysicalLayer physicalLayer, ITrnLogger logger)
            : base(identityData, settings, physicalLayer, logger)
        {
        }

        public async Task ConnectAsync(CancellationToken cancellationToken)
        {
            using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

            try
            {
                await CommHelper.ConnectRetryAsync(async ct =>
                {
                    await DisconnectAsync(true, ct).ConfigureAwait(false);

                    switch (IdentityData.Model.ProtocolVersion)
                    {
                        case ProtocolVersion.DLMS_LLSCP_ISKRA:
                        case ProtocolVersion.DLMS_LLSCP_ACTARIS:
                        case ProtocolVersion.DLMS_LLSCP_LANDISGYR:
                            {
                                await EnterIecModeEAsync(sendBreakOnDisconnect: false, ct).ConfigureAwait(false);

                                await ConnectCoreAsync(_modeEProgramming, ct).ConfigureAwait(false);
                            }
                            break;

                        default:
                            await ConnectCoreAsync(PhysicalLayer.LowerLayer, ct).ConfigureAwait(false);
                            break;
                    }
                },
                Settings.Retries, IdentityData.Model.CommParameters.FirstHdlcConnectionTimeout, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex.IsDeviceTimeoutException())
            {
                Logger.WriteError(ex);

                await DisconnectAsync(true, cancellationToken).ConfigureAwait(false);

                throw new NoDeviceDetectedException(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await DisconnectAsync(true, cancellationToken).ConfigureAwait(false);

                throw;
            }
        }

        private async Task EnterIecModeEAsync(bool sendBreakOnDisconnect, CancellationToken cancellationToken)
        {
            _iecChannel = await IEC21Helper.ConnectIecAt300BaudAsync(PhysicalLayer, Settings.ResponseTimeout, sendBreakOnDisconnect, cancellationToken).ConfigureAwait(false);

            var modEBuilder = new ModeEProgrammingBuilder()
            {
                AnnouncedMode = (byte)'2',
                WantedBaudrate = IdentityData.CurrentBaudRate
            };

            _modeEProgramming = await modEBuilder.EnterModeAsync(_iecChannel, cancellationToken).ConfigureAwait(false);
        }

        private async Task ConnectCoreAsync(ILowerLayer lowerLayer, CancellationToken cancellationToken)
        {
            HdlcAddress localAddress = ComputeLocalAddress(IdentityData, Settings.AssociationKind);

            HdlcAddress remoteAddress = ComputeRemoteAddress(IdentityData.Model.ProtocolVersion, Settings.AssociationKind);

            int milliSecondsBetweenConnections = ComputeMilliSecondsBetweenConnections(IdentityData.Model.ProtocolVersion);

            await Task.Delay(milliSecondsBetweenConnections).ConfigureAwait(false);

            switch (IdentityData.Model.ProtocolVersion)
            {
                case ProtocolVersion.DLMS_UNITS_MG_WATERTECH:
                    _hdlcChannel = await new HdlcBuilder(localAddress, remoteAddress)
                    {
                        TxMaxPDUSize = 1000,
                        RxMaxPDUSize = 1000,
                        WinSizeRx = 1,
                        WinSizeTx = 1,
                        SendConnectOptions = true,
                        MaxRetriesCount = (uint)Settings.Retries,
                        TimeoutMS = Settings.OpenTimeout.ToUIntMilliseconds()
                    }
                    .ConnectAsync(lowerLayer, cancellationToken)
                    .ConfigureAwait(false);
                    break;

                case ProtocolVersion.DLMS_UNITS_MG_AEM:
                    _hdlcChannel = await new HdlcBuilder(localAddress, remoteAddress)
                    {
                        MaxRetriesCount = 2,
                        WaitForCloseDuringDispose = true,
                        RxMaxPDUSize = 255,
                        SendConnectOptions = true
                    }
                    .ConnectAsync(lowerLayer, cancellationToken)
                    .ConfigureAwait(false);
                    break;

                case ProtocolVersion.DLMS_LLSCP_ITRON_CORUS:

                    await CommHelper.ConnectRetryAsync(async ct =>
                    {
                        _hdlcChannel = await new HdlcBuilder(localAddress, remoteAddress)
                        {
                            MaxRetriesCount = 2
                        }
                        .ConnectAsync(lowerLayer, ct)
                        .ConfigureAwait(false);
                    }, 3, PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay, cancellationToken);

                    break;

                case ProtocolVersion.DLMS_UNITS_IM_SAMGAS:
                    _hdlcChannel = await new HdlcBuilder(localAddress, remoteAddress)
                    {
                        TxMaxPDUSize = 1000,
                        RxMaxPDUSize = 1000,
                        MaxRetriesCount = (uint)Settings.Retries,
                        TimeoutMS = Settings.OpenTimeout.ToUIntMilliseconds()
                    }
                    .ConnectAsync(lowerLayer, cancellationToken)
                    .ConfigureAwait(false);
                    break;

                default:
                    _hdlcChannel = await new HdlcBuilder(localAddress, remoteAddress)
                    {
                        MaxRetriesCount = (uint)Settings.Retries,
                        TimeoutMS = Settings.OpenTimeout.ToUIntMilliseconds()
                    }
                    .ConnectAsync(lowerLayer, cancellationToken)
                    .ConfigureAwait(false);
                    break;
            }

            _hdlcChannel.DataReceived += OnDataReceived;

            _llcChannel = LlcBuilder.CreateChannel(_hdlcChannel);
        }

        public override async Task DisconnectAsync(bool forced, CancellationToken cancellationToken)
        {
            if (forced || !Settings.KeepConnectionOpened)
            {
                using var trace = Logger.WriteTraceMethodExecution(b => b.AddTag(TMLogTag.DeviceCommFlow));

                if (_hdlcChannel is not null)
                {
                    try
                    {
                        await _hdlcChannel.CloseAsync(Settings.CloseTimeout, cancellationToken).ConfigureAwait(false);

                        _hdlcChannel.DataReceived -= OnDataReceived;
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);
                    }
                    finally
                    {
                        _hdlcChannel = null;
                    }
                }

                if (_llcChannel is not null)
                {
                    try
                    {
                        await _llcChannel.DisposeAsync().ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);
                    }
                    finally
                    {
                        _llcChannel = null;
                    }
                }

                if (_iecChannel is not null)
                {
                    try
                    {
                        await _iecChannel.CloseAsync(Settings.CloseTimeout, cancellationToken).ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);
                    }
                    finally
                    {
                        _iecChannel = null;
                    }
                }

                if (_modeEProgramming is not null)
                {
                    try
                    {
                        await _modeEProgramming.DisposeAsync().ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);
                    }
                    finally
                    {
                        _modeEProgramming = null;
                    }
                }
            }
        }

        private static HdlcAddress ComputeLocalAddress(IDLMSIdentityData identityData, DeviceAssociationKind associationKind)
        {
            switch (associationKind)
            {
                case DeviceAssociationKind.InstallerMaintainer:
                case DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate:
                    if (identityData.Model.ProtocolVersion == ProtocolVersion.DLMS_LLSCP_ITRON_CORUS)
                    {
                        return new HdlcAddress((byte)0x7A);
                    }
                    return new HdlcAddress((byte)Units11291.ClientId.InstallerMaintainer);

                case DeviceAssociationKind.Management:
                case DeviceAssociationKind.ManagementLls:
                case DeviceAssociationKind.ManagementForFirmwareUpdate:
                    if (identityData.Model.ProtocolVersion == ProtocolVersion.DLMS_LLSCP_ITRON_CORUS)
                    {
                        return new HdlcAddress((byte)0x7A);
                    }
                    return new HdlcAddress((byte)Units11291.ClientId.Management);


                case DeviceAssociationKind.Broadcasting:
                    return new HdlcAddress((byte)Units11291.ClientId.Broadcasting);

                case DeviceAssociationKind.Public:
                    if (identityData.Model.ProtocolVersion == ProtocolVersion.DLMS_LLSCP_ITRON_CORUS)
                    {
                        return new HdlcAddress((byte)0x7A);
                    }
                    return new HdlcAddress((byte)Units11291.ClientId.Public);

                default:
                    throw new ArgumentException(nameof(DeviceAssociationKind));
            }
        }

        private static HdlcAddress ComputeRemoteAddress(ProtocolVersion protocolVersion, DeviceAssociationKind deviceAssociationKind)
        {
            switch (protocolVersion)
            {
                case ProtocolVersion.DLMS_UNITS_IM_METERITALIA:
                case ProtocolVersion.DLMS_UNITS_MG_SICONIA:
                    return new HdlcAddress(logicalAddress: 1, physicalAddress: 16);

                case ProtocolVersion.DLMS_UNITS_MG_AEM:
                    return new HdlcAddress(1, (ushort)0x50);

                case ProtocolVersion.DLMS_LLSCP_ISKRA:
                    return new HdlcAddress(1, (ushort)17);

                case ProtocolVersion.DLMS_LLSCP_ACTARIS:
                    {
                        if (deviceAssociationKind == DeviceAssociationKind.Public)
                            return new HdlcAddress(1, 17, 2);
                        else
                            return new HdlcAddress(17, 17, 2);
                    }

                default:
                    return new HdlcAddress(1);
            }
        }

        private static int ComputeMilliSecondsBetweenConnections(ProtocolVersion protocolVersion)
        {
            switch (protocolVersion)
            {
                case ProtocolVersion.DLMS_UNITS_IM_SSM_ICON_250_LTE:
                    return 2000;

                default:
                    return 0;
            }
        }

        public LlcChannel GetLlcChannel()
        {
            return _llcChannel;
        }

        protected virtual void OnDataReceived(object sender, DataEventArgs args)
        {
            DataReceived?.Invoke(sender, args);
        }
    }
}