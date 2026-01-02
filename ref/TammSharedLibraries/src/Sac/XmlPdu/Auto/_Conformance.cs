//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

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
    class _Conformance : CosemPduBase
    {

	
	int rawValue;
	
	String ConformanceBitToStr(int n)
	{
		switch (n)
		{
	      case 23: return "Reserved0";
	      case 22: return "Reserved1";
	      case 21: return "Reserved2";
	      case 20: return "Read";
	      case 19: return "Write";
	      case 18: return "UnconfirmedWrite";
	      case 17: return "Reserved3";
	      case 16: return "Reserved4";
	      case 15: return "Attribute0SupportedWithSet";
	      case 14: return "PriorityMgmtSupported";
	      case 13: return "Attribute0SupportedWithGet";
	      case 12: return "BlockTransferWithGet";
	      case 11: return "BlockTransferWithSet";
	      case 10: return "BlockTransferWithAction";
	      case 9: return "MultipleReferences";
	      case 8: return "InformationReport";
	      case 7: return "Reserved5";
	      case 6: return "Reserved6";
	      case 5: return "ParametrizedAccess";
	      case 4: return "Get";
	      case 3: return "Set";
	      case 2: return "SelectiveAccess";
	      case 1: return "EventNotification";
	      case 0: return "Action";
	      default: return "";
		}
	}
	

	public _Conformance(int xmlId, XMLParser parser)
	{
		StringBuilder s;
		int confItem, k, b;
		bool found;
		this.xmlId = xmlId;
		confItem = parser.tag();
		parser.next(); // Skip start tag
		rawValue = 0;
		while (parser.token == XMLParser.xtStartTag)
		{
			k = parser.tag();
			if (k == XMLParser.XMLConformanceBit)
			{
				s = parser.xmlGetAttributeValue(XMLParser.XMLName);
				String t = s.ToString();
				found = false;
				b = 0;
				while ((b < 24) && !found)
				{
					if (t.Equals(ConformanceBitToStr(b)))
					{
						rawValue += (1 << b);
						found = true;
					}
					b++;
				}
				if (!found)
					XMLParser.illegalAttributeValue(s);
				parser.next();
			}
			else
			{
				XMLParser.unexpectedKeyword(k);
			}
		}
		parser.xmlAssertStopTagAndNext(confItem);
	}

	  public override void ToPdu(PduOutputStream pdu)
	  {
		  pdu.WriteByte((byte)(0x40 + 31)); // Tag (first byte)
		  pdu.WriteByte((byte)(0x1F));  // Tag (second byte)
		  pdu.WriteByte((byte)4); // length
		  pdu.WriteByte((byte)0); // Number of unused bit in last byte
		  pdu.WriteByte((byte)((rawValue >> 16) & 0xFF));
		  pdu.WriteByte((byte)((rawValue >> 8) & 0xFF));
		  pdu.WriteByte((byte)(rawValue & 0xFF));
	  }

	  public _Conformance(int xmlId, PduInputStream pdu)
      {
		this.xmlId = xmlId;
		pdu.Expect(0x40 + 31);
		// Skip also the second tag byte if present
		if (pdu.Inspect() == 0x1F)
			pdu.Read();
		// Skip length of content field
		pdu.Expect(4);
		// Skip number of unused bits in last byte
		pdu.Expect(0);
		rawValue = (pdu.Read() << 16) + (pdu.Read() << 8) + pdu.Read();
	}

	  public override void ToXml(XmlStringBuffer xml){
		  xml.xmlOpenTagLn(xmlId);
		  xml.incIndent();
		  int m = 1;
		  for (int b = 0; b < 24; b++) {
			  if ((rawValue & m) != 0)
				  xml.emitTagAttrLine(XMLParser.XMLConformanceBit,
						  XMLParser.XMLName, new StringBuilder(
								  ConformanceBitToStr(b)), 1);
			  m = m << 1;
		  }
		  xml.decIndent();
		  xml.xmlCloseTagLn(xmlId);
	  }


    }
}
