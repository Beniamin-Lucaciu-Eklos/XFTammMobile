using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.Tamm.Mappers.Erp.V1.EIP.MDM;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private const int _maxItemPerIteration = 1000;
        private const int _maxReiterationDay = 3;

        protected virtual DateTime GetDatetimeNow()
        {
            return DateTime.Now;
        }

        #region Creation Massive Work Order
        public async Task GenerateAutomaticMassiveWorkOrderAsync(int? maxItemsPerIteration, CancellationToken cancellationToken)
        {
            maxItemsPerIteration = maxItemsPerIteration ?? _maxItemPerIteration;

            var configurations = _repoMassiveWorkOrders.GetAutomaticMassiveWorkOrderConfigurations();
            configurations = ValidateAndNormalizeConfigurations(configurations);
            var dateTimeNow = GetDatetimeNow();

            foreach (var configurationValuePair in configurations)
            {
                var configuration = configurationValuePair.Value;
                var startCreation = new DateTime(dateTimeNow.Year, dateTimeNow.Month, 1,
                   configuration.CreationStartTime.Value.Hours, configuration.CreationStartTime.Value.Minutes,
                   configuration.CreationStartTime.Value.Seconds).AddMonths(1).AddDays((1 + configuration.CreationStartDayFromTheEndOfTheMonth.Value) * -1);

                var endCreation = new DateTime(dateTimeNow.Year, dateTimeNow.Month, 1,
                    configuration.CreationEndTime.Value.Hours, configuration.CreationEndTime.Value.Minutes,
                    configuration.CreationEndTime.Value.Seconds).AddMonths(1).AddDays(-1);

                int maxDay = configuration.ExecutionEndDay.Value > _maxReiterationDay ? _maxReiterationDay : configuration.ExecutionEndDay.Value;
                //check for to include all supply point meter enrolled last day of month
                var limitDateForCreation = new DateTime(dateTimeNow.Year, dateTimeNow.Month, maxDay,
                configuration.ExecutionEndTime.Value.Hours, configuration.ExecutionEndTime.Value.Minutes,
                configuration.ExecutionEndTime.Value.Seconds).AddMonths(1);

                if (dateTimeNow >= startCreation && configuration.LastCheck <= endCreation && dateTimeNow < limitDateForCreation)
                {

                    var checkDate = new DateTime(dateTimeNow.Year, dateTimeNow.Month, dateTimeNow.Day, 0, 0, 0).AddSeconds(-1);
                    if (configuration.LastCheck < checkDate)
                    {
                        if (configuration.ExecutionSign == null || configuration.ExecutionSign.Value == MdmElectricReadingSign.Output)
                        {
                            await GenerateMassiveWorkOrderAsync(configurationValuePair.Key, checkDate, configuration, maxItemsPerIteration.Value, OperationSign.OutputProductionNegative, cancellationToken)
                                .ConfigureAwait(false);
                            await GenerateMassiveWorkOrderAsync(configurationValuePair.Key, checkDate, configuration, maxItemsPerIteration.Value, OperationSign.OutputExchangeBidirectional, cancellationToken)
                                .ConfigureAwait(false);
                        }

                        if (configuration.ExecutionSign == null || configuration.ExecutionSign.Value == MdmElectricReadingSign.Input)
                        {
                            await GenerateMassiveWorkOrderAsync(configurationValuePair.Key, checkDate, configuration, maxItemsPerIteration.Value, OperationSign.InputPositive, cancellationToken)
                                .ConfigureAwait(false);
                        }
                    }

                    UnitOfWork.Framework.CreateOrUpdateCompanySwSetting(configurationValuePair.Key, MdmSwSettingConstants.ParamCodeForAutomaticMassiveWorkOrderLastProcessing, dateTimeNow.ToString("yyyyMMddHHmmss"));
                }
            }
        }

        private async Task GenerateMassiveWorkOrderAsync(string companyId, DateTime dateRif, AutomaticMassiveWorkOrderElectricSettingsV1Extended configuration, int maxItemsPerIteration,
            OperationSign sign, CancellationToken cancellationToken)
        {
            if (!sign.HasDefinedValue())
                throw new Exception($"Operation sign not recongnize: {sign}");

            string signSuffix = sign.GetDbValue();

            string camIDMarkerBase = $"CAM_{dateRif.Year}_{dateRif.Month}_{signSuffix}";
            string camIDMarkerOutput = camIDMarkerBase;

            var massiveWorkOrders = GetActiveMassiveWorkOrders(companyId, camIDMarkerBase);
            var massiveWorkOrderIds = massiveWorkOrders.Select(t => t.Id).ToList();
            var forceRebuildMassiveWorkOrders = true;
            if (massiveWorkOrders.Count > 0) //Exist primary massive work order
            {
                camIDMarkerOutput += $"_N{massiveWorkOrders.Count}";
            }

            var massiveRequest = ConfigureMassiveWorkOrderForCreation(companyId, camIDMarkerOutput, dateRif, configuration, sign);

            bool existsRows = true;
            string requesIDBase = Guid.NewGuid().ToString().Substring(0, 4);
            while (existsRows)
            {
                List<SupplyPointMeterByReadingSignDataV1> supplyPointMeterNotExistingInMassiveWorkOrder;
                switch (sign)
                {
                    case OperationSign.InputPositive:
                        supplyPointMeterNotExistingInMassiveWorkOrder = await _repoMassiveWorkOrders.GetSupplyPointMeterNotExistingInMassiveWorkOrder_InputAsync(companyId, massiveWorkOrderIds,
                     dateRif, configuration.IncludeInfoSupplyPointGroup, maxItemsPerIteration, cancellationToken);
                        break;
                    case OperationSign.OutputProductionNegative:
                        supplyPointMeterNotExistingInMassiveWorkOrder = await _repoMassiveWorkOrders.GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_ProductionAsync(companyId, massiveWorkOrderIds,
                      dateRif, configuration.IncludeInfoSupplyPointGroup, maxItemsPerIteration, cancellationToken);
                        break;
                    case OperationSign.OutputExchangeBidirectional:
                        supplyPointMeterNotExistingInMassiveWorkOrder = await _repoMassiveWorkOrders.GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_ExchangeAsync(companyId, massiveWorkOrderIds,
                      dateRif, configuration.IncludeInfoSupplyPointGroup, maxItemsPerIteration, cancellationToken);
                        break;
                    default:
                        supplyPointMeterNotExistingInMassiveWorkOrder = new List<SupplyPointMeterByReadingSignDataV1>();
                        break;
                }


                existsRows = supplyPointMeterNotExistingInMassiveWorkOrder.Count > 0;

                if (!existsRows) continue;

                massiveRequest.WorkOrderRequests.Clear();

                for (Int32 i = 0; i < supplyPointMeterNotExistingInMassiveWorkOrder.Count; i++)
                {
                    var workOrder = ConfigureWorkOrderRequest(supplyPointMeterNotExistingInMassiveWorkOrder[i], $"{requesIDBase}_{i}");
                    massiveRequest.WorkOrderRequests.Add(workOrder);
                }

                EnqueueForMassiveAutomaticTammOperation(massiveRequest, configuration);

                if (forceRebuildMassiveWorkOrders)
                {
                    massiveWorkOrderIds = GetActiveMassiveWorkOrders(companyId, camIDMarkerBase).Select(t => t.Id).ToList();
                    forceRebuildMassiveWorkOrders = false;
                }

                cancellationToken.ThrowIfCancellationRequested();
            }
        }

        private List<InternalMassiveWorkOrderExtendedV1> GetActiveMassiveWorkOrders(string companyId, string camIDMarkerBase)
        {
            var massiveWorkOrders = _repoMassiveWorkOrders.SearchForAutomaticMassiveWorkOrder(companyId, camIDMarkerBase);
            return massiveWorkOrders;
        }

        private WebMassiveWorkOrderRequestV1 ConfigureMassiveWorkOrderForCreation(string companyId, string externalId, DateTime dateRif,
            AutomaticMassiveWorkOrderElectricSettingsV1Extended configuration, OperationSign sign)
        {

            var startExecution = new DateTime(dateRif.Year, dateRif.Month, configuration.ExecutionStartDay.Value,
                 configuration.ExecutionStartTime.Value.Hours, configuration.ExecutionStartTime.Value.Minutes,
                 configuration.ExecutionStartTime.Value.Seconds).AddMonths(1);

            var endExecution = new DateTime(dateRif.Year, dateRif.Month, configuration.ExecutionEndDay.Value,
                configuration.ExecutionEndTime.Value.Hours, configuration.ExecutionEndTime.Value.Minutes,
                configuration.ExecutionEndTime.Value.Seconds).AddMonths(1);


            WebMassiveWorkOrderRequestV1 massiveRequest = new WebMassiveWorkOrderRequestV1();

            MdmElectricReadingSign? signValue = null;
            switch (sign)
            {
                case OperationSign.InputPositive:
                    signValue = MdmElectricReadingSign.Input;
                    break;
                case OperationSign.OutputProductionNegative:
                    signValue = MdmElectricReadingSign.Output;
                    break;
            }

            var content = new WorkOrderDataReadingElectricContentV1()
            {
                BillingPeriod = Abstractions.V1.Readings.MdmDataReadingBillingPeriod.Last,
                Code = MdmDataReadingCode.Totalizers,
                Criteria = Abstractions.V1.Readings.MdmDataReadingFilterMode.Billing,
                Day = null,
                ExecutionStrategyCode = null,
                FromPeriod = null,
                NumberOfTokenValidityDays = null,
                Sign = signValue,
                ToPeriod = null
            };
            massiveRequest.Content = new WorkOrderContentV1()
            {
                Format = CrossPlatform.Core.Abstractions.Data.TrnStringRawContentFormat.Json,
                Raw = content.SerializeAsJson(UnitOfWork.Context)
            };
            massiveRequest.DueDate = endExecution;
            massiveRequest.ErpCode = MdmErpCode.Tamm;
            massiveRequest.ExecutionMode = Abstractions.MdmWorkOrderExecutionMode.Remote;
            massiveRequest.CompanyId = companyId;
            massiveRequest.ExternalId = externalId;
            massiveRequest.Code = MdmWorkOrderCode.DataReading;
            massiveRequest.LinkedId = null;
            massiveRequest.OperatorDescription = MdmConstants.MdmOperatorDescription;
            massiveRequest.Service = Abstractions.MdmServiceKind.Electric;
            massiveRequest.StartDate = startExecution;
            massiveRequest.WorkOrderRequests = new List<WorkOrderRequestMainInfoV1>();

            return massiveRequest;
        }

        private WorkOrderRequestMainInfoV1 ConfigureWorkOrderRequest(SupplyPointMeterByReadingSignDataV1 item, string requestID)
        {
            var workOrderRequestMainInfoV1 = new WorkOrderRequestMainInfoV1();
            workOrderRequestMainInfoV1.DeviceSerialNumber = item.DeviceSerialNumber;
            workOrderRequestMainInfoV1.RequestId = requestID;
            workOrderRequestMainInfoV1.SupplyPointCode = item.SupplyPointCode;
            workOrderRequestMainInfoV1.SupplyPointGroup = item.SupplyPointGroup;  // valorizzare solo se è atlantica   item.UTPARVAS   ->   

            workOrderRequestMainInfoV1.WorkForceInfo = null;
            return workOrderRequestMainInfoV1;
        }
        #endregion

        #region Reiteration Massive Work Order
        public async Task ReiterationAutomaticMassiveWorkOrderAsync(int? maxItemsPerIteration, CancellationToken cancellationToken)
        {
            maxItemsPerIteration = maxItemsPerIteration ?? _maxItemPerIteration;

            var configurations = _repoMassiveWorkOrders.GetAutomaticMassiveWorkOrderConfigurations();
            configurations = ValidateAndNormalizeConfigurations(configurations);
            var dateTimeNow = GetDatetimeNow();

            foreach (var configurationValuePair in configurations)
            {
                var configuration = configurationValuePair.Value;
                var startExecution = new DateTime(dateTimeNow.Year, dateTimeNow.Month, configuration.ExecutionStartDay.Value,
                   configuration.ExecutionStartTime.Value.Hours, configuration.ExecutionStartTime.Value.Minutes,
                   configuration.ExecutionStartTime.Value.Seconds);

                int maxDay = configuration.ExecutionEndDay.Value > _maxReiterationDay ? _maxReiterationDay : configuration.ExecutionEndDay.Value;

                var endExecution = new DateTime(dateTimeNow.Year, dateTimeNow.Month, maxDay,
                    configuration.ExecutionEndTime.Value.Hours, configuration.ExecutionEndTime.Value.Minutes,
                    configuration.ExecutionEndTime.Value.Seconds);


                if (configuration.CreationStrategy == MdmAutomaticMassiveWorkOrderCreationStrategy.CreateUntilExpiration &&
                    dateTimeNow >= startExecution && configuration.LastCheck <= endExecution)
                {
                    int hour;
   
                    switch (dateTimeNow.Hour)
                    {
                        case < 12:
                            hour = 0;
                            break;
                        default:
                            hour = 12;
                            break;
                    }
                    var checkDate = new DateTime(dateTimeNow.Year, dateTimeNow.Month, dateTimeNow.Day, hour, 0, 0);
                    bool hasError = false;
                    if (configuration.LastCheck < checkDate)
                    {
                        string marker = $"CAM_{checkDate.AddMonths(-1).Year}_{checkDate.AddMonths(-1).Month}";
                        if (configuration.ExecutionSign == null || configuration.ExecutionSign.Value == MdmElectricReadingSign.Output)
                        {

                            var result = await GenerateReiterationMassiveWorkOrderAsync(configurationValuePair.Key, marker, configuration, maxItemsPerIteration.Value, OperationSign.OutputProductionNegative, dateTimeNow, cancellationToken)
                                .ConfigureAwait(false);
                            hasError = !result ? true : hasError;
                            result = await GenerateReiterationMassiveWorkOrderAsync(configurationValuePair.Key, marker, configuration, maxItemsPerIteration.Value, OperationSign.OutputExchangeBidirectional, dateTimeNow, cancellationToken)
                                .ConfigureAwait(false);
                            hasError = !result ? true : hasError;
                        }

                        if (configuration.ExecutionSign == null || configuration.ExecutionSign.Value == MdmElectricReadingSign.Input)
                        {
                            var result = await GenerateReiterationMassiveWorkOrderAsync(configurationValuePair.Key, marker, configuration, maxItemsPerIteration.Value, OperationSign.InputPositive, dateTimeNow, cancellationToken)
                                .ConfigureAwait(false);
                            hasError = !result ? true : hasError;
                        }
                    }
                    if (!hasError) { 
                        UnitOfWork.Framework.CreateOrUpdateCompanySwSetting(configurationValuePair.Key, MdmSwSettingConstants.ParamCodeForAutomaticMassiveWorkOrderLastProcessing, dateTimeNow.ToString("yyyyMMddHHmmss"));
                    }
                }

            }


        }

        private async Task<Boolean> GenerateReiterationMassiveWorkOrderAsync(string companyId, string idMarkerBase, AutomaticMassiveWorkOrderElectricSettingsV1Extended configuration, int maxItemsPerIteration,
            OperationSign sign, DateTime startDateReiteration, CancellationToken cancellationToken)
        {
            try
            {
                if (!sign.HasDefinedValue())
                    throw new Exception($"Operation sign not recognize: {sign}");

                string signSuffix = sign.GetDbValue();

                idMarkerBase += "_" + signSuffix;
                string camIDMarkerReiteration = idMarkerBase;

                

                var massiveWorkOrders = GetActiveMassiveWorkOrders(companyId, idMarkerBase);
                var massiveWorkOrderIds = massiveWorkOrders.Select(t => t.Id).ToList();

                var forceRebuildMassiveWorkOrders = true;
                InternalMassiveWorkOrderExtendedV1 currentPrimaryMassiveWorkOrder = massiveWorkOrders.Where(tt => tt.ExternalId == idMarkerBase).FirstOrDefault();
                if (currentPrimaryMassiveWorkOrder == null)
                {
                    UnitOfWork.Logger.WriteWarning("Not found primary automatic massive work order " + idMarkerBase);
                }
                if (massiveWorkOrders.Count == 0) //exit because not existing automatic massive work order
                {
                    return true;
                }
                else if (massiveWorkOrders.Count >= 20)
                {
                    UnitOfWork.Logger.WriteError("Reached max number of automatic massive workorder (20) for " + idMarkerBase);
                    return true;
                }
                else
                {
                    camIDMarkerReiteration += $"_R{massiveWorkOrders.Count}";
                }
                
                var massiveRequest = ConfigureMassiveWorkOrderForReiteration(camIDMarkerReiteration, currentPrimaryMassiveWorkOrder);

                bool existsRows = true;
                string requesIDBase = Guid.NewGuid().ToString().Substring(0, 4);
                while (existsRows)
                {
                    List<SupplyPointMeterByReadingSignDataV1> supplyPointMeterNotExistingInMassiveWorkOrder;

                    supplyPointMeterNotExistingInMassiveWorkOrder = await _repoMassiveWorkOrders.GetSupplyPointMeterWithWorkOrdersFailedFromAutomaticMassiveWorkOrderAsync(companyId, massiveWorkOrderIds, startDateReiteration, maxItemsPerIteration, cancellationToken);

                    existsRows = supplyPointMeterNotExistingInMassiveWorkOrder.Count > 0;

                    if (!existsRows) continue;

                    massiveRequest.WorkOrderRequests.Clear();

                    for (Int32 i = 0; i < supplyPointMeterNotExistingInMassiveWorkOrder.Count; i++)
                    {
                        var workOrder = ConfigureWorkOrderRequest(supplyPointMeterNotExistingInMassiveWorkOrder[i], $"{requesIDBase}_{i}");
                        massiveRequest.WorkOrderRequests.Add(workOrder);
                    }

                    EnqueueForMassiveAutomaticTammOperation(massiveRequest, configuration);

                    if (forceRebuildMassiveWorkOrders)
                    {
                        massiveWorkOrderIds = GetActiveMassiveWorkOrders(companyId, idMarkerBase).Select(t => t.Id).ToList();
                        forceRebuildMassiveWorkOrders = false;
                    }

                    cancellationToken.ThrowIfCancellationRequested();
                }

                return true;
            }
            catch (Exception err)
            {
                UnitOfWork.Logger.WriteError(err);
                return false;
            }
        }

        private WebMassiveWorkOrderRequestV1 ConfigureMassiveWorkOrderForReiteration(string massiveWorkOrderReiterationId, InternalMassiveWorkOrderExtendedV1 primaryMassiveWorkOrder)
        {
            
            WebMassiveWorkOrderRequestV1 massiveRequest = new WebMassiveWorkOrderRequestV1();

            massiveRequest.Content = new WorkOrderContentV1()
            {
                Format = primaryMassiveWorkOrder.ExternalContent.RequestBaseInfo.Content.Format, //CrossPlatform.Core.Abstractions.Data.TrnStringRawContentFormat.Json,
                Raw = primaryMassiveWorkOrder.ExternalContent.RequestBaseInfo.Content.Raw   //content.SerializeAsJson(UnitOfWork.Context)
            };
            massiveRequest.DueDate = primaryMassiveWorkOrder.DueDate;
            massiveRequest.ErpCode = MdmErpCode.Tamm;
            massiveRequest.ExecutionMode = Abstractions.MdmWorkOrderExecutionMode.Remote;
            massiveRequest.CompanyId = primaryMassiveWorkOrder.Company.Id;
            massiveRequest.ExternalId = massiveWorkOrderReiterationId;
            massiveRequest.Code = MdmWorkOrderCode.DataReading;
            massiveRequest.LinkedId = null;
            massiveRequest.OperatorDescription = MdmConstants.MdmOperatorDescription;
            massiveRequest.Service = Abstractions.MdmServiceKind.Electric;
            massiveRequest.StartDate = primaryMassiveWorkOrder.StartDate;
            massiveRequest.WorkOrderRequests = new List<WorkOrderRequestMainInfoV1>();

            return massiveRequest;
        }

        #endregion
        private Dictionary<string, AutomaticMassiveWorkOrderElectricSettingsV1Extended> ValidateAndNormalizeConfigurations(Dictionary<string, AutomaticMassiveWorkOrderElectricSettingsV1Extended> configurations)
        {
            var result = new Dictionary<string, AutomaticMassiveWorkOrderElectricSettingsV1Extended>();

            //Check Module
            foreach (var item in configurations)
            {
                var param = item.Value;
                if (!param.IsEnabled)
                {
                    continue;
                }
                if (param.CreationStartDayFromTheEndOfTheMonth == null ||
                        param.CreationStartDayFromTheEndOfTheMonth.Value < 0 ||
                        param.CreationStartDayFromTheEndOfTheMonth.Value > 7)
                {
                    continue;
                }

                param.CreationStartTime = param.CreationStartTime ?? new TimeSpan(0, 0, 0);

                if (param.CreationEndDayFromTheEndOfTheMonth == null
                    || param.CreationEndDayFromTheEndOfTheMonth.Value < 0
                    || param.CreationEndDayFromTheEndOfTheMonth.Value > param.CreationStartDayFromTheEndOfTheMonth.Value)
                {
                    continue;
                }
                param.CreationEndTime = param.CreationEndTime ?? new TimeSpan(23, 59, 59);


                if (param.ExecutionStartDay == null
                        || param.ExecutionStartDay.Value != 1)
                {
                    continue;
                }
                param.ExecutionStartTime = param.ExecutionStartTime ?? new TimeSpan(0, 0, 0);


                if (param.ExecutionEndDay == null ||
                    param.ExecutionEndDay.Value < param.ExecutionStartDay.Value ||
                    param.ExecutionEndDay.Value > 31)
                {
                    continue;
                }
                param.ExecutionEndTime = param.ExecutionEndTime ?? new TimeSpan(23, 59, 59);

                result.Add(item.Key, item.Value);
            }


            return result;
        }
    }
}