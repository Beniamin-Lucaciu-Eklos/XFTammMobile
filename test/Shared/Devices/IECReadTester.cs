using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Protocols.Abstractions.Iec;

namespace TammMobile.Tests.Devices
{
    public class IECReadTester
    {
        public async Task TestReading()
        {
            string valuePattern = @"\b\S*(\S*)\b"; //Starts or contains '(' at begin, ends with ')' and contains [0-9A-Za-z] between ()
            string valueEnergyPattern = @"Wh\b|kWh\b|kW\b|VAh\b|kVAh\b|varh\b|kvarh\b|A\b|V\b|deg\b|rad\b"; //ends with unit of measure
            Regex regexValue = new Regex(valuePattern, RegexOptions.IgnoreCase);
            Regex regexEnergyValue = new Regex(valueEnergyPattern, RegexOptions.IgnoreCase);

            var values = new List<string>();

            while (true)
            {
                for (int i = 0; i < 10000; i++)
                {
                    //for (int x = 0; x < 1000000000; x++)
                    //{
                    //}

                    TrnLogger.Instance.WriteTrace(b => b.Add($"Error in parsing incoming string: {i}"));
                }

                TrnLogger.Instance.WriteTrace(b => b.Add("Waiting"));

                await Task.Delay(20000);
                //registry: 1.8.0()
                string IskraValue = "(000001.65 kWh)";
                string emhValue = "1.8.0(0001321.8*kWh)";

                string value = emhValue;

                if (value.StartsWith(P01Extensions.IecP01Prefix))
                {
                    values.Add(value);
                }
                else if (regexValue.Match(value).Success)
                {
                    value = value.Substring(value.IndexOf("("));
                    value = value.Replace("*", string.Empty);

                    Match m2 = regexEnergyValue.Match(value);

                    if (!m2.Success)
                    {
                        int len = value.IndexOf(")") - value.IndexOf("(") - 1;
                        value = value.Substring(value.IndexOf("(") + 1, len);
                        values.Add(value);
                    }
                    else
                    {
                        TrnLogger.Instance.WriteTrace(b => b.Add("Incoming data contains the following Unit Of Measure: " + value));

                        value = regexEnergyValue.Replace(value, string.Empty); //remove unit of measure
                        value = value.Substring(1, value.Length - 2); // remove brackets
                        values.Add(value);
                    }
                }
                else
                {
                    TrnLogger.Instance.WriteTrace(b => b.Add($"Error in parsing incoming string: {value}"));
                    throw new TammCriticalDeviceValueException(value);
                }
            }
        }
    }
}
