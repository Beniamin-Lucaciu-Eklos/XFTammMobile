using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Tap;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.Tests.Devices
{
    public class LandisDeviceActivityPerformerViewModel : IDeviceActivityPerformer
    {
        private DeviceActivityCode? _activityCode;

        public LandisDeviceActivityPerformerViewModel(ITMUnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;

            _activityCode = DeviceActivityCode.DataReadings;

            ExclusiveAccessQueryCancel = new ManualResetEvent(false);

            LoadActivity();
        }

        private void LoadActivity()
        {
            if (_activityCode != null)
            {
                if (!Stage.ExistsActivity(_activityCode.Value))
                {
                    Activity = Stage.CreateTemporaryActivity(_activityCode.Value, UnitOfWork.Logger);
                }
                else
                {
                    Activity = Stage[_activityCode.Value];
                }

                if (Activity.StartDate == null)
                    Activity.StartDate = DateTime.Now;

                IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
                Activity.ClearSequence(sequence.Id, true);
            }
        }

        protected void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
        }

        protected void PrepareActivitySequenceForWriting()
        {
        }

        protected void OnSetupActivityForWriting()
        {
        }

        public ITMUnitOfWork UnitOfWork { get; protected set; }

        public ITMStage Stage { get => UnitOfWork.Context.Stage; }

        public IDeviceActivity Activity { get; private set; }

        public string ExclusiveAccessCaller => ToString();

        public TimeSpan? ExclusiveAccessTimeout => TimeSpan.MaxValue;

        public bool ExclusiveAccessSilently => false;

        public ManualResetEvent ExclusiveAccessQueryCancel { get; private set; }

        public Task DisconnectAsync()
        {
            return Task.CompletedTask;
        }

        public Task<TrnTaskOutcome<Exception>> ExecuteAsync(string title, IDeviceTask task, TimeSpan? visibilityAfterInterval)
        {
            return Task.FromResult(new TrnTaskOutcome<Exception>(null));
        }

        public Task<TrnTaskOutcome<Exception>> ExecuteAsync(string title, IDeviceTask task, TimeSpan? overallTimeout, TimeSpan? visibilityAfterInterval)
        {
            return Task.FromResult(new TrnTaskOutcome<Exception>(null));
        }
    }
}
