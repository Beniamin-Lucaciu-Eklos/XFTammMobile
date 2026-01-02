using System;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Tasks.Dlms.UniTS;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Tasks.Dlms.Readings
{
    public abstract class DLMSHistoricalDataDownloadActivityTask : DeviceActivityTaskForDlms
    {
        public DLMSHistoricalDataDownloadActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        public static DLMSHistoricalDataDownloadActivityTask Create(DLMSDeviceAdapter adapter, IDeviceActivity activity)
        {
            if (activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS))
                return new HistoricalDataDownloadForMeterDLMSUniTSActivityTask(adapter, activity);

            else
                throw new NotImplementedException("Historical Data Download Sequence");
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
