//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace ICube.XmlPdu.Infra
{
#if(ALLPUBLIC)
    public
#else
    internal
#endif
    class PduInputStream : MemoryStream
    {
        protected PduInputStream() { } //Aggiunta per consentire la definizione del TypeDescriptorStream

        public PduInputStream(byte[] pdu)
            : base(pdu)
        {
        }

        public int Read()
        {
            return this.ReadByte();
        }

        public void Expect(int b)
        {
            int n = this.ReadByte();
            if (n != b)
                //throw new XmlPduException("Illegal value " + b.ToString()
                //        + " in pdu at pos. " + Position.ToString());
                throw new XmlPduException(string.Format("Illegal value 0x{0:X} (expected is 0x{1:X} ) in pdu at position {2}", n, b, Position));
        }

        public byte Inspect()
        {
            int b = this.ReadByte();
            if (b != -1)
                this.Position--;
            return (byte)b;
        }

        public int RemainingBytes()
        {
            return (int)(this.Length - this.Position);
        }


    }
}
