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
using System.IO;
namespace ICube.XmlPdu
{
    using ICube.XmlPdu.Infra;
    using ICube.XmlPdu.Auto;

    /// <summary>
    /// This class provides methods to Encode/Decode Xml-elements to/from PDU (Protocol Data Unit).
    /// </summary>
    public class XmlPduInterface
    {

        ///// <summary>
        ///// Encodes an XML-element into the corresponding PDU (Protocol Data Unit).
        ///// </summary>
        ///// <param name="xml">Xml-element to encode.</param>
        ///// <returns>The encoded PDU byte stream.</returns>
        ///// <example>
        ///// <code>
        /////   ...
        /////   StringBuilder _outXml, _inXml;
        /////   MemoryStream _outPdu, _inPdu;
        /////   ...
        /////     _outXml = new StringBuilder(File.ReadAllText(filePath));
        /////     _outPdu = XmlPduInterface.XmlToPdu(_outXml);
        /////   ...
        ///// </code>
        ///// </example>
        //public static MemoryStream XmlToPdu(StringBuilder xml)
        //{
        //    // Create from xml
        //    XMLParser _parser = new XMLParser(xml);
        //    _COSEMpdu _cosemPdu = new _COSEMpdu(XMLParser.XMLIgnore, _parser);

        //    // Create pdu from object
        //    PduOutputStream _pdu = new PduOutputStream();
        //    _cosemPdu.ToPdu(_pdu);

        //    return _pdu;
        //}

        /// <summary>
        /// Encodes an XML-element into the corresponding PDU (Protocol Data Unit).
        /// </summary>
        /// <param name="xml">Xml-element to encode.</param>
        /// <param name="sm">Security material for encryption/authentication</param>
        /// <returns>The encoded PDU byte stream.</returns>
        /// <example>
        /// <code>
        ///   ...
        ///   StringBuilder _outXml, _inXml;
        ///   MemoryStream _outPdu, _inPdu;
        ///   ...
        ///     _outXml = new StringBuilder(File.ReadAllText(filePath));
        ///     _outPdu = XmlPduInterface.XmlToPdu(_outXml);
        ///   ...
        /// </code>
        /// </example>
        public static MemoryStream XmlToPdu(StringBuilder xml, SecurityMaterial sm)
        {
            //è il local security material
            // Create from xml
            XMLParser _parser = new XMLParser(xml);
            _COSEMpdu _cosemPdu = new _COSEMpdu(XMLParser.XMLIgnore, _parser, sm);

            // Create pdu from object
            PduOutputStream _pdu = new PduOutputStream();
            _cosemPdu.ToPdu(_pdu);

            return _pdu;
        }

        /// <summary>
        /// Decodes a PDU (Protocol Data Unit) into the corresponding XML-element. 
        /// </summary>
        /// <param name="pdu">The PDU byte stream to decode.</param>
        /// <returns>The corresponding Xml-element.</returns>
        /// <example>
        /// <code>
        ///   ...
        ///   StringBuilder _outXml, _inXml;
        ///   MemoryStream _outPdu, _inPdu;
        ///   ...
        ///    _inXml = XmlPduInterface.PduToXml(_inPdu);
        ///   ...
        /// </code>
        /// </example>
        public static StringBuilder PduToXml(MemoryStream pdu)
        {
            // Create object from pdu
            PduInputStream _pdu = new PduInputStream(pdu.ToArray());
            _COSEMpdu _cosemPdu = new _COSEMpdu(XMLParser.XMLIgnore, _pdu);

            // Create xml from object
            XmlStringBuffer _xml = new XmlStringBuffer();
            _cosemPdu.ToXml(_xml);

            return _xml.buffer;
        }


        /// <summary>
        /// Decodes a PDU (Protocol Data Unit) into the corresponding XML-element. 
        /// </summary>
        /// <param name="pdu">The PDU byte stream to decode.</param>
        /// <param name="sm">The Security Material.</param>
        /// <returns>The corresponding Xml-element.</returns>
        /// <example>
        /// <code>
        ///   ...
        ///   StringBuilder _outXml, _inXml;
        ///   MemoryStream _outPdu, _inPdu;
        ///   ...
        ///    _inXml = XmlPduInterface.PduToXml(_inPdu);
        ///   ...
        /// </code>
        /// </example>
        public static StringBuilder PduToXml(MemoryStream pdu, SecurityMaterial sm)
        {
            // Create object from pdu
            PduInputStream _pdu = new PduInputStream(pdu.ToArray());
            _COSEMpdu _cosemPdu = new _COSEMpdu(XMLParser.XMLIgnore, _pdu, sm);

            // Create xml from object
            XmlStringBuffer _xml = new XmlStringBuffer();
            _cosemPdu.ToXml(_xml);

            return _xml.buffer;
        }

#if(ALLPUBLIC && USEPATH)
        /// <summary>
        /// Decodes a PDU (Protocol Data Unit) into it's object representation.
        /// </summary>
        /// <param name="pdu">The PDU byte stream to decode.</param>
        /// <returns>The corresponding object representation</returns>
        public static _COSEMpdu FromPdu(MemoryStream pdu)
        {
            // Create object from stream
            PduInputStream _pdu = new PduInputStream(pdu.ToArray());
            _COSEMpdu _cosemPdu = new _COSEMpdu(XMLParser.XMLIgnore, _pdu);
            _cosemPdu.BuildPath();
            return _cosemPdu;
        }

        /// <summary>
        /// Encodes the object into the corresponding PDU (Protocol Data Unit).
        /// </summary>
        /// <param name="obj"></param>
        /// <returns>The encoded PDU byte stream.</returns>
        public static MemoryStream ToPdu(_COSEMpdu obj)
        {
            // Create pdu from object
            PduOutputStream _pduStream = new PduOutputStream();
            obj.ToPdu(_pduStream);
            return _pduStream;
        }

        /// <summary>
        /// Encodes an XML-element into the corresponding PDU (Protocol Data Unit).
        /// </summary>
        /// <param name="xml">Xml-element to encode.</param>
        /// <returns>The corresponding object representation</returns>
        public static _COSEMpdu FromXml(StringBuilder xml)
        {
            // Create from xml
            XMLParser _parser = new XMLParser(xml);
            _COSEMpdu _cosemPdu = new _COSEMpdu(XMLParser.XMLIgnore, _parser);
            _cosemPdu.BuildPath();
            return _cosemPdu;
        }

        /// <summary>
        /// Encode the object into the corresponding XML-element. 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns>The corresponding Xml-element.</returns>
        public static StringBuilder ToXml(_COSEMpdu obj)
        {
            // Create xml from object
            XmlStringBuffer _xml = new XmlStringBuffer();
            obj.ToXml(_xml);
            return _xml.buffer;
        }
#endif
    }

    /// <summary>
    /// Eccezione di libreria
    /// </summary>
    public class CryptographicException : Exception
    {
        /// <summary>
        /// 
        /// </summary>
        public CryptographicException() : base() { }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="message"></param>
        public CryptographicException(string message) : base(message) { }
    }

}
