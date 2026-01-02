using TammMobile.Core.Data;
using Terranova.CrossPlatform.Mobile.MVVM.Mvvm;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.WorkForceActivities
{
    public class SMPRWorkForceActivityViewModel : BindableBase
    {
        private DbWorkForceActivity _activity;

        public DbWorkForceActivity Activity { get => _activity; set { SetProperty(ref _activity, value); } }

        public SMPRWorkForceActivityViewModel(DbWorkForceActivity activity)
        {
            _activity = activity;
            SelectIfCompletedOrFailed();
        }

        public void RaiseActivityChanged()
        {
            SelectIfCompletedOrFailed();
            RaisePropertyChanged(nameof(Activity));
        }

        private void SelectIfCompletedOrFailed()
        {
            _isSelected = _activity.IsSelected = _activity.Status == WorkForceActivityStatus.Completed
                                                || _activity.Status == WorkForceActivityStatus.Failed;

            RaisePropertyChanged(nameof(Activity));
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_activity.Status == WorkForceActivityStatus.Failed
                    || _activity.Status == WorkForceActivityStatus.WithDrawal)
                {
                    SetProperty(ref _isSelected, value);
                    _activity.IsSelected = value;
                }
            }
        }
    }
}