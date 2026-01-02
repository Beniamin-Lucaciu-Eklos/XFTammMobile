using System.Collections.Generic;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Types.Historical;
using TammMobile.Comm.Shared;
using TammMobile.Comm.Shared.Events;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Comm.Shared.Historical.Enrolling;
using TammMobile.Comm.Shared.Historical.Traces;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Historical.Enrolling;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Tasks.Historical
{
    public static class HistoricalExtensions
    {
        public static bool IsUShortSearchApplicable<TCapture, TCaptureObjectsSearch>(this TCaptureObjectsSearch searchSession)
            where TCapture : CaptureObject, new()
            where TCaptureObjectsSearch : DlmsCaptureObjectsSearch<ushort, TCapture>, new()
        {
            return searchSession.ToIndex >= 0 && searchSession.Results is not null && searchSession.Results.Count > 0;
        }

        public static bool IsUIntSearchApplicable<TCapture, TCaptureObjectsSearch>(this TCaptureObjectsSearch searchSession)
            where TCapture : CaptureObject, new()
            where TCaptureObjectsSearch : DlmsCaptureObjectsSearch<uint, TCapture>, new()
        {
            return searchSession.ToIndex >= 0 && searchSession.Results is not null && searchSession.Results.Count > 0;
        }

        public static void BuildEventsOutcome<TCaptureObject>(this DeviceEventsSearchResult results,
                                                                string hesProtocolCode,
                                                                MdmDeviceEventQueue queue,
                                                                List<TCaptureObject> collectedItems)
            where TCaptureObject : EventCaptureObject
        {
            results.Data.Clear();

            var orderedItems = collectedItems.ApplyDescendingOrderByTimestamp();

            List<DeviceEvent> outcome = orderedItems.Map(hesProtocolCode, queue);

            results.Data.AddRange(outcome);
        }

        public static void BuildHourlyMeasureOutcome<TCaptureObject>(this DeviceMeasuresSearchResult results,
                                                                        IDeviceModel deviceModel,
                                                                        List<TCaptureObject> collectedItems)
            where TCaptureObject : HourlyTraceCaptureObjects
        {
            results.Data.Clear();

            var orderedItems = collectedItems.ApplyDescendingOrderByTimestamp();

            List<DeviceMeasure> outcome = orderedItems.MapToHourlyTraces(deviceModel);

            results.Data.AddRange(outcome);
        }

        public static void BuildDailyMeasureOutcome<TCaptureObject>(this DeviceMeasuresSearchResult results,
                                                                    IDeviceModel deviceModel,
                                                                    List<TCaptureObject> collectedItems)
            where TCaptureObject : DailyLoadProfileCaptureObjects
        {
            results.Data.Clear();

            var orderedItems = collectedItems.ApplyDescendingOrderByTimestamp();

            List<DeviceMeasure> outcome = orderedItems.MapToDailyTotalizers(deviceModel);

            results.Data.AddRange(outcome);
        }

        public static void BuildDailyMeasureVmVmeOutcome<TCaptureObject>(this DeviceMeasuresSearchResult results,
                                                                         IDeviceModel deviceModel,
                                                                         List<TCaptureObject> collectedItems)
            where TCaptureObject : DailyLoadProfileCaptureObjects
        {
            results.Data.Clear();

            var orderedItems = collectedItems.ApplyDescendingOrderByTimestamp();

            List<DeviceMeasure> outcome = orderedItems.MapToDailyVmVmeTotalizers(deviceModel);

            results.Data.AddRange(outcome);
        }

        public static void BuildEnrollingDevicesOutcome<TCaptureObject>(this DeviceDetectionSearchResult results, List<TCaptureObject> collectedItems)
            where TCaptureObject : EnrollingCaptureObject
        {
            results.Data.Clear();

            var orderedItems = collectedItems.ApplyDescendingOrderByTimestamp();

            List<DeviceDetection> outcome = orderedItems.MapToDeviceDetected();

            results.Data.AddRange(outcome);
        }
    }
}
