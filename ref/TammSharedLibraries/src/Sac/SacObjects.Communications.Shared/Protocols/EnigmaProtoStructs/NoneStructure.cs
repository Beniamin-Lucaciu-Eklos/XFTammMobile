using SharedDataStore;
using System.IO;

namespace SACObjects.Communications.Protocols
{
    public class NoneStructure : EnigmaStructure
    {
        //Parametri per la scrittura

        //Parametri di lettura

        public NoneStructure(EnigmaDeviceType devType) : base(EnigmaStructID.None, devType) { }

        public override void ReadFrom(Stream src)
        {
        }

        public override void WriteTo(Stream dst)
        {
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {

        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
    }
}

