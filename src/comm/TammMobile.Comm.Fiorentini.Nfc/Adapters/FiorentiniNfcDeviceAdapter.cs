using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Fiorentini.Nfc.Attributes;
using TammMobile.Comm.Fiorentini.Nfc.Comm;
using TammMobile.Comm.Fiorentini.Nfc.Exceptions;
using TammMobile.Comm.Fiorentini.Nfc.Settings;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace TammMobile.Comm.Fiorentini.Nfc.Layers
{
    public class FiorentiniNfcDeviceAdapter : DeviceAdapter<IFiorentiniNfcIdentityData, FiorentiniNfcDeviceField, FiorentiniNfcSettings>
    {
        public FiorentiniNfcDeviceAdapter(ITMDevice device, ITMContext context)
            : base(device, context)
        {
            Initialize();
        }

        protected virtual void Initialize()
        {
            var identityData = new FiorentiniNfcIdentityData(Device);

            PrepareSettings();

            if (Device.Model.Kind == DeviceModelKind.FiorentiniSsmAquoEv
                || Device.Model.Kind == DeviceModelKind.FiorentiniAquoLora
                || Device.Model.Kind == DeviceModelKind.FiorentiniAquoNBIoT
                )
            {
                FiorentiniNfcLayer = new FiorentiniNfcLayer(identityData, Settings, PhysicalLayer, PlatformService, Logger);
            }
            else
                throw new NotImplementedException($"Device {Device.Model.Kind} not implemented in the device adapter yet");
        }

        private void PrepareSettings()
        {
            Settings.AfterWritingDelay = Device.Model.CommParameters.AfterWritingDelay;
            Settings.AfterReadingDelay = Device.Model.CommParameters.AfterReadingDelay;
            Settings.OpenTimeout = Device.Model.CommParameters.NfcConnectionOpenTimeout;
            Settings.ResponseTimeout = Device.Model.CommParameters.NfcConnectionResponseTimeout;
            Settings.Retries = Device.Model.CommParameters.NfcConnectionRetries;
        }

        public virtual async Task ConnectAsync(CancellationToken cancellationToken)
        {
            try
            {
                await CommHelper.SafeConnectRetryAsync(FiorentiniNfcLayer.ConnectAsync, Settings.Retries, Settings.OpenTimeout, cancellationToken, Device.Keys.User0Password)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public override async Task DisconnectAsync(bool force, CancellationToken cancellationToken)
        {
            try
            {
                await FiorentiniNfcLayer.DisconnectAsync(force, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        public override string GetDetailedOutcomeDescription(IDeviceOperation deviceOperation, FiorentiniNfcDeviceField taskProperty, IDeviceValues values)
        {
            return null;
        }

        public override async Task<TrnTaskOutcome<List<FiorentiniNfcDeviceField>>> ReadAsync(List<FiorentiniNfcDeviceField> attributes, CancellationToken cancellationToken)
        {
            using (var taskRead = new FiorentiniNfcReadTask(FiorentiniNfcLayer, attributes, cancellationToken, Logger))
            {
                var outcome = await taskRead.RunAsync().ConfigureAwait(false);

                if (outcome.Exception is TagException || outcome.Exception is NfcChannelException)
                    throw outcome.Exception;

                return outcome;
            }
        }

        public override async Task<TrnTaskOutcome<List<FiorentiniNfcDeviceField>>> WriteAsync(List<FiorentiniNfcDeviceField> attributes, CancellationToken cancellationToken)
        {
            using (var taskRead = new FiorentiniNfcWriteTask(FiorentiniNfcLayer, attributes, cancellationToken, Logger))
            {
                var outcome = await taskRead.RunAsync().ConfigureAwait(false);

                if (outcome.Exception is TagException || outcome.Exception is NfcChannelException)
                    throw outcome.Exception;

                return outcome;
            }
        }

        public override TammMobileDeviceProtocolKind Protocol => TammMobileDeviceProtocolKind.FiorentiniNfc;

        public FiorentiniNfcLayer FiorentiniNfcLayer { get; private set; }
    }
}
