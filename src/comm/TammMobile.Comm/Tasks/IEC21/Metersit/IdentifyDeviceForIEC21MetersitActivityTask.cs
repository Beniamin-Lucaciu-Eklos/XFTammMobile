using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.IEC21.Attributes;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Metersit
{
    public class IdentifyDeviceForIEC21MetersitActivityTask : DeviceActivityTaskForIEC21
    {
        public IdentifyDeviceForIEC21MetersitActivityTask(IEC21DeviceAdapter adapter)
            : base(adapter, null)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Adapter.Device.Model.User0Password, Adapter.Device.Model.User0PasswordTypeId,
                                            withAuthentication: false, CancellationToken)
                                .ConfigureAwait(false);

                await IdentifyDeviceForMetersitAsync(CancellationToken).ConfigureAwait(false);

                Adapter.Device.Model.Attach(IEC21OperationMapResolver.DoIt(Adapter.Device.Model.Kind));

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                throw;
            }
        }

        protected override void PreparePendingOperations()
        {
            //nothing to do here        
        }

        private async Task IdentifyDeviceForMetersitAsync(CancellationToken cancellationToken)
        {
            IIEC21IdentityData identityData = Adapter.Iec21Layer.IdentityData;

            identityData.IsIdentified = false;

            List<IEC21TMDeviceField> attributesToRead = new List<IEC21TMDeviceField>() { identityData.SerialNumber };

            await Adapter.ReadAsync(attributesToRead, cancellationToken).ConfigureAwait(false);

            if (identityData.SerialNumber.ValueException is not null)
                throw identityData.SerialNumber.ValueException;

            foreach (var attribute in attributesToRead)
            {
                if (attribute.ValueException is not null)
                    throw attribute.ValueException;

                attribute.AcknowledgeReading(Adapter.Device, null);
            }

            identityData.IsIdentified = true;

            await Adapter.DisconnectAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
