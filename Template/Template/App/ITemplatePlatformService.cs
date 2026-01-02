using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Template.Data;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface ITemplatePlatformService : ITrnMobilePlatformService
    {
        new ITemplateAppConfiguration Configuration { get; }
    }
}
