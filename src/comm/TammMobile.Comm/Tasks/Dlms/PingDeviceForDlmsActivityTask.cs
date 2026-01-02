using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms
{
    public class PingDeviceForDlmsActivityTask : DeviceActivityTaskForDlms
    {
        public PingDeviceForDlmsActivityTask(DLMSDeviceAdapter adapter)
            : base(adapter, null)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(DeviceAssociationKind.Public, CancellationToken).ConfigureAwait(false);

                await PingDeviceAsync(false, CancellationToken).ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override void PreparePendingOperations()
        {
        }

        private async Task PingDeviceAsync(bool mustReadLdn, CancellationToken cancellationToken)
        {
            IDLMSIdentityData identityData = Adapter.DlmsLayer.IdentityData;

            if (mustReadLdn && identityData.IsLdnSupported)
            {
                var outcome = await Adapter.ReadAsync
                (
                    new List<DLMSFieldBase> { identityData.Ldn },
                    cancellationToken
                )
                .ConfigureAwait(false);
            }
        }

        protected override Exception DefaultResult { get { return null; } }
    }
}
