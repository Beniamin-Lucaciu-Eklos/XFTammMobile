using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Reports;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmSetting;
using Terranova.WebApi.Reports;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.VirtualServiceConfiguration
{
    public class MdmSettingV1UnitOfWork : ReportV1UnitOfWork<ITrnConstraints, MdmSettingV1Filters>, IMdmSettingV1UnitOfWork
    {
        private readonly Lazy<IMdmSettingV1Service> _svcMdmSetting;

        public MdmSettingV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcMdmSetting = InitializeMdmSettingV1Service();
        }

        public MdmSettingV1UnitOfWork(IMdmUnitOfWork uow)
            : base(uow)
        {
            _svcMdmSetting = InitializeMdmSettingV1Service();
        }

        private Lazy<IMdmSettingV1Service> InitializeMdmSettingV1Service()
        {
            var result = new Lazy<IMdmSettingV1Service>(() =>
            {
                var repo = new MdmSettingV1DbRepository() { UnitOfWork = this };

                var service = new MdmSettingV1Service(repo) { UnitOfWork = this };
                return service;
            });

            return result;
        }

        public IMdmSettingV1Service MdmSettingV1Service => _svcMdmSetting.Value;


        protected override ITrnReportContentInfo GetReportContentInfo(ITrnConstraints constraints, MdmSettingV1Filters filters, TrnReportSettingsV1 settings)
        {
            throw new NotImplementedException();
        }

        protected override void ValidateSearchConstraints(ITrnConstraints constraints)
        {
            //nothing to do here
        }

        protected override void ValidateSearchFilters(MdmSettingV1Filters filters)
        {
            throw new NotImplementedException();
        }
    }
}