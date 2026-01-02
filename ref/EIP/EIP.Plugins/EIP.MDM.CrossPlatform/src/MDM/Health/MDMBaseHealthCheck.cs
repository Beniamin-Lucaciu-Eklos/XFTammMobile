using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Model.Health;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.App;

namespace Terranova.EIP.Plugin.MDM.Health
{
    public abstract class MDMBaseHealthCheck : IMDMBaseHealthCheck
    {
        public abstract string HealthName { get; }
        public abstract string[] TagList { get; }

        public abstract string HealthServiceKey { get; }

        public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default(CancellationToken))
        {
            try
            {
                var idn = Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0];
                IMdmContext mdmContext = MdmApplication.Current.ContextFactory.Create(idn);
                var unitOfWork = DependencyResolverV1.GetMdmV1UnitOfWork(mdmContext);

                bool healthStatus = unitOfWork.Health.HealthInfo.IsHealthOk(HealthServiceKey);

                if (healthStatus)
                    return Task.FromResult(HealthCheckResult.Healthy());
                else
                    return Task.FromResult(HealthCheckResult.Unhealthy());
            }
            catch (Exception ex)
            {
                return Task.FromResult(new HealthCheckResult(status: context.Registration.FailureStatus, exception: ex));
            }
        }
    }
}