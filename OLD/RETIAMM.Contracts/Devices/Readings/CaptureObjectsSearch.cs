using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public abstract class CaptureObjectsSearch<TIndex, TCapture> 
        where TIndex : struct 
        where TCapture : CaptureObjects
    {
        public CaptureObjectsSearch()
        {
            Results = new List<TCapture>();
        }

        public TIndex FromIndex { get; set; }
        public TIndex ToIndex { get; set; }
        public List<TCapture> Results { get; private set; }
        public abstract bool HasResults { get; }

        public void SetResultCaptureObjects(object[] resultContent)
        {
            Results.Clear();

            if (resultContent != null && resultContent.Length > 0)
            {
                foreach (object[] objects in resultContent)
                {
                    Results.Add(ParseResult(objects));
                }
            }
        }

        protected abstract TCapture ParseResult(object[] result);
    }
}