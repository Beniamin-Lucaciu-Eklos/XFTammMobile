using TammMobile.Contracts.Apm;
using TammMobile.Contracts.Devices;
using TammMobile.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.WorkOrder
{
    public interface IDeviceActivityPerformer
    {
        IWorkOrder WorkOrder { get; }
        IDeviceActivity Activity { get; }
        IValueInfoValidationStatus Validate();
        void OnBeforeExecute(IDeviceActivityPerformEventArgs e);
        void OnProgressRequestConfirmation(TaskProgressRequestConfirmationEventArgs eProgressRequest);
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
