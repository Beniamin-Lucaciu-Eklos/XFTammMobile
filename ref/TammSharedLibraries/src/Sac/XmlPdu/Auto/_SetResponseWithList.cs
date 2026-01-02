//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_Sequence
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
    class _SetResponseWithList : CosemPduBase
    {


        public _InvokeIdAndPriority InvokeIdAndPriority;

        public _ListOfDataAccessResult Result;


        public _SetResponseWithList(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, parser);
            Result = new _ListOfDataAccessResult(XMLParser.XMLResult, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            InvokeIdAndPriority.ToPdu(pdu);
            Result.ToPdu(pdu);
        }

        public _SetResponseWithList(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, pdu);
            Result = new _ListOfDataAccessResult(XMLParser.XMLResult, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            InvokeIdAndPriority.ToXml(xml);
            Result.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("InvokeIdAndPriority", InvokeIdAndPriority);
            if (InvokeIdAndPriority != null)
                InvokeIdAndPriority.BuildPath();
            this.pdus_.Add("Result", Result);
            if (Result != null)
                Result.BuildPath();

        }
#endif

    }
}
