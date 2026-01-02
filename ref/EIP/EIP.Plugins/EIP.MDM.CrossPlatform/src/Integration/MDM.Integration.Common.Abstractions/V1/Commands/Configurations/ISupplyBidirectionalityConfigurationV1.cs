namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Configurations
{
    public interface ISupplyBidirectionalityConfigurationV1
    {
        bool? BidirectionalSupply { get; set; }

        bool? CurrentBidirectionalSupply { get; set; }
    }

    public static class SupplyBidirectionalityConfigurationExtensions
    {
        public static bool IsChanged(this ISupplyBidirectionalityConfigurationV1 conf)
        {
            if (conf is null)
                return false;


            return (conf.CurrentBidirectionalSupply.HasValue && !conf.BidirectionalSupply.HasValue) ||
                 (!conf.CurrentBidirectionalSupply.HasValue && conf.BidirectionalSupply.HasValue) ||
                  (conf.CurrentBidirectionalSupply.HasValue && conf.BidirectionalSupply.HasValue && conf.CurrentBidirectionalSupply.Value != conf.BidirectionalSupply.Value);
        }
    }
}
