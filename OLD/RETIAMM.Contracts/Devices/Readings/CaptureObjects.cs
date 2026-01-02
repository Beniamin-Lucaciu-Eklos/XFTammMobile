using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public abstract class CaptureObjects
    {
        public CaptureObjects()
        {
        }

        public CaptureObjects(object[] rawValues)
        {
            this.RawValues = rawValues;
        }

        protected abstract void OnAcquireRawValues();

        private object[] _rawValues;
        public object[] RawValues
        {
            get { return _rawValues; }
            set
            {
                _rawValues = value;
                OnAcquireRawValues();
            }
        }
    }
}