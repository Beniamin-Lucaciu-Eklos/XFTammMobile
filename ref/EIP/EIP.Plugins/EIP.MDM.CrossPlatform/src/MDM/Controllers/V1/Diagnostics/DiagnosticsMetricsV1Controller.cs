#if DEBUG_TEST_FEATURES || RELEASE_TEST_FEATURES
using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.WebApi.Data;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Diagnostics
{
    [SwaggerTag("DiagnosticsMetricsV1", AddToDocument = true, Description = "Metrics")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "diagnostics/metrics", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class DiagnosticsMetricsV1Controller : MdmAuthorizedController<IMdmUnitOfWork>
    {
        public DiagnosticsMetricsV1Controller()
            : this(null)
        {
        }

        public DiagnosticsMetricsV1Controller(IMdmUnitOfWork uow)
             : base(uow)
        {
        }

        public override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetMdmV1UnitOfWork(context);
        }

        /// <summary>
        /// Increment a metric by an amount
        /// </summary>
        /// <version>1</version>
        /// <param name="metricName">Metric name to increment</param>
        /// <param name="delta">Amount</param>
        /// <returns>Success or fail</returns>
        [Route("{metricName}/increment/{delta}/{idn}/{mode}")]
        [HttpPost]
        [SwaggerResponse(typeof(TrnDataOutcome<bool>))]
        public TrnWebApiResult IncrementMetric(string metricName, int delta, string idn, string mode)
        {
            try
            {
                return CreatedResultOrFail(() =>
                {
                    if (metricName.IsNullOrWhiteSpace())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, nameof(metricName));

                    if (delta <= 0)
                        throw new TrnWrongParameterException(UnitOfWork.Resources, nameof(delta).ToKvp());

                    CheckAuthorization();

                    string internalCompanyId = idn ?? "NAID";
                    string companyMode = mode ?? "NACM";

                    if (metricName == MdmLoadProfilesMetrics.EnelMeterLoadProfileAcquiredMessagesMetricName)
                    {
                        UnitOfWork.Metrics.LoadProfiles.EnelMeterAcquiredMessages.Add
                        (
                            StandardHesIntegrationConstants.PublishLoadProfileQueueName, delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmLoadProfilesMetrics.EnelMeterLoadProfileInsertedItemsMetricName)
                    {
                        UnitOfWork.Metrics.LoadProfiles.EnelMeterInsertedItems.Add
                        (
                            StandardHesIntegrationConstants.PublishLoadProfileQueueName, delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmLoadProfilesMetrics.McdmLoadProfileProcessedItemsMetricName)
                    {
                        UnitOfWork.Metrics.LoadProfiles.McdmProcessedItems.Add
                        (
                            delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmLoadProfilesMetrics.GMELoadProfileAcquiredMessagesMetricName)
                    {
                        UnitOfWork.Metrics.LoadProfiles.GMEAcquiredMessages.Add
                        (
                            delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmLoadProfilesMetrics.GMELoadProfileInsertedItemsMetricName)
                    {
                        UnitOfWork.Metrics.LoadProfiles.GMEInsertedItems.Add
                        (
                            delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmReadingsMetrics.EnelMeterReadingAcquiredMessagesMetricName)
                    {
                        UnitOfWork.Metrics.Readings.EnelMeterAcquiredMessages.Add
                        (
                            StandardHesIntegrationConstants.PublishReadingsQueueName, delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmReadingsMetrics.EnelMeterReadingInsertedItemsMetricName)
                    {
                        UnitOfWork.Metrics.Readings.EnelMeterInsertedItems.Add
                        (
                            StandardHesIntegrationConstants.PublishReadingsQueueName, delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmReadingsMetrics.GMEReadingAcquiredMessagesMetricName)
                    {
                        UnitOfWork.Metrics.Readings.GMEAcquiredMessages.Add
                        (
                            delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmReadingsMetrics.GMEReadingInsertedItemsMetricName)
                    {
                        UnitOfWork.Metrics.Readings.GMEInsertedItems.Add
                        (
                            delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmReadingsMetrics.McdmReadingProcessedItemsMetricName)
                    {
                        UnitOfWork.Metrics.Readings.McdmProcessedItems.Add
                        (
                            delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmWorkOrdersMetrics.EnelMeterCmoSentRequestMessagesMetricName)
                    {
                        UnitOfWork.Metrics.WorkOrders.EnelMeterCmoSentRequestMessages.Add
                        (
                            StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName, delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmWorkOrdersMetrics.EnelMeterCmoAcquiredResponseMessagesMetricName)
                    {
                        UnitOfWork.Metrics.WorkOrders.EnelMeterCmoAcquiredResponseMessages.Add
                        (
                            StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName, delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmWorkOrdersMetrics.EnelMeterCmoAcquiredPublishMessagesMetricName)
                    {
                        UnitOfWork.Metrics.WorkOrders.EnelMeterCmoAcquiredPublishMessages.Add
                        (
                            StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName, delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else if (metricName == MdmWorkOrdersMetrics.MdmwCmoSentItemsMetricName)
                    {
                        UnitOfWork.Metrics.WorkOrders.MdmwCmoSentItems.Add
                        (
                            delta, DateTimeOffset.Now, UnitOfWork.Context.Settings.HostId, internalCompanyId, companyMode
                        );
                    }
                    else
                    {
                        UnitOfWork.Logger.WriteInfo($"Metric {metricName} is not implemented");
                        throw new NotImplementedException();
                    }

                    UnitOfWork.Logger.WriteInfo($"Metric {metricName} incremented by {delta} for IDN {internalCompanyId} and mode {companyMode}", MetricsLogTags.Increment);
                    return new TrnDataOutcome<bool>(true, 1, 1, true, TrnDataOutcomeStatus.Success);
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, MetricsLogTags.Increment);
                return InternalErrorResult(ex);
            }
        }

        private void CheckAuthorization()
        {
            if (!UnitOfWork.Context.User.IsAdmin)
            {
                string message = "This feature is allowed to administrators only";
                throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, message);
            }
        }
    }
}
#endif