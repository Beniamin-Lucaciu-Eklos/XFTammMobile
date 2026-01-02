using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace SharedDataStore
{
    [DataContract]
    public class ChannelsPresence
    {
        [DataMember]
        public string Idtlt { get; set; }

        [DataMember]
        public bool BothChannelPresent { get; set; }

        [DataMember]
        public bool FirstChannelPresent { get; set; }

        [DataMember]
        public bool SecondChannelPresent { get; set; }

        [DataMember]
        public byte Confirmations { get; set; }

        public bool AnyPresence()
        {
            return (BothChannelPresent || FirstChannelPresent || SecondChannelPresent);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            if(!(obj is ChannelsPresence))
                return false;

            ChannelsPresence cp = obj as ChannelsPresence;

            return (BothChannelPresent == cp.BothChannelPresent) &&
                (FirstChannelPresent == cp.FirstChannelPresent) &&
                (SecondChannelPresent == cp.SecondChannelPresent);
        }

        public override int GetHashCode()
        {
            //return (Idtlt, BothChannelPresent, FirstChannelPresent, SecondChannelPresent, Confirmations).GetHashCode();
            return Idtlt.GetHashCode() ^ BothChannelPresent.GetHashCode() ^ FirstChannelPresent.GetHashCode() ^ SecondChannelPresent.GetHashCode() ^ Confirmations.GetHashCode();
        }

        public override string ToString()
        {
            return $"Idtlt: {Idtlt} BothChannelPresent: {BothChannelPresent}, FirstChannelPresent: {FirstChannelPresent}, SecondChannelPresent: {SecondChannelPresent}, Confirmations: {Confirmations}";
        }
    }
}
