//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_OctetString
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
    class _Date : OctetString
    {

        public _Date(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            this.Size = 5;
            parser.XMLAssertStartTag(xmlId);
            LoadFromXml(parser);
            parser.next();
        }

        public _Date(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            this.Size = 5;
            LoadfromPdu(pdu);
        }

    }
}