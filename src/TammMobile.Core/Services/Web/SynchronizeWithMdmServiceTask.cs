using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Configuration;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Web;

namespace TammMobile.Core.Services.Web
{
    //TMBL App Synchronize
    public class SynchronizeWithMdmServiceTask : TrnTask
    {
        private readonly IConfigurationUnitOfWork _uow;

        public SynchronizeWithMdmServiceTask(IConfigurationUnitOfWork uow)
            : base("General_Synchronization".GetClientResource(), uow.Logger)
        {
            _uow = uow;
        }

        private async Task<TrnTaskOutcome<bool>> PerformOperation<T>(string title, int progressPercentage,
                                                                        Func<CancellationToken, Task<TrnHttpClientOutcome<T>>> query,
                                                                        Func<T, CancellationToken, Task> save, ITrnActivity activity)
        {
            try
            {
                title = title.GetClientResource();

                ThrowIfCanceled();

                if (!CanPerform(title, progressPercentage))
                    throw new TaskCanceledException();

                TrnTaskOutcome<bool> taskOutcome;

                var queryOutcome = await query(CancellationToken).ConfigureAwait(false);
                if (queryOutcome.IsSuccess)
                {
                    await save(queryOutcome.Outcome.Data, CancellationToken).ConfigureAwait(false);
                    taskOutcome = new TrnTaskOutcome<bool>(true);
                }
                else
                {
                    if (queryOutcome.HasResponse)
                    {
                        switch (queryOutcome.Response.StatusCode)
                        {
                            case System.Net.HttpStatusCode.NotFound:
                                taskOutcome = new TrnTaskOutcome<bool>(new TrnHttpClientException("Resource was not found"));
                                break;
                            default:
                                taskOutcome = new TrnTaskOutcome<bool>(queryOutcome.ErrorOutcome.ToHttpClientException());
                                break;
                        }
                    }
                    else
                        taskOutcome = new TrnTaskOutcome<bool>(queryOutcome.ErrorOutcome.ToHttpClientException());
                }

                activity.Trace(TMLogDetail.Step, taskOutcome, title);

                return taskOutcome;
            }
            catch (OperationCanceledException ex)
            {
                return new TrnTaskOutcome<bool>(ex);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        protected override async Task<TrnTaskOutcome<bool>> DoWorkAsync()
        {
            TrnTaskOutcome<bool> result;

            using (var trace = _uow.Logger.Tracing(TMLogTag.SynchronizationWithServer))
            {
                try
                {
                    using (_uow.HoldConnection())
                    {
                        await _uow.TransactionalAsync(async inTransaction =>
                        {
                            if (!_uow.IsLicenseActivated)
                            {
                                result = await PerformOperation("General_SynchronizingLicense", 15,
                                                                ct => _uow.CreateAndActivateLicenseAsync(ct),
                                                                (data, ct) => Task.FromResult(data),
                                                                trace)
                                                .ConfigureAwait(false);
                                if (!result.IsSuccess)
                                    throw result.Exception;
                            }

                            var wfmId = _uow.Context.Application.Options.WfmId;

                            result = await PerformOperation("General_SynchronizingCompanies", 30,
                                                            ct => _uow.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct2) =>
                                                                        repowebApi.SearchMdmCompaniesAsync(wfmId, ct2), ct),
                                                            (data, ct) => _uow.DbService.SyncMdmCompaniesV1ItemsAsync(data, ct),
                                                            trace)
                                            .ConfigureAwait(false);
                            if (!result.IsSuccess)
                                throw result.Exception;

                            result = await PerformOperation("General_SynchronizingOperators", 45,
                                                            ct => _uow.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct2) =>
                                                                        repowebApi.SearchMdmOperatorsAsync(wfmId, ct2), ct),
                                                            (data, ct) => _uow.DbService.SyncMdmOperatorsV1ItemsAsync(data, null, ct),
                                                            trace)
                                            .ConfigureAwait(false);

                            if (!result.IsSuccess)
                                throw result.Exception;

                            result = await PerformOperation("General_SynchronizingConfiguration", 60,
                                                            ct => _uow.MdmWebApiService.PerformWebApiCallOrLogout((repowebApi, ct2) =>
                                                                        repowebApi.SearchMdmSwSettingsAsync(wfmId, ct2), ct),
                                                            (data, ct) => _uow.DbService.SyncMdmSwSettingsV1ItemsAsync(data, ct),
                                                            trace)
                                            .ConfigureAwait(false);

                            if (!result.IsSuccess)
                                throw result.Exception;

                            await _uow.DbService.SaveAppSettingAsync(DbAppSettingKind.LastSynchronization,
                                                                        DateTime.Now.PackDateTimeyyyyMMddHHmm(),
                                                                        true,
                                                                        CancellationToken)
                                                .ConfigureAwait(false);
                        })
                        .ConfigureAwait(false);
                    }

                    await _uow.LoadAndConsolidateAppSettingsAsync(CancellationToken).ConfigureAwait(false);

                    result = new TrnTaskOutcome<bool>(true);
                }
                catch (Exception ex)
                {
                    _uow.Logger.WriteError(ex);
                    result = new TrnTaskOutcome<bool>(ex);
                }
            }

            return result;
        }
    }
}