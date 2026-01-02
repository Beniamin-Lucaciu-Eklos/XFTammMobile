using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Web;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Web;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;

namespace TammMobile.Core.Activities
{
    public class MassiveWorkForceDataReadingManager
    {
        private ITMUnitOfWork UnitOfWork { get; }

        private readonly List<DbMassiveWorkForceDataReadingOrder> _massiveWorkOrders = new List<DbMassiveWorkForceDataReadingOrder>();

        public MassiveWorkForceDataReadingManager(ITMUnitOfWork uow)
        {
            UnitOfWork = uow;
        }

        public async Task LoadNotSynchronizedAsync(CancellationToken cancellationToken)
        {
            using (UnitOfWork.HoldConnection())
            {
                var notSentActivities = await UnitOfWork.DbService.SearchMassiveWorkForceDataReadingOrdersAsync(UnitOfWork.Context.User.OperatorId, notSynchronizedOnly: true, cancellationToken)
                                            .ConfigureAwait(false);
                _massiveWorkOrders.Clear();
                _massiveWorkOrders.AddRange(notSentActivities);
            }
        }

        public async Task<IEnumerable<DbWorkForceDataReadingActivity>> LoadOrderActivitiesAsync(string massiveId, CancellationToken cancellationToken)
        {
            using (UnitOfWork.HoldConnection())
            {
                var outcome = await UnitOfWork.DbService.LoadWorkForceDataReadingsAsync(massiveId, true, cancellationToken).ConfigureAwait(false);
                return outcome;
            }
        }

        public List<DbMassiveWorkForceDataReadingOrder> Search(string term)
        {
            if (!string.IsNullOrWhiteSpace(term))
            {
                var filteredWorkForceActivities = _massiveWorkOrders.Where(x =>
                                                    x.ExternalId?.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0
                                                    //|| x.WorkOrderDescription?.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0
                                                    || x.NotesForOperator?.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0
                                                    //|| x.SupplyPointCode?.IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0
                                                    || x.DueDate.FormatAsUIDate(string.Empty).IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0
                                                    ).ToList();

                return filteredWorkForceActivities;
            }
            else
                return _massiveWorkOrders;
        }

