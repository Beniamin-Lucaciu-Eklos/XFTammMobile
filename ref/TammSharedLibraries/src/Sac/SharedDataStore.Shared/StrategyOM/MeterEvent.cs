using ProtoBuf;
using System;
using System.Collections.Generic;

namespace SharedDataStore
{
    [ProtoContract(ImplicitFields = ImplicitFields.AllPublic)]
    public class MeterEvent : IEquatable<MeterEvent>
    {
        public DateTime DataEvento {get; set;}
        public byte OperatoreEvento { get; set; }
        public byte ProfiloEvento { get; set; }
        public uint ProgressivoEvento { get; set; }
        public string HexEvento { get; set; }
        public int? GlobalID { get; set; }          //TODO: Trasformare in int quando il campo diventa not null
        public string Descrizione { get; set; }
        public string InfoAggiuntive1 { get; set; }
        public string InfoAggiuntive2 { get; set; }
        public EventStartEnd InizioFine {get; set;}
        public int SourceQueue { get; set; }
        public bool ExcludeFromCodeve { get; set; }

        public bool Equals(MeterEvent other)        //Metodo inserito per distinguere due eventi diversi
        {
            if (this.ProgressivoEvento == other.ProgressivoEvento && this.DataEvento == other.DataEvento && this.HexEvento == other.HexEvento)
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

        public bool Equals(MeterEvent x, MeterEvent y)
        {
            return x.ProgressivoEvento == y.ProgressivoEvento && x.DataEvento == y.DataEvento && x.HexEvento == y.HexEvento;
        }


        public int GetHashCode(MeterEvent obj)
        {
            if (Object.ReferenceEquals(obj, null))
                return 0;                         //Check whether the object is null
            uint hCode = obj.ProgressivoEvento ^ (uint)obj.DataEvento.Ticks ^ obj.HexEvento[0];
            return hCode.GetHashCode();
        }
    }
}
