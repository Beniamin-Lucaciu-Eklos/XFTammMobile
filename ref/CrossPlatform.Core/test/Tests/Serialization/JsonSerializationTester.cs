using Newtonsoft.Json;
using System;
using System.Dynamic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Tests.Dto;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Serialization
{
    public class JsonSerializationTester
    {
        [Fact]
        public void TestConvertJsonStringToCamelCaseStringByExpando()
        {
            string pascalCaseJson = "{\"Commands\":[{\"Code\":\"MeasurementReprogramming\",\"Raw\":{\"loadProfileReprogramming\":{\"measures\":[\"Active_Energy_Import\"],";
            pascalCaseJson += "\"StartDate\":\"2020-06-16T00:00:00\",\"EndDate\":\"2020-06-17T00:00:00+02:00\"},\"dailyClosureReprogramming\":{\"measures\":[\"Tot_CapReactiveEn_Wit\"],";
            pascalCaseJson += "\"StartDate\":\"2020-06-02T00:00:00\",\"EndDate\":\"2020-06-03T00:00:00\"},\"kind\":[\"LoadProfile\",\"DailyClosure\"]}}],\"NumberOfTokenValidityDays\":0}";

            var deserializedExpando = pascalCaseJson.TryDeserializeJson<ExpandoObject>(TrnJsonSettings.Legacy.With(x =>
                                            x.DateTimeZoneHandling(DateTimeZoneHandling.RoundtripKind)), null);

            var camelCaseJson = deserializedExpando.TrySerializeAsJson
            (
                TrnJsonSettings.Default.With(x => x.DateTimeZoneHandling(DateTimeZoneHandling.RoundtripKind)
                                                    .DictionaryKeys()), null
            );

            Assert.Contains("{\"commands\":[{\"code\":\"MeasurementReprogramming\",\"raw\":{\"", camelCaseJson);
            Assert.Contains("\"startDate\":\"2020-06-16T00:00:00\"", camelCaseJson);
            Assert.Contains("\"startDate\":\"2020-06-02T00:00:00\"", camelCaseJson);
            Assert.Contains("\"endDate\":\"2020-06-17T00:00:00+02:00\"", camelCaseJson);
            Assert.Contains("\"endDate\":\"2020-06-03T00:00:00\"", camelCaseJson);
        }

        [Fact]
        public void TestTrnJsonSettings()
        {
            var father = new FatherDto()
            {
                Id = "id",
                Child = new ChildDto() { Id = "childId" }
            };

            string jsonCamelCase, jsonIgnoreCase;

            var jsonSettingsTerranova = TrnJsonSettings.Default;
            var jsonSettingsNewtonsoft = TrnJsonSettings.Legacy;
            var jsonSettingsTerranovaIdented = TrnJsonSettings.Default.With(x => x.Formatting(Formatting.Indented));
            var jsonSettingsNewtonsoftIdented = TrnJsonSettings.Legacy.With(x => x.Formatting(Formatting.Indented));

            jsonCamelCase = father.SerializeAsJson(jsonSettingsTerranova);
            Assert.Equal("{\"id\":\"id\",\"child\":{\"id\":\"childId\"}}", jsonCamelCase);

            jsonIgnoreCase = father.SerializeAsJson(jsonSettingsNewtonsoft);
            Assert.Equal("{\"Id\":\"id\",\"Details\":null,\"ExcludedChild\":null,\"Child\":{\"Id\":\"childId\",\"Details\":null,\"ExcludedChild\":null,\"Nephew\":null}}", jsonIgnoreCase);

            string jsonCamelCaseIdented = father.SerializeAsJson(jsonSettingsTerranovaIdented);
            Assert.Equal("{\r\n  \"id\": \"id\",\r\n  \"child\": {\r\n    \"id\": \"childId\"\r\n  }\r\n}", jsonCamelCaseIdented);

            string jsonIgnoreCaseIdented = father.SerializeAsJson(jsonSettingsNewtonsoftIdented);
            Assert.Equal("{\r\n  \"Id\": \"id\",\r\n  \"Details\": null,\r\n  \"ExcludedChild\": null,\r\n  \"Child\": {\r\n    \"Id\": \"childId\",\r\n    \"Details\": null,\r\n    \"ExcludedChild\": null,\r\n    \"Nephew\": null\r\n  }\r\n}", jsonIgnoreCaseIdented);
        }

        [Fact]
        public void TestLocalDateTimeJsonDeserialize()
        {
            var jsonSettings = TrnJsonSettings.Legacy;

            string command1 = "{\"Code\":\"Totalizers\",\"Criteria\":\"Equal\",\"Day\":\"2019-08-31T22:00:00.000Z\"}";

            SampleDto sampleDto1 = command1.DeserializeJson<SampleDto>(jsonSettings);

            SampleDto sampleDto2 = JsonConvert.DeserializeObject<SampleDto>(command1, new JsonSerializerSettings()
            {
                DateTimeZoneHandling = DateTimeZoneHandling.Local
            });

            string command2 = "{\"Code\":\"Totalizers\",\"Criteria\":2,\"FromPeriod\":null,\"ToPeriod\":null,\"Day\":\"2019-09-01T00:00:00\"}";

            SampleDto sampleDto3 = command2.DeserializeJson<SampleDto>(jsonSettings);

            Assert.False(sampleDto1.Day.Value == sampleDto2.Day.Value);
            Assert.False(sampleDto1.Day.Value == sampleDto3.Day.Value);
        }

        [Fact]
        public void TestTimeSpanJsonDeserialize()
        {
            Action<SampleDto, TrnJsonSettings, string, Func<SampleDto, bool>> validateResult = (dto, settings, expectedSubstring, expectedCondition) =>
            {
                string json = dto.SerializeAsJson(settings);

                Assert.Contains(expectedSubstring, json);

                SampleDto deserializedDto = json.DeserializeJson<SampleDto>(settings);

                Assert.True(expectedCondition(deserializedDto));
            };

            SampleDto sampleDto = new()
            {
                Duration = new TimeSpan(0, 2, 3, 4, 789)
            };

            TrnJsonSettings jsonSettings;

            jsonSettings = TrnJsonSettings.Legacy;
            validateResult(sampleDto, jsonSettings, "\"02:03:04.7890000\"", d => d.Duration == sampleDto.Duration);

            jsonSettings = TrnJsonSettings.Default;
            validateResult(sampleDto, jsonSettings, "\"02:03:04.7890000\"", d => d.Duration == sampleDto.Duration);

            jsonSettings.With(b => b.TimeSpanFormatString(TrnJsonTimeSpanConverter.DefaultNewtonsoftTimeSpanFormatString));
            validateResult(sampleDto, jsonSettings, "\"02:03:04.7890000\"", d => d.Duration == sampleDto.Duration);

            jsonSettings.With(b => b.TimeSpanFormatString(@"hh\:mm\:ss"));
            validateResult(sampleDto, jsonSettings, "\"02:03:04\"", d => (sampleDto.Duration - d.Duration) == TimeSpan.FromMilliseconds(789));

            jsonSettings.With(b => b.TimeSpanFormatString(@"hh\:mm\:ss\.fff"));
            validateResult(sampleDto, jsonSettings, "\"02:03:04.789\"", d => d.Duration == sampleDto.Duration);
        }
    }
}