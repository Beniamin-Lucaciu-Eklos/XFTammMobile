using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Devices;

namespace TammMobile.Core.BL.Export.Normalization
{
    public class DeviceDailyTotalizerAndDiagnosticsDataNormalizerForSsmIcon250Lte : DeviceDataNormalizer<DeviceMeasure, DeviceTotalizersSearchResultDescriptor>
    {
        public override List<DeviceTotalizersSearchResultDescriptor> Normalize(List<DeviceMeasure> samples)
        {
            var outcome = new List<DeviceTotalizersSearchResultDescriptor>();

            var managedTotalizers = samples.Where(x => x.SamplingKind == DeviceMeasureSamplingKind.Daily).ToList();

            var totalizers = managedTotalizers.BuildTotalizersAndDiagnosticsForFiorentiniSsmIcon250LteGasService();
            outcome.AddRange(totalizers);

            foreach (var item in outcome)
                item.FillFromContext(Context);

            return outcome;
        }
    }
}
