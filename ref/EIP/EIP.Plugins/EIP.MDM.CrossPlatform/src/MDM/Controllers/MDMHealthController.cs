using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using Terranova.EIP.Model.Health;
using Terranova.EIP.Model.WebApi;

namespace Terranova.EIP.Plugin.MDM.Controllers
{
    [EIPRouteHealth(PluginSettings.TAMMPluginCode)]
    public class MDMHealthController : HealthControllerBase
    {
        public MDMHealthController(IEnumerable<IHealthCheckRegistration> healthCheckRegistrations)
            : base(healthCheckRegistrations)
        {
        }

        [Route]
        [HttpGet]
        public override Task<HealthReport> CheckAsync(CancellationToken token) => base.CheckAsync(token);

        [Route("name/{name}")]
        [HttpGet]
        public override Task<HealthReport> CheckByNameAsync(string name, CancellationToken token) => base.CheckByNameAsync(name, token);

        [Route("tag/{tag}")]
        [HttpGet]
        public override Task<HealthReport> CheckByTagAsync(string tag, CancellationToken token) => base.CheckByTagAsync(tag, token);
    }
}