namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Configurations
{
    public interface IMeasurementReprogrammingElectricConfigurationV1 : ISupplyBidirectionalityConfigurationV1, ISupplyPointRoleConfigurationV1, IDeviceSizeClassConfigurationV1, IEngagedPowerConfigurationV1, IAvailablePowerConfigurationV1
    {
    }

    public static class MeasurementProgrammingElectricConfigurationExtensions
    {
        public static bool IsChanged(this IMeasurementReprogrammingElectricConfigurationV1 conf)
        {
            if (conf == null)
                return false;

            var supplyBidirConf = (ISupplyBidirectionalityConfigurationV1) conf;
            var supplyPointRoleConf = (ISupplyPointRoleConfigurationV1)conf;
            var deviceSizeClassConf = (IDeviceSizeClassConfigurationV1)conf;
            var engagedPowerConf = (IEngagedPowerConfigurationV1)conf;
            var availablePowerConf = (IAvailablePowerConfigurationV1)conf;

            return supplyBidirConf.IsChanged() || 
                supplyPointRoleConf.IsChanged() || 
                deviceSizeClassConf.IsChanged() || 
                engagedPowerConf.IsChanged() || 
                availablePowerConf.IsChanged();
        }

        public static uint? GetReferenceEngagedPower(this IMeasurementReprogrammingElectricConfigurationV1 conf)
        {
            return conf?.EngagedPowerT1;
        }

        public static uint? GetReferenceAvailablePower(this IMeasurementReprogrammingElectricConfigurationV1 conf)
        {
            return conf?.AvailablePowerT1;
        }
    }
}
