//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

// Automatically generated from Template_Choice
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
    class _COSEMpdu : CosemPduBase
    {

        int tag;
        CosemPduBase value;

        private SecurityMaterial securityMaterial = null;

        public _COSEMpdu(int xmlId, XMLParser parser)
        {
            buildCOSEMpdu(xmlId, parser);
        }

        public _COSEMpdu(int xmlId, XMLParser parser, SecurityMaterial sm)
        {
            //è il local security material
            securityMaterial = sm;
            buildCOSEMpdu(xmlId, parser);
        }

        private void buildCOSEMpdu(int xmlId, XMLParser parser)
        {
            this.xmlId = xmlId;
            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStartTagAndNext(xmlId);
            }

            if (parser.isStartTag(XMLParser.XMLInitiateRequest))
            {
                tag = 1;
                value = new _InitiateRequest(XMLParser.XMLInitiateRequest, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLReadRequest))
            {
                tag = 5;
                value = new _ReadRequest(XMLParser.XMLReadRequest, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLWriteRequest))
            {
                tag = 6;
                value = new _WriteRequest(XMLParser.XMLWriteRequest, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLInitiateResponse))
            {
                tag = 8;
                value = new _InitiateResponse(XMLParser.XMLInitiateResponse, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLReadResponse))
            {
                tag = 12;
                value = new _ReadResponse(XMLParser.XMLReadResponse, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLWriteResponse))
            {
                tag = 13;
                value = new _WriteResponse(XMLParser.XMLWriteResponse, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLConfirmedServiceError))
            {
                tag = 14;
                value = new _ConfirmedServiceError(XMLParser.XMLConfirmedServiceError, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLDataNotification))
            {
                //Simone: Data Notification
                tag = 15;
                value = new _DataNotification(XMLParser.XMLDataNotification, parser); //, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLUnconfirmedWriteRequest))
            {
                tag = 22;
                value = new _UnconfirmedWriteRequest(XMLParser.XMLUnconfirmedWriteRequest, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLInformationReportRequest))
            {
                tag = 24;
                value = new _InformationReportRequest(XMLParser.XMLInformationReportRequest, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLGloInitiateRequest))
            {
                //Francesco: Aggiunti per HLS e cifratura
                tag = 33;
                value = new _GloInitiateRequest(XMLParser.XMLGloInitiateRequest, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLGloInitiateResponse))
            {
                tag = 40;
                value = new _GloInitiateResponse(XMLParser.XMLGloInitiateResponse, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLAssociationRequest))
            {
                tag = 96;
                value = new _AssociationRequest(XMLParser.XMLAssociationRequest, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLAssociationResponse))
            {
                tag = 97;
                value = new _AssociationResponse(XMLParser.XMLAssociationResponse, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLReleaseRequest))
            {
                tag = 98;
                value = new _ReleaseRequest(XMLParser.XMLReleaseRequest, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLReleaseResponse))
            {
                tag = 99;
                value = new _ReleaseResponse(XMLParser.XMLReleaseResponse, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLGetRequest))
            {
                tag = 192;
                value = new _GetRequest(XMLParser.XMLGetRequest, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLSetRequest))
            {
                tag = 193;
                value = new _SetRequest(XMLParser.XMLSetRequest, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLEventNotificationRequest))
            {
                tag = 194;
                value = new _EventNotificationRequest(XMLParser.XMLEventNotificationRequest, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLActionRequest))
            {
                tag = 195;
                value = new _ActionRequest(XMLParser.XMLActionRequest, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLGetResponse))
            {
                tag = 196;
                value = new _GetResponse(XMLParser.XMLGetResponse, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLSetResponse))
            {
                tag = 197;
                value = new _SetResponse(XMLParser.XMLSetResponse, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLActionResponse))
            {
                tag = 199;
                value = new _ActionResponse(XMLParser.XMLActionResponse, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLGloGetRequest))
            {
                //Francesco: Aggiunti per traffico cifrato con global key
                tag = 200;
                value = new _GloGetRequest(XMLParser.XMLGloGetRequest, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLGloSetRequest))
            {
                //Francesco: Aggiunti per traffico cifrato con global key
                tag = 201;
                value = new _GloSetRequest(XMLParser.XMLGloSetRequest, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLGloEventNotificationRequest))
            {
                //Simone: aggiunto per test EDMI
                tag = 202;
                value = new _GloEventNotificationRequest(XMLParser.XMLGloEventNotificationRequest, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLGloActionRequest))
            {
                //Francesco: Aggiunti per HLS e cifratura
                tag = 203;
                value = new _GloActionRequest(XMLParser.XMLGloActionRequest, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLDedGetRequest))
            {
                //Francesco: Aggiunti per HLS e cifratura
                tag = 208;
                value = new _DedGetRequest(XMLParser.XMLDedGetRequest, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLDedSetRequest))
            {
                //Francesco: Aggiunti per HLS e cifratura
                tag = 209;
                value = new _DedSetRequest(XMLParser.XMLDedSetRequest, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLDedActionRequest))
            {
                //Francesco: Aggiunti per HLS e cifratura
                tag = 211;
                value = new _DedActionRequest(XMLParser.XMLDedActionRequest, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLExceptionResponse))
            {
                tag = 216;
                value = new _ExceptionResponse(XMLParser.XMLExceptionResponse, parser);
            }
            else if (parser.isStartTag(XMLParser.XMLGloGeneral))
            {
                tag = 219;
                value = new _GeneralCipheredPDU(XMLParser.XMLGloGeneral, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLDedGeneral))
            {
                tag = 220;
                value = new _GeneralCipheredPDU(XMLParser.XMLDedGeneral, parser, securityMaterial);
            }
            else if (parser.isStartTag(XMLParser.XMLData))
            {
                tag = 255;
                value = new _Data(XMLParser.XMLData, parser);
            }
            else
                throw (new XmlPduException("_COSEMpdu: illegal choice"));

            if (xmlId != XMLParser.XMLIgnore)
            {
                parser.xmlAssertStopTagAndNext(xmlId);
            }
        }


        public _COSEMpdu(int xmlId, PduInputStream pdu)
        {
            buildCOSEMpdu(xmlId, pdu);
        }

        public _COSEMpdu(int xmlId, PduInputStream pdu, SecurityMaterial sm)
        {
            securityMaterial = sm;
            buildCOSEMpdu(xmlId, pdu);
        }

        public void buildCOSEMpdu(int xmlId, PduInputStream pdu)
        {
            this.xmlId = xmlId;
            tag = pdu.Read();
            switch (tag)
            {
                case 1:
                    value = new _InitiateRequest(XMLParser.XMLInitiateRequest, pdu);
                    break;
                case 5:
                    value = new _ReadRequest(XMLParser.XMLReadRequest, pdu);
                    break;
                case 6:
                    value = new _WriteRequest(XMLParser.XMLWriteRequest, pdu);
                    break;
                case 8:
                    value = new _InitiateResponse(XMLParser.XMLInitiateResponse, pdu);
                    break;
                case 12:
                    value = new _ReadResponse(XMLParser.XMLReadResponse, pdu);
                    break;
                case 13:
                    value = new _WriteResponse(XMLParser.XMLWriteResponse, pdu);
                    break;
                case 14:
                    value = new _ConfirmedServiceError(XMLParser.XMLConfirmedServiceError, pdu);
                    break;
                //Simone Data Notification
                case 15:
                    value = new _DataNotification(XMLParser.XMLDataNotification, pdu);
                    break;
                case 22:
                    value = new _UnconfirmedWriteRequest(XMLParser.XMLUnconfirmedWriteRequest, pdu);
                    break;
                case 24:
                    value = new _InformationReportRequest(XMLParser.XMLInformationReportRequest, pdu);
                    break;
                //Francesco: Aggiunta per decifrare la association request
                case 33:
                    if (securityMaterial != null)
                    {
                        value = new _GloInitiateRequest(XMLParser.XMLGloInitiateRequest, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                //Aggiunta Francesco 09/2013: Cifratura
                case 40:
                    if (securityMaterial != null)
                    {
                        value = new _GloInitiateResponse(XMLParser.XMLGloInitiateResponse, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                //---------------------------------------------------------
                //Aggiunta Simone 05/2013: Release
                case 98:
                    value = new _ReleaseRequest(XMLParser.XMLReleaseRequest, pdu);
                    break;
                case 99:
                    value = new _ReleaseResponse(XMLParser.XMLReleaseResponse, pdu);
                    break;
                //---------------------------------------------------------
                case 192:
                    value = new _GetRequest(XMLParser.XMLGetRequest, pdu);
                    break;
                case 193:
                    value = new _SetRequest(XMLParser.XMLSetRequest, pdu);
                    break;
                case 194:
                    value = new _EventNotificationRequest(XMLParser.XMLEventNotificationRequest, pdu);
                    break;
                case 195:
                    value = new _ActionRequest(XMLParser.XMLActionRequest, pdu);
                    break;
                case 196:
                    value = new _GetResponse(XMLParser.XMLGetResponse, pdu);
                    break;
                case 197:
                    value = new _SetResponse(XMLParser.XMLSetResponse, pdu);
                    break;
                case 199:
                    value = new _ActionResponse(XMLParser.XMLActionResponse, pdu);
                    break;
                case 96:
                    //Aggiunto il SecurityMaterial per poter decifrare anche la _AssociationRequest
                    value = new _AssociationRequest(XMLParser.XMLAssociationRequest, pdu, securityMaterial);
                    break;
                case 97:
                    //Modifica Francesco 09/2013: Cifratura
                    //Qui il SecurityMaterial serve per fare in modo che se ne valorizzino i campi con quanto
                    //viene letto nella AssociationResponse. Il Security Material deve poi ritornare al protocollo in 
                    //modo che possa essere nuovamente passato nella _COSEMpdu, stavolta per per decifrare.
                    
                    //Anche qui avevo messo il controllo se securityMaterial è null o meno, ma non lo posso lasciare 
                    //perchè la _AssociationResponse può essere usata con o senza securityMaterial a secondo che si sia 
                    //in High Level Security o no. Negli altri casi inceve il controllo è utile perchè le DedAPDU e 
                    //GloAPDU possono essere usate solo con la High Level Security.
                    value = new _AssociationResponse(XMLParser.XMLAssociationResponse, pdu, securityMaterial);
                    break;
                case 200:
                    if (securityMaterial != null)
                    {
                        value = new _GloGetRequest(XMLParser.XMLGloGetRequest, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 201:
                    if (securityMaterial != null)
                    {
                        value = new _GloSetRequest(XMLParser.XMLGloSetRequest, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 202:
                    if (securityMaterial != null)
                    {
                        value = new _GloEventNotificationRequest(XMLParser.XMLGloEventNotificationRequest, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 203:
                    if (securityMaterial != null)
                    {
                        value = new _GloActionRequest(XMLParser.XMLGloActionRequest, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys (TAG=203)");
                    }
                    break;
                case 204:
                    if (securityMaterial != null)
                    {
                        value = new _GloGetResponse(XMLParser.XMLGloGetResponse, pdu, ref securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 205:
                    if (securityMaterial != null)
                    {
                        value = new _GloSetResponse(XMLParser.XMLGloSetResponse, pdu, ref securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 207:
                    if (securityMaterial != null)
                    {
                        value = new _GloActionResponse(XMLParser.XMLGloActionResponse, pdu, ref securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 208:
                    //DEBUG, il SAC non riceverà mai una DedGetRequest, ma è utile per il tool che decifra le trame.
                    if (securityMaterial != null)
                    {
                        value = new _DedGetRequest(XMLParser.XMLDedGetRequest, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 209:
                    //DEBUG, il SAC non riceverà mai una DedSetRequest, ma è utile per il tool che decifra le trame.
                    if (securityMaterial != null)
                    {
                        value = new _DedSetRequest(XMLParser.XMLDedSetRequest, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 211:
                    //DEBUG, il SAC non riceverà mai una DedActionRequest, ma è utile per il tool che decifra le trame.
                    if (securityMaterial != null)
                    {
                        value = new _DedActionRequest(XMLParser.XMLDedActionRequest, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 212:
                    if (securityMaterial != null)
                    {
                        value = new _DedGetResponse(XMLParser.XMLDedGetResponse, pdu, ref securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 213:
                    if (securityMaterial != null)
                    {
                        value = new _DedSetResponse(XMLParser.XMLDedSetResponse, pdu, ref securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                case 215:
                    if (securityMaterial != null)
                    {
                        value = new _DedActionResponse(XMLParser.XMLDedActionResponse, pdu, ref securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;
                //---------------------------------------------------------
                case 216:
                    value = new _ExceptionResponse(XMLParser.XMLExceptionResponse, pdu);
                    break;

                case 219:
                    if (securityMaterial != null)
                    {
                        value = new _GeneralCipheredPDU(XMLParser.XMLGloGeneral, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;

                case 220:
                    if (securityMaterial != null)
                    {
                        //value = new _GeneralCipheredPDU(XMLParser.XMLDedGeneral, pdu, ref securityMaterial);
                        value = new _GeneralCipheredPDU(XMLParser.XMLDedGeneral, pdu, securityMaterial);
                    }
                    else
                    {
                        throw new XmlPduException("_COSEMpdu (from pdu) : missing encryption and authentication keys");
                    }
                    break;

                case 255:
                    value = new _Data(XMLParser.XMLData, pdu);
                    break;
                default:
                    throw new XmlPduException("_COSEMpdu (from pdu) : illegal tag " + tag.ToString());
            }
        }

        public override void ToPdu(PduOutputStream pdu)
        {
            pdu.WriteByte((byte) tag);
            value.ToPdu(pdu);
        }

        public override void ToXml(XmlStringBuffer xml)
        {
            if (xmlId != XMLParser.XMLIgnore)
            {
                xml.xmlOpenTagLn(xmlId);
                    xml.incIndent();
                    value.ToXml(xml);
                    xml.decIndent();
                    xml.xmlCloseTagLn(xmlId);
            }
            else
                value.ToXml(xml);
        }

#if(USEPATH)
        public override void BuildPath()
        {
            this.pdus_ = new Dictionary<string, CosemPduBase>(1);
            switch (tag)
            {
                case 1:
                    this.pdus_.Add("InitiateRequest", value);
                    break;
                case 5:
                    this.pdus_.Add("ReadRequest", value);
                    break;
                case 6:
                    this.pdus_.Add("WriteRequest", value);
                    break;
                case 8:
                    this.pdus_.Add("InitiateResponse", value);
                    break;
                case 12:
                    this.pdus_.Add("ReadResponse", value);
                    break;
                case 13:
                    this.pdus_.Add("WriteResponse", value);
                    break;
                case 14:
                    this.pdus_.Add("ConfirmedServiceError", value);
                    break;
                case 22:
                    this.pdus_.Add("UnconfirmedWriteRequest", value);
                    break;
                case 24:
                    this.pdus_.Add("InformationReportRequest", value);
                    break;
                case 192:
                    this.pdus_.Add("GetRequest", value);
                    break;
                case 193:
                    this.pdus_.Add("SetRequest", value);
                    break;
                case 194:
                    this.pdus_.Add("EventNotificationRequest", value);
                    break;
                case 195:
                    this.pdus_.Add("ActionRequest", value);
                    break;
                case 196:
                    this.pdus_.Add("GetResponse", value);
                    break;
                case 197:
                    this.pdus_.Add("SetResponse", value);
                    break;
                case 199:
                    this.pdus_.Add("ActionResponse", value);
                    break;
                case 96:
                    this.pdus_.Add("AssociationRequest", value);
                    break;
                case 97:
                    this.pdus_.Add("AssociationResponse", value);
                    break;
                case 216:
                    this.pdus_.Add("ExceptionResponse", value);
                    break;
                case 255:
                    this.pdus_.Add("Data", value);
                    break;
                default:
                    throw new XmlPduException("_COSEMpdu (BuildPath) : illegal tag " + tag.ToString());
            }

            value.BuildPath();
        }
#endif

    }
}