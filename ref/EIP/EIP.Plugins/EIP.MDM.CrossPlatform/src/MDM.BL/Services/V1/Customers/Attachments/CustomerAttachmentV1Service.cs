using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers.Attachments;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Customers.Attachments
{
    public class CustomerAttachmentV1Service : MdmV1Service<IMdmUnitOfWork>, ICustomerAttachmentV1Service
    {
        private readonly ICustomerV1Repository _repoCustomers;
        private readonly IAttachmentV1Repository _repoAttachments;

        public CustomerAttachmentV1Service(ICustomerV1Repository repoCustomers, IAttachmentV1Repository repoAttachments)
        {
            _repoCustomers = repoCustomers;
            _repoAttachments = repoAttachments;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoCustomers.UnitOfWork = UnitOfWork;
            _repoAttachments.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                AttachmentInfoV1 attachmentInfo = _repoAttachments.Load(id);
                if (attachmentInfo == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                string customerId = _repoAttachments.ExtractReferenceId(id);
                CustomerMainInfoV1 customer = _repoCustomers.Load(customerId);

                if (customer == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Customer);

                CustomerAttachmentInfoV1 item = CustomerAttachmentInfoV1.Create(attachmentInfo, customer);

                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(CustomerAttachmentInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<CustomerAttachmentInfoV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<CustomerAttachmentInfoV1> Search(CustomerAttachmentInfoV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<CustomerAttachmentInfoV1> items = new List<CustomerAttachmentInfoV1>();

                List<AttachmentInfoV1> attachmentItems = new List<AttachmentInfoV1>();

                attachmentItems = _repoAttachments.Search(DocReferenceKind.Customer, filters.CustomerId.Value);

                foreach (AttachmentInfoV1 attachmentItem in attachmentItems)
                {
                    string customerId = null;

                    if (filters.CustomerId.IsApplicable())
                        customerId = filters.CustomerId.Value;
                    else
                        customerId = _repoAttachments.ExtractReferenceId(attachmentItem.Id);

                    CustomerMainInfoV1 customer = _repoCustomers.Load(customerId);

                    var customerAttachmentItem = CustomerAttachmentInfoV1.Create(attachmentItem, customer);
                    customerAttachmentItem.Customer = customer;

                    items.Add(customerAttachmentItem);
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(CustomerAttachmentInfoV1Filters filters, TrnReportSettingsV1 settings)
        {
            try
            {
                IEnumerable<CustomerAttachmentInfoV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FlatFilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<AttachmentV1> DownloadAttachmentForApi(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                AttachmentV1 attachment = _repoAttachments.LoadForAttachment(id);

                if (attachment == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Company.ToKvp(id));

                var outcome = attachment.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(CustomerAttachmentInfoV1Filters filters)
        {
            filters.CustomerId?.Validate(TrnFilterMode.Equal);
        }
    }
}
