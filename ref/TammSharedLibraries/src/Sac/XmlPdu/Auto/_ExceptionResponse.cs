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
    class _ExceptionResponse : CosemPduBase
    {


        public _ExceptionStateError StateError;

        public _ExceptionServiceError ServiceError;


        public _ExceptionResponse(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            StateError = new _ExceptionStateError(XMLParser.XMLStateError, parser);
            ServiceError = new _ExceptionServiceError(XMLParser.XMLServiceError, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            StateError.ToPdu(pdu);
            ServiceError.ToPdu(pdu);
        }

        public _ExceptionResponse(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            StateError = new _ExceptionStateError(XMLParser.XMLStateError, pdu);
            ServiceError = new _ExceptionServiceError(XMLParser.XMLServiceError, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            StateError.ToXml(xml);
            ServiceError.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("StateError", StateError);
            if (StateError != null)
                StateError.BuildPath();
            this.pdus_.Add("ServiceError", ServiceError);
            if (ServiceError != null)
                ServiceError.BuildPath();

        }
#endif

    }
}
