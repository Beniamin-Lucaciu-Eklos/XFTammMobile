using System;
using System.Threading.Tasks;
using System.Timers;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Activities
{
    public class PendingActivityInProgressInfoViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private Timer _tmrCountDown;
        private TimeSpan _tsRemaining;
        private bool _isActivityEndingCommandAllowed;

        public PendingActivityInProgressInfoViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            Initialize();
        }

        protected void Initialize()
        {
            _tmrCountDown = new Timer();
            _tmrCountDown.Elapsed += Remaining_Tick;
            _tmrCountDown.Interval = 1000;

            StopAndResetCountDown();

            CreateCommands();
        }

        protected void CreateCommands()
        {
            EndingCommand = new TrnTaskDelegateCommand(FinishAsync);
        }

        public async Task StartCountdownAsync(PendingActivityProgressParams @params)
        {
            try
            {
                await StopCountdownAsync();

                TimeSpan remainingTime = @params.RemainingTime;
                if (remainingTime != TimeSpan.Zero && !_tmrCountDown.Enabled)
                {
                    await StartInvokeOnMainThreadAsync(() =>
                    {
                        Title = @params.Title;
                        _tsRemaining = remainingTime;

                        _isActivityEndingCommandAllowed = @params.IsActivityEndingCommandAllowed;
                        EndingCommandDescription = _isActivityEndingCommandAllowed
                                                        ? "PendingActivityInProgressEndNow".GetClientResource()
                                                        : "Close".GetClientResource();

                        ActivityViewModel = @params.ActivityViewModel;

                        _tmrCountDown.Start();
                        IsActive = true;
                    });
                }
            }
            catch (Exception ex)
            {

                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public async Task StopCountdownAsync()
        {
            try
            {
                await StartInvokeOnMainThreadAsync(() =>
                {
                    StopAndResetCountDown();
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void StopAndResetCountDown()
        {
            _tsRemaining = TimeSpan.Zero;
            ActivityViewModel = null;
            _tmrCountDown.Stop();
            IsActive = false;
        }

        private async Task FinishAsync()
        {
            try
            {
                await StopCountdownAsync();

                if (_isActivityEndingCommandAllowed)
                {
                    // Mediator.Instance.NotifyColleagues(App.MessagePendingActivityEnd, false);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async void Remaining_Tick(object sender, ElapsedEventArgs e)
        {
            try
            {
                TimeSpan nextTime = _tsRemaining.Subtract(TimeSpan.FromSeconds(1));
                if (nextTime.TotalSeconds >= 0)
                {
                    _tsRemaining = nextTime;
                    RemainingTimeFormatted = FormatRemainingTime(_tsRemaining);
                }
                else
                    await StopCountdownAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown nor notified
            }
        }

        private string FormatRemainingTime(TimeSpan tsRemaining)
        {
            string remainingTimeText = string.Format("PendingActivityInProgressRemainingTimeMask".GetClientResource(),
                                                        tsRemaining.Hours, tsRemaining.Minutes, tsRemaining.Seconds);
            return remainingTimeText;
        }

        public IPendingCapable ActivityViewModel { get; set; }

        private bool _isActive;
        public bool IsActive
        {
            get => _isActive;
            set
            {
                SetProperty(ref _isActive, value);
                RaisePropertyChanged(nameof(IsActive));
            }
        }

        private string _remainingTimeFormatted;
        public string RemainingTimeFormatted
        {
            get => _remainingTimeFormatted;
            protected set => SetProperty(ref _remainingTimeFormatted, value);
        }

        private string _endingCommandDescription;
        public string EndingCommandDescription
        {
            get => _endingCommandDescription;
            protected set => SetProperty(ref _endingCommandDescription, value);
        }

        public TrnTaskDelegateCommand EndingCommand { get; protected set; }

        public async override void Destroy()
        {
            try
            {
                await StopCountdownAsync();
                base.Destroy();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public void AddPendingActivityProgressParamsToNavigationParams(ITrnNavigationParameters parameters)
        {
            PendingActivityProgressParams pendingActivityProgressParams = new PendingActivityProgressParams(Title, _tsRemaining, _isActivityEndingCommandAllowed, ActivityViewModel);
            parameters.Add(nameof(PendingActivityProgressParams), pendingActivityProgressParams);
        }

        public async Task StartPendingCountdownIfNeeded(ITrnNavigationParameters parameters)
        {
            if (parameters.TryGetValue(nameof(PendingActivityProgressParams), out PendingActivityProgressParams pendingActivityProgressParams))
            {
                await StartCountdownAsync(pendingActivityProgressParams);
            }
        }
    }
}
