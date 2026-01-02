#if DEBUG_TEST_FEATURES
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions.Collections;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Enel.SMPR
{
    public class SMPRSimulationLauncherService : SMPRLauncherService
    {
        protected readonly ISMPRSimulationResponseProvider _responseProvider;

        public SMPRSimulationLauncherService(ITrnBundleFactory bundleFactory, ISMPRSimulationResponseProvider responseProvider)
            : base(bundleFactory)
        {
            _responseProvider = responseProvider;
        }

        //TMBL SM-PR SIMULATE Invoke SmartModule
        protected override async Task<ISMPRResponse> OnInvokeSmartModuleAsync(ISMPRRequest request, ITrnLogger logger)
        {
            using (var trace = logger.Tracing(TMLogTag.ThirdParty))
            {
                var bundleRequest = request.BuildSMPRBundle();

                logger.WriteEntry(TMLogTag.ThirdParty, TMLogDetail.Request, null, null, bundleRequest);

                var bundleResponse = await _responseProvider.GetResponseAsync(request).ConfigureAwait(false);

                logger.WriteEntry(TMLogTag.ThirdParty, TMLogDetail.Response, null, null, bundleResponse);

                var response = new SMPRResponse(bundleRequest, bundleResponse);
                return response;
            }
        }
    }
}
#endif