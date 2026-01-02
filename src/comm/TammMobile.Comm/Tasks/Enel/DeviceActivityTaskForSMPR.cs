using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Comm.Device;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;
namespace TammMobile.Comm.Tasks.Enel
{
    public abstract class DeviceActivityTaskForSMPR : DeviceActivityTask<SMPRDeviceAdapter, ISMPRIdentityData, SMPRFieldBase, SMPRSettings>
    {
        public DeviceActivityTaskForSMPR(SMPRDeviceAdapter adapter, IDeviceActivity activity)
        : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        public new SMPRDeviceAdapter Adapter { get; protected set; }

        public override Task<TrnTaskOutcome<List<SMPRFieldBase>>> PerformOperationAsync(IDeviceOperation deviceOperation)
        {
            return Task.FromResult(new TrnTaskOutcome<List<SMPRFieldBase>>());
        }

        public override Task<TrnTaskOutcome<List<SMPRFieldBase>>> PerformOperationAsync(IDeviceOperation deviceOperation, SMPRFieldBase targetAttribute)
        {
            return Task.FromResult(new TrnTaskOutcome<List<SMPRFieldBase>>());
        }

        protected override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, SMPRFieldBase taskProperty)
        {
            return $"{deviceOperation.Description} successfully performed";
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}