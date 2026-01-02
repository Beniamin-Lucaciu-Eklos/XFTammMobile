//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_Enumerated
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
    class _LoadDataSet : CosemPduBase
    {
        public const int Other = 0;
        public const int PrimitiveOutOfSequence = 1;
        public const int NotLoadable = 2;
        public const int DatasetSizeTooLarge = 3;
        public const int NotAwaitedSegment = 4;
        public const int InterpretationFailure = 5;
        public const int StorageFailure = 6;
        public const int DataSetNotReady = 7;

        public int value;

        public _LoadDataSet(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            String s = parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString();
            if (false)
            {}
            else if (s.Equals("Other"))
                value = 0;
            else if (s.Equals("PrimitiveOutOfSequence"))
                value = 1;
            else if (s.Equals("NotLoadable"))
                value = 2;
            else if (s.Equals("DatasetSizeTooLarge"))
                value = 3;
            else if (s.Equals("NotAwaitedSegment"))
                value = 4;
            else if (s.Equals("InterpretationFailure"))
                value = 5;
            else if (s.Equals("StorageFailure"))
                value = 6;
            else if (s.Equals("DataSetNotReady"))
                value = 7;
            else
                throw new XmlPduException("_LoadDataSet: illegal element " + s);
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) value);
        }

        public _LoadDataSet(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            value = pdu.Read();
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            StringBuilder s = new StringBuilder();
            switch(value)
            {
                case 0:
                    s.Append("Other");
                    break;
                case 1:
                    s.Append("PrimitiveOutOfSequence");
                    break;
                case 2:
                    s.Append("NotLoadable");
                    break;
                case 3:
                    s.Append("DatasetSizeTooLarge");
                    break;
                case 4:
                    s.Append("NotAwaitedSegment");
                    break;
                case 5:
                    s.Append("InterpretationFailure");
                    break;
                case 6:
                    s.Append("StorageFailure");
                    break;
                case 7:
                    s.Append("DataSetNotReady");
                    break;
                default:
                    throw new XmlPduException("_LoadDataSet: case range");
            }
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, s, 1);
        }


    }
}

