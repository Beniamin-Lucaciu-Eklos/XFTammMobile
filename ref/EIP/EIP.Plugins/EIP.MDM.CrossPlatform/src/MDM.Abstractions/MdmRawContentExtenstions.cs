using Newtonsoft.Json;
using System.Dynamic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmRawContentExtenstionsExtensions
    {
        public static WorkOrderContentV1 Normalize(this WorkOrderContentV1 content)
        {
            if (content != null)
                content.Raw = NormalizeStringRawContentV1(content.Raw);

            return content;
        }

        public static StandAloneCommandContentV1 Normalize(this StandAloneCommandContentV1 content)
        {
            if (content != null)
                content.Raw = NormalizeStringRawContentV1(content.Raw);

            return content;
        }

        private static string NormalizeStringRawContentV1(string raw)
        {
            if (!raw.IsNullOrWhiteSpace())
            {
                var jsonSettingsForIgnoreCase = TrnJsonSettings.Legacy
                                                    .With(x => x.DateTimeZoneHandling(DateTimeZoneHandling.RoundtripKind));

                var jsonSettingsForCamelCase = TrnJsonSettings.Default
                                                    .With(x => x.DateTimeZoneHandling(DateTimeZoneHandling.RoundtripKind)
                                                                .DictionaryKeys());

                var adjustedJson = raw.TryDeserializeJson<ExpandoObject>(jsonSettingsForIgnoreCase, null)
                                                .TrySerializeAsJson(jsonSettingsForCamelCase, null);

                raw = adjustedJson;
            }

            return raw;
        }

    }
}
