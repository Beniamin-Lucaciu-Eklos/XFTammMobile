//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_SequenceOf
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
    class _ReadResponse : SequenceOf
    {

        public _ReadResponse(int xmlId, XMLParser parser)
        {
            int expectedQty, actualQty;
            int elemXmlId;
            this.xmlId = xmlId;

            //if (1 == 1)
            //{
                elemXmlId = XMLParser.XMLIgnore;
            //}
            //else
            //{
            //    elemXmlId = XMLParser.XML_SingleReadResponse;
            //}

            parser.XMLAssertStartTag(xmlId);
            expectedQty = parser.xmlGetAttributeIntValue(XMLParser.XMLQty);
            elements = new CosemPduBase[expectedQty];
            actualQty = 0;
            parser.next(); // Skip start tag

            while ((parser.token == XMLParser.xtStartTag) && (actualQty < elements.Length))
            {
                elements[actualQty++] = new _SingleReadResponse(elemXmlId, parser);
            }
            parser.xmlAssertStopTagAndNext(xmlId);
            this.SetTrialLimits();
        }

        public _ReadResponse(int xmlId, PduInputStream pdu)
        {
            int elemQty;
            this.xmlId = xmlId;
            elemQty = Misc.decodeVarLength(pdu);
            elements = new CosemPduBase[elemQty];

            for (int i = 0; i < elemQty; i++)
                elements[i] = new _SingleReadResponse(XMLParser.XML_SingleReadResponse, pdu);

            this.SetTrialLimits();
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            SaveToXml(xml, 1);
        }

    }

}