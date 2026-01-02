using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointData
{
    public class SupplyPointDataV1Service : MdmV1Service<IMdmUnitOfWork>, ISupplyPointDataV1Service
    {
        private readonly ISupplyPointDataV1Repository _repo;

        public SupplyPointDataV1Service(ISupplyPointDataV1Repository repo)
        {
            _repo = repo;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repo.UnitOfWork = UnitOfWork;
        }

        public InternalSupplyPointDataV1 Create(InternalSupplyPointRawDataV1 dto)
        {
            try
            {
                if (dto == null)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointData);

                if (dto.SupplyPointId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointId);

                if (dto.Code.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

                if (dto.CompanyId.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.CompanyId);

                if (dto.RawValue.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.RawValue);

                if (!dto.PeriodFrom.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.PeriodFrom);

                if (!dto.Source.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Source.ToKvp(dto.Source));

                if (!dto.DataSourceKind.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.DataSourceKind.ToKvp(dto.DataSourceKind));

                if (dto.RawValue.IsNullOrEmpty())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Source.ToKvp(dto.RawValue));

                
                if (!dto.ReceivingDate.HasValue)
                    dto.ReceivingDate = DateTime.Now;

                return _repo.Create(dto);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public async Task SendToMCDMAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"SendToMCDMAsync: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

            Func<int, CancellationToken, Task<int>> getProcessFunction = (maxItems, ct) =>
            {
                long marker = GetNewNumericProcessingMarker();
                int itemsCount = _repo.SendToMcdm(marker, maxItems);

                return Task.FromResult(itemsCount);
            };

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, getProcessFunction, cancellationToken)
                    .ConfigureAwait(false);

            long cleanupTag = GetCleanupNumericProcessingMarker();
            _repo.Cleanup(cleanupTag);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
        }

        public TrnDataOutcome<TrnDto> LoadForApi(MdmServiceKind service, string supplyPointCode, SupplyPointTariffConfigurationPeriod period, bool? bidirectionality, TrnSearchSettingsV1 settings)
        {
            try
            {
                SupplyPointTariffConfigurationV1 item = Load(service, supplyPointCode, period, true, bidirectionality);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSupplyPointDataV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                var item = _repo.Load(id);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointTariffConfigurationV1 Load(MdmServiceKind service, string supplyPointCode, SupplyPointTariffConfigurationPeriod period, bool useDefaultConfigurationIfNeeded, bool? bidirectionalSupply)
        {
            try
            {
                if (supplyPointCode.IsNullOrEmpty())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.SupplyPointCode);

                if (!period.HasDefinedValue())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Period);

                var item = _repo.LoadTariffConfiguration(supplyPointCode, period);

                if (item == null && useDefaultConfigurationIfNeeded && bidirectionalSupply.HasValue)
                {
                    SupplyPointReducedV1 supplyPoint = null;
                    string companyId = null;
                    try
                    {
                        supplyPoint = UnitOfWork.Masterfiles.LoadSupplyPointByCode(service, supplyPointCode);
                        companyId = supplyPoint.Company.Id;
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                        UnitOfWork.Logger.WriteInfo($"Unknown Supply point code {supplyPointCode} associated with Service {service}. Unable to retrieve default Tariff configuration");
                    }

                    if (!companyId.IsNullOrEmpty())
                    {
                        try
                        {
                            var defaultSettings = UnitOfWork.Framework.LoadDefaultCommandSettings(companyId);
                            if (defaultSettings != null)
                            {
                                item = new SupplyPointTariffConfigurationV1()
                                {
                                    SupplyPointCode = supplyPointCode,
                                    TariffCode = bidirectionalSupply.Value ? defaultSettings.BidirectionalSupplyTariffCode : defaultSettings.UnidirectionalSupplyTariffCode,
                                };
                            }
                        }
                        catch (Exception ex)
                        {
                            _ = ex;
                            UnitOfWork.Logger.WriteError(ex, $"Unable to retrieve default Tariff configuration for Supply point code {supplyPointCode} associated with Service {service} and Company Id {companyId}");
                        }
                    }
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}