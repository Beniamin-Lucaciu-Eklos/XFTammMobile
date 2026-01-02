using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TammMobile.Core.Activities
{
    public class WorkForceActivitiesManager
    {
        private ITMUnitOfWork UnitOfWork { get; }
        private readonly List<DbWorkForceActivity> _activities = new List<DbWorkForceActivity>();

        public WorkForceActivitiesManager(ITMUnitOfWork uow)
        {
            UnitOfWork = uow;
        }

        public async Task LoadNotSynchronizedAsync(CancellationToken cancellationToken)
        {
            using (UnitOfWork.HoldConnection())
            {
                var notSentActivities = await UnitOfWork.DbService.SearchWorkForceActivitiesAsync(UnitOfWork.Context.User.OperatorId, notSynchronizedOnly: true, cancellationToken)
                                            .ConfigureAwait(false);
                _activities.Clear();
                _activities.AddRange(notSentActivities);
            }
        }

        public List<DbWorkForceActivity> Search(string term)
        {
            if (!term.IsNullOrWhiteSpace())
            {
                var filteredWorkForceActivities = _activities.Where(x =>
                                                    x.ExternalId?.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0
                                                    || x.WorkOrderDescription?.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0
                                                    || x.NotesForOperator?.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0
                                                    || x.SupplyPointCode?.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0
                                                    || x.DueDate.FormatAsUIDate(string.Empty).IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0
                                                    ).ToList();

                return filteredWorkForceActivities;
            }
            else
                return _activities;
        }

        public async Task<TrnDataItemsOutcome<DbWorkForceActivity>> DownloadAsync(CancellationToken cancellationToken)
        {
            var results = new TrnDataItemsOutcome<DbWorkForceActivity>();
            var activities = new List<DbWorkForceActivity>();

            using (var trace = UnitOfWork.Logger.Tracing(TMLogTag.DownloadActivities))
            {
                try
                {
                    var webOutcome = await UnitOfWork.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                    repowebApi.SearchWorkForceOrdersAsync(UnitOfWork.Context.User.OperatorId, ct), cancellationToken).ConfigureAwait(false);

                    if (webOutcome.IsSuccess)
                    {
                        var notYetDownloadedItems = webOutcome.Outcome.Data;
                        if (notYetDownloadedItems.Count > 0)
                        {
                            trace.TraceDownloadActivities(TMLogDetail.Response, TrnLogEntryResult.Success, notYetDownloadedItems);

                            using (UnitOfWork.HoldConnection())
                            {
                                await UnitOfWork.TransactionalAsync(async inTransaction =>
                                {
                                    notYetDownloadedItems.Each(x => x.Status = MdmWorkForceOrderStatus.DownloadedOnHandheld.Wrap());

                                    activities.AddRange(await UnitOfWork.DbService.SaveWorkForceOrdersAsync(notYetDownloadedItems, WorkForceActivityOrigin.Mdm, cancellationToken)
                                                                .ConfigureAwait(false));

                                    var webNotifyOutcome = await UnitOfWork.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                                        repowebApi.UpdateWorkForceOrderStatusAsync
                                    (
                                        UnitOfWork.Context.User.OperatorId, activities, MdmWorkForceOrderRequestedStatus.DownloadedOnHandheld, ct), cancellationToken
                                    );

                                    if (!webNotifyOutcome.IsSuccess)
                                        throw new InvalidOperationException("Unable to aknowledge the download");
                                });
                            }

                            results.AddRangeSuccessful(activities);
                        }
                    }
                    else
                    {
                        throw new TrnDataOperationException(webOutcome.ErrorOutcome.Data.ErrorMessage);
                    }

                    if (results.SuccessfulItems.Count > 0)
                        trace.TraceDownloadActivities(TMLogDetail.Response, TrnLogEntryResult.Success, results.SuccessfulItems.Select(x => x.DataItem));

                    if (results.FailedItems.Count > 0)
                        trace.TraceDownloadActivities(TMLogDetail.Response, TrnLogEntryResult.Fail, results.FailedItems.Select(x => x.DataItem));
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    results.SetException(ex);
                    //intentionally not rethrown
                }
            }

            return results;
        }

        //TMBL WRKF Upload
        public async Task<TrnDataItemsOutcome<DbWorkForceActivity>> UploadAsync(CancellationToken cancellationToken)
        {
            var results = new TrnDataItemsOutcome<DbWorkForceActivity>();

            using (var trace = UnitOfWork.Logger.Tracing(TMLogTag.UploadActivities))
            {
                try
                {
                    var selectedActivities = GetSelectedActivities();

                    var mdmActivities = selectedActivities.Where(x => x.Origin == WorkForceActivityOrigin.Mdm).ToList();

                    var rejectedMdmActivities = mdmActivities.Where(x => x.Status == WorkForceActivityStatus.WithDrawal).ToList();

                    var acceptedMdmActivities = mdmActivities.Where(x => x.Status == WorkForceActivityStatus.Completed
                                                                                || x.Status == WorkForceActivityStatus.Failed).ToList();

                    var appActivities = selectedActivities.Where(x => x.Origin == WorkForceActivityOrigin.App).ToList();

                    if (rejectedMdmActivities.Count > 0 || acceptedMdmActivities.Count > 0 || appActivities.Count > 0)
                    {
                        if (rejectedMdmActivities.Count > 0)
                        {
                            await UnitOfWork.TransactionalAsync(async inTransaction =>
                            {
                                results.Append(await SafeUploadAsync
                                (
                                    rejectedMdmActivities,
                                    (items, repowebApi, ct) =>
                                            repowebApi.UpdateWorkForceOrderStatusAsync(UnitOfWork.Context.User.OperatorId,
                                                                                                                        rejectedMdmActivities,
                                                                                                                        MdmWorkForceOrderRequestedStatus.Cancel,
                                                                                                                        ct), cancellationToken)
                                );
                            }).ConfigureAwait(false);
                        }

                        if (acceptedMdmActivities.Count > 0)
                        {
                            await UnitOfWork.TransactionalAsync(async inTransaction =>
                            {
                                results.Append(await SafeUploadAsync
                            (
                                acceptedMdmActivities,
                                (items, repowebApi, ct) => repowebApi.FinalizeWorkForceOrderAsync(UnitOfWork.Context.User.OperatorId,
                                                                                                            acceptedMdmActivities,
                                                                                                            ct), cancellationToken)
                            );
                            }).ConfigureAwait(false);
                        }

                        if (appActivities.Count > 0)
                        {
                            await UnitOfWork.TransactionalAsync(async inTransaction =>
                            {
                                results.Append(await SafeUploadAsync
                            (
                                appActivities,
                                (items, repowebApi, ct) => repowebApi.CreateAppWorkForceOrdersAsync(appActivities, ct), cancellationToken)
                            );
                            }).ConfigureAwait(false);
                        }
                    }

                    if (results.SuccessfulItems.Count > 0)
                        trace.TraceUploadActivities(TMLogDetail.Response, TrnLogEntryResult.Success, results.SuccessfulItems.Select(x => x.DataItem));

                    if (results.FailedItems.Count > 0)
                        trace.TraceUploadActivities(TMLogDetail.Response, TrnLogEntryResult.Fail, results.FailedItems.Select(x => x.DataItem));

                    return results;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                    results.SetException(ex);
                    //intentionally not rethrown
                }
            }

            return results;
        }

        private async Task<TrnDataItemsOutcome<DbWorkForceActivity>> SafeUploadAsync
        (
            List<DbWorkForceActivity> activities,
            Func<List<DbWorkForceActivity>, IMdmWebApiRepository, CancellationToken, Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<WorkOrderMainInfoV1>>>>> webCall,
            CancellationToken cancellationToken
        )
        {
            var results = new TrnDataItemsOutcome<DbWorkForceActivity>();

            try
            {
                var webOutcome = await UnitOfWork.MdmWebApiService.PerformWebApiCallOrLogout((repoWebApi, ct) => webCall(activities, repoWebApi, ct), cancellationToken)
                                        .ConfigureAwait(false);

                if (webOutcome.IsSuccess)
                {
                    results.Append(await AcknowledgeUploadAsync(webOutcome.Outcome.Data, activities, cancellationToken).ConfigureAwait(false));
                }
                else
                {
                    results.AddRangeFailed(activities, new TrnDataOperationException(webOutcome.ErrorOutcome.Data.ErrorMessage));
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                results.AddRangeFailed(activities, ex);
                //intentionally not rethrown
            }

            return results;
        }

        private async Task<TrnDataItemsOutcome<DbWorkForceActivity>> AcknowledgeUploadAsync(List<TrnDataItemOutcome<WorkOrderMainInfoV1>> outcome,
                                                                                            List<DbWorkForceActivity> activities, CancellationToken cancellationToken)
        {
            var activitiesOutcome = new TrnDataItemsOutcome<DbWorkForceActivity>();

            await activities.EachAsync(async item =>
            {
                try
                {
                    var internalId = item.Origin == WorkForceActivityOrigin.App ? item.ExternalId : item.Id;

                    var itemOutcome = outcome.FirstOrDefault(x => x.Id == internalId);

                    if (itemOutcome is not null)
                    {
                        if (itemOutcome.Status == TrnDataOutcomeStatus.Success)
                        {
                            item.SentDate = DateTime.Now;

                            using (UnitOfWork.HoldConnection())
                            {
                                await UnitOfWork.DbService.UpdateWorkForceActivityAsync(item, cancellationToken).ConfigureAwait(false);
                            }

                            activitiesOutcome.AddSuccessful(item);
                        }
                        else
                        {
                            activitiesOutcome.AddFailed(item, new TrnCriticalException(itemOutcome.Error.ErrorMessage));
                        }
                    }
                    else
                    {
                        string errorMessage = $"Activity {item.Id} was not found in {nameof(AcknowledgeUploadAsync)} {itemOutcome?.Error?.ErrorMessage}";
                        activitiesOutcome.AddFailed(item, new TrnCriticalException(errorMessage));
                    }
                }
                catch (Exception ex)
                {
                    activitiesOutcome.AddFailed(item, ex);
                }
            })
            .ConfigureAwait(false);

            return activitiesOutcome;
        }

        public List<DbWorkForceActivity> GetSelectedActivities() => _activities.Where(x => x.IsSelected).ToList();

        public IEnumerable<DbWorkForceActivity> Activities => _activities;
    }
}