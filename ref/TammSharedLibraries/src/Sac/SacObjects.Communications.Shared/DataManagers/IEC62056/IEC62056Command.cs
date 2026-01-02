using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SACObjects.Communications.DataManagers
{
    public class IEC62056Command
    {
        public string Address { get; protected set; }
        public byte TypeValue { get; protected set; }
        public string DateFormat { get; protected set; }
        public IEC62056Command(char tipo, string indirizzo, string date_format)
        {
            TypeValue = (byte)tipo;
            Address = indirizzo;
            DateFormat = date_format;
        }
        public IEC62056Command(char tipo, string indirizzo)
        {
            TypeValue = (byte)tipo;
            Address = indirizzo;
            DateFormat = null;
        }
    }
}
