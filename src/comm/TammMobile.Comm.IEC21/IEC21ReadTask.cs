using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Core.Devices;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.Tamm.Protocols.Abstractions.Iec;
using Terranova.Tamm.Protocols.Iec.Iec62056;

namespace TammMobile.Comm.IEC21
{
    public class IEC21ReadTask : TrnTask<List<IEC21TMDeviceField>>
    {
        private readonly IIEC21Layer _iec21Layer;
        private List<IEC21TMDeviceField> _attributes;

        public IEC21ReadTask(IIEC21Layer iec21Layer, List<IEC21TMDeviceField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(nameof(IEC21ReadTask), cancellationToken, logger)
        {
            _iec21Layer = iec21Layer;
            _attributes = attributes;
        }

        protected override async Task<TrnTaskOutcome<List<IEC21TMDeviceField>>> DoWorkAsync()
        {
            try
            {
                string valuePattern = @"\b\S*(\S*)\b"; //Starts or contains '(' at begin, ends with ')' and contains [0-9A-Za-z] between ()
                string valueEnergyPattern = @"Wh\b|kWh\b|kW\b|VAh\b|kVAh\b|varh\b|kvarh\b|A\b|V\b|deg\b|rad\b"; //ends with unit of measure
                Regex regexValue = new Regex(valuePattern, RegexOptions.IgnoreCase);
                Regex regexEnergyValue = new Regex(valueEnergyPattern, RegexOptions.IgnoreCase);

                foreach (var attribute in _attributes)
                {
                    CancellationToken.ThrowIfCancellationRequested();

                    Logger.WriteTrace(b => b.Add($"Reading: {attribute}").AddTag(TMLogTag.DeviceCommFlow));

                    string rawValue = null;
                    try
                    {
                        CancellationToken.ThrowIfCancellationRequested();

                        if (attribute.RegistersCount > 1)
                        {
                            string[] values = new string[attribute.RegistersCount];

                            for (int i = 0; i < attribute.RegistersCount; i++)
                            {
                                CancellationToken.ThrowIfCancellationRequested();

                                var reg = int.Parse(attribute.Register, CultureInfo.InvariantCulture);

                                string register = !attribute.RegisterArgument.IsNullOrWhiteSpace() ?
                                    $"{reg + i}({attribute.RegisterArgument})" :
                                    $"{reg + i}()";

                                Logger.WriteTrace(b => b.Add("Successfully read", attribute).Add(rawValue.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));

                                rawValue = await _iec21Layer.ReadAsync(register, attribute.CommandTypeId, CancellationToken).ConfigureAwait(false);

                                var value = ParseRawValue(regexValue, regexEnergyValue, ref rawValue);

                                values[i] = value;
                            }

                            attribute.AcquireValue(values);

                            Logger.WriteTrace(b => b.Add("Successfully acquired", attribute.Value.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));
                        }
                        else
                        {
                            string register = !attribute.RegisterArgument.IsNullOrWhiteSpace()
                                                ? $"{attribute.Register}({attribute.RegisterArgument})"
                                                : $"{attribute.Register}()";

                            rawValue = await _iec21Layer.ReadAsync(register, attribute.CommandTypeId, CancellationToken).ConfigureAwait(false);

                            Logger.WriteTrace(b => b.Add($"Successfully read [{register}]", attribute).Add(rawValue.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));

                            var value = ParseRawValue(regexValue, regexEnergyValue, ref rawValue);

                            attribute.AcquireValue(value);

                            Logger.WriteTrace(b => b.Add("Successfully acquired", attribute.Value.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));
                        }
                    }
                    catch (OperationCanceledException ex)
                    {
                        attribute.AcquireValue(ex);
                    }
                    catch (TammDeviceValueException ex)
                    {
                        Logger.WriteError(ex, b => b.Add($"Fail on read:{attribute} {rawValue}").AddTag(TMLogTag.DeviceCommFlow));
                        attribute.AcquireValue(ex);
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex, b => b.Add($"Fail on read:{attribute} {rawValue}").AddTag(TMLogTag.DeviceCommFlow));
                        attribute.AcquireValue(new TammCriticalDeviceValueException(ex.Message, null, rawValue, ex));
                    }
                }

                return new TrnTaskOutcome<List<IEC21TMDeviceField>>(_attributes);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, b => b.AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<IEC21TMDeviceField>>(ex);
            }
        }

        private static string ParseRawValue(Regex regexValue, Regex regexEnergyValue, ref string rawValue)
        {
            string value;

            if (Iec62056Helper.IsErrorValue(rawValue))
            {
                int len = rawValue.IndexOf(")") - rawValue.IndexOf("(") - 1;
                string errorCode = rawValue.Substring(rawValue.IndexOf("(") + 1, len);
                throw new TammCriticalDeviceValueException($"Read Error: {rawValue}", errorCode, rawValue);
            }

            if (rawValue.StartsWith(P01Extensions.IecP01Prefix))
            {
                value = rawValue;
            }
            else if (regexValue.Match(rawValue).Success)
            {
                rawValue = rawValue.Substring(rawValue.IndexOf("("));
                rawValue = rawValue.Replace("*", string.Empty);

                Match m2 = regexEnergyValue.Match(rawValue);

                if (!m2.Success)
                {
                    int len = rawValue.IndexOf(")") - rawValue.IndexOf("(") - 1;
                    rawValue = rawValue.Substring(rawValue.IndexOf("(") + 1, len);
                    value = rawValue;
                }
                else
                {
                    rawValue = regexEnergyValue.Replace(rawValue, string.Empty); //remove unit of measure
                    rawValue = rawValue.Substring(1, rawValue.Length - 2); // remove brackets
                    value = rawValue;
                }
            }
            else
            {
                throw new TammCriticalDeviceValueException($"Unable to parse {rawValue}", null, rawValue);
            }

            return value;
        }

        public List<IEC21TMDeviceField> Attributes { get; protected set; }

        protected override List<IEC21TMDeviceField> DefaultResult => Attributes;
    }
}