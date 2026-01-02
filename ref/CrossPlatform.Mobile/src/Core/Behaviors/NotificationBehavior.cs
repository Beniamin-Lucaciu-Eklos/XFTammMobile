using Terranova.CrossPlatform.Mobile.MVVM.Behaviors;
using System;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Behaviors
{
    public interface INotificationRequest<TEventArgs> where TEventArgs : EventArgs
    {
        event EventHandler<TEventArgs> Requested;
    }

    public class NotificationRequest : INotificationRequest<EventArgs>
    {
        public event EventHandler<EventArgs> Requested;

        public void Invoke()
        {
            Invoke(EventArgs.Empty);
        }

        public void Invoke(EventArgs eventArgs)
        {
            Requested?.Invoke(this, eventArgs);
        }
    }

    public class NotificationBehavior : BehaviorBase<VisualElement>
    {
        public event EventHandler<EventArgs> Received;

        public static readonly BindableProperty NotificationRequestProperty =
               BindableProperty.Create(nameof(NotificationRequest),
                                        typeof(INotificationRequest<EventArgs>),
                                        typeof(NotificationBehavior),
                                        propertyChanged: OnInteractionRequestChanged);

        public INotificationRequest<EventArgs> NotificationRequest
        {
            get => (INotificationRequest<EventArgs>)GetValue(NotificationRequestProperty);
            set => SetValue(NotificationRequestProperty, value);
        }

        private static void OnInteractionRequestChanged(BindableObject bindable, object oldValue, object newValue)
        {
            var behavior = (NotificationBehavior)bindable;

            var oldRequest = (INotificationRequest<EventArgs>)oldValue;
            if (oldRequest is not null)
            {
                oldRequest.Requested -= behavior.OnReceived;
            }

            var newRequest = (INotificationRequest<EventArgs>)newValue;
            if (newRequest is not null)
            {
                newRequest.Requested += behavior.OnReceived;
            }
        }

        protected void OnReceived(object sender, EventArgs eventArgs)
        {
            Received?.Invoke(sender, eventArgs);
        }
    }
}