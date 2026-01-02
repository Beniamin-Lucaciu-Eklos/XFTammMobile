using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Core.Data;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Water.WalkBy.MassiveWorkForceActivities
{
    public class WalkByWorkForceActivityListPageViewModel : TMViewModel<ITMUnitOfWork>
    {
        public TrnTaskDelegateCommand GoBackCommand { get; private set; }

        private List<DbWorkForceDataReadingActivity> _activities;
        public List<DbWorkForceDataReadingActivity> Activities
        {
            get => _activities;
            set => SetProperty(ref _activities, value);
        }

        public WalkByWorkForceActivityListPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<ITMUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            GoBackCommand = new TrnTaskDelegateCommand(GoBackAsync);
        }

        Task GoBackAsync()
        {
            return Navigation.GoBackAsync();
        }

        protected override void OnNavigatedFrom(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedFrom(parameters);
        }

        protected override void OnNavigatedTo(ITrnNavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            if (parameters.ContainsKey("activities"))
                Activities = parameters["activities"] as List<DbWorkForceDataReadingActivity>;
        }
    }
}

