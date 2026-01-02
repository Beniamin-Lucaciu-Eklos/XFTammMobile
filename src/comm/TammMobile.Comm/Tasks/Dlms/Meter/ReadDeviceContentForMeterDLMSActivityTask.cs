using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Meter
{
    public class ReadDeviceContentForMeterDLMSActivityTask : DeviceActivityTaskForDlms
    {
        public ReadDeviceContentForMeterDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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
            ITMDevice valuesForReading = Activity.Device;

            valuesForReading.VB.UnitMeasure = UnitMeasure.SMc;
            valuesForReading.VE.UnitMeasure = UnitMeasure.SMc;
            valuesForReading.VM.UnitMeasure = UnitMeasure.Mc;
        }

        protected override void PreparePendingOperations()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SRN_G);
            IDeviceOperation pdrOpe = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PDR_G);
            if (pdrOpe is null)
                Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.MPI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.IMS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.APN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CHP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.BTR_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CAL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PS1_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CLO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DCO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DIS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TZO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DST_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.FWV_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.GAS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.GSM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TXP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.MRF_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PIN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PPP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LBM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LBE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SAC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CAS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.STA_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TVA_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TVB_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TVM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PGV_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SGC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TAT_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.VEP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SVL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CVL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.VCC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LTP_G);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}