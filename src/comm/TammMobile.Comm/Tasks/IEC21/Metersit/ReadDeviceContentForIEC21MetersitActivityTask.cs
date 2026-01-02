using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.Tasks.IEC21;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.UIHelpers;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class ReadDeviceContentForIEC21MetersitActivityTask : DeviceActivityTaskForIEC21
    {
        public ReadDeviceContentForIEC21MetersitActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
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

                await Adapter
                    .ConnectAsync(Adapter.Device.Model.User0Password, Adapter.Device.Model.User0PasswordTypeId,
                                    withAuthentication: true, CancellationToken)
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
        }

        protected override void PreparePendingOperations()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SRN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.APN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.FWV_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PDR_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CLO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DST_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.STA_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DCO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CVL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SVL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CAS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.LBE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TVB_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.TVA_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CAL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PS1_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.CHP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.MRF_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PPP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.SAC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PLM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.PIN_G);

            if (SoftwareFeaturesHelper.IsTotalizersReadingsAuthorized(Adapter.User, Adapter.SoftwareOptions))
            {
                var ope = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.T69_G);

                if (ope is not null)
                {
                    Adapter.Device.Historical.LastDailyTotalizersSearchResult.Clear();
                    var today = DateTime.Today;

                    Adapter.Device.Historical.LastDailyTotalizersSearchResult.SearchCriteria.From = new DateTime(today.Year, today.Month, 1);
                    Adapter.Device.Historical.LastDailyTotalizersSearchResult.SearchCriteria.To = new DateTime(today.Year, today.Month, 1, 23, 59, 59);

                    Activity.ValuesForWriting.IsTotalizersReadingsToBeDownloaded.SetValue(true);
                }
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}