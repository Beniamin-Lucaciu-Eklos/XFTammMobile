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
    class _SelectiveAccessDescriptor : CosemPduBase
    {


        public _Unsigned8 AccessSelector;

        public _Data AccessParameters;


        public _SelectiveAccessDescriptor(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            AccessSelector = new _Unsigned8(XMLParser.XMLAccessSelector, parser);
            AccessParameters = new _Data(XMLParser.XMLAccessParameters, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            AccessSelector.ToPdu(pdu);
            AccessParameters.ToPdu(pdu);
        }

        public _SelectiveAccessDescriptor(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            AccessSelector = new _Unsigned8(XMLParser.XMLAccessSelector, pdu);
            //Francesco. Aggiunta la condizione. Data è opzionele, e se il selettore vale 0 non c'è.
            if (AccessSelector.Value > 0)
            {
                AccessParameters = new _Data(XMLParser.XMLAccessParameters, pdu);
            }
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            AccessSelector.ToXml(xml);
            //Francesco. Aggiunta la condizione. Data è opzionele, e se il selettore vale 0 non c'è.
            if (AccessSelector.Value > 0)
            {
                AccessParameters.ToXml(xml);
            }
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("AccessSelector", AccessSelector);
            if (AccessSelector != null)
                AccessSelector.BuildPath();
            this.pdus_.Add("AccessParameters", AccessParameters);
            if (AccessParameters != null)
                AccessParameters.BuildPath();

        }
#endif

    }
}
