using TammMobile.Contracts;
using System;

namespace TammMobile.Contracts.Devices.Readings.Trace
{
    public abstract class MeterTraceBase
    {
        public byte Channel { get; set; }
        public DateTime DataRif { get; set; }
        public DateTime DataS { get; set; }
        public bool OraEstiva { get; set; }
        public bool ShiftAttivo { get; set; }
        public byte OFG { get; set; }
        public ushort Diag { get; set; }
        public ushort NEventi { get; set; }
        public byte Period { get; set; }   // vedere eventuale enum
        public OutType Grandezza { get; set; }
        public double ValoreTot { get; set; }
        public DeviceReadingValidity CheckTot { get; set; }
        public byte FasciaTot { get; set; }
        public double[] Valori { get; set; }
        public DeviceReadingValidity[] Check { get; set; }
        public byte[] Fascia { get; set; }
        public UnitMeasures UnitMeasure { get; set; }
    }
}
