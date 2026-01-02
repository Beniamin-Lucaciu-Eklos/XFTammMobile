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
    class PduOutputStream : MemoryStream
    {
        public int Read()
        {
            return this.ReadByte();
        }

        public void setValueAt(int index, int value)
        {
            //buf[index] = (byte)value;
            long _pos = this.Position;
            this.Position = index;
            this.WriteByte((byte)value);
            this.Position = _pos;
        }

    }
}
