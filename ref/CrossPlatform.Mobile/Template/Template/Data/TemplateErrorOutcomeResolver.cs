using Terranova.CrossPlatform.Mobile.Core.Data;

namespace Terranova.CrossPlatform.Mobile.Template.Data
{
    public interface ITemplateErrorOutcomeResolver : ITrnMobileErrorOutcomeResolver
    {
    }

    public class TemplateErrorOutcomeResolver : TrnMobileErrorOutcomeResolver, ITemplateErrorOutcomeResolver
    {
    }
}
