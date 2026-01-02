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

namespace ICube.XmlPdu.Infra
{
    /// <summary>
    /// Base class for PDU (Protocol Data Unit) object.
    /// </summary>
#if(ALLPUBLIC)
    public
#else
    internal
#endif
    abstract class CosemPduBase
    {
        public int xmlId;
        protected MemoryStream tmpPdu; 

        /// <summary>
        /// Translates an XML-element into the corresponding PDU (Protocol Data Unit). 
        /// </summary>
        /// <param name="pdu"></param>
        public abstract void ToPdu(PduOutputStream pdu);

        public virtual void ToPdu(PduOutputStream pduTag, PduOutputStream pduValue) { if (pduValue != null) ToPdu(pduValue); }

        /// <summary>
        /// Translates a PDU (Protocol Data Unit) into the corresponding XML-element. 
        /// </summary>
        /// <param name="xml"></param>
        public abstract void ToXml(XmlStringBuffer xml);

        public virtual uint readLen(PduInputStream pdu, bool resetPosition)
        {
            uint retVal = 0;
            int j = 0;
            byte len = (byte)pdu.Read();
            if (len < 0x80)
            {
                if (resetPosition)
                {
                    pdu.Position--;
                }
                return len;
            }
            int totalBytes = len - 0x80;
            byte[] lenByteArr = new byte[totalBytes];
            for (j = 0; j < totalBytes; j++)
            {
                //lenByteArr[totalBites - j - 1] = (byte)pdu.Read();
                lenByteArr[j] = (byte)pdu.Read();
            }
            if (resetPosition)
            {
                pdu.Position = pdu.Position - (totalBytes + 1);
            }
            retVal = SecurityMaterial.ByteArrayToUint(lenByteArr, 0, (uint)lenByteArr.Length);
            //Console.WriteLine(string.Format("len = {0} position = {1}", retVal, pdu.Position));
            return retVal;
        }


        protected virtual void writePdu(PduOutputStream pdu)
        {
            int len = (int)tmpPdu.Length;
            Misc.encodeVarLengthUnsignedInteger(pdu, len);
            byte[] pduBytes = tmpPdu.ToArray();
            for (int i = 0; i < pduBytes.Length; i++)
            {
                pdu.WriteByte(pduBytes[i]);
            }
        }

#if(USEPATH)
        protected Dictionary<string, CosemPduBase> pdus_;

        /// <summary>
        /// Builds the 'path' to allow path-notation access to the object tree hierarchy.
        /// </summary>
        public virtual void BuildPath() { }

        /// <summary>
        /// Indexer to access specific element in the tree hierarchy.
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public virtual CosemPduBase this[string path] 
        { 
            get
            {
                CosemPduBase _pdu = null;
                try
                {
                    if (this.pdus_ != null)
                    {
                        int _dp = path.IndexOf('.');
                        if (_dp != -1)
                        {   // we're looking for an embeded element
                            string _head = path.Substring(0, _dp);
                            string _tail = path.Substring(_dp + 1);
                            _pdu = this.pdus_[_head][_tail];
                        }
                        else
                        {   // end of path
                            _pdu = this.pdus_[path];
                        }
                    }
                }
                catch (KeyNotFoundException)
                {   // the element is not in the path; nothing more to do except
                    // may be to log which element ???
                }
                return _pdu;
            }
        }
#endif

    }
}
