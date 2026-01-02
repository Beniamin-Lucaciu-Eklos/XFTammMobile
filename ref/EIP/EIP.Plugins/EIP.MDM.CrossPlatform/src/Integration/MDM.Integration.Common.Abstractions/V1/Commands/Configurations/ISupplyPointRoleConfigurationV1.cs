namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Configurations
{
    public interface ISupplyPointRoleConfigurationV1
    {
        MdmPhysicalDeliveryPointsCategory? SupplyPointRole { get; set; }

        MdmPhysicalDeliveryPointsCategory? CurrentSupplyPointRole { get; set; }
    }

    public static class SupplyPointRoleConfigurationExtensions
    {
        public static bool IsChanged(this ISupplyPointRoleConfigurationV1 conf)
        {
            if (conf == null)
                return false;


            return (conf.CurrentSupplyPointRole.HasValue && !conf.SupplyPointRole.HasValue) ||
                 (!conf.CurrentSupplyPointRole.HasValue && conf.SupplyPointRole.HasValue) ||
                  (conf.CurrentSupplyPointRole.HasValue && conf.SupplyPointRole.HasValue && conf.CurrentSupplyPointRole.Value != conf.SupplyPointRole.Value);
        }
    }
}
