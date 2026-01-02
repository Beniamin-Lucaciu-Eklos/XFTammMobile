using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices
{
    public interface IDeviceSequence : IEnumerable<IDeviceOperation>
    {
        IDeviceActivity Parent { get; }
        SequenceModelParam ID { get; }

        void SetInPendingIfApplicable(DeviceOperationKind operationType);
        bool Contains(DeviceOperationKind operationType);
        bool AreAllCriticalOperationsSuccessfulOrUnapplicable { get; }
        bool AreAllOperationExecuted { get; }
        int CompletedOperationsCount { get; }
        int FailedOperationsCount { get; }
        int TotalOperationsCount { get; }
        List<IDeviceOperation> SuccessfulOrUnapplicableOperations { get; }
        List<IDeviceOperation> FailedOperations { get; }

        IDeviceOperation Insert(int index, DeviceOperationKind operationType);
        IDeviceOperation Add(DeviceOperationKind operationType);
        IDeviceOperation AddIfSupported(DeviceOperationKind operationType);
        IDeviceOperation Item(DeviceOperationKind operationType);
        List<IDeviceOperation> AddRange(IEnumerable<DeviceOperationKind> operationTypes);
        void Remove(IDeviceOperation operation);
        void RemoveAll();
        void JoinResults(IDeviceSequence sequence);
    }
}
