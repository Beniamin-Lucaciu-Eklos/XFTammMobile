using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Tap;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.ViewModels.Activities
{
    public interface IDeviceActivityPerformerViewModel : IExclusiveAccessConsumer, IDeviceActivityPerformer
    {
        //ITMStage Stage { get; }
        IDeviceActivity Activity { get; }
        bool Validate();
        void OnBeforeExecute(IDeviceActivityPerformEventArgs e);
        void OnProgressRequestConfirmation(object sender, TaskProgressRequestConfirmationEventArgs e);
        IDeviceSequence PrepareActivitySequenceForWriting();
        void OnSetupActivityForWriting();
        bool InterestedToPartialResults();
        void ReconciliateOrganizer();
        void ReconciliateSequenceResult(SequenceModelParam sequenceID);
        Task OnExecutionResultAsync(IDeviceActivityPerformEventArgs e);
        void OnAfterExecute();
        void RaiseScrollToFirstElementInError();
        Task<ProceedOutcome> ProceedAsync();
        Task<ProceedOutcome> ProceedAsync(IDeviceActivityPerformerViewModel performer);
        bool Cancel();
    }
}
