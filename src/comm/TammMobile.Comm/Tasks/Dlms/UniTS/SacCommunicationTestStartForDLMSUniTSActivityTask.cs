using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class SacCommunicationTestStartForDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private bool _mustDelay;
        private bool _isCritical;

        public SacCommunicationTestStartForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationKind.TCO_A);
            opeStartTest.IsStartCommunicationTest = true;
            opeStartTest.IsCritical = _isCritical;

            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartComunicationTest")))
                    throw new TaskCanceledException();

                if (_mustDelay)
                {
                    await WaitWithProgressAsync(5, ClientResources.GetResourceString("StartComunicationTest"))
                         .ConfigureAwait(false);
                }

                await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken).ConfigureAwait(false);

                await PerformOperationAsync(opeStartTest).ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                if (opeStartTest.Result == DeviceOperationResult.Successful)
                {
                    await WaitWithProgressAsync(Activity.Device.Model.CommParameters.CommunicationTestAfterWritingDelaySecs, ClientResources.GetResourceString("CommunicationTestInProgress"))
                            .ConfigureAwait(false);
                }

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                opeStartTest.SetResultException(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}