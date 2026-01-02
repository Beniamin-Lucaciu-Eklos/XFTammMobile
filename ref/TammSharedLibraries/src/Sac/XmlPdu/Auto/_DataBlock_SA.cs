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
    class _DataBlock_SA : CosemPduBase
    {


        public _Boolean LastBlock;

        public _Unsigned32 BlockNumber;

        public _OctetString RawData;


        public _DataBlock_SA(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.xmlAssertStartTagAndNext(xmlId);
            LastBlock = new _Boolean(XMLParser.XMLLastBlock, parser);
            BlockNumber = new _Unsigned32(XMLParser.XMLBlockNumber, parser);
            RawData = new _OctetString(XMLParser.XMLRawData, parser);
            parser.xmlAssertStopTagAndNext(xmlId);
        }


        public override void ToPdu(PduOutputStream pdu)
        {
            LastBlock.ToPdu(pdu);
            BlockNumber.ToPdu(pdu);
            RawData.ToPdu(pdu);
        }

        public _DataBlock_SA(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            LastBlock = new _Boolean(XMLParser.XMLLastBlock, pdu);
            BlockNumber = new _Unsigned32(XMLParser.XMLBlockNumber, pdu);
            RawData = new _OctetString(XMLParser.XMLRawData, pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            xml.xmlOpenTagLn(xmlId);
            xml.incIndent();
            LastBlock.ToXml(xml);
            BlockNumber.ToXml(xml);
            RawData.ToXml(xml);
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>();
            this.pdus_.Add("LastBlock", LastBlock);
            if (LastBlock != null)
                LastBlock.BuildPath();
            this.pdus_.Add("BlockNumber", BlockNumber);
            if (BlockNumber != null)
                BlockNumber.BuildPath();
            this.pdus_.Add("RawData", RawData);
            if (RawData != null)
                RawData.BuildPath();

        }
#endif

    }
}
