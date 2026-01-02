using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Core.Views.Controls;

namespace Terranova.CrossPlatform.Mobile.Core.Navigation
{
    public static class TrnDialogServiceExtensions
    {
        public static Task<TrnMessageBoxResult> ShowErrorAsync(this ITrnNavigationService navigationService, string title, Exception ex)
        {
            return ShowErrorAsync(navigationService, title, ex.Message);
        }

        public static Task<TrnMessageBoxResult> ShowErrorAsync(this ITrnNavigationService navigationService, string title, string message)
        {
            return ShowMessageAsync(navigationService, title, message, TrnMessagBoxKind.OK);
        }

        public static Task<TrnMessageBoxResult> ShowQuestionAsync(this ITrnNavigationService navigationService, string title, string message)
        {
            return ShowMessageAsync(navigationService, title, message, TrnMessagBoxKind.YesNo);//, "ic_question");
        }

        public static Task<TrnMessageBoxResult> ShowMessageAsync(this ITrnNavigationService navigationService, string title, string message)
        {
            return ShowMessageAsync(navigationService, title, message, TrnMessagBoxKind.OK);
        }

        public static async Task<TrnMessageBoxResult> ShowMessageAsync(this ITrnNavigationService navigationService, string title, string message, TrnMessagBoxKind kind, string button1text = null, string button2text = null, string button3text = null, string icon = null)
        {
            var parameters = new TrnDialogParameters
            {
                { nameof(TrnMessageBoxViewModel.Title), title },
                { nameof(TrnMessageBoxViewModel.Message), message },
                { nameof(TrnMessageBoxViewModel.ImageSource), icon },
                { nameof(TrnMessagBoxKind), kind }
            };

            if (!string.IsNullOrEmpty(button1text))
                parameters.Add(nameof(TrnMessageBoxViewModel.Button1Text), button1text);

            if (!string.IsNullOrEmpty(button2text))
                parameters.Add(nameof(TrnMessageBoxViewModel.Button2Text), button2text);

            if (!string.IsNullOrEmpty(button3text))
                parameters.Add(nameof(TrnMessageBoxViewModel.Button3Text), button3text);

            var navigationServiceOutcome = await navigationService.ShowDialogAsync<TrnMessageBoxResult>(nameof(TrnMessageBoxDialog), parameters);

            return navigationServiceOutcome.Outcome;
        }

        public static async Task<TrnTaskOutcome<TResult>> ShowProgressAsync<TResult>(this ITrnNavigationService navigationService,
                                                                                        ITrnTask<TResult> task,
                                                                                        ITrnMobileUnitOfWork uow,
                                                                                        TimeSpan? visibilityAfterInterval = null)
        {
            var progressTaskResult = task.RunOnThreadPoolAsync();

            if (visibilityAfterInterval.HasValue)
            {
                await Task.WhenAny(progressTaskResult, Task.Delay(visibilityAfterInterval.Value));

                if (progressTaskResult.IsCompleted)
                    return progressTaskResult.Result;
            }

            CancellationTokenSource source = new CancellationTokenSource();

            var p = new TrnDialogParameters
            {
                { nameof(TrnProgressViewModel.UnitOfWork), uow },
                { nameof(TrnProgressViewModel.Task), task },
                { nameof(TrnProgressViewModel.CancellationToken), source.Token },
            };

            var tcsProgress = new TaskCompletionSource<TrnTaskOutcome<TResult>>();

            try
            {
                navigationService.DialogService.ShowDialog(nameof(TrnProgressDialog), p, (result) =>
                {
                    if (result.Exception is not null)
                        tcsProgress.SetException(result.Exception);
                });
            }
            catch (Exception ex)
            {
                tcsProgress.SetException(ex);
            }

            await progressTaskResult.ContinueWith(antecedent =>
            {
                source.Cancel();
                tcsProgress.TrySetResult(antecedent.Result);
            });

            return await tcsProgress.Task;
        }
    }
}