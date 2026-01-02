using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour
{
    public interface IQuarterHourLoadProfileV1MdmMRepository : IMdmRepository<IMdmUnitOfWork>
    {
        Task<TrnHttpClientOutcome<OutcomeImportDailyReading>> SendQuarterHourLoadProfilesAsync(string urlApi,
                                                                                                string modeApi,
                                                                                                string token,
                                                                                                List<InternalQuarterHourLoadProfileV1> quarterHourLoadProfiles,
                                                                                                CancellationToken cancellationToken);

        Task<TrnHttpClientOutcome<OutcomeImportReading>> SendTotalizersAsync(string urlApi,
                                                                                string modeM,
                                                                                string token,
                                                                                List<ReadingData> totalizerItems,
                                                                                CancellationToken cancellationToken);
    }
}
