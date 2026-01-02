using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Comm.Device;
using TammMobile.Comm.Fiorentini.Nfc.Attributes;
using TammMobile.Comm.Fiorentini.Nfc.Exceptions;
using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Comm.Fiorentini.Nfc.Settings;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Nfc
{
    public class DeviceActivityTaskForNfc : DeviceActivityTask<FiorentiniNfcDeviceAdapter, IFiorentiniNfcIdentityData, FiorentiniNfcDeviceField, FiorentiniNfcSettings>
    {
        private const int DefaultMaxRetries = 5;

        protected readonly List<IDeviceOperation> SuccessfulOperations = new List<IDeviceOperation>();

        public DeviceActivityTaskForNfc(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            int currentRetry = 0;

            Activity.CurrentSequence.RemoveAll();

            PreparePendingOperations();

            while (true)
            {
                try
                {
                    await PerformOperationsAsync().ConfigureAwait(false);

                    return new TrnTaskOutcome<Exception>(null);
                }
                catch (Exception ex) when (ex is TagException || ex is NfcChannelException)
                {
                    currentRetry++;

                    if (currentRetry > DefaultMaxRetries)
                    {
                        throw new InvalidOperationException("Unable to connect"); // TODO [Remira]: localize
                    }
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex);

                    return new TrnTaskOutcome<Exception>(ex);
                }
                finally
                {
                    await SafeDisconnectAsync().ConfigureAwait(false);
                }
            }
        }

        protected async Task PerformOperationsAsync()
        {
            var message = Activity.CurrentSequence.Count() != SuccessfulOperations.Count()
                            ? ClientResources.GetResourceString("NfcStartCommunication")
                            : ClientResources.GetResourceString("NfcConnectionLostWarningMessage");

            if (!CanPerform(message))
                throw new TaskCanceledException();

            await Adapter.ConnectAsync(CancellationToken).ConfigureAwait(false);

            var pendingOperations = Activity.CurrentSequence.Except(SuccessfulOperations, new IDeviceOperationEqualityComparer());

            if (pendingOperations.Count() == 0)
                return;

            await PerformPendingSequenceOperationsAsync(pendingOperations).ConfigureAwait(false);
        }

        protected override void PreparePendingOperations()
        {
        }

        public async Task PerformPendingSequenceOperationsAsync(IEnumerable<IDeviceOperation> sequence)
        {
            IEnumerable<IDeviceOperation> pendingOperations = sequence.Where(x => x.IsPending);

            int operationsCount = pendingOperations.Count();

            int i = 1;

            foreach (IDeviceOperation operation in pendingOperations)
            {
                int progress = i * 100 / operationsCount;

                if (!CanPerform(operation.Description, progress))
                    throw new TaskCanceledException();

                await PerformOperationAsync(operation).ConfigureAwait(false);

                if (operation.IsMandatory && operation.Result == DeviceOperationResult.Unsuccessful)
                    throw new InvalidOperationException(operation.ResultDescription);

                SuccessfulOperations.Add(operation);

                i++;
            }
        }

        protected async Task SafeDisconnectAsync()
        {
            try
            {
                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _ = ex;
                //intentionally empty
            }
        }

        private class IDeviceOperationEqualityComparer : IEqualityComparer<IDeviceOperation>
        {
            public bool Equals(IDeviceOperation x, IDeviceOperation y)
            {
                return x.OperationType == y.OperationType;
            }

            public int GetHashCode(IDeviceOperation obj)
            {
                return obj.OperationType.GetHashCode();
            }
        }
    }
}
