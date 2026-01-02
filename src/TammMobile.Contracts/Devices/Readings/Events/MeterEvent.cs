using System;
using System.Collections.Generic;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public class MeterEvent : IEquatable<MeterEvent>
    {
        public DateTime DataEvento { get; set; }
        public byte OperatoreEvento { get; set; }
        public byte ProfiloEvento { get; set; }
        public uint ProgressivoEvento { get; set; }
        public string HexEvento { get; set; }
        public int? GlobalID { get; set; }          //TODO: Trasformare in int quando il campo diventa not null
        public string Descrizione { get; set; }
        public string InfoAggiuntive1 { get; set; }
        public string InfoAggiuntive2 { get; set; }
        public EventStartEnd InizioFine { get; set; }
        public byte IdLinea { get; set; }
        public int SourceQueue { get; set; }

        public bool Equals(MeterEvent other)        //Metodo inserito per distinguere due eventi diversi
        {
            if (this.ProgressivoEvento == other.ProgressivoEvento && this.DataEvento == other.DataEvento && this.HexEvento == other.HexEvento && this.IdLinea == other.IdLinea)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }

    public class MeterEventEqualityComparer : IEqualityComparer<MeterEvent>
    {

        public bool Equals(MeterEvent me1, MeterEvent me2)
        {
            return (me1.ProgressivoEvento == me2.ProgressivoEvento && me1.DataEvento == me2.DataEvento && me1.HexEvento == me2.HexEvento && me1.IdLinea == me2.IdLinea);
        }


        public int GetHashCode(MeterEvent me)
        {
            uint hCode = me.ProgressivoEvento ^ (uint)me.DataEvento.Ticks ^ me.HexEvento[0];
            return hCode.GetHashCode();
        }
    }
}
