using TammMobile.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public interface IDeviceSequence : IEnumerable<IDeviceOperation>
    {
        IDeviceActivity Parent { get; }
        SequenceModelParam ID { get; }

        void SetInPendingIfApplicable(DeviceOperationType operationType);
        bool Contains(DeviceOperationType operationType);
        bool AreAllCriticalOperationsSuccessfulOrUnapplicable { get; }
        bool AreAllOperationExecuted { get; }
        int CompletedOperationsCount { get; }
        int FailedOperationsCount { get; }
        int TotalOperationsCount { get; }
        List<IDeviceOperation> SuccessfulOrUnapplicableOperations { get; }
        List<IDeviceOperation> FailedOperations { get; }

        IDeviceOperation Insert(int index, DeviceOperationType operationType);
        IDeviceOperation Add(DeviceOperationType operationType);
        IDeviceOperation AddIfSupported(DeviceOperationType operationType);
        IDeviceOperation Item(DeviceOperationType operationType);
        List<IDeviceOperation> AddRange(IEnumerable<DeviceOperationType> operationTypes);
        void Remove(IDeviceOperation operation);
        void RemoveAll();
        void JoinResults(IDeviceSequence sequence);
    }
}
