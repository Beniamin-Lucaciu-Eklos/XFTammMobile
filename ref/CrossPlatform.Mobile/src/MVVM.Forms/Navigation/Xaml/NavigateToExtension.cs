using System;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.MVVM.Navigation.Xaml
{
    [ContentProperty(nameof(Name))]
    public class NavigateToExtension : NavigationExtensionBase
    {
        public static readonly BindableProperty NameProperty =
            BindableProperty.Create(nameof(Name), typeof(string), typeof(NavigateToExtension), null);

        public string Name
        {
            get => (string)GetValue(NameProperty);
            set => SetValue(NameProperty, value);
        }

        protected override async Task HandleNavigation(INavigationParameters parameters, INavigationService navigationService)
        {
            var result = await navigationService.NavigateAsync(Name, parameters, animated: Animated, useModalNavigation: UseModalNavigation);
            if (result.Exception is not null)
            {
                Log(result.Exception, parameters);
            }
        }

        protected override void Log(Exception ex, INavigationParameters parameters)
        {
            Xamarin.Forms.Internals.Log.Warning("Warning", $"{GetType().Name} threw an exception while navigating to '{Name}'.");
            Xamarin.Forms.Internals.Log.Warning("Exception", ex.ToString());
        }
    }
}
