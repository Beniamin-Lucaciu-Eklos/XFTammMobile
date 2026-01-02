using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Tap;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.ViewModels.Activities
{
    public class SmartDeviceActivityPerformerViewModel : IDeviceActivityPerformerViewModel
    {
        public SmartDeviceActivityPerformerViewModel(ITMStage stage, IDeviceActivity activity)
        {
            Stage = stage;
            Activity = activity;
            ExclusiveAccessQueryCancel = new ManualResetEvent(false);
        }

        public Task DisconnectAsync()
        {
            return Task.CompletedTask;
        }

        public virtual bool Cancel()
        {
            return true;
        }

        public virtual bool InterestedToPartialResults()
        {
            return false;
        }

        public virtual bool Validate()
        {
            throw new NotImplementedException();
        }

        public virtual void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
        }

        public virtual Task OnExecutionResultAsync(IDeviceActivityPerformEventArgs e)
        {
            return Task.CompletedTask;
        }

        public virtual void OnAfterExecute()
        {
        }

        public virtual void OnProgressRequestConfirmation(object sender, TaskProgressRequestConfirmationEventArgs e)
        {
        }

        public IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.Id, true);
            return sequence;
        }

        public virtual void OnSetupActivityForWriting()
        {
        }

        public virtual Task<ProceedOutcome> ProceedAsync()
        {
            throw new NotImplementedException();
        }

        public virtual Task<ProceedOutcome> ProceedAsync(IDeviceActivityPerformerViewModel performer)
        {
            throw new NotImplementedException();
        }

        public virtual void ReconciliateOrganizer()
        {
        }

        public virtual void ReconciliateSequenceResult(SequenceModelParam sequenceID)
        {
            Activity.ReconciliateSequenceResult(sequenceID);
        }

        public Task<TrnTaskOutcome<Exception>> ExecuteAsync(string title, IDeviceTask task, TimeSpan? visibilityAfterInterval)
        {
            return Task.FromResult(new TrnTaskOutcome<Exception>());
        }

        public Task<TrnTaskOutcome<Exception>> ExecuteAsync(string title, IDeviceTask task, TimeSpan? overallTimeout, TimeSpan? visibilityAfterInterval)
        {
            return Task.FromResult(new TrnTaskOutcome<Exception>());
        }

        public virtual void RaiseScrollToFirstElementInError()
        {
        }

        public string ExclusiveAccessCaller => nameof(SmartDeviceActivityPerformerViewModel);

        public TimeSpan? ExclusiveAccessTimeout => TimeSpan.MaxValue;

        public bool ExclusiveAccessSilently => false;

        public ManualResetEvent ExclusiveAccessQueryCancel { get; private set; }

        public ITMStage Stage { get; private set; }

        public IDeviceActivity Activity { get; private set; }
    }
}
