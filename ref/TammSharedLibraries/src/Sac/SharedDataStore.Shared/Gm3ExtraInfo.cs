using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SharedDataStore
{
    #region ExtraInfo per protocollo GM3

    public class Gm3ExtraInfo : ExtraInfo
    {
        public List<DpTableValue> DpTableValueList;
        public List<ZdTableValue> ZdTableEventsList;
        public List<RegisteredSamplesGroup> RegisteredSamplesGroups;

        public string SerialNumber1;
        public string SerialNumber2;

        /// <summary>
        /// Dizionario che ha come chiave i SerialNumber dei meter associati all'add-on e come valori le liste dei RegisteredData che hanno mandato
        /// </summary>
        public Dictionary<string, List<MeasureDescriptor>> MeasureDescriptorsForDataRetention;

        /// <summary>
        /// Costruttore che inizializza liste e dizionari della classe
        /// </summary>
        public Gm3ExtraInfo()
        {
            DpTableValueList = new List<DpTableValue>();
            ZdTableEventsList = new List<ZdTableValue>();
            RegisteredSamplesGroups = new List<RegisteredSamplesGroup>();
            MeasureDescriptorsForDataRetention = new Dictionary<string, List<MeasureDescriptor>>();
        }

        /// <summary>
        /// Ritorna una stringa con tutta la DP Table popolata, formattabile XML
        /// </summary>
        public string DumpDPTableValues()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<DP_TABLE>");
            foreach (DpTableValue value in DpTableValueList)
            {
                sb.Append($"<{value}/>");
            }
            sb.Append("</DP_TABLE>");

            return sb.ToString();
        }


        /// <summary>
        /// Ritorna una stringa con tutta la ZD Table popolata, formattabile XML
        /// </summary>
        public string DumpZDTableValues()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<ZD_TABLE>");
            foreach (ZdTableValue value in ZdTableEventsList)
            {
                sb.Append($"<{value.ToString()}/>");
            }
            sb.Append("</ZD_TABLE>");

            return sb.ToString();
        }
    }

    #endregion ExtraInfo per protocollo GM3


    #region Descrittori della ZD Table

    /// <summary>
    /// Classe che descrive una riga della ZD Table (struttura)
    /// </summary>
    public class ZdTableEntry
    {
        public readonly byte Code;
        public readonly string Description;
        public readonly byte NumOfParams;
        public readonly List<ushort> ListOfParamsIndex;

        //TODO: Aggiungere come parametro la tabella DP di riferimento??
        public ZdTableEntry(byte code, string description, byte numOfParams, List<ushort> listOfParamsIndex)
        {
            Code = code;
            Description = description;
            NumOfParams = numOfParams;
            ListOfParamsIndex = listOfParamsIndex;
        }

        /// <summary>
        /// Ritorna una stringa in modo che sia possibile farne copia-incolla direttamente nel codice, per
        /// aggiungere una riga della struttura della Zd Table
        /// </summary>
        public string DebugStr()
        {
            // new ZdTableEntry( 0, "Device Start", 1, new List<ushort>(){ 122 } ),
            return $"new ZdTableEntry( {Code}, \"{Description}\", {NumOfParams}, {this.ListDump()} ),";
        }

        /// <summary>
        /// Usata per la creazione dei log
        /// </summary>
        private string ListDump()
        {
            StringBuilder Sb = new StringBuilder();
            Sb.Append("new List<ushort>(){ ");
            for (int i = 0; i < ListOfParamsIndex.Count; i++)
            {
                if (i == ListOfParamsIndex.Count - 1)
                    Sb.Append($"{ListOfParamsIndex[i]} ");
                else
                    Sb.Append($"{ListOfParamsIndex[i]}, ");
            }
            Sb.Append("}");
            return Sb.ToString();
        }


        public override string ToString()
        {
            StringBuilder Sb = new StringBuilder();
            Sb.Append($"Code: {Code}, Description: {Description}, #{NumOfParams}, Associated DP entries at index: ");
            foreach (short s in ListOfParamsIndex)
            {
                Sb.Append($"[{s}]");
            }
            return Sb.ToString();
        }
    }


    /// <summary>
    /// Classe che descrive una valore della ZD Table (un evento)
    /// </summary>
    public class ZdTableValue
    {
        public readonly ZdTableEntry ZdTableEntry;
        public readonly ushort Index2B;
        public readonly uint Index4B;
        public readonly DateTime Start;
        public readonly DateTime End;
        public readonly List<DpTableValue> DPValuesAssociated;

        public ZdTableValue(ZdTableEntry zdTableEntry, ushort index2B, uint index4B, DateTime start, DateTime end, List<DpTableValue> DpValues)
        {
            ZdTableEntry = zdTableEntry;
            Index2B = index2B;
            Index4B = index4B;
            Start = start;
            End = end;
            DPValuesAssociated = DpValues;
        }

        private string ByteArrayToString(IEnumerable<byte> ba)
        {
            if (ba == null)
                return null;
            StringBuilder hex = new StringBuilder(ba.Count() * 2);
            foreach (byte b in ba)
                hex.AppendFormat("{0:X2}", b);
            return hex.ToString();
        }

        public override string ToString()
        {
            StringBuilder Sb = new StringBuilder();
            Sb.Append($"ZdTableValue: Description:\"{ZdTableEntry.Description}\", HexCode(table entry):0x{ZdTableEntry.Code:X2}, DynamicIndex:0x{Index2B:X2}, StaticIndex:{Index4B:X4}, Start:{Start}, End:{End}, AssociatedParamsOfDPTable:");
            foreach (DpTableValue item in DPValuesAssociated)
            {
                Sb.Append($"[{item}]");
            }
            return Sb.ToString();
        }
    }

    #endregion Descrittori della ZD Table


    #region Descrittori della DP Table

    /// <summary>
    /// Classe che descrive una riga della DP Table (struttura)
    /// </summary>
    public class DpTableEntry
    {
        public readonly int IndexInTable;
        public readonly string Name;
        public readonly string MeterUnit;
        public readonly byte IndexField;
        public readonly byte AdditionaInfo;
        public readonly string Description;

        public DpTableEntry(int indexInTable, string name, string meterUnit, byte indexField, byte additionaInfo, string description)
        {
            IndexInTable = indexInTable;
            Name = name;
            MeterUnit = meterUnit;
            IndexField = indexField;
            AdditionaInfo = additionaInfo;
            Description = description;
        }

        public override string ToString()
        {
            return $"IndexInTable {IndexInTable}: Name: \"{Name}\", MeterUnit: \"{MeterUnit}\", IndexField: 0x{IndexField:X2}, AdditionaInfo: 0x{AdditionaInfo:X2}, Description: \"{Description}\"";
        }

        //Usato per generare i log usati per popolare il dizionario nel codice
        /// <summary>
        /// Ritorna una stringa in modo che sia possibile farne copia-incolla direttamente nel codice, per
        /// aggiungere una riga della struttura della Dp Table
        /// </summary>
        public string DebugStr()
        {
            return $"new DpTableEntry( {IndexInTable}, \"{Name}\", \"{MeterUnit}\", 0x{IndexField:X2}, 0x{AdditionaInfo:X2} ),";
        }
    }

    /// <summary>
    /// Classe che descrive una valore della DP Table (valore corrente)
    /// </summary>
    public class DpTableValue
    {
        public readonly DpTableEntry DpTableEntry;
        public readonly byte Status;
        public readonly byte[] Field;
        public readonly int FieldLength;  //Questo probabilmente non serve
        public readonly FieldType FieldType;
        public readonly object ExtractedObject;

        public DpTableValue(DpTableEntry dpTableEntry, byte status, byte[] field, int fieldLength, FieldType fieldType, object obj)
        {
            DpTableEntry = dpTableEntry;
            Status = status;

            Field = new byte[field.Length];
            Array.Copy(field, Field, field.Length);

            FieldLength = fieldLength;
            FieldType = fieldType;

            ExtractedObject = obj;
        }

        private string ByteArrayToString(IEnumerable<byte> ba)
        {
            if (ba == null)
                return null;
            StringBuilder hex = new StringBuilder(ba.Count() * 2);
            foreach (byte b in ba)
                hex.AppendFormat("{0:X2}", b);
            return hex.ToString();
        }

        public override string ToString()
        {
            return $":DpTableEntry: {DpTableEntry}, Status: 0x{Status:X2}, Field:{ByteArrayToString(Field)}, FieldLength:{FieldLength}, FieldType:{FieldType}";
        }
    }

    #endregion Descrittori della DP Table


    #region Registered Data

    public class RegisteredSamplesGroup
    {
        public readonly byte SamplingPeriod;
        public readonly DateTime TimeStamp;
        public readonly List<DpTableValue> DpTableValues;

        public RegisteredSamplesGroup(byte samplingPeriod, DateTime timeStamp, List<DpTableValue> dpTableValues)
        {
            SamplingPeriod = samplingPeriod;
            TimeStamp = timeStamp;
            DpTableValues = dpTableValues;
        }
    }

    #endregion Registered Data


    public enum FieldType : byte
    {
        Int8 = 0x01,       //Byte con segno
        Int16 = 0x02,      //Int di 2 bytes con segno 
        Int32 = 0x03,      //Int di 4 bytes con segno
        Int64 = 0x0D,      //Int di 8 bytes con segno
        Uint8 = 0x04,      //Byte unsigned
        Uint16 = 0x05,     //Unsigned su 2 bytes
        Uint32 = 0x06,     //Unsigned su 4 bytes
        Uint64 = 0x0E,     //Unsigned su 8 bytes
        Float32 = 0x07,    //Real su 4 bytes
        Float64 = 0x09,    //Real su 8 bytes
        Bool = 0x0A,       //Bool su 1 byte (Come sarà codificato?)
        String = 0x0C,     //stringa
    }
}
