using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Itron
{
    public class DeviceAffiliationForItronGallusNetDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private PM1NetworkStatusForUniTSAttribute _pm1NetworkStatus;
        private DLMSAttribute<List<DLMSPM1LogbookCaptureObjects>> _pm1LogbookCaptureObjects;
        private PM1LogbookEntriesInUseForUniTSAttribute _pm1LogbookEntriesInUse;
        private bool _isCritical;

        public DeviceAffiliationForItronGallusNetDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pm1NetworkStatus = new PM1NetworkStatusForUniTSAttribute(Activity.Device);
            _pm1LogbookCaptureObjects = new PM1LogbookCaptureObjectsForUniTSAttribute(Activity.Device);
            _pm1LogbookEntriesInUse = new PM1LogbookEntriesInUseForUniTSAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                    .ConfigureAwait(false);

                await PerformAffiliationAsync().ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        private async Task PerformAffiliationAsync()
        {
            IDeviceOperation opeAffiliation = Activity.CurrentSequence.Add(DeviceOperationKind.MAS_A);
            opeAffiliation.IsCritical = _isCritical;

            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                IDeviceOperation opeGetNetworkStatus = await ReadNetworkStatusAsync(0).ConfigureAwait(false);

                if (opeGetNetworkStatus.Result != DeviceOperationResult.Successful)
                {
                    throw new InvalidOperationException(opeGetNetworkStatus.ResultDescription);
                }

                if (!_pm1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode))
                {
                    IDeviceOperation opeCommutation = Activity.CurrentSequence.Add(DeviceOperationKind.MRF_A);

                    UniTSPM1NetworkStatusModeFlags flg = new UniTSPM1NetworkStatusModeFlags();
                    flg.SetFlag(DLMSPM1NetworkStatusMode.RFMode, true);
                    Activity.ValuesForWriting.PM1NetworkStatus.SetValue(flg);

                    PM1CommutationForUniTSMethod methodCommutation = new PM1CommutationForUniTSMethod(Activity.Device);

                    await PerformOperationAsync(opeCommutation, methodCommutation).ConfigureAwait(false);
                    if (opeCommutation.Result != DeviceOperationResult.Successful)
                    {
                        throw new InvalidOperationException(ClientResources.GetResourceString("RFModeNotActive"));
                    }
                }

                await PerformCAffiliationAsync(opeAffiliation).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                opeAffiliation.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
            }
        }

        private async Task PerformCAffiliationAsync(IDeviceOperation opeAffiliation)
        {
            await ResetPM1LogbookAsync(40).ConfigureAwait(false);
            await ReadPM1LogbookEntriesInUseAsync(60).ConfigureAwait(false);

            IDeviceOperation opeGetPM1LogbookCaptureObjects = await ReadPM1LogbookCaptureObjectsAsync(80).ConfigureAwait(false);

            uint lastLogbookEntriesCount = _pm1LogbookEntriesInUse.Value;
            var lastTimestamp = _pm1LogbookCaptureObjects.Value is not null && _pm1LogbookCaptureObjects.Value.Count > 0 && _pm1LogbookCaptureObjects.Value.First() is not null
                                ? _pm1LogbookCaptureObjects.Value.First().LocalDateTime
                                : DateTime.MinValue;

            await StartAffiliationAsync(opeAffiliation, 100).ConfigureAwait(false);
        }

        private async Task<IDeviceOperation> ReadNetworkStatusAsync(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("CheckingRFMode"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeGetNetworkStatus = CreateTemporarySequence().Add(DeviceOperationKind.MRF_G);

            await PerformOperationAsync(opeGetNetworkStatus, _pm1NetworkStatus).ConfigureAwait(false);

            return opeGetNetworkStatus;
        }

        private async Task ResetPM1LogbookAsync(int percentage)
        {
            IDeviceOperation opePM1LogbookReset = CreateTemporarySequence().Add(DeviceOperationKind.RPL_A);

            if (!CanPerform(opePM1LogbookReset.Description, percentage))
                throw new TaskCanceledException();

            await PerformOperationAsync(opePM1LogbookReset).ConfigureAwait(false);

            if (opePM1LogbookReset.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opePM1LogbookReset.ResultDescription);
        }

        private async Task ReadPM1LogbookEntriesInUseAsync(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("ReadingLogbook"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeGetLogbookEntriesInUse = CreateTemporarySequence().Add(DeviceOperationKind.LB1_G);
            await PerformOperationAsync(opeGetLogbookEntriesInUse, _pm1LogbookEntriesInUse).ConfigureAwait(false);

            if (opeGetLogbookEntriesInUse.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeGetLogbookEntriesInUse.ResultDescription);
        }

        private async Task<IDeviceOperation> ReadPM1LogbookCaptureObjectsAsync(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("ReadingLogbook"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeGetPM1LogbookCaptureObjects = CreateTemporarySequence().AddIfSupported(DeviceOperationKind.DL1_G);
            if (opeGetPM1LogbookCaptureObjects is null)
                opeGetPM1LogbookCaptureObjects = CreateTemporarySequence().AddIfSupported(DeviceOperationKind.DL1_R);


            await PerformOperationAsync(opeGetPM1LogbookCaptureObjects, _pm1LogbookCaptureObjects)
                .ConfigureAwait(false);

            if (opeGetPM1LogbookCaptureObjects.Result == DeviceOperationResult.Successful && _pm1LogbookCaptureObjects.Value is not null)
            {
                DLMSPM1LogbookCaptureObjects captureObjects = _pm1LogbookCaptureObjects.Value.OrderByDescending(x => x.LocalDateTime).FirstOrDefault();
                if (captureObjects is not null)
                {
                    string peerLdn = captureObjects.PeerMacAddress.GatewayPeerMacAddressToLdn();
                    opeGetPM1LogbookCaptureObjects.ResultDescription = string.Format(ClientResources.GetResourceString("PM1LogbookResultMask"),
                                                                                        peerLdn,
                                                                                        captureObjects.ReceivedRSSI,
                                                                                        captureObjects.PhyTransmittingERPower);
                }
            }

            return opeGetPM1LogbookCaptureObjects;
        }

        private async Task<IDeviceOperation> StartAffiliationAsync(IDeviceOperation opeAffiliation, int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("StartAffiliationProcedure"), percentage))
                throw new TaskCanceledException();

            await PerformOperationAsync(opeAffiliation, new PM1ActivateAffiliationForItronGallusNetMethod(Activity.Device))
                .ConfigureAwait(false);

            return opeAffiliation;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}