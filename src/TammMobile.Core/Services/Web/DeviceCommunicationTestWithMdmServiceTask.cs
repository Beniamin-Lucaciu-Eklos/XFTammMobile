using System;
using System.Threading.Tasks;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;

namespace TammMobile.Core.Services.Web
{
    public class DeviceCommunicationTestWithMdmServiceTask : TrnTask<DeviceCommunicationTestDetailOutcome>
    {
        private const int DefaultTaskTimeoutMinutes = 15;
        private const int DefaultTaskCallbackSeconds = 30;
        private string _progressDescriptionFormat;
        private readonly IDeviceUnitOfWork _uow;
        private readonly DeviceCommunicationTestRequestV1 _request;

        public DeviceCommunicationTestWithMdmServiceTask(string title,
                                                            IDeviceUnitOfWork uow,
                                                            DeviceCommunicationTestRequestV1 request)
            : base(title, TimeSpan.FromMinutes(DefaultTaskTimeoutMinutes), uow.Logger)
        {
            _uow = uow;
            _request = request;
            _progressDescriptionFormat = "DeviceCommunicationTestWithMdmServiceProgressFormat".GetClientResource();
        }

        protected override async Task<TrnTaskOutcome<DeviceCommunicationTestDetailOutcome>> DoWorkAsync()
        {
            var result = new TrnTaskOutcome<DeviceCommunicationTestDetailOutcome>(new DeviceCommunicationTestDetailOutcome(MdmDeviceCommunicationTestStatus.Pending));

            using (var trace = _uow.Logger.Tracing(TMLogTag.DeviceCommunicationTestWithMdmService))
            {
                try
                {
                    using (_uow.HoldConnection())
                    {
                        var mdmServiceKind = _uow.Context.Stage.Device.Model.Service;

                        trace.Logger.WriteEntry(TMLogTag.DeviceCommunicationTestWithMdmService, TMLogDetail.Request, null, null, _request);

                        var communicationtestRequestReceived = await _uow.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                            repowebApi.CreateDeviceCommunicationTestRequestV1(mdmServiceKind, _request, ct), CancellationToken)
                            .ConfigureAwait(false);

                        if (communicationtestRequestReceived.IsSuccess)
                        {
                            string communicationTestId = communicationtestRequestReceived.Outcome.Data.Id;
                            while (!IsCanceled)
                            {
                                var deviceCommunicationTest = await _uow.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                    repowebApi.LoadMdmDeviceCommunicationTestAsync(mdmServiceKind, communicationTestId, ct), CancellationToken)
                                    .ConfigureAwait(false);

                                MdmDeviceCommunicationTestStatus? deviceCommunicationtestStatus = null;
                                if (deviceCommunicationTest.IsSuccess)
                                {
                                    var outcome = deviceCommunicationTest.Outcome.Data;
                                    deviceCommunicationtestStatus = outcome.Status.Value;
                                    bool isStatusCompleted = deviceCommunicationtestStatus == MdmDeviceCommunicationTestStatus.Completed;
                                    var canCompletedTestResult = isStatusCompleted;
                                    canCompletedTestResult |= deviceCommunicationtestStatus == MdmDeviceCommunicationTestStatus.Failed;

                                    if (canCompletedTestResult)
                                    {
                                        var testStatus = deviceCommunicationtestStatus.Value;
                                        var failReason = (MdmDeviceCommunicationFailReason?)outcome.DeviceCommunicationInfo?.FailReason;
                                        result = new TrnTaskOutcome<DeviceCommunicationTestDetailOutcome>
                                            (new DeviceCommunicationTestDetailOutcome(testStatus, failReason));
                                        break;
                                    }
                                }

                                var progressDescription = string.Format(_progressDescriptionFormat,
                                                                        DateTime.Now.FormatAsUIDateTime(),
                                                                        deviceCommunicationtestStatus is not null
                                                                        ? ResourcesHelper.GetLocalizedDBDescription(deviceCommunicationtestStatus.Value)
                                                                        : null);

                                trace.Logger.WriteEntry(TMLogTag.DeviceCommunicationTestWithMdmService, TMLogDetail.Step, null, progressDescription, _request);

                                if (!CanPerform(progressDescription, 1))
                                    throw new TaskCanceledException();

                                await Task.Delay(TimeSpan.FromSeconds(DefaultTaskCallbackSeconds), CancellationToken).ConfigureAwait(false);
                            }

                            if (IsCanceled)
                                result = new TrnTaskOutcome<DeviceCommunicationTestDetailOutcome>(new DeviceCommunicationTestDetailOutcome(MdmDeviceCommunicationTestStatus.Pending));
                        }
                        else
                        {
                            trace.Trace(TMLogDetail.Request, communicationtestRequestReceived?.ErrorOutcome?.Data?.ErrorMessage);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _uow.Logger.WriteError(ex, b => b.AddTag(TMLogTag.DeviceCommunicationTestWithMdmService));
                    result = new TrnTaskOutcome<DeviceCommunicationTestDetailOutcome>(ex);
                }
            }

            return result;
        }

        protected override DeviceCommunicationTestDetailOutcome DefaultResult
        {
            get { return new DeviceCommunicationTestDetailOutcome(MdmDeviceCommunicationTestStatus.Pending); }
        }
    }
}
