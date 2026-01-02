using Xamarin.Forms;

namespace Terranova.CrossPlatform.Mobile.Core.Effects
{
    public class TooltipEffect : RoutingEffect
    {
        public static readonly string EffectId = $"{Constants.EffectsGroupName}.{nameof(TooltipEffect)}";

        public TooltipEffect()
            : base(EffectId)
        {
        }
    }
}
