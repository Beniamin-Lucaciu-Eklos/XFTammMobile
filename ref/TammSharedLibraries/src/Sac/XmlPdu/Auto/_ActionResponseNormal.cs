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
    class _ActionResponseNormal : CosemPduBase
    {


        public _InvokeIdAndPriority InvokeIdAndPriority;

        //public _ActionResult Result;

        //public _Data ReturnParameters;

        public _ActionResponseWithOptionalData SingleResponse;



        public _ActionResponseNormal(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, parser);
            SingleResponse = new _ActionResponseWithOptionalData(XMLParser.XMLActionResponseWithOptionalData, parser);
            //Result = new _ActionResult(XMLParser.XMLResult, parser);
            //// Optional
            //if (parser.isStartTag(XMLParser.XMLReturnParameters))
            //{
            //    ReturnParameters = new _Data(XMLParser.XMLReturnParameters, parser);
            //}
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            InvokeIdAndPriority.ToPdu(pdu);
            SingleResponse.ToPdu(pdu);
            //Result.ToPdu(pdu);
            //// Optional
            //if (ReturnParameters != null)
            //{
            //    pdu.WriteByte((byte) 1);
            //    ReturnParameters.ToPdu(pdu);
            //}
            //else
            //    pdu.WriteByte((byte) 0);
        }

        public _ActionResponseNormal(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            InvokeIdAndPriority = new _InvokeIdAndPriority(XMLParser.XMLInvokeIdAndPriority, pdu);
            SingleResponse = new _ActionResponseWithOptionalData(XMLParser.XMLActionResponseWithOptionalData, pdu);
            //Result = new _ActionResult(XMLParser.XMLResult, pdu);
            //// Optional
            //if (pdu.Read() != 0)
            //    ReturnParameters = new _Data(XMLParser.XMLReturnParameters, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            InvokeIdAndPriority.ToXml(xml);
            SingleResponse.ToXml(xml);
            //Result.ToXml(xml);
            //// Optional
            //if (ReturnParameters != null)
            //    ReturnParameters.ToXml(xml);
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
            this.pdus_.Add("ReturnParameters", ReturnParameters);
            if (ReturnParameters != null)
                ReturnParameters.BuildPath();

        }
#endif

    }
}
