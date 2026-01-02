namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Configurations
{
    public interface IEngagedPowerConfigurationV1
    {
        uint? EngagedPowerT1 { get; set; }

        uint? EngagedPowerT2 { get; set; }

        uint? EngagedPowerT3 { get; set; }

        uint? EngagedPowerT4 { get; set; }

        uint? EngagedPowerT5 { get; set; }

        uint? EngagedPowerT6 { get; set; }

        uint? CurrentEngagedPowerT1 { get; set; }

        uint? CurrentEngagedPowerT2 { get; set; }

        uint? CurrentEngagedPowerT3 { get; set; }

        uint? CurrentEngagedPowerT4 { get; set; }

        uint? CurrentEngagedPowerT5 { get; set; }

        uint? CurrentEngagedPowerT6 { get; set; }
    }

    public static class EngagedPowerConfigurationExtensions
    {
        public static bool IsChanged(this IEngagedPowerConfigurationV1 conf)
        {
            if (conf == null)
                return false;


            return (conf.CurrentEngagedPowerT1.HasValue && !conf.EngagedPowerT1.HasValue) ||
                 (!conf.CurrentEngagedPowerT1.HasValue && conf.EngagedPowerT1.HasValue) ||
                  (conf.CurrentEngagedPowerT1.HasValue && conf.EngagedPowerT1.HasValue && conf.CurrentEngagedPowerT1.Value != conf.EngagedPowerT1.Value) ||
                  (conf.CurrentEngagedPowerT2.HasValue && !conf.EngagedPowerT2.HasValue) ||
                 (!conf.CurrentEngagedPowerT2.HasValue && conf.EngagedPowerT2.HasValue) ||
                  (conf.CurrentEngagedPowerT2.HasValue && conf.EngagedPowerT2.HasValue && conf.CurrentEngagedPowerT2.Value != conf.EngagedPowerT2.Value) ||
                  (conf.CurrentEngagedPowerT3.HasValue && !conf.EngagedPowerT3.HasValue) ||
                 (!conf.CurrentEngagedPowerT3.HasValue && conf.EngagedPowerT3.HasValue) ||
                  (conf.CurrentEngagedPowerT3.HasValue && conf.EngagedPowerT3.HasValue && conf.CurrentEngagedPowerT3.Value != conf.EngagedPowerT3.Value) ||
                  (conf.CurrentEngagedPowerT4.HasValue && !conf.EngagedPowerT4.HasValue) ||
                 (!conf.CurrentEngagedPowerT4.HasValue && conf.EngagedPowerT4.HasValue) ||
                  (conf.CurrentEngagedPowerT4.HasValue && conf.EngagedPowerT4.HasValue && conf.CurrentEngagedPowerT4.Value != conf.EngagedPowerT4.Value) ||
                  (conf.CurrentEngagedPowerT5.HasValue && !conf.EngagedPowerT5.HasValue) ||
                 (!conf.CurrentEngagedPowerT5.HasValue && conf.EngagedPowerT5.HasValue) ||
                  (conf.CurrentEngagedPowerT5.HasValue && conf.EngagedPowerT5.HasValue && conf.CurrentEngagedPowerT5.Value != conf.EngagedPowerT5.Value) ||
                  (conf.CurrentEngagedPowerT6.HasValue && !conf.EngagedPowerT6.HasValue) ||
                 (!conf.CurrentEngagedPowerT6.HasValue && conf.EngagedPowerT6.HasValue) ||
                  (conf.CurrentEngagedPowerT6.HasValue && conf.EngagedPowerT6.HasValue && conf.CurrentEngagedPowerT6.Value != conf.EngagedPowerT6.Value);
        }
    }
}
