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

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Aem
{
    public class DeviceAffiliationForAemEus169DLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private PM1NetworkStatusForUniTSAttribute _pm1NetworkStatus;
        private PM1LogbookCaptureObjectsForUniTSAttribute _pm1LogbookCaptureObjects;
        private bool _isCritical;

        public DeviceAffiliationForAemEus169DLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical) : base(adapter, activity)
        {
            _pm1NetworkStatus = new PM1NetworkStatusForUniTSAttribute(Adapter.Device);
            _pm1LogbookCaptureObjects = new PM1LogbookCaptureObjectsForUniTSAttribute(Adapter.Device);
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
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                // 1. leggere PM1 network status
                IDeviceOperation opeGetNetworkStatus = await ReadNetworkStatusAsync(33).ConfigureAwait(false);

                if (opeGetNetworkStatus.Result != DeviceOperationResult.Successful)
                {
                    throw new InvalidOperationException(opeGetNetworkStatus.ResultDescription);
                }

                // 2. Se il modulo RF è attivo, lo disattivo
                if (_pm1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode))
                {
                    IDeviceOperation opeCommutation = await DeactivateRFModeAsync(48).ConfigureAwait(false);

                    if (opeCommutation.Result != DeviceOperationResult.Successful)
                    {
                        throw new InvalidOperationException(ClientResources.GetResourceString("RFModeNotActive"));
                    }
                }

                IDeviceOperation opeAffiliation = Activity.CurrentSequence.Add(DeviceOperationKind.MAS_A);
                opeAffiliation.IsCritical = _isCritical;

                await PerformCAffiliationAsync(opeAffiliation, 66).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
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

        private async Task PerformCAffiliationAsync(IDeviceOperation opeAffiliation, int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("StartAffiliationProcedure"), percentage))
                throw new TaskCanceledException();

            await PerformOperationAsync(opeAffiliation, new PM1ActivateAffiliationMethod(Activity.Device))
                .ConfigureAwait(false);

            if (opeAffiliation.Result == DeviceOperationResult.Successful)
            {
                TimeSpan tsTimeout = TimeSpan.FromMinutes(MaxDurationMinutes);
                Stopwatch sw = Stopwatch.StartNew();

                try
                {
                    string waitMessage = ClientResources.GetResourceString("WaitingForAffiliationOutcome");

                    if (!CanPerform(waitMessage))
                        throw new TaskCanceledException();

                    bool timeoutOccurred = true;
                    while (sw.Elapsed < tsTimeout)
                    {
                        if (!CanPerform(ClientResources.GetResourceString("VerifyAffiliationOutcome"), 33))
                            throw new TaskCanceledException();

                        IDeviceOperation opeGetNetworkStatus = await ReadNetworkStatusAsync(66).ConfigureAwait(false);
                        if (opeGetNetworkStatus.Result == DeviceOperationResult.Successful && !_pm1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano))
                        {
                            //Il dispositivo ha lasciato lo stato orfano
                            //Leggo i dettagli dell'affiliazione
                            IDeviceOperation opeGetPM1LogbookCaptureObjects = await ReadPM1LogbookCaptureObjectsAsync(99).ConfigureAwait(false);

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
                        var timeoutDescritpion = string.Format(ClientResources.GetResourceString("OperationTimeoutMask"), MaxDurationMinutes);

                        opeAffiliation.SetResult(
                                result: DeviceOperationResult.Unsuccessful,
                                isExecuted: true,
                                resultDescription: timeoutDescritpion);

                        throw new TimeoutException(timeoutDescritpion);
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

        //[TMB-EMA] Define a device comm param?
#if DEBUG_TEST_FEATURES
        private const byte MaxDurationMinutes = 1;
#else
        private const byte MaxDurationMinutes = 30;
#endif

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
