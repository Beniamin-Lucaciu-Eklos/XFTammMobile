using System;
using System.Collections.Generic;
using System.Text;

namespace Terranova.Tamm.Protocols.Abstractions.Dlms.ShortName
{
    public interface IDlmsShortNameItemData
    {
        short First { get; set; }

        ushort Second { get; set; }

        byte Third { get; set; }

        byte[] Fourth { get; set; }
        //        <Long Value = "0010" />
        //< LongUnsigned Value="2730" />
        //<Unsigned Value = "01" />
        //< OctetString Value="0000F00D00FF" />

    }

    public class DlmsShortNameItemData : IDlmsShortNameItemData
    {
        public short First { get; set; }

        public ushort Second { get; set; }

        public byte Third { get; set; }

        public byte[] Fourth { get; set; }
    }
}
