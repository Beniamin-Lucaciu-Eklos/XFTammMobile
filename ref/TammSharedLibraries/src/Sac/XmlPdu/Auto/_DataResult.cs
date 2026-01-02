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
    class _DataResult : CosemPduBase
    {
        //public _Data ReturnParameters;

        int tag;
        CosemPduBase value;

        //public _DataResult(int xmlId, XMLParser parser)
        //{
        //    this.xmlId = xmlId;
        //    parser.xmlAssertStartTagAndNext(xmlId);
        //    if (parser.isStartTag(XMLParser.XMLReturnParameters))
        //    {
        //        ReturnParameters = new _Data(XMLParser.XMLReturnParameters, parser);
        //    }
        //    parser.xmlAssertStopTagAndNext(xmlId);
        //}

        public _DataResult(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            while (true)
            {
                if (parser.isStartTag(XMLParser.XMLReturnParameters))
                {
                    tag = 0;
                    value = new _Data(XMLParser.XMLReturnParameters, parser);
                    break;
                };

                if (parser.isStartTag(XMLParser.XMLDataAccessResult))
                {
                    tag = 1;
                    value = new _DataAccessResult(XMLParser.XMLDataAccessResult, parser);
                    break;
                };
            }

        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) 1);
            value.ToPdu(pdu);
        }

        public _DataResult(int xmlId, PduInputStream pdu)
        {
            //this.xmlId = xmlId;
            ////if (pdu.Read() != 0)
            //    ReturnParameters = new _Data(XMLParser.XMLReturnParameters, pdu);

            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 0:
                    value = new _Data(XMLParser.XMLReturnParameters, pdu);
                    break;
                case 2:
                    value = new _DataAccessResult(XMLParser.XMLDataAccessResult, pdu);
                    break;
            }
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            value.ToXml(xml);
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
