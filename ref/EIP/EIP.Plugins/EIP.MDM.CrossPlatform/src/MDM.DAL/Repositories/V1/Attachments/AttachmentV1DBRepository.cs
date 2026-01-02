using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.DOC;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments
{
    public class AttachmentV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IAttachmentV1Repository
    {
        private static readonly List<string> SupportedCodes = new List<string>() { DOCKEY.Code };

        public bool IsCodeSupported(string code)
        {
            return SupportedCodes.Contains(code);
        }

        public string ExtractReferenceId(string id)
        {
            DOCKEY keyDoc = TrnModelKey.FromId<DOCKEY>(id, UnitOfWork.Encryptor);
            DOC doc = DOCDB.Load(keyDoc, UnitOfWork);

            string referenceId = null;

            if (doc.REF == DocReferenceKind.Customer)
            {
                UFIKEY keyUfi = new UFIKEY()
                {
                    IDN = doc.IDN,
                    KUF = doc.KRE
                };

                referenceId = keyUfi.GetId(UnitOfWork.Encryptor);
            }
            else if (doc.REF == DocReferenceKind.Device)
            {
                MSEKEY keyMse = new MSEKEY()
                {
                    IDN = doc.IDN,
                    KSE = doc.KRE
                };

                referenceId = keyMse.GetId(UnitOfWork.Encryptor);
            }

            return referenceId;

        }

        public AttachmentInfoV1 Load(string id)
        {
            try
            {
                DOC doc = LoadCore(id);

                AttachmentInfoV1 item = AttachmentV1MappingHelper.MapAttachmentInfoV1(doc, UnitOfWork.Context);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AttachmentV1 LoadForAttachment(string id)
        {
            try
            {
                DOC doc = LoadCore(id);
                AttachmentV1 item = AttachmentV1MappingHelper.MapAttachmentV1(doc, UnitOfWork.Context);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private DOC LoadCore(string id)
        {
            string code = TrnModelKey.ExtractCode(id, UnitOfWork.Encryptor);

            if (code != DOCKEY.Code)
                throw new TrnNotSupportedException($"Code: {code}");

            DOCKEY keyDoc = TrnModelKey.FromId<DOCKEY>(id, UnitOfWork.Encryptor);
            DOC doc = DOCDB.Load(keyDoc, UnitOfWork);
            return doc;
        }

        public List<AttachmentInfoV1> Search(DocReferenceKind? referenceKind, string referenceId)
        {
            try
            {
                TrnStringFilter filterIdn = null;
                TrnStringArrayFilter filterReference = null;
                TrnStringFilter filterReferenceId = null;

                if (referenceKind != null)
                    filterReference = new TrnStringArrayFilter(referenceKind.GetDbValue());

                if (!referenceId.IsNullOrEmpty())
                {
                    ReferenceIdDescriptor descriptor = new ReferenceIdDescriptor(referenceId, UnitOfWork.Encryptor);

                    filterIdn = new TrnStringFilter(descriptor.IDN);
                    filterReferenceId = new TrnStringFilter(descriptor.KRE);
                    filterReference = new TrnStringArrayFilter(descriptor.REF);
                }

                List<DOC> docs = DOCDB.Search(null, filterIdn, filterReference, filterReferenceId, null, null, 0, UnitOfWork);

                List<AttachmentInfoV1> items = new List<AttachmentInfoV1>();

                foreach (DOC doc in docs)
                    items.Add(AttachmentV1MappingHelper.MapAttachmentInfoV1(doc, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AttachmentInfoV1 Create(string referenceId, DocReferenceKind referenceKind, UserFileV1 file, string description, string note)
        {
            try
            {
                string idn;
                string keyRef;
                string code = TrnModelKey.ExtractCode(referenceId, UnitOfWork.Encryptor);
                if (code == UFIKEY.Code)
                {
                    UFIKEY keyUFI = TrnModelKey.FromId<UFIKEY>(referenceId, UnitOfWork.Encryptor);
                    idn = keyUFI.IDN;
                    keyRef = keyUFI.KUF;
                }
                else if (code == MSEKEY.Code)
                {
                    MSEKEY keyMSE = TrnModelKey.FromId<MSEKEY>(referenceId, UnitOfWork.Encryptor);
                    idn = keyMSE.IDN;
                    keyRef = keyMSE.KSE;
                }
                else
                {
                    throw new TrnNotSupportedException($"Code {code}");
                }

                DOC doc = new DOC()
                {
                    IDN = idn,
                    FST = DocStatusKind.Active,
                    KOP = UserCapabilities.Kop,
                    FIL = description,
                    TIT = note,
                    REF = referenceKind,
                    KRE = keyRef,
                    TYP = file.Kind,
                    PUB = DateTime.Now,
                };

                doc = DOCDB.Create(doc, UnitOfWork);

                AttachmentInfoV1 item = AttachmentV1MappingHelper.MapAttachmentInfoV1(doc, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public AttachmentInfoV1 Update(AttachmentInfoV1 attachmentInfo)
        {
            try
            {
                DOCKEY keyDoc = TrnModelKey.FromId<DOCKEY>(attachmentInfo.Id, UnitOfWork.Encryptor);
                DOC doc = DOCDB.Load(keyDoc, UnitOfWork);
                doc.FIL = attachmentInfo.Description;
                doc.TIT = attachmentInfo.Note;

                doc = DOCDB.Update(doc, UnitOfWork);

                if (doc == null)
                    return null;

                AttachmentInfoV1 dtoUpdated = AttachmentV1MappingHelper.MapAttachmentInfoV1(doc, UnitOfWork.Context);
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string id)
        {
            try
            {
                DOCKEY keydoc = TrnModelKey.FromId<DOCKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = DOCDB.Delete(keydoc, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private class ReferenceIdDescriptor
        {
            public ReferenceIdDescriptor(string referenceId, ITrnTextEncryptor encryptor)
            {
                string code = TrnModelKey.ExtractCode(referenceId, encryptor);
                if (code == UFIKEY.Code)
                {
                    UFIKEY keyUFI = TrnModelKey.FromId<UFIKEY>(referenceId, encryptor);
                    IDN = keyUFI.IDN;
                    KRE = keyUFI.KUF;
                    REF = DocReferenceKind.Customer.GetDbValue();
                }
                else if (code == MSEKEY.Code)
                {
                    MSEKEY keyMSE = TrnModelKey.FromId<MSEKEY>(referenceId, encryptor);
                    IDN = keyMSE.IDN;
                    KRE = keyMSE.KSE;
                    REF = DocReferenceKind.Device.GetDbValue();
                }
                else
                {
                    throw new TrnNotSupportedException($"Code: {code}");
                }
            }

            public string IDN { get; private set; }
            public string REF { get; private set; }
            public string KRE { get; private set; }
        }
    }
}