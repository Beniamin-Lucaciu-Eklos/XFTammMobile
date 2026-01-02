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
    class NULL : CosemPduBase
    {
        public NULL(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);

        }

        public override void ToPdu(PduOutputStream pdu)
        {

        }

        public NULL(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.emitLn("<" + XMLParser.xmlIdToStr(xmlId) + " />");
        }


    }
}
