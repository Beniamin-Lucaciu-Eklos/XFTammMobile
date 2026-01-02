using Terranova.CrossPlatform.Mobile.MVVM.Mvvm;
using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

namespace Terranova.CrossPlatform.Mobile.Core.ViewModels
{
    public class TrnProgressViewModel : BindableBase, IDialogAware
    {
        private readonly CancellationTokenSource _cancel;
        private bool _initialCanGoBack;

        public TrnProgressViewModel()
        {
            _cancel = new CancellationTokenSource();
            CancelCommand = new TrnTaskDelegateCommand(CancelAsync,
                                                        () => Task is not null && !Task.IsCancellationRequested && Task.CanCancel);
        }

        private Task CancelAsync()
        {
            try
            {
                if (Task is not null)
                    Task.CancelAsync();

                CancelCommand.RaiseCanExecuteChanged();
                return System.Threading.Tasks.Task.FromResult(true);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteTrace(ex, b => b.AddTag(TrnMobileLogTag.Navigation));
                return System.Threading.Tasks.Task.FromException(ex);
            }
        }

        private void Task_ProgressChanged(object sender, TrnTaskProgressEventArgs e)
        {
            this.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    IsIndeterminate = e.IsIndeterminate;

                    Description = e.ProgressDescription;

                    Progress = !IsIndeterminate ? e.ProgressPercentage / 100 : 0;
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteTrace(ex);
                    //intentionally not rethrown
                }
            });
        }

        public bool CanCloseDialog()
        {
            return CanClose;
        }

        public void OnDialogClosed()
        {
            try
            {
                UnitOfWork.Context.CanGoBack = _initialCanGoBack;

                if (Task is not null)
                    Task.ProgressChanged -= Task_ProgressChanged;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteTrace(ex);
            }
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {

            try
            {
                UnitOfWork = parameters.GetValue<ITrnMobileUnitOfWork>(nameof(UnitOfWork));
                Task = parameters.GetValue<ITrnTask>(nameof(Task));
                CancellationToken = parameters.GetValue<CancellationToken>(nameof(CancellationToken));

                CancellationToken.Register(() =>
                {
                    Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        CanClose = true;
                        RequestClose.Invoke(new TrnDialogParameters { { nameof(TrnMessageBoxResult), TrnMessageBoxResult.OK } });
                    });
                });

                _initialCanGoBack = UnitOfWork.Context.CanGoBack;

                if (Task is not null)
                {
                    IsIndeterminate = Task.IsIndeterminate;
                    CanCancel = Task.CanCancel;
                    Progress = Task.Progress;
                    Title = Task.Title;
                    Description = Task.Description;
                    CancelCommand.RaiseCanExecuteChanged();
                    Task.ProgressChanged += Task_ProgressChanged;
                    UnitOfWork.Context.CanGoBack = Task.CanCancel;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteTrace(ex);
            }
        }

        public ITrnTask Task { get; private set; }

        public ITrnMobileUnitOfWork UnitOfWork { get; private set; }

        public CancellationToken CancellationToken { get; private set; }

        protected bool CanClose { get; set; } = false;

        private string _title;
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        private string _description;
        public string Description
        {
            get { return _description; }
            set { SetProperty(ref _description, value); }
        }

        private bool _isIndeterminate;
        public bool IsIndeterminate
        {
            get => _isIndeterminate;
            set { SetProperty(ref _isIndeterminate, value); }
        }

        private bool _canCancel = true;
        public bool CanCancel
        {
            get => _canCancel;
            set { SetProperty(ref _canCancel, value); }
        }

        public event Action<IDialogParameters> RequestClose;

        private double _progress;
        public double Progress
        {
            get => _progress;
            set { SetProperty(ref _progress, value); }
        }

        public TrnTaskDelegateCommand CancelCommand { get; }
    }
}