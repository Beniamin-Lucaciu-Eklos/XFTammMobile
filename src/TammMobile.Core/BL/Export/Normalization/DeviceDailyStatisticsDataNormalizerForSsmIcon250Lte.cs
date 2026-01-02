using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Devices;

namespace TammMobile.Core.BL.Export.Normalization
{
    public class DeviceDailyStatisticsDataNormalizerForSsmIcon250Lte : DeviceDataNormalizer<DeviceMeasure, DeviceMeasureStatisticsSearchResultDescriptor>
    {
        public override List<DeviceMeasureStatisticsSearchResultDescriptor> Normalize(List<DeviceMeasure> samples)
        {
            var outcome = new List<DeviceMeasureStatisticsSearchResultDescriptor>();

            var managedSamples = samples.Where(x => x.SamplingKind == DeviceMeasureSamplingKind.Daily).ToList();

            var statistics = managedSamples.BuildStatisticsForGasService();
            outcome.AddRange(statistics);

            foreach (var item in outcome)
                item.FillFromContext(Context);

            return outcome;
        }
    }
}
