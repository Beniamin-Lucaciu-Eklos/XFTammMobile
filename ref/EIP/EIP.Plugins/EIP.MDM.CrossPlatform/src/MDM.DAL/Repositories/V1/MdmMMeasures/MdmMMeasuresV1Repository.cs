using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDMM.Domain.V1;
using Terranova.WebApi.Controllers;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures
{
    public class MdmMMeasuresV1Repository : MdmV1Repository<IMdmUnitOfWork>, IQuarterHourLoadProfileV1MdmMRepository
    {
        private const string RoutePrefix = "api/MDMM/v1/Finalization";
        private readonly ITerranovaReadingsV1WebApiClient _webApiClient;

        public MdmMMeasuresV1Repository(ITerranovaReadingsV1WebApiClient webApiClient)
        {
            _webApiClient = webApiClient;
        }

        

        public async Task<TrnHttpClientOutcome<OutcomeImportDailyReading>> SendQuarterHourLoadProfilesAsync(string urlApi,
                                                                                    string modeApi,
                                                                                    string token,
                                                                                    List<InternalQuarterHourLoadProfileV1> quarterHourLoadProfiles,
                                                                                    CancellationToken cancellationToken)
        {
            Dictionary<string, List<InternalQuarterHourLoadProfileV1>> itemsByDayAndSupplyPointCode = BuildDictionayByDayAndSupplyPointCode(quarterHourLoadProfiles);

            var items = BuilDailyReadingsDataAndOutcome(itemsByDayAndSupplyPointCode);

            var dailyReadingsData = items.Item1;

            var outcome = await _webApiClient.ExecutePostToImportDailyReadingAsync(urlApi, modeApi, token, dailyReadingsData, cancellationToken, UnitOfWork);
            return outcome;
        }

        private Dictionary<string, List<InternalQuarterHourLoadProfileV1>> BuildDictionayByDayAndSupplyPointCode(List<InternalQuarterHourLoadProfileV1> quarterHourLoadProfiles)
        {
            var items = new Dictionary<string, List<InternalQuarterHourLoadProfileV1>>();

            foreach (var quarterHourLoadProfile in quarterHourLoadProfiles)
            {
                var key = $"{quarterHourLoadProfile.SupplyPointCode};{quarterHourLoadProfile.Timestamp.GetDbValue(StringDateMode.yyyyMMddHHmm)}";

                if (items.ContainsKey(key))
                    items[key].Add(quarterHourLoadProfile);
                else
                    items.Add(key, new List<InternalQuarterHourLoadProfileV1>() { quarterHourLoadProfile });
            }

            return items;
        }

        public virtual async Task<TrnHttpClientOutcome<OutcomeImportReading>> SendTotalizersAsync(string urlApi, string modeApi, string token,
                                                                                            List<ReadingData> totalizerItems, CancellationToken cancellationToken)
        {
            string url = $"{RoutePrefix}/ImportReading";

            using (var client = BuildWebApiClient(urlApi, modeApi, token))
            {
                UnitOfWork.Logger.WriteInfo($"Sending to {client.BaseAddress}{url}: [{Environment.NewLine}{totalizerItems.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}{Environment.NewLine}]");

                //DISPOSING TO BE TESTED SendTotalizersAsync
                var outcome = await client.PerformPostAsync<List<ReadingData>, OutcomeImportReading>(url, totalizerItems, cancellationToken)
                                    .ConfigureAwait(false);
                return outcome;
            }
        }

        private TrnJsonHttpClient BuildWebApiClient(string urlApi, string modeApi, string token)
        {
            var client = new TrnJsonHttpClient(new Uri(urlApi));
            client.DefaultRequestHeaders.Add(ControllersHelper.EIPModeHeaderName, modeApi);
            client.DefaultRequestHeaders.Add(ControllersHelper.TokenHeaderName, token);

            return client;
        }

        private List<DailyReadingData> BuilDailyReadingsData(List<InternalQuarterHourLoadProfileV1> quarterHourLoadProfiles)
        {
            var dailyReadingsData = new List<DailyReadingData>();

            dailyReadingsData = MdmMMeasuresV1MappingHelper.MapDailyReadingsData(quarterHourLoadProfiles, UnitOfWork.Context);

            return dailyReadingsData;
        }

        private Tuple<List<DailyReadingData>, Dictionary<DateTime, List<string>>> BuilDailyReadingsDataAndOutcome(Dictionary<string, List<InternalQuarterHourLoadProfileV1>> quarterHourLoadProfiles)
        {
            var dailyReadingsData = new List<DailyReadingData>();
            var meterKeysByDate = new Dictionary<DateTime, List<string>>();

            foreach (var item in quarterHourLoadProfiles)
            {
                try
                {
                    meterKeysByDate = BuildUpdatedOutcome(item.Value.First(), meterKeysByDate);

                    var dailyReadingsByCode = MdmMMeasuresV1MappingHelper.MapDailyReadingsData(item.Value, UnitOfWork.Context);
                    dailyReadingsData = dailyReadingsData.Concat(dailyReadingsByCode).ToList();
                }
                catch (OperationCanceledException opEx)
                {
                    UnitOfWork.Logger.WriteError($"Key:{item.Key} => {opEx.Message}");
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                }
            }

            return new Tuple<List<DailyReadingData>, Dictionary<DateTime, List<string>>>(dailyReadingsData, meterKeysByDate);
        }

        private Dictionary<DateTime, List<string>> BuildUpdatedOutcome(InternalQuarterHourLoadProfileV1 quarterHour, Dictionary<DateTime, List<string>> outcome)
        {
            var deviceInternalKey = quarterHour.DeviceInternalKey;
            var timestamp = quarterHour.Timestamp.Date;

            if (outcome.ContainsKey(timestamp) && !outcome[timestamp].Contains(deviceInternalKey))
                outcome[timestamp].Add(deviceInternalKey);
            else if (!outcome.ContainsKey(timestamp))
                outcome.Add(timestamp, new List<string> { deviceInternalKey });

            return outcome;
        }
    }
}