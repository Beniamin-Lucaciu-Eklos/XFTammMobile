using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using System;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

namespace Terranova.CrossPlatform.Mobile.Core.Navigation
{
    public interface ITrnNavigationService
    {
        Task<INavigationResult> NavigateAsync(string name);
        Task<INavigationResult> NavigateAsync(string name, INavigationParameters parameters);
        Task<INavigationResult> NavigateAsRootToAsync(string pageName, ITrnNavigationParameters parameters);

        Task<ITrnDialogOutcome> ShowDialogAsync(string name, ITrnNavigationParameters parameters);
        Task<ITrnDialogOutcome<T>> ShowDialogAsync<T>(string name, ITrnNavigationParameters parameters);

        Task<INavigationResult> GoBackAsync();
        Task<INavigationResult> GoBackAsync(INavigationParameters parameters);
        Task<INavigationResult> GoBackAsync(INavigationParameters parameters, bool? useModalNavigation, bool animated);
        Task<INavigationResult> GoBackToRootAsync(INavigationParameters parameters);

        string GetNavigationUriPath();

        INavigationService NavigationService { get; }
        IDialogService DialogService { get; }
    }

    public class TrnNavigationService : ITrnNavigationService
    {
        public TrnNavigationService(INavigationService navigationService, IDialogService dialogService)
        {
            NavigationService = navigationService;
            DialogService = dialogService;
        }

        public Task<INavigationResult> NavigateAsync(string name)
        {
            return NavigationService.NavigateAsync(name);
        }

        public Task<INavigationResult> NavigateAsync(string name, INavigationParameters parameters)
        {
            return NavigationService.NavigateAsync(name, parameters);
        }

        public Task<INavigationResult> NavigateAsRootToAsync(string pageName, ITrnNavigationParameters parameters)
        {
            return NavigationService.NavigateAsync($"/NavigationPage/{pageName}", parameters);
        }

        public async Task<ITrnDialogOutcome<T>> ShowDialogAsync<T>(string name, ITrnNavigationParameters parameters)
        {
            var result = await ShowDialogAsync(name, parameters);
            return new TrnDialogOutcome<T>(result);
        }

        public Task<ITrnDialogOutcome> ShowDialogAsync(string name, ITrnNavigationParameters parameters)
        {
            Func<Task<ITrnDialogOutcome>> showDialog = () =>
            {
                var tcs = new TaskCompletionSource<ITrnDialogOutcome>();

                try
                {
                    DialogService.ShowDialog(name, parameters, result =>
                    {
                        var outcome = new TrnDialogOutcome(result);
                        tcs.SetResult(outcome);
                    });
                }
                catch (Exception ex)
                {
                    tcs.SetResult(new TrnDialogOutcome(ex));
                }

                return tcs.Task;
            };

            if (!Xamarin.Essentials.MainThread.IsMainThread)
            {
                return Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(showDialog);
            }
            else
            {
                return showDialog();
            }
        }

        public string GetNavigationUriPath()
        {
            return NavigationService.GetNavigationUriPath();
        }

        public Task<INavigationResult> GoBackAsync()
        {
            return NavigationService.GoBackAsync();
        }

        public Task<INavigationResult> GoBackAsync(INavigationParameters parameters)
        {
            return NavigationService.GoBackAsync(parameters);
        }

        public Task<INavigationResult> GoBackAsync(INavigationParameters parameters, bool? useModalNavigation, bool animated)
        {
            return NavigationService.GoBackAsync(parameters, useModalNavigation, animated);
        }

        public Task<INavigationResult> GoBackToRootAsync(INavigationParameters parameters)
        {
            return NavigationService.GoBackToRootAsync(parameters);
        }

        public INavigationService NavigationService { get; }

        public IDialogService DialogService { get; }
    }
}
