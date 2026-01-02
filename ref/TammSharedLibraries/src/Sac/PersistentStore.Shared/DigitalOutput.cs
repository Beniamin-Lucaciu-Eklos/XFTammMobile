using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersistentStore
{
    public class DigitalOutput
    {
        public string Name { get; set; }
        public byte Type { get; set; }
        public byte Channel { get; set; }
        public string ObjectID { get; set; }
        public ushort Mask { get; set; }
        //in realta' il prescaler e' di soli 3 bytes
        //public ushort Prescaler { get; set; }
        public uint Prescaler { get; set; }
    }
}
