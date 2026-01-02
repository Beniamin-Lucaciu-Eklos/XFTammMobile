using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;

namespace EIP.Plugin.MDM.Tests.SampleData.NET46.TammMobile
{
    public static partial class SampleStorage
    {
        public static partial class TammMobileOutcome
        {
            public const string SampleEnelDeviceId = "23132121";
            public const string SampleEnelSwVersion = "1.1";
            public const string SampleEnelHwVersion = "2.2";
            public const string SampleEnelSwFixedVersion = "3.3";
            public const string SampleSupplyPointCode = "IT2134213213";
            public const string SampleEnelApp2SwVersion = "30";

            public static TammMobileOutcomeV1Builder Outcome(TrnDtoSettings dtoSettings) => new TammMobileOutcomeV1Builder(dtoSettings);


            public static Dictionary<string, object> BuildTammMobileLoadProfiles(DateTime from, uint depth = 38, List<MdmQuarterHourLoadProfileMeasureType> measures = null)
            {
                var random = new Random();
                var json = new JObject();

                var mobileMeasures = new List<uint>();

                if (measures.IsNullOrEmpty())
                {
                    for(int i=0; i < 6; i++)
                    {
                        mobileMeasures.Add((uint)i);
                    }
                }
                else
                {
                    measures.Each(x => {
                        switch (x)
                        {
                            case MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import:
                                mobileMeasures.Add(0);
                                break;

                            case MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export:
                                mobileMeasures.Add(1);
                                break;

                            case MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import:
                                mobileMeasures.Add(2);
                                break;

                            case MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import:
                                mobileMeasures.Add(3);
                                break;

                            case MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export:
                                mobileMeasures.Add(4);
                                break;

                            case MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export:
                                mobileMeasures.Add(5);
                                break;
                        }

                    });
                }

                for (int day = 1; day <= depth; day++)
                {
                    var date = from.AddDays(day).ToString("yyyy-MM-dd");
                    var dayArray = new JArray();

                    foreach (int measureType in mobileMeasures)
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

                var output = JsonConvert.DeserializeObject<Dictionary<string, object>>(json.ToString());
                return output;
            }
        }
    }
}