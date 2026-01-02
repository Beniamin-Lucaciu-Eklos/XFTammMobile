using Android.Content;
using System;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Collections;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Droid.Devices.Enel.SMPR
{
    public class SMPRAndroidLauncherService : SMPRLauncherService
    {
        public SMPRAndroidLauncherService(ITrnBundleFactory bundleFactory)
            : base(bundleFactory)
        {
        }

        //TMBL SM-PR Invoke SmartModule Android
        protected override async Task<ISMPRResponse> OnInvokeSmartModuleAsync(ISMPRRequest request, ITrnLogger logger)
        {
            try
            {
                if (!(request.BuildSMPRBundle() is TrnAndroidBundle bundleRequest))
                    throw new ArgumentException(nameof(TrnAndroidBundle));

                logger.WriteEntry(TMLogTag.ThirdParty, TMLogDetail.Request, null, null, bundleRequest);

                string packageName;
                string intentAction;

                if (!request.MeterProgrammerId.IsNullOrWhiteSpace())
                {
                    packageName = request.MeterProgrammerId;
                    intentAction = $"{packageName}.COMMAND";
                }
                else
                {
                    packageName = DefaultEnelSmartModulePackageName;
                    intentAction = DefaultEnelSmartModuleIntentAction;
                }

                Intent intent = Android.App.Application.Context.PackageManager.GetLaunchIntentForPackage(packageName);
                if (intent is not null)
                {
                    intent.SetAction(intentAction);
                    intent.SetFlags(ActivityFlags.NewTask);
                    intent = intent.ReplaceExtras(bundleRequest);

                    CompletionSource = new TaskCompletionSource<ITrnBundle>();
                    Android.App.Application.Context.StartActivity(intent);

                    var bundleResponse = await CompletionSource.Task.ConfigureAwait(false);

                    logger.WriteEntry(TMLogTag.ThirdParty, TMLogDetail.Response, null, null, bundleResponse);

                    var response = new SMPRResponse(bundleRequest, bundleResponse);
                    return response;
                }

                throw new InvalidOperationException($"SM-PR seems not installed with Package Name:{packageName}");
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }
    }
}