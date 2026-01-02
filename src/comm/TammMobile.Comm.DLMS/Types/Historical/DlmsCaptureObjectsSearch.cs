using TammMobile.Comm.Shared.Historical;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Dlms.Types.Historical
{
    public abstract class DlmsCaptureObjectsSearch<TIndex, TCapture> : CaptureObjectsSearchEx<TIndex, TCapture>
        where TCapture : CaptureObject, new()
    {
        public override void SetData(object[] resultContent, double scaler, ITrnLogger logger)
        {
            Scaler = scaler;

            Results.Clear();

            Tsm.Dlms.Type.DlmsData[] dlmsData = ((object)resultContent) as Tsm.Dlms.Type.DlmsData[];

            if (dlmsData is not null)
            {
                foreach (Tsm.Dlms.Type.DlmsStruct obj in dlmsData)
                {
                    Results.Add(ParseResult(obj.Value, logger));
                }
            }
        }
    }
}