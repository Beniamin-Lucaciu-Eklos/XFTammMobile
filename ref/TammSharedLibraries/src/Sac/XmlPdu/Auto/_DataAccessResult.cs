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
    class _DataAccessResult : CosemPduBase
    {
        public const int Success = 0;
        public const int HardwareFault = 1;
        public const int TemporaryFailure = 2;
        public const int ReadWriteDenied = 3;
        public const int ObjectUndefined = 4;
        public const int ObjectClassInconsistent = 9;
        public const int ObjectUnavailable = 11;
        public const int TypeUnmatched = 12;
        public const int ScopeOfAccessViolated = 13;
        public const int DataBlockUnavailable = 14;
        public const int LongGetAborted = 15;
        public const int NoLongGetInProgress = 16;
        public const int LongSetAborted = 17;
        public const int NoLongSetInProgress = 18;
        public const int OtherReason = 250;

        public int value;

        public _DataAccessResult(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            parser.XMLAssertStartTag(xmlId);
            String s = parser.xmlGetAttributeValue(XMLParser.XMLValue).ToString();
            if (false)
            {}
            else if (s.Equals("Success"))
                value = 0;
            else if (s.Equals("HardwareFault"))
                value = 1;
            else if (s.Equals("TemporaryFailure"))
                value = 2;
            else if (s.Equals("ReadWriteDenied"))
                value = 3;
            else if (s.Equals("ObjectUndefined"))
                value = 4;
            else if (s.Equals("ObjectClassInconsistent"))
                value = 9;
            else if (s.Equals("ObjectUnavailable"))
                value = 11;
            else if (s.Equals("TypeUnmatched"))
                value = 12;
            else if (s.Equals("ScopeOfAccessViolated"))
                value = 13;
            else if (s.Equals("DataBlockUnavailable"))
                value = 14;
            else if (s.Equals("LongGetAborted"))
                value = 15;
            else if (s.Equals("NoLongGetInProgress"))
                value = 16;
            else if (s.Equals("LongSetAborted"))
                value = 17;
            else if (s.Equals("NoLongSetInProgress"))
                value = 18;
            else if (s.Equals("OtherReason"))
                value = 250;
            else
                throw new XmlPduException("_DataAccessResult: illegal element " + s);
            parser.next();
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) value);
        }

        public _DataAccessResult(int xmlId, PduInputStream pdu)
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
                    s.Append("Success");
                    break;
                case 1:
                    s.Append("HardwareFault");
                    break;
                case 2:
                    s.Append("TemporaryFailure");
                    break;
                case 3:
                    s.Append("ReadWriteDenied");
                    break;
                case 4:
                    s.Append("ObjectUndefined");
                    break;
                case 9:
                    s.Append("ObjectClassInconsistent");
                    break;
                case 11:
                    s.Append("ObjectUnavailable");
                    break;
                case 12:
                    s.Append("TypeUnmatched");
                    break;
                case 13:
                    s.Append("ScopeOfAccessViolated");
                    break;
                case 14:
                    s.Append("DataBlockUnavailable");
                    break;
                case 15:
                    s.Append("LongGetAborted");
                    break;
                case 16:
                    s.Append("NoLongGetInProgress");
                    break;
                case 17:
                    s.Append("LongSetAborted");
                    break;
                case 18:
                    s.Append("NoLongSetInProgress");
                    break;
                case 250:
                    s.Append("OtherReason");
                    break;
                default:
                    throw new XmlPduException("_DataAccessResult: case range");
            }
            xml.emitTagAttrLine(xmlId, XMLParser.XMLValue, s, 1);
        }


    }
}

