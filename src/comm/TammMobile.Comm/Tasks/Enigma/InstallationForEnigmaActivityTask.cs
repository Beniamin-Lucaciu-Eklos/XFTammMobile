
using TammMobile.Common.Apm;
using TammMobile.Common;
using TammMobile.Common.Extensions;
using TammMobile.Comm.Enigma;

using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TammMobile.Comm.Enigma.Layers;
using TammMobile.Comm.Enigma.Types;
using TammMobile.Common.Devices;

namespace TammMobile.Comm.Tasks.Enigma
{
    public class InstallationForEnigmaActivityTask : TMDeviceActivityTaskBaseForEnigma<Exception>
    {
        public InstallationForEnigmaActivityTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();
                _structuresExecution.Clear();

                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalker();

                PreparePendingOperations();
                PerformPendingSequenceOperations();

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<EnigmaSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            IDeviceReadingData valuesForWriting = Activity.ValuesForWriting;
            IEnigmaDeviceValues enigmaForReading = Activity.Device.Enigma;
            IEnigmaDeviceValues enigmaForWriting = valuesForWriting.Enigma;
            IDevice device = Activity.Device;

            if (!enigmaForReading.RawReadAnagraficaDispositivo.IsValid)
                throw new UnableToWriteDeviceWhenNotCorrectlyReadException();

            PreparePendingOperation(DeviceOperationKind.K60_S, enigmaForWriting.AuthorityCode.Value != device.Enigma.AuthorityCode.Value
                                        || enigmaForWriting.Disco.Value != device.Enigma.Disco.Value
                                        || enigmaForWriting.GeoPosition != device.Enigma.GeoPosition
                                        || enigmaForWriting.CustomerCode.Value != device.Enigma.CustomerCode.Value);

            PreparePendingOperation(DeviceOperationKind.K76_S, enigmaForWriting.PrimaryDataClientNumber.Value != device.Enigma.PrimaryDataClientNumber.Value
                                        || enigmaForWriting.SMSMainClientNumber.Value != device.Enigma.SMSMainClientNumber.Value
                                        || enigmaForWriting.SMSPostcardsClientNumber.Value != device.Enigma.SMSPostcardsClientNumber.Value
                                        || enigmaForWriting.SMSAlarmsClientNumber.Value != device.Enigma.SMSAlarmsClientNumber.Value);

            PreparePendingOperation(DeviceOperationKind.K75_S, enigmaForWriting.PrimaryGprsAddress.Value != device.Enigma.PrimaryGprsAddress.Value
                                                               || valuesForWriting.Apn.Value != device.Apn.Value
                                                               || valuesForWriting.Username.Value != device.Username.Value
                                                               || valuesForWriting.Password.Value != device.Password.Value);


            PreparePendingOperationsFor0x77Structure();
            PreparePendingOperationsForChannels();
        }

        private void PreparePendingOperationsForChannels()
        {
            IDeviceReadingData valuesForWriting = Activity.ValuesForWriting;
            IEnigmaDeviceValues enigmaForReading = Activity.Device.Enigma;
            IEnigmaDeviceValues enigmaForWriting = valuesForWriting.Enigma;

            if (!enigmaForReading.Channel1Configuration.IsValid
                && !enigmaForReading.Channel2Configuration.IsValid
                && !enigmaForReading.Channel3Configuration.IsValid
                && !enigmaForReading.Channel4Configuration.IsValid
                && !enigmaForReading.Channel5Configuration.IsValid
                && !enigmaForReading.Channel6Configuration.IsValid
                && !enigmaForReading.Channel7Configuration.IsValid
                && !enigmaForReading.Channel8Configuration.IsValid
                && !enigmaForReading.Channel9Configuration.IsValid
                && !enigmaForReading.Channel10Configuration.IsValid
                && !enigmaForReading.Channel11Configuration.IsValid
                && !enigmaForReading.Channel12Configuration.IsValid)
                throw new UnableToWriteDeviceWhenNotCorrectlyReadException();

            if (enigmaForWriting.Channel1Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K63_S, enigmaForWriting.Channel1Configuration.Value != enigmaForReading.Channel1Configuration.Value);

            if (enigmaForWriting.Channel2Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K64_S, enigmaForWriting.Channel2Configuration.Value != enigmaForReading.Channel2Configuration.Value);

            if (enigmaForWriting.Channel3Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K65_S, enigmaForWriting.Channel3Configuration.Value != enigmaForReading.Channel3Configuration.Value);

            if (enigmaForWriting.Channel4Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K66_S, enigmaForWriting.Channel4Configuration.Value != enigmaForReading.Channel4Configuration.Value);

            if (enigmaForWriting.Channel5Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K67_S, enigmaForWriting.Channel5Configuration.Value != enigmaForReading.Channel5Configuration.Value);

            if (enigmaForWriting.Channel6Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K68_S, enigmaForWriting.Channel6Configuration.Value != enigmaForReading.Channel6Configuration.Value);

            if (enigmaForWriting.Channel7Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K69_S, enigmaForWriting.Channel7Configuration.Value != enigmaForReading.Channel7Configuration.Value);

            if (enigmaForWriting.Channel8Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K6A_S, enigmaForWriting.Channel8Configuration.Value != enigmaForReading.Channel8Configuration.Value);

            if (enigmaForWriting.Channel9Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K6B_S, enigmaForWriting.Channel9Configuration.Value != enigmaForReading.Channel9Configuration.Value);

            if (enigmaForWriting.Channel10Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K6C_S, enigmaForWriting.Channel10Configuration.Value != enigmaForReading.Channel10Configuration.Value);

            if (enigmaForWriting.Channel11Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K6D_S, enigmaForWriting.Channel11Configuration.Value != enigmaForReading.Channel11Configuration.Value);

            if (enigmaForWriting.Channel12Configuration.IsValid)
                PreparePendingOperation(DeviceOperationKind.K6E_S, enigmaForWriting.Channel12Configuration.Value != enigmaForReading.Channel12Configuration.Value);
        }

        private void PreparePendingOperationsFor0x77Structure()
        {
            IDeviceReadingData valuesForWriting = Activity.ValuesForWriting;
            IEnigmaDeviceValues enigmaForReading = Activity.Device.Enigma;
            IEnigmaDeviceValues enigmaForWriting = valuesForWriting.Enigma;
            IDevice device = Activity.Device;

            if (!enigmaForReading.RawReadModemConfiguration.IsValid)
                throw new UnableToWriteDeviceWhenNotCorrectlyReadException();


            enigmaForWriting.IsResetModemPowerOnCurrentCount.SetValue(true);

            PreparePendingOperation(DeviceOperationKind.K77_S, true);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
