using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.Data.Repositories.MdmWebApi;
using TammMobile.Core.Services;
using TammMobile.Core.Services.Web;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Web;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.Services;

public class MdmWebApiService : TMService, IMdmWebApiService
{
    private readonly Lazy<IMdmWebApiRepository> _repoMdmWebApi;
    private readonly ITrnNavigationService _navigationService;

    public MdmWebApiService(IMdmWebApiRepositoryFactory repoMdmWebApi, ITrnNavigationService navigationService)
    {
        var appOptions = new Lazy<ITMAppOptionsService>(() => UnitOfWork.Context.Application.Options);

        _repoMdmWebApi = repoMdmWebApi.Use(() => appOptions.Value.WebServerAddress,
                                            () => appOptions.Value.EipMode,
                                            () => appOptions.Value.WebApiTimeout,
                                            () => UnitOfWork.Context.User,
                                            () => UnitOfWork
                                            );

        _navigationService = navigationService;
    }

    public Task<TrnHttpClientOutcome<T>> PerformWebApiCall<T>(Func<IMdmWebApiRepository, CancellationToken, Task<TrnHttpClientOutcome<T>>> webCall, CancellationToken cancellationToken)
    {
        return webCall(_repoMdmWebApi.Value, cancellationToken);
    }

    public async Task<TrnHttpClientOutcome<T>> PerformWebApiCallOrLogout<T>(Func<IMdmWebApiRepository, CancellationToken, Task<TrnHttpClientOutcome<T>>> webCall, CancellationToken cancellationToken)
    {
        try
        {
            var outcome = await PerformWebApiCall(webCall, cancellationToken).ConfigureAwait(false);

            if (!outcome.IsSuccess
                && outcome.ErrorOutcome?.Data?.Exception is TrnException webCallException
                && webCallException.ErrorCode == TrnErrorCode.Unauthorized)
            {
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Task.Delay(0);
                    await _navigationService.NavigateToStartPageAsync();
                });
            }

            return outcome;
        }
        catch (Exception ex)
        {
            _ = ex;
            throw;
        }
    }
}
