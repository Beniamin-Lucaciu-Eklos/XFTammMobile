//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace ICube.XmlPdu.Infra
{
#if(ALLPUBLIC)
    public
#else
    internal
#endif
    abstract class SequenceOf : CosemPduBase
#if(USEPATH)
        , IEnumerable<CosemPduBase>
#endif
    {

        public CosemPduBase[] Elements
        {
            get { return this.elements; }
        }
        protected CosemPduBase[] elements;

        protected void SetTrialLimits()
        {
#if(TRIAL)
            int n = elements.Length;
            if (n > TrialWatch.MaxSequenceCount)
            {
                CosemPduBase[] _newElements = new CosemPduBase [TrialWatch.MaxSequenceCount];
                Array.Copy(this.elements, _newElements, TrialWatch.MaxSequenceCount);
                this.elements = _newElements;
            }
#endif
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            ToPdu(pdu, pdu);
        }

        public override void ToPdu(PduOutputStream pduTag, PduOutputStream pduValue)
        {
            Misc.encodeVarLengthUnsignedInteger(pduTag, elements.Length);
            for (int i = 0; i < elements.Length; i++)
                elements[i].ToPdu(pduTag, pduValue);
        }

        public void SaveToXml(XmlStringBuffer xml, int OfChoice)
        {
            CosemPduBase O;
            int n = elements.Length;
            xml.emitTagAttrLine(xmlId, XMLParser.XMLQty, Misc.intToHex(n), 0);
            xml.incIndent();
            for (int i = 0; i < n; i++)
            {
                O = elements[i];
                if (OfChoice == 1)
                {
                    O.xmlId = XMLParser.XMLIgnore;
                }
                O.ToXml(xml);
            }
            xml.decIndent();
            xml.xmlCloseTagLn(xmlId);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            foreach (CosemPduBase _el in this.elements)
                _el.BuildPath();
        }

        public override CosemPduBase this[string path]
        {
            get
            {
                Regex _reVal = new Regex(@"^\x5b\d+\x5d");    // "^'['
                Regex _reEl = new Regex(@"\d+");

                CosemPduBase _pdu = null;
                int _el = -1;
                string _head = path;
                string _tail = "";
                int _dp = path.IndexOf('.');
                if (_dp != -1)
                {   // we're looking for an embeded element
                    _head = path.Substring(0, _dp);
                    _tail = path.Substring(_dp + 1);
                }

                // find element #
                Match _mVal = _reVal.Match(_head);
                if (!_mVal.Success)
                    throw new XmlPduException(String.Format("SequenceOf() - path error: '{0}'", path));
                Match _mEl = _reEl.Match(_head);
                if (_mEl.Success)
                {
                    string _s = _mEl.Value;
                    _el = int.Parse(_s);
                }

                if (_el <= this.elements.Length)
                {
                    _pdu = this.elements[_el];
                    if (_dp != -1)
                        _pdu = _pdu[_tail];
                }
                return _pdu;
            }
        }

        // IEnumerable<CosemPduBase>
        public IEnumerator<CosemPduBase> GetEnumerator()
        {
            foreach (CosemPduBase _el in this.elements)
                yield return _el;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            foreach (CosemPduBase _el in this.elements)
                yield return _el;
        }
#endif

    }
}
