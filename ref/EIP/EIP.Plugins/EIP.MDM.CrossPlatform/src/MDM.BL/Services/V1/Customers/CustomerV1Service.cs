using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Customers
{
    public class CustomerV1Service : MdmV1Service<IMdmUnitOfWork>, ICustomerV1Service
    {
        private readonly ICustomerV1Repository _repoCustomers;
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;

        public CustomerV1Service(ICustomerV1Repository repoCustomers, IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage)
        {
            _repoCustomers = repoCustomers;
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoCustomers.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                CustomerV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private CustomerV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                CustomerV1 item = _repoCustomers.Load(id);
                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDto> LoadForExtendedForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                CustomerExtendedV1 item = LoadForExtended(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private CustomerExtendedV1 LoadForExtended(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                CustomerExtendedV1 item = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    item = new CustomerExtendedV1(Load(id));
                    item.Attachments = _repoAttachments.Search(DocReferenceKind.Customer, item.Id);
                });

                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(CustomerV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<CustomerV1> items = Search(filters, null, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(CustomerV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<CustomerV1> items = Search(filters, null, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<CustomerV1> Search(CustomerV1Filters filters, TrnStringFilter operatorCode, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<CustomerV1> items = _repoCustomers.Search(filters, settings);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(CustomerV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.Description?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

            filters.Code?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

            filters.TaxOrVatCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

            filters.RegistrationDate?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Null, TrnFilterMode.NotNull, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);

            filters.TaxOrVatCode?.Validate(TrnFilterMode.Like);

            filters.FirstName?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

            filters.LastName?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

            filters.Kind?.Validate(TrnFilterMode.Equal);

            filters.PhoneNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

            filters.Email?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

            filters.SupplyPointCode?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Like);

            filters.SupplyPointAddress?.Validate(TrnFilterMode.Like);

            filters.CompanyId = ApplyAllowedCompanies(filters.CompanyId, UnitOfWork.Context);
        }

        public TrnDataOutcome<CustomerV1> Create(CustomerV1 dto)
        {
            try
            {
                CustomerV1 createdDto = CreateCore(dto);

                var outcome = createdDto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<CustomerExtendedV1> CreateForExtended(CustomerExtendedEditV1 dto)
        {
            try
            {
                CustomerExtendedV1 createdDto = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    createdDto = new CustomerExtendedV1(CreateCore(dto));

                    if (dto.Attachments != null && dto.Attachments.Count > 0)
                    {
                        ManageAttachments(createdDto.Id, dto.Attachments);
                    }

                    createdDto = LoadForExtended(createdDto.Id);
                },
                afterCommit =>
                {
                    string tempFileCode = _repoFileStorage.GetTempFileCode();
                    dto.Attachments.ForEach(x =>
                    {
                        if (TrnModelKey.ExtractCode(x.Id, UnitOfWork.Encryptor) == tempFileCode)
                        {
                            _repoFileStorage.Delete(x.Id);
                        }
                    });
                });

                var outcome = createdDto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }


        public TrnDataOutcome<CustomerV1> Update(CustomerV1 dto)
        {
            try
            {
                CustomerV1 updatedDto = UpdateCore(dto);

                var outcome = updatedDto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<CustomerExtendedV1> UpdateForExtended(CustomerExtendedEditV1 dto)
        {
            try
            {
                CustomerExtendedV1 updatedDto = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    updatedDto = new CustomerExtendedV1(UpdateCore(dto));

                    if (dto.Attachments != null && dto.Attachments.Count > 0)
                    {
                        ManageAttachments(updatedDto.Id, dto.Attachments);
                    }

                    updatedDto = LoadForExtended(updatedDto.Id);
                });

                var outcome = updatedDto.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private CustomerV1 CreateCore(CustomerV1 dto)
        {
            try
            {
                ValidateData(dto, TrnEditMode.Create);

                UnitOfWork.Transactional(inTransaction =>
                {
                    dto = _repoCustomers.Create(dto);
                });

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private CustomerV1 UpdateCore(CustomerV1 dto)
        {
            try
            {
                ValidateData(dto, TrnEditMode.Update);

                UnitOfWork.Transactional(inTransaction =>
                {
                    if (!_repoCustomers.AllowedToUpdate(dto))
                        throw new InvalidOperationException("Not Allowed To Update"); //TODO: create a new TrnException?

                    dto = _repoCustomers.Update(dto);
                });

                if (dto == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Customer.ToKvp(dto?.Id));

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> Delete(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                CustomerExtendedV1 existing = LoadForExtended(id);
                if (existing == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Customer.ToKvp(id));

                // ref: "WebApi_v1_rev46.xlsx": 
                /* "** = si può cancellare un record dalla UFI se:
                 * 1) non c'è Reti (da definire parametro tecnico?)
                 * 2) nessun record della UTU con KUF = record da eliminare"
                */

                //I can delete UFI if only does not exist an associated UFU
                if (!_repoCustomers.AllowedToDelete(id))
                    throw new InvalidOperationException("Not Allowed To Delete"); //TODO: create a new TrnException?

                var result = 0;
                UnitOfWork.Transactional(inTransaction =>
                {
                    foreach (AttachmentInfoV1 attachmentInfo in existing.Attachments)
                    {
                        _repoAttachments.Delete(attachmentInfo.Id);
                    }

                    result = _repoCustomers.Delete(id);
                });

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<int> DeleteForDataSet(List<string> idItems)
        {
            try
            {
                if (idItems == null || idItems.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                idItems.ForEach(id =>
                {
                    if (id.IsNullOrWhiteSpace())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                    CustomerExtendedV1 existing = LoadForExtended(id);
                    if (existing == null)
                        throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Customer.ToKvp(id));

                    // ref: "WebApi_v1_rev46.xlsx": 
                    /* "** = si può cancellare un record dalla UFI se:
                     * 1) non c'è Reti (da definire parametro tecnico?)
                     * 2) nessun record della UTU con KUF = record da eliminare"
                    */

                    //I can delete UFI if only does not exist an associated UFU
                    if (!_repoCustomers.AllowedToDelete(id))
                        throw new InvalidOperationException();
                });

                var result = 0;
                UnitOfWork.Transactional(inTransaction => result = _repoCustomers.DeleteForDataSet(idItems));

                var outcome = result.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateData(CustomerV1 dto, TrnEditMode editMode)
        {
            if (dto == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Customer);

            if (editMode != TrnEditMode.Create && dto.Id.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (dto.Code.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (dto.Code.Length > 16)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Customer.ToKvp(dto.Code));

            if (dto.BusinessName.IsNullOrWhiteSpace())
            {
                if (dto.FirstName.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.FirstName);

                if (dto.LastName.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.LastName);

                if (dto.Code.Length > 50) // ref UTU.NOM
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Customer.ToKvp(dto.Code));

                if (dto.Code.Length > 50) // ref UTU.COG
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Customer.ToKvp(dto.Code));
            }

            if (dto.FirstName.IsNullOrWhiteSpace() || dto.LastName.IsNullOrWhiteSpace())
            {
                if (dto.BusinessName.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BusinessName);

                if (dto.BusinessName.Length > 100) // ref UFI.RAG
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Customer.ToKvp(dto.BusinessName));
            }

            if (dto.TaxOrVatCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.TaxOrVatCode);

            if (dto.TaxOrVatCode.Length > 16)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Customer.ToKvp(dto.TaxOrVatCode));

            if (dto.Kind.HasValue() == false)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Kind);

            if (dto.RegisterDate.HasValue == false)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RegisterDate);

            if (dto.Company == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Company);

            if (dto.Company.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);
        }

        private void ManageAttachments(string customerId, List<AttachmentEditInfoV1> attachments)
        {
            try
            {
                List<AttachmentInfoV1> items = new List<AttachmentInfoV1>();

                foreach (AttachmentEditInfoV1 attachmentEditInfo in attachments)
                {
                    if (attachmentEditInfo.Id.IsNullOrWhiteSpace())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                    if (attachmentEditInfo.EditInfo == null || !attachmentEditInfo.EditInfo.Mode.HasValue())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Mode);

                    string code = TrnModelKey.ExtractCode(attachmentEditInfo.Id, UnitOfWork.Encryptor);
                    string tempFileCode = _repoFileStorage.GetTempFileCode();

                    switch (attachmentEditInfo.EditInfo.Mode.Value())
                    {
                        case TrnEditMode.Create:
                            {
                                if (code != tempFileCode)
                                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Attachments.ToKvp(code));

                                UserFileV1 tmpFile = _repoFileStorage.Load(attachmentEditInfo.Id);
                                string originalFileName = _repoFileStorage.ExtractOriginalFileNameFromTemporaryResource(attachmentEditInfo.Id);
                                string description = !attachmentEditInfo.Description.IsNullOrWhiteSpace() ? attachmentEditInfo.Description : originalFileName;

                                _repoAttachments.Create(customerId, DocReferenceKind.Customer, tmpFile, description, attachmentEditInfo.Note);
                            }
                            break;

                        case TrnEditMode.Update:
                            {
                                if (code == tempFileCode)
                                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Attachments.ToKvp(code));

                                AttachmentInfoV1 attachmentInfo = _repoAttachments.Load(attachmentEditInfo.Id);
                                attachmentInfo.Description = attachmentEditInfo.Description;
                                attachmentInfo.Note = attachmentEditInfo.Note;

                                _repoAttachments.Update(attachmentInfo);
                            }
                            break;

                        case TrnEditMode.Delete:
                            {
                                if (code != tempFileCode)
                                    _repoAttachments.Delete(attachmentEditInfo.Id);
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
