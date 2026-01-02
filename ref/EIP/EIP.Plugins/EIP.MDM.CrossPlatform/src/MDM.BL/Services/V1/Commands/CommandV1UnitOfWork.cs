using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands
{
    public class CommandV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, StandAloneCommandV1Filters>, ICommandV1UnitOfWork
    {
        private readonly Lazy<ICommandV1Service> _svcCommandV1;
        private readonly Lazy<ISwModuleActivationInfoV1Service> _svcSwModuleActivationV1;

        public CommandV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcCommandV1 = new Lazy<ICommandV1Service>(() =>
             {
                 var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();

                 var repoCommands = new CommandV1DbRepository() { UnitOfWork = this };
                 var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = this };
                 var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = this };
                 var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = this };
                 var repoReadings = new ReadingV1DbRepository() { UnitOfWork = this };
                 var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = this };
                 var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = this };
                 var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce) { UnitOfWork = this };

                 var service = new CommandV1Service(repoCommands, repoBufferedCommands, repoTammMobileWorkOrders, repoSwSettings, repoReadings, repoEnelTwoBeatXml, repoStandardHesIntegrationXml, repoTerranovaWorkForce)
                 { UnitOfWork = this };
                 return service;
             });

            _svcSwModuleActivationV1 = new Lazy<ISwModuleActivationInfoV1Service>(() =>
            {
                var repository = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = this };
                var service = new SwModuleActivationInfoV1Service(repository)
                { UnitOfWork = this };
                return service;
            });
        }

        public ICommandV1Service CommandV1Service => _svcCommandV1.Value;

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            CommandV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(StandAloneCommandV1Filters filters)
        {
            CommandV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, StandAloneCommandV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new CommandV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                CommandService = CommandV1Service
            };

            return contentInfo;
        }
    }
}