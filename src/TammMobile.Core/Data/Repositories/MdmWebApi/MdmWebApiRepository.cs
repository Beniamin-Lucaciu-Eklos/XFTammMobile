using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Security;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Resources;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace TammMobile.Core.Data
{
    public interface IMdmWebApiRepository : ITMWebApiRepository
    {
        Task<TrnHttpClientOutcome<LoggedUserV1>> LoginAsync(string userName, string password, TrnAuthenticationKind authenticationKind, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<CompanyV1>>> SearchMdmCompaniesAsync(string wfmId, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<OperatorV1>>> SearchMdmOperatorsAsync(string wfmId, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<SwSettingV1>>> SearchMdmSwSettingsAsync(string wfmId, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<TammMobileLicenseV1>> CreateMdmLicenseAsync(TammMobileLicenseRequestV1 licenseRequest, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<int>> RevokeMdmLicenseAsync(TammMobileLicenseRequestV1 licenseRequest, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<SecurityKeyV1>>> LoadDeviceSecurityKeysAsync(MdmServiceKind service, DeviceSecurityKeysV1WfmFilters filters, TammMobileDeviceSecurityKeysRequestV1 deviceSecurityKeysRequest, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<TammMobileLicenseV1>> SearchMdmLicenseAsync(TammMobileLicenseRequestV1 request, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<TammMobileProfileV1>> LoadMdmProfileAsync(string id, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<WorkForceOrderV1>>> SearchWorkForceOrdersAsync(string operatorId, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<WfmMassiveWorkForceDataReadingOrderV1>>> SearchWfmMassiveWorkForceDataReadingOrdersAsync(string operatorId, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<WfmWorkForceDataReadingOrderV1>>> SearchWfmWorkForceDataReadingOrdersAsync(string operatorId, string id, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>> UpdateWorkForceOrderStatusAsync
        (
            string operatorId,
            List<DbWorkForceActivity> activities,
            MdmWorkForceOrderRequestedStatus status,
            CancellationToken cancellationToken
        );

        Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>> FinalizeWorkForceOrderAsync
        (
            string operatorId,
            List<DbWorkForceActivity> activities,
            CancellationToken cancellationToken
        );

        Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>> CreateAppWorkForceOrdersAsync
        (
            List<DbWorkForceActivity> activities, CancellationToken cancellationToken
        );

        Task<TrnHttpClientOutcome<List<HesPluginMainInfoV1>>> SearchHesPlugins(string companyId, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<DeviceCommunicationTestV1>> CreateDeviceCommunicationTestRequestV1
            (MdmServiceKind service, DeviceCommunicationTestRequestV1 request, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<DeviceCommunicationTestV1>> LoadMdmDeviceCommunicationTestAsync(MdmServiceKind service, string id, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<WfmMassiveWorkForceDataReadingOrderActionRequestV1>> UpdateMassiveWorkforceDatareadingOrderStatusAsync(
                                                   string operatorId,
                                                   DbMassiveWorkForceDataReadingOrder dataReadingOrder,
                                                   List<DbWorkForceDataReadingActivity> activities,
                                                   MdmMassiveWorkForceDataReadingOrderActionKind action,
                                                   MdmMassiveWorkForceDataReadingOrderRequestedStatus status,
                                                   CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<WfmMassiveWorkForceDataReadingOrderActionRequestV1>> FinalizeMassiveWorkforceDatareadingOrderStatusAsync(
                                              string operatorId,
                                              DbMassiveWorkForceDataReadingOrder order,
                                              IEnumerable<DbWorkForceDataReadingActivity> activities,
                                              bool isLastDataBlock,
                                              CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<QuarterHourLoadProfileRawDataV1>>>> SendDeviceQuarterHourTracesAsync(IEnumerable<QuarterHourLoadProfileRawDataV1> items, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<HourlyLoadProfileRawDataV1>>>> SendDeviceHourlyTracesAsync(IEnumerable<TammMobileHourlyLoadProfileRawDataV1> items, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<ReadingRawDataV1>>>> SendDeviceReadingsAsync(IEnumerable<TammMobileReadingRawDataV1> items, CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<DeviceEventRawDataV1>>>> SendDeviceEventsAsync(IEnumerable<TammMobileDeviceEventRawDataV1> items, CancellationToken cancellationToken);
    }

    public class MdmWebApiRepository : TMWebApiRepository, IMdmWebApiRepository
    {
        protected const string MdmApplicationName = "@AMM";
        protected const string MdmRoutePrefix = "api/mdm/v1/wfm/tammmobile";

        public MdmWebApiRepository()
        {
            Settings.ApplicationName = MdmApplicationName;
            Settings.RoutePrefix = MdmRoutePrefix;
        }

        private void LogWebApiCall<TResult>(TrnHttpClientOutcome<TResult> result)
        {
            if (result.IsSuccess)
            {
                UnitOfWork.Logger.WriteInfo($"WebApi call: {result.RequestUrl} - Response StatusCode {result.Response.StatusCode}");
            }
            else
            {
                UnitOfWork.Logger.WriteError($"WebApi url: {result.RequestUrl}{Environment.NewLine} - {result.ErrorOutcome.Data.ErrorMessage}");
            }
        }

        protected override async Task<bool> PerformLoginAsync(CancellationToken cancellationToken)
        {
            try
            {
                var user = Settings.User();
                var loginOutcome = await LoginAsync(user.Name, user.Password, user.AuthenticationKind, cancellationToken).ConfigureAwait(false);
                return loginOutcome.IsSuccess;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return false;
            }
        }

        protected async Task<TrnHttpClientOutcome<TOutcome>> PerformOperationWithSilentLoginAsync<TOutcome>(
            Func<CancellationToken, Task<TrnHttpClientOutcome<TOutcome>>> webCall, CancellationToken cancellationToken)
        {
            var outcome = await PerformOperationAsync(webCall, cancellationToken);

            if (outcome.Response?.StatusCode == System.Net.HttpStatusCode.Unauthorized
                && UnitOfWork.Context.User.IsLoggedIn)
            {
                using var loginUnitOfWork = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<ILoginUnitOfWork>>().Create().Value;

                var user = loginUnitOfWork.Context.User;
                user.Token = null;

                using var loginTask = new LoginTask(user.Name, user.Password, user.CompanyId, user.AuthenticationKind, loginUnitOfWork);

                var loginOutcome = await loginTask.RunOnThreadPoolAsync().ConfigureAwait(false);
                if (loginOutcome.IsSuccess)
                {
                    var currentUser = Settings.User();
                    currentUser.Token = loginOutcome.Outcome.Token;
                    outcome = await PerformOperationAsync(webCall, cancellationToken);
                }
            }

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<LoggedUserV1>> LoginAsync(string userName, string password,
                                                                                    TrnAuthenticationKind authenticationKind,
                                                                                    CancellationToken cancellationToken)
        {
            var url = $"api/mdm/v1/auth/login/";

            var loginInfo = MdmWebApiMappingHelper.MapLoginInfoV1(userName, password, authenticationKind);

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationAsync(ct =>
            {
                return client.PerformPostAsync<TrnLoginInfoV1, LoggedUserV1>(url, loginInfo, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<CompanyV1>>> SearchMdmCompaniesAsync(string wfmId, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/companies/{wfmId}/";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformGetAsync<List<CompanyV1>>(url, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<OperatorV1>>> SearchMdmOperatorsAsync(string wfmId, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/operators/{wfmId}/";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformGetAsync<List<OperatorV1>>(url, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<SwSettingV1>>> SearchMdmSwSettingsAsync(string wfmId, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/swsettings/{wfmId}/";

            using var client = BuildWebApiClient();
            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformGetAsync<List<SwSettingV1>>(url, ct);
            },
            cancellationToken).ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<TammMobileResourceV1>>> SearchMdmMobileResourcesAsync(CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/resources/";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformGetAsync<List<TammMobileResourceV1>>(url, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<TammMobileLicenseV1>> CreateMdmLicenseAsync(TammMobileLicenseRequestV1 licenseRequest, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/licenses";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformPostAsync<TammMobileLicenseRequestV1, TammMobileLicenseV1>(url, licenseRequest, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<TammMobileLicenseV1>> SearchMdmLicenseAsync(TammMobileLicenseRequestV1 request, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/licenses/{GetQueryStringBuilder(request)}";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformGetAsync<TammMobileLicenseV1>(url, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<int>> RevokeMdmLicenseAsync(TammMobileLicenseRequestV1 request, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/licenses/{GetQueryStringBuilder(request)}";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformDeleteAsync(url, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<SecurityKeyV1>>> LoadDeviceSecurityKeysAsync(
                                                                        MdmServiceKind service,
                                                                        DeviceSecurityKeysV1WfmFilters filters, TammMobileDeviceSecurityKeysRequestV1 deviceSecurityKeysRequest,
                                                                        CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/securitykeys/{service}/{GetQueryStringBuilder(filters, deviceSecurityKeysRequest)}";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ctSecured =>
            {
                return PerformOperationAsync(ct =>
               {
                   return client.PerformGetAsync<List<SecurityKeyV1>>(url, ct);
               },
               ctSecured);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<TammMobileProfileV1>> LoadMdmProfileAsync(string id, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/swprofiles/{id}";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformGetAsync<TammMobileProfileV1>(url, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public async Task<TrnHttpClientOutcome<List<WfmMassiveWorkForceDataReadingOrderV1>>> SearchWfmMassiveWorkForceDataReadingOrdersAsync(string operatorId, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/massiveworkforcedatareadingorders/{operatorId}";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformGetAsync<List<WfmMassiveWorkForceDataReadingOrderV1>>(url, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }


        public async Task<TrnHttpClientOutcome<WfmMassiveWorkForceDataReadingOrderActionRequestV1>> FinalizeMassiveWorkforceDatareadingOrderStatusAsync(
                                                  string operatorId,
                                                  DbMassiveWorkForceDataReadingOrder order,
                                                  IEnumerable<DbWorkForceDataReadingActivity> activities,
                                                  bool isLastDataBlock,
                                                  CancellationToken cancellationToken)
        {

            var url = $"{Settings.RoutePrefix}/massiveworkforcedatareadingorders/{operatorId}/";

            WfmMassiveWorkForceDataReadingOrderActionRequestV1 patchRequest;

            patchRequest = new WfmMassiveWorkForceDataReadingOrderActionRequestV1
            {
                Id = order.WorkOrder.Id,
                Action = MdmMassiveWorkForceDataReadingOrderActionKind.Finalize,
                Finalize = new WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1
                {
                    IsLastDataBlock = isLastDataBlock,
                    Outcomes = MdmWebApiMappingHelper.MapDbWorkForceDataReadingActivityToWfmWorkForceDataReadingOrderOutcomeV1(activities)
                }
            };

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformPatchAsync<WfmMassiveWorkForceDataReadingOrderActionRequestV1>(url, patchRequest, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public async Task<TrnHttpClientOutcome<WfmMassiveWorkForceDataReadingOrderActionRequestV1>> UpdateMassiveWorkforceDatareadingOrderStatusAsync(
                                               string operatorId,
                                               DbMassiveWorkForceDataReadingOrder dataReadingOrder,
                                               List<DbWorkForceDataReadingActivity> activities,
                                               MdmMassiveWorkForceDataReadingOrderActionKind action,
                                               MdmMassiveWorkForceDataReadingOrderRequestedStatus status,
                                               CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/massiveworkforcedatareadingorders/{operatorId}/";

            WfmMassiveWorkForceDataReadingOrderActionRequestV1 patchRequest;

            if (action == MdmMassiveWorkForceDataReadingOrderActionKind.UpdateDownloadedOrders)
            {
                patchRequest = MdmWebApiMappingHelper.MapMassiveWorkForceDataReadingOrderToUpdateStatusRequests(dataReadingOrder, activities, action, UnitOfWork.Context);
            }
            else if (action == MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus)
            {
                patchRequest = MdmWebApiMappingHelper.MapMassiveWorkForceDataReadingOrderToUpdateStatusRequests(dataReadingOrder, action, status, UnitOfWork.Context);
            }

            else
            {
                throw new ArgumentOutOfRangeException($"{nameof(MdmMassiveWorkForceDataReadingOrderActionKind)} {action}");
            }

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformPatchAsync<WfmMassiveWorkForceDataReadingOrderActionRequestV1>(url, patchRequest, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public async Task<TrnHttpClientOutcome<List<WfmWorkForceDataReadingOrderV1>>> SearchWfmWorkForceDataReadingOrdersAsync(string operatorId, string id, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/massiveworkforcedatareadingorders/{operatorId}/{id}/availableorders";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                UnitOfWork.Logger.WriteInfo($"WebApi call: {Settings.BaseAddress()}/{url}");
                return client.PerformGetAsync<List<WfmWorkForceDataReadingOrderV1>>(url, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<WorkForceOrderV1>>> SearchWorkForceOrdersAsync(string operatorId, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/workforceorders/{operatorId}";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformGetAsync<List<WorkForceOrderV1>>(url, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        //TMBL WRKF Notify Status
        public virtual Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>> UpdateWorkForceOrderStatusAsync
        (
            string operatorId, List<DbWorkForceActivity> activities, MdmWorkForceOrderRequestedStatus status, CancellationToken cancellationToken
        )
        {
            return UpdateWorkForceOrderStatusCoreAsync(operatorId, activities, MdmWorkForceOrderActionKind.UpdateStatus, status, cancellationToken);
        }

        public virtual Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>> FinalizeWorkForceOrderAsync
        (
            string operatorId,
            List<DbWorkForceActivity> activities,
            CancellationToken cancellationToken
        )
        {
            return UpdateWorkForceOrderStatusCoreAsync(operatorId, activities, MdmWorkForceOrderActionKind.Finalize, null, cancellationToken);
        }

        protected virtual async Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>> UpdateWorkForceOrderStatusCoreAsync(
                                                    string operatorId,
                                                List<DbWorkForceActivity> activities,
                                                MdmWorkForceOrderActionKind action,
                                                MdmWorkForceOrderRequestedStatus? status,
                                                    CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/workforceorders/{operatorId}/dataset/";

            List<WorkForceOrderActionRequestV1> requests;

            if (action == MdmWorkForceOrderActionKind.UpdateStatus)
            {
                if (status is null)
                    throw new ArgumentOutOfRangeException($"{nameof(MdmWorkForceOrderActionKind)} {action} - {nameof(MdmWorkForceOrderRequestedStatus)} {nameof(MdmWorkForceOrderRequestedStatus)}");

                requests = MdmWebApiMappingHelper.MapActivitiesToUpdateStatusRequests(activities, status.Value, UnitOfWork.Context);
            }
            else if (action == MdmWorkForceOrderActionKind.Finalize)
            {
                requests = MdmWebApiMappingHelper.MapActivitiesToFinalizeRequests(activities, UnitOfWork.Context);
            }
            else
            {
                throw new ArgumentOutOfRangeException($"{nameof(MdmWorkForceOrderActionKind)} {action}");
            }

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformPatchAsync<List<WorkForceOrderActionRequestV1>, List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>(url, requests, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>> CreateAppWorkForceOrdersAsync
        (
            List<DbWorkForceActivity> activities, CancellationToken cancellationToken
        )
        {
            var url = $"{Settings.RoutePrefix}/workforceorders/dataset/";

            var requests = MdmWebApiMappingHelper.MapAppActivitiesToUploadRequests(activities, UnitOfWork.Context);

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformPostAsync<List<WfmWorkForceOrderRequestV1>, List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>(url, requests, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<HesPluginMainInfoV1>>> SearchHesPlugins(string companyId, CancellationToken cancellationToken)
        {
            var qsb = new TrnQueryStringBuilder();

            qsb.AddQuery("filters.Kind.Value", MdmHesPluginKind.Terranova.ToString());

            var url = $"{Settings.RoutePrefix}/hesplugins/{companyId}/{qsb}/";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformGetAsync<List<HesPluginMainInfoV1>>(url, ct);
            }, cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }


        public virtual async Task<TrnHttpClientOutcome<DeviceCommunicationTestV1>> CreateDeviceCommunicationTestRequestV1(
            MdmServiceKind service,
            DeviceCommunicationTestRequestV1 request,
            CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/devicecommunicationsessionstatistics/{service}/tests";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformPostAsync<DeviceCommunicationTestRequestV1, DeviceCommunicationTestV1>(url, request, ct);
            }, cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<DeviceCommunicationTestV1>> LoadMdmDeviceCommunicationTestAsync(MdmServiceKind service, string id, CancellationToken cancellationToken)
        {
            var url = $"{Settings.RoutePrefix}/devicecommunicationsessionstatistics/{service}/tests/{id}";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformGetAsync<DeviceCommunicationTestV1>(url, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<QuarterHourLoadProfileRawDataV1>>>> SendDeviceQuarterHourTracesAsync
        (
            IEnumerable<QuarterHourLoadProfileRawDataV1> items, CancellationToken cancellationToken
        )
        {
            var url = $"{Settings.RoutePrefix}/quarterhourloadprofiles/dataset/";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformPostAsync<IEnumerable<QuarterHourLoadProfileRawDataV1>, List<TrnDataItemOutcome<QuarterHourLoadProfileRawDataV1>>>(url, items, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<HourlyLoadProfileRawDataV1>>>> SendDeviceHourlyTracesAsync
        (
            IEnumerable<TammMobileHourlyLoadProfileRawDataV1> items, CancellationToken cancellationToken
        )
        {
            var url = $"{Settings.RoutePrefix}/hourlyloadprofiles/dataset/";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformPostAsync<IEnumerable<TammMobileHourlyLoadProfileRawDataV1>, List<TrnDataItemOutcome<HourlyLoadProfileRawDataV1>>>(url, items, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<ReadingRawDataV1>>>> SendDeviceReadingsAsync
        (
            IEnumerable<TammMobileReadingRawDataV1> items, CancellationToken cancellationToken
        )
        {
            var url = $"{Settings.RoutePrefix}/readings/dataset/";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformPostAsync<IEnumerable<TammMobileReadingRawDataV1>, List<TrnDataItemOutcome<ReadingRawDataV1>>>(url, items, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        public virtual async Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<DeviceEventRawDataV1>>>> SendDeviceEventsAsync
        (
            IEnumerable<TammMobileDeviceEventRawDataV1> items, CancellationToken cancellationToken
        )
        {
            var url = $"{Settings.RoutePrefix}/deviceevents/dataset/";

            using var client = BuildWebApiClient();

            var outcome = await PerformOperationWithSilentLoginAsync(ct =>
            {
                return client.PerformPostAsync<IEnumerable<TammMobileDeviceEventRawDataV1>, List<TrnDataItemOutcome<DeviceEventRawDataV1>>>(url, items, ct);
            },
            cancellationToken)
            .ConfigureAwait(false);

            LogWebApiCall(outcome);

            return outcome;
        }

        protected override TrnJsonHttpClient BuildWebApiClient(string baseAddress)
        {
            var client = new TrnJsonHttpClient(new Uri(baseAddress), Settings.HttpMessageHandler(), UnitOfWork.Logger);

            client.DefaultRequestHeaders.Add("mde", Settings.EipMode());
            client.DefaultRequestHeaders.Add("opeid", Settings.User().OperatorId);

            var token = Settings.User().Token;

            if (!token.IsNullOrWhiteSpace())
                client.DefaultRequestHeaders.Add("token", token);

            client.Timeout = Settings.Timeout();

            return client;
        }

        protected static TrnQueryStringBuilder GetQueryStringBuilder(DeviceSecurityKeysV1WfmFilters filters, TammMobileDeviceSecurityKeysRequestV1 deviceSecurityKeysRequest)
        {
            TrnQueryStringBuilder qsb = new TrnQueryStringBuilder();

            if (filters.DeviceSerialNumber?.Value is not null)
            {
                qsb.AddQueryIfNotNullOrEmpty("filters.DeviceSerialNumber.Value", filters.DeviceSerialNumber.Value);
                qsb.AddQueryIfNotNullOrEmpty("filters.DeviceSerialNumber.Mode", filters.DeviceSerialNumber.Mode.ToString());
            }

            if (filters.RemoteReadingId?.Value is not null)
            {
                qsb.AddQueryIfNotNullOrEmpty("filters.RemoteReadingId.Value", filters.RemoteReadingId.Value);
                qsb.AddQueryIfNotNullOrEmpty("filters.RemoteReadingId.Mode", filters.RemoteReadingId.Mode.ToString());
            }

            if (filters.SupplyPointCode?.Value is not null)
            {
                qsb.AddQueryIfNotNullOrEmpty("filters.SupplyPointCode.Value", filters.SupplyPointCode.Value);
                qsb.AddQueryIfNotNullOrEmpty("filters.SupplyPointCode.Mode", filters.SupplyPointCode.Mode.ToString());
            }

            if (filters.ForceDefaultKeys?.Value is not null)
            {
                qsb.AddQueryIfNotNullOrEmpty("filters.ForceDefaultKeys.Value", filters.ForceDefaultKeys?.Value.ToString());
                qsb.AddQueryIfNotNullOrEmpty("filters.ForceDefaultKeys.Mode", filters.ForceDefaultKeys?.Mode.ToString());
            }

            if (filters.Kind is not null)
            {
                var i = 0;
                foreach (MdmSecurityKeyKind securityKind in filters.Kind.Value)
                {
                    qsb.AddQueryIfNotNullOrEmpty($"filters.Kind.Value[{i}]", securityKind.ToString());
                    qsb.AddQueryIfNotNullOrEmpty($"filters.Kind.Mode[{i}]", filters.Kind.Mode.ToString());
                    i++;
                }
            }

            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.DeviceSerialNumber", deviceSecurityKeysRequest.DeviceSerialNumber);
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.SupplyPointCode", deviceSecurityKeysRequest.SupplyPointCode);
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.DeviceModelCode", deviceSecurityKeysRequest.DeviceModelCode);
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.DeviceKind", deviceSecurityKeysRequest.DeviceKind?.ToString());
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.Source", deviceSecurityKeysRequest.Source?.ToString());
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.SourceId", deviceSecurityKeysRequest.SourceId);
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.SourceExternalId", deviceSecurityKeysRequest.SourceExternalId);
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.SourceCode", deviceSecurityKeysRequest.SourceCode);
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.SourceActivityCode", deviceSecurityKeysRequest.SourceActivityCode);
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.HandHeldId", deviceSecurityKeysRequest.HandHeldId);

            TrnQueryStringBuilder qsbHandHeldInfo = GetQueryStringBuilder(deviceSecurityKeysRequest.HandHeldInfo, "deviceSecurityKeysRequest");
            qsb.Add(qsbHandHeldInfo);

            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.ApplicationVersion", deviceSecurityKeysRequest.ApplicationVersion);
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.Platform", deviceSecurityKeysRequest.Platform?.ToString());
            qsb.AddQueryIfNotNullOrEmpty("deviceSecurityKeysRequest.DeviceId", deviceSecurityKeysRequest.DeviceId);

            return qsb;
        }

        protected static TrnQueryStringBuilder GetQueryStringBuilder(TammMobileLicenseRequestMainInfoV1 request)
        {
            var qsb = new TrnQueryStringBuilder();

            qsb.AddQueryIfNotNullOrEmpty(MdmProperty.WfmId, request.WfmId);
            qsb.AddQueryIfNotNullOrEmpty(MdmProperty.HandHeldId, request.HandHeldId);
            qsb.AddQueryIfNotNullOrEmpty(MdmProperty.ActivationKey, request.ActivationKey);
            qsb.AddQueryIfNotNullOrEmpty(MdmProperty.DeviceId, request.DeviceId);

            return qsb;
        }

        protected static TrnQueryStringBuilder GetQueryStringBuilder(TammMobileLicenseRequestV1 licenseRequest)
        {
            var qsb = GetQueryStringBuilder((TammMobileLicenseRequestMainInfoV1)licenseRequest);

            qsb.Add(GetQueryStringBuilder(licenseRequest.HandHeldInfo));

            qsb.AddQueryIfNotNullOrEmpty("ApplicationVersion", licenseRequest.ApplicationVersion);
            qsb.AddQueryIfNotNullOrEmpty("Operator", licenseRequest.Operator);
            qsb.AddQueryIfNotNullOrEmpty("Platform", licenseRequest.Platform.ToString());

            return qsb;
        }

        protected static TrnQueryStringBuilder GetQueryStringBuilder(HandHeldInfoV1 HandHeldInfo, string prefix = null)
        {
            var qsb = new TrnQueryStringBuilder();

            if (!prefix.IsNullOrWhiteSpace())
            {
                prefix = prefix + ".";
            }

            qsb.AddQueryIfNotNullOrEmpty($"{prefix}HandHeldInfo.Brand", HandHeldInfo.Brand);
            qsb.AddQueryIfNotNullOrEmpty($"{prefix}HandHeldInfo.Model", HandHeldInfo.Model);
            qsb.AddQueryIfNotNullOrEmpty($"{prefix}HandHeldInfo.OsVersion", HandHeldInfo.OsVersion);
            qsb.AddQueryIfNotNullOrEmpty($"{prefix}HandHeldInfo.SerialNumber", HandHeldInfo.SerialNumber);
            qsb.AddQueryIfNotNullOrEmpty($"{prefix}Imei", HandHeldInfo.Imei);
            qsb.AddQueryIfNotNullOrEmpty($"{prefix}Description", HandHeldInfo.Description);

            return qsb;
        }
    }
}