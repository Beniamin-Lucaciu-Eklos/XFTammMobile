#if DEBUG_TEST_FEATURES
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Security;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwFeatures;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.Auth;

namespace TammMobile.Core.Data.Repositories.MdmWebApi;

public class MdmWebApiRepositoryFake : MdmWebApiRepository
{
    public override async Task<TrnHttpClientOutcome<LoggedUserV1>> LoginAsync(string userName, string password,
                                                                                TrnAuthenticationKind authenticationKind,
                                                                                CancellationToken cancellationToken)
    {
        try
        {
            TrnHttpClientOutcome<LoggedUserV1> outcome;

            if (UnitOfWork.Context.Application.DebugOptions.IsOnlineLogin)
            {
                outcome = await base.LoginAsync(userName, password, authenticationKind, cancellationToken)
                                                .ConfigureAwait(false);
            }
            else
            {
                outcome = new TrnHttpClientOutcome<LoggedUserV1>(null, null, new TrnDataOutcome<LoggedUserV1>());
            }

            return outcome;
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }

    public override async Task<TrnHttpClientOutcome<TammMobileProfileV1>> LoadMdmProfileAsync(string id, CancellationToken cancellationToken)
    {
        try
        {
            var outcome = await base.LoadMdmProfileAsync(id, cancellationToken).ConfigureAwait(false);

            if (UnitOfWork.Context.Application.DebugOptions.HasUserAllSwFeaturesProfile)
            {
                TMSwFeatureCodes.AllSwFeatureCodes.Each(code =>
                {
                    if (!outcome.Outcome.Data.SwFeatures.Any(x => x.Code == code))
                    {
                        outcome.Outcome.Data.SwFeatures.Add(new SwFeatureBaseInfoV1 { Code = code });
                    }
                });
            }

            return outcome;
        }
        catch (Exception ex)
        {
            UnitOfWork.Logger.WriteError(ex);
            throw;
        }
    }
}
#endif