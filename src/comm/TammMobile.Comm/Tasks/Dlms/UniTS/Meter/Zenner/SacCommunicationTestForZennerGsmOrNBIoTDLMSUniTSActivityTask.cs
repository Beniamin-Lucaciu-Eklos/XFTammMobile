using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Zenner
{
    public class SacCommunicationTestForZennerGsmOrNBIoTDLMSUniTSActivityTask : DeviceActivityTaskForDlms
    {
        private bool _mustDelay;
        private bool _isCritical;

        public SacCommunicationTestForZennerGsmOrNBIoTDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical) : base(adapter, activity)
        {
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            IDeviceOperation opeTestConfig = Activity.CurrentSequence.Add(DeviceOperationKind.TCO_S);
            opeTestConfig.AssignDescription(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.TCO_S));
            opeTestConfig.IsCritical = false;

            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationKind.TCO_A);
            opeStartTest.IsStartCommunicationTest = true;
            opeStartTest.AssignDescription(ClientResources.GetLocalizedDBDescription(DeviceOperationKind.TCO_A));
            opeStartTest.IsCritical = _isCritical;

            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartComunicationTest")))
                    throw new TaskCanceledException();

                if (_mustDelay)
                    await WaitWithProgressAsync(5, ClientResources.GetResourceString("StartComunicationTest"))
                        .ConfigureAwait(false);

                try
                {
                    await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken).ConfigureAwait(false);

                    await PerformOperationAsync(opeTestConfig);

                    await PerformOperationAsync(opeStartTest);

                }
                finally
                {
                    await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
                }

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                opeStartTest.SetResultException(ex);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }
    }
}
