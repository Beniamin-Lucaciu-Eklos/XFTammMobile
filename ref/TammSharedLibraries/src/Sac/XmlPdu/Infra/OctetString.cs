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

namespace ICube.XmlPdu.Infra
{
#if(ALLPUBLIC)
    public
#else
    internal
#endif
    class OctetString : CosemPduBase
    {

        public byte[] Value { get; private set; }
        public int Size { get; protected set; }

        public void LoadFromXml(XMLParser parser)
        {
            Value = Misc.hexStrToByteArray(parser.xmlGetAttributeValue(XMLParser.XMLValue));
            if ((Size != -1) && (Value.Length != Size))
            {
                throw new XmlPduException(
                        "OctetString: Illegal data size, expected "
                                + Size.ToString() + " found "
                                + Value.Length.ToString());
            }
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            int n;
            if (Size == -1)
            {
                Misc.encodeVarLengthUnsignedInteger(pdu, Value.Length);
                n = Value.Length;
            }
            else
                n = Size;
            for (int i = 0; i < n; i++)
                pdu.WriteByte(Value[i]);

        }

        public void LoadfromPdu(PduInputStream pdu)
        {
            int i, n;
            if (Size == -1)
            {
                n = Misc.decodeVarLength(pdu);
            }
            else
            {
                n = Size;
            }
            Value = new byte[n];
            for (i = 0; i < n; i++)
            {
                Value[i] = (byte)pdu.Read();
            }
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, Misc
                    .byteArraytoHexStr(Value), 1);
        }


    }
}
