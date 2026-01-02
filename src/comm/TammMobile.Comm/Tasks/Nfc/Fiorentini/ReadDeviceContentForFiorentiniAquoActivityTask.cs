using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Tasks.Nfc.Fiorentini
{
    public class ReadDeviceContentForFiorentiniAquoActivityTask : DeviceActivityTaskForNfc
    {
        public ReadDeviceContentForFiorentiniAquoActivityTask(FiorentiniNfcDeviceAdapter adapter, IDeviceActivity activity) : base(adapter, activity) 
        { 
        }

        protected override void PreparePendingOperations()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SRN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.Q3_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.FWV_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DV_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CLO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.VGI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LEC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LEE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.BRS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.OVE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CVL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.IFE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.BTE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TAE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TAE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.ICE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.ZCE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.RIE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.WT_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LCO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.WCO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CVL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PLM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.APN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SAC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.NCS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.WCS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.NBC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.RMI_G);
        }
    }
}
