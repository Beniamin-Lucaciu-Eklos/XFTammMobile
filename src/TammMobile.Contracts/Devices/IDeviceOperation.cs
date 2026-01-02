using DBEnum;
using TammMobile.Contracts.IValue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;

namespace TammMobile.Contracts.Devices
{
    public interface IDeviceOperation : ITakingValues<IDeviceOperation>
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
        DeviceOperationInfo OperationInfo { get; }
        string Description { get; }
        void AssignDescription(string description);
        bool IsPending { get; }
        bool IsExecuted { get; }
        bool IsCritical { get; set; }
        bool IsMandatory { get; set; }
        bool IsSuccessfulOrUnapplicable { get; }
        DeviceOperationResult Result { get; }
        string ResultDescription { get; set; }
        string ResultShortDescription { get; set; }
        string ResultDBValue { get; set; }
        void SetInPending(bool value);
        void SetResult(DeviceOperationResult result, bool isExecuted, string resultDescription);
        void SetResult(DeviceOperationResult result, bool isExecuted, string resultDescription, string resultShortDescription);
        void SetResultAsNotApplicable();
        void SetResultAsNotNecessary();
    }
}
