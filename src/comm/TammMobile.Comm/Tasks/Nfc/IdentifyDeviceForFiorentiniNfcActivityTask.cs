using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Fiorentini.Nfc.Attributes;
using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Nfc
{
    public class IdentifyDeviceForFiorentiniNfcActivityTask : DeviceActivityTaskForNfc
    {
        public IdentifyDeviceForFiorentiniNfcActivityTask(FiorentiniNfcDeviceAdapter adapter)
            : base(adapter, null)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("NfcStartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(CancellationToken).ConfigureAwait(false);

                await IdentifyDeviceAsync(CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        private async Task IdentifyDeviceAsync(CancellationToken cancellationToken)
        {
            try
            {
                IFiorentiniNfcIdentityData identityData = Adapter.FiorentiniNfcLayer.IdentityData;

                identityData.IsIdentified = false;

                List<FiorentiniNfcDeviceField> attributesToRead = new List<FiorentiniNfcDeviceField>();

                if (identityData.IsLdnSupported)
                    attributesToRead.Add(identityData.Ldn);

                await Adapter.ReadAsync(attributesToRead, cancellationToken).ConfigureAwait(false);

                if (identityData.IsLdnSupported && identityData.Ldn.ValueException is not null)
                    throw identityData.Ldn.ValueException;

                foreach (var attribute in attributesToRead)
                {
                    if (attribute.ValueException is not null)
                        throw attribute.ValueException;

                    attribute.AcknowledgeReading(Adapter.Device, null);
                }

                Adapter.Device.Model.Attach(FiorentiniNfcOperationMapResolver.DoIt(Adapter.Device.Model.Kind));

                identityData.IsIdentified = true;
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }
    }
}
