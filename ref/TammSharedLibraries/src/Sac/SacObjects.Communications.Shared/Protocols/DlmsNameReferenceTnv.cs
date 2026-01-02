using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Protocols
{
    public abstract class DlmsNameReferenceTnv
    {
        //Prima il set del decoder poteva essere fatto solo se l'attuale _DlmsDecoder era null.
        //questo impediva di sovrascrivere il decoder dopo averlo inizializzato.
        //Poi però si è presentata l'esigenza di cambiare il decoder durante la comunicazione,
        //per passare dalla associazione in chiaro a quella cifrata, quindi abbiamo tolto il
        //controllo per verificare che il _DlmsDecoder fosse null ed ammettiamo la sovrascrittura
        //di _DlmsDecoder.
        public TerranovaDlmsDecoder DlmsDecoder { get; set; }

        protected byte SentInvokeId = 0;
        protected TimeRangeSelectorType DateTimeEncoding;     //Indica il tipo di codifica da usare per gli istanti di inizio e fine del time selector. 
        protected IndexSelectorType IndexSelectorType;

        #region Metodi che agiscono sulla NameReference

        public bool ChangeTimeSelectorBuilder(TimeRangeSelectorType st)
        {
            DateTimeEncoding = st;
            return true;
        }


        public bool ChangeIndexSelectorBuilder(IndexSelectorType st)
        {
            IndexSelectorType = st;
            return true;
        }

        #endregion Metodi che agiscono sulla NameReference


        #region Metodi che agiscono sul SecurityMaterial del Decoder

        /// <summary>
        /// Aggiorna il Local Frame Counter del decoder col valore passatogli.
        /// </summary>
        public void UpdateLocalFrameCounter(uint localFrameCounter)
        {
            DlmsDecoder.UpdateLocalFrameCounter(localFrameCounter);
        }

        /// <summary>
        /// Incrementa il Local Frame Counter del decoder.
        /// </summary>
        public void IncrementLocalFrameCounter()
        {
            DlmsDecoder.IncrementLocalFrameCounter();
        }

        /// <summary>
        /// Restituisce il valore del Local Frame Counter del decoder.
        /// </summary>
        public uint GetLocalFrameCounter()
        {
            return DlmsDecoder.GetLocalFrameCounter();
        }

        /// <summary>
        /// Restituisce il valore del Remote Frame Counter del decoder.
        /// </summary>
        public uint GetRemoteFrameCounter()
        {
            return DlmsDecoder.GetRemoteFrameCounter();
        }

        /// <summary>
        /// Restituisce il valore dell'ultimo InvokeID usato per l'invio di una richiesta.
        /// </summary>
        public uint GetSentInvokeID()
        {
            return SentInvokeId;
        }

        /// <summary>
        /// Funzione da usare in alcuni test dove, dovendo riprocessare vecchi pacchetti, potrebbe essere necessario
        /// usare un particolare InvokeId
        /// </summary>
        /// <param name="NewSetInvokeId"></param>
        public void SetSentInvokeID(byte NewSetInvokeId)
        {
            SentInvokeId = NewSetInvokeId;
        }

        #endregion Metodi che agiscono sul SecurityMaterial del Decoder

        /// <summary>
        /// Controlla se è presente il flag di autenticazione nel decoder
        /// </summary>
        /// <returns>True se il flag è presente, false altrimenti</returns>
        public bool IsAuthenticatedCommunication()
        {
            return DlmsDecoder.IsAuthenticatedCommunication();
        }

        /// <summary>
        /// Controlla se il decoder è cifrato
        /// </summary>
        public bool IsCypheredDecoder()
        {
            return DlmsDecoder.IsCypheredDecoder();
        }

        #region Metodi in comune tra LN e SN

        /// <summary>
        /// Chiede al decoder i byte per una AssociationRequest. Non incrementa il SentInvokeId.
        /// </summary>
        /// <returns></returns>
        public byte[] GetBytesForAssociationRequest()
        {
            //L'InvokeID non si incrementa nella Associationrequest
            return DlmsDecoder.GetBytesForAssociationRequest();
        }

        /// <summary>
        /// Chiede al decoder i byte per una ReleaseRequest con Reason
        /// </summary>
        /// <returns></returns>
        public byte[] GetBytesForReleaseRequest(ReleaseRequestReason? rrr = null)
        {
            SentInvokeId++;
            return DlmsDecoder.GetBytesForReleaseRequest(rrr);
        }

        ///// <summary>
        ///// Chiede al decoder i byte per una ReleaseRequest.
        ///// </summary>
        ///// <returns></returns>
        //public byte[] GetBytesForReleaseRequest()
        //{
        //    SentInvokeId++;
        //    return DlmsDecoder.GetBytesForReleaseRequest();
        //}

        #endregion Metodi in comune tra LN e SN


        #region Metodi astratti

        public abstract byte[] GetBytesForGetRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId);

        public abstract byte[] GetBytesForGetRequestWithList(List<DlmsObjectDescriptor> dlmsObjectsAndAttr);

        public abstract byte[] GetBytesForNextBlockRequest(uint blockNumber);

        public abstract byte[] GetBytesForSetRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters);

        public abstract byte[] GetBytesForActionRequest(DlmsFullObject dlmsFo, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters);

        public abstract byte[] GetBytesForTimedSelectiveAccessRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId, DateTime selectionStart, DateTime selectionEnd);

        public abstract byte[] GetBytesForRangeSelectiveAccessRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId attrId, DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttrId, DlmsDataParameter start, DlmsDataParameter end);

        public abstract byte[] GetBytesForIndexedSelectiveAccessRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId attrId, DlmsDataParameter start, DlmsDataParameter end);

        #endregion Metodi astratti


        #region Metodi virtuali

        /// <summary>
        /// Ottiene i byte per una Action Request per completare l'associazione HLS
        /// </summary>
        public virtual byte[] GetBytesForCompleteHlsAssoc(TerranovaDlmsDecoder tmpDecoder, DlmsFullObject currentAssoc, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            throw new NotImplementedException("Base method was called");
        }

        #endregion Metodi virtuali
    }

    public class DlmsLogicalNameReferenceTnv : DlmsNameReferenceTnv
    {
        public DlmsLogicalNameReferenceTnv() { }
        public DlmsLogicalNameReferenceTnv(TimeRangeSelectorType dtEncoding)
        {
            DateTimeEncoding = dtEncoding;
        }

        #region Encoding - override dei metodi astratti

        /// <summary>
        /// Incrementa SentInvokeId e chiama GetBytesForGetRequest for LogicalName
        /// </summary>
        public override byte[] GetBytesForGetRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId)
        {
            SentInvokeId++;
            return DlmsDecoder.GetBytesForGetRequest(SentInvokeId, dlmsFo, attributeId);
        }

        /// <summary>
        /// Incrementa SentInvokeId e chiama GetBytesForGetRequestWithList for LogicalName
        /// </summary>
        public override byte[] GetBytesForGetRequestWithList(List<DlmsObjectDescriptor> dlmsObjectsAndAttr)
        {
            SentInvokeId++;
            return DlmsDecoder.GetBytesForGetRequestWithList(SentInvokeId, dlmsObjectsAndAttr);
        }

        /// <summary>
        /// Incrementa SentInvokeId e chiama GetBytesForNextBlockRequest for LogicalName
        /// </summary>
        public override byte[] GetBytesForNextBlockRequest(uint blockNumber)
        {
            SentInvokeId++;
            return DlmsDecoder.GetBytesForNextBlockRequest(SentInvokeId, blockNumber);
        }

        /// <summary>
        /// Incrementa SentInvokeId e chiama GetBytesForSetRequest for LogicalName
        /// </summary>
        public override byte[] GetBytesForSetRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            SentInvokeId++;
            return DlmsDecoder.GetBytesForSetRequest(SentInvokeId, dlmsFo, attributeId, setParameters);
        }

        /// <summary>
        /// Incrementa SentInvokeId e chiama GetBytesForActionRequest for LogicalName
        /// </summary>
        public override byte[] GetBytesForActionRequest(DlmsFullObject dlmsFo, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            SentInvokeId++;
            return DlmsDecoder.GetBytesForActionRequest(SentInvokeId, dlmsFo, methodId, methodParameters);
        }

        /// <summary>
        /// Incrementa SentInvokeId e chiama GetBytesForTimedSelectiveAccess for LogicalName
        /// </summary>
        public override byte[] GetBytesForTimedSelectiveAccessRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId, DateTime selectionStart, DateTime selectionEnd)
        {
            SentInvokeId++;
            return DlmsDecoder.GetBytesForTimedSelectiveAccess(SentInvokeId, dlmsFo, attributeId, selectionStart, selectionEnd, DateTimeEncoding);
        }

        /// <summary>
        /// Incrementa SentInvokeId e chiama GetBytesForRangeSelectiveAccessGetRequest for LogicalName
        /// </summary>
        public override byte[] GetBytesForRangeSelectiveAccessRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId attrId, DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttrId, DlmsDataParameter start, DlmsDataParameter end)
        {
            SentInvokeId++;
            return DlmsDecoder.GetBytesForRangeSelectiveAccessGetRequest(SentInvokeId, dlmsProfileFo, attrId, dlmsSelectorFo, selectorAttrId, start, end);
        }

        /// <summary>
        /// Incrementa SentInvokeId e chiama GetBytesForIndexedSelectiveAccessGetRequest for LogicalName
        /// </summary>
        public override byte[] GetBytesForIndexedSelectiveAccessRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId attrId, DlmsDataParameter start, DlmsDataParameter end)
        {
            SentInvokeId++;
            return DlmsDecoder.GetBytesForIndexedSelectiveAccessGetRequest(SentInvokeId, dlmsProfileFo, attrId, start, end, IndexSelectorType);
        }

        #endregion Encoding - override dei metodi astratti


        #region Override dei metodi virtuali

        /// <summary>
        /// Metodo chiamato per ottenere i byte per una ActionRequest, su uno specifico decoder, passatogli come parametro.
        /// </summary>
        public override byte[] GetBytesForCompleteHlsAssoc(TerranovaDlmsDecoder tmpDecoder, DlmsFullObject currentAssoc, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            SentInvokeId++;
            return tmpDecoder.GetBytesForActionRequest(SentInvokeId, currentAssoc, methodId, methodParameters);
        }

        #endregion Override dei metodi virtuali
    }


    public class DlmsShortNameReferenceTnv : DlmsNameReferenceTnv
    {
        private Dictionary<ulong, DlmsShortNameObj> Dictionar;

        /// <summary>
        /// Nel costruttore della ShortName Reference viene caricato il dizionario iniziale (standard) con cui fare le prime richieste.
        /// In seguito il dizionario viene svuotato e popolato con la CAT specifica del dispositivo.
        /// </summary>
        public DlmsShortNameReferenceTnv()
        {
            Dictionar = new Dictionary<ulong, DlmsShortNameObj>();
            DlmsShortNameObj ShortObj;
            //Association
            ShortObj = new DlmsShortNameObj
            {
                StartAddress = 0xFA00,
                Class = 12,
                ClasVersion = 0,
                ObisCode = DlmsObject.LogicalNameByteArray(DlmsObjectId.CurrentAssociation)
            };
            Dictionar.Add((ulong)DlmsObjectId.CurrentAssociation, ShortObj);

            //Script Table
            ShortObj = new DlmsShortNameObj
            {
                StartAddress = 0xFB00,
                Class = 9,
                ClasVersion = 0,
                ObisCode = DlmsObject.LogicalNameByteArray(DlmsObjectId.ScriptTable)
            };
            Dictionar.Add((ulong)DlmsObjectId.ScriptTable, ShortObj);

            //SAP assignment
            ShortObj = new DlmsShortNameObj
            {
                StartAddress = 0xFC00,
                Class = 17,
                ClasVersion = 0,
                ObisCode = DlmsObject.LogicalNameByteArray(DlmsObjectId.SAP_assignment)
            };
            Dictionar.Add((ulong)DlmsObjectId.SAP_assignment, ShortObj);

            //COSEM logical device name
            ShortObj = new DlmsShortNameObj
            {
                StartAddress = 0xFD00,
                Class = 1,
                ClasVersion = 0,
                ObisCode = DlmsObject.LogicalNameByteArray(DlmsObjectId.COSEMLogicalDeviceName)
            };
            Dictionar.Add((ulong)DlmsObjectId.COSEMLogicalDeviceName, ShortObj);
        }


        #region Caricamento ed estrazione dal dizionario

        /// <summary>
        /// Dato un DlmsValueAndType che rappresenta la risposta del meter, carica il dizionario di traduzione da LN a SN.
        /// </summary>
        public void LoadTranslateDictionary(DlmsValueAndType tableFromMeter)
        {
            DlmsValueAndType[] StructNodes = tableFromMeter.SelectNodes(DlmsDataType.Structure);
            if (StructNodes == null)
                return;
            Dictionar.Clear();

            DlmsShortNameObj ShortObj = new DlmsShortNameObj();

            foreach (DlmsValueAndType Struct in StructNodes)
            {
                try
                {
                    ShortObj = new DlmsShortNameObj
                    {
                        StartAddress = (ushort)(short)Struct.GetChildNode(0).value,
                        Class = (ushort)Struct.GetChildNode(1).value,
                        ClasVersion = (byte)Struct.GetChildNode(2).value,
                        ObisCode = (byte[])Struct.LastChild().value
                    };

                    ulong ObisNum = ByteArrToUlong(ShortObj.ObisCode);

                    if (ObisNum != 0x00007F000000)    //Inactive Objects
                        Dictionar.Add(ObisNum, ShortObj);
                }
                catch (Exception e)
                {
                    LoggerManager.Warn($"Exception creating entry for OBIS {StringByteHelper.ByteArrayToString(ShortObj.ObisCode)}: {e.Message}");
                }
            }
        }

        /// <summary>
        /// Con la coppia OBIS e Attributo (del LN) ottiene dal dizionario il relativo ShortName value. Se non lo trova lancia eccezione.
        /// </summary>
        private ushort ConvertToShortName(DlmsObjectId objId, byte attributeId)
        {
            if (Dictionar.TryGetValue((ulong)objId, out DlmsShortNameObj ShortObj))
                return (ushort)(ShortObj.StartAddress + (8 * ((int)attributeId - 1)));
            else
                throw new KeyNotFoundException($"Exception translating {objId}/{attributeId} to his ShortNameReference value. OBIS not found in the dictionary that contains {Dictionar.Count} elements");
        }

        #endregion Caricamento ed estrazione dal dizionario


        #region Encoding - override dei metodi astratti

        /// <summary>
        /// Ottiene lo ShortName da OBIS/Attr e chiama GetBytesForGetRequest for ShortName
        /// </summary>
        public override byte[] GetBytesForGetRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId)
        {
            SentInvokeId++;
            ushort ShortName = ConvertToShortName(dlmsFo.oId, (byte)attributeId);
            return DlmsDecoder.GetBytesForReadRequest(ShortName);
        }

        /// <summary>
        /// Ottiene lo ShortName da OBIS/Attr e chiama GetBytesForSetRequest for ShortName
        /// </summary>
        public override byte[] GetBytesForSetRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId, List<DlmsDataParameter> setParameters)
        {
            SentInvokeId++;
            ushort ShortName = ConvertToShortName(dlmsFo.oId, (byte)attributeId);
            return DlmsDecoder.GetBytesForWriteRequest(ShortName, setParameters);
        }

        /// <summary>
        /// Ottiene lo ShortName da OBIS/Attr e chiama GetBytesForTimedSelectiveAccess for ShortName
        /// </summary>
        public override byte[] GetBytesForTimedSelectiveAccessRequest(DlmsFullObject dlmsFo, DlmsAttributeId attributeId, DateTime selectionStart, DateTime selectionEnd)
        {
            SentInvokeId++;
            ushort ShortName = ConvertToShortName(dlmsFo.oId, (byte)attributeId);
            return DlmsDecoder.GetBytesForTimedSelectiveAccess(ShortName, selectionStart, selectionEnd, DateTimeEncoding);
        }

        /// <summary>
        /// Ottiene lo ShortName da OBIS/Attr e chiama GetBytesForIndexedSelectiveAccessGetRequest for ShortName
        /// </summary>
        public override byte[] GetBytesForIndexedSelectiveAccessRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId attrId, DlmsDataParameter start, DlmsDataParameter end)
        {
            SentInvokeId++;
            ushort ShortName = ConvertToShortName(dlmsProfileFo.oId, (byte)attrId);
            return DlmsDecoder.GetBytesForIndexedSelectiveAccessReadRequest(ShortName, start, end, IndexSelectorType);
        }

        /// <summary>
        /// Ottiene lo ShortName da OBIS/Attr e chiama GetBytesForRangeSelectiveAccessGetRequest for ShortName
        /// </summary>
        public override byte[] GetBytesForRangeSelectiveAccessRequest(DlmsFullObject dlmsProfileFo, DlmsAttributeId attrId, DlmsFullObject dlmsSelectorFo, DlmsAttributeId selectorAttrId, DlmsDataParameter start, DlmsDataParameter end)
        {
            SentInvokeId++;
            ushort ShortName = ConvertToShortName(dlmsProfileFo.oId, (byte)attrId);
            return DlmsDecoder.GetBytesForRangeSelectiveAccessReadRequest(ShortName, dlmsProfileFo, attrId, start, end);
        }

        /// <summary>
        /// Ottiene lo ShortName da OBIS/Method e chiama GetBytesForActionRequest for ShortName
        /// </summary>
        public override byte[] GetBytesForActionRequest(DlmsFullObject dlmsFo, DlmsMethodId methodId, List<DlmsDataParameter> methodParameters)
        {
            SentInvokeId++;
            ushort ShortName = ConvertToShortName(dlmsFo.oId, (byte)methodId);
            return DlmsDecoder.GetBytesForActionRequest(ShortName, methodParameters);
        }

        public override byte[] GetBytesForGetRequestWithList(List<DlmsObjectDescriptor> dlmsObjectsAndAttr)
        {
            throw new NotImplementedException();
        }

        public override byte[] GetBytesForNextBlockRequest(uint blockNumber)
        {
            throw new NotImplementedException();
        }

        #endregion Encoding - override dei metodi astratti


        #region DlmsShortNameObj e metodi di appoggio 

        private class DlmsShortNameObj
        {
            public ushort StartAddress;
            public ushort Class;
            public byte ClasVersion;
            public byte[] ObisCode;
        }

        private static ulong ByteArrToUlong(byte[] byaObisCode)
        {
            ulong OBISCodeValue = 0;
            for (int i = 0; i < 6; i++)
            {
                OBISCodeValue = (OBISCodeValue << 8) + byaObisCode[i];
            }
            return OBISCodeValue;
        }

        public int CountEntries()
        {
            return Dictionar.Count;
        }

        #endregion DlmsShortNameObj e metodi di appoggio 
    }
}
