using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Mobile.MVVM.Mvvm;

namespace TammMobile.ViewModels.Devices.Water.WalkBy.MassiveWorkForceActivities
{
    public class WalkByMassiveWorkForceDataReadingOrderViewModel : BindableBase
    {
        private DbMassiveWorkForceDataReadingOrder _order;

        public DbMassiveWorkForceDataReadingOrder Order { get => _order; set { SetProperty(ref _order, value); } }

        IList<DbWorkForceDataReadingActivity> _activities;
        public IList<DbWorkForceDataReadingActivity> Activities { get => _activities; set { SetProperty(ref _activities, value); } }


        public WalkByMassiveWorkForceDataReadingOrderViewModel(DbMassiveWorkForceDataReadingOrder order)
        {
            _order = order;
            SelectIfCompletedOrFailed();
        }

        public void RaiseActivityChanged()
        {
            SelectIfCompletedOrFailed();
            RaisePropertyChanged(nameof(Order));
        }

        private void SelectIfCompletedOrFailed()
        {
            _isSelected = _order.IsSelected = _order.Status == MassiveWorkForceDataReadingOrderStatus.Completed
                                                || _order.Status == MassiveWorkForceDataReadingOrderStatus.Failed
                                                || _order.Status == MassiveWorkForceDataReadingOrderStatus.Cancelled;

            RaisePropertyChanged(nameof(IsSelected));
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_order.Status == MassiveWorkForceDataReadingOrderStatus.Completed ||
                    _order.Status == MassiveWorkForceDataReadingOrderStatus.Failed ||
                    _order.Status == MassiveWorkForceDataReadingOrderStatus.Cancelled
                    || Activities.Where(a => a.Status != WorkForceDataReadingActivityStatus.NotCompleted).Count() > 0)
                {
                    SetProperty(ref _isSelected, value);
                    _order.IsSelected = value;
                }
            }
        }
    }
}