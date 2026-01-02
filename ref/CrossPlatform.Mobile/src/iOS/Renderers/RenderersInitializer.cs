using Foundation;
using UIKit;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.iOS.Renderers
{
    public static class RenderersInitializer
    {
        public static void Initialize()
        {
            DependencyService.Register<CustomEntryRenderer>();
            DependencyService.Register<CustomEditorRenderer>();
            DependencyService.Register<CustomPickerRenderer>();
            DependencyService.Register<TrnContentPageRenderer>();
            DependencyService.Register<CustomDatePickerRenderer>();
            DependencyService.Register<NullableTimePickerRenderer>();
        }

        static void ShowNotification(string text)
        {
            if (!Xamarin.Essentials.MainThread.IsMainThread)
            {
                Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(() => ShowNotification(text));
                return;
            }
         
            // create the notification
            var notification = new UILocalNotification();

            // set the fire date (the date time in which it will fire)
            notification.FireDate = NSDate.Now;

            // configure the alert
            // notification.AlertTitle = options.Title;
            notification.AlertBody = text;

            // set the sound to be the default sound
            notification.SoundName = UILocalNotification.DefaultSoundName;
            // schedule it
            UIApplication.SharedApplication.ScheduleLocalNotification(notification);
        }
    }
}