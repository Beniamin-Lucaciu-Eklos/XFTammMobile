using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SharedDataStore;

namespace PersistentStore
{
    public class PreProtected_Packet
    {
        public UInt32 IndexFC { get; set; }
        public byte[] Command { get; set; }
    }

    public class PreProtected_Container
    {
        public PreProtected_BaseRequest Request { get; set; }
        public PreProtected_Packet[] Packet { get; set; }
    }

    public class PreProtected_Command
    {
        public TipoComando Tipo { get; set; }
        public Guid Ticket { get; set; }
        public string KPdr { get; set; }
        public string Description { get; set; }
        public DateTime? CommandDeadline { get; set; }
        public List<PreProtected_Container> ContainersList { get; set; }
        public int MinCounter
        {
            get
            {
                if (ContainersList?.Count > 0)
                    return (int)ContainersList.Min(t => t.Packet.Min(r => r.IndexFC));
                return -1;
            }
        }
        public int MaxCounter
        {
            get
            {
                if (ContainersList?.Count > 0)
                    return (int)ContainersList.Max(t => t.Packet.Max(r => r.IndexFC));
                return -1;
            }
        }
    }
}
