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
    class _ActionResponseWithOptionalData : CosemPduBase
    {

        public _ActionResult Result;

        //public _Data ReturnParameters;
        public _DataResult DataResult;


        public _ActionResponseWithOptionalData(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            Result = new _ActionResult(XMLParser.XMLResult, parser);
            // Optional
            if (parser.isStartTag(XMLParser.XMLReturnParameters))
            {
                //ReturnParameters = new _Data(XMLParser.XMLReturnParameters, parser);
                //ReturnParameters = new _DataResult(XMLParser.XMLReturnParameters, parser);
                DataResult = new _DataResult(XMLParser.XMLDataResult, parser);
            }
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            Result.ToPdu(pdu);
            // Optional
            if (DataResult != null)
            {
                pdu.WriteByte((byte) 1);
                DataResult.ToPdu(pdu);
            }
            else
                pdu.WriteByte((byte) 0);
        }

        public _ActionResponseWithOptionalData(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            Result = new _ActionResult(XMLParser.XMLResult, pdu);
            // Optional
            //if (pdu.Read() != 0)
            if (pdu.Read() == 1)
            {
                //ReturnParameters = new _Data(XMLParser.XMLReturnParameters, pdu);
                DataResult = new _DataResult(XMLParser.XMLDataResult, pdu);
            }
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            Result.ToXml(xml);
            // Optional
            if (DataResult != null)
                DataResult.ToXml(xml);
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
