using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Activities
{
    public interface IDeviceOperation : ITrnAcquireService<IDeviceOperation>
    {
        IDeviceSequence Parent { get; }
        void AttachParent(IDeviceSequence parent);

        long IDT { get; set; }
        long KID { get; set; }
        DateTime? DATE { get; set; }
        string DateDescription { get; set; }
        DeviceOperationKind OperationType { get; set; }
        string OperationTypeDBValue { get; set; }
        DeviceOperationActionKind OperationActionKind { get; }
        TMDeviceOperationInfo OperationInfo { get; }
        string Description { get; }
        void AssignDescription(string description);
        bool IsPending { get; }
        bool IsExecuted { get; }
        bool IsCritical { get; set; }
        bool IsMandatory { get; set; }
        bool IsSuccessfulOrUnapplicable { get; }
        bool Skipped { get; }
        bool IsStartCommunicationTest { get; set; }
        bool IsCommunicationTestResultDetail { get; set; }
        DeviceOperationResult Result { get; }
        string ResultDescription { get; set; }
        string ResultShortDescription { get; set; }
        string ResultDBValue { get; set; }

        void SetInPending(bool value);

        void SetResult(DeviceOperationResult result, bool isExecuted, string resultDescription);

        void SetResult(DeviceOperationResult result, bool isExecuted, string resultDescription, string resultShortDescription);

        void SetResultException(Exception ex);

        void SetResultAsNotApplicable();

        void SetResultAsSkipped();
    }
}
