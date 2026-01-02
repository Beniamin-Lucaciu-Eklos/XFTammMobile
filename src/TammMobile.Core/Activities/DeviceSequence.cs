using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Core.Activities
{
    public class DeviceSequence : IDeviceSequence
    {
        private List<IDeviceOperation> _operations = new List<IDeviceOperation>();

        internal DeviceSequence(IDeviceActivity parent, SequenceModelParam sequenceID)
        {
            Parent = parent;
            Id = sequenceID;
        }

        public IDeviceActivity Parent { get; private set; }

        IDeviceActivity IDeviceSequence.Parent { get { return this.Parent; } }

        public SequenceModelParam Id { get; private set; }

        public bool Contains(DeviceOperationKind operationType)
        {
            IDeviceOperation operation = _operations.FirstOrDefault(x => x.OperationType == operationType);
            return operation is not null;
        }

        public IDeviceOperation Item(DeviceOperationKind operationType)
        {
            IDeviceOperation operation = _operations.First(x => x.OperationType == operationType);
            return operation;
        }

        public IDeviceOperation FirstOrDefault(DeviceOperationKind operationType)
        {
            IDeviceOperation operation = _operations.FirstOrDefault(x => x.OperationType == operationType);
            return operation;
        }

        public IDeviceOperation Insert(int index, DeviceOperationKind operationType)
        {
            IDeviceOperation operation = _operations.FirstOrDefault(x => x.OperationType == operationType);
            if (operation is null)
            {
                operation = new DeviceOperation(this, operationType);
                _operations.Insert(index, operation);
            }

            return operation;
        }

        public List<IDeviceOperation> AddRange(IEnumerable<DeviceOperationKind> operationTypes)
        {
            return operationTypes.Select(x => Add(x)).ToList();
        }

        public IDeviceOperation Add(DeviceOperationKind operationType)
        {
            IDeviceOperation operation = _operations.FirstOrDefault(x => x.OperationType == operationType);
            if (operation is null)
            {
                operation = new DeviceOperation(this, operationType);
                _operations.Add(operation);
            }
            return operation;
        }

        public IDeviceOperation AddIfSupported(DeviceOperationKind operationType)
        {
            if (this.Parent.Device.Model.Supports(operationType))
            {
                IDeviceOperation operation = _operations.FirstOrDefault(x => x.OperationType == operationType);
                if (operation is null)
                {
                    operation = Add(operationType);
                }
                return operation;
            }
            else
                return null;
        }

        public void SetInPendingIfApplicable(DeviceOperationKind operationType)
        {
            if (this.IsApplicable(operationType))
            {
                this.Add(operationType).SetInPending(true);
            }
        }

        public virtual bool IsApplicable(DeviceOperationKind operationType)
        {
            bool isApplicable = Parent.Device.Model.Supports(operationType);
            return isApplicable;
        }

        public void Remove(IDeviceOperation operation)
        {
            _operations.Remove(operation);
        }

        public void RemoveAll()
        {
            _operations.RemoveAll(x => true);
        }

        public void JoinResults(IDeviceSequence sequence)
        {
            foreach (IDeviceOperation inOpe in sequence)
            {
                IDeviceOperation existingOpe = _operations.FirstOrDefault(x => x.OperationType == inOpe.OperationType);
                if (existingOpe is not null)
                {
                    existingOpe.SetResult(inOpe.Result, inOpe.IsExecuted, inOpe.ResultDescription, inOpe.ResultShortDescription);
                }
            }
        }

        public bool AreAllCriticalOperationsSuccessfulOrUnapplicable { get { return _operations.Count > 0 && _operations.Where(x => x.IsCritical).Count(x => !x.IsSuccessfulOrUnapplicable) == 0; } }

        public bool AreAllOperationExecuted { get { return _operations.All(x => x.IsExecuted); } }

        public List<IDeviceOperation> SuccessfulOrUnapplicableOperations { get { return this.GetSuccessfulOrUnapplicableOperations().ToList(); } }

        List<IDeviceOperation> IDeviceSequence.SuccessfulOrUnapplicableOperations { get { return this.GetSuccessfulOrUnapplicableOperations().ToList<IDeviceOperation>(); } }

        private IEnumerable<IDeviceOperation> GetSuccessfulOrUnapplicableOperations()
        {
            var successfulOrUnapplicableOperations = _operations.Where(x => x.Result == DeviceOperationResult.Successful || x.Result == DeviceOperationResult.Unapplicable);
            return successfulOrUnapplicableOperations;
        }

        public List<IDeviceOperation> FailedOperations { get { return GetFailedOperations().ToList(); } }

        List<IDeviceOperation> IDeviceSequence.FailedOperations { get { return GetFailedOperations().ToList<IDeviceOperation>(); } }

        private IEnumerable<IDeviceOperation> GetFailedOperations()
        {
            var failedOperations = _operations.Where(x => x.Result == DeviceOperationResult.Unsuccessful);
            return failedOperations;
        }

        public int CompletedOperationsCount { get { return _operations.Count(x => x.Result == DeviceOperationResult.Successful || x.Result == DeviceOperationResult.Unapplicable); } }

        public int FailedOperationsCount { get { return FailedOperations.Count; } }

        public int TotalOperationsCount { get { return _operations.Count; } }

        public IEnumerator<IDeviceOperation> GetEnumerator()
        {
            return _operations.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        public override string ToString()
        {
            string result = string.Format("Total: {0}, Completed: {1}, Failed: {2}", TotalOperationsCount, CompletedOperationsCount, FailedOperationsCount);
            return result;
        }
    }
}
