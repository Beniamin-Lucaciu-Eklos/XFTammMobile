using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Tap;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.Comm.Device
{
    public abstract class DeviceActivityTask<TAdapter, TDeviceIdentityData, TField, TSettings> : DeviceTask
        where TAdapter : IDeviceAdapter<TDeviceIdentityData, TField, TSettings>
        where TDeviceIdentityData : IDeviceIdentityData
        where TField : ITMDeviceField
        where TSettings : ICommLayerSettings
    {
        public DeviceActivityTask(TAdapter adapter, IDeviceActivity activity)
            : base(activity is null
                  ? "DeviceActivityIdentificationTitle".GetClientResource()
                  : "DeviceActivityGeneralOperationTitle".GetClientResource(),
                  CancellationToken.None,
                  adapter.Logger)
        {
            Adapter = adapter;
            Activity = activity;
            if (Activity is not null)
                Activity.Attach(Adapter);
        }

        public override bool CanPerform(string description)
        {
            Logger.WriteInfo(b => b.Add(description).AddTag(TMLogTag.DeviceActivity));

            return base.CanPerform(description);
        }

        public override bool CanPerform(string description, int percentage)
        {
            Logger.WriteInfo(b => b.Add($"{description}: {percentage}%").AddTag(TMLogTag.DeviceActivity));

            return base.CanPerform(description, percentage);
        }

        public TAdapter Adapter { get; protected set; }

        public IDeviceActivity Activity { get; protected set; }

        public IDeviceOperation PreparePendingOperation(DeviceOperationKind operationType, bool isNeeded)
        {
            IDeviceOperation ope = Activity.CurrentSequence.AddIfSupported(operationType);

            if (ope is not null && !isNeeded)
            {
                ope.SetResultAsSkipped();
            }

            return ope;
        }

        protected virtual void PrepareDefaultValues()
        {
        }

        protected abstract void PreparePendingOperations();

        public virtual IDeviceSequence CreateTemporarySequence()
        {
            return Activity.CreateTemporarySequence();
        }

        public virtual Task PerformPendingSequenceOperationsAsync()
        {
            return PerformPendingSequenceOperationsAsync(Activity.CurrentSequence);
        }

        public virtual async Task PerformPendingSequenceOperationsAsync(IDeviceSequence sequence)
        {
            IEnumerable<IDeviceOperation> pendingOperations = sequence.Where(x => x.IsPending);
            int operationsCount = pendingOperations.Count();
            int i = 1;
            foreach (IDeviceOperation operation in pendingOperations)
            {
                int progress = i * 100 / operationsCount;

                if (!CanPerform(operation.Description, progress))
                    throw new TaskCanceledException();

                bool stillPending = operation.IsPending;
                if (stillPending)
                {
                    await PerformOperationAsync(operation).ConfigureAwait(false);
                    if (operation.IsMandatory && operation.Result == DeviceOperationResult.Unsuccessful)
                        throw new InvalidOperationException(operation.ResultDescription);
                }

                i++;
            }
        }

        public virtual async Task<TrnTaskOutcome<List<TField>>> PerformOperationAsync(IDeviceOperation deviceOperation)
        {
            TrnTaskOutcome<List<TField>> result = null;

            foreach (var fi in deviceOperation.OperationInfo.SupportedFieldsInfosBy(Activity.Device.Model))
            {
                if (fi.Supports(Activity.Device.Model))
                {
                    ITMDeviceField fld = fi.TryCreateField(Activity.Device);
                    if (fld != null)
                    {
                        result = await PerformOperationAsync(deviceOperation, (TField)fld).ConfigureAwait(false);

                        if (deviceOperation.OperationActionKind != DeviceOperationActionKind.Read
                            && deviceOperation.OperationActionKind != DeviceOperationActionKind.ReadWithAccessParameters
                            && !result.Outcome.First().IsValid)
                            break;
                    }
                }
            }

            return result;
        }

        public virtual async Task<TrnTaskOutcome<List<TField>>> PerformOperationAsync(IDeviceOperation deviceOperation, TField targetAttribute)
        {
            TrnTaskOutcome<List<TField>> taskResult;

            if (deviceOperation.OperationActionKind == DeviceOperationActionKind.ReadWithAccessParameters)
            {
                targetAttribute.SetValue(Activity.Device, Activity.ValuesForWriting);
            }

            if (deviceOperation.OperationActionKind == DeviceOperationActionKind.Write
                            || deviceOperation.OperationActionKind == DeviceOperationActionKind.Action
                            || deviceOperation.OperationActionKind == DeviceOperationActionKind.ImageTransfer)
            {
                targetAttribute.SetValue(Activity.Device, Activity.ValuesForWriting);
                taskResult = await Adapter.WriteAsync(targetAttribute.EnvelopInList(), CancellationToken)
                                .ConfigureAwait(false);
            }
            else
            {
                taskResult = await Adapter.ReadAsync(targetAttribute.EnvelopInList(), CancellationToken)
                                .ConfigureAwait(false);
            }

            Exception exOperation = GetOperationException(taskResult);
            Exception exAcknowledge = null;

            if (deviceOperation.OperationActionKind == DeviceOperationActionKind.Write
                || deviceOperation.OperationActionKind == DeviceOperationActionKind.Action
                || deviceOperation.OperationActionKind == DeviceOperationActionKind.ImageTransfer)
            {
                exAcknowledge = targetAttribute.AcknowledgeWriting(Activity.Device, Activity.ValuesForWriting, exOperation);
            }
            else if (deviceOperation.OperationActionKind == DeviceOperationActionKind.Read || deviceOperation.OperationActionKind == DeviceOperationActionKind.ReadWithAccessParameters)
            {
                exAcknowledge = targetAttribute.AcknowledgeReading(Activity.Device, exOperation);
            }

            if (exOperation is null && exAcknowledge is not null)
            {
                taskResult = new TrnTaskOutcome<List<TField>>(exAcknowledge);
            }

            AssignOperationResult(deviceOperation, taskResult);

            return taskResult;
        }

        public virtual async Task<TrnTaskOutcome<List<TField>>> PerformOperationAsync(IDeviceOperation deviceOperation, params TField[] targetAttributes)
        {
            TrnTaskOutcome<List<TField>> taskResult = null;

            foreach (var field in targetAttributes)
            {
                taskResult = await PerformOperationAsync(deviceOperation, field).ConfigureAwait(false);
                if (deviceOperation.Result == DeviceOperationResult.Unsuccessful)
                    break;
            }

            return taskResult;
        }

        protected virtual Exception GetOperationException(TrnTaskOutcome<List<TField>> taskResult)
        {
            Exception taskException = null;

            if (taskResult.Exception is not null)
                taskException = taskResult.Exception;
            else
            {
                TField taskProperty = taskResult.Outcome.FirstOrDefault();

                if (taskProperty?.ValueException is not null)
                    taskException = taskProperty.ValueException;
            }

            return taskException;
        }

        protected virtual DeviceOperationResult GetOperationResult(TrnTaskOutcome<List<TField>> taskResult)
        {
            Exception taskException = GetOperationException(taskResult);
            if (taskException is null)
            {
                return DeviceOperationResult.Successful;
            }
            else
            {
                return DeviceOperationResult.Unsuccessful;
            }
        }

        protected virtual void AssignOperationResult(IDeviceOperation deviceOperation, TrnTaskOutcome<List<TField>> taskResult)
        {
            DeviceOperationResult result = GetOperationResult(taskResult);

            if (result == DeviceOperationResult.Successful)
            {
                TField taskProperty = taskResult.Outcome.FirstOrDefault();

                string description = taskProperty.IfNotNull(x => GetDetailedOutcomeDescription(deviceOperation, x));

                deviceOperation.SetResult(DeviceOperationResult.Successful, true, description, "OperationActionSuccessfulDetailInfo".GetClientResource());
            }
            else
            {
                Exception taskException = GetOperationException(taskResult);
                deviceOperation.SetResultException(taskException);
            }
        }

        protected virtual string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, TField taskProperty)
        {
            return Adapter.GetDetailedOutcomeDescription(deviceOperation, taskProperty, Activity.ValuesForWriting);
        }
    }
}