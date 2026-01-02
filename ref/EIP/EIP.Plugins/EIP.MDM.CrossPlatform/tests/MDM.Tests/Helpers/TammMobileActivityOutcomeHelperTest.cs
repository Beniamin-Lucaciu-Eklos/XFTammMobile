using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.Helpers
{
    [Collection(NonParallelCollection)]
    public class TammMobileActivityOutcomeHelperTest : MdmNonParallelTester
    {
        [Fact]
        public void ConvertQuarterHourSamplesCompactToInternalQuarterHourLoadProfileRawDataV1_ValidJson_ReturnsCorrectList()
        {
            string jsonString = GenerateJsonString();
            var dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonString);

            var result = TammMobileActivityOutcomeV1Helper.ConvertQuarterHourSamplesCompactToInternalQuarterHourLoadProfileRawDataV1(dictionary);

            Assert.Equal(28 * 6, result.Count);

            Assert.Equal(28, result.Count(x => x.PhysicalQuantity == Abstractions.V1.LoadProfiles.MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import));
            Assert.Equal(28, result.Count(x => x.PhysicalQuantity == Abstractions.V1.LoadProfiles.MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export));
            Assert.Equal(28, result.Count(x => x.PhysicalQuantity == Abstractions.V1.LoadProfiles.MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import));
            Assert.Equal(28, result.Count(x => x.PhysicalQuantity == Abstractions.V1.LoadProfiles.MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export));
            Assert.Equal(28, result.Count(x => x.PhysicalQuantity == Abstractions.V1.LoadProfiles.MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import));
            Assert.Equal(28, result.Count(x => x.PhysicalQuantity == Abstractions.V1.LoadProfiles.MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export));

            foreach (var qhlp in result)
            {
                Assert.True(qhlp.Values.Length == 100);
                Assert.True(qhlp.Checks.Length == 100);

                for (int i = 0; i < qhlp.Values.Length; i++)
                {
                    if (i >= 96)
                    {
                        Assert.Null(qhlp.Values[i]);
                        Assert.Equal(Abstractions.V1.LoadProfiles.MdmLoadProfileValidityRawData.Null, qhlp.Checks[i]);
                    }
                    else
                    {
                        Assert.NotNull(qhlp.Values[i]);
                        Assert.InRange(qhlp.Values[i].Value, 1, 16000);
                        Assert.NotEqual(Abstractions.V1.LoadProfiles.MdmLoadProfileValidityRawData.Null, qhlp.Checks[i]);
                    }
                }
            }
        }

        private static string GenerateJsonString()
        {
            var random = new Random();
            var json = new JObject();

            for (int day = 1; day <= 28; day++)
            {
                var date = $"2025-03-{day:00}";
                var dayArray = new JArray();

                for (int measureType = 0; measureType < 6; measureType++)
                {
                    var measureArray = new JArray();
                    measureArray.Add(measureType);

                    var samplesArray = new JArray();
                    int length = 96 * 2;

                    for (int i = 0; i < length; i++)
                    {
                        if (i % 2 == 0)
                        {
                            double val = (random.NextDouble() * 15000) + 1;
                            samplesArray.Add(val);
                        }
                        else
                        {
                            samplesArray.Add(random.Next(1, 5));
                        }
                    }


                    for (int i = 96 * 2; i < 200; i++)
                    {
                        if (i % 2 == 0)
                        {
                            samplesArray.Add(null);
                        }
                        else
                        {
                            samplesArray.Add(0);
                        }
                    }

                    measureArray.Add(samplesArray);
                    dayArray.Add(measureArray);
                }

                json[date] = dayArray;
            }

            return json.ToString();
        }
    }
}
