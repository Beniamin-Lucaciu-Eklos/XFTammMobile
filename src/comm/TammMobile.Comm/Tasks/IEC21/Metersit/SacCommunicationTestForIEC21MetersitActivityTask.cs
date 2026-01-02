using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.IEC21.Attributes.Metersit.Communication;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Metersit
{
    public class SacCommunicationTestForIEC21MetersitActivityTask : DeviceActivityTaskForIEC21
    {
        private readonly IEC21MetersitGsmActiveAttribute _gsmActiveAttribute;

        private readonly IEC21MetersitGsmStatusAttribute _gsmStatusAttribute;

        private Timer _timer;

        private IDeviceOperation _opeActivateGsm;

        private IDeviceOperation _opeGetGsmStatus;

        public SacCommunicationTestForIEC21MetersitActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity) : base(adapter, activity)
        {
            _gsmActiveAttribute = new IEC21MetersitGsmActiveAttribute(Adapter.Device);

            _gsmStatusAttribute = new IEC21MetersitGsmStatusAttribute(Adapter.Device);
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            _opeActivateGsm = CreateTemporarySequence().Add(DeviceOperationKind.TCO_S);
            ConfigureDeviceOperation(_opeActivateGsm, DeviceOperationKind.TCO_S, ClientResources.GetLocalizedDBDescription(DeviceOperationKind.TCO_S), isCritical: false);

            _opeGetGsmStatus = Activity.CurrentSequence.Add(DeviceOperationKind.COM_G);
            ConfigureDeviceOperation(_opeGetGsmStatus, DeviceOperationKind.COM_G, ClientResources.GetLocalizedDBDescription(DeviceOperationKind.COM_G), isCritical: true, isStartCommunicationTest: true);

            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunicationTest")))
                    throw new TaskCanceledException();

                var tcs = new TaskCompletionSource<GsmStatus>();

                await Adapter.ConnectAsync(Adapter.Device.Model.User0Password, Adapter.Device.Model.User0PasswordTypeId, 
                                            withAuthentication: true, CancellationToken)
                        .ConfigureAwait(false);

                Logger.WriteTrace(b => b.Add($"Writing value {_gsmActiveAttribute.TypedValue[_gsmActiveAttribute.Register]} using register {_gsmActiveAttribute.Register}"));

                var outcome = await PerformOperationAsync(_opeActivateGsm, _gsmActiveAttribute).ConfigureAwait(false);

                if (outcome?.IsSuccess == true)
                {
                    _opeActivateGsm.SetResult(DeviceOperationResult.Successful, isExecuted: true, _opeActivateGsm.ResultDescription);
                    
                    await WaitWithProgressAsync(Activity.Device.Model.CommParameters.CommunicationTestAfterWritingDelaySecs, ClientResources.GetResourceString("CommunicationTestInProgress")).ConfigureAwait(false);

                    _timer = new Timer(async state => await ReadResultAsync(state, tcs), state: null, dueTime: TimeSpan.Zero, period: TimeSpan.FromSeconds(5));
                }
                else
                {
                    _opeActivateGsm.SetResult(DeviceOperationResult.Unsuccessful, isExecuted: true, _opeActivateGsm.ResultDescription);

                    _opeGetGsmStatus.SetResult(DeviceOperationResult.NotPerformed, isExecuted: false, _opeGetGsmStatus.ResultDescription);

                    return new TrnTaskOutcome<Exception>(null);
                }

                return await AwaitTaskCompletionAsync(tcs);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(ex, _opeActivateGsm, _opeGetGsmStatus);
                
                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        private void ConfigureDeviceOperation(IDeviceOperation operation, DeviceOperationKind kind, string description, bool isCritical, bool isStartCommunicationTest = false)
        {
            operation.AssignDescription(description);

            operation.IsCritical = isCritical;
            
            operation.IsStartCommunicationTest = isStartCommunicationTest;
        }

        private async Task<TrnTaskOutcome<Exception>> AwaitTaskCompletionAsync(TaskCompletionSource<GsmStatus> tcs)
        {
            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMaskAndCode");

            using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(60)))
            using (var linked = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, CancellationToken))
            {
                linked.Token.Register(() => tcs.TrySetCanceled());

                try
                {
                    var operationResult = await tcs.Task;

                    if (operationResult == GsmStatus.CallSuccessful)
                    {
                        Func<string> getGsmInfoMessage = () => string.Format(gsmStatusInfoMask, _gsmStatusAttribute.Value, ClientResources.GetLocalizedDBDescription(_gsmStatusAttribute.Value));

                        string resultDescription = getGsmInfoMessage();

                        _opeGetGsmStatus.SetResult(DeviceOperationResult.Successful, true, resultDescription);
                    }
                    else
                        _opeGetGsmStatus.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetLocalizedDBDescription(_gsmStatusAttribute.GsmStatus));

                }
                catch (Exception ex) when (ex is OperationCanceledException || ex is TaskCanceledException)
                {
                    _opeGetGsmStatus.SetResult(DeviceOperationResult.Canceled, true, ClientResources.GetResourceString("OperationTimeout"));

                    return new TrnTaskOutcome<Exception>(ex);
                }
                catch (Exception ex)
                {
                    _opeGetGsmStatus.SetResultException(ex);
                }
                finally
                {
                    _timer?.Dispose();
                }
            }

            return new TrnTaskOutcome<Exception>(null);
        }

        private async Task HandleExceptionAsync(Exception ex, IDeviceOperation config, IDeviceOperation startTest)
        {
            await Adapter.DisconnectAsync(true, CancellationToken).ConfigureAwait(false);
            
            config.SetResultException(ex);
            
            startTest.SetResultException(ex);
        }

        private async Task ReadResultAsync(object state, TaskCompletionSource<GsmStatus> tcs)
        {
            CancellationToken.ThrowIfCancellationRequested();

            var outcome = await PerformOperationAsync(_opeGetGsmStatus, _gsmStatusAttribute).ConfigureAwait(false);

            if (outcome.IsSuccess)
            {
                GsmStatus currentStatus = _gsmStatusAttribute.GsmStatus;

                if (currentStatus != GsmStatus.CallInProgress)
                {
                    _timer?.Change(Timeout.Infinite, 0);

                    tcs.TrySetResult(currentStatus);
                }
            }
        }


        protected override void PreparePendingOperations()
        {
        }
    }
}
