using TammMobile.Comm.Dlms.Types.Historical;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;

public abstract class DailyLoadProfileUIntCaptureObjectsForDlmsAttribute<TCapture, TCaptureSearch>
                        : DailyLoadProfileCaptureObjectsForDlmsAttribute<uint, TCapture, TCaptureSearch>
    where TCapture : DailyLoadProfileCaptureObjects, new()
    where TCaptureSearch : DlmsCaptureObjectsSearch<uint, TCapture>, new()
{
    protected DailyLoadProfileUIntCaptureObjectsForDlmsAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
        : base(obis, classId, id, device, microOpeParam, modelParams)
    {
    }

    protected override TCaptureSearch OnSetSearchCriteriaValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
    {
        var searchCriteria = new TCaptureSearch();

        searchCriteria.FromIndex = valuesForWriting.Historical.LastDailyTotalizersSearchResult.SearchCriteria.From.Value.ToUnixSeconds();
        searchCriteria.ToIndex = valuesForWriting.Historical.LastDailyTotalizersSearchResult.SearchCriteria.To.Value.ToUnixSeconds();

        return searchCriteria;
    }
}