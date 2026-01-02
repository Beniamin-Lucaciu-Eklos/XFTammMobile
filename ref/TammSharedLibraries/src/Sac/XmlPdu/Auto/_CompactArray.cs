//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
// MODIFICHE TERRANOVA
// 2014 Simone
//**********************************************************************
//#define TN_COMPACT_ARRAY_VERSION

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
 class _CompactArray : SequenceOf
    {
        TypeDescriptorStream Descriptor;

        public _CompactArray(int xmlId, XMLParser parser)
        {
            int expectedQty, actualQty;
            int elemXmlId;
            this.xmlId = xmlId;

            elemXmlId = XMLParser.XMLIgnore;

            parser.XMLAssertStartTag(xmlId);
            expectedQty = parser.xmlGetAttributeIntValue(XMLParser.XMLQty);
            elements = new CosemPduBase[expectedQty];
            actualQty = 0;
            parser.next(); // Skip start tag

            while ((parser.token == XMLParser.xtStartTag) && (actualQty < elements.Length))
            {
                elements[actualQty++] = new _Data(elemXmlId, parser);
            }
            parser.xmlAssertStopTagAndNext(xmlId);
            this.SetTrialLimits();
        }

        public _CompactArray(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            /*
            int elemQty;
            elemQty = Misc.decodeVarLengthUnsignedInteger(pdu);
            elements = new CosemPduBase[elemQty];

            if (elemQty != 0)
            {
                //------++++

                Descriptor = new TypeDescriptorStream(pdu);
                //            _Data bulk = new _Data(XMLParser.XMLIgnore, pdu);                         //Tag OctetString PRESENTE
                _OctetString bulk = new _OctetString(XMLParser.XMLOctetString, pdu);        //Tag OctetString ASSENTE
                XmlStringBuffer xml = new XmlStringBuffer();
                bulk.ToXml(xml);
                XMLParser parser = new XMLParser(xml.buffer);
                parser.XMLAssertStartTag(XMLParser.XMLOctetString);
                byte[] buffer = Misc.hexStrToByteArray(parser.xmlGetAttributeValue(XMLParser.XMLValue));
                PduInputStream pduValue = new PduInputStream(buffer);
                for (int i = 0; i < elemQty; i++)
                {
                    Descriptor.Seek(0, System.IO.SeekOrigin.Begin);
                    elements[i] = new _Data(XMLParser.XML_Data, Descriptor, pduValue);
                }

                //------++++
            }
            else
            {
                pdu.ReadByte(); //Per compatibilità con Davide
            }
            */
#if(TN_COMPACT_ARRAY_VERSION)
            //@@1 - La seguente riga va usata se viene usato il numero di elementi dell'array
            elemQty = Misc.decodeVarLengthUnsignedInteger(pdu);
#endif
            List<CosemPduBase> tmpelements = new List<CosemPduBase>();
            Descriptor = new TypeDescriptorStream(pdu);
            _OctetString bulk = new _OctetString(XMLParser.XMLOctetString, pdu);        //Tag OctetString ASSENTE
            if (bulk.Value.Length != 0)
            {
                XmlStringBuffer xml = new XmlStringBuffer();
                bulk.ToXml(xml);
                XMLParser parser = new XMLParser(xml.buffer);
                parser.XMLAssertStartTag(XMLParser.XMLOctetString);
                byte[] buffer = Misc.hexStrToByteArray(parser.xmlGetAttributeValue(XMLParser.XMLValue));
                PduInputStream pduValue = new PduInputStream(buffer);
                while (pduValue.RemainingBytes() > 0)
                {
                    Descriptor.Seek(0, System.IO.SeekOrigin.Begin);
                    tmpelements.Add(new _Data(XMLParser.XML_Data, Descriptor, pduValue));
                }
            }            
            elements = tmpelements.ToArray();
            this.SetTrialLimits();
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            SaveToXml(xml, 1);
        }

        public override void ToPdu(PduOutputStream pduTag, PduOutputStream pduValue)
        {
#if(TN_COMPACT_ARRAY_VERSION)
            //@@1 - La seguente riga va usata se viene usato il numero di elementi dell'array
            Misc.encodeVarLengthUnsignedInteger(pduTag, elements.Length);
#endif
            if (elements.Length > 0)
            {
                //Type description
                elements[0].ToPdu(pduTag, null);
                if (pduValue != null)
                    using (PduOutputStream dummy = new PduOutputStream())
                    {
                        //Values as OctetString
                        using (PduOutputStream tmp = new PduOutputStream())
                        {
                            for (int i = 0; i < elements.Length; i++)
                                elements[i].ToPdu(dummy, tmp);
                            //pduValue.WriteByte(9);   //Tag OctetString ASSENTE
                            ArrayContents content = new ArrayContents(new PduInputStream(tmp.ToArray()));
                            content.ToPdu(pduValue);
                        }
                    }
            }
            else
            {
                pduValue.WriteByte(0);  //TypeDescriptor da norma andrebbe inserito!
                pduValue.WriteByte(0);  //Octet Length
            }
        }
    }

    class ArrayContents : OctetString
    {
        public ArrayContents(PduInputStream pdu)
        {
            base.Size = (int)pdu.Length;
            LoadfromPdu(pdu);
            base.Size = -1;
        }
    }

    class TypeDescriptorStream : PduInputStream
    {
        public TypeDescriptorStream(PduInputStream pdu)
        {
            int tip = pdu.ReadByte();
            base.WriteByte((byte)tip);
            switch (tip)
            {
                case 1: //Array
                    int elemQty;
                    //elemQty = Misc.decodeVarLength(pdu);
                    //elemQty = Misc.decodeFixLength(2, pdu);
                    elemQty = Misc.decodeSmartLength(pdu);
                    base.WriteByte((byte)elemQty);
                    using (TypeDescriptorStream tmp = new TypeDescriptorStream(pdu))
                    {
                        byte[] buffer = tmp.ToArray();
                        for (int i = 0; i < elemQty; i++)       //Questo ciclo ipotizza che i tipi dell'array non siano ripetuti tante volte quante il numero degli elementi ma na volta sola
                            base.Write(buffer, 0, buffer.Length);
                    }
                    break;
                case 2: //Struct
                    elemQty = Misc.decodeVarLength(pdu);
                    base.WriteByte((byte)elemQty);
                    for (int i = 0; i < elemQty; i++)
                    {
                        using (TypeDescriptorStream tmp = new TypeDescriptorStream(pdu))
                        {
                            byte[] buffer = tmp.ToArray();
                            base.Write(buffer, 0, (int)buffer.Length);
                        }
                    }
                    break;
                case 0:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 9:
                case 10:
                case 13:
                case 15:
                case 16:
                case 17:
                case 18:
                case 20:
                case 21:
                case 22:
                case 23:
                case 24:
                case 25:
                case 26:
                case 27:
                case 255:
                    break;
                default:
                    throw new Exception("Data type not supported (Tag=0x" + tip.ToString("X2"));
            }
        }
    }


    //abstract class TypeDescription
    //{
    //    public int Tag;
    //    public static TypeDescription Build(PduInputStream pdu)
    //    {
    //        int tag = pdu.ReadByte();
    //        switch (tag)
    //        {
    //            case 1:
    //                return new ArrayTypeDescription(pdu);
    //            case 2:
    //                return new ConstructedTypeDescription(pdu);
    //            default:
    //                return new PrimitiveTypeDescription(tag);
    //        }
    //    }
    //    public abstract _Data Extract(byte[] data, ref int offset);
    //}
    //class PrimitiveTypeDescription : TypeDescription
    //{
    //    public PrimitiveTypeDescription(int Tag)
    //    {
    //        this.Tag = Tag;
    //    }
    //    public override _Data Extract(byte[] data, ref int offset)
    //    {
    //        int len = data.Length - offset;
    //        byte[] btmp = new byte[1 + len];
    //        btmp[0] = (byte)Tag;
    //        Array.Copy(data, offset, btmp,1,len);
    //        _Data result;
    //        using (PduInputStream dummy = new PduInputStream(btmp))
    //        {
    //            result = new _Data(XMLParser.XML_Data, dummy);
    //            offset = data.Length - dummy.RemainingBytes();
    //        }
    //        return result;
    //    }
    //}
    //class ConstructedTypeDescription : TypeDescription
    //{
    //    public TypeDescription[] Components;
    //    public ConstructedTypeDescription(PduInputStream pdu)
    //    {
    //        this.Components = new TypeDescription[Misc.decodeVarLengthUnsignedInteger(pdu)];
    //        for (int i = 0; i < Components.Length; i++)
    //        {
    //            Components[i] = TypeDescription.Build(pdu);
    //        }
    //    }
    //    public override _Data Extract(byte[] data, ref int offset)
    //    {
    //        int start = 0;
    //        int len = data.Length;
    //        CosemPduBase[] elenco = new CosemPduBase[Components.Length];
    //        for (int i = 0; i < Components.Length; i++)
    //        {
    //            byte[] btmp = new byte[1+len];
    //            btmp[0] = (byte)Components[i].Tag;
    //            Array.Copy(data, start, btmp, 1, len);
    //            using (PduInputStream dummy = new PduInputStream(btmp))
    //            {
    //                //tmp.AddRange(Encoding.ASCII.GetBytes(octetstring));
    //                //PduInputStream dummy = new PduInputStream(tmp.ToArray());
    //                elenco[i] = new _Data(XMLParser.XML_Data, dummy);
    //                len = dummy.RemainingBytes();
    //                start = data.Length - len;
    //            }
    //        }

    //    }
    //}
    //class ArrayTypeDescription : TypeDescription
    //{
    //    public TypeDescription[] Components;
    //    public ArrayTypeDescription(PduInputStream pdu)
    //    {
    //        this.Components = new TypeDescription[Misc.decodeVarLengthUnsignedInteger(pdu)];
    //        for (int i = 0; i < Components.Length; i++)
    //        {
    //            Components[i] = TypeDescription.Build(pdu);
    //        }
    //    }
    //    public override _Data Extract(byte[] data, ref int offset)
    //    {
    //        int start = 0;
    //        int len = data.Length;
    //        _Data tmmm = new _Array(
    //        CosemPduBase[] elenco = new CosemPduBase[Components.Length];
    //        for (int i = 0; i < Components.Length; i++)
    //        {
    //            byte[] btmp = new byte[1 + len];
    //            btmp[0] = (byte)Components[i].Tag;
    //            Array.Copy(data, start, btmp, 1, len);
    //            using (PduInputStream dummy = new PduInputStream(btmp))
    //            {
    //                //tmp.AddRange(Encoding.ASCII.GetBytes(octetstring));
    //                //PduInputStream dummy = new PduInputStream(tmp.ToArray());
    //                elenco[i] = new _Data(XMLParser.XML_Data, dummy);
    //                len = dummy.RemainingBytes();
    //                start = data.Length - len;
    //            }
    //        }

    //    }
    //}

}