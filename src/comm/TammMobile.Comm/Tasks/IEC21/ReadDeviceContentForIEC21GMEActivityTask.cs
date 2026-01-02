using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21
{
    public class ReadDeviceContentForIEC21GMEActivityTask : DeviceActivityTaskForIEC21
    {
        public ReadDeviceContentForIEC21GMEActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                {
                    throw new TaskCanceledException();
                }

                await Adapter.ConnectAsync(Activity.Device.Keys.User0Password, Activity.Device.Keys.User0PasswordTypeId, false, CancellationToken)
                    .ConfigureAwait(false);

                PrepareDefaultValues();
                PreparePendingOperations();
                await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

                return new TrnTaskOutcome<Exception>(ex);
            }
        }

        protected override void PrepareDefaultValues()
        {
            IDeviceValues valuesForReading = Activity.Device;

            //TEN
            valuesForReading.ImportedActiveEnergyTotalizer.UnitMeasure = Core.UnitMeasure.Wh;
            valuesForReading.ExportedActiveEnergyTotalizer.UnitMeasure = Core.UnitMeasure.Wh;
            valuesForReading.ImportedReactiveInductiveEnergyTotalizer.UnitMeasure = Core.UnitMeasure.varh;
            valuesForReading.ImportedReactiveCapacitiveEnergyTotalizer.UnitMeasure = Core.UnitMeasure.varh;
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.UnitMeasure = Core.UnitMeasure.varh;
            valuesForReading.ExportedReactiveCapacitiveEnergyTotalizer.UnitMeasure = Core.UnitMeasure.varh;
            valuesForReading.ImportedActivePeakPower.UnitMeasure = Core.UnitMeasure.W;
            valuesForReading.ExportedActivePeakPower.UnitMeasure = Core.UnitMeasure.W;
            valuesForReading.ImportedApparentEnergyTotalizer.UnitMeasure = Core.UnitMeasure.VAh;
            valuesForReading.ExportedApparentEnergyTotalizer.UnitMeasure = Core.UnitMeasure.VAh;
            valuesForReading.ImportedReactiveEnergyTotalizer.UnitMeasure = Core.UnitMeasure.varh;
            valuesForReading.ExportedReactiveEnergyTotalizer.UnitMeasure = Core.UnitMeasure.varh;
            valuesForReading.ImportedActiveEnergyL1Totalizer.UnitMeasure = Core.UnitMeasure.Wh;
            valuesForReading.ImportedActiveEnergyL2Totalizer.UnitMeasure = Core.UnitMeasure.Wh;
            valuesForReading.ImportedActiveEnergyL3Totalizer.UnitMeasure = Core.UnitMeasure.Wh;
            valuesForReading.ExportedActiveEnergyL1Totalizer.UnitMeasure = Core.UnitMeasure.Wh;
            valuesForReading.ExportedActiveEnergyL2Totalizer.UnitMeasure = Core.UnitMeasure.Wh;
            valuesForReading.ExportedActiveEnergyL3Totalizer.UnitMeasure = Core.UnitMeasure.Wh;

            //VGI
            valuesForReading.InstantaneousCurrentL1.UnitMeasure = Core.UnitMeasure.A;
            valuesForReading.InstantaneousCurrentL2.UnitMeasure = Core.UnitMeasure.A;
            valuesForReading.InstantaneousCurrentL3.UnitMeasure = Core.UnitMeasure.A;
            valuesForReading.InstantaneousVoltageL1.UnitMeasure = Core.UnitMeasure.V;
            valuesForReading.InstantaneousVoltageL2.UnitMeasure = Core.UnitMeasure.V;
            valuesForReading.InstantaneousVoltageL3.UnitMeasure = Core.UnitMeasure.V;
            valuesForReading.InstantaneousPowerFactorL1.UnitMeasure = Core.UnitMeasure.Undefined;
            valuesForReading.InstantaneousPowerFactorL2.UnitMeasure = Core.UnitMeasure.Undefined;
            valuesForReading.InstantaneousPowerFactorL3.UnitMeasure = Core.UnitMeasure.Undefined;
            valuesForReading.InstantaneousPowerFactor.UnitMeasure = Core.UnitMeasure.Undefined;
            valuesForReading.InstantaneousVoltageDisplacementAngleL3L1.UnitMeasure = Core.UnitMeasure.deg;
            valuesForReading.InstantaneousVoltageDisplacementAngleL3L2.UnitMeasure = Core.UnitMeasure.deg;
            valuesForReading.InstantaneousVoltageDisplacementAngleL2L1.UnitMeasure = Core.UnitMeasure.deg;
            valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL1.UnitMeasure = Core.UnitMeasure.deg;
            valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL2.UnitMeasure = Core.UnitMeasure.deg;
            valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL3.UnitMeasure = Core.UnitMeasure.deg;
        }

        protected override void PreparePendingOperations()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SRN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SCI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CLO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.APN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PIN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PPP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SCL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TEN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.VGI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LPS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LBE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SPS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.FWV_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SAC_G);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
