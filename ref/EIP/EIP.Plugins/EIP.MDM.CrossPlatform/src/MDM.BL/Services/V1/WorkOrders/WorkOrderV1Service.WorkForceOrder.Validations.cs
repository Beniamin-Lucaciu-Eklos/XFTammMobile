using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        public void ValidateWebRequest(WebWorkForceOrderRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

            if (request.Code.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (!request.Code.IsKnownWorkForceOrderCode())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(request.Code));

            if (request.Code == MdmWorkOrderCode.EmergencyInstallation)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(request.Code));

            if (request.SupplyPointCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

            bool isDeviceSerialNumberMandatory = false;
            switch (request.Code)
            {
                case MdmWorkOrderCode.Installation:
                    isDeviceSerialNumberMandatory = false;
                    break;
                default:
                    isDeviceSerialNumberMandatory = true;
                    break;
            }

            if (isDeviceSerialNumberMandatory && request.DeviceSerialNumber.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceSerialNumber);

            if (!request.Service.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Service);

            if (request.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            UnitOfWork.Context.User.ThrowIfCannotAccessByCompanyId(request.CompanyId);

            if (request.Content == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Content);

            object workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(request.Service.Value, request.Code, request.Content, UnitOfWork.Context);

            MdmHesPluginKind? hes = null;
            bool? isSemiDirectDevice = null;
            var service = request.Service.Value;

            if (service == MdmServiceKind.Electric)
            {
                //TODO: per il momento assumiamo che Servizio elettrico equivalga a EnelTwoBeat, quando verranno gestiti altri meter elettrici
                //verificare il plugin di destinazione, per performance inutile attivarlo adesso
                hes = MdmHesPluginKind.EnelTwoBeat;

                if (hes != null && hes.Value == MdmHesPluginKind.EnelTwoBeat && !request.DeviceSerialNumber.IsNullOrWhiteSpace())
                    isSemiDirectDevice = request.DeviceSerialNumber.IsSemiDirectElectricDeviceBySerialNumber();
            }

            ValidateContent(request.Code, service, MdmWorkOrderExecutionMode.WorkForce, workOrderContent, hes, isSemiDirectDevice);
        }

        private void ValidateWfmRequest(WfmWorkForceOrderRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

            if (request.ExternalId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExternalId);

            if (request.Code.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (!request.Code.IsKnownWorkForceOrderCode())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(request.Code));

            if (request.SupplyPointCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

            if (request.DeviceSerialNumber.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceSerialNumber);

            if (!request.Service.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Service);

            if (request.WorkForceOperatorId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkForceOperatorId);

            if (request.CompanyId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

            UnitOfWork.Context.User.ThrowIfCannotAccessByCompanyId(request.CompanyId);

            if (request.WorkForceResult == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkForceResult);
        }


        private void ValidateWorkForceActionRequestBase(WorkForceOrderActionRequestV1 actionRequest)
        {
            if (actionRequest == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

            if (actionRequest.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (!actionRequest.Action.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Action);

            if (actionRequest.Content == null || actionRequest.Content.Raw.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Content);
        }


        private void ValidateWorkForceOrderRequestBusinessRules(string companyId, List<string> companyIdWithWorkForceOrderModuleEnabled)
        {
            if (companyIdWithWorkForceOrderModuleEnabled == null || !companyIdWithWorkForceOrderModuleEnabled.Contains(companyId))
            {
                UnitOfWork.Framework.ThrowForAbsenceOfModule("T-EMMP001");
            }
        }

        public void ValidateWorkForceOrderKeysRules(WebWorkForceOrderRequestV1 request, InternalTammMobileWorkOrderV1 imobwo)
        {
            bool allowedOrderWithoutDeviceSecuritykeys = request.CreationStrategy.HasValue && request.CreationStrategy.Value == MdmWorkForceOrderCreationStrategy.DeviceSecurityKeysIndependent;

            bool? workForceDataHasKeys = imobwo?.HasKeys;
            if (!allowedOrderWithoutDeviceSecuritykeys && (!workForceDataHasKeys.HasValue || !workForceDataHasKeys.Value))
            {
                string message = $"Device security keys not found: {imobwo?.KeysSearchOutcome?.FailureInfo?.Message}";
                throw new TrnMissingParameterException(UnitOfWork.Resources, message, message, MdmProperty.SecurityKeys);
            }
        }

        private void ValidateActionRequestBase(WorkForceOrderActionRequestV1 actionRequest)
        {
            if (actionRequest == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

            if (actionRequest.Id.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

            if (!actionRequest.Action.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Action);

            if (actionRequest.Content == null || actionRequest.Content.Raw.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Content);
        }

        private void ValidateActionRequestContent(InternalWorkForceOrderV1 iwo, WorkForceOrderActionRequestV1 actionRequest, MdmWebApiInterface webApiInterface)
        {
            switch (actionRequest.Action)
            {
                case MdmWorkForceOrderActionKind.Finalize:
                    {
                        if (webApiInterface != MdmWebApiInterface.Wfm)
                            throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, $"Cannot finalize a work force order (ExternalId {iwo.ExternalId}) from {webApiInterface.ToString()} interface ");


                        var finalizeContent = actionRequest.Content.Raw.DeserializeJson<WorkForceOrderFinalizeActionContentV1>(UnitOfWork.Context);

                        if (finalizeContent.WorkForceResult == null)
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkForceResult);
                    }
                    break;
                case MdmWorkForceOrderActionKind.UpdateStatus:
                    {
                        var updateContent = actionRequest.Content.Raw.DeserializeJson<WorkForceOrderUpdateStatusActionContentV1>(UnitOfWork.Context);

                        if (!updateContent.Status.HasValue)
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Status);
                    }
                    break;
                default:
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Action.ToKvp(actionRequest.Action));
            }
        }
    }
}