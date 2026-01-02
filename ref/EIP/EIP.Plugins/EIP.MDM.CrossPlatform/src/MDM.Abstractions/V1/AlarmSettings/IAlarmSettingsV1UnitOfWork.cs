using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    public interface IAlarmSettingsV1UnitOfWork : IMdmUnitOfWork
    {
        IAlarmSettingsV1Service AlarmSettingsV1Service { get; }
    }
}
