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
    public class IdentifyDeviceForDlmsActivityTask : DeviceActivityTaskForDlms
    {
        public IdentifyDeviceForDlmsActivityTask(DLMSDeviceAdapter adapter)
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

                await IdentifyDeviceAsync(CancellationToken).ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                await Task.Delay(Adapter.Device.Model.CommParameters.AfterPublicAssociationDelay).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override void PreparePendingOperations()
        {
        }

        private async Task IdentifyDeviceAsync(CancellationToken cancellationToken)
        {
            try
            {
                IDLMSIdentityData identityData = Adapter.DlmsLayer.IdentityData;
                identityData.IsIdentified = false;

                List<DLMSFieldBase> attributesToRead = new List<DLMSFieldBase>();

                if (identityData.IsLdnSupported)
                    attributesToRead.Add(identityData.Ldn);

                if (identityData.IsSupplyPointCodeSupported)
                    attributesToRead.Add(identityData.SupplyPointCode);

                if (identityData.IsLandisFirmwareVersionSupported)
                    attributesToRead.Add(identityData.LandisFirmwareVersion);

                await Adapter.ReadAsync(attributesToRead, cancellationToken).ConfigureAwait(false);

                if (identityData.IsLdnSupported && identityData.Ldn.ValueException is not null)
                    throw identityData.Ldn.ValueException;

                if (identityData.IsSupplyPointCodeSupported && identityData.SupplyPointCode.ValueException is not null)
                    throw identityData.SupplyPointCode.ValueException;

                if (identityData.IsLandisFirmwareVersionSupported && identityData.LandisFirmwareVersion.ValueException is not null)
                    throw identityData.LandisFirmwareVersion.ValueException;

                foreach (var attribute in attributesToRead)
                {
                    if (attribute.ValueException is not null)
                        throw attribute.ValueException;

                    attribute.AcknowledgeReading(Adapter.Device, null);
                }

                Adapter.Device.Model.Attach(DLMSOperationMapResolver.DoIt(Adapter.Device.Model.Kind, Adapter.Device.Model.ModelVersion));

                identityData.IsIdentified = true;
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
