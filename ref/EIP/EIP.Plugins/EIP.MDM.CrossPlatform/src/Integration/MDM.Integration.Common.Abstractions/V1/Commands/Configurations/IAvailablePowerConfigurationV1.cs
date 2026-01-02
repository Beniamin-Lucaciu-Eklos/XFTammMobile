namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Configurations
{
    public interface IAvailablePowerConfigurationV1
    {
        uint? AvailablePowerT1 { get; set; }

        uint? AvailablePowerT2 { get; set; }

        uint? AvailablePowerT3 { get; set; }

        uint? AvailablePowerT4 { get; set; }

        uint? AvailablePowerT5 { get; set; }

        uint? AvailablePowerT6 { get; set; }

        uint? CurrentAvailablePowerT1 { get; set; }

        uint? CurrentAvailablePowerT2 { get; set; }

        uint? CurrentAvailablePowerT3 { get; set; }

        uint? CurrentAvailablePowerT4 { get; set; }

        uint? CurrentAvailablePowerT5 { get; set; }

        uint? CurrentAvailablePowerT6 { get; set; }
    }

    public static class AvailablePowerConfigurationExtensions
    {
        public static bool IsChanged(this IAvailablePowerConfigurationV1 conf)
        {
            if (conf == null)
                return false;


            return (conf.CurrentAvailablePowerT1.HasValue && !conf.AvailablePowerT1.HasValue) ||
                 (!conf.CurrentAvailablePowerT1.HasValue && conf.AvailablePowerT1.HasValue) ||
                  (conf.CurrentAvailablePowerT1.HasValue && conf.AvailablePowerT1.HasValue && conf.CurrentAvailablePowerT1.Value != conf.AvailablePowerT1.Value) ||
                  (conf.CurrentAvailablePowerT2.HasValue && !conf.AvailablePowerT2.HasValue) ||
                 (!conf.CurrentAvailablePowerT2.HasValue && conf.AvailablePowerT2.HasValue) ||
                  (conf.CurrentAvailablePowerT2.HasValue && conf.AvailablePowerT2.HasValue && conf.CurrentAvailablePowerT2.Value != conf.AvailablePowerT2.Value) ||
                  (conf.CurrentAvailablePowerT3.HasValue && !conf.AvailablePowerT3.HasValue) ||
                 (!conf.CurrentAvailablePowerT3.HasValue && conf.AvailablePowerT3.HasValue) ||
                  (conf.CurrentAvailablePowerT3.HasValue && conf.AvailablePowerT3.HasValue && conf.CurrentAvailablePowerT3.Value != conf.AvailablePowerT3.Value) ||
                  (conf.CurrentAvailablePowerT4.HasValue && !conf.AvailablePowerT4.HasValue) ||
                 (!conf.CurrentAvailablePowerT4.HasValue && conf.AvailablePowerT4.HasValue) ||
                  (conf.CurrentAvailablePowerT4.HasValue && conf.AvailablePowerT4.HasValue && conf.CurrentAvailablePowerT4.Value != conf.AvailablePowerT4.Value) ||
                  (conf.CurrentAvailablePowerT5.HasValue && !conf.AvailablePowerT5.HasValue) ||
                 (!conf.CurrentAvailablePowerT5.HasValue && conf.AvailablePowerT5.HasValue) ||
                  (conf.CurrentAvailablePowerT5.HasValue && conf.AvailablePowerT5.HasValue && conf.CurrentAvailablePowerT5.Value != conf.AvailablePowerT5.Value) ||
                  (conf.CurrentAvailablePowerT6.HasValue && !conf.AvailablePowerT6.HasValue) ||
                 (!conf.CurrentAvailablePowerT6.HasValue && conf.AvailablePowerT6.HasValue) ||
                  (conf.CurrentAvailablePowerT6.HasValue && conf.AvailablePowerT6.HasValue && conf.CurrentAvailablePowerT6.Value != conf.AvailablePowerT6.Value);
        }
    }
}
