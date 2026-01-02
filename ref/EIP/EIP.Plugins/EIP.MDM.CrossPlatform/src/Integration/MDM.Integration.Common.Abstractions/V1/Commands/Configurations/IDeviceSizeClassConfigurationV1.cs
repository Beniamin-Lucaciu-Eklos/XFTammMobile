namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Configurations
{
    public interface IDeviceSizeClassConfigurationV1
    {
        MdmExternalSizeClassKind? DeviceSizeClass { get; set; }

        MdmExternalSizeClassKind? CurrentDeviceSizeClass { get; set; }
    }

    public static class DeviceSizeClassConfigurationExtensions
    {
        public static bool IsChanged(this IDeviceSizeClassConfigurationV1 conf)
        {
            if (conf == null)
                return false;


            return (conf.CurrentDeviceSizeClass.HasValue && !conf.DeviceSizeClass.HasValue) ||
                 (!conf.CurrentDeviceSizeClass.HasValue && conf.DeviceSizeClass.HasValue) ||
                  (conf.CurrentDeviceSizeClass.HasValue && conf.DeviceSizeClass.HasValue && conf.CurrentDeviceSizeClass.Value != conf.DeviceSizeClass.Value);
        }
    }
}