        public async Task<TrnDataItemsOutcome<DbMassiveWorkForceDataReadingOrder>> DownloadAsync(CancellationToken cancellationToken)
        {
            var results = new TrnDataItemsOutcome<DbMassiveWorkForceDataReadingOrder>();
            var dbWorkForceOrders = new List<DbMassiveWorkForceDataReadingOrder>();

            try
            {
                var webOutcome = await UnitOfWork.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                    repowebApi.SearchWfmMassiveWorkForceDataReadingOrdersAsync(UnitOfWork.Context.User.OperatorId, ct), cancellationToken).ConfigureAwait(false);

                if (webOutcome.IsSuccess)
                {
                    var notYetDownloadedItems = webOutcome.Outcome.Data;
                    if (notYetDownloadedItems.Count > 0)
                    {
                        UnitOfWork.Logger.TraceDownloadWfmMassiveWorkForceDataReadingOrders(TMLogDetail.Response, TrnLogEntryResult.Success, notYetDownloadedItems);

                        using (UnitOfWork.HoldConnection())
                        {
                            await UnitOfWork.TransactionalAsync(async inTransaction =>
                            {
                                dbWorkForceOrders.AddRange(await UnitOfWork.DbService.SaveMassiveWorkForceDataReadingOrdersAsync(notYetDownloadedItems, cancellationToken)
                                                            .ConfigureAwait(false));
                                foreach (var dbWorkForceOrder in dbWorkForceOrders)
                                {
                                    var dbWorkForceDataReadingActivities = new List<DbWorkForceDataReadingActivity>();

                                    TrnHttpClientOutcome<List<WfmWorkForceDataReadingOrderV1>> orderDetails;
                                    do
                                    {
                                        orderDetails = await UnitOfWork.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                                        repowebApi.SearchWfmWorkForceDataReadingOrdersAsync(UnitOfWork.Context.User.OperatorId, dbWorkForceOrder.WorkOrder.Id, ct), cancellationToken);
                                        if (orderDetails.IsSuccess && orderDetails.Outcome.Data.Count > 0)
                                        {
                                            var orderItems = orderDetails.Outcome.Data;

                                            UnitOfWork.Logger.TraceWfmWorkForceDataReadingOrders(TMLogDetail.Response, TrnLogEntryResult.Success, orderItems);
                                            dbWorkForceDataReadingActivities.AddRange(await UnitOfWork.DbService.SaveWorkForceDataReadingActivitiesAsync(orderItems, cancellationToken));

                                            var updatedStatus = await UnitOfWork.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                                                repowebApi.UpdateMassiveWorkforceDatareadingOrderStatusAsync(UnitOfWork.Context.User.OperatorId, dbWorkForceOrder, dbWorkForceDataReadingActivities, MdmMassiveWorkForceDataReadingOrderActionKind.UpdateDownloadedOrders, MdmMassiveWorkForceDataReadingOrderRequestedStatus.Cancel, ct), cancellationToken);

                                            if (!updatedStatus.IsSuccess)
                                                throw new InvalidOperationException("Unable to aknowledge the download");
                                        }
                                    } while (orderDetails.IsSuccess && orderDetails.Outcome.Data.Count > 0);
                                    var updateOrderStatus = await UnitOfWork.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                                    repowebApi.UpdateMassiveWorkforceDatareadingOrderStatusAsync(UnitOfWork.Context.User.OperatorId, dbWorkForceOrder, null, MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus, MdmMassiveWorkForceDataReadingOrderRequestedStatus.DownloadedOnHandheld, ct), cancellationToken);
                                    if (!updateOrderStatus.IsSuccess)
                                        throw new InvalidOperationException("Unable to aknowledge the download");
                                    else
                                    {
                                        dbWorkForceOrder.Status = MassiveWorkForceDataReadingOrderStatus.New;
                                        var success = await UnitOfWork.DbService.UpdateMassiveWorkForceDataReadingOrderAsync(dbWorkForceOrder, cancellationToken).ConfigureAwait(false);
                                    }
                                }
                            });

                            results.AddRangeSuccessful(dbWorkForceOrders);
                        }
                    }
                }
                else
                {
                    throw new TrnDataOperationException(webOutcome.ErrorOutcome.Data.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                results.SetException(ex);
                //intentionally not rethrown
            }

            return results;
        }

        //TMBL WRKF Upload
        public async Task<TrnDataItemsOutcome<DbMassiveWorkForceDataReadingOrder>> UploadAsync(CancellationToken cancellationToken)
        {
            var results = new TrnDataItemsOutcome<DbMassiveWorkForceDataReadingOrder>();

            try
            {
                var selectedActivities = GetSelectedActivities();

                var acceptedMdmActivities = selectedActivities.Where(x => x.Status != MassiveWorkForceDataReadingOrderStatus.Cancelled).ToList();

                var cancelledMdmActivities = selectedActivities.Where(x => x.Status == MassiveWorkForceDataReadingOrderStatus.Cancelled).ToList();

                if (acceptedMdmActivities.Count > 0)
                {
                    foreach (var finishedCampaign in acceptedMdmActivities)
                    {
                        var activities = await LoadOrderActivitiesAsync(finishedCampaign.WorkOrder.Id, cancellationToken).ConfigureAwait(false);
                        var sendActivities = activities.Where(i => i.Status == WorkForceDataReadingActivityStatus.Completed
                                                                || i.Status == WorkForceDataReadingActivityStatus.CompletedWithErrors);

                        TrnHttpClientOutcome<WfmMassiveWorkForceDataReadingOrderActionRequestV1> outcome = new TrnHttpClientOutcome<WfmMassiveWorkForceDataReadingOrderActionRequestV1>(requestUrl: null,
                            response: null, errorOutcome: null);
                        var batches = sendActivities.Batch(20);
                        int batchIndex = 0;
                        int batchCount = batches.Count();
                        foreach (var batch in batches)
                        {
                            if (outcome.IsSuccess)
                            {
                                outcome = await UnitOfWork.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                            repowebApi.FinalizeMassiveWorkforceDatareadingOrderStatusAsync(UnitOfWork.Context.User.OperatorId, finishedCampaign,
                                            batch, batchIndex == batchCount - 1 ? true : false, ct), cancellationToken);
                            }
                        }

                        if (outcome.IsSuccess)
                        {
                            finishedCampaign.SentDate = DateTime.Now;

                            using (UnitOfWork.HoldConnection())
                            {
                                var isDone = await UnitOfWork.DbService.UpdateMassiveWorkForceDataReadingOrderAsync(finishedCampaign, cancellationToken).ConfigureAwait(false);
                            }

                            results.AddSuccessful(finishedCampaign);
                        }
                        else
                            results.AddFailed(finishedCampaign, new TrnDataOperationException(outcome.ErrorOutcome.Data.ErrorMessage));
                    }
                }

                if (cancelledMdmActivities.Count > 0)
                {
                    foreach (var cancelledCampaign in cancelledMdmActivities)
                    {
                        await UnitOfWork.TransactionalAsync(async inTransaction =>
                        {
                            var webOutcome = await UnitOfWork.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct) =>
                                            repowebApi.UpdateMassiveWorkforceDatareadingOrderStatusAsync(UnitOfWork.Context.User.OperatorId,
                                                                                                                    cancelledCampaign,
                                                                                                                    null,
                                                                                                                    MdmMassiveWorkForceDataReadingOrderActionKind.UpdateStatus,
                                                                                                                    MdmMassiveWorkForceDataReadingOrderRequestedStatus.Cancel,
                                                                                                                    ct),
                                                                                                                    cancellationToken);

                            if (webOutcome.IsSuccess)
                            {
                                cancelledCampaign.SentDate = DateTime.Now;

                                using (UnitOfWork.HoldConnection())
                                {
                                    var success = await UnitOfWork.DbService.UpdateMassiveWorkForceDataReadingOrderAsync(cancelledCampaign, cancellationToken).ConfigureAwait(false);
                                }

                                results.AddSuccessful(cancelledCampaign);
                            }
                            else
                                results.AddFailed(cancelledCampaign, new TrnDataOperationException(webOutcome.ErrorOutcome.Data.ErrorMessage));
                        }).ConfigureAwait(false);
                    }
                }

                await LoadNotSynchronizedAsync(cancellationToken).ConfigureAwait(false);


            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                results.SetException(ex);
                //intentionally not rethrown
            }
            return results;
        }

        public List<DbMassiveWorkForceDataReadingOrder> GetSelectedActivities() => _massiveWorkOrders.Where(x => x.IsSelected).ToList();

        public IEnumerable<DbMassiveWorkForceDataReadingOrder> Activities => _massiveWorkOrders;
    }
}