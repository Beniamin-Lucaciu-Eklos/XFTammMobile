using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmCoreServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        IMdmSwSettingsServices Settings { get; }
        IMdmFrameworkServices Framework { get; }
        IMdmDeviceDiagnosticServices DeviceDiagnostic { get; }
        IMdmMasterfilesServices Masterfiles { get; }
        IMdmNotificationServices Notifications { get; }
        IMdmAccountNotificationServices AccountNotification { get; }
        IMdmSupplyPointInformationsServices SupplyPointInformations { get; }
        ITammMobileServices TammMobile { get; }
        IMdmTelemanagementServices Telemanagement { get; }
        IRetiEnergiaServices RetiEnergia { get; }
        IMdmCommunicationsTracesServices CommunicationsTraces { get; }
    }
}
