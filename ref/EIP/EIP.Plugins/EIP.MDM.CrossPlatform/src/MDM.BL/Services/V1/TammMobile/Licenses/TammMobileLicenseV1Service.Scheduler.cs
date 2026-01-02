using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.Licenses
{
    public partial class TammMobileLicenseV1Service
    {
        public async Task LicenseManagerAsync(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            const string logPrefix = "TammMobileLicenseManager";

            UnitOfWork.Logger.WriteInfo($"{logPrefix}: START Scheduler Instance");

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                        Task.FromResult(_repoTammMobileLicense.UpdateExpiredLicenses(maxItems)), cancellationToken)
                .ConfigureAwait(false);

            var companies = UnitOfWork.Framework.SearchForCompaniesWithModuleEnabled(MdmSwSettingConstants.ModuleCodeForTammMobileBasicModule, new TrnSearchSettingsV1());
            if (companies != null && companies.Count > 0)
            {
                foreach (var company in companies)
                {
                    var tammMobileSettings = UnitOfWork.TammMobile.Setting.Load(company.Id, null);
                    uint numberOfExpiredLicenseTolleranceDays = tammMobileSettings?.NumberOfExpiredLicenseTolleranceDays ?? 0;

                    await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, (maxItems, ct) =>
                                Task.FromResult(_repoTammMobileLicense.ReleaseExpiredLicenses(company.Id, numberOfExpiredLicenseTolleranceDays, maxItems)), cancellationToken)
                        .ConfigureAwait(false);
                }
            }

            UnitOfWork.Logger.WriteInfo($"{logPrefix}: END Scheduler Instance");
        }
    }
}
