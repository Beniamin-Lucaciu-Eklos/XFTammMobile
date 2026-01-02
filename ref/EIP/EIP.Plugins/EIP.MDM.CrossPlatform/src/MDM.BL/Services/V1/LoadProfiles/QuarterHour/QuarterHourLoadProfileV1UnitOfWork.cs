using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour
{
    public class QuarterHourLoadProfileV1UnitOfWork : ReportV1UnitOfWork<QuarterHourlyLoadProfileV1Constraints, QuarterHourlyLoadProfileV1Filters>, IQuarterHourLoadProfileV1UnitOfWork
    {
        private readonly Lazy<IQuarterHourLoadProfileV1Service> _svcQuarterHourLoadProfileV1;
        private readonly Lazy<ISwModuleActivationInfoV1Service> _svcSwModuleActivationV1;
        private Lazy<IAlarmSettingsV1Service> _svcAlarmSettings;

        private IAlarmSettingsV1Service AlarmSettingsV1Service => _svcAlarmSettings.Value;

        public QuarterHourLoadProfileV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcQuarterHourLoadProfileV1 = InitializeLoadProfileService();
            _svcSwModuleActivationV1 = InitializeSwModuleActivationService();
            _svcAlarmSettings = BuildAlarmSettingsService();
        }

        public QuarterHourLoadProfileV1UnitOfWork(IMdmUnitOfWork uow) 
            : base(uow)
        {
            _svcQuarterHourLoadProfileV1 = InitializeLoadProfileService();
            _svcSwModuleActivationV1 = InitializeSwModuleActivationService();
            _svcAlarmSettings = BuildAlarmSettingsService();
        }

        public IQuarterHourLoadProfileV1Service QuarterHourLoadProfileV1Service => _svcQuarterHourLoadProfileV1.Value;

        protected override void ValidateSearchConstraints(QuarterHourlyLoadProfileV1Constraints constraints)
        {
            QuarterHourLoadProfileV1Service.ValidateSearchConstraints(constraints);
        }

        protected override void ValidateSearchFilters(QuarterHourlyLoadProfileV1Filters filters)
        {
            QuarterHourLoadProfileV1Service.ValidateSearchFilters(filters);
        }

        protected override ITrnReportContentInfo GetReportContentInfo(QuarterHourlyLoadProfileV1Constraints constraints, QuarterHourlyLoadProfileV1Filters filters, TrnReportSettingsV1 settings)
        {
            var contentInfo = new QuarterHourLoadProfileV1ReportContentInfo()
            {
                Settings = settings,
                Constraints = constraints,
                Filters = filters,
                QuarterHourLoadProfileService = QuarterHourLoadProfileV1Service
            };

            return contentInfo;
        }

        public List<CompanyMainInfoV1> SearchForCompaniesWithModuleEnabled(string moduleCode)
        {
            List<CompanyMainInfoV1> items = _svcSwModuleActivationV1.Value.SearchForCompaniesWithModuleEnabled(moduleCode, new TrnSearchSettingsV1());
            return items;
        }

        public async Task WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            var measurementAlarmSettings = GetCompaniesMeasurementAlarmSettings(Encryptor);
            measurementAlarmSettings.LoadIfNecessary(AlarmSettingsV1Service);

            await QuarterHourLoadProfileV1Service.WorkFlowElaboratedManager_PerformFinalizeProcessedItemsAsync(maxItemsPerIteration, maxIterations, measurementAlarmSettings, cancellationToken).ConfigureAwait(false);
        }

        private Lazy<IAlarmSettingsV1Service> BuildAlarmSettingsService()
        {
            return new Lazy<IAlarmSettingsV1Service>(() => new AlarmSettingsV1Service() { UnitOfWork = this });
        }

        private Lazy<IQuarterHourLoadProfileV1Service> InitializeLoadProfileService()
        {
            var svcLoadProfile = new Lazy<IQuarterHourLoadProfileV1Service>(() =>
            {
                var repository = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = this };
                var repositoryBuf = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = this };
                var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                var repositoryMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = this };
                var repositoryExport = new QuarterHourLoadProfileExportV1DbRepository() { UnitOfWork = this };
                var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = this };
                var service = new QuarterHourLoadProfileV1Service(repository, repositoryBuf, repositoryMdmM, repositoryExport, repoCompanySettings)
                { UnitOfWork = this };
                return service;
            });

            return svcLoadProfile;
        }

        private Lazy<ISwModuleActivationInfoV1Service> InitializeSwModuleActivationService()
        {
            var swModuleActivationService = new Lazy<ISwModuleActivationInfoV1Service>(() =>
            {
                var repository = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = this };
                var service = new SwModuleActivationInfoV1Service(repository) { UnitOfWork = this };
                return service;
            });

            return swModuleActivationService;
        }

        private MeasurementAlarmSettingsHelperV1 GetCompaniesMeasurementAlarmSettings(ITrnTextEncryptor encryptor)
        {
            var result = new MeasurementAlarmSettingsHelperV1(
                            () => Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadMeasurementAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, encryptor).IDN);
            return result;
        }
    }
}