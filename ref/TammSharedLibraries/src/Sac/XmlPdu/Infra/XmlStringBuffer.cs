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

namespace ICube.XmlPdu.Infra
{
#if(ALLPUBLIC)
    public
#else
    internal
#endif
    class XmlStringBuffer
    {

        public StringBuilder buffer;
        int indent;
        bool lineEmpty;


        public XmlStringBuffer()
        {
            buffer = new StringBuilder();
            indent = 0;
            lineEmpty = true;
        }

        public void incIndent()
        {
            indent++;
        }

        public void decIndent()
        {
            indent--;
        }

        public void xmlOpenTagLn(StringBuilder s)
        {

        }

        public void emit(String s)
        {
            if (lineEmpty)
                for (int i = 1; i <= indent; i++)
                    buffer.Append("  ");
            buffer.Append(s);
            lineEmpty = false;
        }

        public void xmlOpenTagLn(int xmlId)
        {
            emitLn("<" + XMLParser.xmlIdToStr(xmlId) + ">");
        }

        public void xmlCloseTagLn(StringBuilder s)
        {
        }

        public void xmlCloseTagLn(int xmlId)
        {
            emitLn("</" + XMLParser.xmlIdToStr(xmlId) + ">");
        }

        public void emitTagAttrLine(int xmlId1, int xmlId2, StringBuilder s,
                int fullElement)
        {
            StringBuilder b = new StringBuilder();
            b.Append("<");
            b.Append(XMLParser.xmlIdToStr(xmlId1));
            b.Append(" ");
            b.Append(XMLParser.xmlIdToStr(xmlId2));
            b.Append("=\"");
            b.Append(s);
            if (fullElement == 1)
                b.Append("\" />");
            else
                b.Append("\" >");
            emitLn(b.ToString());
        }

        public void emitLn(String s)
        {
            emit(s + "\r\n");
            lineEmpty = true;
        }
    }
}
