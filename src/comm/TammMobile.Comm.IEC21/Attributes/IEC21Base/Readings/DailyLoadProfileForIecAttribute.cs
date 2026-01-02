using System.Collections.Generic;
using TammMobile.Comm.Shared;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Historical;

//TMBL [DailyLoadProfile] done
public abstract class DailyLoadProfileForIecAttribute<TCapture> : IEC21TMDeviceField<List<TCapture>>
    where TCapture : DailyLoadProfileCaptureObjects, new()
{
    public bool MustSaveOnDeviceValues { get; set; }

    protected DailyLoadProfileForIecAttribute(string register, string registerArgument, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
        : base(register, registerArgument, registersCount, device, modelParams)
    {
        MustSaveOnDeviceValues = true;
    }

    protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
    {
        base.OnAcknowledgeReading(valuesForReading);

        if (MustSaveOnDeviceValues)
        {
            Value.AcknowledgeTotalizersReadings(valuesForReading);
        }
    }

    public override List<TCapture> Value { get; protected set; }
}
