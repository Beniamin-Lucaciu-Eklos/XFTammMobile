using System.Collections.Generic;
using TammMobile.Comm.Dlms.Types.Historical;
using TammMobile.Comm.Shared;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;

//TMBL [DailyLoadProfile]
public abstract class DailyLoadProfileCaptureObjectsForDlmsAttribute<TIndex, TCapture, TCaptureSearch>
                        : DLMSAttribute<TCaptureSearch>
    where TIndex : struct
    where TCapture : DailyLoadProfileCaptureObjects, new()
    where TCaptureSearch : DlmsCaptureObjectsSearch<TIndex, TCapture>, new()
{
    public bool MustSaveOnDeviceValues { get; set; }

    protected DailyLoadProfileCaptureObjectsForDlmsAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
        : base(obis, classId, id, device, microOpeParam, modelParams)
    {
        ReadMode = TammDeviceFieldReadMode.Selector;
        WriteMode = TammDeviceFieldWriteMode.None;
        Value = new TCaptureSearch();
        MustSaveOnDeviceValues = true;
    }

    protected override void OnAcquireValue(object value)
    {
        Value.SetData((object[])value, Device.Model.DefaultScaler, Device.Logger);
    }

    public sealed override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
    {
        if (MustSaveOnDeviceValues)
        {
            base.SetValue(valuesForReading, valuesForWriting);

            var searchCriteria = OnSetSearchCriteriaValue(valuesForReading, valuesForWriting);

            SetValue(searchCriteria);
        }
    }

    protected abstract TCaptureSearch OnSetSearchCriteriaValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting);

    protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
    {
        base.OnAcknowledgeReading(valuesForReading);

        if (MustSaveOnDeviceValues)
        {
            Value.Results.AcknowledgeTotalizersReadings(valuesForReading);
        }
    }

    public DeviceMeasuresSearchResult GetSearchResult() => BuildResult();

    protected virtual DeviceMeasuresSearchResult BuildResult()
    {
        var result = new DeviceMeasuresSearchResult();

        List<DeviceMeasure> data = Value.Results.MapToDailyTotalizers(Device.Model);

        result.Data.AddRange(data);

        return result;
    }

    public override TCaptureSearch Value { get; protected set; }
}
