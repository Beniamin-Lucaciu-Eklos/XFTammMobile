using System.Collections.Generic;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Shared;

public static class DailyLoadProfileExtensions
{
    public static List<DeviceMeasure> MapToDailyTotalizers<TCapture>(this IEnumerable<TCapture> captureObjects, IDeviceModel deviceModel)
        where TCapture : DailyLoadProfileCaptureObjects
    {
        var measures = new List<DeviceMeasure>();

        if (captureObjects is not null)
        {
            UnitMeasure vbveUnitMeasure = deviceModel.MeasurementSystem == DeviceMeasurementSystem.International ? UnitMeasure.SMc : UnitMeasure.ccf;

            foreach (var captureObject in captureObjects)
            {
                var vb = new DeviceMeasureSample(DeviceMeasureKind.CompensatedVolume)
                {
                    Value = captureObject.VB,
                    UnitMeasure = vbveUnitMeasure,
                    Timestamp = captureObject.LocalDateTime,
                    Representation = DeviceMeasureRepresentation.Index,
                };

                var ve = new DeviceMeasureSample(DeviceMeasureKind.CompensatedVolumeInError)
                {
                    Value = captureObject.VE,
                    UnitMeasure = vbveUnitMeasure,
                    Timestamp = captureObject.LocalDateTime,
                    Representation = DeviceMeasureRepresentation.Index,
                };

                var measure = new DeviceMeasure()
                {
                    Timestamp = captureObject.LocalDateTime,
                    DataKind = DeviceDataKind.Totalizer,
                    SamplingKind = DeviceMeasureSamplingKind.Daily,
                    Diagnostics = captureObject.Diagnostics,
                    Statistics = captureObject.Statistics,
                };

                measure.Data.Add(vb);
                measure.Data.Add(ve);

                measures.Add(measure);
            }
        }

        return measures;
    }

    public static List<DeviceMeasure> MapToDailyVmVmeTotalizers<TCapture>(this IEnumerable<TCapture> captureObjects, IDeviceModel deviceModel)
        where TCapture : DailyLoadProfileCaptureObjects
    {
        var measures = new List<DeviceMeasure>();

        if (captureObjects is not null)
        {
            UnitMeasure vmvmeUnitMeasure = deviceModel.MeasurementSystem == DeviceMeasurementSystem.International ? UnitMeasure.Mc : UnitMeasure.cf;

            foreach (var captureObject in captureObjects)
            {
                var vm = new DeviceMeasureSample(DeviceMeasureKind.MeasuredVolume)
                {
                    Value = captureObject.VM,
                    UnitMeasure = vmvmeUnitMeasure,
                    Timestamp = captureObject.LocalDateTime,
                    Representation = DeviceMeasureRepresentation.Index,
                };

                var vme = new DeviceMeasureSample(DeviceMeasureKind.MeasuredVolumeInError)
                {
                    Value = captureObject.VME,
                    UnitMeasure = vmvmeUnitMeasure,
                    Timestamp = captureObject.LocalDateTime,
                    Representation = DeviceMeasureRepresentation.Index,
                };

                var measure = new DeviceMeasure()
                {
                    Timestamp = captureObject.LocalDateTime,
                    DataKind = DeviceDataKind.Totalizer,
                    SamplingKind = DeviceMeasureSamplingKind.Daily,
                    Diagnostics = captureObject.Diagnostics,
                    Statistics = captureObject.Statistics,
                };

                measure.Data.Add(vm);
                measure.Data.Add(vme);

                measures.Add(measure);
            }
        }

        return measures;
    }

    public static void AcknowledgeTotalizersReadings<TCapture>(this IEnumerable<TCapture> results, IDeviceValues valuesForReading)
        where TCapture : DailyLoadProfileCaptureObjects, new()
    {
        List<DeviceMeasure> data = results.MapToDailyTotalizers(valuesForReading.Model);
        valuesForReading.Historical.LastDailyTotalizersSearchResult.Data.AddRange(data);
        valuesForReading.Historical.DailyTotalizersSearchResult.Data.AddRange(data);
    }
}
