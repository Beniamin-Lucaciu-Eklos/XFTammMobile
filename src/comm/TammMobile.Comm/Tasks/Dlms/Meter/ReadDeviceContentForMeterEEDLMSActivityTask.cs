using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Maps;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Meter
{
    public class ReadDeviceContentForMeterEEDLMSActivityTask : DeviceActivityTaskForDlms
    {
        public ReadDeviceContentForMeterEEDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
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
            valuesForReading.ImportedActivePeakPower.UnitMeasure = Core.UnitMeasure.kW;
            valuesForReading.ExportedActivePeakPower.UnitMeasure = Core.UnitMeasure.kW;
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
            //TMBL [GME_CODE_REVIEW] [ShortName] read mapo from device if not already read
            if (Activity.Device.Model.SupportsShortName && !DLMSShortNameMap.Instance.ExistsMap(Activity.Device))
            {
                Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.MOC_G);
            }

            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SRN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.MPI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.GDI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CLO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TZO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DST_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SPS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.FWV_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SCL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TEN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.VGI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SMO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.APN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PPP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PIN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SAC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LPS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CAL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.INR_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LBE_G);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}