using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Methods.UniTS.General;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;


namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.MeterItalia
{
    public class DeviceAffiliationForMeteritalia169DLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private PM1NetworkStatusForUniTSAttribute _pm1NetworkStatus;
        private PM1LogbookCaptureObjectsForUniTSAttribute _pm1LogbookCaptureObjects;
        private PM1LogbookEntriesInUseForUniTSAttribute _pm1LogbookEntriesInUse;
        private PM1AffiliationParamsForUniTSAttribute _pm1AffiliationParams;
        private bool _isCritical;

        public DeviceAffiliationForMeteritalia169DLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical) : base(adapter, activity)
        {
            _pm1NetworkStatus = new PM1NetworkStatusForUniTSAttribute(Adapter.Device);
            _pm1LogbookCaptureObjects = new PM1LogbookCaptureObjectsForUniTSAttribute(Adapter.Device);
            _pm1LogbookEntriesInUse = new PM1LogbookEntriesInUseForUniTSAttribute(Adapter.Device);
            _pm1AffiliationParams = new PM1AffiliationParamsForUniTSAttribute(Adapter.Device);
            _isCritical = isCritical;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Activity.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                    .ConfigureAwait(false);

                await StartAffiliationAsync().ConfigureAwait(false);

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

        private async Task StartAffiliationAsync()
        {
            IDeviceOperation opeAffiliation = Activity.CurrentSequence.Add(DeviceOperationKind.MAS_A);
            opeAffiliation.IsCritical = _isCritical;

            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                // 1. leggere PM1 network status
                IDeviceOperation opeGetNetworkStatus = await ReadNetworkStatusAsync(0).ConfigureAwait(false);

                if (opeGetNetworkStatus.Result != DeviceOperationResult.Successful)
                {
                    throw new InvalidOperationException(opeGetNetworkStatus.ResultDescription);
                }

                // 2. Se il modulo RF è attivo, lo disattivo
                if (_pm1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode))
                {
                    IDeviceOperation opeCommutation = await DeactivateRFModeAsync(10).ConfigureAwait(false);

                    if (opeCommutation.Result != DeviceOperationResult.Successful)
                    {
                        throw new InvalidOperationException(ClientResources.GetResourceString("RFModeNotActive"));
                    }
                }

                //3. Verifica stato orfano
                if (!_pm1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano))
                {
                    //Devo portare il dispositivo in Modo Orfano
                    IDeviceOperation opeCommutation = await ActivateOrphanStateAsync(20).ConfigureAwait(false);

                    if (opeCommutation.Result != DeviceOperationResult.Successful)
                    {
                        throw new InvalidOperationException(ClientResources.GetResourceString("OrphanModeNotActive"));
                    }
                }

                await PerformAffiliationAsync(opeAffiliation).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                opeAffiliation.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
            }
        }

        private async Task<IDeviceOperation> DeactivateRFModeAsync(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("SwitchPM1ToActive"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeCommutation = CreateTemporarySequence().Add(DeviceOperationKind.MRF_A);

            UniTSPM1NetworkStatusModeFlags flag = new UniTSPM1NetworkStatusModeFlags();

            flag.SetFlag(DLMSPM1NetworkStatusMode.RFMode, false);

            Activity.ValuesForWriting.PM1NetworkStatus.SetValue(flag);

            PM1CommutationForUniTSMethod methodCommutation = new PM1CommutationForUniTSMethod(Activity.Device);

            await PerformOperationAsync(opeCommutation, methodCommutation).ConfigureAwait(false);

            return opeCommutation;
        }

        private async Task<IDeviceOperation> ActivateOrphanStateAsync(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("SwitchPM1ToOrphan"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeCommutation = CreateTemporarySequence().Add(DeviceOperationKind.MCO_A);

            UniTSPM1NetworkStatusModeFlags flag = new UniTSPM1NetworkStatusModeFlags();

            flag.SetFlag(DLMSPM1NetworkStatusMode.Orfano, true);

            Activity.ValuesForWriting.PM1NetworkStatus.SetValue(flag);

            PM1OrphanCommutationForUniTSMethod methodCommutation = new PM1OrphanCommutationForUniTSMethod(Activity.Device);

            await PerformOperationAsync(opeCommutation, methodCommutation).ConfigureAwait(false);

            return opeCommutation;
        }

        private async Task PerformAffiliationAsync(IDeviceOperation opeAffiliation)
        {
            // 4. Leggere i parametri di affiliazione
            await ReadAffiliationParamsAsync(30).ConfigureAwait(false);

            // ?
            await ResetPM1LogbookAsync(40).ConfigureAwait(false);

            // Attiva affiliazione
            await StartAffiliationAsync(opeAffiliation, 100).ConfigureAwait(false);

            if (opeAffiliation.Result == DeviceOperationResult.Successful)
            {
                TimeSpan tsTimeout = TimeSpan.FromMinutes(_pm1AffiliationParams.Value.MaxDurationMinutes);
                Stopwatch sw = Stopwatch.StartNew();

                try
                {
                    string waitMessage = ClientResources.GetResourceString("WaitingForAffiliationOutcome");

                    if (!CanPerform(waitMessage))
                        throw new TaskCanceledException();

                    bool timeoutOccurred = true;
                    while (sw.Elapsed < tsTimeout)
                    {
                        if (!CanPerform(ClientResources.GetResourceString("VerifyAffiliationOutcome"), 30))
                            throw new TaskCanceledException();

                        IDeviceOperation opeGetNetworkStatus = await ReadNetworkStatusAsync(60).ConfigureAwait(false);
                        if (opeGetNetworkStatus.Result == DeviceOperationResult.Successful && !_pm1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano))
                        {
                            //Il dispositivo ha lasciato lo stato orfano
                            //Leggo i dettagli dell'affiliazione
                            IDeviceOperation opeGetPM1LogbookCaptureObjects = await ReadPM1LogbookCaptureObjectsAsync(90).ConfigureAwait(false);

                            timeoutOccurred = false;

                            opeAffiliation.SetResult(
                                result: DeviceOperationResult.Successful,
                                isExecuted: true,
                                resultDescription: opeGetPM1LogbookCaptureObjects.Result == DeviceOperationResult.Successful && !opeGetPM1LogbookCaptureObjects.ResultDescription.IsNullOrWhiteSpace() ? opeGetPM1LogbookCaptureObjects.ResultDescription : ClientResources.GetResourceString("AffiliationOutcomeSuccessful"));
                            break;
                        }
                        else
                        {
                            await WaitWithProgressAsync(5, waitMessage).ConfigureAwait(false);
                        }
                    }

                    if (timeoutOccurred)
                    {
                        throw new TimeoutException(string.Format(ClientResources.GetResourceString("OperationTimeoutMask"), _pm1AffiliationParams.Value.MaxDurationMinutes));
                    }
                }
                finally
                {
                    sw.Stop();
                }
            }
        }

        private async Task<IDeviceOperation> ReadNetworkStatusAsync(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("CheckingRFMode"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeGetNetworkStatus = CreateTemporarySequence().Add(DeviceOperationKind.MRF_G);

            await PerformOperationAsync(opeGetNetworkStatus, _pm1NetworkStatus).ConfigureAwait(false);

            return opeGetNetworkStatus;
        }

        private async Task ReadAffiliationParamsAsync(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("ReadingAffiliationParameters"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeGetParams = CreateTemporarySequence().Add(DeviceOperationKind.MAP_G);

            await PerformOperationAsync(opeGetParams, _pm1AffiliationParams).ConfigureAwait(false);

            if (opeGetParams.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeGetParams.ResultDescription);
        }

        private async Task ResetPM1LogbookAsync(int percentage)
        {
            IDeviceOperation opePM1LogbookReset = CreateTemporarySequence().Add(DeviceOperationKind.RPL_A);

            if (!CanPerform(opePM1LogbookReset.Description, percentage))
                throw new TaskCanceledException();

            await PerformOperationAsync(opePM1LogbookReset).ConfigureAwait(false);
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

            IDeviceOperation opeGetPM1LogbookCaptureObjects = CreateTemporarySequence().Add(DeviceOperationKind.DL1_G);

            await PerformOperationAsync(opeGetPM1LogbookCaptureObjects, _pm1LogbookCaptureObjects).ConfigureAwait(false);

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

            await PerformOperationAsync(opeAffiliation, new PM1ActivateAffiliationMethod(Activity.Device))
                .ConfigureAwait(false);

            return opeAffiliation;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
