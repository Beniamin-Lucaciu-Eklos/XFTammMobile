using TammMobile.Common;
using TammMobile.Common.Extensions;



using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using TammMobile.Common.Apm;
using TammMobile.Comm.Enigma;
using TammMobile.Comm.Enigma.Layers;

namespace TammMobile.Comm.Tasks.Enigma
{
    public class AdvancedSettingsForEnigmaActivityTask : TMDeviceActivityTaskBaseForEnigma<Exception>
    {
        public AdvancedSettingsForEnigmaActivityTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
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
            IDevice device = Activity.Device;
            
            bool isNeeded = valuesForWriting.Status.IsValid &&  (valuesForWriting.Status.Value != device.Status.Value);
            PreparePendingOperation(DeviceOperationKind.K21_A, isNeeded);

            PreparePendingOperationsForChannels();
        }

        private void PreparePendingOperationsForChannels()
        {
            IDevice device = Activity.Device;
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

            enigmaForWriting.Channel1Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel2Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel3Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel4Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel5Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel6Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel7Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel8Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel9Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel10Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel11Configuration.Value.StatisticLogEnabled = false;
            enigmaForWriting.Channel12Configuration.Value.StatisticLogEnabled = false;

            IDeviceOperation opeLogsSettings = PreparePendingOperation(DeviceOperationKind.LGI_S, true);
            bool isOpeLogsSettingsSupported = opeLogsSettings != null;
            if (isOpeLogsSettingsSupported)
            {
                bool isLogsSettingsApplicable = (device.Status.Value == DeviceStatus.Normal && !valuesForWriting.Status.IsValid) || valuesForWriting.Status.Value == DeviceStatus.Normal;
                if (!isLogsSettingsApplicable)
                {
                    opeLogsSettings.SetResultAsNotApplicable();
                }
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
