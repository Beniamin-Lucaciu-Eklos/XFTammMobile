using System;
using System.Threading.Tasks;
using TammMobile.Comm.Ctr;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Ctr;

public class ReadDeviceContentForCtrActivityTask : DeviceActivityTaskForCtr
{
    public ReadDeviceContentForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
        : base(adapter, activity)
    {
    }

    protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
    {
        try
        {
            Activity.CurrentSequence.RemoveAll();

            if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                throw new TaskCanceledException();

            await Adapter.ConnectAsync(DeviceAssociationKind.Public,
                                        Adapter.Device.CommSessionData.CurrentBaudRate,
                                        CtrSettings.DefaultStopBits,
                                        CtrSettings.DefaultOpenTimeout,
                                        CtrSettings.DefaultResponseTimeout,
                                        CtrSettings.DefaultCloseTimeout,
                                        CtrSettings.DefaultRetries,
                                        false,
                                        CancellationToken)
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

        valuesForReading.VB.UnitMeasure = UnitMeasure.SMc;
        valuesForReading.VE.UnitMeasure = UnitMeasure.SMc;
        valuesForReading.VM.UnitMeasure = UnitMeasure.Mc;
        valuesForReading.QB.UnitMeasure = UnitMeasure.Mc;
        valuesForReading.QM.UnitMeasure = UnitMeasure.Mc;
    }

    protected override void PreparePendingOperations()
    {
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PDR_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SRN_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SRC_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.ICC_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TEL_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.GAS_G); //prima del risveglio perchè serve per determinare l'ora di risveglio
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.APN_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CAL_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PIN_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.RCR_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.GDI_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.BTR_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CLO_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DCO_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DIS_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DST_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.FWV_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.GSM_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.STA_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TVB_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TVA_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TVM_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LBM_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.QMI_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.QMH_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.QBI_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.QBH_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PRI_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PRH_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TEI_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TEH_G);
        //Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CLA_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DAN_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PIV_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PGV_G);
        Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SVL_G);
    }

    protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
}