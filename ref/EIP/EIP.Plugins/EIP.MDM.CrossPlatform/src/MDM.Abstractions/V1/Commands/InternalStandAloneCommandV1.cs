using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalStandAloneCommandV1 : ITrnInternalDto,
                                                IInternalStandAloneCommandV1,
                                                ITrnAcquireService<IInternalStandAloneCommandV1, InternalStandAloneCommandV1>
    {
        public string Id { get; set; }

        public string CleanId { get; set; }

        public string PreparatoryId { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public CompanyMainInfoV1 Company { get; set; }

        public string RequestId { get; set; }

        public DateTime CreationDate { get; set; }

        public DateTime? EndDate { get; set; }

        public MdmStandAloneCommandStatus Status { get; set; }

        public FailureInfoV1 FailureInfo { get; set; }

        public string ExternalId { get; set; }

        public string SupplyPointCode { get; set; }

        public string SupplyPointId { get; set; }

        public string TargetExternalId { get; set; }

        public string TargetId { get; set; }

        public MdmCommandTargetKind TargetKind { get; set; }

        public string ExternalCompanyCode { get; set; }

        public string ErpCode { get; set; }

        public MdmServiceKind Service { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime DueDate { get; set; }

        public string CreationOperatorDescription { get; set; }

        public string LastEditingOperatorDescription { get; set; }

        public DateTime? LastEditingDate { get; set; }

        public StandAloneCommandRequestV1 Request { get; set; }

        public MdmCommandErpCommunicationStatus ErpCommunicationStatus { get; set; }

        public FailureInfoV1 ErpCommunicationFailureInfo { get; set; }

        public DateTime? ErpCommunicationDate { get; set; }

        public InternalCommandV1 HesCommand { get; set; }

        public string ErpCommunicationSentRawContent { get; set; }

        public string ErpCommunicationReceivedRawContent { get; set; }

        public string ProcessingMarker { get; set; }

        public virtual InternalStandAloneCommandV1 Acquire(IInternalStandAloneCommandV1 other)
        {
            if (other != null && other != this)
            {
                Id = other.Id;
                CleanId = other.CleanId;
                PreparatoryId = other.PreparatoryId;
                Code = other.Code;
                Description = other.Description;
                Company = other.Company;
                RequestId = other.RequestId;
                CreationDate = other.CreationDate;
                EndDate = other.EndDate;
                Status = other.Status;
                FailureInfo = other.FailureInfo;
                ExternalId = other.ExternalId;
                SupplyPointCode = other.SupplyPointCode;
                SupplyPointId = other.SupplyPointId;
                TargetExternalId = other.TargetExternalId;
                TargetId = other.TargetId;
                TargetKind = other.TargetKind;
                ExternalCompanyCode = other.ExternalCompanyCode;
                ErpCode = other.ErpCode;
                Service = other.Service;
                StartDate = other.StartDate;
                DueDate = other.DueDate;
                CreationOperatorDescription = other.CreationOperatorDescription;
                LastEditingOperatorDescription = other.LastEditingOperatorDescription;
                LastEditingDate = other.LastEditingDate;
                Request = other.Request;
                ErpCommunicationStatus = other.ErpCommunicationStatus;
                ErpCommunicationFailureInfo = other.ErpCommunicationFailureInfo;
                ErpCommunicationDate = other.ErpCommunicationDate;
                HesCommand = other.HesCommand;
                ErpCommunicationSentRawContent = other.ErpCommunicationSentRawContent;
                ErpCommunicationReceivedRawContent = other.ErpCommunicationReceivedRawContent;
                ProcessingMarker = other.ProcessingMarker;
            }

            return this;
        }
    }

    public interface IInternalStandAloneCommandV1
    {
        string Id { get; set; }

        string CleanId { get; set; }

        string PreparatoryId { get; set; }

        string Code { get; set; }

        string Description { get; set; }

        CompanyMainInfoV1 Company { get; set; }

        string RequestId { get; set; }

        DateTime CreationDate { get; set; }

        DateTime? EndDate { get; set; }

        MdmStandAloneCommandStatus Status { get; set; }

        FailureInfoV1 FailureInfo { get; set; }

        string ExternalId { get; set; }

        string SupplyPointCode { get; set; }

        string SupplyPointId { get; set; }

        string TargetExternalId { get; set; }

        string TargetId { get; set; }

        MdmCommandTargetKind TargetKind { get; set; }

        string ExternalCompanyCode { get; set; }

        string ErpCode { get; set; }

        MdmServiceKind Service { get; set; }

        DateTime? StartDate { get; set; }

        DateTime DueDate { get; set; }

        string CreationOperatorDescription { get; set; }

        string LastEditingOperatorDescription { get; set; }

        DateTime? LastEditingDate { get; set; }

        StandAloneCommandRequestV1 Request { get; set; }

        MdmCommandErpCommunicationStatus ErpCommunicationStatus { get; set; }

        FailureInfoV1 ErpCommunicationFailureInfo { get; set; }

        DateTime? ErpCommunicationDate { get; set; }

        InternalCommandV1 HesCommand { get; set; }

        string ErpCommunicationSentRawContent { get; set; }

        string ErpCommunicationReceivedRawContent { get; set; }

        string ProcessingMarker { get; set; }
    }

    public static class InternalStandAloneCommandExtensions
    {
        private static void FillStandAloneCommandMainInfoV1(StandAloneCommandMainInfoV1 scmd, InternalStandAloneCommandV1 iscmd)
        {
            if (scmd == null)
                scmd = new StandAloneCommandMainInfoV1();

            scmd.Id = iscmd.Id;
            scmd.RequestId = iscmd.RequestId;
        }

        private static void FillWebStandAloneCommandV1(WebStandAloneCommandV1 webSCmd, InternalStandAloneCommandV1 iscmd, ITrnContext context)
        {
            if (webSCmd == null)
                webSCmd = new WebStandAloneCommandV1();

            FillStandAloneCommandMainInfoV1(webSCmd, iscmd);

            webSCmd.Code = iscmd.Code;
            webSCmd.Description = MdmCommandCodeExtensions.GetCommandCodeResource(iscmd.Code, context.Resources, context.User.GetCultureInfo());
            webSCmd.SupplyPointCode = iscmd.SupplyPointCode;
            webSCmd.Company = iscmd.Company;
            webSCmd.DueDate = iscmd.DueDate;
            webSCmd.EndDate = iscmd.EndDate;
            webSCmd.ErpCode = iscmd.ErpCode;
            webSCmd.ErpDescription = MdmWorkOrderSoftwareCodeExtensions.GetWorkOrderSoftwareCodeResource(iscmd.ErpCode, context.Resources, context.User.GetCultureInfo());
            webSCmd.ErpCommunicationInfo = new StandAloneCommandErpCommunicationInfoV1
            {
                Status = iscmd.ErpCommunicationStatus.Wrap(context),
                Date = iscmd.ErpCommunicationDate,
                FailureInfo = iscmd.ErpCommunicationFailureInfo,
            };
            webSCmd.ExternalId = iscmd.ExternalId;
            webSCmd.OperatorDescription = iscmd.CreationOperatorDescription;
            webSCmd.Service = iscmd.Service.Wrap(context);
            webSCmd.StartDate = iscmd.StartDate;
            webSCmd.SupplyPointId = iscmd.SupplyPointId;
            webSCmd.Target = new CommandTargetV1
            {
                ExternalId = iscmd.TargetExternalId,
                Id = iscmd.TargetId,
                Kind = iscmd.TargetKind.Wrap(context),
            };
            webSCmd.Status = iscmd.Status.Wrap(context);
            webSCmd.FailureInfo = iscmd.FailureInfo;
            webSCmd.ExecutionDate = iscmd.HesCommand?.ExecutionDate;
            webSCmd.CreationDate = iscmd.CreationDate;
        }

        public static StandAloneCommandMainInfoV1 ToStandAloneCommandInfoV1(this InternalStandAloneCommandV1 iscmd, ITrnContext context)
        {
            var dto = new StandAloneCommandMainInfoV1();

            FillStandAloneCommandMainInfoV1(dto, iscmd);

            return dto;
        }

        public static IEnumerable<WebStandAloneCommandV1> ToWebStandAloneCommandV1(this IEnumerable<InternalStandAloneCommandV1> iscmd, ITrnContext context)
        {
            List<WebStandAloneCommandV1> items = new List<WebStandAloneCommandV1>();

            if (iscmd != null)
                iscmd.Each(x =>
                {
                    items.Add(x.ToWebStandAloneCommandV1(context));
                });

            return items;
        }

        public static WebStandAloneCommandV1 ToWebStandAloneCommandV1(this InternalStandAloneCommandV1 iscmd, ITrnContext context)
        {
            var dto = new WebStandAloneCommandV1();

            FillWebStandAloneCommandV1(dto, iscmd, context);

            return dto;
        }

        public static WebStandAloneCommandExtendedV1 ToWebStandAloneCommandExtendedV1(this InternalStandAloneCommandV1 iscmd, bool rawContentAllowed, ITrnContext context)
        {
            var dto = new WebStandAloneCommandExtendedV1();

            FillWebStandAloneCommandV1(dto, iscmd, context);

            dto.Content = GetNormalizedCommandContentV1(iscmd);
            dto.HesCommandInfo = iscmd.HesCommand?.ToCommandBaseInfoV1(null, rawContentAllowed, context);

            return dto;
        }

        private static StandAloneCommandContentV1 GetNormalizedCommandContentV1(InternalStandAloneCommandV1 iscmd)
        {
            var normalizedContent = iscmd.Request.Content.Normalize();
            return normalizedContent;
        }
    }
}