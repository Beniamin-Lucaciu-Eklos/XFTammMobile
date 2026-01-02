using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Protocols
{

    public enum CipheringType
    {
        None = 0,
        Dedicated,
        Global,
        DedGeneral,
        GloGeneral,
        GloGeneralUNITS,
    }
    public abstract class DlmsNameReference
    {
        /// <summary>
        /// Nodo del documento XML che contiene i risultati della risposta
        /// </summary>
        public string ResultsNodeForDataBlocks;
        public CipheringType Ciphering = CipheringType.None;
        public string SystemTitle = null;  //Di tipo stringa per limitare le conversioni da byte[] a string per l'XML

        public abstract string BuildXmlAssocationSecurityNo(ushort ProposedPduSize);
        public abstract string BuildXmlAssocationSecurityLow(string passwordAsOctestString, ushort proposedMaxPduSize, SecurityMaterial sm);
        public abstract string BuildXmlAssocationSecurityHigh(SecurityMaterial sm, ushort proposedMaxPduSize);

        public abstract bool ChangeTimeSelectorBuilder(TimeRangeSelectorType st);
        public abstract bool ChangeIndexSelectorBuilder(IndexSelectorType st);

        public string BuildXmlReleaseRequest()
        {
            return "<ReleaseRequest></ReleaseRequest>";
        }
        public string BuildXmlReleaseRequest(ReleaseRequestReason rrr)
        {
            return (rrr == ReleaseRequestReason.noreason) ?
                BuildXmlReleaseRequest() :
                string.Format("<ReleaseRequest><ReleaseRequestReason Value='{0:X2}' /></ReleaseRequest>", (byte)rrr);
        }

        public abstract string GetWriteResult(XmlDocument xDoc);

        public string BuildXmlGetRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId)
        {
            return BuildXmlGetRequest(InvokeId, dlmsObject, attrId, string.Empty);
        }
        //Per ora non è usata, sostituita con la BuildXmlNormalSetRequest che accetta una lista di DlmsDataParameter invece del singolo parametro stringa
        //public string BuildXmlNormalSetRequest(DlmsFullObject dlmsObject, DlmsAttributeId attributeId, string value)
        //{
        //    DlmsDataType dataType = dlmsObject.oProperty.GetAttributeDataType(attributeId);
        //    List<DlmsDataParameter> ldp = new List<DlmsDataParameter>();
        //    ldp.Add(new DlmsDataParameter(dataType, value));
        //    return BuildXmlNormalSetRequest(dlmsObject, attributeId, ldp);
        //}

        public abstract string BuildXmlGetRequestEntry(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, UInt32 first, UInt32 last);
        //public abstract string BuildXmlGetRequestEntry(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, UInt32 first, UInt32 last, bool isAEM);
        public abstract string BuildXmlGetRequestRange(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, DateTime beginDateTime, DateTime endDateTime);
        public abstract string BuildXmlGetRequestRange(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, string xmlSelector);
        public abstract string BuildXmlActionRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters);
        public abstract string BuildXmlSetRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters);

        public abstract string BuildXmlGetRequestWithList(byte InvokeId, IEnumerable<DlmsObjectDescriptor> Requests);

        public abstract string BuildXmlRequestForNextDataBlock(byte invokeIdAndpriority, uint blockNumber);
        public abstract string BuildXmlGetRequestForMultiAttributes(byte InvokeId, DlmsObjectAttributeCouple[] couples);

        public static string BuildRangeSelector(DlmsFullObject fullId, DlmsAttributeId attrId, object beginFrom, object endTo)
        {
            string sXmlSelector = string.Format(
                @"<Structure Qty='0004' >
                    <LongUnsigned Value='{0}' />
                    <OctetString Value='{1}' />                                                              
                    <Integer Value='{2:X2}' />
                    <LongUnsigned Value='0000' />
                  </Structure>", DlmsObject.ClassString(fullId.oProperty.Class), DlmsObject.LogicalNameHexadecimal(fullId.oId), (byte)attrId);
            DlmsDataType dt = fullId.oProperty.GetAttributeDataType(attrId);
            if (dt == DlmsDataType.DoubleLong ||
                dt == DlmsDataType.DoubleLongUnsigned ||
                dt == DlmsDataType.FloatingPoint ||
                dt == DlmsDataType.Float32 ||
                dt == DlmsDataType.OctetString ||
                dt == DlmsDataType.VisibleString ||
                dt == DlmsDataType.Integer ||
                dt == DlmsDataType.Long ||
                dt == DlmsDataType.Unsigned ||
                dt == DlmsDataType.LongUnsigned ||
                dt == DlmsDataType.Long64 ||
                dt == DlmsDataType.Long64Unsigned ||
                dt == DlmsDataType.Float64 ||
                dt == DlmsDataType.DateTime ||
                dt == DlmsDataType.Date ||
                dt == DlmsDataType.Time)
            {
                sXmlSelector += GetCompleteXml(dt, beginFrom);
                sXmlSelector += GetCompleteXml(dt, endTo);
            }
            else
                throw new Exception(string.Format("Dlms DataType '{0}' is not allowed for a range selector", fullId.oProperty.GetAttributeDataType(attrId)));


            //switch (dt)
            //{
            //    case DlmsDataType.DoubleLong:
            //    case DlmsDataType.DoubleLongUnsigned:
            //    case DlmsDataType.FloatingPoint:
            //    case DlmsDataType.Float32:
            //    case DlmsDataType.OctetString:
            //    case DlmsDataType.VisibleString:
            //    case DlmsDataType.Integer:
            //    case DlmsDataType.Long:
            //    case DlmsDataType.Unsigned:
            //    case DlmsDataType.LongUnsigned:
            //    case DlmsDataType.Long64:
            //    case DlmsDataType.Long64Unsigned:
            //    case DlmsDataType.Float64:
            //    case DlmsDataType.DateTime:
            //    case DlmsDataType.Date:
            //    case DlmsDataType.Time:
            //        sXmlSelector += Dlms_DataManager.GetCompleteXml(dt, beginFtom);
            //        sXmlSelector += Dlms_DataManager.GetCompleteXml(dt, endTo);
            //        break;
            //    default:
            //        throw new Exception(string.Format("Dlms DataType '{0}' is not allowed for a range selector", fullId.oProperty.GetAttributeDataType(attrId)));
            //}
            return sXmlSelector;
        }

        protected abstract string BuildXmlGetRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, String sXmlselector);

        protected static string BuildXmlDataParameter(List<DlmsDataParameter> lParameters)
        {
            //Attenzione. Affinchè questo metodo funzioni la lista di parametri deve contenere soltanto parametri
            //semplici (non array o strutture) oppure deve essere stata costruita con un DataParametersBuilder
            if (lParameters == null)
                return string.Empty;
            string sResult = string.Empty;
            for (int i = 0; i < lParameters.Count; i++)
            {
                if (lParameters[i].type == DlmsDataType.Array)
                {
                    int nQ = int.Parse(lParameters[i].value);
                    sResult += "<Array Qty='" + nQ.ToString("X4") + "'>";
                    sResult += BuildXmlDataParameter(lParameters[i].paramList);
                    //i += nQ;
                    sResult += "</Array>";
                }
                else if (lParameters[i].type == DlmsDataType.Structure)
                {
                    int nQ = int.Parse(lParameters[i].value);
                    sResult += "<Structure Qty='" + nQ.ToString("X4") + "'>";
                    sResult += BuildXmlDataParameter(lParameters[i].paramList);
                    //i += nQ;
                    sResult += "</Structure>";
                }
                else if (lParameters[i].type == DlmsDataType.CompactArray)
                {
                    int nQ = int.Parse(lParameters[i].value);
                    sResult += "<CompactArray Qty='" + nQ.ToString("X4") + "'>";
                    sResult += BuildXmlDataParameter(lParameters[i].paramList);
                    //i += nQ;
                    sResult += "</CompactArray>";
                }
                else
                {
                    //Under TEST       string convertedValue = Dlms_DataManager.StringToCosemHexString(lParameters[i].type, lParameters[i].value);
                    string convertedValue = lParameters[i].value;
                    sResult += string.Format("<{0} Value='{1}' />", lParameters[i].type, convertedValue);
                }
            }
            return sResult;
        }

        private static string GetCompleteXml(DlmsDataType dt, object value)
        {
            switch (dt)
            {
                case DlmsDataType.DoubleLong:
                    return string.Format("<DoubleLong Value='{0:X8}' />", (Int32)value);
                case DlmsDataType.DoubleLongUnsigned:
                    return string.Format("<DoubleLongUnsigned Value='{0:X8}' />", (UInt32)value);
                case DlmsDataType.FloatingPoint:
                    return string.Format("<FloatingPoint Value='{0}' />", Dlms_DataManager.FloatToHexString((float)value));
                case DlmsDataType.Float32:
                    return string.Format("<Float32 Value='{0}' />", Dlms_DataManager.FloatToHexString((float)value));
                case DlmsDataType.OctetString:
                    return string.Format("<OctetString Value='{0}' />", StringByteHelper.ByteArrayToString((byte[])value));
                case DlmsDataType.VisibleString:
                    return string.Format("<VisibleString Value='{0}' />", (string)value);
                case DlmsDataType.Integer:
                    return string.Format("<Integer Value='{0:X2}' />", (sbyte)value);
                case DlmsDataType.Long:
                    return string.Format("<Long Value='{0:X4}' />", (Int16)value);
                case DlmsDataType.Unsigned:
                    return string.Format("<Unsigned Value='{0:X2}' />", (byte)value);
                case DlmsDataType.LongUnsigned:
                    return string.Format("<LongUnsigned Value='{0:X4}' />", (UInt16)value);
                case DlmsDataType.Long64:
                    return string.Format("<Long64 Value='{0:X16}' />", (Int64)value);
                case DlmsDataType.Long64Unsigned:
                    return string.Format("<Long64Unsigned Value='{0:X16}' />", (UInt64)value);
                case DlmsDataType.Float64:
                    return string.Format("<Float64 Value='{0}' />", Dlms_DataManager.DoubleToHexString((double)value));
                case DlmsDataType.DateTime:
                case DlmsDataType.Date:
                case DlmsDataType.Time:
                    throw new Exception(dt.ToString() + (" not implemented yet"));
                default:
                    throw new Exception(dt.ToString() + (" not implemented yet"));
            }
        }
    }

    //     L O G I C A L    ---------------------------------------------------------------------------------------------------

    public class DlmsLogicalNameReference : DlmsNameReference
    {
        /// <summary>
        /// Oggetto su cui operare la selezione con il parametri indicati dalla SelectiveAccess: Itron usa i suoi
        /// </summary>
        public TimeRangeSelectorBuilder TimeRangeBuilder = new TimeRangeSelectorBuilder();
        public IndexSelectorBuilder IndexBuilder = new IndexSelectorBuilder();

        public DlmsLogicalNameReference()
        {
            base.ResultsNodeForDataBlocks = "//GetResponsewithDataBlock/Result";
            //Comprende entrambe le seguenti possibilità
            //"/GetResponse/GetResponsewithDataBlock/Result";
            //"/DedGetResponse/GetResponse/GetResponsewithDataBlock/Result";
        }

        public override string GetWriteResult(XmlDocument xDoc)
        {
            XmlNode nodeResult = xDoc.SelectSingleNode("//Result/@Value");
            if (nodeResult != null)
            {
                string strValue = nodeResult.Value;
                if (!string.IsNullOrEmpty(strValue))    //Simone: questa condizione non si dovrebbe verificare praticamente mai
                    return strValue;
            }
            return null;
        }

        #region Implementazione delle richieste di associazione ---------------------------------------------------------------

        public override string BuildXmlAssocationSecurityNo(ushort ProposedPduSize)
        {
            return string.Format(
                   @"<AssociationRequest>
                       <ApplicationContextName Value='LN' />
                       <InitiateRequest>
                         <ProposedDlmsVersionNumber Value='06' />
                         <ProposedConformance>
                           <ConformanceBit Name='Action' />
                           <ConformanceBit Name='SelectiveAccess' />
                           <ConformanceBit Name='Set' />
                           <ConformanceBit Name='Get' />
                           <ConformanceBit Name='MultipleReferences' />
                           <ConformanceBit Name='BlockTransferWithGet' />
                         </ProposedConformance>
                         <ProposedMaxPduSize Value='{0:X4}' />
                       </InitiateRequest>
                     </AssociationRequest>",
                ProposedPduSize);
        }

        public override string BuildXmlAssocationSecurityLow(string passwordAsOctestString, ushort proposedMaxPduSize, SecurityMaterial sm)
        {
            string initiate_request = BuildInitiateRequest(proposedMaxPduSize);
            string aptitle = string.Empty;
            string application_context_name = "LN";
            if (sm != null)
            {
                initiate_request = EncryptUserInfo(initiate_request, sm);
                aptitle = string.Format("<CallingApTitle Value='{0}' />", StringByteHelper.ByteArrayToString(sm.localSystemTitle));
                application_context_name = "Logical_Name_Referencing_With_Ciphering";
            }
            return string.Format(
                  @"<AssociationRequest>
                      <ApplicationContextName Value='{3}' />{2}
                      <SenderACSERequirements Value='1' />
                      <MechanismName Value='LOW_SECURITY' />
                      <CallingAuthenticationValue Value='{0}' />
                      {1}
                    </AssociationRequest>",
                passwordAsOctestString.ToUpper(),
                initiate_request,
                aptitle,
                application_context_name);
        }

        private string BuildInitiateRequest(ushort proposedMaxPduSize)
        {
            return string.Format(
                @"<InitiateRequest>
                        <ProposedDlmsVersionNumber Value='06' />
                        <ProposedConformance>
                          <ConformanceBit Name='Action' />
                          <ConformanceBit Name='SelectiveAccess' />
                          <ConformanceBit Name='Set' />
                          <ConformanceBit Name='Get' />
                          <ConformanceBit Name='MultipleReferences' />
                          <ConformanceBit Name='BlockTransferWithGet' />
                          </ProposedConformance>
                        <ProposedMaxPduSize Value='{0:X4}' />
                      </InitiateRequest>",
                proposedMaxPduSize);
        }
        private string EncryptUserInfo(string user_info, SecurityMaterial sm)
        {
            if (sm.dedicatedEncryptionKey != null)
                user_info = string.Format("<InitiateRequest><DedicatedKey Value='{0}' />{1}", StringByteHelper.ByteArrayToString(sm.dedicatedEncryptionKey), user_info.Substring(17));
            return "<GloInitiateRequest>" + user_info + "</GloInitiateRequest>";
        }

        public override string BuildXmlAssocationSecurityHigh(SecurityMaterial sm, ushort proposedMaxPduSize)
        {
            return string.Format(
                  @"<AssociationRequest>
                      <ApplicationContextName Value='Logical_Name_Referencing_With_Ciphering' />
                      <CallingApTitle Value='{0}' />
                      <SenderACSERequirements Value='1' />
                      <MechanismName Value='COSEM_High_Level_Security_Mechanism_Name_Using_GMAC' />
                      <CallingAuthenticationValue Value='{1}' />
                      <GloInitiateRequest>
                        <InitiateRequest>
                          <DedicatedKey Value='{2}' />
                          <ProposedDlmsVersionNumber Value='06' />
                          <ProposedConformance>
                            <ConformanceBit Name='Action' />
                            <ConformanceBit Name='SelectiveAccess' />
                            <ConformanceBit Name='Set' />
                            <ConformanceBit Name='Get' />
                            <ConformanceBit Name='MultipleReferences' />
                            <ConformanceBit Name='BlockTransferWithGet' />
                          </ProposedConformance>
                          <ProposedMaxPduSize Value='{3:X4}' />
                        </InitiateRequest>
                      </GloInitiateRequest>
                    </AssociationRequest>",
                StringByteHelper.ByteArrayToString(sm.localSystemTitle),
                StringByteHelper.ByteArrayToString(sm.ctos),
                StringByteHelper.ByteArrayToString(sm.dedicatedEncryptionKey),
                proposedMaxPduSize);
        }

        #endregion

        #region Get Requests --------------------------------------------------------------------------------------------------

        /// <summary>
        /// Preparazione codice XML per invocazione letture con selezione. La selezione è sull'entry.
        /// </summary>
        /// <param name="objectId">Oggetto DLMS da leggere</param>
        /// <param name="methodId">Numero di attributo da leggere</param>
        /// <param name="first">Indice del primo elemento da leggere</param>
        /// <param name="last">Indice dell'ultiimo elemento da leggere</param>
        /// <returns>Stringa di codice XML</returns>
        public override string BuildXmlGetRequestEntry(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, UInt32 first, UInt32 last)
        {
            string sSelectionEntry = string.Format(
                    @"<AccessSelection>
                        <AccessSelector Value='02' />
                        <AccessParameters>
                          {0}
                        </AccessParameters>
                      </AccessSelection>",
                     IndexBuilder.Select(first, last));
            return BuildXmlGetRequest(InvokeId, dlmsObject, attrId, sSelectionEntry);
        }

        /// <summary>
        /// Preparazione codice XML per invocazione letture con selezione. La selezione è sulla data.
        /// </summary>
        /// <param name="objectId">Oggetto DLMS da leggere</param>
        /// <param name="methodId">Numero di attributo da leggere</param>
        /// <param name="beginDateTime">Timestamp minimo degli elementi da leggere</param>
        /// <param name="endDateTime">Timestamp massimo degli elementi da leggere</param>
        /// <returns>Stringa di codice XML</returns>
        public override string BuildXmlGetRequestRange(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, DateTime beginDateTime, DateTime endDateTime)
        {
            string selector = TimeRangeBuilder.Select(beginDateTime, endDateTime);
            return BuildXmlGetRequestRange(InvokeId, dlmsObject, attrId, selector);
        }

        public override string BuildXmlGetRequestRange(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, string xmlSelector)
        {
            string sSelectionStructure =
                    @"<AccessSelection>
                        <AccessSelector Value='01' />
                        <AccessParameters>
                          <Structure Qty='0004' >" +
                            xmlSelector +
                   @"       <Array Qty='0000' >
                            </Array>
                          </Structure>
                        </AccessParameters>
                      </AccessSelection>";
            return BuildXmlGetRequest(InvokeId, dlmsObject, attrId, sSelectionStructure);
        }

        public override string BuildXmlRequestForNextDataBlock(byte invokeIdAndpriority, uint blockNumber)
        {
            string innerRequestString = UncipheredRequestForNextDataBlock(invokeIdAndpriority, blockNumber);
            return RequestIncapsulate(innerRequestString, "Get");
        }

        public override string BuildXmlGetRequestForMultiAttributes(byte InvokeId, DlmsObjectAttributeCouple[] couples)
        {
            string innerRequestString = UncipheredGetRequestForMultiAttributes(InvokeId, couples);
            return RequestIncapsulate(innerRequestString, "Get");

        }

        public override string BuildXmlGetRequestWithList(byte InvokeId, IEnumerable<DlmsObjectDescriptor> Requests)
        {
            string sCore =
             @"<GetRequest>
                 <GetRequestWithList>
                   <InvokeIdAndPriority Value='{0:X2}' />
                   <AttributeDescriptorList Qty='{1:X4}' >
                     {2}
                   </AttributeDescriptorList>
                 </GetRequestWithList>
               </GetRequest>";
            string sElement =
                   @"<_AttributeDescriptorWithSelection>
                       <AttributeDescriptor>
                         <ClassId Value='{0}' />
                         <InstanceId Value='{1}' />
                         <AttributeId Value='{2:X2}' />
                       </AttributeDescriptor>
                     </_AttributeDescriptorWithSelection>";
            StringBuilder sText = new StringBuilder();
            int cnt = 0;
            foreach (DlmsObjectDescriptor item in Requests)
            {
                sText.AppendFormat(sElement, DlmsObject.ClassString(item.ObisCode.oProperty.Class), DlmsObject.LogicalNameHexadecimal(item.ObisCode.oId), (byte)item.AttribId);
                cnt++;
            }
            string innerRequestString = string.Format(sCore, InvokeId & 0xCF | 0xC0, cnt, sText);
            return RequestIncapsulate(innerRequestString, "Get");
        }

        //Metodi privati o protetti -------------------------------------------------------------------------------------------

        protected override string BuildXmlGetRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, String sXmlselector)
        {
            string innerRequestString = UncipheredGetRequest(InvokeId, dlmsObject, attrId, sXmlselector);
            return RequestIncapsulate(innerRequestString, "Get");
        }

        private string UncipheredGetRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, String sXmlselector)
        {
            string sTail =
                    @"
                      </GetRequestNormal>
                     </GetRequest>";
            string sHead = string.Format(
                    @"<GetRequest>
                       <GetRequestNormal>
                         <InvokeIdAndPriority Value='{0:X2}' />
                         <AttributeDescriptor>
                           <ClassId Value='{1:X}' />
                           <InstanceId Value='{2}' />
                           <AttributeId Value='{3:X}' />
                         </AttributeDescriptor>",
                 InvokeId & 0xCF | 0xC0,
                 dlmsObject.oProperty.Class,
                 DlmsObject.LogicalNameHexadecimal(dlmsObject.oId),
                 attrId);
            return sHead + sXmlselector + sTail;
            //string retVal;
            //if (string.IsNullOrEmpty(sXmlselector))
            //{
            //    retVal = sHead + sTail;
            //}
            //else
            //{
            //    retVal = sHead + sXmlselector + sTail;
            //}

            //return retVal;
        }

        private string UncipheredRequestForNextDataBlock(byte invokeIdAndpriority, uint blockNumber)
        {
            return string.Format(
                    @"<GetRequest>
                      <GetRequestForNextDataBlock>
                        <InvokeIdAndPriority Value='{0:X2}' />
                        <BlockNumber Value='{1:X8}' />
                      </GetRequestForNextDataBlock>
                    </GetRequest>",
              invokeIdAndpriority & 0xCF | 0xC0,
              blockNumber);
        }

        private string UncipheredGetRequestForMultiAttributes(byte InvokeId, DlmsObjectAttributeCouple[] couples)
        {
            LoggerManager.Debug("Requesting {0} attributes", couples.Length);

            string multiAttributeRequestHeader =
                    @"<GetRequest>
                      <GetRequestWithList>
                        <InvokeIdAndPriority Value='{0:X2}' />
                        <AttributeDescriptorList Qty='{1:X}'>";


            string multiAttributeRequestElement =
                          @"
                          <_AttributeDescriptorWithSelection>
                            <AttributeDescriptor>
                              <ClassId Value='{0:X}' />
                              <InstanceId Value='{1}' />
                              <AttributeId Value='{2:X}' />
                            </AttributeDescriptor>
                          </_AttributeDescriptorWithSelection>";


            string multiAttributeRequestTrailer =
                      @"
                        </AttributeDescriptorList>
                      </GetRequestWithList>
                    </GetRequest>";


            //DlmsObjectProperties2 props;

            string retString = string.Format(multiAttributeRequestHeader, InvokeId & 0xCF | 0xC0, couples.Length);
            foreach (DlmsObjectAttributeCouple couple in couples)
            {
                //props = DlmsObjectInfo2.GetInfo(couple.dlmsObject);
                retString = retString + string.Format(multiAttributeRequestElement, couple.dlmsObject.oProperty.Class, DlmsObject.LogicalNameHexadecimal(couple.dlmsObject.oId), couple.dlmsAttrId);
            }
            retString = retString + multiAttributeRequestTrailer;

            //LoggerManager.Debug("retString = {0}", retString);

            //Questa è la stringa completa:
            //            string multiAttributeRequest =
            //                    @"<GetRequest>
            //                      <GetRequestWithList>
            //                        <InvokeIdAndPriority Value='81' />
            //                        <AttributeDescriptorList Qty='0002' >
            //                          <_AttributeDescriptorWithSelection>
            //                            <AttributeDescriptor>
            //                              <ClassId Value='{0:X}' />
            //                              <InstanceId Value='{1}' />
            //                              <AttributeId Value='{2:X}' />
            //                            </AttributeDescriptor>
            //                          </_AttributeDescriptorWithSelection>
            //                          <_AttributeDescriptorWithSelection>
            //                            <AttributeDescriptor>
            //                              <ClassId Value='{3:X}' />
            //                              <InstanceId Value='{4}' />
            //                              <AttributeId Value='{5:X}' />
            //                            </AttributeDescriptor>
            //                          </_AttributeDescriptorWithSelection>
            //                        </AttributeDescriptorList>
            //                      </GetRequestWithList>
            //                    </GetRequest>";

            return retString;
        }


        private string RequestIncapsulate(string innerRequestString, string requestType)
        {
            switch (Ciphering)
            {
                case CipheringType.Dedicated:
                    innerRequestString = string.Format(
                 @"<Ded{1}Request>
                     {0}
                   </Ded{1}Request>",
                innerRequestString, requestType);
                    break;

                case CipheringType.Global:
                    innerRequestString = string.Format(
                 @"<Glo{1}Request>
                     {0}
                   </Glo{1}Request>",
                 innerRequestString, requestType);
                    break;

                case CipheringType.GloGeneralUNITS:
                    innerRequestString = string.Format(
                 @"<GloGeneral>
                     <OctetString Value='' />
                     {0}
                   </GloGeneral>",
                 innerRequestString);
                    break;

                case CipheringType.GloGeneral:
                    innerRequestString = string.Format(
                 @"<GloGeneral>
                     <OctetString Value='{1}' />
                     {0}
                   </GloGeneral>",
                 innerRequestString, SystemTitle);
                    break;

                case CipheringType.DedGeneral:
                    innerRequestString = string.Format(
                 @"<DedGeneral>
                     <OctetString Value='{1}' />
                     {0}
                   </DedGeneral>",
                 innerRequestString, SystemTitle);
                    break;
            }
            return innerRequestString;
        }

        #endregion

        #region Action Requests -----------------------------------------------------------------------------------------------

        /// <summary>
        /// Preparazione codice XML per invocazione metodi. I parametri passati sono inseriti direttamente nel campo methodParameters
        /// e codificati tramite la BuildXmlDataParameter con la corretta gestione di Array e Strutture
        /// </summary>
        /// <param name="objectId">Oggetto DLMS di cui invocare il metodo</param>
        /// <param name="methodId">Numero di metodo da invocare</param>
        /// <param name="methodParameters">Lista di parametri</param>
        /// <returns>Stringa di codice XML</returns>
        public override string BuildXmlActionRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            //Attenzione. Quando faccio la associazione nella high level security devo chiamare il metodo reply_to_HLS_authentication 
            //(method id = 1) della current association, e quella deve essere una ActionRequest semplice. 
            //Perciò qui devo fare la distinzione.

            string innerRequestString = UncipheredActionRequest(InvokeId, dlmsObject, methodId, methodParameters);
            if (!(Ciphering == CipheringType.None || (dlmsObject.oId == DlmsObjectId.CurrentAssociation) && (methodId == DlmsMethodId.Method1)))
            {
                //innerRequestString = ActionRequestIncapsulate(innerRequestString);
                innerRequestString = RequestIncapsulate(innerRequestString, "Action");
            }
            return innerRequestString;
        }

        //Metodi privati o protetti -------------------------------------------------------------------------------------------

        private string UncipheredActionRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            //Parametri
            string methodInvocationParametersStr = string.Empty;
            if (methodParameters != null && methodParameters.Count > 0)
            {
                methodInvocationParametersStr =
                    @"<MethodInvocationParameters>
                            {0}
                    </MethodInvocationParameters>";
                string innerParameters = BuildXmlDataParameter(methodParameters);
                methodInvocationParametersStr = string.Format(methodInvocationParametersStr, innerParameters);
            }
            return string.Format(
                    @"<ActionRequest>
                      <ActionRequestNormal>
                        <InvokeIdAndPriority Value='{0:X2}' />
                        <MethodDescriptor>
                          <ClassId Value='{1:X}' />
                          <InstanceId Value='{2}' />
                          <MethodId Value='{3:X}' />
                        </MethodDescriptor>
                        {4}
                      </ActionRequestNormal>
                    </ActionRequest>",
                  InvokeId & 0xCF | 0xC0,
                  dlmsObject.oProperty.Class,
                  DlmsObject.LogicalNameHexadecimal(dlmsObject.oId),
                  methodId,
                  methodInvocationParametersStr);
        }

        #endregion

        #region Set Requests --------------------------------------------------------------------------------------------------

        /// <summary>
        /// Preparazione codice XML per invocazione scritture. I parametri passati sono inseriti direttamente nel campo setParameters
        /// e codificati tramite la BuildXmlDataParameter con la corretta gestione di Array e Strutture
        /// </summary>
        /// <param name="objectId">Oggetto DLMS su cui si desidera scrivere</param>
        /// <param name="methodId">Numero di attributo da scrivere</param>
        /// <param name="methodParameters">Lista di parametri</param>
        /// <returns>Stringa di codice XML</returns>
        public override string BuildXmlSetRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            string innerRequestString = UncipheredSetRequest(InvokeId, dlmsObject, attributeId, setParameters);
            //return SetRequestIncapsulate(innerRequestString);
            return RequestIncapsulate(innerRequestString, "Set");
        }

        //Metodi privati o protetti -------------------------------------------------------------------------------------------

        private string UncipheredSetRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            string parameters = BuildXmlDataParameter(setParameters);
            if (string.IsNullOrEmpty(parameters))
                throw new ArgumentException("Missing parameters for Dlms object id " + DlmsObject.LogicalNameHexadecimal(dlmsObject.oId));

            string normalRequest = string.Format(
                    @"<SetRequest>
                      <SetRequestNormal>
                        <InvokeIdAndPriority Value='{0:X2}' />
                        <AttributeDescriptor>
                          <ClassId Value='{1:X}' />
                          <InstanceId Value='{2}' />
                          <AttributeId Value='{3:X}' />
                        </AttributeDescriptor>
                        <Value>
                          {4}
                        </Value>
                      </SetRequestNormal>
                    </SetRequest>",
                  InvokeId & 0xCF | 0xC0,
                  dlmsObject.oProperty.Class,
                  DlmsObject.LogicalNameHexadecimal(dlmsObject.oId),
                  attributeId,
                  parameters);
            return normalRequest;
        }

        #endregion

        #region Time Range Selector Builders

        public override bool ChangeTimeSelectorBuilder(TimeRangeSelectorType st)
        {
            switch (st)
            {
                case TimeRangeSelectorType.Clock:
                    TimeRangeBuilder = new TimeRangeSelectorBuilder();
                    break;
                case TimeRangeSelectorType.Null:
                    TimeRangeBuilder = new TimeRangeSelectorBuilderItronCig();
                    break;
                case TimeRangeSelectorType.Unix:
                    TimeRangeBuilder = new TimeRangeSelectorBuilderUniTs();
                    break;
                //case TimeRangeSelectorType.Digicom:
                //    TimeRangeBuilder = new TimeRangeSelectorBuilderUniTsBadFormat();
                //    break;                    
                default:
                    return false;
            }
            return true;
        }

        public class TimeRangeSelectorBuilder
        {
            public virtual string Select(DateTime beginTimestamp, DateTime endTimestamp)
            {
                return string.Format(@"
                      <Structure Qty='0004' >
                        <LongUnsigned Value='0008' />
                        <OctetString Value='0000010000FF' />                                                              
                        <Integer Value='02' />
                        <LongUnsigned Value='0000' />
                      </Structure>
                      <OctetString Value='{0}' />
                      <OctetString Value='{1}' />",
                      Dlms_DataManager.DateTimeToCosemString(beginTimestamp), Dlms_DataManager.DateTimeToCosemString(endTimestamp));
            }
        }
        public class TimeRangeSelectorBuilderItronCig : TimeRangeSelectorBuilder
        {
            public override string Select(DateTime beginTimestamp, DateTime endTimestamp)
            {
                return string.Format(@"
                        <NullData />
                        <OctetString Value='{0}' />
                        <OctetString Value='{1}' />", Dlms_DataManager.DateTimeToCosemString(beginTimestamp), Dlms_DataManager.DateTimeToCosemString(endTimestamp));
            }
        }
        public class TimeRangeSelectorBuilderUniTs : TimeRangeSelectorBuilder
        {
            public override string Select(DateTime beginTimestamp, DateTime endTimestamp)
            {
                return string.Format(@"
                      <Structure Qty='0004' >
                        <LongUnsigned Value='0001' />
                        <OctetString Value='0000010100FF' />                                                              
                        <Integer Value='02' />
                        <LongUnsigned Value='0000' />
                      </Structure>
                      <DoubleLongUnsigned Value='{0:X8}' />
                      <DoubleLongUnsigned Value='{1:X8}' />",
                      EpochLibrary.Unix.FromDateTime(beginTimestamp),
                      EpochLibrary.Unix.FromDateTime(endTimestamp));
            }
        }

        //public class TimeRangeSelectorBuilderUniTsBadFormat : TimeRangeSelectorBuilder
        //{
        //    public override string Select(DateTime beginTimestamp, DateTime endTimestamp)
        //    {
        //        return string.Format(
        //            @"<Structure Qty='0004' >
        //                        <LongUnsigned Value='0008' />
        //                        <OctetString Value='0000010000FF' />                                                              
        //                        <Integer Value='02' />
        //                        <LongUnsigned Value='0000' />
        //                      </Structure>
        //                      <DoubleLongUnsigned Value='{0:X8}' />
        //                      <DoubleLongUnsigned Value='{1:X8}' />",
        //              (UInt32)SACObjects.Communications.CalendarHelper.DateTimeToUnixTime(beginTimestamp),
        //              (UInt32)SACObjects.Communications.CalendarHelper.DateTimeToUnixTime(endTimestamp));
        //    }
        //}

        #endregion

        #region Index Selector Builders

        public override bool ChangeIndexSelectorBuilder(IndexSelectorType st)
        {
            switch (st)
            {
                case IndexSelectorType.Standard:
                    IndexBuilder = new IndexSelectorBuilder();
                    break;
                case IndexSelectorType.CustomAEM:
                    IndexBuilder = new IndexSelectorBuilderCustomAEM();
                    break;
                case IndexSelectorType.CustomMoreAEM:
                    IndexBuilder = new IndexSelectorBuilderCustomMoreAem();
                    break;
                default:
                    throw new Exception("Invalid IndexSelectorType: " + st.ToString());
            }
            return true;
        }

        public class IndexSelectorBuilder
        {
            public virtual string Select(UInt32 begin, UInt32 end)
            {
                return string.Format(@"
                          <Structure Qty='0004' >                            
                            <DoubleLongUnsigned Value='{0:X8}' />
                            <DoubleLongUnsigned Value='{1:X8}' />
                            <LongUnsigned Value='0001' />
                            <LongUnsigned Value='0000' />
                          </Structure>",
                      begin, end);
            }
        }
        public class IndexSelectorBuilderCustomAEM : IndexSelectorBuilder
        {
            public override string Select(UInt32 begin, UInt32 end)
            {
                return string.Format(@"
                          <Structure Qty='0004' >
                            <DoubleLongUnsigned Value='{0:X8}' />
                            <DoubleLongUnsigned Value='{1:X8}' />
                            <DoubleLongUnsigned Value='00000000' />
                            <DoubleLongUnsigned Value='00000000' />
                          </Structure >",
                      begin, end);
            }
        }

        public class IndexSelectorBuilderCustomMoreAem : IndexSelectorBuilder  // Clyde CS
        {
            public override string Select(UInt32 begin, UInt32 end)
            {
                return string.Format(@"
                          <Structure Qty='0004' >
                            <DoubleLongUnsigned Value='{0:X8}' />
                            <DoubleLongUnsigned Value='{1:X8}' />
                            <LongUnsigned  Value='0000' />
                            <LongUnsigned  Value='0000' />
                          </Structure >",
                      begin, end);
            }
        }

        #endregion
    }

    //  S H O R T  ------------------------------------------------------------------------------------------------------------

    public class DlmsShortNameReference : DlmsNameReference
    {
        public DlmsShortNameReference()
        {
            ResultsNodeForDataBlocks = "/ReadResponse/DataBlockResult";
            objTable = new ShortNameReference();
        }

        public class CosemObjInfo
        {
            public int iAddress;
            public ushort usClass;
            public byte ClasVersion;
            public byte[] ObisCode;
            public override string ToString()
            {
                return ToString("D");
            }
            public string ToString(string param)
            {
                if (param.Substring(0, 1).ToUpper() == "X")
                {
                    return string.Format("{0:X2}.{1:X2}.{2:X2}.{3:X2}.{4:X2}.{5:X2}", ObisCode[0], ObisCode[1], ObisCode[2], ObisCode[3], ObisCode[4], ObisCode[5]);
                }
                return string.Format("{0}.{1}.{2}.{3}.{4}.{5}", ObisCode[0], ObisCode[1], ObisCode[2], ObisCode[3], ObisCode[4], ObisCode[5]);
            }
        }

        public class ShortNameReference
        {
            //TMBL [SHARED_SAC] Public for Tamm Mobile
            public Dictionary<ulong, CosemObjInfo> Data { get; private set; } = new Dictionary<ulong, CosemObjInfo>();

            public ShortNameReference(Dictionary<ulong, CosemObjInfo> data)
            {
                Data = data;
            }

            public ShortNameReference()
            {
                CosemObjInfo oi;
                //Association
                oi = new CosemObjInfo();
                oi.iAddress = 0xFA00;
                oi.usClass = 12;
                oi.ClasVersion = 0;
                oi.ObisCode = StringByteHelper.StringToByteArray("0000280000FF");
                Data.Add(Decode(oi.ObisCode), oi);
                //Script Table
                oi = new CosemObjInfo();
                oi.iAddress = 0xFB00;
                oi.usClass = 9;
                oi.ClasVersion = 0;
                oi.ObisCode = StringByteHelper.StringToByteArray("00000A007DFF");
                Data.Add(Decode(oi.ObisCode), oi);
                //SAP assignment
                oi = new CosemObjInfo();
                oi.iAddress = 0xFC00;
                oi.usClass = 17;
                oi.ClasVersion = 0;
                oi.ObisCode = StringByteHelper.StringToByteArray("0000290000FF");
                Data.Add(Decode(oi.ObisCode), oi);
                //COSEM logical device name
                oi = new CosemObjInfo();
                oi.iAddress = 0xFD00;
                oi.usClass = 1;
                oi.ClasVersion = 0;
                oi.ObisCode = StringByteHelper.StringToByteArray("00002A0000FF");
                Data.Add(Decode(oi.ObisCode), oi);
            }

            public ShortNameReference(XmlDocument xDoc)
                : this()
            {
                Config(xDoc);
            }

            public void Config(XmlDocument xDoc)
            {
                XmlNodeList resultNodes = xDoc.DocumentElement.SelectNodes("/ReadResponse/Data/Array/Structure");
                if (resultNodes == null)
                    return;
                Data.Clear();
                ulong OBISCodeValue = 0;
                string Obis = "";
                foreach (XmlNode item in resultNodes)
                {
                    try
                    {
                        CosemObjInfo oi = new CosemObjInfo();
                        oi.iAddress = int.Parse(item.SelectSingleNode("Long/@Value").Value, System.Globalization.NumberStyles.HexNumber);
                        oi.usClass = ushort.Parse(item.SelectSingleNode("LongUnsigned/@Value").Value, System.Globalization.NumberStyles.HexNumber);
                        oi.ClasVersion = byte.Parse(item.SelectSingleNode("Unsigned/@Value").Value, System.Globalization.NumberStyles.HexNumber);
                        Obis = item.SelectSingleNode("OctetString/@Value").Value;
                        oi.ObisCode = StringByteHelper.StringToByteArray(item.SelectSingleNode("OctetString/@Value").Value);
                        OBISCodeValue = Decode(oi.ObisCode);
                        if (OBISCodeValue != 0x00007F000000)    //Inactive Objects
                            Data.Add(OBISCodeValue, oi);
                    }
                    catch (Exception Ex)
                    {
                        LoggerManager.Warn($"OBIS {Obis} ({OBISCodeValue}): {Ex.Message}");
                    }
                }
            }

            private static ulong Decode(byte[] byaObisCode)
            {
                ulong OBISCodeValue = 0;
                for (int i = 0; i < 6; i++)
                {
                    OBISCodeValue = (OBISCodeValue << 8) + byaObisCode[i];
                }
                return OBISCodeValue;
            }
            public int Count { get { return Data.Count; } }
            public List<CosemObjInfo> GetList { get { return Data.Values.ToList<CosemObjInfo>(); } }
            public CosemObjInfo Get(ulong OBISvalue)
            {
                if (Data.ContainsKey(OBISvalue))
                    return Data[OBISvalue];
                return null;
            }
            public CosemObjInfo Get(byte[] OBISbytes)
            {
                return Get(Decode(OBISbytes));
            }
            public int GetAddress(ulong OBISvalue, int iAttr)
            {
                CosemObjInfo oTmp = Get(OBISvalue);
                if (oTmp == null)
                    return -1;
                //throw new Exception("OBIS non gestito");
                return oTmp.iAddress + 8 * (iAttr - 1);
            }
            public int GetAddress(byte[] OBISbytes, int iAttr)
            {
                return GetAddress(Decode(OBISbytes), iAttr);
            }
            //  Aggiornato al Blue Book 11th.               0     1     2     3     4     5     6     7     8     9
            public int[] iMethodBaseAddress = new int[] {  -2,   -1,   -2, 0x28, 0x38, 0x48, 0x30, 0x58, 0x60, 0x20,  //00
                                                         0x20, 0x10, 0x20,   -2,   -2, 0x60,   -2, 0x20, 0x40,   -1,  //10
                                                         0x50,   -1,   -1,   -1,   -1,   -2,   -1,   -1,   -1, 0x30,  //20
                                                           -2,   -2,   -2,   -2,   -2,   -2,   -2,   -2,   -2,   -2,  //30
                                                         0x38,   -1, 0x60,   -1,   -1,   -1,   -1,   -1, 0x60,   -2,  //40
                                                           -1, 0x10,   -1, 0x50,   -2,   -1,   -1,   -1,   -1,   -1,  //50
                                                           -2, 0x28,   -2,   -1, 0x28, 0x20,   -2, 0x80,   -2,   -2,  //60
                                                         0x20,   -1, 0x70,   -1,   -1,   -2,   -2,   -2,   -2,   -2,  //70
                                                         0x20, 0x28,   -1,   -1, 0x40, 0x30,   -1,   -2,   -2,   -2,  //80
                                                         0x60, 0x60,   -1,   -2,   -2,   -2,   -2,   -2,   -2,   -2,  //90
                                                           -2,   -1,   -1,   -1, 0x20,   -1};                         //100
                                                                                                                      //Resta dubbio la classe_id = 81
        }

        ShortNameReference objTable;
        public void UpdateTable(XmlDocument xDoc)
        {
            objTable.Config(xDoc);
        }

        public override bool ChangeTimeSelectorBuilder(TimeRangeSelectorType st)
        {
            return false;
        }
        public override bool ChangeIndexSelectorBuilder(IndexSelectorType st)
        {
            return false;
        }

        public override string GetWriteResult(XmlDocument xDoc)
        {
            XmlNode nodeResult = xDoc.SelectSingleNode("/WriteResponse").ChildNodes[0];
            if (nodeResult != null)
            {
                if (nodeResult.Name == "Success")
                    return nodeResult.Name;
                if (nodeResult.Name == "DataAccessError")
                    return nodeResult.Attributes["Value"].Value;
                return nodeResult.Name;
            }
            return null;
        }

        public override string BuildXmlGetRequestEntry(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, uint first, uint last)
        {
            string sSelectionEntry =
                    @"<Selector Value='02' />
                      <Parameter>
                        <Structure Qty='0004' >                            
                          <DoubleLongUnsigned Value='{0:X8}' />
                          <DoubleLongUnsigned Value='{1:X8}' />
                          <LongUnsigned Value='0000' />
                          <LongUnsigned Value='0000' />
                        </Structure>
                      </Parameter>";

            sSelectionEntry = string.Format(sSelectionEntry, first, last);
            return BuildXmlGetRequest(InvokeId, dlmsObject, attrId, sSelectionEntry);
        }

        //Questo andrà modificato per implementare la costruzione dei range selector come per il LN
        public override string BuildXmlGetRequestRange(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, DateTime beginDateTime, DateTime endDateTime)
        {
            string sSelectionTimeRange =
                    @"<Selector Value='01' />
                      <Parameter>
                        <Structure Qty='0004' >
                          <Structure Qty='0004' >
                            <LongUnsigned Value='0008' />
                            <OctetString Value='0000010000FF' />                                                              
                            <Integer Value='02' />
                            <LongUnsigned Value='0000' />
                          </Structure>
                          <OctetString Value='{0}' />
                          <OctetString Value='{1}' />
                          <Array Qty='0000' >
                          </Array>
                        </Structure>
                      </Parameter>";
            /* Questa struttura funziona con gli oggetti DBase dell'Itron (in LN)
                            <NullData />
                            {0}
                            {1}
                            <NullData />
             */
            sSelectionTimeRange = string.Format(sSelectionTimeRange, Dlms_DataManager.DateTimeToCosemString(beginDateTime), Dlms_DataManager.DateTimeToCosemString(endDateTime));
            return BuildXmlGetRequest(InvokeId, dlmsObject, attrId, sSelectionTimeRange);
        }

        public override string BuildXmlGetRequestRange(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, string xmlSelector) //Da rivedere dopo la modifica che ha introdotto i Builder dei selettori
        {
            string sSelectionTimeRange =
                    @"<Selector Value='01' />
                      <Parameter>
                        <Structure Qty='0004' >" +
                          xmlSelector +
                    @"    <Array Qty='0000' >
                          </Array>
                        </Structure>
                      </Parameter>";
            return BuildXmlGetRequest(InvokeId, dlmsObject, attrId, sSelectionTimeRange);
        }

        public override string BuildXmlGetRequestWithList(byte InvokeId, IEnumerable<DlmsObjectDescriptor> Requests)
        {
            throw new Exception("Not implemented yet");
        }


        public override string BuildXmlActionRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            CosemObjInfo coi = objTable.Get((ulong)dlmsObject.oId);
            int iAddress = objTable.iMethodBaseAddress[coi.usClass];
            if (iAddress < 0)
                throw new Exception("Method unsupported in Class id:" + coi.usClass.ToString());
            iAddress += ((int)methodId - 1) * 8;
            return BuildXmlSetRequest(InvokeId, dlmsObject, (DlmsAttributeId)iAddress, methodParameters);
        }
        public override string BuildXmlSetRequest(byte UnusedInvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            string normalRequest =
                    @"<WriteRequest>
                        <ListOfVariableAccessSpecification Qty='0001' >
                          <VariableName Value='{0:X4}' />
                        </ListOfVariableAccessSpecification>
                        <ListOfData Qty='0001' >
                          {1}
                        </ListOfData>
                      </WriteRequest>";

            int iAddress = objTable.GetAddress((ulong)dlmsObject.oId, (int)attributeId);
            if (iAddress < 0)
                throw new ArgumentException("Unknown Dlms object id " + DlmsObject.LogicalNameHexadecimal(dlmsObject.oId));
            string parameters = BuildXmlDataParameter(setParameters);
            if (string.IsNullOrEmpty(parameters))
                throw new ArgumentException("Missing parameters for Dlms object id " + DlmsObject.LogicalNameHexadecimal(dlmsObject.oId));

            normalRequest = string.Format(normalRequest,
                                          iAddress,
                                          parameters);
            return normalRequest;
        }

        protected override string BuildXmlGetRequest(byte InvokeId, DlmsFullObject dlmsObject, DlmsAttributeId attrId, String sXmlselector)
        {
            int iAddress = objTable.GetAddress((ulong)dlmsObject.oId, (int)attrId);
            if (iAddress < 0)
                return string.Empty;

            string sNormalRequest = "<ReadRequest Qty='{0:X4}'>{1}</ReadRequest>";
            string sVariableName = string.Format("<VariableName Value='{0:X4}' />", iAddress);

            string sBodyRequest = (string.IsNullOrEmpty(sXmlselector))
                                        ? sVariableName
                                        : "<ParameterisedAccess>" + sVariableName + sXmlselector + "</ParameterisedAccess>";

            return string.Format(sNormalRequest, 1, sBodyRequest);
        }
        public override string BuildXmlRequestForNextDataBlock(byte unused, uint blockNumber)
        {
            string requestFormat =
                   @"<ReadRequest Qty='0001' >
                       <BlockNumberAccess>
                         <BlockNumber Value='{0:X4}' />
                       </BlockNumberAccess>
                     </ReadRequest>";

            //string xmlRequest = string.Format(requestFormat, blockNumber);
            //LoggerManager.Debug("Requesting next (#{0}) XML: {1}", blockNumber + 1, LogHelper.StripXmlText(xmlRequest));
            //return xmlRequest;
            return string.Format(requestFormat, blockNumber);
        }


        public override string BuildXmlGetRequestForMultiAttributes(byte InvokeId, DlmsObjectAttributeCouple[] couples)
        {
            //Da implementare
            return string.Empty;
        }

        #region Implementazione delle richieste di associazione ---------------------------------------------------------------

        public override string BuildXmlAssocationSecurityNo(ushort ProposedPduSize)
        {
            string associationRequest =
                   @"<AssociationRequest>
                       <ApplicationContextName Value='SN' />
                       <InitiateRequest>
                         <ProposedDlmsVersionNumber Value='06' />
                         <ProposedConformance>
                           <ConformanceBit Name='Read' />
                           <ConformanceBit Name='Write' />
                           <ConformanceBit Name='ParametrizedAccess' />
                           <ConformanceBit Name='BlockTransferWithGet' />
                         </ProposedConformance>
                         <ProposedMaxPduSize Value='{0:X4}' />
                       </InitiateRequest>
                     </AssociationRequest>";

            return string.Format(associationRequest, ProposedPduSize);
        }

        public override string BuildXmlAssocationSecurityLow(string passwordAsOctetString, ushort proposedMaxPduSize, SecurityMaterial unused)
        {
            string associationRequest =
                    @"<AssociationRequest>
                      <ApplicationContextName Value='SN' />
                      <SenderACSERequirements Value='1' />
                      <MechanismName Value='LOW_SECURITY' />
                      <CallingAuthenticationValue Value='{0}' />
                      <InitiateRequest>
                        <ProposedDlmsVersionNumber Value='06' />
                        <ProposedConformance>
                          <ConformanceBit Name='Read' />
                          <ConformanceBit Name='Write' />
                          <ConformanceBit Name='ParametrizedAccess' />
                          </ProposedConformance>
                        <ProposedMaxPduSize Value='{1:X4}' />
                      </InitiateRequest>
                    </AssociationRequest>";
            return string.Format(associationRequest, passwordAsOctetString.ToUpper(), proposedMaxPduSize);
        }

        public override string BuildXmlAssocationSecurityHigh(SecurityMaterial sm, ushort proposedMaxPduSize)
        {
            throw new Exception("High Level Security Association not implemented for Short Name Reference");
        }

        #endregion
    }

    //-------------------------------------------------------------------------------------------------------------------------

    public class DlmsObjectAttributeCouple
    {
        public DlmsFullObject dlmsObject;
        public DlmsAttributeId dlmsAttrId;

        public DlmsObjectAttributeCouple(DlmsFullObject obj, DlmsAttributeId att)
        {
            dlmsObject = obj;
            dlmsAttrId = att;
        }
    }
}
