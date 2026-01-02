//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//
//  05/2013 Simone    Modifiche per Release
//  09/2013 Francesco Modifiche per HLS e sicurezza
//  04/2014 Simone    Modifiche per Compact Array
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
    class XMLParser
    {

        #region const

        const char SPACE = ' ';
        const char TAB = '\t';
        const char CR = '\r';
        const char LF = '\n';
        const char SLASH = '/';
        public const int xtUnknown = 0;

        public const int xtStartTag = 1;
        public const int xtStopTag = 2;
        public const int xtEndOfBuffer = 3;
        public const int xtComment = 4;

        public const int XML_FIRST = 1;
        public const int XMLInitiateRequest = 1;
        public const int XMLReadRequest = 2;
        public const int XMLWriteRequest = 3;
        public const int XMLInitiateResponse = 4;
        public const int XMLReadResponse = 5;

        public const int XMLWriteResponse = 6;
        public const int XMLConfirmedServiceError = 7;
        public const int XMLUnconfirmedWriteRequest = 8;
        public const int XMLInformationReportRequest = 9;
        public const int XMLGetRequest = 10;
        public const int XMLSetRequest = 11;
        public const int XMLEventNotificationRequest = 12;
        public const int XMLActionRequest = 13;
        public const int XMLGetResponse = 14;
        public const int XMLSetResponse = 15;
        public const int XMLActionResponse = 16;
        public const int XMLAssociationRequest = 17;
        public const int XMLAssociationResponse = 18;
        public const int XMLExceptionResponse = 19;
        public const int XMLData = 20;
        public const int XML_COSEMpdu = 21;
        public const int XML_Access = 22;
        public const int XMLActionRequestNormal = 23;
        public const int XMLActionRequestForNextPBlock = 24;
        public const int XMLActionRequestWithList = 25;
        public const int XMLActionRequestWithFirstPBlock = 26;
        public const int XMLActionRequestWithListAndFirstPBlock = 27;
        public const int XMLActionRequestWithPBlock = 28;
        public const int XML_ActionRequest = 29;
        public const int XMLInvokeIdAndPriority = 30;
        public const int XMLBlockNumber = 31;
        public const int XML_ActionRequestForNextPBlock = 32;
        public const int XMLMethodDescriptor = 33;
        public const int XMLMethodInvocationParameters = 34;
        public const int XML_ActionRequestNormal = 35;
        public const int XMLPBlock = 36;
        public const int XML_ActionRequestWithFirstPBlock = 37;
        public const int XMLMethodDescriptorList = 38;
        public const int XML_ActionRequestWithList = 39;
        public const int XML_ActionRequestWithListAndWithFirstPBlock = 40;
        public const int XML_ActionRequestWithPBlock = 41;
        public const int XMLActionResponseNormal = 42;
        public const int XMLActionResponseWithPBlock = 43;
        public const int XMLActionResponseWithList = 44;
        public const int XMLActionResponseForNextPBlock = 45;
        public const int XML_ActionResponse = 46;
        public const int XML_ActionResponseForNextPBlock = 47;
        public const int XMLResult = 48;
        public const int XMLReturnParameters = 49;
        public const int XML_ActionResponseNormal = 50;
        public const int XMLListOfSingleActionResponse = 51;
        public const int XML_ActionResponseWithList = 52;
        public const int XML_ActionResponseWithPBlock = 53;
        public const int XML_ActionResult = 54;
        public const int XML_ApplicationReference = 55;
        public const int XML_Array = 56;
        public const int XMLClassId = 57;
        public const int XMLInstanceId = 58;
        public const int XMLAttributeId = 59;
        public const int XML_AttributeDescriptor = 60;
        public const int XMLAttributeDescriptor = 61;
        public const int XMLAccessSelection = 62;
        public const int XML_AttributeDescriptorWithSelection = 63;
        public const int XML_Boolean = 64;
        public const int XML_ClassId = 65;
        public const int XMLInitiateError = 66;
        public const int XMLRead = 67;
        public const int XMLWrite = 68;
        public const int XML_ConfirmedServiceError = 69;
        public const int XMLNullData = 70;
        public const int XMLArray = 71;
        public const int XMLStructure = 72;
        public const int XMLBool = 73;
        public const int XMLBitString = 74;
        public const int XMLDoubleLong = 75;
        public const int XMLDoubleLongUnsigned = 76;
        public const int XMLFloatingPoint = 77;
        public const int XMLOctetString = 78;
        public const int XMLVisibleString = 79;
        public const int XMLBcd = 80;
        public const int XMLInteger = 81;
        public const int XMLLong = 82;
        public const int XMLUnsigned = 83;
        public const int XMLLongUnsigned = 84;
        public const int XMLLong64 = 85;
        public const int XMLLong64Unsigned = 86;
        public const int XMLEnum = 87;
        public const int XMLFloat32 = 88;
        public const int XMLFloat64 = 89;
        public const int XMLDateTime = 90;
        public const int XMLDate = 91;
        public const int XMLTime = 92;
        public const int XMLDontCare = 93;
        public const int XML_Data = 94;
        public const int XML_DataAccessResult = 95;
        public const int XMLRawData = 96;
        public const int XMLDataAccessResult = 97;
        public const int XML_DataBlockGResult = 98;
        public const int XMLLastBlock = 99;
        public const int XML_DataBlock_G = 100;
        public const int XML_DataBlock_SA = 101;
        public const int XML_Date = 102;
        public const int XML_DateTime = 103;
        public const int XML_Definition = 104;
        public const int XML_Enum = 105;
        public const int XMLAttributeValue = 106;
        public const int XML_EventNotificationRequest = 107;
        public const int XMLStateError = 108;
        public const int XMLServiceError = 109;
        public const int XML_ExceptionResponse = 110;
        public const int XML_ExceptionServiceError = 111;
        public const int XML_ExceptionStateError = 112;
        public const int XML_Float32 = 113;
        public const int XML_Float64 = 114;
        public const int XML_FloatingPoint = 115;
        public const int XMLDataAccessError = 116;
        public const int XML_GetDataResult = 117;
        public const int XMLGetRequestNormal = 118;
        public const int XMLGetRequestForNextDataBlock = 119;
        public const int XMLGetRequestWithList = 120;
        public const int XML_GetRequest = 121;
        public const int XML_GetRequestForNextDatablock = 122;
        public const int XML_GetRequestNormal = 123;
        public const int XMLAttributeDescriptorList = 124;
        public const int XML_GetRequestWithList = 125;
        public const int XMLGetResponsenormal = 126;
        public const int XMLGetResponsewithDataBlock = 127;
        public const int XMLGetResponseWithList = 128;
        public const int XML_GetResponse = 129;
        public const int XML_GetResponseNormal = 130;
        public const int XML_GetResponseWithDataBlock = 131;
        public const int XML_GetResponseWithList = 132;
        public const int XML_HardwareResource = 133;
        public const int XMLCurrentTime = 134;
        public const int XMLListOfVariableAccessSpecification = 135;
        public const int XMLListOfData = 136;
        public const int XML_InformationReportRequest = 137;
        public const int XML_Initiate = 138;
        public const int XMLDedicatedKey = 139;
        public const int XMLResponseAllowed = 140;
        public const int XMLProposedQualityOfService = 141;
        public const int XMLProposedDlmsVersionNumber = 142;
        public const int XMLProposedConformance = 143;
        public const int XMLProposedMaxPduSize = 144;
        public const int XML_InitiateRequest = 145;
        public const int XMLNegotiatedQualityOfService = 146;
        public const int XMLNegotiatedDlmsVersionNumber = 147;
        public const int XMLNegotiatedConformance = 148;
        public const int XMLNegotiatedMaxPduSize = 149;
        public const int XMLVaaName = 150;
        public const int XML_InitiateResponse = 151;
        public const int XML_Integer16 = 152;
        public const int XML_Integer32 = 153;
        public const int XML_Integer64 = 154;
        public const int XML_Integer8 = 155;
        public const int XML_InvokeIdAndPriority = 156;
        public const int XML_ListOfAttributeDescriptorWithSelection = 157;
        public const int XML_ListOfData = 158;
        public const int XML_ListOfDataAccessResult = 159;
        public const int XML_ListOfGetDataResult = 160;
        public const int XML_ListOfMethodDescriptor = 161;
        public const int XML_ListOfSingleActionResponse = 162;
        public const int XML_ListOfVariableAccessSpecifications = 163;
        public const int XML_LoadDataSet = 164;
        public const int XMLMethodId = 165;
        public const int XML_MethodDescriptor = 166;
        public const int XML_ObjectAttributeId = 167;
        public const int XML_ObjectInstanceId = 168;
        public const int XML_ObjectMethodId = 169;
        public const int XML_ObjectName = 170;
        public const int XML_OctetString = 171;
        public const int XML_OtherError = 172;
        public const int XMLVariableName = 173;
        public const int XMLSelector = 174;
        public const int XMLParameter = 175;
        public const int XML_ParametrisedAccess = 176;
        public const int XML_ReadRequest = 177;
        public const int XML_ReadResponse = 178;
        public const int XMLAccessSelector = 179;
        public const int XMLAccessParameters = 180;
        public const int XML_SelectiveAccessDescriptor = 181;
        public const int XML_Service = 182;
        public const int XMLApplicationReference = 183;
        public const int XMLHardwareResource = 184;
        public const int XMLVdeStateError = 185;
        public const int XMLService = 186;
        public const int XMLDefinition = 187;
        public const int XMLAccess = 188;
        public const int XMLInitiate = 189;
        public const int XMLLoadDataSet = 190;
        public const int XMLTask = 191;
        public const int XMLOtherError = 192;
        public const int XML_ServiceError = 193;
        public const int XMLSetRequestNormal = 194;
        public const int XMLSetRequestWithFirstDataBlock = 195;
        public const int XMLSetRequestWithDataBlock = 196;
        public const int XMLSetRequestNormalWithList = 197;
        public const int XMLSetRequestWithListAndWithFirstDatablock = 198;
        public const int XML_SetRequest = 199;
        public const int XMLValue = 200;
        public const int XML_SetRequestNormal = 201;
        public const int XMLValueList = 202;
        public const int XML_SetRequestNormalWithList = 203;
        public const int XMLDataBlock = 204;
        public const int XML_SetRequestWithDataBlock = 205;
        public const int XML_SetRequestWithFirstDataBlock = 206;
        public const int XML_SetRequestWithListAndWithFirstDatablock = 207;
        public const int XMLSetResponseNormal = 208;
        public const int XMLSetResponseForDataBlock = 209;
        public const int XMLSetResponseForLastDataBlock = 210;
        public const int XMLSetResponseForLastDataBlockWithList = 211;
        public const int XMLSetResponseWithList = 212;
        public const int XML_SetResponse = 213;
        public const int XML_SetResponseForDataBlock = 214;
        public const int XML_SetResponseForLastDataBlock = 215;
        public const int XML_SetResponseForLastDataBlockWithList = 216;
        public const int XML_SetResponseNormal = 217;
        public const int XML_SetResponseWithList = 218;
        public const int XML_SingleActionResponse = 219;
        public const int XML_SingleReadResponse = 220;
        public const int XMLSuccess = 221;
        public const int XML_SingleWriteResponse = 222;
        public const int XML_Structure = 223;
        public const int XML_Task = 224;
        public const int XML_Time = 225;
        public const int XML_UnconfirmedWriteRequest = 226;
        public const int XML_Unsigned16 = 227;
        public const int XML_Unsigned32 = 228;
        public const int XML_Unsigned64 = 229;
        public const int XML_Unsigned8 = 230;
        public const int XMLParameterisedAccess = 231;
        public const int XML_VariableAccessSpecification = 232;
        public const int XML_VdeStateError = 233;
        public const int XML_WriteRequest = 234;
        public const int XML_WriteResponse = 235;
        public const int XML_AssociationRequest = 236;
        public const int XML_AssociationResponse = 237;
        public const int XMLIgnore = 238;
        public const int XMLSequenceOf = 239;
        public const int XMLQty = 240;
        public const int XMLUserInformation = 241;
        public const int XMLApplicationContextName = 242;
        public const int XMLMechanismName = 243;
        public const int XMLCallingAuthenticationValue = 244;
        public const int XMLSenderACSERequirements = 245;
        public const int XMLProtocolVersion = 246;
        public const int XMLImplementationInformation = 247;
        public const int XMLAssociationResult = 248;
        public const int XMLRespondingAuthenticationValue = 249;
        public const int XMLResponderACSERequirement = 250;
        public const int XMLResultSourceDiagnostic = 251;
        public const int XMLAcseServiceUser = 252;
        public const int XMLAcseServiceProvider = 253;
        public const int XMLConformanceBit = 254;
        public const int XMLName = 255;
        //public const int XML_LAST = XMLName;
        //Francesco: aggiunti per HLS e sicurezza
        public const int XMLCallingApTitle = 256;
        public const int XMLRespondingApTitle = 257;
        public const int XMLGloInitiateRequest = 258;
        public const int XMLGloInitiateResponse = 259;
        public const int XMLDedGetRequest = 260;
        public const int XMLDedGetResponse = 261;
        public const int XMLDedSetRequest = 262;
        public const int XMLDedSetResponse = 263;
        public const int XMLDedActionRequest = 264;
        public const int XMLDedActionResponse = 265;
        public const int XMLActionResponseWithOptionalData = 266;
        public const int XMLDataResult = 267;
        public const int XMLGloActionRequest = 268;
        public const int XMLGloActionResponse = 269;

        //Simone: aggiunti per Release
        public const int XMLReleaseRequest = 270;
        public const int XMLReleaseRequestReason = 271;
        public const int XMLReleaseResponse = 272;
        public const int XMLReleaseResponseReason = 273;

        //Simone: aggiunti per Compact array
        public const int XMLCompactArray = 274;

        //Francesco: aggiunti le GloGetRequest e GloGetResponse
        public const int XMLGloGetRequest = 275;
        public const int XMLGloGetResponse = 276;
        public const int XMLGloSetRequest = 277;
        public const int XMLGloSetResponse = 278;

        //Francesco: aggiunti le DedGeneral e GloGeneral
        public const int XMLDedGeneral = 279;
        public const int XMLGloGeneral = 280;

        //Simone: aggiunti per PUSH
        public const int XMLDataNotification = 281;
        public const int XMLLongInvokeIdAndPriority = 282;
        public const int XMLTimeStamp = 283;
        public const int XMLNotificationBody = 284;

        //Simone: aggiunti per test EDMI
        public const int XMLGloEventNotificationRequest = 285;

        //Simone: aggiunti per ExceptionResponse:ServiceError
        public const int XMLOperationNotPossible = 286;
        public const int XMLServiceNotSupported = 287;
        public const int XMLOtherReason = 288;
        public const int XMLPduTooLong = 289;
        public const int XMLDecipheringError = 290;
        public const int XMLInvocationCounterError = 291;

        public const int XML_LAST = XMLInvocationCounterError;



        private static Dictionary<string, int> hashTable_ = new Dictionary<string, int>() 
        {
            { "InitiateRequest", XMLInitiateRequest },
            { "ReadRequest", XMLReadRequest },
            { "WriteRequest", XMLWriteRequest },
            { "InitiateResponse", XMLInitiateResponse },
            { "ReadResponse", XMLReadResponse },
            { "WriteResponse", XMLWriteResponse },
            { "ConfirmedServiceError", XMLConfirmedServiceError },
            { "UnconfirmedWriteRequest", XMLUnconfirmedWriteRequest },
            { "InformationReportRequest", XMLInformationReportRequest },
            { "GetRequest", XMLGetRequest },
            { "SetRequest", XMLSetRequest },
            { "EventNotificationRequest", XMLEventNotificationRequest },
            { "ActionRequest", XMLActionRequest },
            { "GetResponse", XMLGetResponse },
            { "SetResponse", XMLSetResponse },
            { "ActionResponse", XMLActionResponse },
            { "AssociationRequest", XMLAssociationRequest },
            { "AssociationResponse", XMLAssociationResponse },
            { "ExceptionResponse", XMLExceptionResponse },
            { "Data", XMLData },
            { "_COSEMpdu", XML_COSEMpdu },
            { "_Access", XML_Access },
            { "ActionRequestNormal", XMLActionRequestNormal },
            { "ActionRequestForNextPBlock", XMLActionRequestForNextPBlock },
            { "ActionRequestWithList", XMLActionRequestWithList },
            { "ActionRequestWithFirstPBlock", XMLActionRequestWithFirstPBlock },
            { "ActionRequestWithListAndFirstPBlock", XMLActionRequestWithListAndFirstPBlock },
            { "ActionRequestWithPBlock", XMLActionRequestWithPBlock },
            { "_ActionRequest", XML_ActionRequest },
            { "InvokeIdAndPriority", XMLInvokeIdAndPriority },
            { "BlockNumber", XMLBlockNumber },
            { "_ActionRequestForNextPBlock", XML_ActionRequestForNextPBlock },
            { "MethodDescriptor", XMLMethodDescriptor },
            { "MethodInvocationParameters", XMLMethodInvocationParameters },
            { "_ActionRequestNormal", XML_ActionRequestNormal },
            { "PBlock", XMLPBlock },
            { "_ActionRequestWithFirstPBlock", XML_ActionRequestWithFirstPBlock },
            { "MethodDescriptorList", XMLMethodDescriptorList },
            { "_ActionRequestWithList", XML_ActionRequestWithList },
            { "_ActionRequestWithListAndWithFirstPBlock", XML_ActionRequestWithListAndWithFirstPBlock },
            { "_ActionRequestWithPBlock", XML_ActionRequestWithPBlock },
            { "ActionResponseNormal", XMLActionResponseNormal },
            { "ActionResponseWithPBlock", XMLActionResponseWithPBlock },
            { "ActionResponseWithList", XMLActionResponseWithList },
            { "ActionResponseForNextPBlock", XMLActionResponseForNextPBlock },
            { "_ActionResponse", XML_ActionResponse },
            { "_ActionResponseForNextPBlock", XML_ActionResponseForNextPBlock },
            { "Result", XMLResult },
            { "ReturnParameters", XMLReturnParameters },
            { "_ActionResponseNormal", XML_ActionResponseNormal },
            { "ListOfSingleActionResponse", XMLListOfSingleActionResponse },
            { "_ActionResponseWithList", XML_ActionResponseWithList },
            { "_ActionResponseWithPBlock", XML_ActionResponseWithPBlock },
            { "_ActionResult", XML_ActionResult },
            { "_ApplicationReference", XML_ApplicationReference },
            { "_Array", XML_Array },
            { "ClassId", XMLClassId },
            { "InstanceId", XMLInstanceId },
            { "AttributeId", XMLAttributeId },
            { "_AttributeDescriptor", XML_AttributeDescriptor },
            { "AttributeDescriptor", XMLAttributeDescriptor },
            { "AccessSelection", XMLAccessSelection },
            { "_AttributeDescriptorWithSelection", XML_AttributeDescriptorWithSelection },
            { "_Boolean", XML_Boolean },
            { "_ClassId", XML_ClassId },
            { "InitiateError", XMLInitiateError },
            { "Read", XMLRead },
            { "Write", XMLWrite },
            { "_ConfirmedServiceError", XML_ConfirmedServiceError },
            { "NullData", XMLNullData },
            { "Array", XMLArray },
            { "Structure", XMLStructure },
            { "Bool", XMLBool },
            { "BitString", XMLBitString },
            { "DoubleLong", XMLDoubleLong },
            { "DoubleLongUnsigned", XMLDoubleLongUnsigned },
            { "FloatingPoint", XMLFloatingPoint },
            { "OctetString", XMLOctetString },
            { "VisibleString", XMLVisibleString },
            { "Bcd", XMLBcd },
            { "Integer", XMLInteger },
            { "Long", XMLLong },
            { "Unsigned", XMLUnsigned },
            { "LongUnsigned", XMLLongUnsigned },
            { "Long64", XMLLong64 },
            { "Long64Unsigned", XMLLong64Unsigned },
            { "Enum", XMLEnum },
            { "Float32", XMLFloat32 },
            { "Float64", XMLFloat64 },
            { "DateTime", XMLDateTime },
            { "Date", XMLDate },
            { "Time", XMLTime },
            { "DontCare", XMLDontCare },
            { "_Data", XML_Data },
            { "_DataAccessResult", XML_DataAccessResult },
            { "RawData", XMLRawData },
            { "DataAccessResult", XMLDataAccessResult },
            { "_DataBlockGResult", XML_DataBlockGResult },
            { "LastBlock", XMLLastBlock },
            { "_DataBlock_G", XML_DataBlock_G },
            { "_DataBlock_SA", XML_DataBlock_SA },
            { "_Date", XML_Date },
            { "_DateTime", XML_DateTime },
            { "_Definition", XML_Definition },
            { "_Enum", XML_Enum },
            { "AttributeValue", XMLAttributeValue },
            { "_EventNotificationRequest", XML_EventNotificationRequest },
            { "StateError", XMLStateError },
            { "ServiceError", XMLServiceError },
            { "_ExceptionResponse", XML_ExceptionResponse },
            { "_ExceptionServiceError", XML_ExceptionServiceError },
            { "_ExceptionStateError", XML_ExceptionStateError },
            { "_Float32", XML_Float32 },
            { "_Float64", XML_Float64 },
            { "_FloatingPoint", XML_FloatingPoint },
            { "DataAccessError", XMLDataAccessError },
            { "_GetDataResult", XML_GetDataResult },
            { "GetRequestNormal", XMLGetRequestNormal },
            { "GetRequestForNextDataBlock", XMLGetRequestForNextDataBlock },
            { "GetRequestWithList", XMLGetRequestWithList },
            { "_GetRequest", XML_GetRequest },
            { "_GetRequestForNextDatablock", XML_GetRequestForNextDatablock },
            { "_GetRequestNormal", XML_GetRequestNormal },
            { "AttributeDescriptorList", XMLAttributeDescriptorList },
            { "_GetRequestWithList", XML_GetRequestWithList },
            { "GetResponsenormal", XMLGetResponsenormal },
            { "GetResponsewithDataBlock", XMLGetResponsewithDataBlock },
            { "GetResponseWithList", XMLGetResponseWithList },
            { "_GetResponse", XML_GetResponse },
            { "_GetResponseNormal", XML_GetResponseNormal },
            { "_GetResponseWithDataBlock", XML_GetResponseWithDataBlock },
            { "_GetResponseWithList", XML_GetResponseWithList },
            { "_HardwareResource", XML_HardwareResource },
            { "CurrentTime", XMLCurrentTime },
            { "ListOfVariableAccessSpecification", XMLListOfVariableAccessSpecification },
            { "ListOfData", XMLListOfData },
            { "_InformationReportRequest", XML_InformationReportRequest },
            { "_Initiate", XML_Initiate },
            { "DedicatedKey", XMLDedicatedKey },
            { "ResponseAllowed", XMLResponseAllowed },
            { "ProposedQualityOfService", XMLProposedQualityOfService },
            { "ProposedDlmsVersionNumber", XMLProposedDlmsVersionNumber },
            { "ProposedConformance", XMLProposedConformance },
            { "ProposedMaxPduSize", XMLProposedMaxPduSize },
            { "_InitiateRequest", XML_InitiateRequest },
            { "NegotiatedQualityOfService", XMLNegotiatedQualityOfService },
            { "NegotiatedDlmsVersionNumber", XMLNegotiatedDlmsVersionNumber },
            { "NegotiatedConformance", XMLNegotiatedConformance },
            { "NegotiatedMaxPduSize", XMLNegotiatedMaxPduSize },
            { "VaaName", XMLVaaName },
            { "_InitiateResponse", XML_InitiateResponse },
            { "_Integer16", XML_Integer16 },
            { "_Integer32", XML_Integer32 },
            { "_Integer64", XML_Integer64 },
            { "_Integer8", XML_Integer8 },
            { "_InvokeIdAndPriority", XML_InvokeIdAndPriority },
            { "_ListOfAttributeDescriptorWithSelection", XML_ListOfAttributeDescriptorWithSelection },
            { "_ListOfData", XML_ListOfData },
            { "_ListOfDataAccessResult", XML_ListOfDataAccessResult },
            { "_ListOfGetDataResult", XML_ListOfGetDataResult },
            { "_ListOfMethodDescriptor", XML_ListOfMethodDescriptor },
            { "_ListOfSingleActionResponse", XML_ListOfSingleActionResponse },
            { "_ListOfVariableAccessSpecifications", XML_ListOfVariableAccessSpecifications },
            { "_LoadDataSet", XML_LoadDataSet },
            { "MethodId", XMLMethodId },
            { "_MethodDescriptor", XML_MethodDescriptor },
            { "_ObjectAttributeId", XML_ObjectAttributeId },
            { "_ObjectInstanceId", XML_ObjectInstanceId },
            { "_ObjectMethodId", XML_ObjectMethodId },
            { "_ObjectName", XML_ObjectName },
            { "_OctetString", XML_OctetString },
            { "_OtherError", XML_OtherError },
            { "VariableName", XMLVariableName },
            { "Selector", XMLSelector },
            { "Parameter", XMLParameter },
            { "_ParametrisedAccess", XML_ParametrisedAccess },
            { "_ReadRequest", XML_ReadRequest },
            { "_ReadResponse", XML_ReadResponse },
            { "AccessSelector", XMLAccessSelector },
            { "AccessParameters", XMLAccessParameters },
            { "_SelectiveAccessDescriptor", XML_SelectiveAccessDescriptor },
            { "_Service", XML_Service },
            { "ApplicationReference", XMLApplicationReference },
            { "HardwareResource", XMLHardwareResource },
            { "VdeStateError", XMLVdeStateError },
            { "Service", XMLService },
            { "Definition", XMLDefinition },
            { "Access", XMLAccess },
            { "Initiate", XMLInitiate },
            { "LoadDataSet", XMLLoadDataSet },
            { "Task", XMLTask },
            { "OtherError", XMLOtherError },
            { "_ServiceError", XML_ServiceError },
            { "SetRequestNormal", XMLSetRequestNormal },
            { "SetRequestWithFirstDataBlock", XMLSetRequestWithFirstDataBlock },
            { "SetRequestWithDataBlock", XMLSetRequestWithDataBlock },
            { "SetRequestNormalWithList", XMLSetRequestNormalWithList },
            { "SetRequestWithListAndWithFirstDatablock", XMLSetRequestWithListAndWithFirstDatablock },
            { "_SetRequest", XML_SetRequest },
            { "Value", XMLValue },
            { "_SetRequestNormal", XML_SetRequestNormal },
            { "ValueList", XMLValueList },
            { "_SetRequestNormalWithList", XML_SetRequestNormalWithList },
            { "DataBlock", XMLDataBlock },
            { "_SetRequestWithDataBlock", XML_SetRequestWithDataBlock },
            { "_SetRequestWithFirstDataBlock", XML_SetRequestWithFirstDataBlock },
            { "_SetRequestWithListAndWithFirstDatablock", XML_SetRequestWithListAndWithFirstDatablock },
            { "SetResponseNormal", XMLSetResponseNormal },
            { "SetResponseForDataBlock", XMLSetResponseForDataBlock },
            { "SetResponseForLastDataBlock", XMLSetResponseForLastDataBlock },
            { "SetResponseForLastDataBlockWithList", XMLSetResponseForLastDataBlockWithList },
            { "SetResponseWithList", XMLSetResponseWithList },
            { "_SetResponse", XML_SetResponse },
            { "_SetResponseForDataBlock", XML_SetResponseForDataBlock },
            { "_SetResponseForLastDataBlock", XML_SetResponseForLastDataBlock },
            { "_SetResponseForLastDataBlockWithList", XML_SetResponseForLastDataBlockWithList },
            { "_SetResponseNormal", XML_SetResponseNormal },
            { "_SetResponseWithList", XML_SetResponseWithList },
            { "_SingleActionResponse", XML_SingleActionResponse },
            { "_SingleReadResponse", XML_SingleReadResponse },
            { "Success", XMLSuccess },
            { "_SingleWriteResponse", XML_SingleWriteResponse },
            { "_Structure", XML_Structure },
            { "_Task", XML_Task },
            { "_Time", XML_Time },
            { "_UnconfirmedWriteRequest", XML_UnconfirmedWriteRequest },
            { "_Unsigned16", XML_Unsigned16 },
            { "_Unsigned32", XML_Unsigned32 },
            { "_Unsigned64", XML_Unsigned64 },
            { "_Unsigned8", XML_Unsigned8 },
            { "ParameterisedAccess", XMLParameterisedAccess },
            { "_VariableAccessSpecification", XML_VariableAccessSpecification },
            { "_VdeStateError", XML_VdeStateError },
            { "_WriteRequest", XML_WriteRequest },
            { "_WriteResponse", XML_WriteResponse },
            { "_AssociationRequest", XML_AssociationRequest },
            { "_AssociationResponse", XML_AssociationResponse },
            { "Ignore", XMLIgnore },
            { "SequenceOf", XMLSequenceOf },
            { "Qty", XMLQty },
            { "UserInformation", XMLUserInformation },
            { "ApplicationContextName", XMLApplicationContextName },
            { "MechanismName", XMLMechanismName },
            { "CallingAuthenticationValue", XMLCallingAuthenticationValue },
            { "SenderACSERequirements", XMLSenderACSERequirements },
            { "ProtocolVersion", XMLProtocolVersion },
            { "ImplementationInformation", XMLImplementationInformation },
            { "AssociationResult", XMLAssociationResult },
            { "RespondingAuthenticationValue", XMLRespondingAuthenticationValue },
            { "ResponderACSERequirement", XMLResponderACSERequirement },
            { "ResultSourceDiagnostic", XMLResultSourceDiagnostic },
            { "AcseServiceUser", XMLAcseServiceUser },
            { "AcseServiceProvider", XMLAcseServiceProvider },
            { "ConformanceBit", XMLConformanceBit },
            { "Name", XMLName },
                        
            //Francesco: aggiunti per HLS e sicurezza
            { "CallingApTitle", XMLCallingApTitle },
            { "RespondingApTitle", XMLRespondingApTitle },
            { "GloInitiateRequest", XMLGloInitiateRequest },
            { "GloInitiateResponse", XMLGloInitiateResponse },
            { "DedGetRequest", XMLDedGetRequest },
            { "DedGetResponse", XMLDedGetResponse },
            { "DedSetRequest", XMLDedSetRequest },
            { "DedSetResponse", XMLDedSetResponse },
            { "DedActionRequest", XMLDedActionRequest },
            { "DedActionResponse", XMLDedActionResponse },
            { "ActionResponseWithOptionalData", XMLActionResponseWithOptionalData },
            { "DataResult", XMLDataResult },
            { "GloActionRequest", XMLGloActionRequest },
            { "GloActionResponse", XMLGloActionResponse },


            //Simone: modifiche x Release
            { "ReleaseRequest", XMLReleaseRequest },
            { "ReleaseResponse", XMLReleaseResponse },
            { "ReleaseRequestReason", XMLReleaseRequestReason },
            { "ReleaseResponseReason", XMLReleaseResponseReason },

            //Simone modifiche per Compact Array
            { "CompactArray", XMLCompactArray },

            //Francesco: modifiche per le GloGetRequest e GloGetResponse
            { "GloGetRequest", XMLGloGetRequest },
            { "GloGetResponse", XMLGloGetResponse },
            { "GloSetRequest", XMLGloSetRequest },
            { "GloSetResponse", XMLGloSetResponse },

            //Francesco: aggiunti le DedGeneral e GloGeneral
            { "DedGeneral", XMLDedGeneral },
            { "GloGeneral", XMLGloGeneral },

            //Simone: aggiunte per la Push
            { "DataNotification", XMLDataNotification },
            { "LongInvokeIdAndPriority", XMLLongInvokeIdAndPriority},
            { "TimeStamp", XMLTimeStamp },
            { "NotificationBody", XMLNotificationBody },

            { "GloEventNotificationRequest", XMLGloEventNotificationRequest},

            //Simone: aggiunti per ExceptionResponse.ServiceError
            { "OperationNotPossible", XMLOperationNotPossible },
            { "ServiceNotSupported", XMLServiceNotSupported },
            { "OtherReason", XMLOtherReason },
            { "PduTooLong", XMLPduTooLong },
            { "DecipheringError", XMLDecipheringError },
            { "InvocationCounterError", XMLInvocationCounterError }

        //---------------------------------------------
    };

        #endregion

        public static String xmlIdToStr(int xmlId)
        {
            string _xmlStr = null;
            foreach (KeyValuePair<string, int> _kvp in hashTable_)
            {
                if (_kvp.Value == xmlId)
                {
                    _xmlStr = _kvp.Key;
                    break;
                }
            }
            if ( _xmlStr == null)
                throw new XmlPduException("xmlIdToStr: unexpected xmlId for xmlId" + xmlId);

            return _xmlStr;
        }

        StringBuilder buffer;
        int nextIdx, lineNr, tokenIdx;
        StringBuilder tagIdentifier, attributeIdentifier, attributeValue;
        int attributeId;
        public int token;

        public XMLParser(StringBuilder buffer)
        {
            this.buffer = buffer;
            buffer.Append("\000"); // end marker
            nextIdx = 0;
            lineNr = 0;
            tagIdentifier = new StringBuilder();
            attributeIdentifier = new StringBuilder();
            attributeValue = new StringBuilder();
            next();
        }

        void identifier(StringBuilder s)
        {
            tokenIdx = nextIdx;
            s.Length = 0; // setLength(0);
            //while (inTagCharacters(buffer.charAt(nextIdx)))
            //    s.append(buffer.charAt(nextIdx++));
            while (inTagCharacters(buffer[nextIdx]))
                s.Append(buffer[nextIdx++]);
        }

        bool inTagCharacters(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || (c == '_');
        }

        public bool isStartTag(int xmlId)
        {
            return (token == xtStartTag) && (keyword(tagIdentifier) == xmlId);
        }

        int keyword(StringBuilder s)
        {
            try
            {
                int i = hashTable_[s.ToString()];
                return i;
            }
            catch (KeyNotFoundException)
            {
                throw new XmlPduException("Unknown identifier: " + s.ToString());
            }
        }

        public void next()
        {
            char c;
            do
            {
                c = buffer[nextIdx];
                do
                {
                    if ((c == SPACE) || (c == TAB) || (c == CR))
                        nextIdx++;
                    else if (c == LF)
                    {
                        nextIdx++;
                        lineNr++;
                    }
                    else
                        break;
                    c = buffer[nextIdx];
                } while (true);

                if (c == '<')
                {
                    tokenIdx = nextIdx;
                    nextIdx++;
                    proceed();
                }
                else if (c == 0)
                    token = xtEndOfBuffer;
                else
                    token = xtUnknown;
                if (token != xtComment)
                    break;
            } while (true);

        }

        void proceed()
        {
            bool start;
            char c;
            token = xtUnknown;
            do
            {
                if (buffer[nextIdx] == SLASH)
                {
                    start = false;
                    nextIdx++;
                }
                else
                    start = true;

                if (!inTagCharacters(buffer[nextIdx]))
                    break;

                identifier(tagIdentifier);
                whiteSpace();

                if (buffer[nextIdx] == '>')
                {
                    if (start)
                        token = xtStartTag;
                    else
                        token = xtStopTag;
                    nextIdx++;
                    break;
                }
                else
                {
                    if (inTagCharacters(buffer[nextIdx]))
                    {
                        // Attribute
                        identifier(attributeIdentifier);
                        attributeId = keyword(attributeIdentifier);
                        whiteSpace();

                        if (buffer[nextIdx] != '=')
                            break;
                        nextIdx++;
                        whiteSpace();

                        c = buffer[nextIdx];
                        if ((c != '\'') && (c != '"'))
                            break;
                        value(c);
                        whiteSpace();
                    }

                    if (buffer[nextIdx] == '/')
                    {
                        nextIdx++;
                    }

                    if (buffer[nextIdx] != '>')
                        break;

                    nextIdx++;

                    if (start)
                        token = xtStartTag;
                    else
                        token = xtStopTag;
                }
            } while (true);
        }

        public int tag()
        {
            return keyword(tagIdentifier);
        }

        void value(char Quote)
        {
            char c;
            tokenIdx = nextIdx;
            attributeValue.Length = 0; //setLength(0);
            nextIdx++;
            c = buffer[nextIdx];
            while ((c != Quote) && (c != 0))
            {
                attributeValue.Append(c);
                nextIdx++;
                c = buffer[nextIdx];
            }
            nextIdx++;
        }

        void whiteSpace()
        {
            char c;
            c = buffer[nextIdx];
            do
            {
                if ((c == SPACE) || (c == TAB) || (c == CR))
                { }
                else if (c == LF)
                    lineNr++;
                else
                    break;
                nextIdx++;
                c = buffer[nextIdx];
            } while (true);
        }

        public void XMLAssertStartTag(int xmlId)
        {
            if ((token == xtStartTag) && (keyword(tagIdentifier) == xmlId))
            { }
            else
                //throw new XmlPduException("Start tag: " + xmlIdToStr(xmlId)
                //        + " expected");
                throw new XmlPduException("Start tag: " + xmlIdToStr(xmlId) + " expected, " + "token = " + token + ", tagIdentifier = " +
                    tagIdentifier + ", tag = " + xmlIdToStr(keyword(tagIdentifier)));
        }

        public void xmlAssertStartTagAndNext(int xmlId)
        {
            XMLAssertStartTag(xmlId);
            next();

        }

        public void xmlAssertStopTagAndNext(int xmlId)
        {
            if ((token == xtStopTag) && (keyword(tagIdentifier) == xmlId))
                next();
            else
                throw new XmlPduException("Stop tag: " + xmlIdToStr(xmlId)
                        + " expected");

        }

        public int xmlGetAttributeIntValue(int attribute)
        {
            return Misc.hexToInt(xmlGetAttributeValue(attribute));
        }

        public StringBuilder xmlGetAttributeValue(int attribute)
        {
            if ((token == xtStartTag) && (attributeId == attribute))
                return attributeValue;
            else
                throw new XmlPduException("\"" + xmlIdToStr(attribute)
                        + "\" expected");
        }

        public static void illegalAttributeValue(StringBuilder s)
        {
            throw new XmlPduException("Illegal attribute value " + s);
        }

        public static void unexpectedKeyword(int k)
        {
            throw new XmlPduException("Unexpected keyword " + xmlIdToStr(k));
        }

    }
}
