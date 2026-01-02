using Microsoft.AspNet.SignalR;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.GasContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.ElectricContents;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private void Validate(WfmWorkOrderRequestV1 request, string companyId)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrder);

            if (request.Code.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            bool isKnownWorkOrderCode = request.Code.IsKnownWorkOrderCode();
            bool isTammMobileAdditionalAllowedWorkOrderCode = request.Code.IsTammMobileAdditionalAllowedWorkOrderCode();

            if (!isKnownWorkOrderCode && !isTammMobileAdditionalAllowedWorkOrderCode)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(request.Code));

            if (!request.Service.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Service);

            if (isKnownWorkOrderCode && request.Service.Value != MdmServiceKind.Electric)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.WorkOrder.ToKvp(request.Service));

            if (isTammMobileAdditionalAllowedWorkOrderCode && request.Service.Value != MdmServiceKind.Gas)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.WorkOrder.ToKvp(request.Service));

            if (isKnownWorkOrderCode && request.Code != MdmWorkOrderCode.EmergencySubstitution)
            {
                if (request.SupplyPointCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

                if (request.Code != MdmWorkOrderCode.Installation && request.DeviceSerialNumber.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceSerialNumber);

                if (request.Content == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Content);

                if (request.Content.Raw.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Raw);

                if (request.Code == MdmWorkOrderCode.HesUpdate)
                    throw new TrnWrongParameterException(UnitOfWork.Resources, new TrnPropertyKvp[] { MdmProperty.Code.ToKvp(request.Code) });
            }

            object workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(request.Service.Value, request.Code, request.Content, UnitOfWork.Context);

            var targetInfo = GetTargetInfo(request.Service.Value, request.Code, request.DeviceSerialNumber, companyId);

            ValidateContent(request.Code, request.Service.Value, MdmWorkOrderExecutionMode.WorkForce, workOrderContent, targetInfo.Item1, targetInfo.Item2);
        }

        private CompanyV1 ValidateAndLoadCompanyFromWfmWorkOrder(WfmWorkOrderRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrder);

            if (request.ExternalCompanyCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExternalCompanyCode);

            var company = SafeCompanySearchFromExternalId(request.ExternalCompanyCode);
            if (company == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ExternalCompanyCode.ToKvp(request.ExternalCompanyCode));

            return company;
        }

        private Tuple<MdmHesPluginKind?, bool?> GetTargetInfo(MdmServiceKind service, string workOrderCode, string deviceSerialNumber, string companyId)
        {
            MdmHesPluginKind? hes = null;
            bool? isSemiDirectDevice = null;

            switch (service)
            {
                default:
                case MdmServiceKind.Electric:
                    {
                        hes = GetHesPluginByDefaultRulesOrEnabledModuleCodes(workOrderCode, companyId);

                        //TODO: attivare dopo -> vedi commento sotto
                        //if (hes != null && hes.Value == MdmHesPluginKind.EnelTwoBeat && !deviceSerialNumber.IsNullOrWhiteSpace())
                        //  isSemiDirectDevice = deviceSerialNumber.IsSemiDirectElectricDevice();
                    }
                    break;

                case MdmServiceKind.Gas:
                    {
                        hes = MdmHesPluginKind.Terranova;
                    }
                    break;

            }

            isSemiDirectDevice = null; //TODO: togliere dopo aver concordato con Massimo il rilascio altrimenti tutti i CMO con GISS/GESIS in telegestione vengono scartati

            return new Tuple<MdmHesPluginKind?, bool?>(hes, isSemiDirectDevice);
        }

        private void ValidateWebRequest(WebWorkOrderRequestV1 request, string companyId)
        {
            ValidateRequestBase(request, companyId);
        }

        private CompanyV1 ValidateAndLoadCompanyFromWebRequest(WebWorkOrderRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrder);

            //TODO: rimuovere gestione request.ExternalCompanyCode quando Angular sarà conforme, 
            //attualmente inserisce il CompanyId in ExternalCompanyCode e invia una WorkOrderRequestV1 invece della WebWorkOrderRequestV1
            if (request.CompanyId.IsNullOrWhiteSpace() && request.ExternalCompanyCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.CompanyId, MdmProperty.ExternalCompanyCode });

            UnitOfWork.Context.User.ThrowIfCannotAccessByCompanyId(request.CompanyId ?? request.ExternalCompanyCode);

            var company = SearchCompany(request);
            if (company == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ExternalCompanyCode.ToKvp(request.ExternalCompanyCode), MdmProperty.CompanyId.ToKvp(request.CompanyId));

            return company;
        }

        private void ValidateExternalRequest(WorkOrderRequestV1 request, string companyId)
        {
            ValidateRequestBase(request, companyId);
        }

        private CompanyV1 ValidateAndLoadCompanyFromExternalRequest(WorkOrderRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrder);

            if (request.ExternalCompanyCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExternalCompanyCode);

            var company = SearchCompany(request);
            if (company == null)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ExternalCompanyCode.ToKvp(request.ExternalCompanyCode));

            return company;
        }

        private void ValidateRequestBase(WorkOrderRequestV1 request, string companyId)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrder);

            if (request.SupplyPointCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

            if (request.Code.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (!request.Code.IsKnownWorkOrderCode())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(request.Code));

            bool isDeviceSerialNumberMandatory = false;
            switch (request.Code)
            {
                case MdmWorkOrderCode.Installation:
                case MdmWorkOrderCode.EmergencyInstallation:
                    isDeviceSerialNumberMandatory = false;
                    break;
                case MdmWorkOrderCode.HesUpdate:
                    {
                        object woContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(request.Service.Value, request.Code, request.Content, UnitOfWork.Context);
                        if (woContent is WorkOrderHesUpdateElectricContentExtendedV1)
                        {
                            var commandCode = ((WorkOrderHesUpdateElectricContentExtendedV1)woContent).Command?.Code;
                            isDeviceSerialNumberMandatory = commandCode != MdmCommandCode.RemoveDeviceFromHes;
                        }
                    }
                    break;
                default:
                    isDeviceSerialNumberMandatory = true;
                    break;
            }

            if (isDeviceSerialNumberMandatory && request.DeviceSerialNumber.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceSerialNumber);

            if (!request.Service.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Service);

            if (request.ErpCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ErpCode);

            if (!AllowedErpCodes.Contains(request.ErpCode))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ErpCode.ToKvp(request.ErpCode));

            if (!request.ExecutionMode.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExecutionMode);


            if (request.ExecutionMode == MdmWorkOrderExecutionMode.Remote)
            {
                if (request.Code == MdmWorkOrderCode.Installation
                    || request.Code == MdmWorkOrderCode.EmergencyInstallation
                    || request.Code == MdmWorkOrderCode.Removal
                    || request.Code == MdmWorkOrderCode.Substitution
                    || request.Code == MdmWorkOrderCode.EmergencySubstitution
                    || request.Code == MdmWorkOrderCode.UnplannedSubstitution
                    || request.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                    || request.Code == MdmWorkOrderCode.Shifting)
                {
                    string message = $"Work order code {request.Code} not allowed for Remote execution mode";
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, new TrnPropertyKvp[] { MdmProperty.ExecutionMode.ToKvp(request.ExecutionMode), MdmProperty.Code.ToKvp(request.Code) });
                }                
            }
            else
            {
                if (request.Code == MdmWorkOrderCode.HesUpdate || request.Code == MdmWorkOrderCode.OutboundCallingSlotsConfiguration)
                {
                    string message = $"Work order code {request.Code} not allowed for WorkForce execution mode";
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, new TrnPropertyKvp[] { MdmProperty.ExecutionMode.ToKvp(request.ExecutionMode), MdmProperty.Code.ToKvp(request.Code) });
                }
            }

            if (request.Code == MdmWorkOrderCode.DataReading && request.ErpCode == MdmErpCode.TerranovaWorkForce)
            {
                string message = $"Work order code {request.Code} not allowed for Erp code {request.ErpCode}";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, new TrnPropertyKvp[] { MdmProperty.Code.ToKvp(request.Code), MdmProperty.ErpCode.ToKvp(request.ErpCode) });
            }

            if (request.Code == MdmWorkOrderCode.DeviceDataReading && request.ErpCode == MdmErpCode.TerranovaReadings)
            {
                string message = $"Work order code {request.Code} not allowed for Erp code {request.ErpCode}";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, new TrnPropertyKvp[] { MdmProperty.Code.ToKvp(request.Code), MdmProperty.ErpCode.ToKvp(request.ErpCode) });
            }

            if (!request.DueDate.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DueDate);

            if (request.DueDate.Value < DateTime.Now)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DueDate.ToKvp(request.DueDate));

            if (request.StartDate.HasValue)
            {
                if (request.StartDate.Value > request.DueDate.Value)
                {
                    string message = $"The Start Date cannot be later than the Due date";
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.DueDate.ToKvp(request.DueDate), MdmProperty.StartDate.ToKvp(request.StartDate));
                }
            }

            if (request.Code != MdmWorkOrderCode.EmergencySubstitution)
            {
                if (request.Content == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Content);

                if (request.Content.Raw.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Raw);
            }

            object workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(request.Service.Value, request.Code, request.Content, UnitOfWork.Context);

            var targetInfo = GetTargetInfo(request.Service.Value, request.Code, request.DeviceSerialNumber, companyId);

            if (targetInfo.Item1.HasValue && targetInfo.Item1.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateRequestBaseForAdditionalAtlanticaRules(request);
            }

            ValidateContent(request.Code, request.Service.Value, request.ExecutionMode.Value, workOrderContent, targetInfo.Item1, targetInfo.Item2);
        }

        private void ValidateRequestBaseForAdditionalAtlanticaRules(WorkOrderRequestV1 request)
        {
            if (request.SupplyPointGroup.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointGroup);
        }

        private void ValidateContent(string workOrderCode, MdmServiceKind service, MdmWorkOrderExecutionMode executionMode, object workOrderContent, MdmHesPluginKind? hes, bool? isSemiDirectDevice)
        {
            if (service == MdmServiceKind.Electric)
            {
                switch (workOrderCode)
                {
                    case MdmWorkOrderCode.SupplyActivation:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderSupplyActivationElectricContentV1)workOrderContent, hes, isSemiDirectDevice);
                        }
                        break;

                    case MdmWorkOrderCode.ContractDataVariations:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderContractDataVariationsElectricContentV1)workOrderContent, hes, isSemiDirectDevice);
                        }
                        break;

                    case MdmWorkOrderCode.SupplyDisconnection:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderSupplyDisconnectionElectricContentV1)workOrderContent, hes, isSemiDirectDevice);
                        }
                        break;

                    case MdmWorkOrderCode.AccountTransfer:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderAccountTransferElectricContentV1)workOrderContent, hes, isSemiDirectDevice);
                        }
                        break;

                    case MdmWorkOrderCode.DeviceReprogramming:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderDeviceReprogrammingElectricContentV1)workOrderContent, hes, isSemiDirectDevice);
                        }
                        break;

                    case MdmWorkOrderCode.DataReading:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderDataReadingElectricContentV1)workOrderContent);
                        }
                        break;

                    case MdmWorkOrderCode.DeviceDataReading:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderDeviceDataReadingElectricContentV1)workOrderContent, hes, isSemiDirectDevice);
                        }
                        break;

                    case MdmWorkOrderCode.SupplyReductionForArrearage:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderSupplyReductionForArrearageElectricContentV1)workOrderContent, hes, isSemiDirectDevice);
                        }
                        break;

                    case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderSupplyDisconnectionForArrearageElectricContentV1)workOrderContent, hes, isSemiDirectDevice);
                        }
                        break;

                    case MdmWorkOrderCode.SupplyActivationPostArrearage:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderSupplyActivationPostArrearageElectricContentV1)workOrderContent, hes, isSemiDirectDevice);
                        }
                        break;

                    case MdmWorkOrderCode.Installation:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderInstallationElectricContentV1)workOrderContent, hes);
                        }
                        break;

                    case MdmWorkOrderCode.Removal:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderRemovalElectricContentV1)workOrderContent, hes);
                        }
                        break;

                    case MdmWorkOrderCode.Shifting:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderShiftingElectricContentV1)workOrderContent, hes);
                        }
                        break;

                    case MdmWorkOrderCode.Substitution:
                    case MdmWorkOrderCode.UnplannedSubstitution:
                    case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                        {
                            ValidateSpecializedContent(executionMode, (IWorkOrderSubstitutionElectricContentV1)workOrderContent, hes);
                        }
                        break;

                    case MdmWorkOrderCode.EmergencySubstitution:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderEmergencySubstitutionElectricContentV1)workOrderContent, hes);
                        }
                        break;

                    case MdmWorkOrderCode.HesUpdate:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderHesUpdateElectricContentV1)workOrderContent);
                        }
                        break;

                    case MdmWorkOrderCode.OutboundCallingSlotsConfiguration:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderOutboundCallingSlotsConfigurationElectricContentV1)workOrderContent);
                        }
                        break;

                    case MdmWorkOrderCode.EmergencyInstallation:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderEmergencyInstallationElectricContentV1)workOrderContent, hes);
                        }
                        break;

                    case MdmWorkOrderCode.EndDeviceConfiguration:
                        {                            
                            ValidateSpecializedContent((WorkOrderEndDeviceConfigurationElectricContentV1)workOrderContent);
                        }
                        break;
                }
            }
            else if (service == MdmServiceKind.Gas)
            {
                switch (workOrderCode)
                {
                    case MdmWorkOrderCode.DeviceReprogramming:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderDeviceReprogrammingGasContentExtendedV1)workOrderContent);
                        }
                        break;

                    case MdmWorkOrderCode.DataReading:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderDataReadingGasContentExtendedV1)workOrderContent);
                        }
                        break;

                    case MdmWorkOrderCode.ValveClosing:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderValveClosingGasContentExtendedV1)workOrderContent);
                        }
                        break;

                    case MdmWorkOrderCode.ValveOpeningAuthorization:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderValveOpeningAuthorizationGasContentExtendedV1)workOrderContent);
                        }
                        break;

                    case MdmWorkOrderCode.TotalizersReading269:
                        {
                            ValidateSpecializedContent(executionMode, (WorkOrderTotalizersReading269GasContentExtendedV1)workOrderContent);
                        }
                        break;
                }
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyActivationElectricContentV1 workOrderContent, MdmHesPluginKind? hes, bool? isSemidirectDevice)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                {
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:                   
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent, isSemidirectDevice);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyDisconnectionElectricContentV1 workOrderContent, MdmHesPluginKind? hes, bool? isSemidirectDevice)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                { 
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent, isSemidirectDevice);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderContractDataVariationsElectricContentV1 workOrderContent, MdmHesPluginKind? hes, bool? isSemidirectDevice)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                { 
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:                    
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent, isSemidirectDevice);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderAccountTransferElectricContentV1 workOrderContent, MdmHesPluginKind? hes, bool? isSemidirectDevice)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                {
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;                   
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent, isSemidirectDevice);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderDeviceReprogrammingElectricContentV1 workOrderContent, MdmHesPluginKind? hes, bool? isSemidirectDevice)
        {

            if (workOrderContent.Commands == null || workOrderContent.Commands.Count == 0)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Commands);

            CommandContentV1 command = workOrderContent.Commands[0];
            string commandCode = command.Code;

            if (commandCode.IsNullOrEmpty())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Commands.ToKvp(workOrderContent.Commands));

            switch (commandCode)
            {
                case MdmCommandCode.DeviceReprogramming:
                    {
                        DeviceReprogrammingElectricCommandContentV1 commandContent = command.Raw.DeserializeJson<DeviceReprogrammingElectricCommandContentV1>(UnitOfWork.Context);

                        if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
                        {
                            switch (commandContent.ExecutionStrategyCode)
                            {
                                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                    ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, commandContent, isSemidirectDevice);
                                    break;

                                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                                case MdmWorkOrderExecutionStrategyCode.SecondGenerationMeasurementReprogrammingForFirstGenerationElectricDevice:
                                default:
                                    ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, commandContent, isSemidirectDevice);
                                    break;                                
                            }
                        }
                        else if (hes.Value == MdmHesPluginKind.Atlantica)
                        {
                            ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, commandContent, isSemidirectDevice);
                        }

                    }
                    break;

                case MdmCommandCode.LoadProfileReprogramming:
                    {
                        if (executionMode == MdmWorkOrderExecutionMode.WorkForce)
                            throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Commands.ToKvp(commandCode), MdmProperty.ExecutionMode.ToKvp(executionMode));

                        LoadProfileReprogrammingElectricCommandContentV1 commandContent = command.Raw.DeserializeJson<LoadProfileReprogrammingElectricCommandContentV1>(UnitOfWork.Context);

                        if (commandContent.Measures == null || commandContent.Measures.Count == 0)
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Commands, MdmProperty.Measures);

                        if (!commandContent.StartDate.HasValue)
                            throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.Commands, MdmProperty.StartDate });

                    }
                    break;

                case MdmCommandCode.MeasurementReprogramming:
                    {
                        if (executionMode == MdmWorkOrderExecutionMode.WorkForce)
                            throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Commands.ToKvp(commandCode), MdmProperty.ExecutionMode.ToKvp(executionMode));

                        MeasurementReprogrammingElectricCommandContentV1 commandContent = command.Raw.DeserializeJson<MeasurementReprogrammingElectricCommandContentV1>(UnitOfWork.Context);

                        if (commandContent.Kind == null || commandContent.Kind.Count == 0)
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Commands, MdmProperty.Kind);

                        if (commandContent.Kind.Contains(MdmMeasurementReprogrammingKind.LoadProfile))
                        {
                            if (commandContent.LoadProfileReprogramming == null)
                                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Commands, MdmProperty.LoadProfileReprogramming);

                            if (commandContent.LoadProfileReprogramming.Measures == null || commandContent.LoadProfileReprogramming.Measures.Count == 0)
                                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Commands, MdmProperty.LoadProfileReprogramming, MdmProperty.Measures);

                            if (!commandContent.LoadProfileReprogramming.StartDate.HasValue)
                                throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.Commands, MdmProperty.LoadProfileReprogramming, MdmProperty.StartDate });

                        }

                        if (commandContent.Kind.Contains(MdmMeasurementReprogrammingKind.DailyClosure))
                        {
                            if (commandContent.DailyClosureReprogramming == null)
                                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Commands, MdmProperty.DailyClosureReprogramming);

                            if (commandContent.DailyClosureReprogramming.Measures == null || commandContent.DailyClosureReprogramming.Measures.Count == 0)
                                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Commands, MdmProperty.DailyClosureReprogramming, MdmProperty.Measures);

                            if (!commandContent.DailyClosureReprogramming.StartDate.HasValue)
                                throw new TrnMissingParameterException(UnitOfWork.Resources, new string[] { MdmProperty.Commands, MdmProperty.DailyClosureReprogramming, MdmProperty.StartDate });

                        }

                    }
                    break;

                case MdmCommandCode.DiagnosticsReset:
                    {
                        if (executionMode == MdmWorkOrderExecutionMode.Remote)
                            throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Commands.ToKvp(commandCode), MdmProperty.ExecutionMode.ToKvp(executionMode));

                    }
                    break;

                case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                    {
                        DeviceDisplayLanguageReprogrammingElectricCommandContentV1 commandContent = command.Raw.DeserializeJson<DeviceDisplayLanguageReprogrammingElectricCommandContentV1>(UnitOfWork.Context);

                        if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
                        {
                            switch (commandContent.ExecutionStrategyCode)
                            {
                                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                    ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, commandContent, isSemidirectDevice);
                                    break;

                                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                                default:
                                    ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, commandContent, isSemidirectDevice);
                                    break;                                
                            }
                        }
                        else if (hes.Value == MdmHesPluginKind.Atlantica)
                        {
                            ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, commandContent, isSemidirectDevice);
                        }
                    }
                    break;

                case MdmCommandCode.DeviceDisplayReprogramming:
                    {
                        DeviceDisplayReprogrammingElectricCommandContentV1 commandContent = command.Raw.DeserializeJson<DeviceDisplayReprogrammingElectricCommandContentV1>(UnitOfWork.Context);

                        if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
                        {
                            switch (commandContent.ExecutionStrategyCode)
                            { 
                                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                    ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, commandContent, isSemidirectDevice);
                                    break;

                                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                                default:
                                    ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, commandContent, isSemidirectDevice);
                                    break;
                            }
                        }
                        else if (hes.Value == MdmHesPluginKind.Atlantica)
                        {
                            ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, commandContent, isSemidirectDevice);
                        }
                    }
                    break;

                case MdmCommandCode.TariffReprogramming:
                    {
                        TariffReprogrammingElectricCommandContentV1 commandContent = command.Raw.DeserializeJson<TariffReprogrammingElectricCommandContentV1>(UnitOfWork.Context);

                        if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
                        {
                            switch (commandContent.ExecutionStrategyCode)
                            {
                                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                                default:
                                    ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, commandContent, isSemidirectDevice);
                                    break;
                            }
                        }
                        else if (hes.Value == MdmHesPluginKind.Atlantica)
                        {
                            ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, commandContent, isSemidirectDevice);
                        }

                    }
                    break;

                default:
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Commands.ToKvp(commandCode));
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderDeviceReprogrammingGasContentExtendedV1 workOrderContent)
        {
            if (workOrderContent.Commands == null || workOrderContent.Commands.Count == 0)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Commands);

            workOrderContent.Commands.ForEach((Action<CommandContentV1>)(command =>
            {

                string commandCode = command.Code;

                if (commandCode.IsNullOrEmpty())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Commands.ToKvp(workOrderContent.Commands));

                if (commandCode == MdmCommandCode.FirmwareUpdate)
                {
                    FirmwareUpdateGasCommandContentV1 commandContent = command.Raw.DeserializeJson<FirmwareUpdateGasCommandContentV1>(UnitOfWork.Context);

                    if (commandContent.DeviceFirmwareFileName.IsNullOrEmpty())
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceFirmwareFileName);

                    if (!commandContent.ActivationDate.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ActivationDate);
                }
            }));
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderDataReadingElectricContentV1 workOrderContent)
        {
            ValidateSpecializedContent(executionMode, (WorkOrderDataReadingContentV1)workOrderContent);
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderDataReadingGasContentV1 workOrderContent)
        {
            ValidateSpecializedContent(executionMode, (WorkOrderDataReadingContentV1)workOrderContent);
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderDataReadingContentV1 workOrderContent)
        {
            if (workOrderContent.Code.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (workOrderContent.Code != MdmDataReadingCode.Totalizers && workOrderContent.Code != MdmDataReadingCode.CompleteMeasures)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(workOrderContent.Code));

            if (workOrderContent.Code == MdmDataReadingCode.Totalizers)
            {
                if (!workOrderContent.Criteria.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Criteria);

                if (workOrderContent.Criteria == MdmDataReadingFilterMode.Equal && !workOrderContent.Day.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Day);

                if (workOrderContent.Criteria == MdmDataReadingFilterMode.Billing && !workOrderContent.BillingPeriod.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.BillingPeriod);
            }               
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderDeviceDataReadingElectricContentV1 workOrderContent, MdmHesPluginKind? hes, bool? isSemidirectDevice)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                {
                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent, isSemidirectDevice);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyReductionForArrearageElectricContentV1 workOrderContent, MdmHesPluginKind? hes, bool? isSemidirectDevice)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                {
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent, isSemidirectDevice);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyDisconnectionForArrearageElectricContentV1 workOrderContent, MdmHesPluginKind? hes, bool? isSemidirectDevice)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                { 
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent, isSemidirectDevice);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderSupplyActivationPostArrearageElectricContentV1 workOrderContent, MdmHesPluginKind? hes, bool? isSemidirectDevice)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                {
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent, isSemidirectDevice);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent, isSemidirectDevice);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderInstallationElectricContentV1 workOrderContent, MdmHesPluginKind? hes)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                {
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, workOrderContent);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForAtlanticaStrategy(executionMode, workOrderContent);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderRemovalElectricContentV1 workOrderContent, MdmHesPluginKind? hes)
        {
            //Nothing to do yet
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderShiftingElectricContentV1 workOrderContent, MdmHesPluginKind? hes)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                { 
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, workOrderContent);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, IWorkOrderSubstitutionElectricContentV1 workOrderContent, MdmHesPluginKind? hes)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                {
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategyCore(executionMode, workOrderContent);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategyCore(executionMode, workOrderContent);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForAtlanticaStrategy(executionMode, workOrderContent);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderEmergencySubstitutionElectricContentV1 workOrderContent, MdmHesPluginKind? hes)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                //Nothing to do yet
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategyCore(executionMode, (IWorkOrderSubstitutionElectricContentV1)workOrderContent);
            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderHesUpdateElectricContentV1 workOrderContent)
        {
            //TODO: spostare validazioni specifiche EnelTwoBeat

            if (workOrderContent.Command == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Command);

            var command = workOrderContent.Command;
            string commandCode = command.Code;

            if (commandCode.IsNullOrEmpty() || (commandCode != MdmCommandCode.AddDeviceinHes && commandCode != MdmCommandCode.AddDeviceToHes && commandCode != MdmCommandCode.RemoveDeviceFromHes && commandCode != MdmCommandCode.UpdateDeviceinHes && commandCode != MdmCommandCode.UpdateDeviceToHes))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Command.ToKvp(workOrderContent.Command));

            if (commandCode == MdmCommandCode.AddDeviceinHes || commandCode == MdmCommandCode.AddDeviceToHes)
            {
                AddDeviceToHesElectricCommandContentV1 commandContent = command.Raw.DeserializeJson<AddDeviceToHesElectricCommandContentV1>(UnitOfWork.Context);

                if (commandContent.DeviceId.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceId);

                if (commandContent.TariffCode.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.TariffCode);

                if (commandContent.HwVersion.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.HwVersion);

                if (commandContent.SwVersion.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SwVersion);

                if (commandContent.FixedSwVersion.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.FixedSwVersion);

                if (commandContent.CalendarCode.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CalendarCode);

                if (!commandContent.ReadingDay.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReadingDay);

                if (!commandContent.ReadingMonth.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReadingMonth);

                if (!commandContent.ReadingRecurrence.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ReadingRecurrence);
            }
            else if (commandCode == MdmCommandCode.RemoveDeviceFromHes)
            {
                RemoveDeviceFromHesElectricCommandContentV1 commandContent = command.Raw.DeserializeJson<RemoveDeviceFromHesElectricCommandContentV1>(UnitOfWork.Context);

                if (commandContent.DeviceSerialNumber.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceSerialNumber);
            }
            else if (commandCode == MdmCommandCode.UpdateDeviceinHes || commandCode == MdmCommandCode.UpdateDeviceToHes)
            {

            }
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderEmergencyInstallationElectricContentV1 workOrderContent, MdmHesPluginKind? hes)
        {
            if (!hes.HasValue || hes.Value == MdmHesPluginKind.EnelTwoBeat)
            {
                switch (workOrderContent.ExecutionStrategyCode)
                {
                    case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                        ValidateSpecializedContentForEnelTwoBeatFirstGenerationStrategy(executionMode, workOrderContent);
                        break;

                    case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                    default:
                        ValidateSpecializedContentForEnelTwoBeatSecondGenerationStrategy(executionMode, workOrderContent);
                        break;
                }
            }
            else if (hes.Value == MdmHesPluginKind.Atlantica)
            {
                ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent);
            }
        }

        private void ValidateSpecializedContent(WorkOrderEndDeviceConfigurationElectricContentV1 workOrderContent)
        {
            if (workOrderContent.Code.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (!workOrderContent.Code.IsKnownMdmEndDeviceConfigurationCode())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(workOrderContent.Code));

            if (workOrderContent.ProfileCode.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ProfileCode);

            switch (workOrderContent.Code)
            {
                case MdmEndDeviceConfigurationCode.Pair:
                case MdmEndDeviceConfigurationCode.Reinitialize:
                case MdmEndDeviceConfigurationCode.EditPairing:
                    {
                        if (!workOrderContent.ProfileCode.IsPairMdmEndDeviceConfigurationProfileCode())
                            throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ProfileCode.ToKvp(workOrderContent.ProfileCode));

                        if (workOrderContent.Configurations.IsNullOrEmpty())
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Configurations);

                        if (workOrderContent.Configurations.Count != 4)
                            throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Configurations, $"There are {workOrderContent.Configurations.Count} items in the Configurations list instead of 4", MdmProperty.Configurations.ToKvp(workOrderContent.Configurations));

                        ValidateEndDeviceConfigurationElectricContentKeyConfiguration(workOrderContent, MdmEndDeviceConfigurationKind.SystemTitle);
                        ValidateEndDeviceConfigurationElectricContentKeyConfiguration(workOrderContent, MdmEndDeviceConfigurationKind.MacAddress);
                        ValidateEndDeviceConfigurationElectricContentKeyConfiguration(workOrderContent, MdmEndDeviceConfigurationKind.InitializationKey);
                        ValidateEndDeviceConfigurationElectricContentKeyConfiguration(workOrderContent, MdmEndDeviceConfigurationKind.ManagementKey);

                    }
                    break;

                case MdmEndDeviceConfigurationCode.Unpair:
                    {
                        if (!workOrderContent.ProfileCode.IsUnpairMdmEndDeviceConfigurationProfileCode())
                            throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ProfileCode.ToKvp(workOrderContent.ProfileCode));

                        var validConfigurationsItems = workOrderContent.Configurations == null || workOrderContent.Configurations.Count == 0;
                        if (!validConfigurationsItems)
                            throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Configurations.ToKvp(workOrderContent.Configurations));
                    }
                    break;

                default:
                    throw new TrnNotSupportedException($"MdmEndDeviceConfigurationCode:\"{workOrderContent.Code}\" not mapped yet!");
            }
        }

        private void ValidateEndDeviceConfigurationElectricContentKeyConfiguration(WorkOrderEndDeviceConfigurationElectricContentV1 workOrderContent, MdmEndDeviceConfigurationKind endDeviceConfigurationKind)
        {
            var configEndDeviceConfigurationKind = workOrderContent.Configurations.Find(x => x.Kind == endDeviceConfigurationKind);

            if (configEndDeviceConfigurationKind == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, endDeviceConfigurationKind.ToString(), $"not found \"{endDeviceConfigurationKind}\" configuration", MdmProperty.Configurations);

            if (configEndDeviceConfigurationKind.RawValue.IsNullOrEmpty())
                throw new TrnMissingParameterException(UnitOfWork.Resources, endDeviceConfigurationKind.ToString(), $"value of \"{endDeviceConfigurationKind}\" configuration is null", MdmProperty.Configurations);
        }

        private WorkOrderValidationOutcome Validate(InternalWorkOrderV1 wo)
        {
            string missingSupplyPointId = "Supply point not found in masterfiles or no coherence beetween supply point code and device serial number";
            string missingDeviceId = "Device serial number not found in masterfiles";

            try
            {
                if (wo.SupplyPointId.IsNullOrWhiteSpace())
                    return WorkOrderValidationOutcome.BuildForFailed(missingSupplyPointId, wo.TemporaryMasterfilesIdValidationErrorCode);

                bool mustValidateSupplyPointCodeDeviceSerialNumberCoherence = false;

                switch (wo.Code)
                {
                    case MdmWorkOrderCode.Installation:
                    case MdmWorkOrderCode.EmergencyInstallation:
                        //Nothing to do
                        break;
                    case MdmWorkOrderCode.HesUpdate:
                        {
                            object woContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent.Request.Content, UnitOfWork.Context);
                            if (woContent is WorkOrderHesUpdateElectricContentExtendedV1)
                            {
                                var commandCode = ((WorkOrderHesUpdateElectricContentExtendedV1)woContent).Command?.Code;
                                if (commandCode != MdmCommandCode.RemoveDeviceFromHes)
                                {
                                    if (wo.DeviceId.IsNullOrWhiteSpace())
                                        return WorkOrderValidationOutcome.BuildForFailed(missingDeviceId, wo.TemporaryMasterfilesIdValidationErrorCode);

                                    mustValidateSupplyPointCodeDeviceSerialNumberCoherence = true;
                                }
                            }
                        }
                        break;
                    case MdmWorkOrderCode.DeviceReprogramming:
                        {
                            object woContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent.Request.Content, UnitOfWork.Context);
                            if (woContent is WorkOrderDeviceReprogrammingGasContentExtendedV1)
                            {
                                var commands = ((WorkOrderDeviceReprogrammingGasContentExtendedV1)woContent).Commands;

                                var updateFirmwareCommand = commands.Where(x => x.Code == MdmCommandCode.FirmwareUpdate)?.FirstOrDefault();

                                if (updateFirmwareCommand != null)
                                {
                                    if (wo.Service == MdmServiceKind.Gas)
                                    {
                                        FirmwareUpdateGasCommandContentExtendedV1 commandContent = updateFirmwareCommand.Raw.DeserializeJson<FirmwareUpdateGasCommandContentExtendedV1>(UnitOfWork.Context);

                                        if (commandContent.ContentId.IsNullOrWhiteSpace())
                                            return WorkOrderValidationOutcome.BuildForFailed($"Unknown firmware {commandContent.DeviceFirmwareFileName} for Company {wo.Company.Description}");

                                        if (commandContent.Status.HasValue && commandContent.Status.Value == MdmDeviceFirmwareStatus.Disabled)
                                            return WorkOrderValidationOutcome.BuildForFailed($"Disabled firmware {commandContent.DeviceFirmwareFileName}");
                                    }
                                }
                            }

                            mustValidateSupplyPointCodeDeviceSerialNumberCoherence = true;
                        }
                        break;
                    case MdmWorkOrderCode.EmergencySubstitution:
                    case MdmWorkOrderCode.UnplannedSubstitution:
                        {
                            if (wo.DeviceId.IsNullOrWhiteSpace())
                                return WorkOrderValidationOutcome.BuildForFailed(missingDeviceId, wo.TemporaryMasterfilesIdValidationErrorCode);

                            if (wo.Flow == MdmWorkOrderFlow.ExternalHes)
                            {
                                mustValidateSupplyPointCodeDeviceSerialNumberCoherence = true;
                            }
                        }
                        break;
                    default:
                        {
                            if (wo.DeviceId.IsNullOrWhiteSpace())
                                return WorkOrderValidationOutcome.BuildForFailed(missingDeviceId, wo.TemporaryMasterfilesIdValidationErrorCode);

                            mustValidateSupplyPointCodeDeviceSerialNumberCoherence = true;
                        }
                        break;
                }

                if (mustValidateSupplyPointCodeDeviceSerialNumberCoherence && wo.ErpCode != MdmErpCode.TerranovaReadings && wo.ErpCode != MdmErpCode.TerranovaWorkForce && wo.ErpCode != MdmErpCode.Tamm)
                {
                    var outcome = ValidateSupplyPointCodeDeviceSerialNumberCoherence(wo.Service, wo.SupplyPointId, wo.SupplyPointCode, wo.DeviceSerialNumber);
                    if (!outcome.Result)
                        return outcome;
                }

                return WorkOrderValidationOutcome.BuildForSuccess();

            }
            catch (Exception ex)
            {
                return WorkOrderValidationOutcome.BuildForFailed(ex.Message);
            }
        }

        private WorkOrderValidationOutcome ValidateSupplyPointCodeDeviceSerialNumberCoherence(MdmServiceKind service, string supplyPointId, string supplyPointCode, string deviceSerialNumber)
        {
            try
            {
                SupplyPointMeterV1Constraints supplyPointMeterConstraint = new SupplyPointMeterV1Constraints() { Service = service };
                SupplyPointMeterV1Filters supplyPointMeterFilters = new SupplyPointMeterV1Filters()
                {
                    SupplyPointId = new TrnStringFilter(supplyPointId),
                    SupplyPointCode = new TrnStringFilter(supplyPointCode),
                    ExistenceDate = new TrnDateTimeFilter()
                    {
                        Value = DateTime.Now,
                        Mode = TrnFilterMode.GreaterOrEqual
                    },
                };

                TrnSearchSettingsV1 searchSettings = new TrnSearchSettingsV1()
                {
                    MaxItems = 1
                };

                var supplyPointMeter = _repoSupplyPointMeters.Search(supplyPointMeterConstraint, supplyPointMeterFilters, searchSettings)?.FirstOrDefault();

                if (supplyPointMeter == null || supplyPointMeter.SupplyPoint == null || supplyPointMeter.SupplyPoint.Id.IsNullOrEmpty())
                    return WorkOrderValidationOutcome.BuildForFailed($"No coherence beetween Supply point {supplyPointCode} and Meter {deviceSerialNumber}: Supply Point Code not found", UnableToRetrieveSupplyPointFromSupplyPointMeterInfoValidationErrorCode);

                if (supplyPointMeter.Meter == null || supplyPointMeter.Meter.Id.IsNullOrEmpty())
                    return WorkOrderValidationOutcome.BuildForFailed($"No coherence beetween Supply point {supplyPointCode} and Meter {deviceSerialNumber}: Meter serial number not found", UnableToRetrieveMeterFromSupplyPointMeterInfoValidationErrorCode);

                if (supplyPointMeter.Meter.SerialNumber.IsNullOrEmpty() || supplyPointMeter.Meter.SerialNumber != deviceSerialNumber)
                    return WorkOrderValidationOutcome.BuildForFailed($"No coherence beetween Supply point {supplyPointCode} and Meter {deviceSerialNumber}: current installed Meter {supplyPointMeter.Meter.SerialNumber}", UnableToRetrieveTheSameMeterSerialNumberAsTheRequestFromSupplyPointMeterInfoValidationErrorCode);

                return WorkOrderValidationOutcome.BuildForSuccess();
            }
            catch (Exception ex)
            {
                return WorkOrderValidationOutcome.BuildForFailed(ex.Message);
            }
        }

        private void ValidateActionRequestBase(WorkOrderActionRequestV1 actionRequest)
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

        private void ValidateActionRequestContent(InternalWorkOrderV1 iwo, WorkOrderActionRequestV1 actionRequest, MdmWebApiInterface webApiInterface)
        {
            switch (actionRequest.Action)
            {
                case MdmWorkOrderActionKind.Finalize:
                    {
                        if (iwo.ExecutionMode != MdmWorkOrderExecutionMode.WorkForce)
                            throw new TrnInvalidOperationException($"Cannot finalize a Remote work order (ExternalId {iwo.ExternalId}, RequestId {iwo.RequestId})");

                        if (webApiInterface != MdmWebApiInterface.Erp)
                            throw new TrnInvalidOperationException($"Cannot finalize a work order (ExternalId {iwo.ExternalId}, RequestId {iwo.RequestId}) from API interface {webApiInterface}");

                        WorkOrderFinalizeActionContentV1 finalizeContent = actionRequest.Content.Raw.DeserializeJson<WorkOrderFinalizeActionContentV1>(UnitOfWork.Context);

                        if (!finalizeContent.Outcome.HasValue)
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Outcome);

                        if (finalizeContent.Outcome.Value)
                        {
                            if (finalizeContent.RemovedDeviceSerialNumber.IsNullOrWhiteSpace() && (iwo.Code == MdmWorkOrderCode.Removal || iwo.Code == MdmWorkOrderCode.Substitution || iwo.Code == MdmWorkOrderCode.EmergencySubstitution || iwo.Code == MdmWorkOrderCode.UnplannedSubstitution || iwo.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming))
                                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RemovedDeviceSerialNumber);

                            if (finalizeContent.InstalledDeviceSerialNumber.IsNullOrWhiteSpace() && (iwo.Code == MdmWorkOrderCode.Installation || iwo.Code == MdmWorkOrderCode.Substitution || iwo.Code == MdmWorkOrderCode.EmergencySubstitution || iwo.Code == MdmWorkOrderCode.UnplannedSubstitution || iwo.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming))
                                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.InstalledDeviceSerialNumber);

                        }
                    }
                    break;
                case MdmWorkOrderActionKind.UpdateStatus:
                    {
                        WorkOrderUpdateStatusActionContentV1 updateContent = actionRequest.Content.Raw.DeserializeJson<WorkOrderUpdateStatusActionContentV1>(UnitOfWork.Context);

                        if (!updateContent.Status.HasValue)
                            throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Status);

                        if (!updateContent.Status.HasDefinedValue())
                            throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Status.ToKvp(updateContent.Status));

                        if (updateContent.Status.Value == MdmWorkOrderRequestedStatus.Cancel || updateContent.Status.Value == MdmWorkOrderRequestedStatus.Canceled)
                        {
                            if (iwo.ErpCode == MdmWorkOrderSoftwareCode.HesGeneric)
                                throw new TrnInvalidOperationException($"Cannot Cancel a HES work order (ExternalId {iwo.ExternalId}, RequestId {iwo.RequestId}) from API interface {webApiInterface}");

                            if (iwo.ErpCode == MdmErpCode.Tamm && webApiInterface != MdmWebApiInterface.Web)
                                throw new TrnInvalidOperationException($"Cannot Cancel a Tamm work order (ExternalId {iwo.ExternalId}, RequestId {iwo.RequestId}) from API interface {webApiInterface}");

                            if (iwo.ErpCode != MdmErpCode.Tamm && webApiInterface != MdmWebApiInterface.Erp)
                                throw new TrnInvalidOperationException($"Cannot Cancel a ERP work order (ExternalId {iwo.ExternalId}, RequestId {iwo.RequestId}) from API interface {webApiInterface}");
                        
                            if(iwo.IsMassiveWorkOrder)
                                throw new TrnInvalidOperationException($"Cannot Cancel an element of Massive Work Order");
                        }
                    }
                    break;
                default:
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Action.ToKvp(actionRequest.Action));
            }
        }

        private void ValidateUnplannedRequest(UnplannedWorkOrderRequestV1 request)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.WorkOrder);

            if (request.RequestId.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RequestId);

            if (request.SupplyPointCode.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

            if (request.Code.IsNullOrWhiteSpace())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

            if (!request.Code.IsKnownWorkOrderCode())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(request.Code));

            if (!MdmWorkOrderCode.HesUnplannedWorkOrderCodes.Contains(request.Code))
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Code.ToKvp(request.Code));

            if (!request.Service.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Service.ToKvp(request.Service));

            if (!request.ExecutionMode.HasValue)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExecutionMode);

            if (request.ExecutionMode != MdmWorkOrderExecutionMode.WorkForce)
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.ExecutionMode.ToKvp(request.ExecutionMode));

            if (!request.HesPlugin.HasDefinedValue())
                throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.HesPlugin.ToKvp(request.HesPlugin));
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderValveClosingGasContentExtendedV1 workOrderContent)
        {
            //Nothing to do yet
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderValveOpeningAuthorizationGasContentExtendedV1 workOrderContent)
        {
            //Nothing to do yet
        }

        private void ValidateSpecializedContent(MdmWorkOrderExecutionMode executionMode, WorkOrderTotalizersReading269GasContentExtendedV1 workOrderContent)
        {
            //Nothing to do yet
        }
    }
}
