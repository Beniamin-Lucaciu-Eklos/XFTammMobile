using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Web;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Tests.Tool.Testers
{
    public static class HesTester
    {
        public static async Task<TrnHttpClientOutcome<List<TrnDataItemOutcome<CommandInfoV1>>>> UpdateTammAmrCommandsV1Async(PerformOptions options)
        {
            var loginOutcome = await AuthTester.ThrowIfNotLoginAsApplicationAsync(options);

            TrnQueryStringBuilder qsb = new TrnQueryStringBuilder();
            qsb.AddQuery("settings.ResultKind", "Failed");
            qsb.AddQuery("settings.DataItemIncluded", "false");

            var relativeUrl = $"api/mdm/v1/hes/tammamr/commands/dataset?{qsb}";

            List<TammHesCommandActionRequestV1> items = new List<TammHesCommandActionRequestV1>();

            items.Add(new TammHesCommandActionRequestV1
            {
                ExternalId = "ed413bad-19e8-4e98-ac76-203a5e0e3a4e",
                Status = MdmCommandRequestedStatus.Failed,
                ExecutionDate = new DateTime(2021, 08, 04)
            });

            return await TestHelper.PerformJsonPatchAsync<List<TammHesCommandActionRequestV1>, List<TrnDataItemOutcome<CommandInfoV1>>>(items, relativeUrl, loginOutcome.Outcome.Data.Token, options).ConfigureAwait(false);
        }
    }
}
