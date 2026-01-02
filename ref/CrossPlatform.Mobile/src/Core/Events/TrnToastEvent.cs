using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Mobile.MVVM.Events;
using Terranova.CrossPlatform.Mobile.MVVM.Forms.App;

namespace Terranova.CrossPlatform.Mobile.Core.Events
{
    public class TrnToastEvent : PubSubEvent<string>
    {
        public static Task<SubscriptionToken> ResolveAndSubscribeAsync(Action<string> action, int delayMsecs = 0)
        {
            var tcs = new TaskCompletionSource<SubscriptionToken>();

            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(delayMsecs);
                var token = MvvmApplication.Current.Services
                .GetRequiredService<IEventAggregator>()
                .GetEvent<TrnToastEvent>()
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
                MvvmApplication.Current.Services
                .GetRequiredService<IEventAggregator>()
                .GetEvent<TrnToastEvent>()
                .Unsubscribe(subscriptionToken);
            });
        }

        public static void ResolveAndPublish(string message, int delayMsecs = 0)
        {
            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(delayMsecs);
                MvvmApplication.Current.Services
                .GetRequiredService<IEventAggregator>()
                .GetEvent<TrnToastEvent>()
                .Publish(message);
            });
        }
    }
}
