using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.IEC21.Attributes.IEC62056.Readings;
using TammMobile.Comm.IEC21.Attributes.LandisGyrIec;
using TammMobile.Comm.IEC21.Attributes.Siemens;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21
{
    public class ReadDeviceContentForIEC21GMEReadoutActivityTask : DeviceActivityTaskForIEC21
    {
        public ReadDeviceContentForIEC21GMEReadoutActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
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

                //Current values are extracted from readout
                var readOut = await Adapter.ReadOutAsync(CancellationToken).ConfigureAwait(false);
                if (!readOut.IsSuccess)
                    throw readOut.Exception;

                DeviceSearchCriteria<DateTime> searchCriteria = new DeviceSearchCriteria<DateTime>();

                IEC62056MonthlyLoadProfileAttribute attribute;

                if (Adapter.Device.Model.Kind == DeviceModelKind.LandisGyrZmdIec)
                    attribute = new CurrentValuesForLandisGyrIecAttribute(searchCriteria, Activity.Device);
                else if (Adapter.Device.Model.Kind == DeviceModelKind.Siemens7E)
                    attribute = new CurrentValuesForSiemensAttribute(searchCriteria, Activity.Device);
                else
                {
                    throw new NotImplementedException();
                }
                attribute.AcquireValue(new string[] { readOut.Outcome });

                if (!attribute.IsValid)
                {
                    throw attribute.ValueException;
                }
                attribute.AcknowledgeReading(Activity.Device, null);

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
            //valuesForReading.ApparentEnergyImport.UnitMeasure = Core.UnitMeasure.VAh;
            //valuesForReading.ApparentEnergyExport.UnitMeasure = Core.UnitMeasure.VAh;
            //valuesForReading.ReactiveEnergyImport.UnitMeasure = Core.UnitMeasure.varh;
            //valuesForReading.ReactiveEnergyExport.UnitMeasure = Core.UnitMeasure.varh;
            //valuesForReading.ActiveEnergyImportL1.UnitMeasure = Core.UnitMeasure.Wh;
            //valuesForReading.ActiveEnergyImportL2.UnitMeasure = Core.UnitMeasure.Wh;
            //valuesForReading.ActiveEnergyImportL3.UnitMeasure = Core.UnitMeasure.Wh;
            //valuesForReading.ActiveEnergyExportL1.UnitMeasure = Core.UnitMeasure.Wh;
            //valuesForReading.ActiveEnergyExportL2.UnitMeasure = Core.UnitMeasure.Wh;
            //valuesForReading.ActiveEnergyExportL3.UnitMeasure = Core.UnitMeasure.Wh;

            //VGI
            //valuesForReading.InstantaneousCurrentL1.UnitMeasure = Core.UnitMeasure.A;
            //valuesForReading.InstantaneousCurrentL2.UnitMeasure = Core.UnitMeasure.A;
            //valuesForReading.InstantaneousCurrentL3.UnitMeasure = Core.UnitMeasure.A;
            //valuesForReading.InstantaneousVoltageL1.UnitMeasure = Core.UnitMeasure.V;
            //valuesForReading.InstantaneousVoltageL2.UnitMeasure = Core.UnitMeasure.V;
            //valuesForReading.InstantaneousVoltageL3.UnitMeasure = Core.UnitMeasure.V;
            //valuesForReading.InstantaneousPowerFactorL1.UnitMeasure = Core.UnitMeasure.Undefined;
            //valuesForReading.InstantaneousPowerFactorL2.UnitMeasure = Core.UnitMeasure.Undefined;
            //valuesForReading.InstantaneousPowerFactorL3.UnitMeasure = Core.UnitMeasure.Undefined;
            //valuesForReading.InstantaneousPowerFactor.UnitMeasure = Core.UnitMeasure.Undefined;
            //valuesForReading.InstantaneousVoltageDisplacementAngleL3L1.UnitMeasure = Core.UnitMeasure.deg;
            //valuesForReading.InstantaneousVoltageDisplacementAngleL3L2.UnitMeasure = Core.UnitMeasure.deg;
            //valuesForReading.InstantaneousVoltageDisplacementAngleL2L1.UnitMeasure = Core.UnitMeasure.deg;
            //valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL1.UnitMeasure = Core.UnitMeasure.deg;
            //valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL2.UnitMeasure = Core.UnitMeasure.deg;
            //valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL3.UnitMeasure = Core.UnitMeasure.deg;
        }

        protected override void PreparePendingOperations()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SRN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CLO_G);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
