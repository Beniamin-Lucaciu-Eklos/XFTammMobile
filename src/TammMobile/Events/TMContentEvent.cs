using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using TammMobile.App;
using Terranova.CrossPlatform.Mobile.MVVM.Events;

namespace TammMobile.Events
{
    public class TMContentEvent : PubSubEvent<TMContentEventPayload>
    {
        public const string DataArchiveTargetContent = nameof(DataArchiveTargetContent);
        public const string DataArchiveGroupedByModelAndSerialNumberTargetContent = nameof(DataArchiveGroupedByModelAndSerialNumberTargetContent);

        public static Task<SubscriptionToken> ResolveAndSubscribeAsync(Action<TMContentEventPayload> action, int delayMsecs = 0)
        {
            var tcs = new TaskCompletionSource<SubscriptionToken>();

            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(delayMsecs);
                var token = TMApplication.Current.Services
                .GetRequiredService<IEventAggregator>()
                .GetEvent<TMContentEvent>()
                .Subscribe(action);

                tcs.TrySetResult(token);
            });

            return tcs.Task;
        }

        public static void ResolveAndUnsubscribe(SubscriptionToken subscriptionToken, int delayMsecs = 0)
        {
            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(delayMsecs);

                TMApplication.Current.Services
                .GetRequiredService<IEventAggregator>()
                .GetEvent<TMContentEvent>()
                .Unsubscribe(subscriptionToken);
            });
        }

        public static void ResolveAndPublish(TMContentEventPayload message, int delayMsecs = 0)
        {
            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(delayMsecs);

                TMApplication.Current.Services
                .GetRequiredService<IEventAggregator>()
                .GetEvent<TMContentEvent>()
                .Publish(message);
            });
        }
    }
}
