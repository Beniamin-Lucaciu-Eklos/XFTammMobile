using Android.App;
using Android.Content;
using Microsoft.Extensions.DependencyInjection;
using System;
using TammMobile.Comm.Enel.SMPR;
using Terranova.CrossPlatform.Mobile.MVVM.Forms.App;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc;

namespace TammMobile.Droid.Devices.Enel.SMPR
{
    [BroadcastReceiver(Enabled = true, Exported = true)]
    [IntentFilter(new[] { IntentFilterAction })]
    public class SMPRReceiverService : BroadcastReceiver, ISMPRReceiverService
    {
        public const string IntentFilterAction = "eu.terranovasoftware.tammmobile.enel.smpr.receiver";

        public SMPRReceiverService()
        {
        }

        //TMBL SM-PR Receiver Android
        public override void OnReceive(Context context, Intent intent)
        {
            try
            {
                var response = new TrnAndroidBundle(intent?.Extras);

                var svcLauncher = TammMobile.App.TMApplication.Current.Services.GetRequiredService<ISMPRLauncherService>();

                svcLauncher?.CompletionSource?.TrySetResult(response);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }
    }
}