using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Shared.Historical;

public abstract class CaptureObjectsSearchEx<TIndex, TCapture>
    where TCapture : CaptureObject, new()
{
    public CaptureObjectsSearchEx()
    {
        Results = new List<TCapture>();
    }

    public TIndex FromIndex { get; set; }

    public TIndex ToIndex { get; set; }

    public List<TCapture> Results { get; private set; }

    public bool HasResults => Results.Count > 0;

    public abstract void SetData(object[] resultContent, double scaler, ITrnLogger logger);

    protected virtual TCapture ParseResult(object[] result, ITrnLogger logger)
    {
        var captureObject = new TCapture();
        captureObject.SetData(result, Scaler, logger);
        return captureObject;
    }

    protected double Scaler { get; set; }
}