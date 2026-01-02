using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings
{
    public class AlarmSettingsV1UnitOfWork : MdmV1UnitOfWork, IAlarmSettingsV1UnitOfWork
    {
        private readonly Lazy<IAlarmSettingsV1Service> _svcAlarmSettingsV1;

        public AlarmSettingsV1UnitOfWork(IMdmContext context)
            : base(context)
        {
            _svcAlarmSettingsV1 = BuildService();
        }

        public AlarmSettingsV1UnitOfWork(IMdmUnitOfWork parent)
            : base(parent)
        {
            _svcAlarmSettingsV1 = BuildService();
        }

        public IAlarmSettingsV1Service AlarmSettingsV1Service => _svcAlarmSettingsV1.Value;

        private Lazy<IAlarmSettingsV1Service> BuildService()
        {
            return new Lazy<IAlarmSettingsV1Service>(() =>
            {
                var service = new AlarmSettingsV1Service() { UnitOfWork = this };
                return service;
            });
        }
    }
}