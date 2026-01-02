//**********************************************************************
//  DLMS/COSEM components
//
//  Terranova Software
//          Simone Renzetti
//
// 10/11/2014
//**********************************************************************

using System;
using System.Collections.Generic;
using System.Text;

namespace ICube.XmlPdu.Auto
{
    using ICube.XmlPdu.Infra;

#if(ALLPUBLIC)
    public
#else
    internal
#endif
    class _TimeStamp : OctetString
    {
        //public byte[] valore { get; set; }

        public _TimeStamp(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            Size = -1;
            LoadFromXml(parser);
            parser.next();
        }

        public _TimeStamp(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            this.Size = -1;
            LoadfromPdu(pdu);
        }
        public override void ToPdu(PduOutputStream pdu)
        {
            base.Size = -1;
            base.ToPdu(pdu);
        }
    }
}