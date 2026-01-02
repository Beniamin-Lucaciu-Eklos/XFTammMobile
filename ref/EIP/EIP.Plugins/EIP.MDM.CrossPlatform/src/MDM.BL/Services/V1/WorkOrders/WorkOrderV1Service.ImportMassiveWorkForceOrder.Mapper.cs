using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public static class ImportMassiveWorkForceOrderMapper
    {
        public static List<WebWorkForceOrderRequestV1> ImportMassiveWorkForceOrderV1(InternalSwMassiveOperationInfoV1 massiveOperation, List<KeyValuePair<string, string>> rowFile, string WorkForceOperatorId, IMdmContext Context)
        {
            var request = new List<WebWorkForceOrderRequestV1>();

            RowFileTypes RowFileTypes = new RowFileTypes();

            Dictionary<string, string> filePropertiesPositionToDictionary = new Dictionary<string, string>();

            foreach (int enumValue in Enum.GetValues(typeof(MdmWorkForceOrderImportDataFileProperty)))
            {
                string normalizedData = NormalizeData((MdmWorkForceOrderImportDataFileProperty)enumValue, rowFile[enumValue].Key, rowFile[enumValue].Value);
                string validatedValue = ValidateRowValue((MdmWorkForceOrderImportDataFileProperty)enumValue, rowFile[enumValue].Key, normalizedData, RowFileTypes);
                filePropertiesPositionToDictionary.Add(Enum.GetName(typeof(MdmWorkForceOrderImportDataFileProperty), enumValue), validatedValue);
            }

            var serializedDictionary = filePropertiesPositionToDictionary.SerializeAsJson(Context);

            Func<List<KeyValuePair<string, string>>, List<DayTariffConfigurationV1>> MapTariffConfigurations = (tariff) =>
            {
                List<DayTariffConfigurationV1> result = new();
                List<KeyValuePair<MdmTariffDay, string>> rowDayTariffs = new()
                {
                    new KeyValuePair<MdmTariffDay, string>(MdmTariffDay.Monday, tariff[(int)MdmWorkForceOrderImportDataFileProperty.MondayTariffConfiguration].Value),
                    new KeyValuePair<MdmTariffDay, string>(MdmTariffDay.Tuesday, tariff[(int)MdmWorkForceOrderImportDataFileProperty.TuesdayTariffConfiguration].Value),
                    new KeyValuePair<MdmTariffDay, string>(MdmTariffDay.Wednesday, tariff[(int)MdmWorkForceOrderImportDataFileProperty.WednesdayTariffConfiguration].Value),
                    new KeyValuePair<MdmTariffDay, string>(MdmTariffDay.Thursday, tariff[(int)MdmWorkForceOrderImportDataFileProperty.ThursdayTariffConfiguration].Value),
                    new KeyValuePair<MdmTariffDay, string>(MdmTariffDay.Friday, tariff[(int)MdmWorkForceOrderImportDataFileProperty.FridayTariffConfiguration].Value),
                    new KeyValuePair<MdmTariffDay, string>(MdmTariffDay.Saturday, tariff[(int)MdmWorkForceOrderImportDataFileProperty.SaturdayTariffConfiguration].Value),
                    new KeyValuePair<MdmTariffDay, string>(MdmTariffDay.Sunday, tariff[(int)MdmWorkForceOrderImportDataFileProperty.SundayTariffConfiguration].Value),
                    new KeyValuePair<MdmTariffDay, string>(MdmTariffDay.Holiday, tariff[(int)MdmWorkForceOrderImportDataFileProperty.HolidayTariffConfiguration].Value)
                };

                foreach (var rowDaytariff in rowDayTariffs)
                {
                    string[] splittedTariffs = rowDaytariff.Value.SafeSplit(TrnSeparators.ValuesSeparator).Where(x => x != null).ToArray();

                    if (splittedTariffs != null && splittedTariffs.Count() > 0)
                    {
                        DayTariffConfigurationV1 dayTariffConfiguration = new() { Day = rowDaytariff.Key, Configurations = new List<TariffConfigurationV1>() };

                        foreach (var tariffConfigurations in splittedTariffs)
                        {
                            string[] configurations = tariffConfigurations.SafeSplit(TrnSeparators.RangeValuesSeparator);

                            if (configurations != null && configurations.Count() >= 3)
                            {
                                TimeSpan? confTime = (configurations[0] + configurations[1]).TryUnPackTimeHHmm();
                                bool isEndTime = confTime?.Hours == 23 && confTime?.Minutes == 59;

                                if (isEndTime)
                                    confTime = new TimeSpan(23, 59, 59);

                                dayTariffConfiguration.Configurations.Add(new TariffConfigurationV1()
                                {
                                    Code = configurations[2],
                                    EndTime = confTime
                                });
                            }
                        }
                        result.Add(dayTariffConfiguration);
                    }
                }
                return result;
            };

            Func<List<KeyValuePair<string, string>>, List<string>> MapCustomMessage = (dict) =>
            {
                return new string[]
                {
                    dict[(int)MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage1].Value,
                    dict[(int)MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage2].Value,
                    dict[(int)MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage3].Value,
                    dict[(int)MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage4].Value,
                    dict[(int)MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage5].Value,
                }.ToList();
            };

            var commandOutput = new WebWorkForceOrderRequestV1
            {
                Id = massiveOperation.Id,
                SupplyPointCode = rowFile[(int)MdmWorkForceOrderImportDataFileProperty.SupplyPointCode].Value,
                DeviceSerialNumber = rowFile[(int)MdmWorkForceOrderImportDataFileProperty.DeviceSerialNumber].Value,
                Service = massiveOperation.Service,
                WorkForceOperatorId = WorkForceOperatorId,
                CompanyId = massiveOperation.CompanyId,
                CreationStrategy = MdmWorkForceOrderCreationStrategy.Default,
                RequestOperatorNote = rowFile[(int)MdmWorkForceOrderImportDataFileProperty.RequestOperatorNote].Value,      
            };

            if (!string.IsNullOrEmpty(rowFile[(int)MdmWorkForceOrderImportDataFileProperty.DueDate].Value))
            {
                commandOutput.DueDate = Convert.ToDateTime(rowFile[(int)MdmWorkForceOrderImportDataFileProperty.DueDate].Value, CultureInfo.InvariantCulture);
            }

            commandOutput.Content = new WorkOrderContentV1();

            DefaultsParams DefaultParams = new DefaultsParams();

            switch (rowFile[(int)MdmWorkForceOrderImportDataFileProperty.Code].Value)
            {
                case MdmWorkOrderCode.Installation:
                    commandOutput.Code = MdmWorkOrderCode.Installation;
                    var Installation = serializedDictionary.DeserializeJson<WorkOrderInstallationElectricContentV1>(Context);
                    Installation.LoadProfileSamplingFrequency = DefaultParams.LoadProfileSamplingFrequency;
                    Installation.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                    Installation.CalendarCode = DefaultParams.CalendarCode;
                    Installation.Tsen = DefaultParams.Tsen;
                    Installation.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                    Installation.TariffConfigurations = MapTariffConfigurations(rowFile);
                    Installation.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;           
                    commandOutput.Content.Raw = Installation.SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.Removal:
                    commandOutput.Code = MdmWorkOrderCode.Removal;
                    commandOutput.Content.Raw = serializedDictionary.DeserializeJson<WorkOrderRemovalElectricContentV1>(Context).SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.SupplyActivation:
                    commandOutput.Code = MdmWorkOrderCode.SupplyActivation;
                    var SupplyActivation = serializedDictionary.DeserializeJson<WorkOrderSupplyActivationElectricContentV1>(Context);
                    SupplyActivation.LoadProfileSamplingFrequency = DefaultParams.LoadProfileSamplingFrequency;
                    SupplyActivation.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                    SupplyActivation.CalendarCode = DefaultParams.CalendarCode;
                    SupplyActivation.Tsen = DefaultParams.Tsen;
                    SupplyActivation.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                    SupplyActivation.TariffConfigurations = MapTariffConfigurations(rowFile);
                    SupplyActivation.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;
                    commandOutput.Content.Raw = SupplyActivation.SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.SupplyDisconnection:
                    commandOutput.Code = MdmWorkOrderCode.SupplyDisconnection;
                    var SupplyDisconnection = serializedDictionary.DeserializeJson<WorkOrderSupplyDisconnectionElectricContentV1>(Context);
                    SupplyDisconnection.LoadProfileSamplingFrequency = DefaultParams.LoadProfileSamplingFrequency;
                    SupplyDisconnection.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                    SupplyDisconnection.CalendarCode = DefaultParams.CalendarCode;
                    SupplyDisconnection.Tsen = DefaultParams.Tsen;
                    SupplyDisconnection.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                    SupplyDisconnection.TariffConfigurations = MapTariffConfigurations(rowFile);
                    SupplyDisconnection.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;
                    commandOutput.Content.Raw = SupplyDisconnection.SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.ContractDataVariations:
                    commandOutput.Code = MdmWorkOrderCode.ContractDataVariations;
                    var ContractDataVariations = serializedDictionary.DeserializeJson<WorkOrderContractDataVariationsElectricContentV1>(Context);
                    ContractDataVariations.LoadProfileSamplingFrequency = DefaultParams.LoadProfileSamplingFrequency;
                    ContractDataVariations.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                    ContractDataVariations.CalendarCode = DefaultParams.CalendarCode;
                    ContractDataVariations.Tsen = DefaultParams.Tsen;
                    ContractDataVariations.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                    ContractDataVariations.TariffConfigurations = MapTariffConfigurations(rowFile);
                    ContractDataVariations.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;
                    commandOutput.Content.Raw = ContractDataVariations.SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.AccountTransfer:
                    commandOutput.Code = MdmWorkOrderCode.AccountTransfer;
                    commandOutput.Content.Raw = serializedDictionary.DeserializeJson<WorkOrderAccountTransferElectricContentV1>(Context).SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.DeviceReprogramming:
                    commandOutput.Code = MdmWorkOrderCode.DeviceReprogramming;


                    WorkOrderDeviceReprogrammingElectricContentV1 WorkOrderDeviceReprogramming = new WorkOrderDeviceReprogrammingElectricContentV1()
                    {
                        Commands = new List<CommandContentV1>(),
                    };

                    if (!string.IsNullOrEmpty(rowFile[(int)MdmWorkForceOrderImportDataFileProperty.NumberOfTokenValidityDays].Value))
                        WorkOrderDeviceReprogramming.NumberOfTokenValidityDays = Convert.ToUInt32(rowFile[(int)MdmWorkForceOrderImportDataFileProperty.NumberOfTokenValidityDays].Value);

                    CommandContentV1 CommandContent = new CommandContentV1()
                    {
                        Code = rowFile[(int)MdmWorkForceOrderImportDataFileProperty.Command].Value
                    };

                    if (rowFile[(int)MdmWorkForceOrderImportDataFileProperty.Command].Value == MdmCommandCode.DeviceReprogramming)
                    {
                        var DeviceReprogramming = serializedDictionary.DeserializeJson<DeviceReprogrammingElectricCommandContentV1>(Context);
                        DeviceReprogramming.LoadProfileSamplingFrequency = DefaultParams.LoadProfileSamplingFrequency;
                        DeviceReprogramming.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                        DeviceReprogramming.CalendarCode = DefaultParams.CalendarCode;
                        DeviceReprogramming.Tsen = DefaultParams.Tsen;
                        DeviceReprogramming.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                        DeviceReprogramming.TariffConfigurations = MapTariffConfigurations(rowFile);
                        DeviceReprogramming.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;
                        CommandContent.Raw = DeviceReprogramming.SerializeAsJson(Context);
                    }

                    if (rowFile[(int)MdmWorkForceOrderImportDataFileProperty.Command].Value == MdmCommandCode.DeviceDisplayReprogramming)
                    {
                        var DeviceReprogramming = serializedDictionary.DeserializeJson<DeviceDisplayReprogrammingElectricCommandContentV1>(Context);
                        DeviceReprogramming.LoadProfileSamplingFrequency = DefaultParams.LoadProfileSamplingFrequency;
                        DeviceReprogramming.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                        DeviceReprogramming.CalendarCode = DefaultParams.CalendarCode;
                        DeviceReprogramming.Tsen = DefaultParams.Tsen;
                        DeviceReprogramming.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                        DeviceReprogramming.TariffConfigurations = MapTariffConfigurations(rowFile);
                        DeviceReprogramming.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;
                        CommandContent.Raw = DeviceReprogramming.SerializeAsJson(Context);
                    }

                    if (rowFile[(int)MdmWorkForceOrderImportDataFileProperty.Command].Value == MdmCommandCode.TariffReprogramming)
                    {
                        var DeviceReprogramming = serializedDictionary.DeserializeJson<TariffReprogrammingElectricCommandContentV1>(Context);
                        DeviceReprogramming.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                        DeviceReprogramming.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                        DeviceReprogramming.TariffConfigurations = MapTariffConfigurations(rowFile);
                        DeviceReprogramming.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;
                        CommandContent.Raw = DeviceReprogramming.SerializeAsJson(Context);
                    }

                    if (rowFile[(int)MdmWorkForceOrderImportDataFileProperty.Command].Value == MdmCommandCode.DeviceDisplayLanguageReprogramming)
                    {
                        var DeviceReprogramming = serializedDictionary.DeserializeJson<DeviceDisplayLanguageReprogrammingElectricCommandContentV1>(Context);
                        DeviceReprogramming.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;
                        CommandContent.Raw = DeviceReprogramming.SerializeAsJson(Context);
                    }


                    if (rowFile[(int)MdmWorkForceOrderImportDataFileProperty.Command].Value == MdmCommandCode.DiagnosticsReset) 
                    {
                        var diagnosticsReset= serializedDictionary.DeserializeJson<DiagnosticsResetElectricCommandContentV1>(Context);
                        CommandContent.Raw = diagnosticsReset.SerializeAsJson(Context);
                    }

                    WorkOrderDeviceReprogramming.Commands.Add(CommandContent);
                    commandOutput.Content.Raw = WorkOrderDeviceReprogramming.SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.DataReading:
                    commandOutput.Code = MdmWorkOrderCode.DataReading;
                    var datareading = serializedDictionary.DeserializeJson<WorkOrderDataReadingElectricContentV1>(Context);
                    datareading.Code = rowFile[(int)MdmWorkForceOrderImportDataFileProperty.ReadingType].Value;

                    commandOutput.Content.Raw = datareading.SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.SupplyReductionForArrearage:
                    commandOutput.Code = MdmWorkOrderCode.SupplyReductionForArrearage;
                    var SupplyReductionForArrearage = serializedDictionary.DeserializeJson<WorkOrderSupplyReductionForArrearageElectricContentV1>(Context);
                    SupplyReductionForArrearage.LoadProfileSamplingFrequency = DefaultParams.LoadProfileSamplingFrequency;
                    SupplyReductionForArrearage.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                    SupplyReductionForArrearage.CalendarCode = DefaultParams.CalendarCode;
                    SupplyReductionForArrearage.Tsen = DefaultParams.Tsen;
                    SupplyReductionForArrearage.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                    SupplyReductionForArrearage.TariffConfigurations = MapTariffConfigurations(rowFile);
                    SupplyReductionForArrearage.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;
                    commandOutput.Content.Raw = SupplyReductionForArrearage.SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                    commandOutput.Code = MdmWorkOrderCode.SupplyDisconnectionForArrearage;
                    var SupplyDisconnectionForArrearage = serializedDictionary.DeserializeJson<WorkOrderSupplyDisconnectionForArrearageElectricContentV1>(Context);
                    SupplyDisconnectionForArrearage.LoadProfileSamplingFrequency = DefaultParams.LoadProfileSamplingFrequency;
                    SupplyDisconnectionForArrearage.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                    SupplyDisconnectionForArrearage.CalendarCode = DefaultParams.CalendarCode;
                    SupplyDisconnectionForArrearage.Tsen = DefaultParams.Tsen;
                    SupplyDisconnectionForArrearage.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                    SupplyDisconnectionForArrearage.TariffConfigurations = MapTariffConfigurations(rowFile);
                    SupplyDisconnectionForArrearage.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;
                    commandOutput.Content.Raw = SupplyDisconnectionForArrearage.SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.SupplyActivationPostArrearage:
                    commandOutput.Code = MdmWorkOrderCode.SupplyActivationPostArrearage;
                    var SupplyActivationPostArrearage = serializedDictionary.DeserializeJson<WorkOrderSupplyActivationPostArrearageElectricContentV1>(Context);
                    SupplyActivationPostArrearage.LoadProfileSamplingFrequency = DefaultParams.LoadProfileSamplingFrequency;
                    SupplyActivationPostArrearage.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                    SupplyActivationPostArrearage.CalendarCode = DefaultParams.CalendarCode;
                    SupplyActivationPostArrearage.Tsen = DefaultParams.Tsen;
                    SupplyActivationPostArrearage.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                    SupplyActivationPostArrearage.TariffConfigurations = MapTariffConfigurations(rowFile);
                    SupplyActivationPostArrearage.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;
                    commandOutput.Content.Raw = SupplyActivationPostArrearage.SerializeAsJson(Context);
                    request.Add(commandOutput);
                    break;

                case MdmWorkOrderCode.Substitution:
                    var SubstitutionInstallationDes = serializedDictionary.DeserializeJson<WorkOrderInstallationElectricContentV1>(Context);
                    SubstitutionInstallationDes.LoadProfileSamplingFrequency = DefaultParams.LoadProfileSamplingFrequency;
                    SubstitutionInstallationDes.BillingPeriodicity = DefaultParams.BillingPeriodicity;
                    SubstitutionInstallationDes.CalendarCode = DefaultParams.CalendarCode;
                    SubstitutionInstallationDes.Tsen = DefaultParams.Tsen;
                    SubstitutionInstallationDes.DeviceDisplayCustomMessages = MapCustomMessage(rowFile);
                    SubstitutionInstallationDes.TariffConfigurations = MapTariffConfigurations(rowFile);
                    SubstitutionInstallationDes.ExecutionStrategyCode = DefaultParams.ExecutionStrategyCode;

                    request.Add(new WebWorkForceOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.Installation,
                        Id = commandOutput.Id,
                        SupplyPointCode = commandOutput.SupplyPointCode,
                        DeviceSerialNumber = commandOutput.DeviceSerialNumber,
                        Service = commandOutput.Service,
                        WorkForceOperatorId = commandOutput.WorkForceOperatorId,
                        CompanyId = commandOutput.CompanyId,
                        CreationStrategy = commandOutput.CreationStrategy,
                        DueDate = commandOutput.DueDate,
                        RequestOperatorNote = commandOutput.RequestOperatorNote,               
                        Content = new WorkOrderContentV1
                        {
                            Raw = SubstitutionInstallationDes.SerializeAsJson(Context)
                        }

                    }); ;

                    request.Add(new WebWorkForceOrderRequestV1
                    {
                        Code = MdmWorkOrderCode.Removal,
                        Id = commandOutput.Id,
                        SupplyPointCode = commandOutput.SupplyPointCode,
                        DeviceSerialNumber = commandOutput.DeviceSerialNumber,
                        Service = commandOutput.Service,
                        WorkForceOperatorId = commandOutput.WorkForceOperatorId,
                        CompanyId = commandOutput.CompanyId,
                        CreationStrategy = commandOutput.CreationStrategy,
                        DueDate = commandOutput.DueDate,
                        RequestOperatorNote = commandOutput.RequestOperatorNote,
                        Content = new WorkOrderContentV1
                        {
                            Raw = serializedDictionary.DeserializeJson<WorkOrderRemovalElectricContentV1>(Context).SerializeAsJson(Context)
                        }

                    }); ;
                    break;

                default:
                    throw new TrnNotSupportedException($"WorkOrderCode not found");
            }
            return request;
        }


        public static string ValidateRowValue(MdmWorkForceOrderImportDataFileProperty DataFilePropertyKey, string rowKey, string rowValue, RowFileTypes RowFileTypes)
        {
            if (RowFileTypes.ContainsKey(DataFilePropertyKey) && !string.IsNullOrWhiteSpace(rowValue))
            {
                var rowTypeValue = RowFileTypes[DataFilePropertyKey];

                switch (rowTypeValue)
                {
                    case Type doubleType when doubleType == typeof(double):

                        if (Regex.Matches(rowValue, "([,]{1})").Count > 0 || Regex.Matches(rowValue, "([.]{1})").Count > 1)
                        {
                            throw new TrnNotSupportedException($"Numeric cell format not supported, Key: {rowKey}, Value: {rowValue}");
                        }

                        rowValue = Convert.ToDouble(rowValue, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
                        break;

                    case Type uintType when uintType == typeof(uint):
                    case Type intType when intType == typeof(int):

                        if (Regex.Matches(rowValue, "[,]{1}").Count > 0)
                        {
                            throw new TrnNotSupportedException($"Numeric cell format not supported, Key: {rowKey}, Value: {rowValue}");
                        }

                        long resint;
                        if (long.TryParse(rowValue, NumberStyles.Any, CultureInfo.InvariantCulture, out resint))
                        {
                            rowValue = resint.ToString(CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            throw new TrnNotSupportedException($"Numeric cell format not supported, Key: {rowKey}, Value: {rowValue}");
                        }
                        break;

                    case Type dateTimeType when dateTimeType == typeof(DateTime):

                        if (DateTime.TryParseExact(rowValue, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDueDate))
                        {
                            rowValue = parsedDueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            throw new TrnNotSupportedException($"Date Time cell format not supported, Key: {rowKey}, Value: {rowValue}");
                        }
                        break;

                    default:
                        break;
                }
            }
            return rowValue;
        }

        public static string NormalizeData(MdmWorkForceOrderImportDataFileProperty DataFilePropertyKey, string rowKey, string rowValue)
        {
            if (!string.IsNullOrEmpty(rowValue))
            {
                switch (DataFilePropertyKey)
                {
                    case MdmWorkForceOrderImportDataFileProperty.EngagedPowerT1:
                    case MdmWorkForceOrderImportDataFileProperty.EngagedPowerT2:
                    case MdmWorkForceOrderImportDataFileProperty.EngagedPowerT3:
                    case MdmWorkForceOrderImportDataFileProperty.EngagedPowerT4:
                    case MdmWorkForceOrderImportDataFileProperty.EngagedPowerT5:
                    case MdmWorkForceOrderImportDataFileProperty.EngagedPowerT6:
                    case MdmWorkForceOrderImportDataFileProperty.AvailablePowerT1:
                    case MdmWorkForceOrderImportDataFileProperty.AvailablePowerT2:
                    case MdmWorkForceOrderImportDataFileProperty.AvailablePowerT3:
                    case MdmWorkForceOrderImportDataFileProperty.AvailablePowerT4:
                    case MdmWorkForceOrderImportDataFileProperty.AvailablePowerT5:
                    case MdmWorkForceOrderImportDataFileProperty.AvailablePowerT6:
                    case MdmWorkForceOrderImportDataFileProperty.MaximumProducedPower:

                        if (Regex.Matches(rowValue, "([,]{1})").Count > 0 || Regex.Matches(rowValue, "([.]{1})").Count > 1)
                        {
                            throw new TrnNotSupportedException($"Numeric cell format not supported, Key: {rowKey}, Value: {rowValue}");
                        }

                        rowValue = (Convert.ToDouble(rowValue, CultureInfo.InvariantCulture) * 1000).ToString(CultureInfo.InvariantCulture);
                        break;

                    default:
                        break;
                }
            }
            return rowValue;
        }

        public class RowFileTypes : Dictionary<MdmWorkForceOrderImportDataFileProperty, Type>
        {
            public RowFileTypes()
            {
                Add(MdmWorkForceOrderImportDataFileProperty.Code, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.Command, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.SupplyPointCode, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceSerialNumber, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.WorkForceOperatorEmail, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.DueDate, typeof(DateTime));
                Add(MdmWorkForceOrderImportDataFileProperty.RequestOperatorNote, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.NumberOfTokenValidityDays, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.ReadingType, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.Criteria, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.BillingPeriod, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.NetworkConnectionKind, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.PrimaryElementRatioTransformer, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.SecondaryElementRatioTransformer, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT1, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT2, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT3, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT4, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT5, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT6, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT1, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT2, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT3, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT4, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT5, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT6, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.DisconnectableSupply, typeof(bool));
                Add(MdmWorkForceOrderImportDataFileProperty.TariffCode, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.BidirectionalSupply, typeof(bool));
                Add(MdmWorkForceOrderImportDataFileProperty.MaximumProducedPower, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.SupplyStartDate, typeof(DateTime));
                Add(MdmWorkForceOrderImportDataFileProperty.SupplyEndDate, typeof(DateTime));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCode, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.PegiCode, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayTraderDescription, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayTraderPhoneNumber, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomerCode, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplaySupplyContractStartDate, typeof(DateTime));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage1, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage2, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage3, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage4, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage5, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.AlternativeSupplyPointCode, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.ReductionFactor, typeof(uint));
                Add(MdmWorkForceOrderImportDataFileProperty.BillingStartDate, typeof(DateTime));
                Add(MdmWorkForceOrderImportDataFileProperty.SupplyStatus, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.MondayTariffConfiguration, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.TuesdayTariffConfiguration, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.WednesdayTariffConfiguration, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.ThursdayTariffConfiguration, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.FridayTariffConfiguration, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.SaturdayTariffConfiguration, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.SundayTariffConfiguration, typeof(string));
                Add(MdmWorkForceOrderImportDataFileProperty.HolidayTariffConfiguration, typeof(string));
            }
        }

        public class DefaultsParams
        {
            public uint LoadProfileSamplingFrequency { get; set; }
            public uint BillingPeriodicity { get; set; }
            public string CalendarCode { get; set; }
            public uint Tsen { get; set; }
            public string ExecutionStrategyCode { get; set; }

            public DefaultsParams()
            {
                LoadProfileSamplingFrequency = 15;
                BillingPeriodicity = 1;
                CalendarCode = "it_cal";
                Tsen = 1;
                ExecutionStrategyCode = MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice;
            }
        }

    }
}