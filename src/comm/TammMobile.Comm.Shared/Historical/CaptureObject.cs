using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Shared.Historical
{
    public abstract class CaptureObject
    {
        private List<object> _rawValues;

        public void SetData(IEnumerable<object> rawValues, double scaler, ITrnLogger logger)
        {
            _rawValues = new List<object>(rawValues);
            Scaler = scaler;

            try
            {
                IsValid = OnAcquireRawValues();
            }
            catch (Exception ex)
            {
                logger.WriteError(ex);
                IsValid = false;
            }
        }

        protected abstract bool OnAcquireRawValues();

        protected ITrnLogger Logger { get; }

        public uint UnixSeconds { get; set; }

        public DateTime LocalDateTime { get; set; }

        public IEnumerable<object> RawValues => _rawValues;

        public double Scaler { get; private set; }

        public bool IsValid { get; set; }
    }
}