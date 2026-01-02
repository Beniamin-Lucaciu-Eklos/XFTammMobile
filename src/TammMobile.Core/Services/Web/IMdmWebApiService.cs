using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Web;

namespace TammMobile.Core.Services.Web;

public interface IMdmWebApiService : ITMService
{

    Task<TrnHttpClientOutcome<T>> PerformWebApiCall<T>(Func<IMdmWebApiRepository, CancellationToken,
                                                        Task<TrnHttpClientOutcome<T>>> webCall,
                                                        CancellationToken cancellationToken);

    Task<TrnHttpClientOutcome<T>> PerformWebApiCallOrLogout<T>(Func<IMdmWebApiRepository, CancellationToken, Task<TrnHttpClientOutcome<T>>> webCall,
                                                                CancellationToken cancellationToken);
}
