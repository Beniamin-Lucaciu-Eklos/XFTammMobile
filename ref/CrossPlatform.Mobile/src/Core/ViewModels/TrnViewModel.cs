using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Abstractions.WeakEventManager;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.CrossPlatform.Mobile.MVVM.AppModel;
using Terranova.CrossPlatform.Mobile.MVVM.Mvvm;
using Terranova.CrossPlatform.Mobile.MVVM.Navigation;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

namespace Terranova.CrossPlatform.Mobile.Core.ViewModels
{
    public interface ITrnViewModel
    {
        bool CanLogout { get; set; }
        bool HasResults { get; }
        bool IsBusy { get; set; }
        TrnValidationResultCollection<TrnValidationResult> Results { get; }
        string Title { get; set; }

        event ViewModelDataChangedEventHandler DataChanged;

        bool CanNavigate(INavigationParameters parameters);
        void Destroy();
        IEnumerable GetResults(string propertyName);
        void Initialize(INavigationParameters parameters);
        IDisposable MaskChanges();
        IDisposable MaskNavigation();
        void OnAppearing();
        void OnDisappearing();
        void OnNavigatedFrom(INavigationParameters parameters);
        void OnNavigatedTo(INavigationParameters parameters);
        bool Validate();

        bool RequestGoBack();

        ITrnMobileUnitOfWork UnitOfWork { get; }

        TrnTaskDelegateCommand DialogCancelCommand { get; }

        bool DialogCanBeCanceled { get; set; }
    }

    public interface ITrnViewModel<TUnitOfWork> : ITrnViewModel
        where TUnitOfWork : ITrnMobileUnitOfWork
    {
        new TUnitOfWork UnitOfWork { get; }
    }

    public interface ITrnUpdateAware
    {
        event EventHandler RefreshView;
    }

