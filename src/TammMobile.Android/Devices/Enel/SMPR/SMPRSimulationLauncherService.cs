#if DEBUG
using Android.Content;
using Android.OS;
using System;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Collections;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Xamarin.Forms.PlatformConfiguration;

namespace TammMobile.Droid.Devices.Enel.SMPR
{
        //TMBL SM-PR SIMULATE Launcher Service

    public class SMPRSimulationLauncherService : SMPRLauncherService
    {
        protected readonly ISMPRSimulationResponseProvider _responseProvider;

        public SMPRSimulationLauncherService(ITrnBundleFactory bundleFactory, ISMPRSimulationResponseProvider responseProvider)
            : base(bundleFactory)
        {
            _responseProvider = responseProvider;
        }

        //TMBL SM-PR SIMULATE Invoke SmartModule
        protected override async Task<ISMPRResponse> OnInvokeSmartModuleAsync(ISMPRRequest request)
        {
            try
            {
                if (!(request.BuildSMPRBundle() is TrnAndroidBundle bundleRequest))
                    throw new ArgumentException(nameof(TrnAndroidBundle));

                TrnLogger.Instance.WriteEntry(TMLogTags.ThirdPartySMPR, TMLogDetail.Request, null, null, bundleRequest);

                var bundleResponse = await _responseProvider.GetResponseAsync(request).ConfigureAwait(false);

                TrnLogger.Instance.WriteEntry(TMLogTags.ThirdPartySMPR, TMLogDetail.Response, null, null, bundleResponse);

                var response = new SMPRResponse(bundleRequest, bundleResponse);
                return response;
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }
    }
}
#endif