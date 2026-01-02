using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Layers;
using TammMobile.Comm.Dlms.Maps;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.Tamm.Abstractions.Devices.TammMobile;
using Tsm.Comm;

namespace TammMobile.Comm.Dlms
{
    public class DLMSDeviceAdapter : DeviceAdapter<IDLMSIdentityData, DLMSFieldBase, DLMSSettings>
    {
        public DLMSDeviceAdapter(ITMDevice device, ITMContext context)
            : base(device, context)
        {
            Initialize();
        }

        protected virtual void Initialize()
        {
            var identityData = new DLMSIdentityData(Device);

            HdlcLayer = new HDLCLayer(identityData, Settings.Hdlc, PhysicalLayer, Logger);
            DlmsLayer = new DLMSLayer(identityData, Settings, PhysicalLayer, Logger);

            DLMSShortNameMap.WorkingPath = FileStorageOptions.DevicesMapsPath;
        }

        public async Task ConnectHdlcAsync(DeviceAssociationKind associationKind,
                                            StopBits stopBits,
                                            bool hardFlowControlMode,
                                            TimeSpan openTimeout,
                                            TimeSpan responseTimeout,
                                            TimeSpan closeTimeout,
                                            int retries,
                                            CancellationToken cancellationToken)
        {
            try
            {
                PrepareLayersSettings(associationKind, null, stopBits, hardFlowControlMode, openTimeout, responseTimeout, closeTimeout, retries, false);

                await PhysicalLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

                cancellationToken.ThrowIfCancellationRequested();

                switch (associationKind)
                {
                    case DeviceAssociationKind.InstallerMaintainer:
                    case DeviceAssociationKind.Management:
                    case DeviceAssociationKind.ManagementLls:
                    case DeviceAssociationKind.Public:
                        await ConnectDlmsForPublicAsync(cancellationToken).ConfigureAwait(false);
                        break;

                    default:
                        throw new NotSupportedException($"{nameof(DeviceAssociationKind)}: {HdlcLayer.Settings.AssociationKind}");
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                await DisconnectAsync(force: true, cancellationToken).ConfigureAwait(false);
                throw;
            }
        }

        public virtual Task ConnectAsync(DeviceAssociationKind associationKind, CancellationToken cancellationToken)
        {
            return ConnectAsync(associationKind,
                                Device.Keys.GetDlmsKey(associationKind, Device.Model.ProtocolVersion).ParseHexStringAsByteArray(),
                                PhysicalLayer.Settings.StopBits,
                                DLMSSettings.DefaultOpenTimeout,
                                DLMSSettings.DefaultResponseTimeout,
                                DLMSSettings.DefaultCloseTimeout,
                                DLMSSettings.DefaultRetries,
                                false,
                                cancellationToken);
        }

        public virtual Task ConnectAsync(DeviceAssociationKind associationKind,
                                         TimeSpan responseTimeout,
                                         CancellationToken cancellationToken)
        {
            return ConnectAsync(associationKind,
                                Device.Keys.GetDlmsKey(associationKind, Device.Model.ProtocolVersion).ParseHexStringAsByteArray(),
                                PhysicalLayer.Settings.StopBits,
                                DLMSSettings.DefaultOpenTimeout,
                                responseTimeout,
                                DLMSSettings.DefaultCloseTimeout,
                                DLMSSettings.DefaultRetries,
                                false,
                                cancellationToken);
        }

        public virtual Task ConnectAsync(DeviceAssociationKind associationKind,
                                         StopBits stopBits,
                                         CancellationToken cancellationToken)
        {
            return ConnectAsync(associationKind,
                                Device.Keys.GetDlmsKey(associationKind, Device.Model.ProtocolVersion).ParseHexStringAsByteArray(),
                                stopBits,
                                DLMSSettings.DefaultOpenTimeout,
                                DLMSSettings.DefaultResponseTimeout,
                                DLMSSettings.DefaultCloseTimeout,
                                DLMSSettings.DefaultRetries,
                                false,
                                cancellationToken);
        }

        public virtual async Task ConnectAsync(DeviceAssociationKind associationKind,
                                                IEnumerable<byte> key,
                                                StopBits stopBits,
                                                TimeSpan openTimeout,
                                                TimeSpan responseTimeout,
                                                TimeSpan closeTimeout,
                                                int retries,
                                                bool sessionDataQueryOmitted,
                                                CancellationToken cancellationToken)
        {
            try
            {
                PrepareLayersSettings(associationKind, key, stopBits, PhysicalConnectionSettings.DefaultHardFlowControlMode, openTimeout, responseTimeout, closeTimeout, retries, false);

                await PhysicalLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

                cancellationToken.ThrowIfCancellationRequested();

                Logger.WriteTrace(b => b.Add($"Connecting with {associationKind} profile").AddTag(TMLogTag.DeviceCommFlow));

                switch (associationKind)
                {
                    case DeviceAssociationKind.InstallerMaintainer:
                        await ConnectDlmsForInstallerMaintainerAsync(cancellationToken).ConfigureAwait(false);
                        break;

                    case DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate:
                        await ConnectDlmsForInstallerMaintainerFirmwareUpdateAsync(cancellationToken).ConfigureAwait(false);
                        break;

                    case DeviceAssociationKind.Management:
                        await ConnectDlmsForManagementAsync(cancellationToken).ConfigureAwait(false);
                        break;

                    case DeviceAssociationKind.ManagementLls:
                        await ConnectDlmsForManagementLlsAsync(cancellationToken).ConfigureAwait(false);
                        break;

                    case DeviceAssociationKind.ManagementForFirmwareUpdate:
                        await ConnectDlmsForManagementFirmwareUpdateAsync(cancellationToken).ConfigureAwait(false);
                        break;

                    case DeviceAssociationKind.Broadcasting:
                        await ConnectDlmsForBroadcastingAsync(cancellationToken).ConfigureAwait(false);
                        break;

                    case DeviceAssociationKind.Public:
                        await ConnectDlmsForPublicAsync(cancellationToken).ConfigureAwait(false);
                        break;

                    default:
                        throw new NotImplementedException($"{nameof(DeviceAssociationKind)}: {HdlcLayer.Settings.AssociationKind}");
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                await DisconnectAsync(force: true, cancellationToken).ConfigureAwait(false);
                throw;
            }
        }

        private async Task ConnectDlmsForInstallerMaintainerAsync(CancellationToken cancellationToken)
        {
            Logger.WriteTrace(b => b.Add($"Use key: {Settings.Key.ValueToString()}").AddTag(TMLogTag.DeviceSecurityKeysClearContent));

            Settings.Hdlc.AssociationKind = DeviceAssociationKind.InstallerMaintainer;

            await HdlcLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

            await DlmsLayer.ConnectAsync(HdlcLayer.GetLlcChannel(), cancellationToken).ConfigureAwait(false);
        }

        private async Task ConnectDlmsForInstallerMaintainerFirmwareUpdateAsync(CancellationToken cancellationToken)
        {
            Logger.WriteTrace(b => b.Add($"Use key: {Settings.Key.ValueToString()}").AddTag(TMLogTag.DeviceSecurityKeysClearContent));

            Settings.Hdlc.AssociationKind = DeviceAssociationKind.InstallerMaintainerForFirmwareUpdate;

            await HdlcLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

            await DlmsLayer.ConnectAsync(HdlcLayer.GetLlcChannel(), cancellationToken).ConfigureAwait(false);
        }

        private async Task ConnectDlmsForManagementAsync(CancellationToken cancellationToken)
        {
            Logger.WriteTrace(b => b.Add($"Use key: {Settings.Key.ValueToString()}").AddTag(TMLogTag.DeviceSecurityKeysClearContent));

            Settings.Hdlc.AssociationKind = DeviceAssociationKind.Management;

            await HdlcLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

            await DlmsLayer.ConnectAsync(HdlcLayer.GetLlcChannel(), cancellationToken).ConfigureAwait(false);
        }

        private async Task ConnectDlmsForManagementLlsAsync(CancellationToken cancellationToken)
        {
            Logger.WriteTrace(b => b.Add($"Use key: {Settings.Key.ValueToString()}").AddTag(TMLogTag.DeviceSecurityKeysClearContent));

            Settings.Hdlc.AssociationKind = DeviceAssociationKind.ManagementLls;

            await HdlcLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

            await DlmsLayer.ConnectAsync(HdlcLayer.GetLlcChannel(), cancellationToken).ConfigureAwait(false);
        }

        private async Task ConnectDlmsForManagementFirmwareUpdateAsync(CancellationToken cancellationToken)
        {
            Logger.WriteTrace(b => b.Add($"Use key: {Settings.Key.ValueToString()}").AddTag(TMLogTag.DeviceSecurityKeysClearContent));

            Settings.Hdlc.AssociationKind = DeviceAssociationKind.ManagementForFirmwareUpdate;

            await HdlcLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

            await DlmsLayer.ConnectAsync(HdlcLayer.GetLlcChannel(), cancellationToken).ConfigureAwait(false);
        }

        private async Task ConnectDlmsForBroadcastingAsync(CancellationToken cancellationToken)
        {
            Logger.WriteTrace(b => b.Add($"Use key: {Settings.Key.ValueToString()}").AddTag(TMLogTag.DeviceSecurityKeysClearContent));

            Settings.Hdlc.AssociationKind = DeviceAssociationKind.Broadcasting;

            await HdlcLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

            await DlmsLayer.ConnectAsync(HdlcLayer.GetLlcChannel(), cancellationToken).ConfigureAwait(false);
        }

        private async Task ConnectDlmsForPublicAsync(CancellationToken cancellationToken)
        {
            Settings.Hdlc.AssociationKind = DeviceAssociationKind.Public;

            await HdlcLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

            await DlmsLayer.ConnectAsync(HdlcLayer.GetLlcChannel(), cancellationToken).ConfigureAwait(false);

            await ReadCommSessionDataIfNeededAsync(false, cancellationToken).ConfigureAwait(false);
        }

        private void PrepareLayersSettings(DeviceAssociationKind associationKind,
                                            IEnumerable<byte> key,
                                            StopBits stopBits,
                                            bool hardFlowControlMode,
                                            TimeSpan openTimeout,
                                            TimeSpan responseTimeout,
                                            TimeSpan closeTimeout,
                                            int retries,
                                            bool sessionDataQueryOmitted)
        {
            PhysicalLayer.Settings.Initialize(AppOptions.SerializedCommDevice, Device.Model, Device.CommSessionData.CurrentBaudRate);

            PhysicalLayer.Settings.StopBits = stopBits;
            PhysicalLayer.Settings.HardFlowControlMode = hardFlowControlMode;

            Settings.Hdlc.AssociationKind = associationKind;
            Settings.Key = key;

            Settings.OpenTimeout = Settings.Hdlc.OpenTimeout = openTimeout;
            Settings.ResponseTimeout = Settings.Hdlc.ResponseTimeout = responseTimeout;
            Settings.CloseTimeout = Settings.Hdlc.CloseTimeout = closeTimeout;
            Settings.Retries = Settings.Hdlc.Retries = retries;
            Settings.SessionDataQueryOmitted = sessionDataQueryOmitted;
        }

        private async Task ReadCommSessionDataIfNeededAsync(bool withNewPublicConnection, CancellationToken cancellationToken)
        {
            IDLMSIdentityData identityData = DlmsLayer.IdentityData;

            if (!identityData.IsIMFrameCounterSupported
                && !identityData.IsMgFrameCounterSupported)
            {
                return;
            }

            var currentAssociationKind = Settings.Hdlc.AssociationKind;

            using var restoreAssociation = new TrnDisposableAction(() => Settings.Hdlc.AssociationKind = currentAssociationKind);

            List<DLMSFieldBase> attributesToRead = new List<DLMSFieldBase>();

            try
            {
                if (withNewPublicConnection)
                {
                    Settings.Hdlc.AssociationKind = DeviceAssociationKind.Public;

                    await HdlcLayer.ConnectAsync(cancellationToken).ConfigureAwait(false);

                    await DlmsLayer.ConnectAsync(HdlcLayer.GetLlcChannel(), cancellationToken).ConfigureAwait(false);
                }

                if (identityData.IsIMFrameCounterSupported)
                    attributesToRead.Add(identityData.IMFrameCounter);

                if (identityData.IsMgFrameCounterSupported)
                    attributesToRead.Add(identityData.MgFrameCounter);

                await ReadAsync(attributesToRead, cancellationToken).ConfigureAwait(false);
            }
            finally
            {
                if (withNewPublicConnection)
                {
                    await DisconnectDlmsHdlcLayers(true, cancellationToken).ConfigureAwait(false);
                }
            }

            ReconciliateSessionData();
        }

        private void ReconciliateSessionData()
        {
            var identityData = DlmsLayer.IdentityData;

            if (identityData.IsIMFrameCounterSupported)
            {
                identityData.IMFrameCounter.AcknowledgeReading(Device, identityData.IMFrameCounter.ValueException);
            }

            if (identityData.IsMgFrameCounterSupported)
            {
                identityData.MgFrameCounter.AcknowledgeReading(Device, identityData.MgFrameCounter.ValueException);
            }
        }

        public async Task<TrnTaskOutcome<List<HDLCRawField>>> WriteHdlcAsync(List<HDLCRawField> attributes, CancellationToken cancellationToken)
        {
            using (HDLCWriteTask taskWrite = new HDLCWriteTask(HdlcLayer, HdlcLayer.Settings, attributes, cancellationToken, Logger))
            {
                var outcome = await taskWrite.RunAsync().ConfigureAwait(false);
                return outcome;
            }
        }

        public override async Task<TrnTaskOutcome<List<DLMSFieldBase>>> ReadAsync(List<DLMSFieldBase> attributes, CancellationToken cancellationToken)
        {
            using (var taskRead = new DLMSReadTask(DlmsLayer, attributes, cancellationToken, Logger))
            {
                var outcome = await taskRead.RunAsync().ConfigureAwait(false);
                return outcome;
            }
        }

        public override async Task<TrnTaskOutcome<List<DLMSFieldBase>>> WriteAsync(List<DLMSFieldBase> attributes, CancellationToken cancellationToken)
        {
            using (var taskWrite = new DLMSWriteTask(DlmsLayer, attributes, cancellationToken, Logger))
            {
                var outcome = await taskWrite.RunAsync().ConfigureAwait(false);
                return outcome;
            }
        }

        private async Task DisconnectDlmsHdlcLayers(bool force, CancellationToken cancellationToken)
        {
            try
            {
                await DlmsLayer.DisconnectAsync(force, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }

            try
            {
                await HdlcLayer.DisconnectAsync(force, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }

            try
            {
                ReconciliateSessionData();
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        public override async Task DisconnectAsync(bool force, CancellationToken cancellationToken)
        {
            await DisconnectDlmsHdlcLayers(force, cancellationToken).ConfigureAwait(false);

            try
            {
                await PhysicalLayer.DisconnectAsync(force, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        public override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, DLMSFieldBase taskProperty, IDeviceValues values)
        {
            string detailedDescription = null;
            return detailedDescription;
        }

        public override TammMobileDeviceProtocolKind Protocol { get { return TammMobileDeviceProtocolKind.Dlms; } }

        public IHDLCLayer HdlcLayer { get; private set; }

        public IDLMSLayer DlmsLayer { get; private set; }

        protected override async ValueTask DisposeCoreAsync()
        {
            try
            {
                await base.DisposeCoreAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }

            try
            {
                DLMSShortNameMap.Instance.Clear();
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }
    }
}