    public abstract class TrnViewModel<TUnitOfWork> : BindableBase,
                                                        ITrnViewModel<TUnitOfWork>,
                                                        IInitialize, INavigationAware, IDialogAware,
                                                        IConfirmNavigation, IPageLifecycleAware, IDestructible, ITrnUpdateAware
        where TUnitOfWork : ITrnMobileUnitOfWork
    {
        private readonly TrnWeakEventManager _weakEventManager = new TrnWeakEventManager();

        public event ViewModelDataChangedEventHandler DataChanged;
        public event EventHandler TouchCountChanged;
        public event Action<IDialogParameters> RequestClose;

        private readonly Dictionary<string, List<TrnValidationResult>> _results = new Dictionary<string, List<TrnValidationResult>>();

        protected TrnViewModel(ITrnNavigationService navigationService)
        {
            Navigation = navigationService;
            Results = new TrnValidationResultCollection<TrnValidationResult>(_results);

            _dialogCancelCommand = new TrnTaskDelegateCommand(ExecuteCancelCommand, CanExecuteDialogCancelCommand);
        }

        public event EventHandler RefreshView
        {
            add => _weakEventManager.AddEventHandler(value);
            remove => _weakEventManager.RemoveEventHandler(value);
        }

        protected void RaiseViewShouldRefresh() => _weakEventManager.RaiseEvent(this, EventArgs.Empty, nameof(RefreshView));

        public void Initialize(INavigationParameters parameters)
        {
            OnInitialize(new TrnViewParameters(parameters));
        }

        protected virtual void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                CanLogout = true;

                AddRules();
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex);
                throw;
            }
        }

        public void OnNavigatedTo(INavigationParameters parameters)
        {
            if (MaskedNavigation)
                return;

            var trnParameters = new TrnViewParameters(parameters);

            if (UnitOfWork is not null)
                UnitOfWork.Name = trnParameters.PageName;

            OnNavigatedTo(trnParameters);
        }

        protected virtual void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
        }

        public void OnDialogOpened(IDialogParameters parameters)
        {
#if DEBUG_TEST_FEATURES
            //UnitOfWork?.Logger?.LogViewModelNavigation(Navigation, this.GetType().Name);
#endif
            if (MaskedNavigation)
                return;

            OnDialogOpened(new TrnDialogParameters(parameters));
        }

        public virtual void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            try
            {
                OnInitialize(parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex);
                throw;
            }
        }

        public void OnNavigatedFrom(INavigationParameters parameters)
        {
            try
            {
                OnNavigatedFrom(new TrnViewParameters(parameters));
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex);
                throw;
            }
        }

        protected virtual void OnNavigatedFrom(ITrnNavigationParameters parameters)
        {
        }

        public bool CanNavigate(INavigationParameters parameters)
        {
            try
            {
                return OnCanNavigate(new TrnViewParameters(parameters));
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex);
                throw;
            }
        }

        protected virtual bool OnCanNavigate(ITrnNavigationParameters parameters)
        {
            return true;
        }

        public virtual bool CanCloseDialog()
        {
            return true;
        }

        public virtual void OnDialogClosed()
        {
        }

        public virtual void OnAppearing()
        {
#if DEBUG_TEST_FEATURES
            UnitOfWork?.Logger?.LogViewModelNavigation(Navigation, this.GetType().Name);
#endif
        }

        public virtual void OnDisappearing()
        {
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            try
            {
                base.OnPropertyChanged(args);

                if (!MaskedChanges)
                {
                    if (args.PropertyName.IsNullOrEmpty())
                        ApplyRules();
                    else
                        ApplyRules(args.PropertyName);

                    base.OnPropertyChanged(new PropertyChangedEventArgs(nameof(HasResults)));
                }
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex, b => b.Add($"PropertyName: {args.PropertyName}"));
                throw;
            }
        }

        protected virtual void OnResultsChanged([CallerMemberName] string propertyName = null)
        {
            try
            {
                //TMBL !!!!!
                //Debug.Assert(
                //    string.IsNullOrEmpty(propertyName) ||
                //    (GetType().GetRuntimeProperty(propertyName) is not null),
                //    $"Check that the property {propertyName} exists for this instance.");

                Results.OnResultsChanged(propertyName);
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex);
                throw;
            }
        }

        protected virtual void OnDataChanged(ViewModelDataChangedEventArgs args)
        {
            DataChanged?.Invoke(this, args);
        }

        public IEnumerable GetResults(string propertyName)
        {
            try
            {
                Debug.Assert(
                    propertyName.IsNullOrEmpty() ||
                    (GetType().GetRuntimeProperty(propertyName) is not null),
                    $"Check that the property {propertyName} exists for this instance.");

                if (propertyName.IsNullOrEmpty())
                {
                    return _results.SelectMany(kvp => kvp.Value).ToList();
                }
                else if (_results.ContainsKey(propertyName))
                {
                    return _results[propertyName];
                }
                else
                    return new List<object>();
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex);
                throw;
            }
        }

        public virtual bool Validate()
        {
            try
            {
                ApplyRules();
                return IsValid();
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex);
                throw;
            }
        }

        protected bool Validate(string propertyName)
        {
            try
            {
                ApplyRules(propertyName);
                return IsValid();
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex);
                throw;
            }
        }

        protected virtual void AddRules()
        {
        }

        private void ApplyRules()
        {
            foreach (string propertyName in Rules.Select(r => r.PropertyName))
            {
                ApplyRules(propertyName);
            }
        }

        private void ApplyRules(string propertyName)
        {
            try
            {
                IEnumerable<TrnValidationResult> resultsByProperty = Rules.Apply(propertyName);
#if DEBUG_TEST_FEATURES
                var result = resultsByProperty.FirstOrDefault(x => x.Status != TrnValidationStatus.Ok);
                if (result is not null)
                {
                    UnitOfWork?.Logger?.LogValidation(propertyName, result);
                }
#endif

                if (resultsByProperty.Any())
                {
                    if (_results.ContainsKey(propertyName))
                        _results[propertyName].Clear();
                    else
                        _results[propertyName] = new List<TrnValidationResult>();

                    _results[propertyName].AddRange(resultsByProperty);

                    OnResultsChanged(propertyName);
                }
                else if (_results.ContainsKey(propertyName))
                {
                    _results.Remove(propertyName);
                    OnResultsChanged(propertyName);
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        protected bool IsValid()
        {
            try
            {
                foreach (KeyValuePair<string, List<TrnValidationResult>> kvp in Results)
                {
                    if (kvp.Value.Any(r => !r.UseAsWarning && (r.Status == TrnValidationStatus.Mandatory || r.Status == TrnValidationStatus.Error)))
                        return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                UnitOfWork?.Logger?.WriteTrace(ex);
                throw;
            }
        }

        protected TrnTaskDelegateCommand CreateCommandWithErrorValidation(Func<Task> action)
        {
            return CreateCommandWithErrorValidation(action, () => true);
        }

        protected TrnTaskDelegateCommand CreateCommandWithErrorValidation(Func<Task> action, Func<bool> canExecute)
        {
            return new TrnTaskDelegateCommand(async () =>
            {
                try
                {
                    Validate();

                    if (IsValid())
                    {
                        await action().ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork?.Logger?.WriteTrace(ex);
                    //intentionally not rethrown
                }
            }, canExecute);
        }

        protected void BeginInvokeOnMainThread(Action action, int delayMsecs = 0)
        {
            Xamarin.Essentials.MainThread.BeginInvokeOnMainThread(async () =>
            {
                await Task.Delay(delayMsecs);
                action();
            });
        }

        protected Task StartInvokeOnMainThreadAsync(Action action, int delayMsecs = 0)
        {
            return Task.Run(() =>
            {
                _ = Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Task.Delay(delayMsecs);
                    action();
                });
            });
        }

        protected Task<T> StartInvokeOnMainThreadAsync<T>(Func<T> func, int delayMsecs = 0)
        {
            return Task.Run(() =>
            _ = Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await Task.Delay(delayMsecs);
                return func();
            }));
        }

        protected Task StartInvokeOnMainThreadAsync(Func<Task> funcTask, int delayMsecs = 0)
        {
            return Task.Run(async () =>
            {
                await Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Task.Delay(delayMsecs);
                    return funcTask();
                });
            });
        }

        protected Task<T> StartInvokeOnMainThreadAsync<T>(Func<Task<T>> funcTask, int delayMsecs = 0)
        {
            return Task.Run(() =>
            _ = Xamarin.Essentials.MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await Task.Delay(delayMsecs);
                return funcTask();
            }).Unwrap());
        }

        public abstract TUnitOfWork UnitOfWork { get; }

        ITrnMobileUnitOfWork ITrnViewModel.UnitOfWork => UnitOfWork;

        protected ITrnNavigationService Navigation { get; }

        protected TrnBusy MaskedNavigation { get; } = new TrnBusy();

        public IDisposable MaskNavigation() => MaskedNavigation.Hold();

        protected TrnBusy MaskedChanges { get; } = new TrnBusy();

        public IDisposable MaskChanges() => MaskedChanges.Hold();

        private TrnTaskDelegateCommand _dialogCancelCommand;
        public TrnTaskDelegateCommand DialogCancelCommand
        {
            get => _dialogCancelCommand;
        }

        private bool CanExecuteDialogCancelCommand()
        {
            return DialogCanBeCanceled;
        }

        protected virtual void ExecuteCancelCommand()
        {
            OnRequestClose(new TrnDialogParameters());
        }

        private bool _dialogCanBeCanceled;
        public bool DialogCanBeCanceled
        {
            get => _dialogCanBeCanceled;
            set
            {
                if (SetProperty(ref _dialogCanBeCanceled, value))
                {
                    DialogCancelCommand.RaiseCanExecuteChanged();
                }
            }
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string _title;
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        protected TrnValidationRuleCollection Rules { get; } = new TrnValidationRuleCollection();

        public virtual bool HasResults => _results.Any();

        public TrnValidationResultCollection<TrnValidationResult> Results { get; }

        private bool _canLogout;
        public bool CanLogout
        {
            get => _canLogout;
            set => SetProperty(ref _canLogout, value);
        }

        private bool _isEnabledTrackTouch;
        public bool IsEnabledTrackTouch
        {
            get => _isEnabledTrackTouch;
            set => SetProperty(ref _isEnabledTrackTouch, value);
        }

        private int _touchCount;
        public int TouchCount
        {
            get => _touchCount;
            set
            {
                SetProperty(ref _touchCount, value);
                RaiseOnTouchCountChanged();
            }
        }

        protected void RaiseOnTouchCountChanged()
        {
            if (IsEnabledTrackTouch)
                TouchCountChanged?.Invoke(this, EventArgs.Empty);
        }

        public virtual bool RequestGoBack()
        {
            return UnitOfWork?.Context?.CanGoBack ?? true;
        }

        protected virtual void OnRequestClose(IDialogParameters parameters)
        {
            RequestClose.Invoke(parameters);
        }

        public virtual void Destroy()
        {
        }
    }
}