using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions.Services;

namespace SACObjects.Abstractions
{
    //TODO [SAC_SHARED] to be registered
    public static class SacObjectsDIExtensions
    {
        public static IDateTimeService GetDateTimeService(this ISacApplication application) => application.Services.GetRequiredService<IDateTimeService>();
    }
}
