using TammMobile.Contracts.Devices;
using TammMobile.Contracts.IValue;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.UnitsOfWork;

namespace TammMobile.Contracts.WorkOrder
{
    public interface IDeviceActivityPerformer
    {
        ITMUnitOfWork UnitOfWork { get; }
        IDeviceActivity Activity { get; }
        IValueInfoValidationStatus Validate();
        void OnBeforeExecute(IDeviceActivityPerformEventArgs e);
        //void OnProgressRequestConfirmation(TaskProgressRequestConfirmationEventArgs eProgressRequest);
        IDeviceSequence PrepareActivitySequenceForWriting();
        void OnSetupActivityForWriting();
        bool InterestedToPartialResults();
        void ReconciliateOrganizer();
        void ReconciliateSequenceResult(SequenceModelParam sequenceID);
        void OnExecutionResult(IDeviceActivityPerformEventArgs e);
        void OnAfterExecute();
        void RaiseScrollToFirstElementInError();
        ProceedResult Proceed(IDeviceActivityPerformer performer);
        bool Cancel();
    }
}
