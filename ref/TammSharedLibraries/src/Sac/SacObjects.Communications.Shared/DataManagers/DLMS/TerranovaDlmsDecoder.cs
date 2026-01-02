using SACObjects.Abstractions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Tsm.Dlms;
using Tsm.Dlms.Security;
using Tsm.Dlms.Type;
using Tsm.Dlms.Utils;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{
    // Decoder Creator ================================================================
    public static class DlmsDecoderCreator
    {
        public static TerranovaDlmsDecoder CreateDecoder(DlmsDecoderParameters parameters)
        {
            if (parameters == null)
                return null;

            TerranovaDlmsDecoder retVal = null;

            //Per adesso scelgo il tipo di decoder in base al decoderType.
            //non è detto che sia il criterio migliore, potrei crearlo anche in base al security level.
            //Forse la creazione in base al decoder type permetter più libertà nella scelta dei parametri
            switch (parameters.decoderType)
            {
                case DecoderType.Panasonic:
                    DlmsSecurityMaterialFlags flags = DlmsSecurityMaterialFlags.ShowKeyType;
                    if (parameters.sendLocalSystemTitle)
                        flags |= DlmsSecurityMaterialFlags.SendLocalSystemTitle;

                    IDlmsSecurityMaterial secMat = new DlmsAesGcm128SecurityMaterial(parameters.dlmsChannelParameters.securityMaterial.authenticationKey,
                            parameters.dlmsChannelParameters.securityMaterial.globalEncryptionKey,
                            flags,
                            parameters.dlmsChannelParameters.securityMaterial.localSystemTitle,
                            parameters.dlmsChannelParameters.securityMaterial.remoteSystemTitle,
                            parameters.dlmsChannelParameters.securityMaterial.localFrameCounter,
                            parameters.dlmsChannelParameters.securityMaterial.remoteFrameCounter,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption);
                    return new TerranovaDlmsDecoder(parameters, secMat);

                case DecoderType.Standard:
                    flags = DlmsSecurityMaterialFlags.ShowKeyType;
                    if (parameters.sendLocalSystemTitle)
                        flags |= DlmsSecurityMaterialFlags.SendLocalSystemTitle;

                    secMat = new DlmsAesGcm128SecurityMaterial(parameters.dlmsChannelParameters.securityMaterial.authenticationKey,
                           parameters.dlmsChannelParameters.securityMaterial.globalEncryptionKey,
                           flags,
                           parameters.dlmsChannelParameters.securityMaterial.localSystemTitle,
                           parameters.dlmsChannelParameters.securityMaterial.remoteSystemTitle,
                           parameters.dlmsChannelParameters.securityMaterial.localFrameCounter,
                           parameters.dlmsChannelParameters.securityMaterial.remoteFrameCounter,
                           DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption,
                           DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption);
                    return new TerranovaDlmsDecoder(parameters, secMat);

                case DecoderType.HighLevelSecurity:
                    flags = DlmsSecurityMaterialFlags.ShowServiceType;
                    if (parameters.sendLocalSystemTitle)
                        flags |= DlmsSecurityMaterialFlags.SendLocalSystemTitle;

                    secMat = new DlmsAesGcm128SecurityMaterial(parameters.dlmsChannelParameters.securityMaterial.authenticationKey,
                            parameters.dlmsChannelParameters.securityMaterial.globalEncryptionKey,
                            flags,
                            parameters.dlmsChannelParameters.securityMaterial.localSystemTitle,
                            parameters.dlmsChannelParameters.securityMaterial.remoteSystemTitle,
                            parameters.dlmsChannelParameters.securityMaterial.localFrameCounter,
                            parameters.dlmsChannelParameters.securityMaterial.remoteFrameCounter,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption,
                            DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption);
                    return new TerranovaDlmsDecoder(parameters, secMat);

                case DecoderType.CompleteHls:
                case DecoderType.LLSNoCiphering:
                case DecoderType.NoSecurity:
                    secMat = new DlmsNoneSecurityMaterial();
                    return new TerranovaDlmsDecoder(parameters, secMat);
            }

            return retVal;
        }
    }

    //TerranovaDlmsDecoder ===================================================
    public class TerranovaDlmsDecoder
    {
        private DlmsNuance dlmsNuance = DlmsNuance.None;
        public IDlmsSecurityMaterial securityMaterial;
        private readonly DlmsOptions dlmsOptions;
        private DecoderType decoderType;

        public TerranovaDlmsDecoder(DlmsDecoderParameters decoderParameters, IDlmsSecurityMaterial securityMaterial)
        {
            if (decoderParameters is null)
            {
                throw new ArgumentNullException(nameof(decoderParameters));
            }

            decoderType = decoderParameters.decoderType;

            switch (decoderParameters.decoderType)
            {
                case DecoderType.Panasonic:
                case DecoderType.Standard:
                    dlmsNuance = decoderParameters.dlmsChannelParameters.nuance;
                    dlmsOptions = new DlmsOptions();
                    this.securityMaterial = securityMaterial;
                    break;

                case DecoderType.HighLevelSecurity:
                    //case DecoderType.CompleteHls:
                    dlmsNuance = DlmsNuance.None;
                    dlmsOptions = new DlmsOptions();

                    //Nota: Sessionkey e authentication value sono ottenibili anche da dlmsChannelparameters
                    //Session key
                    dlmsOptions.SessionKey = new byte[decoderParameters.dlmsOptionParameters.SessionKey.Length];
                    Array.Copy(decoderParameters.dlmsOptionParameters.SessionKey, dlmsOptions.SessionKey, decoderParameters.dlmsOptionParameters.SessionKey.Length);

                    //Autentication Value
                    dlmsOptions.AuthenticationValue = new byte[decoderParameters.dlmsOptionParameters.AuthenticationValue.Length];
                    Array.Copy(decoderParameters.dlmsOptionParameters.AuthenticationValue, dlmsOptions.AuthenticationValue, decoderParameters.dlmsOptionParameters.AuthenticationValue.Length);

                    //Conformance
                    dlmsOptions.Conformance = DlmsConformance.Exec | DlmsConformance.Select |
                                                DlmsConformance.Set | DlmsConformance.Get |
                                                DlmsConformance.MultipleReferences | DlmsConformance.BlockTransferOnGet;
                    //Context and mechanism
                    dlmsOptions.ACSEApplicationContextId = ApplicationContext.Ln_With_Ciphering;
                    dlmsOptions.AuthenticationMechanismId = AuthenticationMechanism.GMACSignedHighLevelSecurity;

                    this.securityMaterial = securityMaterial;
                    break;

                case DecoderType.CompleteHls:
                case DecoderType.NoSecurity:
                case DecoderType.LLSNoCiphering:
                    dlmsNuance = decoderParameters.dlmsChannelParameters.nuance;
                    dlmsOptions = new DlmsOptions()
                    {
                        MaxPDUSize = decoderParameters.dlmsOptionParameters.MaxPDUSize, //Max pdu size ricevibile
                        Conformance = decoderParameters.dlmsOptionParameters.Conformance, // Le conformance che si vuole mandare
                        AuthenticationMechanismId = decoderParameters.dlmsOptionParameters.AuthenticationMechanismId, //Qui si specifica che si vuole utilizzare LowLevelSecurity
                                                                                                                      // Come meccanismo di autenticazione
                        ACSEApplicationContextId = decoderParameters.dlmsOptionParameters.ACSEApplicationContextId, //oppure gli altri, dipende se si userà il logical name o lo short name e un traffico cifrato o non successivamente
                        AuthenticationValue = decoderParameters.dlmsOptionParameters.AuthenticationValue, //la password per autenticarsi
                    };
                    this.securityMaterial = new DlmsNoneSecurityMaterial();
                    break;
            }
        }

        #region Metodi per cambiare i parametri di cifratura

        /// <summary>
        /// Cambia i parametri del securitymaterial aggiornando chiave di cifratura con quella di sessione e RemoteSystemTitle con quello passatogli
        /// </summary>
        /// <param name="remoteSystemTitle">Nuovo RemoteSystemTitle</param>
        public void SwitchToDedicatedSessionParameters(byte[] remoteSystemTitle)
        {
            lock (securityMaterial)
            {
                if (securityMaterial is DlmsAesGcm128SecurityMaterial SecMat)
                {
                    securityMaterial = new DlmsAesGcm128SecurityMaterial(
                        SecMat.AuthKey, dlmsOptions.SessionKey,
                        SecMat.Flags | DlmsSecurityMaterialFlags.UseSessionKey, SecMat.LocalSystemTitle,
                        remoteSystemTitle, SecMat.LocalFrameCounter,
                        SecMat.RemoteFrameCounter, SecMat.InputPolicy,
                        SecMat.OutputPolicy);

                    LoggerManager.Info($"Changed encryptionKey to sessionKey and RemoteSystemTytle to {StringByteHelper.ByteArrayToString(remoteSystemTitle)}");
                }
                else
                    LoggerManager.Error("Tried to change encryption key not in a DlmsAesGcm128SecurityMaterial");
            }
        }

        #endregion Metodi per cambiare i parametri di cifratura


        #region Metodi per la correzione della nuance durante la chiamata

        public bool AddDecoderNuance(DlmsNuanceTsmMap newNuanceFlag)
        {
            DlmsNuance dlmsNuanceBefore = dlmsNuance;
            try
            {
                ushort bNewNuanceFlag = (ushort)newNuanceFlag;

                if (Enum.IsDefined(typeof(DlmsNuance), bNewNuanceFlag))
                {
                    dlmsNuance = dlmsNuance | (DlmsNuance)newNuanceFlag;
                    return true;
                }
            }
            finally
            {
                LoggerManager.Debug($"Nuance before:{dlmsNuanceBefore} Nuance after:{dlmsNuance}");
            }
            return false;
        }

        public bool RemoveDecoderNuance(DlmsNuanceTsmMap newNuanceFlag)
        {
            DlmsNuance dlmsNuanceBefore = dlmsNuance;
            try
            {
                byte bNewNuanceFlag = (byte)newNuanceFlag;

                if (Enum.IsDefined(typeof(DlmsNuance), bNewNuanceFlag))
                {
                    dlmsNuance = dlmsNuance & ~((DlmsNuance)bNewNuanceFlag);
                    return true;
                }
            }
            finally
            {
                LoggerManager.Debug($"Nuance before:{dlmsNuanceBefore} Nuance after:{dlmsNuance}");
            }
            return false;
        }

        #endregion Metodi per la correzione della nuance durante la chiamata


        #region Encoding

        #region AssociationRequest

        public byte[] GetBytesForAssociationRequest()
        {
            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.ConnectRequest, dlmsOptions);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        #endregion AssociationRequest


        #region encoding using LN reference

        /// <summary>
        /// GetBytesForGetRequest for LogicalName
        /// </summary>
        public byte[] GetBytesForGetRequest(byte sentInvokeId, DlmsFullObject dlmsFo, DlmsAttributeId attributeId)
        {
            ushort classId = (ushort)dlmsFo.oProperty.Class;
            byte attrId = (byte)attributeId;
            byte[] obis = DlmsObject.LogicalNameByteArray(dlmsFo.oId);
            DlmsAttributeDescriptor dlmsAttibuteDescriptor = new DlmsAttributeDescriptor(classId, attrId, obis);

            sentInvokeId = (byte)(sentInvokeId & 0xCF | 0xC0);
            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.GetRequest, sentInvokeId, dlmsAttibuteDescriptor, null, null);

            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        /// <summary>
        /// GetBytesForGetRequestWithList for LogicalName
        /// </summary>
        public byte[] GetBytesForGetRequestWithList(byte sentInvokeId, List<DlmsObjectDescriptor> dlmsFullObjects)
        {
            ushort ClassId;
            byte AttrId;
            byte[] Obis;

            List<DlmsAttributeDescriptor> attrDescList = new List<DlmsAttributeDescriptor>();
            foreach (DlmsObjectDescriptor obj in dlmsFullObjects)
            {
                ClassId = (ushort)obj.ObisCode.oProperty.Class;
                AttrId = (byte)obj.AttribId;
                Obis = DlmsObject.LogicalNameByteArray(obj.ObisCode.oId);
                attrDescList.Add(new DlmsAttributeDescriptor(ClassId, AttrId, Obis));
            }

            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.GetRequest, sentInvokeId, attrDescList.ToArray(), null, null);

            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        /// <summary>
        /// GetBytesForNextBlockRequest for LogicalName
        /// </summary>
        public byte[] GetBytesForNextBlockRequest(byte sentInvokeId, uint blockNumber)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// GetBytesForSetRequest for LogicalName
        /// </summary>
        public byte[] GetBytesForSetRequest(byte sentInvokeId, DlmsFullObject dlmsFo, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            ushort classId = (ushort)dlmsFo.oProperty.Class;
            byte attrId = (byte)attributeId;
            byte[] obis = DlmsObject.LogicalNameByteArray(dlmsFo.oId);
            DlmsAttributeDescriptor dlmsAttibuteDescriptor = new DlmsAttributeDescriptor(classId, attrId, obis);

            DlmsData objectValue = GetDlmsDataForParameter(setParameters[0]);
            sentInvokeId = (byte)(sentInvokeId & 0xCF | 0xC0);
            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.SetRequest, sentInvokeId, dlmsAttibuteDescriptor, objectValue, null);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        /// <summary>
        /// GetBytesForActionRequest for LogicalName
        /// </summary>
        public byte[] GetBytesForActionRequest(byte sentInvokeId, DlmsFullObject dlmsFo, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            ushort classId = (ushort)dlmsFo.oProperty.Class;
            byte methId = (byte)methodId;
            byte[] obis = DlmsObject.LogicalNameByteArray(dlmsFo.oId);
            DlmsAttributeDescriptor dlmsAttibuteDescriptor = new DlmsAttributeDescriptor(classId, methId, obis);

            DlmsData objectValue = (methodParameters != null) ? GetDlmsDataForParameter(methodParameters[0]) : new DlmsNull();

            sentInvokeId = (byte)(sentInvokeId & 0xCF | 0xC0);
            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.ExecRequest, sentInvokeId, dlmsAttibuteDescriptor, objectValue, null);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        /// <summary>
        /// GetBytesForTimedSelectiveAccess for LogicalName
        /// </summary>
        public byte[] GetBytesForTimedSelectiveAccess(byte sentInvokeId, DlmsFullObject dlmsFo, DlmsAttributeId attributeId, DateTime selectionStart, DateTime selectionEnd, TimeRangeSelectorType dateTimeEncoding)
        {
            ushort classId = (ushort)dlmsFo.oProperty.Class;
            byte attrId = (byte)attributeId;
            byte[] obis = DlmsObject.LogicalNameByteArray(dlmsFo.oId);
            DlmsAttributeDescriptor dlmsAttibuteDescriptor = new DlmsAttributeDescriptor(classId, attrId, obis);

            DlmsData rangeDescr = GetTimeSelectorDescriptor(selectionStart, selectionEnd, dateTimeEncoding);
            if (rangeDescr == null)
                return null;

            DlmsSelectiveAccessDescriptor selectiveAccessDescriptor = new DlmsSelectiveAccessDescriptor(1, rangeDescr);

            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.GetRequest, sentInvokeId, dlmsAttibuteDescriptor, null, selectiveAccessDescriptor);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        /// <summary>
        /// GetBytesForIndexedSelectiveAccessGetRequest for LogicalName
        /// </summary>
        public byte[] GetBytesForIndexedSelectiveAccessGetRequest(byte sentInvokeId, DlmsFullObject dlmsProfileFo, DlmsAttributeId profAttrId, /*DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttrId,*/ DlmsDataParameter start, DlmsDataParameter end, IndexSelectorType st)
        {
            ushort classId = (ushort)dlmsProfileFo.oProperty.Class;
            byte attrId = (byte)profAttrId;
            byte[] obis = DlmsObject.LogicalNameByteArray(dlmsProfileFo.oId);
            DlmsAttributeDescriptor dlmsAttibuteDescriptor = new DlmsAttributeDescriptor(classId, attrId, obis);

            DlmsData rangeDescr = GetIndexedSelectorDescriptor(/*dlmsSelectorFo, selectorAttrId, */start, end, st);
            if (rangeDescr == null)
                return null;

            DlmsSelectiveAccessDescriptor selectiveAccessDescriptor = new DlmsSelectiveAccessDescriptor(1, rangeDescr);

            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.GetRequest, sentInvokeId, dlmsAttibuteDescriptor, null, selectiveAccessDescriptor);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        /// <summary>
        /// GetBytesForRangeSelectiveAccessGetRequest for LogicalName
        /// </summary>
        public byte[] GetBytesForRangeSelectiveAccessGetRequest(byte sentInvokeId, DlmsFullObject dlmsProfileFo, DlmsAttributeId profAttrId, DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttrId, DlmsDataParameter start, DlmsDataParameter end)
        {
            ushort classId = (ushort)dlmsProfileFo.oProperty.Class;
            byte attrId = (byte)profAttrId;
            byte[] obis = DlmsObject.LogicalNameByteArray(dlmsProfileFo.oId);
            DlmsAttributeDescriptor dlmsAttibuteDescriptor = new DlmsAttributeDescriptor(classId, attrId, obis);

            DlmsData rangeDescr = GetRangeSelectorDescriptor(dlmsSelectorFo, selectorAttrId, start, end);
            if (rangeDescr == null)
                return null;

            DlmsSelectiveAccessDescriptor selectiveAccessDescriptor = new DlmsSelectiveAccessDescriptor(1, rangeDescr);

            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.GetRequest, sentInvokeId, dlmsAttibuteDescriptor, null, selectiveAccessDescriptor);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        #endregion encoding using LN 


        #region Time selector descriptor

        private DlmsStruct GetTimeSelectorDescriptor(DateTime selectionStart, DateTime selectionEnd, TimeRangeSelectorType dateTimeEncoding)
        {
            switch (dateTimeEncoding)
            {
                case TimeRangeSelectorType.Clock:
                    return GetTimeSelectorDescriptorDlmsDateTimeStandard(selectionStart, selectionEnd);

                case TimeRangeSelectorType.Null:
                    return GetTimeSelectorDescriptorDlmsDateTimeNull(selectionStart, selectionEnd); //Attualmente usato da Itron e Actaris

                case TimeRangeSelectorType.Unix:
                    return GetTimeSelectorDescriptorUnix(selectionStart, selectionEnd);
            }

            LoggerManager.Warn($"Unmanaged date time encoding type: {dateTimeEncoding}");
            return null;
        }

        private static DlmsStruct GetTimeSelectorDescriptorDlmsDateTimeNull(DateTime selectionStart, DateTime selectionEnd)
        {
            DlmsData restrictObj = new DlmsNull();

            //DlmsDateTime start = new DlmsDateTime(selectionStart);
            //DlmsDateTime end = new DlmsDateTime(selectionEnd);
            //DlmsData startValue = new DlmsOctetString(start.ToByteArray());
            //DlmsData endValue = new DlmsOctetString(end.ToByteArray());
            //DlmsData selectValue = new DlmsArray();

            //Nota: Per ItronCorus andrebbe bene anche il selettore Standard

            //Viene creata per itron una struttura di questo tipo:
            /*<Structure Qty='0004' >
                <NullData />
                <OctetString Value='07E80219FF070000FF800000' />
                <OctetString Value='07E8021BFF063B3BFF800000' />
                <Array Qty='0000' >
                </Array>
            </Structure>*/

            DlmsData startValue = DlmsDateTimeHelper.DateTimeToDlmsOctetString(selectionStart);
            DlmsData endValue = DlmsDateTimeHelper.DateTimeToDlmsOctetString(selectionEnd);
            DlmsData selectValue = new DlmsArray();

            DlmsStruct retVal = new DlmsStruct(restrictObj, startValue, endValue, selectValue);
            return retVal;
        }

        private static DlmsStruct GetTimeSelectorDescriptorDLMSDateTimeForItron(DateTime selectionStart, DateTime selectionEnd)
        {
            DlmsData restrictObj = new DlmsNull();

            //DlmsDateTime start = new DlmsDateTime(selectionStart);
            //DlmsDateTime end = new DlmsDateTime(selectionEnd);
            //DlmsData startValue = new DlmsOctetString(start.ToByteArray());
            //DlmsData endValue = new DlmsOctetString(end.ToByteArray());
            //DlmsData selectValue = new DlmsArray();

            //Nota: Per ItronCorus andrebbe bene anche il selettore Standard

            DlmsData startValue = DlmsDateTimeHelper.DateTimeToDlmsOctetString(selectionStart);
            DlmsData endValue = DlmsDateTimeHelper.DateTimeToDlmsOctetString(selectionEnd);
            DlmsData selectValue = new DlmsArray();

            DlmsStruct retVal = new DlmsStruct(restrictObj, startValue, endValue, selectValue);
            return retVal;
        }

        private static DlmsStruct GetTimeSelectorDescriptorDlmsDateTimeStandard(DateTime selectionStart, DateTime selectionEnd)
        {
            /*< Structure Qty = '0004' >
                 < LongUnsigned Value = '0008' />
                 < OctetString Value = '0000010000FF' />
                 < Integer Value = '02' />
                 < LongUnsigned Value = '0000' />
              </ Structure >*/

            DlmsData classID = new DlmsLongUnsigned(8);
            DlmsData logicalName = new DlmsOctetString(DlmsObject.LogicalNameByteArray(DlmsObjectId.Date_Time));
            DlmsData attrIndex = new DlmsInteger(2);
            DlmsData dataIndex = new DlmsLongUnsigned(0);
            DlmsData restrictObj = new DlmsStruct(classID, logicalName, attrIndex, dataIndex);

            DlmsData startValue = DlmsDateTimeHelper.DateTimeToDlmsOctetString(selectionStart);
            DlmsData endValue = DlmsDateTimeHelper.DateTimeToDlmsOctetString(selectionEnd);

            DlmsData selectValue = new DlmsArray();
            DlmsStruct retVal = new DlmsStruct(restrictObj, startValue, endValue, selectValue);
            return retVal;
        }

        private DlmsStruct GetTimeSelectorDescriptorUnix(DateTime selectionStart, DateTime selectionEnd)
        {
            /*< Structure Qty = '0004' >
                 < LongUnsigned Value = '0001' />
                 < OctetString Value = '0000010100FF' />
                 < Integer Value = '02' />
                 < LongUnsigned Value = '0000' />
            //</ Structure >*/

            DlmsData classID = new DlmsLongUnsigned(1);
            DlmsData logicalName = new DlmsOctetString(DlmsObject.LogicalNameByteArray(DlmsObjectId.UNIXtime));
            DlmsData attrIndex = new DlmsInteger(2);
            DlmsData dataIndex = new DlmsLongUnsigned(0);
            DlmsData restrictObj = new DlmsStruct(classID, logicalName, attrIndex, dataIndex);

            uint startUnix = EpochLibrary.Unix.FromDateTime(selectionStart);
            uint endUnix = EpochLibrary.Unix.FromDateTime(selectionEnd);
            DlmsData startValue = new DlmsDoubleLongUnsigned(startUnix);
            DlmsData endValue = new DlmsDoubleLongUnsigned(endUnix);

            DlmsData selectValue = new DlmsArray();
            DlmsStruct retVal = new DlmsStruct(restrictObj, startValue, endValue, selectValue);
            return retVal;
        }

        #endregion Time selector descriptor

        #region Range selector descriptor

        private DlmsStruct GetRangeSelectorDescriptor(DlmsFullObject dlmsfo, DlmsAttributeId attributeId, DlmsDataParameter start, DlmsDataParameter end)
        {
            /*
             * string sXmlSelector = string.Format(
                @"<Structure Qty='0004' >
                    <LongUnsigned Value='{0}' />
                    <OctetString Value='{1}' />                                                              
                    <Integer Value='{2:X2}' />
                    <LongUnsigned Value='0000' />
                  </Structure>", DlmsObject.ClassString(fullId.oProperty.Class), DlmsObject.LogicalNameHexadecimal(fullId.oId), (byte)attrId);
             * */

            DlmsData classID = new DlmsLongUnsigned((ushort)dlmsfo.oProperty.Class);
            //DlmsData logicalName = new DlmsOctetString(DlmsObject.LogicalNameHexadecimal(dlmsfo.oId));
            DlmsData logicalName = new DlmsOctetString(DlmsObject.LogicalNameByteArray(dlmsfo.oId));
            DlmsData attrIndex = new DlmsInteger((sbyte)attributeId);
            DlmsData dataIndex = new DlmsLongUnsigned(0); //????????
            DlmsData restrictObj = new DlmsStruct(classID, logicalName, attrIndex, dataIndex);

            DlmsData startValue = GetDlmsDataForParameter(start);
            DlmsData endValue = GetDlmsDataForParameter(end);

            DlmsData selectValue = new DlmsArray();
            DlmsStruct retVal = new DlmsStruct(restrictObj, startValue, endValue, selectValue);
            return retVal;
        }

        #endregion Range selector descriptor

        #region Index selector descriptor

        private DlmsStruct GetIndexedSelectorDescriptor(DlmsDataParameter start, DlmsDataParameter end, IndexSelectorType type)
        {
            switch (type)
            {
                case IndexSelectorType.Standard:
                    return GetIndexedSelectorDescriptorStandard(start, end);
                case IndexSelectorType.CustomAEM:
                    return GetIndexedSelectorDescriptorCustomAem(start, end);
                case IndexSelectorType.CustomMoreAEM:
                    return GetIndexedSelectorDescriptorCustomMoreAem(start, end);
                default:
                    throw new ArgumentException("Illegal specified IndexSelectorType");
            }
        }

        private DlmsStruct GetIndexedSelectorDescriptorStandard(DlmsDataParameter start, DlmsDataParameter end)
        {
            /*
                <Structure Qty='0004'>                            
                    <DoubleLongUnsigned Value='{0:X8}'/>
                    <DoubleLongUnsigned Value='{1:X8}'/>
                    <LongUnsigned Value='0001'/>
                    <LongUnsigned Value='0000'/>
                </Structure>,
            */
            DlmsData startValue = GetDlmsDataForParameter(start);
            DlmsData endValue = GetDlmsDataForParameter(end);
            DlmsData oneLu = new DlmsLongUnsigned(1);
            DlmsData zeroLu = new DlmsLongUnsigned(0);

            DlmsData selectValue = new DlmsArray();
            DlmsStruct retVal = new DlmsStruct(startValue, endValue, oneLu, zeroLu, selectValue);
            return retVal;
        }

        private DlmsStruct GetIndexedSelectorDescriptorCustomAem(DlmsDataParameter start, DlmsDataParameter end)
        {
            /*
                <Structure Qty='0004' >
                    <DoubleLongUnsigned Value='{0:X8}'/>
                    <DoubleLongUnsigned Value='{1:X8}'/>
                    <DoubleLongUnsigned Value='00000000'/>
                    <DoubleLongUnsigned Value='00000000'/>
                </Structure>,
            */
            DlmsData startValue = GetDlmsDataForParameter(start);
            DlmsData endValue = GetDlmsDataForParameter(end);
            DlmsData oneLu = new DlmsDoubleLongUnsigned(0);
            DlmsData zeroLu = new DlmsDoubleLongUnsigned(0);

            DlmsData selectValue = new DlmsArray();
            DlmsStruct retVal = new DlmsStruct(startValue, endValue, oneLu, zeroLu, selectValue);
            return retVal;
        }

        private DlmsStruct GetIndexedSelectorDescriptorCustomMoreAem(DlmsDataParameter start, DlmsDataParameter end)
        {
            /*
                <Structure Qty='0004'>
                    <DoubleLongUnsigned Value='{0:X8}'/>
                    <DoubleLongUnsigned Value='{1:X8}'/>
                    <LongUnsigned  Value='0000'/>
                    <LongUnsigned  Value='0000'/>
                </Structure>,
            */

            DlmsData startValue = GetDlmsDataForParameter(start);
            DlmsData endValue = GetDlmsDataForParameter(end);
            DlmsData oneLu = new DlmsLongUnsigned(0);
            DlmsData zeroLu = new DlmsLongUnsigned(0);

            DlmsData selectValue = new DlmsArray();
            DlmsStruct retVal = new DlmsStruct(startValue, endValue, oneLu, zeroLu, selectValue);
            return retVal;
        }

        #endregion Index selector descriptor


        #region encoding using SN reference

        /// <summary>
        /// GetBytesForReadRequest per ShortName
        /// </summary>
        public byte[] GetBytesForReadRequest(ushort ShortNameObisCode)
        {
            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.ReadRequest, ShortNameObisCode, null, null);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        /// <summary>
        /// GetBytesForWriteRequest per ShortName
        /// </summary>
        public byte[] GetBytesForWriteRequest(ushort shortNameObisCode, List<DlmsDataParameter> setParameters)
        {
            DlmsData objectValue = GetDlmsDataForParameter(setParameters[0]);
            //DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.SetRequest, sentInvokeId, dlmsAttibuteDescriptor, objectValue, null);
            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.WriteRequest, shortNameObisCode, objectValue, null);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }


        /// <summary>
        /// GetBytesForActionRequest for ShortName
        /// </summary>
        public byte[] GetBytesForActionRequest(ushort shortNameObisCode, List<DlmsDataParameter> methodParameters)
        {
            DlmsData objectValue = GetDlmsDataForParameter(methodParameters[0]);
            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.ExecRequest, shortNameObisCode, objectValue, null);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }


        /// <summary>
        /// GetBytesForTimedSelectiveAccess per ShortName
        /// </summary>
        public byte[] GetBytesForTimedSelectiveAccess(ushort shortNameObisCode, DateTime selectionStart, DateTime selectionEnd, TimeRangeSelectorType dateTimeEncoding)
        {
            DlmsData rangeDescr = GetTimeSelectorDescriptor(selectionStart, selectionEnd, dateTimeEncoding);
            if (rangeDescr == null)
                return null;

            DlmsSelectiveAccessDescriptor selectiveAccessDescriptor = new DlmsSelectiveAccessDescriptor(1, rangeDescr);
            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.ReadRequest, shortNameObisCode, null, selectiveAccessDescriptor);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }


        /// <summary>
        /// GetBytesForIndexedSelectiveAccessReaRequest for ShortName
        /// </summary>
        public byte[] GetBytesForIndexedSelectiveAccessReadRequest(ushort shortNameObisCode, DlmsDataParameter start, DlmsDataParameter end, IndexSelectorType st)
        {
            DlmsData rangeDescr = GetIndexedSelectorDescriptor(start, end, st);
            if (rangeDescr == null)
                return null;

            DlmsSelectiveAccessDescriptor selectiveAccessDescriptor = new DlmsSelectiveAccessDescriptor(1, rangeDescr);

            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.ReadRequest, shortNameObisCode, null, selectiveAccessDescriptor);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }


        /// <summary>
        /// GetBytesForRangeSelectiveAccessReadRequest for ShortName
        /// </summary>
        public byte[] GetBytesForRangeSelectiveAccessReadRequest(ushort shortNameObisCode, DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttrId, DlmsDataParameter start, DlmsDataParameter end)
        {
            DlmsData rangeDescr = GetRangeSelectorDescriptor(dlmsSelectorFo, selectorAttrId, start, end);
            if (rangeDescr == null)
                return null;

            DlmsSelectiveAccessDescriptor selectiveAccessDescriptor = new DlmsSelectiveAccessDescriptor(1, rangeDescr);

            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.ReadRequest, shortNameObisCode, null, selectiveAccessDescriptor);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        #endregion encoding using SN


        #region ReleaseRequest

        public byte[] GetBytesForReleaseRequest(ReleaseRequestReason? rrr = null)
        {
            //TODO: gestire la 'Release Request Reason'!
            DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.DisconnectRequest, dlmsOptions);
            return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        }

        //public byte[] GetBytesForReleaseRequest()
        //{
        //    DlmsRequest dlmsRequest = new DlmsRequest(DlmsService.DisconnectRequest, dlmsOptions);
        //    return dlmsRequest.ToPduAsync(dlmsNuance, securityMaterial).Result;
        //}
        #endregion ReleaseRequest


        #region GetDlmsData

        private DlmsData GetDlmsDataForParameter(DlmsDataParameter dlmsDataParameter)
        {
            List<DlmsData> dlmsDataList;
            byte[] baValue = null;
            switch (dlmsDataParameter.type)
            {
                case DlmsDataType.Structure:
                    dlmsDataList = new List<DlmsData>();
                    foreach (DlmsDataParameter innerDlmsDataParameter in dlmsDataParameter.paramList)
                    {
                        dlmsDataList.Add(GetDlmsDataForParameter(innerDlmsDataParameter));
                    }
                    DlmsStruct dlmsStruct = new DlmsStruct(dlmsDataList.ToArray());
                    return dlmsStruct;

                case DlmsDataType.CompactArray:
                    dlmsDataList = new List<DlmsData>();
                    foreach (DlmsDataParameter innerDlmsDataParameter in dlmsDataParameter.paramList)
                    {
                        dlmsDataList.Add(GetDlmsDataForParameter(innerDlmsDataParameter));
                    }
                    DlmsCompactArray dlmsCompactArray = new DlmsCompactArray(dlmsDataList.ToArray());
                    return dlmsCompactArray;

                case DlmsDataType.Array:
                    dlmsDataList = new List<DlmsData>();
                    foreach (DlmsDataParameter innerDlmsDataParameter in dlmsDataParameter.paramList)
                    {
                        dlmsDataList.Add(GetDlmsDataForParameter(innerDlmsDataParameter));
                    }
                    DlmsArray dlmsArray = new DlmsArray(dlmsDataList.ToArray());
                    return dlmsArray;

                case DlmsDataType.NullData:
                    return new DlmsNull();

                case DlmsDataType.Bool:
                    byte byVal = byte.Parse(dlmsDataParameter.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    baValue = new byte[1] { byVal };
                    return new DlmsBool(baValue); //Value byte array(nonzero byte value is taken as true)

                //case DlmsDataType.BitString:
                //    return new DlmsBitString(baValue);

                case DlmsDataType.DoubleLong:
                    int intVal = int.Parse(dlmsDataParameter.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    baValue = BitConverter.GetBytes(intVal).Reverse().ToArray();
                    return new DlmsDoubleLong(baValue);

                case DlmsDataType.DoubleLongUnsigned:
                    uint uiVal = uint.Parse(dlmsDataParameter.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    baValue = BitConverter.GetBytes(uiVal).Reverse().ToArray();
                    return new DlmsDoubleLongUnsigned(baValue);

                //////case DlmsDataType.FloatingPoint:
                //////    return new DlmsFloat32(baValue);

                case DlmsDataType.OctetString:
                    baValue = StringByteHelper.StringToByteArray(dlmsDataParameter.value);
                    return new DlmsOctetString(baValue);

                case DlmsDataType.VisibleString:
                    baValue = StringByteHelper.StringToByteArray(dlmsDataParameter.value);
                    return new DlmsVisibleString(baValue);

                //////case DlmsDataType.Bcd:
                //////    return new Tsm.Dlms.Type.dDlmsBcd(baValue);

                case DlmsDataType.Integer:
                    sbyte sbyVal = sbyte.Parse(dlmsDataParameter.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    baValue = new byte[1] { (byte)sbyVal };
                    return new DlmsInteger(baValue);

                case DlmsDataType.Long:
                    short shortVal = short.Parse(dlmsDataParameter.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    baValue = BitConverter.GetBytes(shortVal).Reverse().ToArray();
                    return new DlmsLong(baValue);

                case DlmsDataType.Unsigned:
                    byte byteVal = byte.Parse(dlmsDataParameter.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    baValue = new byte[1] { byteVal };
                    return new DlmsUnsigned(baValue);

                case DlmsDataType.LongUnsigned:
                    ushort ushortVal = ushort.Parse(dlmsDataParameter.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    baValue = BitConverter.GetBytes(ushortVal).Reverse().ToArray();
                    return new DlmsLongUnsigned(baValue);

                case DlmsDataType.Long64:
                    long longValue = long.Parse(dlmsDataParameter.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    baValue = BitConverter.GetBytes(longValue).Reverse().ToArray();
                    return new DlmsLong64(baValue);

                case DlmsDataType.Long64Unsigned:
                    ulong ulongValue = ulong.Parse(dlmsDataParameter.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    baValue = BitConverter.GetBytes(ulongValue).Reverse().ToArray();
                    return new DlmsLong64Unsigned(baValue);

                case DlmsDataType.Enum:
                    byte BEnum = byte.Parse(dlmsDataParameter.value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    baValue = new byte[1] { BEnum };
                    return new DlmsEnum(baValue);

                case DlmsDataType.Float32:
                    baValue = StringByteHelper.StringToByteArray(dlmsDataParameter.value).Reverse().ToArray();
                    return new DlmsFloat32(baValue);

                case DlmsDataType.Float64:
                    baValue = StringByteHelper.StringToByteArray(dlmsDataParameter.value).Reverse().ToArray();
                    return new DlmsFloat64(baValue);

                case DlmsDataType.DateTime:
                    baValue = StringByteHelper.StringToByteArray(dlmsDataParameter.value);
                    baValue = baValue.Skip(1).ToArray();    //Il costruttore di DlmsDateTime non vuole il primo byte dell'anno
                    return new DlmsDateTime(baValue);

                case DlmsDataType.Date:
                    baValue = StringByteHelper.StringToByteArray(dlmsDataParameter.value);
                    return new DlmsDate(baValue);

                case DlmsDataType.Time:
                    baValue = StringByteHelper.StringToByteArray(dlmsDataParameter.value);
                    return new DlmsTime(baValue);
            }

            return null;
        }

        #endregion GetDlmsData

        #endregion encoding


        #region Decoding

        /// <summary>
        /// Extract content of GetRequest responce from device
        /// </summary>
        /// <param name="receivedPacket"></param>
        /// <returns> DlmsData containing the received data</returns>
        public DlmsReceivedData DecodeReceivedPacket(byte[] receivedPacket, string logID)
        {
            DlmsReceivedData dlmsReceivedData = null;
            try
            {
                DlmsResponse dlmsResponse = DlmsResponse.FromPduAsync(receivedPacket, dlmsNuance, securityMaterial).Result;

                if (dlmsResponse != null)
                    dlmsReceivedData = new DlmsReceivedData(dlmsResponse);
                else
                    LoggerManager.Warn($"ID {logID} - Error in decoding packet: {StringByteHelper.ByteArrayToString(receivedPacket)}");
            }
            catch (Exception e)
            {
                //Se l'errore è caratterizzato, allora lo stampiamo sul log, in modo che sia un pò più chiaro
                (string ErrorType, ushort ErrorCode) = MapTsmErrorOnString(e.InnerException);
                if (ErrorType != null)
                {
                    LoggerManager.Warn($"ID {logID} - Error in decoding packet: {StringByteHelper.ByteArrayToString(receivedPacket)}");
                    LoggerManager.Warn($"ID {logID} - Wrapper returned error code 0x{ErrorCode:X4}:{ErrorType} while decoding");
                }
                //Se invece non lo è, allora si stampa tutto lo stack dell'eccezione, così da poter avere più informazioni per chiedere a
                //Tommaso. (Questo dovrebbe essere un caso raro e molto grave)
                else
                    LoggerManager.Warn($"ID {logID} - Error in decoding packet: {StringByteHelper.ByteArrayToString(receivedPacket)} \n {e}");
            }
            return dlmsReceivedData;
        }

        /// <summary>
        /// Rimappa i codici di errore del wrapper Tsm fornendone una descrizione
        /// </summary>
        /// <param name="message"></param>
        /// <returns>La stringa che identifica l'errore, null se il codice non è presente o non è stato mappato</returns>
        private (string, ushort) MapTsmErrorOnString(Exception innerException)
        {
            string TsmErrorTag = "res=0x";
            if (innerException.Message.Contains(TsmErrorTag))
            {
                string[] Split = innerException.Message.Split(new string[] { TsmErrorTag }, StringSplitOptions.None);

                string ErrorCodeString = Split[1];

                bool Parsed = ushort.TryParse(ErrorCodeString, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort ErrorCode);
                if (Parsed)
                {
                    //Si rimappano solo gli errori che possono avere senso in fase di decodifica di un pacchetto,
                    //per tutti gli altri, (che comunque in questa fase non dovrebbero verificarsi mai),
                    //si ritorna un valore nullo, lasciando stampare successivamente lo stack dell'eccezione
                    switch ((Tsm.Result)ErrorCode)
                    {
                        case Tsm.Result.ConstraintFail:
                            return ("Constraint failure (limits, bad data, ...)", ErrorCode);
                        case Tsm.Result.OtherError:
                            return ("Other Error", ErrorCode);
                        case Tsm.Result.ActivationError:
                            return ("Library Activation Error", ErrorCode);
                        case Tsm.Result.IntegrityError:
                            return ("Security Error (Checksum, CRC or MAC error probably due to mismatched key)", ErrorCode);
                        case Tsm.Result.MalformedPdu:
                            return ("Malformed packet (PDU structure is not correct)", ErrorCode);
                        default:
                            break;
                    }
                    return (null, 0);
                }
            }
            return (null, 0);
        }

        #endregion Decoding


        #region Metodi per gestione del frame counter

        /// <summary>
        /// Se il securityMateriall del decoder è DlmsAesGcm128SecurityMaterial, aggiorna il LocalFrameCounter col nuovo valore passatogli
        /// </summary>
        /// <param name="localFrameCounter">Nuovo valore del LocalFrameCounter</param>
        public void UpdateLocalFrameCounter(uint localFrameCounter)
        {
            lock (securityMaterial)
            {
                if (securityMaterial is DlmsAesGcm128SecurityMaterial SecMat)
                {
                    securityMaterial = new DlmsAesGcm128SecurityMaterial(
                        SecMat.AuthKey, SecMat.CryptoKey,
                        SecMat.Flags, SecMat.LocalSystemTitle,
                        SecMat.RemoteSystemTitle, localFrameCounter,
                        SecMat.RemoteFrameCounter, SecMat.InputPolicy,
                        SecMat.OutputPolicy);
                }
            }
        }

        /// <summary>
        /// Se il securityMaterial del decoder è DlmsAesGcm128SecurityMaterial, incrementa il LocalFrameCounter.
        /// </summary>
        public void IncrementLocalFrameCounter()    //TODO [Lorenzo]: Chiedere a Tommaso di fornire un metodo per modificare il framecounter senza costruire un nuovo SecMat
        {
            lock (securityMaterial)
            {
                if (securityMaterial is DlmsAesGcm128SecurityMaterial SecMat)
                {
                    securityMaterial = new DlmsAesGcm128SecurityMaterial(
                        SecMat.AuthKey, SecMat.CryptoKey,
                        SecMat.Flags, SecMat.LocalSystemTitle,
                        SecMat.RemoteSystemTitle, SecMat.LocalFrameCounter + 1,
                        SecMat.RemoteFrameCounter, SecMat.InputPolicy,
                        SecMat.OutputPolicy);
                }
            }
        }

        /// <summary>
        /// Se il securityMaterial del decoder è DlmsAesGcm128SecurityMaterial, restituisce il valore del LocalFrameCounter
        /// </summary>
        public uint GetLocalFrameCounter()
        {
            if (securityMaterial is DlmsAesGcm128SecurityMaterial SecMat)
            {
                return SecMat.LocalFrameCounter;
            }
            return 0;
        }

        /// <summary>
        /// Se il securityMaterial del decoder è DlmsAesGcm128SecurityMaterial, restituisce il valore del RemoteFrameCounter
        /// </summary>
        public uint GetRemoteFrameCounter()
        {
            if (securityMaterial is DlmsAesGcm128SecurityMaterial SecMat)
            {
                return SecMat.RemoteFrameCounter;
            }
            return 0;
        }

        #endregion Metodi per gestione del frame counter

        #region Richiesta comunicazione autenticata

        /// <summary>
        /// Controlla se il decoder ha il flag di autenticazione
        /// </summary>
        /// <returns>True se l'autenticazione è presente, false altrimenti</returns>
        public bool IsAuthenticatedCommunication()
        {
            if (!(securityMaterial is DlmsAesGcm128SecurityMaterial))
                return false;

            return securityMaterial.InputPolicy.HasFlag(DlmsSecuritySuiteFeatures.Authentication);
        }

        /// <summary>
        /// Determines if the decoder is using ciphering based on the decoder type.
        /// </summary>
        /// <returns>True if the decoder is using ciphering, otherwise false.</returns>
        public bool IsCypheredDecoder()
        {
            switch (decoderType)
            {
                case DecoderType.Unknown:
                case DecoderType.Standard:
                case DecoderType.Panasonic:
                case DecoderType.NoSecurity:
                    return false;
                case DecoderType.LLSNoCiphering:
                case DecoderType.HighLevelSecurity:
                case DecoderType.CompleteHls:
                    return true;
                default:
                    return false;
            }
        }

        #endregion Richiesta comunicazione autenticata
    }


    #region Classi per configurazione del Decoder

    public class DlmsDecoderParameters
    {
        public DecoderType decoderType;

        public SecurityLevel securityLevel { get; set; }

        public DlmsOptionParameters dlmsOptionParameters { get; set; }

        public DlmsChannelParameters dlmsChannelParameters { get; set; }

        public HdlcParameters hdlcParameters { get; set; }

        public DlmsSecuritySuiteFeatures inputPolicy { get; set; }
        public DlmsSecuritySuiteFeatures outputPolicy { get; set; }

        //Flag per decidere il formato del time_selector
        public bool TimeSelectorForItron { get; set; } = false;

        //Attributi che non sono presenti nella omonima classe di Tsm
        public bool sendLocalSystemTitle { get; set; } = false;
    }

    public class DlmsOptionParameters
    {
        //
        // Summary:
        //     DLMS Conformance bits
        //     See DLMS UA 1000-2 Ed. 8.0 par. 9.4.6.1 "Negotiation of services and options
        //     - the conformance block"
        public DlmsConformance? Conformance { get; set; }
        //
        // Summary:
        //     Max (receive) PDU size
        //     See DLMS UA 1000-2 Ed. 8.0, par. 9.1.4.8 "Maximum PDU size"
        public ushort? MaxPDUSize { get; set; }
        //
        // Summary:
        //     Session key
        //     Aka dedicated-key. See DLMS UA 1000-2 Ed. 8.0, par. 9.2.5.1 "Symmetric keys types"
        public byte[] SessionKey { get; set; }
        //
        // Summary:
        //     User ID in HLS authentication
        //     Aka calling-AE-invocation-id. See DLMS UA 1000-1 Ed. 11.0, par. 4.4.2 "Client
        //     user identification"
        public byte? UserId { get; set; }
        //
        // Summary:
        //     ACSE Application Context Name
        //     See DLMS UA 1000-2 Ed. 8.0, par. 9.4.2.2.2 "The COSEM application context"
        public ApplicationContext? ACSEApplicationContextId { get; set; }
        //
        // Summary:
        //     Authentication Mechanism Id
        //     See DLMS UA 1000-2 Ed. 8.0, par. 9.4.2.2.3 "The COSEM authentication mechanism
        //     name"
        public AuthenticationMechanism? AuthenticationMechanismId { get; set; }
        //
        // Summary:
        //     Authentication Value
        //     In "client" role.
        //     Initiating: aka calling-authentication-value, aka the (LLS) password or the (HLS)
        //     challenge CtoS.
        //     Responding: aka responding-authentication-value, aka the (HLS) challenge StoC.
        public byte[] AuthenticationValue { get; set; }
        //
        // Summary:
        //     Peer system title
        //     In "client" role.
        //     Initiating: aka calling-AP-title, aka this client system title.
        //     Responding: aka responding-AP-title, aka peer's system title.
        public byte[] APTitle { get; set; }
    }

    public class DlmsChannelParameters
    {
        //////
        ////// Summary:
        //////     The proposed xDLMS conformance block
        //////     See DLMS UA 1000-2 section 9.4.6.1 "Negotiation of services and options – the
        //////     conformance block"
        ////public DlmsConformance conformance { get; set; }
        //
        // Summary:
        //     Any special protocol handling dictated by running firmware implementing an unperfect
        //     or incomplete compliance with Dlms standard
        public DlmsNuance nuance { get; set; }
        //////
        ////// Summary:
        //////     How many milliseconds to wait for a response
        ////public uint timeoutMS { get; set; }
        //////
        ////// Summary:
        //////     The maximum transmit PDU size, in bytes
        ////public ushort txMaxPDUSize { get; set; }
        //////
        ////// Summary:
        //////     The id of the associating user
        ////public byte userId { get; set; }
        //
        // Summary:
        //     security material if needed
        public SecurityMaterial securityMaterial;
        //////
        ////// Summary:
        //////     Indicates if association is pre-established
        ////public bool preEstablished;
        //////
        ////// Summary:
        //////     Client Id used to query the peer, reference to the current association
        ////public ushort clientId { get; set; }
        ////
        //// Summary:
        ////     Client To Server HLS Challenge
        //public byte[] CtoS { get; set; }
    }

    public class HdlcParameters
    {
        // Summary:
        //     To be used to build local Hdlc address
        public ushort clientProfile;
        ////
        //// Summary:
        ////     To be used to build local Hdlc address
        //public ushort localLogicalAddress;
        ////
        //// Summary:
        ////     To be used to build local Hdlc address
        //public ushort localPhysicalAddress;
        //
        // Summary:
        //     To be used to build remote Hdlc address
        public ushort remoteLogicalAddress;
        //
        // Summary:
        //     To be used to build remote Hdlc address
        public ushort remotePhysicalAddress;
        //
        // Summary:
        //     Number of granted retries
        public uint MaxRetriesCount { get; set; }
        //
        // Summary:
        //     Retry timeout milliseconds
        public uint RetryTimeoutMS { get; set; }
        //
        // Summary:
        //     If >0, is sent into hdlc connection "opts"
        public uint RxMaxPDUSize { get; set; }
        //
        // Summary:
        //     Send options as max pdu rx, max pdu tx
        public bool SendConnectOptions { get; set; }
        //
        // Summary:
        //     Timeout milliseconds
        public uint TimeoutMS { get; set; }
        //
        // Summary:
        //     Maximum trasmissible pdu
        public uint TxMaxPDUSize { get; set; }
        //
        // Summary:
        //     Window size receivable
        public uint WinSizeRx { get; set; }
        //
        // Summary:
        //     Window size trasmissible
        public uint WinSizeTx { get; set; }
    }

    public enum SecurityLevel
    {
        NoSecurity,
        LowLevelSecurity,
        HighLevelSecurity,
        HighLevelSecuritySessionKey
    }

    //Servirà davvero? 
    public enum DecoderType
    {
        Unknown = 0x00,
        Standard = 0x01,
        Panasonic = 0x02,
        NoSecurity = 0x03,
        LLSNoCiphering = 0x04,
        HighLevelSecurity = 0x05,
        CompleteHls = 0x6,
    }

    #endregion classi per configurazione del Decoder


    #region Classi per la mappatura tra Wrapper e SAC

    public class DlmsReceivedData
    {
        public DlmsServiceType dlmsServiceType = DlmsServiceType.Unknown;

        public DlmsResult DlmsResult { get; set; } = DlmsResult.TnvLibraryErrcode;

        public DlmsAssociationOptions dlmsAssociationOptions { get; protected set; }

        public List<DlmsValueAndType> ValueAndTypeList { get; protected set; }

        /// <summary>
        /// Proprietà per il primo elemento della lista: 
        ///     -get->Ritorna il primo elemento
        ///     -set->Inizializza la lista e setta il primo elemento
        /// </summary>
        public DlmsValueAndType dlmsValueAndType { get { return ValueAndTypeList?[0]; } set { ValueAndTypeList = new List<DlmsValueAndType>() { new DlmsValueAndType(value) }; ValueAndTypeList[0] = value; } }

        public byte InvokeId { get; set; }

        /// <summary>
        /// True se il risultato è success, false in tutti gli altri casi
        /// </summary>
        public bool Success { get { return DlmsResult == DlmsResult.Success; } }

        /// <summary>
        /// Il numero di elementi contenuti nell'aggregato, -1 se non è un aggregato
        /// </summary>
        public int ArrayElements
        {
            get
            {
                if (dlmsValueAndType.dlmsDataType == DlmsDataType.Array || dlmsValueAndType.dlmsDataType == DlmsDataType.Structure || dlmsValueAndType.dlmsDataType == DlmsDataType.CompactArray)
                    return ((DlmsValueAndType[])dlmsValueAndType.value).Length;
                else
                    return -1;
            }
        }

        //Costruttore per Test
        public DlmsReceivedData(DlmsValueAndType valAndType)
        {
            ValueAndTypeList = new List<DlmsValueAndType>
            {
                valAndType
            };
        }

        public DlmsReceivedData(DlmsResponse dlmsResponse)
        {
            parseDlmsResponse(dlmsResponse);
        }

        //Costruttore aggiunto per quando è necessario ritornare un DlmsReceiveData anche se dal wrapper è stato ritornato null
        public DlmsReceivedData()
        {
            DlmsResult = DlmsResult.NoAnswer;
            dlmsServiceType = DlmsServiceType.Unknown;
            //dataValidity = false;
        }

        private void parseDlmsResponse(DlmsResponse dlmsResponse)
        {
            //Mappatura del tipo di risposta
            byte serviceType = (byte)dlmsResponse.Service;
            if (Enum.IsDefined(typeof(DlmsServiceType), serviceType))
                dlmsServiceType = (DlmsServiceType)serviceType;

            if ((dlmsResponse.Service == DlmsService.ConnectResponse) && (dlmsResponse.Options != null))
            {
                dlmsAssociationOptions = new DlmsAssociationOptions(dlmsResponse.Options);
            }

            //MessageId
            InvokeId = dlmsResponse.MessageId;

            //Nella push è null. Anche nella GetResponse di un array

            //[26/09/23]: Sembra che l'AttributeDescriptor non sia inserito in nessun tipo di Response, tranne che nelle push??
            //[26/04/24]: (Lorenzo) Parlando con Tommaso, si è notato che l'AttributeDescriptor della DLmsResponse è popolato
            // SOLAMENTE nel caso di EventNotification. In tutti gli altri casi è SEMPRE VUOTO.
            //sezioni 9.3.10 e 9.3.11 GreenBook 8-3

            //Nelle SetResponse/ActionResponse/ConnectResponse è null
            //ValueAndTypeList = dlmsResponse.Data?.Select(t => parseDlmsData(t)).ToList();
            if (dlmsResponse.Data != null)
            {
                ValueAndTypeList = new List<DlmsValueAndType>();
                //Mappatura del tipo di dato
                for (int i = 0; i < dlmsResponse.Data.Length; i++)
                {
                    ValueAndTypeList.Add(parseDlmsData(dlmsResponse.Data[i]));
                }
            }

            DlmsResult = mapResult(dlmsResponse.ServiceResult[0]);

            //Controllo aggiunto perchè anche in caso di Servizio ExceptionResponse, se non ci sono errori,
            //il wrapper usa come Result il Success. In questo caso noi lo rimappiamo.
            if (dlmsServiceType == DlmsServiceType.ExceptionResponse && DlmsResult == DlmsResult.Success)
                DlmsResult = DlmsResult.ExceptionResponse;

            //Controllo aggiunto perchè anche in caso di Servizio GetResponseWithList,
            //il wrapper usa come Service il GetResponse. In questo caso noi lo rimappiamo.
            //Nota: nel caso sfortunato in cui sia un GetResponseWithList con un solo oggetto, il ServiceType resta GetResponse
            if (dlmsServiceType == DlmsServiceType.GetResponse && ValueAndTypeList.Count > 1)
                dlmsServiceType = DlmsServiceType.GetResponseWithList;
        }

        private DlmsValueAndType parseDlmsData(DlmsData dlmsData)
        {
            if (dlmsData == null)
            {
                return new DlmsValueAndType(DlmsDataType.NullData, "Field Tsm.DlmsResponse.DlmsData was null");
            }

            DlmsDataType tmpDlmsDataType = mapDataType(dlmsData.Type);
            object tmpVal = dlmsData.Value;

            if ((tmpDlmsDataType == DlmsDataType.Array) ||
                (tmpDlmsDataType == DlmsDataType.Structure) ||
                (tmpDlmsDataType == DlmsDataType.CompactArray))
            {
                DlmsData[] multiVal = dlmsData.Value as DlmsData[];
                List<DlmsValueAndType> valueList = new List<DlmsValueAndType>();
                foreach (DlmsData ddata in multiVal)
                {
                    valueList.Add(parseDlmsData(ddata));
                }
                tmpVal = valueList.ToArray();
            }

            return new DlmsValueAndType(tmpDlmsDataType, tmpVal);
        }

        public override string ToString()
        {
            StringBuilder s = new StringBuilder();

            s.Append($"<{dlmsServiceType}>");
            s.Append($"<Result={DlmsResult}/>");
            if (ValueAndTypeList != null)
                foreach (DlmsValueAndType item in ValueAndTypeList)
                {
                    if (item != null)
                    {
                        s.Append($"<Data>");
                        s.Append($"{item}");
                        s.Append($"</Data>");
                    }
                }
            s.Append($"</{dlmsServiceType}>");

            return s.ToString();
        }

        private DlmsDataType mapDataType(TsmType tsmType)
        {
            DlmsDataType RetVal;

            if (!Enum.TryParse(tsmType.ToString(), out RetVal))
            {
                switch (tsmType)
                {
                    case TsmType.Null:
                        RetVal = DlmsDataType.NullData;
                        break;

                    case TsmType.OctectString:
                        RetVal = DlmsDataType.OctetString;
                        break;

                    case TsmType.Utf8String:
                        break;

                    case TsmType.Struct:
                        RetVal = DlmsDataType.Structure;
                        break;
                }
            }
            return RetVal;
        }

        private DlmsResult mapResult(Tsm.Result tsmResult)
        {
            /*
             * Mappatura tra Tsm.Result e DlmsResult suggerita da Tommaso
                public enum DlmsResult
                {
                    Success = 0,  --> Success = 0
                    HardwareFault = 1, --> HardwareError = 16
                    TemporaryFailure = 2, --> TemporaryFail = 53
                    ReadWriteDenied = 3, --> AccessDenied = 52
                    ObjectUndefined = 4, --> ObjectNotFound = 50
                    ObjectClassInconsistent = 9, --> 0x8009 (non mappato nel wrapper)
                    ObjectUnavailable = 11, --> MemberNotFound = 51
                    TypeUnmatched = 12, --> BadInputType = 54
                    ScopeOfAccessViolated = 13, --> 0x800D (non mappato nel wrapper)
                    DataBlockUnavailable = 14, --> 0x800E (non mappato nel wrapper)
                    LongGetAborted = 15, --> 0x800F (non mappato nel wrapper)
                    NoLongGetInProgress = 16, --> 0x8010 (non mappato nel wrapper)
                    LongSetAborted = 17, --> 0x8011 (non mappato nel wrapper)
                    NoLongSetInProgress = 18, --> 0x8012 (non mappato nel wrapper)
                    OtherReason = 250, --> OtherError = 14
                    NoAnswer = -1,
                    TnvLibraryErrcode = -2,
                }
             */

            ushort usResult = (ushort)tsmResult;

            switch (usResult)
            {
                case (ushort)Tsm.Result.Success:
                    return DlmsResult.Success;

                case (ushort)Tsm.Result.AuthRequired:
                    return DlmsResult.AuthRequired;

                case (ushort)Tsm.Result.HardwareError:
                    return DlmsResult.HardwareFault;

                case (ushort)Tsm.Result.TemporaryFail:
                    return DlmsResult.TemporaryFailure;

                case (ushort)Tsm.Result.AccessDenied:
                    return DlmsResult.ReadWriteDenied;

                case (ushort)Tsm.Result.ObjectNotFound:
                    return DlmsResult.ObjectUndefined;

                case 0x8009: //Non mappato nell'enumerativo Tsm.Result del wrapper
                    return DlmsResult.ObjectClassInconsistent;

                case (ushort)Tsm.Result.MemberNotFound:
                    return DlmsResult.ObjectUnavailable;

                case (ushort)Tsm.Result.BadInputType:
                    return DlmsResult.TypeUnmatched;

                case 0x800D: //Non mappato nell'enumerativo Tsm.Result del wrapper
                    return DlmsResult.ScopeOfAccessViolated;

                case 0x800E: //Non mappato nell'enumerativo Tsm.Result del wrapper
                    return DlmsResult.DataBlockUnavailable;

                case 0x800F: //Non mappato nell'enumerativo Tsm.Result del wrapper
                    return DlmsResult.LongGetAborted;

                case 0x8010: //Non mappato nell'enumerativo Tsm.Result del wrapper
                    return DlmsResult.NoLongGetInProgress;

                case 0x8011: //Non mappato nell'enumerativo Tsm.Result del wrapper
                    return DlmsResult.LongSetAborted;

                case 0x8012: //Non mappato nell'enumerativo Tsm.Result del wrapper
                    return DlmsResult.NoLongSetInProgress;

                case (ushort)Tsm.Result.AuthFailure:
                    return DlmsResult.AuthenticationFailure;

                case (ushort)Tsm.Result.OtherError:
                    return DlmsResult.OtherReason;

                default:
                    return DlmsResult.TnvLibraryErrcode;
            }
        }

        public bool tryGetMaxPduSize(out int maxPduSize)
        {
            maxPduSize = 0;
            if (dlmsAssociationOptions == null)
                return false;

            if (!dlmsAssociationOptions.MaxPDUSize.HasValue)
                return false;

            maxPduSize = dlmsAssociationOptions.MaxPDUSize.Value;
            return true;
        }

        public bool isBlockTransferWithGetAllowed(out bool btwg)
        {
            btwg = false;

            if (dlmsAssociationOptions == null)
                return false;

            if (!dlmsAssociationOptions.Conformance.HasValue)
                return false;

            btwg = dlmsAssociationOptions.Conformance.Value.HasFlag(DlmsConformanceTsmMap.BlockTransferOnGet);
            return true;
        }
    }

    // Summary:
    //     DLMS Options announced / negotiated with the peer
    //     Every field is optional, where null means not specified.
    //     A null field on outgoing options is not announced to the peer.
    //     A null field on ingoing options had not been specified by the peer.
    public class DlmsAssociationOptions
    {
        public DlmsAssociationOptions(DlmsOptions dlmsOption)
        {
            //Conformance
            if (dlmsOption.Conformance != null)
                Conformance = (DlmsConformanceTsmMap)((uint)dlmsOption.Conformance);

            //MaxPDUSize
            MaxPDUSize = dlmsOption.MaxPDUSize;

            //SessionKey
            if (dlmsOption.SessionKey != null)
            {
                SessionKey = new byte[dlmsOption.SessionKey.Length];
                Array.Copy(dlmsOption.SessionKey, SessionKey, dlmsOption.SessionKey.Length);
            }

            //UserId
            UserId = dlmsOption.UserId;

            //ACSEApplicationContextId
            if (dlmsOption.ACSEApplicationContextId != null)
                ACSEApplicationContextId = (ApplicationContextTsmMap)((byte)dlmsOption.ACSEApplicationContextId);

            //AuthenticationMechanismId
            if (dlmsOption.AuthenticationMechanismId != null)
                AuthenticationMechanismId = (AuthenticationMechanismTsmMap)((byte)dlmsOption.AuthenticationMechanismId);

            //AuthenticationValue
            if (dlmsOption.AuthenticationValue != null)
            {
                AuthenticationValue = new byte[dlmsOption.AuthenticationValue.Length];
                Array.Copy(dlmsOption.AuthenticationValue, AuthenticationValue, dlmsOption.AuthenticationValue.Length);
            }

            //AuthenticationValue
            if (dlmsOption.APTitle != null)
            {
                APTitle = new byte[dlmsOption.APTitle.Length];
                Array.Copy(dlmsOption.APTitle, APTitle, dlmsOption.APTitle.Length);
            }
        }


        //
        // Summary:
        //     DLMS Conformance bits
        //     See DLMS UA 1000-2 Ed. 8.0 par. 9.4.6.1 "Negotiation of services and options
        //     - the conformance block"
        public DlmsConformanceTsmMap? Conformance { get; set; }
        //
        // Summary:
        //     Max (receive) PDU size
        //     See DLMS UA 1000-2 Ed. 8.0, par. 9.1.4.8 "Maximum PDU size"
        public ushort? MaxPDUSize { get; set; }
        //
        // Summary:
        //     Session key
        //     Aka dedicated-key. See DLMS UA 1000-2 Ed. 8.0, par. 9.2.5.1 "Symmetric keys types"
        public byte[] SessionKey { get; set; }
        //
        // Summary:
        //     User ID in HLS authentication
        //     Aka calling-AE-invocation-id. See DLMS UA 1000-1 Ed. 11.0, par. 4.4.2 "Client
        //     user identification"
        public byte? UserId { get; set; }
        //
        // Summary:
        //     ACSE Application Context Name
        //     See DLMS UA 1000-2 Ed. 8.0, par. 9.4.2.2.2 "The COSEM application context"
        public ApplicationContextTsmMap? ACSEApplicationContextId { get; set; }
        //
        // Summary:
        //     Authentication Mechanism Id
        //     See DLMS UA 1000-2 Ed. 8.0, par. 9.4.2.2.3 "The COSEM authentication mechanism
        //     name"
        public AuthenticationMechanismTsmMap? AuthenticationMechanismId { get; set; }
        //
        // Summary:
        //     Authentication Value
        //     In "client" role.
        //     Initiating: aka calling-authentication-value, aka the (LLS) password or the (HLS)
        //     challenge CtoS.
        //     Responding: aka responding-authentication-value, aka the (HLS) challenge StoC.
        public byte[] AuthenticationValue { get; set; }
        //
        // Summary:
        //     Peer system title
        //     In "client" role.
        //     Initiating: aka calling-AP-title, aka this client system title.
        //     Responding: aka responding-AP-title, aka peer's system title.
        public byte[] APTitle { get; set; }
    }

    public class DlmsValueAndType
    {
        public readonly DlmsDataType dlmsDataType;
        public readonly object value;

        static readonly DlmsDataType[] AggregatedValues = new DlmsDataType[] { DlmsDataType.Array, DlmsDataType.Structure, DlmsDataType.CompactArray };

        public DlmsValueAndType(DlmsDataType dlmsDataType, object value)
        {
            this.dlmsDataType = dlmsDataType;
            this.value = value;
        }

        //Costruttore di copia
        public DlmsValueAndType(DlmsValueAndType copy)
        {
            dlmsDataType = copy.dlmsDataType;
            value = copy.value;
        }

        public override string ToString()
        {
            StringBuilder s = new StringBuilder();
            try
            {
                switch (dlmsDataType)
                {
                    case DlmsDataType.NullData:
                        s.Append("<NullData/>");
                        break;
                    case DlmsDataType.Array:
                        s.Append($"<Array[{((DlmsValueAndType[])value).Length:X}]>");
                        foreach (var item in (DlmsValueAndType[])value)
                            s.Append($"{item}");
                        s.Append($"</Array>");
                        break;
                    case DlmsDataType.CompactArray:
                        s.Append($"<CompactArray[{((DlmsValueAndType[])value).Length:X}]>");
                        foreach (var item in (DlmsValueAndType[])value)
                            s.Append($"{item}");
                        s.Append($"</CompactArray>");
                        break;
                    case DlmsDataType.Structure:
                        s.Append($"<Structure[{((DlmsValueAndType[])value).Length:X}]>");
                        foreach (var item in (DlmsValueAndType[])value)
                            s.Append($"{item}");
                        s.Append($"</Structure>");
                        break;
                    case DlmsDataType.Bool:
                        s.Append($"<Bool={(bool)value}/>");
                        break;
                    case DlmsDataType.BitString:
                        s.Append($"<BitString={BitArrayHelper.BitArrayToString((BitArray)value)}/>");
                        break;
                    case DlmsDataType.DoubleLong:
                        s.Append($"<DoubleLong={(int)value:X8}/>");
                        break;
                    case DlmsDataType.DoubleLongUnsigned:
                        s.Append($"<DoubleLongUnsigned={(uint)value:X8}/>");
                        break;
                    case DlmsDataType.FloatingPoint:
                        s.Append($"<FloatingPoint='NotPrintable'/>");
                        break;
                    case DlmsDataType.OctetString:
                        s.Append($"<OctetString={StringByteHelper.ByteArrayToString((byte[])value)}/>");
                        break;
                    case DlmsDataType.VisibleString:
                        s.Append($"<VisibleString= {(string)value}/>");
                        break;
                    case DlmsDataType.Bcd:
                        s.Append($"<Bcd='NotPrintable'/>");
                        break;
                    case DlmsDataType.Integer:
                        s.Append($"<Integer={(sbyte)value:X2}/>");
                        break;
                    case DlmsDataType.Long:
                        s.Append($"<Long={(short)value:X4}/>");
                        break;
                    case DlmsDataType.Unsigned:
                        s.Append($"<Unsigned={(byte)value:X2}/>");
                        break;
                    case DlmsDataType.LongUnsigned:
                        s.Append($"<LongUnsigned={(ushort)value:X4}/>");
                        break;
                    case DlmsDataType.Long64:
                        s.Append($"<Long64={(long)value:X16}/>");
                        break;
                    case DlmsDataType.Long64Unsigned:
                        s.Append($"<Long64Unsigned={(ulong)value:X16}/>");
                        break;
                    case DlmsDataType.Enum:
                        s.Append($"<Enum={(byte)value:X2}/>");
                        break;
                    case DlmsDataType.Float32:
                        s.Append($"<Float32={(float)value}/>");
                        break;
                    case DlmsDataType.Float64:
                        s.Append($"<Float64={(double)value}/>");
                        break;
                    case DlmsDataType.DateTime:
                        s.Append($"<DateTime={new DlmsDateTimeValue(value)}/>");
                        break;
                    case DlmsDataType.Date:
                        s.Append($"<Date={new DlmsDateValue(value)}/>");
                        break;
                    case DlmsDataType.Time:
                        s.Append($"<Time={new DlmsTimeValue(value)}/>");
                        break;
                    case DlmsDataType.DontCare:
                        s.Append($"<DontCare='NotPrintable'/>");
                        break;
                    default:
                        break;
                }
            }
            catch (InvalidCastException)
            {
                s.Append($"<{dlmsDataType}='CastError'/>");
            }
            catch (Exception)
            {
                s.Append($"<{dlmsDataType}='AnotherErrorWhilePrinting'/>");
            }
            return s.ToString();
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
                return true;

            if (obj is DlmsValueAndType x)
            {
                if (x.dlmsDataType == dlmsDataType && AggregatedValues.Contains(dlmsDataType))
                {
                    DlmsValueAndType[] Children = GetAllChildren();
                    DlmsValueAndType[] XChildren = x.GetAllChildren();

                    for (int i = 0; i < Children.Length; i++)
                    {
                        if (AggregatedValues.Contains(Children[i].dlmsDataType))
                        {
                            if (!Children[i].Equals(XChildren[i]))
                                return false;
                        }
                        else if (Children[i].dlmsDataType != XChildren[i].dlmsDataType)
                            return false;
                        else
                        {
                            if (Children[i].value is byte[] v)
                            {
                                if (!v.SequenceEqual((byte[])XChildren[i].value))
                                    return false;
                            }
                            else if (!Children[i].value.Equals(XChildren[i].value))
                                return false;
                        }
                    }
                }
                else if (x.dlmsDataType != dlmsDataType || !x.value.Equals(value))
                    return false;
                return true;
            }
            return false;
        }
        public override int GetHashCode()
        {
            if (AggregatedValues.Contains(dlmsDataType))
            {
                int result = 0;
                foreach (DlmsValueAndType item in GetAllChildren())
                {
                    result ^= item.GetHashCode();
                }
                return result;
            }
            else
                return dlmsDataType.GetHashCode() ^ value.GetHashCode();
        }

        /// <summary>
        /// Dato un valore di una OctetString e un tipo di dato, ricerca l'OctetString con il valore specificato e ritorna il primo tag 'fratello' del tipo specificato.
        /// </summary>
        /// <param name="strValue">Il valore del tag OctetString</param>
        /// <param name="dlmsDataType">Il tipo del tag da ritornare</param>
        /// <returns></returns>
        public DlmsValueAndType GetValueByInstanceID(string strValue, DlmsDataType dlmsDataType)
        {
            if (!AggregatedValues.Contains(this.dlmsDataType))
                return null;

            bool found = false;
            DlmsValueAndType retVal = null;
            DlmsValueAndType[] siblingls = (DlmsValueAndType[])value;
            foreach (DlmsValueAndType sibling in siblingls/*.Where(s => !AggregatedValues.Contains(s.dlmsDataType))*/)
            {
                if ((sibling.dlmsDataType == DlmsDataType.OctetString) && (StringByteHelper.ByteArrayToString((byte[])sibling.value) == strValue))
                    found = true;

                if ((found) && (sibling.dlmsDataType == dlmsDataType)) //Aggiunta condizione sul value !=, altrimento se cerco una OctetSTring ritorna subito il valore su cui fa found
                    if ((sibling.dlmsDataType == DlmsDataType.OctetString) && (StringByteHelper.ByteArrayToString((byte[])sibling.value) == strValue)) //In sostanza qui sarebbe sè stesso !!
                    { /*continue;*/ }
                    else
                        return sibling;
            }

            if (found)
                return null;

            foreach (DlmsValueAndType sibling in siblingls.Where(s => AggregatedValues.Contains(s.dlmsDataType)))
            {
                retVal = sibling.GetValueByInstanceID(strValue, dlmsDataType);
                if (retVal != null)
                    return retVal;
            }

            return null;
        }

        /// <summary>
        /// Cerca in un array o struttura DLMS tutti i tag dello stesso tipo
        /// </summary>
        /// <param name="type">Tipo dei tag da cercare</param>
        /// <returns>Un array con tutti i nodi del tipo cercato</returns>
        public DlmsValueAndType[] SelectNodes(DlmsDataType type)
        {
            if (!AggregatedValues.Contains(dlmsDataType))
                return null;

            DlmsValueAndType[] ChildNodes = (DlmsValueAndType[])value;
            Queue<DlmsValueAndType> TargetTags = new Queue<DlmsValueAndType>();
            foreach (var Tag in ChildNodes)
            {
                if (Tag.dlmsDataType == type)
                    TargetTags.Enqueue(Tag);
            }
            return TargetTags.ToArray();
        }

        /// <summary>
        /// Cerca in array o struttura DLMS il primo tag di un certo tipo
        /// </summary>
        /// <param name="type">Il DlmsValueAndType.value (è un object) del nodo cercato</param>
        /// <returns>Il valore del nodo cercato</returns>
        public DlmsValueAndType SelectSingleNode(DlmsDataType type)
        {
            if (!AggregatedValues.Contains(dlmsDataType))
            {
                if (dlmsDataType != type)
                    return null;
                else
                    return this;    //Se non è un aggreggato ma lui è il tipo stesso cercato, allora ritorna sè stesso
            }

            DlmsValueAndType[] ChildNodes = (DlmsValueAndType[])value;
            return ChildNodes.FirstOrDefault(c => c.dlmsDataType == type);
        }

        /// <summary>
        /// Controlla se l'elemento passatogli è un aggregato. Se lo è ritorna l'ultimo figlio, altrimenti ritorna null.
        /// </summary>
        public DlmsValueAndType LastChild()
        {
            if (!AggregatedValues.Contains(dlmsDataType))
                return null;

            DlmsValueAndType[] Arr = (DlmsValueAndType[])value;
            return Arr[Arr.Length - 1];
        }

        /// <summary>
        /// Ritorna il figlio i-esimo di un nodo. Ritorna null se non è un tipo aggregato. 
        /// </summary>
        public DlmsValueAndType GetChildNode(int i)
        {
            if (!AggregatedValues.Contains(dlmsDataType))
                return null;

            DlmsValueAndType[] Children = (DlmsValueAndType[])value;
            return Children[i];
        }

        /// <summary>
        /// Ritorna un array con tutti i tag figli.
        /// </summary>
        public DlmsValueAndType[] GetAllChildren()
        {
            if (!AggregatedValues.Contains(dlmsDataType))
                return null;

            DlmsValueAndType[] Children = (DlmsValueAndType[])value;
            return Children;
        }

        /// <summary>
        /// Sostituisce il figlio i-esimo con il nuovo DlmsVAlueAndType.
        /// </summary>
        public void ReplaceChild(int i, DlmsValueAndType newChild)
        {
            if (dlmsDataType != DlmsDataType.Structure)
                return;

            DlmsValueAndType[] Children = (DlmsValueAndType[])value;
            Children[i] = new DlmsValueAndType(newChild);
        }
    }

    #region ---- Classi di mappatura di valori di tipo DateTime ----

    //Classe usata dal SAC per mappare il tipo Tsm.Dlms.Type.DlmsDateTimeValue
    public class DlmsDateTimeValue
    {
        public const short NOT_SPECIFIED_DLMS_DEVIATION = -32768;
        public const sbyte NOT_SPECIFIED_GMT_DEVIATION = -127;
        public const short NOT_SPECIFIED_DLMS_DEVIATION_NOT_STANDARD = -1; //0xFFFF

        public ushort Year { get; set; }                //Year: [2000:2254] | DlmsDateTimeConstants.Year_NotSpecified
        public DlmsMonth Month { get; set; }            //Month: [1:12] | DlmsDateTimeConstants.Month.DaylightSavingsEnd | DaylightSavingsBegin | NotSpecified
        public byte DayOfMonth { get; set; }            //Day of month: [1:31] | DlmsDateTimeConstants.DayOfMonth_SecondLast | DayOfMonth_Last | DayOfMonth_NotSpecified
        public DlmsDayOfWeek DayOfWeek { get; set; }    //Day of week: [1:7] | DlmsDateTimeConstants.NotSpecified
        public byte Hour { get; set; }                  //Hour: [0:23] | DlmsDateTimeConstants.Hour_NotSpecified
        public byte Minute { get; set; }                //Minute: [0:59] | DlmsDateTimeConstants.Minute_NotSpecified
        public byte Second { get; set; }                //Second: [0:59] | DlmsDateTimeConstants.Second_NotSpecified
        public byte Hundred { get; set; }               //Hundreths of second: [0:99] | DlmsDateTimeConstants.Hundred_NotSpecified
        public short Deviation { get; set; }            //UTC deviation in minutes: [-720:+720] | DlmsDateTimeConstants.Deviation_NotSpecified
        public DlmsDateTimeStatus Status { get; set; }  //Status word: Invalid | Doubtful | DifferentClockBase | InvalidClockStatus | DaylightSavingActive | NotSpecified


        //Costruttore
        public DlmsDateTimeValue(object wrapperDTObj)
        {
            Tsm.Dlms.Type.DlmsDateTimeValue wrapperDT = (Tsm.Dlms.Type.DlmsDateTimeValue)wrapperDTObj;
            Year = wrapperDT.Year;
            Month = (DlmsMonth)wrapperDT.Month;
            DayOfMonth = wrapperDT.DayOfMonth;
            DayOfWeek = (DlmsDayOfWeek)wrapperDT.DayOfWeek;
            Hour = wrapperDT.Hour;
            Minute = wrapperDT.Minute;
            Second = wrapperDT.Second;
            Hundred = wrapperDT.Hundred;
            Deviation = wrapperDT.Deviation;
            Status = (DlmsDateTimeStatus)wrapperDT.Status;
        }

        public override string ToString()
        {
            return $"{DayOfMonth}/{Month}/{Year} - {Hour}:{Minute}:{Second}:{Hundred} | DoW: {DayOfWeek} | Deviation: {Deviation} | Status: {Status}";
        }

        public DateTime GetDateTime()
        {
            try
            {
                return new DateTime(Year, (int)Month, DayOfMonth, Hour, Minute, Second);
            }
            catch (Exception)
            {
                LoggerManager.Warn($"Exception getting DateTime from a DlmsDateTimeValue: {DayOfMonth}/{Month}/{Year}-{Hour}:{Minute}:{Second}. Setted to DateTime.MinValue");
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Conversione in stringa DLMS dell'orario passato dai parametri. In caso di singoli parametri invalidi vengono inseriti i corrispondenti indicatori
        /// </summary>
        /// <param name="year">Valido se maggiore di 0</param>
        /// <param name="month">Valido se compreso tra 1 e 12</param>
        /// <param name="day">Valido se maggiore di 0</param>
        /// <param name="day_of_week">Valido se compreso tra 1 e 12</param>
        /// <param name="hour">Valido se minore di 24</param>
        /// <param name="minute">Valido se minore di 60</param>
        /// <param name="second">Valido se minore di 60</param>
        /// <param name="sGmtDeviation">Sempre valido (cmq il valore -32768 implica invalidità)</param>
        /// <returns></returns>
        public string ToCosemString()
        {
            StringBuilder sb = new StringBuilder(24);
            //DATE  -------------------------------------------------------------
            sb.Append(DateToCosemString());
            //TIME  -------------------------------------------------------------
            if (Hour < 24)
                sb.Append(Hour.ToString("X2", CultureInfo.InvariantCulture));    // hour
            else
                sb.Append("FF");
            if (Minute < 60)
                sb.Append(Minute.ToString("X2", CultureInfo.InvariantCulture));  // minute
            else
                sb.Append("FF");
            if (Second < 60)
                sb.Append(Second.ToString("X2", CultureInfo.InvariantCulture));  // second
            else
                sb.Append("FF");
            sb.Append("FF");                                                     //hundreds
            //GMT   -------------------------------------------------------------
            //short sGmtDeviation = (short)((Deviation == NOT_SPECIFIED_GMT_DEVIATION) ? NOT_SPECIFIED_DLMS_DEVIATION : (Deviation + (bDST ? 1 : 0)) * 60); //Introdotto il DST per conformità al DLMS
            sb.Append(Deviation.ToString("X4", CultureInfo.InvariantCulture));// deviation
                                                                              ////DST   -------------------------------------------------------------
                                                                              //if (bDST)
                                                                              //    sb.Append("80");                                                 // clock status with DST ON
                                                                              //else
                                                                              //    sb.Append("00");                                                 // clock status with DST OFF

            sb.Append(((int)Status).ToString("X2", CultureInfo.InvariantCulture)); // clock status
            return sb.ToString();
        }

        private string DateToCosemString()
        {
            StringBuilder sb = new StringBuilder(10);
            //DATE  -------------------------------------------------------------
            if (Year > 0)
                sb.Append(Year.ToString("X4", CultureInfo.InvariantCulture));
            else
                sb.Append("FFFF");
            if (Month > 0 && (int)Month < 13)
                sb.Append(((int)Month).ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (DayOfMonth > 0)
                sb.Append(DayOfMonth.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (DayOfWeek > 0 && (int)DayOfWeek < 8)
                sb.Append(((int)DayOfWeek).ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            return sb.ToString();
        }
    }

    //Classe usata dal SAC per mappare il tipo Tsm.Dlms.Type.DlmsDateValue
    public class DlmsDateValue
    {
        public ushort Year { get; set; }                //Year: [2000:2254] | DlmsDateTimeConstants.YearNotSpecified
        public DlmsMonth Month { get; set; }            //Month: [1:12] | DlmsDateTimeConstants.Month.DaylightSavingsEnd | DaylightSavingsBegin | NotSpecified
        public byte DayOfMonth { get; set; }            //Day of month: [1:31] | DlmsDateTimeConstants.DayOfMonth_SecondLast | DayOfMonth_Last | DayOfMonth_NotSpecified
        public DlmsDayOfWeek DayOfWeek { get; set; }    //Day of week: [1:7] | DlmsDateTimeConstants.NotSpecified

        //Costruttore
        public DlmsDateValue(object wrapperDObj)
        {
            Tsm.Dlms.Type.DlmsDateValue wrapperD = (Tsm.Dlms.Type.DlmsDateValue)wrapperDObj;
            Year = wrapperD.Year;
            Month = (DlmsMonth)wrapperD.Month;
            DayOfMonth = wrapperD.DayOfMonth;
            DayOfWeek = (DlmsDayOfWeek)wrapperD.DayOfWeek;
        }

        public override string ToString()
        {
            return $"{DayOfMonth}/{Month}/{Year} | DoW: {DayOfWeek}";
        }

        public string ToCosemString()
        {
            StringBuilder sb = new StringBuilder(10);
            //DATE  -------------------------------------------------------------
            if (Year > 0)
                sb.Append(Year.ToString("X4", CultureInfo.InvariantCulture));
            else
                sb.Append("FFFF");
            if (Month > 0 && (int)Month < 13)
                sb.Append(((int)Month).ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (DayOfMonth > 0)
                sb.Append(DayOfMonth.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (DayOfWeek > 0 && (int)DayOfWeek < 8)
                sb.Append(((int)DayOfWeek).ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            return sb.ToString();
        }
    }

    //Classe usata dal SAC per mappare il tipo Tsm.Dlms.Type.DlmsTimeValue
    public class DlmsTimeValue
    {
        public byte Hour { get; set; }      //Hour: [0:23] | DlmsDateTimeConstants.Hour_NotSpecified
        public byte Minute { get; set; }    //Minute: [0:59] | DlmsDateTimeConstants.Minute_NotSpecified
        public byte Second { get; set; }    //Second: [0:59] | DlmsDateTimeConstants.Second_NotSpecified
        public byte Hundred { get; set; }   //Hundreths of second: [0:99] | DlmsDateTimeConstants.Hundred_NotSpecified

        //Costruttore
        public DlmsTimeValue(object wrapperTObj)
        {
            Tsm.Dlms.Type.DlmsTimeValue wrapperT = (Tsm.Dlms.Type.DlmsTimeValue)wrapperTObj;
            Hour = wrapperT.Hour;
            Minute = wrapperT.Minute;
            Second = wrapperT.Second;
            Hundred = wrapperT.Hundred;
        }

        public override string ToString()
        {
            return $"{Hour}:{Minute}:{Second}:{Hundred}";
        }

        public string ToCosemString()
        {
            StringBuilder sb = new StringBuilder(10);
            //DATE  -------------------------------------------------------------
            if (Hour >= 0 && Hour < 23)
                sb.Append(Hour.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (Minute >= 0 && Minute < 59)
                sb.Append(Minute.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (Second >= 0 && Second < 59)
                sb.Append(Second.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            sb.Append(Hundred.ToString("X2", CultureInfo.InvariantCulture));
            return sb.ToString();
        }
    }

    #endregion ---- Classi di mappatura di valori di tipo DateTime ----

    public static class DlmsDateTimeHelper
    {
        public const short NOT_SPECIFIED_DLMS_DEVIATION = -32768;
        public const sbyte NOT_SPECIFIED_GMT_DEVIATION = -127;
        public const short NOT_SPECIFIED_DLMS_DEVIATION_NOT_STANDARD = -1; //0xFFFF

        public static DlmsDateTime DateTimeToDlmsDateTime(DateTime dateTime)
        {
            string dateTimeString = DateTimeToCompleteCosemString(dateTime);
            byte[] dateTimeBa = StringByteHelper.StringToByteArray(dateTimeString);
            DlmsDateTime dlmsDateTime = new DlmsDateTime(dateTimeBa);
            return dlmsDateTime;
        }

        public static DlmsOctetString DateTimeToDlmsOctetString(DateTime dateTime)
        {
            string dateTimeString = DateTimeToCompleteCosemString(dateTime);
            byte[] dateTimeBa = StringByteHelper.StringToByteArray(dateTimeString);
            DlmsOctetString dlmsOctetString = new DlmsOctetString(dateTimeBa);
            return dlmsOctetString;
        }

        public static string DateTimeToCompleteCosemString(DateTime dateTime)
        {
            string result = DateTimeToCosemString((short)dateTime.Year, (byte)dateTime.Month, (byte)dateTime.Day, 0,
                   (byte)dateTime.Hour, (byte)dateTime.Minute, (byte)dateTime.Second, NOT_SPECIFIED_GMT_DEVIATION,
                   dateTime.IsDaylightSavingTime());
            //int dayofweek = (int)dateTime.DayOfWeek;
            //if (dayofweek == 0)
            //    dayofweek = 7;
            //result = result.Substring(0, 8) + "0" + dayofweek.ToString() + result.Substring(10, 6) + "00" + result.Substring(18);
            return result;
        }

        public static string DateTimeToCosemString(short year, byte month, byte day, byte day_of_week, byte hour, byte minute, byte second, sbyte sbGmt, bool bDST)
        {
            StringBuilder sb = new StringBuilder(24);
            //DATE  -------------------------------------------------------------
            sb.Append(DateToCosemString(year, month, day, day_of_week));
            //TIME  -------------------------------------------------------------
            if (hour < 24)
                sb.Append(hour.ToString("X2", CultureInfo.InvariantCulture));    // hour
            else
                sb.Append("FF");
            if (minute < 60)
                sb.Append(minute.ToString("X2", CultureInfo.InvariantCulture));  // minute
            else
                sb.Append("FF");
            if (second < 60)
                sb.Append(second.ToString("X2", CultureInfo.InvariantCulture));  // second
            else
                sb.Append("FF");
            sb.Append("FF");                                                     //hundreds
            //GMT   -------------------------------------------------------------
            short sGmtDeviation = (short)((sbGmt == NOT_SPECIFIED_GMT_DEVIATION) ? NOT_SPECIFIED_DLMS_DEVIATION : (sbGmt + (bDST ? 1 : 0)) * 60); //Introdotto il DST per conformità al DLMS
            sb.Append(sGmtDeviation.ToString("X4", CultureInfo.InvariantCulture));// deviation
            //DST   -------------------------------------------------------------
            if (bDST)
                sb.Append("80");                                                 // clock status with DST ON
            else
                sb.Append("00");                                                 // clock status with DST OFF
            return sb.ToString();
        }

        public static string DateToCosemString(DateTime timestamp)
        {
            return DateToCosemString(timestamp.Year, timestamp.Month, timestamp.Day, 0xFF);
        }

        //Potrebbe essere utili mantenere una struttura completa per gestire date particolari tipo 'ultima domenica di febbraio', etc
        public static string DateToCosemString(int year, int month, int day, byte day_of_week)
        {
            StringBuilder sb = new StringBuilder(10);
            //DATE  -------------------------------------------------------------
            if (year > 0)                                                        // year
                sb.Append(year.ToString("X4", CultureInfo.InvariantCulture));
            else
                sb.Append("FFFF");
            if (month > 0 && month < 13)                                         // month
                sb.Append(month.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (day > 0)                                                         // day
                sb.Append(day.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            if (day_of_week > 0 && day_of_week < 8)                              // day_of_week
                sb.Append(day_of_week.ToString("X2", CultureInfo.InvariantCulture));
            else
                sb.Append("FF");
            return sb.ToString();
        }
    }

    #region Enumerativi

    /// <summary>
    /// Rimappa un enumerativo della classe Tsm.Dlms.Type.DlmsDateTimeConstants
    /// </summary>
    public enum DlmsMonth
    {
        January = 1,
        February = 2,
        March = 3,
        April = 4,
        May = 5,
        June = 6,
        July = 7,
        August = 8,
        September = 9,
        October = 10,
        November = 11,
        December = 12,
        DaylightSavingsEnd = 253,   //Last day of summer-time
        DaylightSavingsBegin = 254, //First day of summer-time
        NotSpecified = 255
    }

    /// <summary>
    /// Rimappa un enumerativo della classe Tsm.Dlms.Type.DlmsDateTimeConstants
    /// </summary>
    public enum DlmsDayOfWeek
    {
        Monday = 1,
        Tuesday = 2,
        Wednesday = 3,
        Thursday = 4,
        Friday = 5,
        Saturday = 6,
        Sunday = 7,
        NotSpecified = 255
    }

    /// <summary>
    /// Rimappa un enumerativo della classe Tsm.Dlms.Type.DlmsDateTimeConstants
    /// </summary>
    public enum DlmsDateTimeStatus
    {

        Invalid = 1,                //Invalid clock value
        Doubtful = 2,               //Doubtful clock value
        DifferentClockBase = 4,     //Different clock base       
        InvalidClockStatus = 8,     //Invalid clock status     
        DaylightSavingActive = 128, //Daylight savings active
        NotSpecified = 255          //Not specified
    }

    /// <summary>
    /// Rimappa in SACObjects.Communications.Protocols un analolgo enumerativo
    /// definito in Tsm.Dlms
    /// </summary>
    public enum DlmsNuanceTsmMap : ushort
    {
        //
        // Summary:
        //     Fully DLMS-compliant (or, at least, no special handing)
        None = 0,
        //
        // Summary:
        //     Pad the Initiate-Request PDU to 31 bytes before crypting and embedding it in
        //     an AARE APDU
        //     Some units expect this padding of the Initiate-Request.
        //     (Note MeterItalia EF4/EG4 needs this Nuance).
        PadInitiateRequestTo31Bytes = 1,
        //
        // Summary:
        //     Avoid sending a Release-Request at connection closure
        //     DLMS instances implementing the Tsm.IConnected interface (Tsm.Dlms.DlmsChannel
        //     and Tsm.Hdlc.HdlcChannel) are the result of an Application-Association-Request
        //     and -Response exchange. In such cases, the DLMS standard mandates the client
        //     to send a Release-Request to the server at context release.
        //     Unfortunately, some meters (MeteRSit DomusNext 2.0) behave erratically at RLRQ
        //     reception.
        DoNotSendRelease = 2,
        //
        // Summary:
        //     Omit check of fCtoS sent by the server during authentication
        OmitHlsServerAuth = 4,
        //
        // Summary:
        //     Omit check of messageId sent by the server
        OmitServerMessageIdCheck = 8,
        //
        // Summary:
        //     Preserve also the addiotional user information during association even the fields
        //     inside the dlms frame don't include them.
        //     Unfortunately, some GME meters (Landis for example) do not calculate well some
        //     length fields in the AARE, and this flag is useful in these cases.
        PreserveAllUserInformation = 16,
        //
        // Summary:
        //     Omit check of last block bit during DataBlock response.
        OmitLastBlockBitCheck = 32,
        //
        // Summary:
        //     Accept Action-Responses that do not contain the flag indicating the presence
        //     or absence of optional data.
        //
        //     Some meters (like Metersit) do not indicate that flag.
        AcceptActionResponseIncompleted = 128,
    }

    public enum DateTimeEncoding
    {
        DLMSDateTime,
        UNIX
    }


    /// <summary>
    /// Rimappa in SACObjects.Communications.Protocols un analolgo enumerativo
    /// definito in Tsm.Dlms
    ///
    /// Summary:
    /// DLMS conformance bits.
    /// These flags are part of the DLMS service
    /// See DLMS UA 1000-2 Ed. 8.0, cap. 9.4.6.1 "Negotiation of services and options
    /// - the conformance block"
    /// </summary>
    [Flags]
    public enum DlmsConformanceTsmMap : uint
    {
        //
        // Summary:
        //     DLMS "action" requested/negotiated (table 77 block bit 23)
        Exec = 1,
        //
        // Summary:
        //     DLMS "selective-access" requested/negotiated (table 77 block bit 21)
        Select = 4,
        //
        // Summary:
        //     DLMS "set" requested/negotiated (table 77 block bit 20)
        Set = 8,
        //
        // Summary:
        //     DLMS "get" requested/negotiated (table 77 block bit 19)
        Get = 16,
        //
        // Summary:
        //     DLMS "ParameterizedAccess" requested/negotiated (table 77 block bit 18)
        ParameterizedAccess = 32,
        //
        // Summary:
        //     DLMS "access" requested/negotiated (table 77 block bit 17)
        Access = 64,
        //
        // Summary:
        //     DLMS "data-notification" requested/negotiated (table 77 block bit 16)
        Push = 128,
        //
        // Summary:
        //     DLMS "multiple-references" requested/negotiated (table 77 block bit 14)
        MultipleReferences = 512,
        //
        // Summary:
        //     DLMS "block-transfer-with-action" requested/negotiated (table 77 block bit 13)
        BlockTransferOnExec = 1024,
        //
        // Summary:
        //     DLMS "block-transfer-with-set-or-write" requested/negotiated (table 77 block
        //     bit 12)
        BlockTransferOnSet = 2048,
        //
        // Summary:
        //     DLMS "block-transfer-with-get-or-read" requested/negotiated (table 77 block bit
        //     11)
        BlockTransferOnGet = 4096,
        //
        // Summary:
        //     DLMS "attribute0-supported-with-get" requested/negotiated (table 77 block bit
        //     10)
        GetAll = 8192,
        //
        // Summary:
        //     DLMS "priority-mgmt-supported" requested/negotiated (table 77 block bit 9)
        PriorityManagement = 16384,
        //
        // Summary:
        //     DLMS "attribute0-supported-with-set" requested/negotiated (table 77 block bit
        //     8)
        SetAll = 32768,
        //
        // Summary:
        //     DLMS "write" requested/negotiated (table 77 block bit 4)
        Write = 524288,
        //
        // Summary:
        //     DLMS "read" requested/negotiated (table 77 block bit 3)
        Read = 1048576,
        //
        // Summary:
        //     DLMS "general-block-transfer" requested/negotiated (table 77 block bit 2)
        GeneralBlockTransfer = 2097152,
        //
        // Summary:
        //     DLMS "general-protection" requested/negotiated (table 77 block bit 1)
        GenericProtection = 4194304,
        //
        // Summary:
        //     Inclusive OR of the DLMS conformance bits which are mandated in the UNI/TS-11291
        //     standard
        //     Corresponding to:
        //     BlockTransferOnGet | Get | Set | GenericProtection
        UNITsminimumRequirements = 4198424,
        //
        // Summary:
        //     Inclusive OR of the DLMS conformance bits having a semantic meaning in the Tsm
        //     library (either in client or server mode).
        //     Corresponding to:
        //     Exec | Select | Set | SetAll | Get | GetAll |
        //     BlockTransferOnGet | Access | Push | GeneralBlockTransfer |
        //     MultipleReferences | PriorityManagement | GenericProtection
        TsmSupported = 7926525
    }

    /// <summary>
    /// Rimappa in SACObjects.Communications.Protocols un analolgo enumerativo
    /// definito in Tsm.Dlms
    /// 
    /// Summary:
    /// Possible Application Contexts
    /// This enum defines the application_id byte in the relevant mechanism OID {joint-iso-ccitt(2)
    /// country(16) country-name(756) identified-organisation(5) DLMS-UA(8) application-context(1)
    /// context_id(x)}.
    /// See DLMS UA 1000-2 Ed. 8.0 cap. 9.4.2.2.2 "The COSEM application context".
    /// </summary>
    public enum ApplicationContextTsmMap : byte
    {
        //
        // Summary:
        //     Logical name unciphered traffic requested/allowed
        Ln_No_Ciphering = 0,
        //
        // Summary:
        //     Short name unciphered traffic requested/allowed
        Sn_No_Ciphering = 1,
        //
        // Summary:
        //     Logical name ciphered traffic requested/mandated
        Ln_With_Ciphering = 2,
        //
        // Summary:
        //     Short name ciphered traffic requested/mandated
        Sn_With_Ciphering = 3
    }

    /// <summary>
    /// Rimappa in SACObjects.Communications.Protocols un analolgo enumerativo
    /// definito in Tsm.Dlms
    ///
    /// Summary:
    /// Possible authentication methods allowed by the Tsm Library
    /// This enum defines the mechanism_id byte in the relevant mechanism OID {joint-iso-ccitt(2)
    /// country(16) country-name(756) identified-organization(5) DLMS-UA(8) authentication_mechanism_name(2)
    /// mechanism_id(x)}.
    /// See DLMS UA 1000-2 Ed. 8.0 cap. 9.4.2.2.3 "The COSEM authentication mechanism name".
    /// </summary>
    public enum AuthenticationMechanismTsmMap : byte
    {
        //
        // Summary:
        //     No authentication at all
        LowestLevelSecurity = 0,
        //
        // Summary:
        //     Cleartext password authentication
        LowLevelSecurity = 1,
        //
        // Summary:
        //     Two-way, cleartext authentication
        CustomHighLevelSecurity = 2,
        //
        // Summary:
        //     Two-way authentication via MD5 hashing
        MD5SignedHighLevelSecurity = 3,
        //
        // Summary:
        //     Two-way authentication via SHA-1 hashing
        SHA1SignedHighLevelSecurity = 4,
        //
        // Summary:
        //     Two-way authentication via GMAC signing
        GMACSignedHighLevelSecurity = 5,
        //
        // Summary:
        //     Two-way authentication via SHA-256 hashing
        SHA256SignedHighLevelSecurity = 6,
        //
        // Summary:
        //     Two-way authentication via ECDSA signing
        ECDSASignedHighLevelSecurity = 7
    }

    #endregion enumerativi

    #endregion classi per la mappatura tra Wrapper e SAC


    /// <summary>
    /// Classe di appoggio serializzazione/deserializzazione tra DlmsValueAndType e XML (senza wrapper)
    /// </summary>
    public static class DlmsValueAndTypeXmlSerializer
    {

        #region Trasformazione da XML a DlmsValueAndType

        /// <summary>
        /// Data una stringa XML ricostruisce la struttura che decodifica il Wrapper.
        /// </summary>
        public static DlmsValueAndType XmlStringToDlmsValueAndType(string data)
        {
            DlmsValueAndType[] _tmp = XmlStringToDlmsValueAndType(ref data);
            return _tmp[0];
        }

        public static DlmsValueAndType[] XmlStringToDlmsValueAndType(ref string data)
        {
            try
            {
                data = ExtractData(data);

                Queue<DlmsValueAndType> RetVal = new Queue<DlmsValueAndType>();
                bool Stop = false;
                while (!Stop)
                {
                    string ActualTag = ExtractTextBetweenTags(ref data);
                    if (IsEndTag(ActualTag))
                    {
                        break;
                    }

                    DlmsDataType DlmsType = ExtractType(ActualTag);
                    object Val = ExtractValue(ActualTag, DlmsType);

                    if (DlmsType == DlmsDataType.Array || DlmsType == DlmsDataType.Structure || DlmsType == DlmsDataType.CompactArray)
                    {
                        DlmsValueAndType ToAdd = new DlmsValueAndType(DlmsType, XmlStringToDlmsValueAndType(ref data));
                        RetVal.Enqueue(ToAdd);
                    }
                    else
                        RetVal.Enqueue(new DlmsValueAndType(DlmsType, Val));
                }
                return RetVal.ToArray();
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Eccezione trasformando XML in DlmsValueAndType" + e.Message);
                return null;
            }

        }

        /// <summary>
        /// Se sono presenti anche i tag GetResponse ecc..., estrae soltanto la sottostringa all'interno dei tag Data-/Data
        /// </summary>
        private static string ExtractData(string data)
        {
            data = data.Replace("\"", "'");

            if (!data.Contains("<Data>"))
                return data;

            int StartIndex = data.IndexOf("<Data>") + 6;
            int EndIndex = data.IndexOf("</Data>");
            data = data.Substring(StartIndex, EndIndex - StartIndex);
            return data;
        }

        /// <summary>
        /// Ritorna true se è un tag di chiusura di una Structure, Array o CompactArray oppure se la stringa è terminata
        /// </summary>
        private static bool IsEndTag(string actualTag)
        {
            if (actualTag != string.Empty)
                return (actualTag[0] == '/');
            return true;
        }

        /// <summary>
        /// Estrae il valore del tag. Esegue cast per renderli estraibili dai metodi di elaborazione dei dati.
        /// </summary>
        /// <returns>Ritorna un oggetto ma castato al tipo con cui poi verrà estratto</returns>
        private static object ExtractValue(string actualTag, DlmsDataType dlmsType)
        {
            int StartIndex = actualTag.IndexOf("'");
            int EndIndex = actualTag.IndexOf("'", StartIndex + 1);
            if (StartIndex == -1)
                return null;

            string Value = actualTag.Substring(StartIndex + 1, EndIndex - StartIndex - 1);

            //Necessario castare ognuno al suo tipo per far sì che nell'estrazione non sia abbiano problemi
            switch (dlmsType)
            {
                //Non necessari o non implementati (ritornano null)
                case DlmsDataType.NullData:
                case DlmsDataType.Array:
                case DlmsDataType.CompactArray:
                case DlmsDataType.Structure:
                case DlmsDataType.FloatingPoint:
                case DlmsDataType.Bcd:
                case DlmsDataType.DontCare:
                    break;
                case DlmsDataType.Bool:
                    return (Value == "00");
                case DlmsDataType.BitString:
                    return BitArrayHelper.StringToBitArray(Value);
                case DlmsDataType.DoubleLong:
                    return int.Parse(Value, NumberStyles.HexNumber);
                case DlmsDataType.DoubleLongUnsigned:
                    return uint.Parse(Value, NumberStyles.HexNumber);
                case DlmsDataType.OctetString:
                    return StringByteHelper.StringToByteArray(Value);
                case DlmsDataType.VisibleString:
                    return Value; //Sembra non necessitare di nessun cast
                case DlmsDataType.Integer:
                    return sbyte.Parse(Value, NumberStyles.HexNumber);
                case DlmsDataType.Long:
                    return short.Parse(Value, NumberStyles.HexNumber);
                case DlmsDataType.Unsigned:
                    return byte.Parse(Value, NumberStyles.HexNumber);
                case DlmsDataType.LongUnsigned:
                    return ushort.Parse(Value, NumberStyles.HexNumber);
                case DlmsDataType.Long64:
                    return long.Parse(Value, NumberStyles.HexNumber);
                case DlmsDataType.Long64Unsigned:
                    return ulong.Parse(Value, NumberStyles.HexNumber);
                case DlmsDataType.Enum:
                    return byte.Parse(Value, NumberStyles.HexNumber);
                case DlmsDataType.Float32:
                    return DlmsDataManagerTnv.CosemHexStringToFloat(Value);    //TODO: Non è bello usare un DataManager qui nel Decoder. Decidere come sostituire questa riga. Potrebbe bastare copiare il metodo in questa classe
                case DlmsDataType.Float64:
                    return double.Parse(Value, NumberStyles.HexNumber);
                case DlmsDataType.DateTime:
                    byte[] Arr = StringByteHelper.StringToByteArray(Value);
                    byte[] DevArr = new byte[] { Arr[9], Arr[10] };
                    Tsm.Dlms.Type.DlmsDateTimeValue RetValDateTime = new Tsm.Dlms.Type.DlmsDateTimeValue
                    {
                        Year = BitConverter.ToUInt16(Arr.Take(2).Reverse().ToArray(), 0),
                        Month = (DlmsDateTimeConstants.Month)(Arr[2]),
                        DayOfMonth = Arr[3],
                        DayOfWeek = (DlmsDateTimeConstants.DayOfWeek)(Arr[4]),
                        Hour = Arr[5],
                        Minute = Arr[6],
                        Second = Arr[7],
                        Hundred = Arr[8],
                        Deviation = (short)BitConverter.ToUInt16(DevArr.Reverse().ToArray(), 0),
                        Status = (DlmsDateTimeConstants.Status)Arr[11]
                    };
                    return RetValDateTime;
                case DlmsDataType.Date:
                    Arr = StringByteHelper.StringToByteArray(Value);
                    Tsm.Dlms.Type.DlmsDateValue RetValDate = new Tsm.Dlms.Type.DlmsDateValue
                    {
                        Year = BitConverter.ToUInt16(Arr.Take(2).Reverse().ToArray(), 0),
                        Month = (DlmsDateTimeConstants.Month)Arr[2],
                        DayOfMonth = Arr[3],
                        DayOfWeek = (DlmsDateTimeConstants.DayOfWeek)Arr[4]
                    };
                    return RetValDate;
                case DlmsDataType.Time:
                    Arr = StringByteHelper.StringToByteArray(Value);
                    Tsm.Dlms.Type.DlmsTimeValue RetValTime = new Tsm.Dlms.Type.DlmsTimeValue
                    {
                        Hour = Arr[0],
                        Minute = Arr[1],
                        Second = Arr[2],
                        Hundred = Arr[3]
                    };
                    return RetValTime;
                default:
                    break;
            }
            return null;
        }

        /// <summary>
        /// Estrae il tipo del tag
        /// </summary>
        private static DlmsDataType ExtractType(string actualTag)
        {
            int EndIndex = actualTag.IndexOf(" ");
            string StrType = actualTag.Substring(0, EndIndex);

            DlmsDataType EnumType = (DlmsDataType)Enum.Parse(typeof(DlmsDataType), StrType);
            return EnumType;
        }

        /// <summary>
        /// Estrae TUTTO il contenuto alll'interno di un tag, tra il primo '<' e il secondo '>'. Taglia dalla stringa il tag estratto.
        /// </summary>
        /// <returns>Una stringa del tipo OctetString Value='0101150800FF'</returns>
        private static string ExtractTextBetweenTags(ref string input)
        {
            int StartIndex = input.IndexOf('<');
            int EndIndex = input.IndexOf('>', StartIndex + 1);

            if (StartIndex != -1 && EndIndex != -1)
            {
                // Extract the text between the first '<' and the second '>'
                string result = input.Substring(StartIndex + 1, EndIndex - StartIndex - 1);

                // Trim the result
                input = input.Remove(0, result.Length + 2);

                return result;
            }

            return string.Empty; // Return an empty string if the tags are not found
        }


        #endregion Trasformazione da XML a DlmsValueAndType


        #region Trasformazione da DlmsValueAndType a XML
        public static string CreateXmlCatFromDlmsValueAndType(DlmsValueAndType dlmsValueAndType)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("<ReadResponse><Data>");
            sb.Append(DlmsValueAndTypeToXmlString(dlmsValueAndType));
            sb.Append("</Data></ReadResponse>");
            return sb.ToString();
        }


        public static string DlmsValueAndTypeToXmlString(DlmsValueAndType dlmsValueAndType)
        {
            bool aggregated = false;
            string Tag = string.Empty;
            if (dlmsValueAndType.dlmsDataType == DlmsDataType.Array)
            {
                Tag = "Array";
                aggregated = true;
            }

            if (dlmsValueAndType.dlmsDataType == DlmsDataType.Structure)
            {
                Tag = "Structure";
                aggregated = true;
            }

            if (dlmsValueAndType.dlmsDataType == DlmsDataType.CompactArray)
            {
                Tag = "CompactArray";
                aggregated = true;
            }

            if (aggregated)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append($"<{Tag} Qty='{((DlmsValueAndType[])dlmsValueAndType.value).Length:X4}'>");
                foreach (DlmsValueAndType node in (DlmsValueAndType[])dlmsValueAndType.value)
                    sb.Append(DlmsValueAndTypeToXmlString(node));
                sb.Append($"</{Tag}>");
                return sb.ToString();
            }

            return GetXmlString(dlmsValueAndType);
        }

        public static DlmsDataType[] AggregatedTypes = new DlmsDataType[] { DlmsDataType.Array, DlmsDataType.Structure, DlmsDataType.CompactArray };

        public static string DlmsValueAndTypeToXmlString(DlmsValueAndType[] dlmsValueAndTypeArray)
        {
            StringBuilder sb = new StringBuilder();
            foreach (DlmsValueAndType dlmsValueAndType in dlmsValueAndTypeArray)
            {
                sb.Append(DlmsValueAndTypeToXmlString(dlmsValueAndType));
            }
            return sb.ToString();
        }

        private static string GetXmlString(DlmsValueAndType dlmsValueAndType)
        {
            Object Value = dlmsValueAndType.value;
            DlmsDateTimeValue DateTimeValue;
            DlmsDateValue DateValue;
            DlmsTimeValue TimeValue;

            string Tag = dlmsValueAndType.dlmsDataType.ToString();
            string StrValue;
            switch (dlmsValueAndType.dlmsDataType)
            {
                //Non necessari o non implementati
                case DlmsDataType.NullData:
                case DlmsDataType.Array:
                case DlmsDataType.CompactArray:
                case DlmsDataType.Structure:
                case DlmsDataType.FloatingPoint:
                case DlmsDataType.Bcd:
                case DlmsDataType.DontCare:
                    break;

                case DlmsDataType.Bool:
                    StrValue = (bool)(Value) ? "True" : "False";
                    return $"<{Tag} Value = '{StrValue}'/>";

                case DlmsDataType.BitString:
                    StrValue = $"{BitArrayHelper.BitArrayToString((BitArray)Value)}";
                    return $"<{Tag} Value = '{StrValue}'/>";

                case DlmsDataType.DoubleLong:
                    return $"<{Tag} Value = '{((int)Value):X4}'/>";

                case DlmsDataType.DoubleLongUnsigned:
                    return $"<{Tag} Value = '{((uint)Value):X4}'/>";

                //Verificato
                case DlmsDataType.OctetString:
                    return $"<{Tag} Value = '{StringByteHelper.ByteArrayToString((byte[])Value)}'/>";

                case DlmsDataType.VisibleString:
                    return $"<{Tag} Value = '{(string)(Value)}'/>";

                case DlmsDataType.Integer:
                    //return $"{(sbyte)Value}";
                    return $"<{Tag} Value = '{((sbyte)Value):X2}'/>";

                //Verificato
                case DlmsDataType.Long:
                    return $"<{Tag} Value = '{((short)Value):X4}'/>";

                //Verificato
                case DlmsDataType.Unsigned:
                    return $"<{Tag} Value = '{((byte)Value):X2}'/>";

                //Verificato
                case DlmsDataType.LongUnsigned:
                    return $"<{Tag} Value = '{((ushort)Value):X4}'/>";

                case DlmsDataType.Long64:
                    return $"<{Tag} Value = '{((long)Value):X4}'/>";

                case DlmsDataType.Long64Unsigned:
                    return $"<{Tag} Value = '{((ulong)Value):X4}'/>";

                case DlmsDataType.Enum:  //Gli enum sono ulong
                    return $"<Enum Value = '{((ulong)Value):X4}'/>";

                case DlmsDataType.Float32:
                    StrValue = FloatToCosemHexString((float)Value);
                    return $"<{Tag} Value = '{StrValue}'/>";

                case DlmsDataType.Float64:
                    StrValue = DoubleToCosemHexString((double)Value);
                    return $"<{Tag} Value = '{StrValue}'/>";

                case DlmsDataType.DateTime:
                    {
                        DateTimeValue = new DlmsDateTimeValue(Value);
                        StrValue = DateTimeValue.ToCosemString();
                        return $"<{Tag} Value = '{StrValue}'/>";
                    }

                case DlmsDataType.Date:
                    {
                        DateValue = new DlmsDateValue(Value);
                        StrValue = DateValue.ToCosemString();
                        return $"<{Tag} Value = '{StrValue}'/>";
                    }

                case DlmsDataType.Time:
                    {
                        TimeValue = new DlmsTimeValue(Value);
                        StrValue = TimeValue.ToCosemString();
                        return $"<{Tag} Value = '{StrValue}'/>";
                    }

                default:
                    break;
            }
            return null;
        }

        public static string FloatToCosemHexString(float f)
        {
            byte[] bytes = BitConverter.GetBytes(f);
            Array.Reverse(bytes);
            string res = StringByteHelper.ByteArrayToString(bytes);
            return res;
        }

        public static string DoubleToCosemHexString(double d)
        {
            byte[] bytes = BitConverter.GetBytes(d);
            Array.Reverse(bytes);
            string res = StringByteHelper.ByteArrayToString(bytes);
            return res;
        }

        #endregion Trasformazione da DlmsValueAndType a XML

    }
}
