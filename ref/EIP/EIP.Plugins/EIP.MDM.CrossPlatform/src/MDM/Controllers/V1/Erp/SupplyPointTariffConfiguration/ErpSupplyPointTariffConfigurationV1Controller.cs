using NSwag.Annotations;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Web.Http;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Model.WebApi;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.WebApi.Data;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Controllers.V1.Erp.SupplyPoints
{
    [SwaggerTag("ErpSupplyPointTariffConfigurationV1Controller", AddToDocument = true, Description = "Supply points tariff configuration")]
    [WebApiRoutePrefix(PluginSettings.TAMMPluginCode, "erp/supplypointtariffconfigurations", ApiVersions.ApiVersion1)]
    [ExcludeFromCodeCoverage]
    public class ErpSupplyPointTariffConfigurationV1Controller : MdmAuthorizedController<ISupplyPointDataV1UnitOfWork>
    {
        public ErpSupplyPointTariffConfigurationV1Controller()
            : this(null)
        {
        }

        public ErpSupplyPointTariffConfigurationV1Controller(ISupplyPointDataV1UnitOfWork uow)
             : base(uow)
        {
        }

        public override ISupplyPointDataV1UnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return DependencyResolverV1.GetSupplyPointDataV1UnitOfWork(context);
        }

        /// <summary>
        /// Get supply point tariff configuration
        /// </summary>
        /// <version>1</version>
        /// <param name="service">See <see cref="MdmServiceKind"/></param>
        /// <param name="supplyPointCode">Supply point Code</param>
        /// <param name="period">Tariff period <see cref="SupplyPointTariffConfigurationPeriod"/></param>
        /// <param name="bidirectionality">Supply point bidirectionality: true for bidirectional supply, false otherwise</param>
        /// <param name="settings">See <see cref="TrnSearchSettingsV1"/></param>
        /// <returns>A <see cref="SupplyPointTariffConfigurationV1"/></returns>
        [Route("{service}/{supplyPointCode}/{period}/")]
        [HttpGet]
        [SwaggerResponse(typeof(TrnDataOutcome<SupplyPointTariffConfigurationV1>))]
        public TrnWebApiResult Load(MdmServiceKind service, string supplyPointCode, SupplyPointTariffConfigurationPeriod period, [FromUri] bool? bidirectionality, [FromUri] TrnSearchSettingsV1 settings)
        {
            try
            {
                return OkResultOrFail(() =>
                {
                    settings = settings ?? new TrnSearchSettingsV1();

                    var outcome = UnitOfWork.SupplyPointDataV1Service.LoadForApi(service, supplyPointCode, period, bidirectionality, settings);
                    return outcome;
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return InternalErrorResult(ex);
            }
        }
    }
}