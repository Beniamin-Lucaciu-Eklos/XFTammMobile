using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;


namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public static class SampleMassive
        {
            public static InternalSwMassiveOperationInfoImportItemV1 BuildSampleSwMassiveOperationInfoImportItemV1(string Activity, string commandCode)
            {
                FileContent sampleContent = new FileContent();

                List<KeyValuePair<string, string>> FileSample = new List<KeyValuePair<string, string>>();

                switch (Activity)
                {
                    case MdmWorkOrderCode.SupplyActivation:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.SupplyActivation;
                        break;

                    case MdmWorkOrderCode.SupplyDisconnection:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.SupplyDisconnection;
                        break;

                    case MdmWorkOrderCode.ContractDataVariations:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.ContractDataVariations;
                        break;

                    case MdmWorkOrderCode.AccountTransfer:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.AccountTransfer;
                        break;

                    case MdmWorkOrderCode.DeviceReprogramming:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.DeviceReprogramming;
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Command] = commandCode;
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.NumberOfTokenValidityDays] = string.Empty;
                        break;

                    case MdmWorkOrderCode.DataReading:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.DataReading;
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.ReadingType] = MdmDataReadingCode.Totalizers;
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Criteria] = "Billing";
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.BillingPeriod] = "Last";
                        break;

                    case MdmWorkOrderCode.SupplyReductionForArrearage:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.SupplyReductionForArrearage;
                        break;

                    case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.SupplyDisconnectionForArrearage;
                        break;

                    case MdmWorkOrderCode.SupplyActivationPostArrearage:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.SupplyActivationPostArrearage;
                        break;

                    case MdmWorkOrderCode.Installation:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.Installation;
                        break;

                    case MdmWorkOrderCode.Removal:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.Removal;
                        break;

                    case MdmWorkOrderCode.Substitution:
                        sampleContent[MdmWorkForceOrderImportDataFileProperty.Code] = MdmWorkOrderCode.Substitution;
                        break;

                    default:
                        throw new TrnNotSupportedException($"Error: wrong activity");
                }

                foreach (var column in sampleContent)
                {
                    FileSample.Add(new KeyValuePair<string, string>(column.Key.ToString(), column.Value));
                }

                return new InternalSwMassiveOperationInfoImportItemV1()
                {
                    File = FileSample,
                };

            }

            public class FileContent : Dictionary<MdmWorkForceOrderImportDataFileProperty, string>
            {
                public FileContent()
                {
                    Add(MdmWorkForceOrderImportDataFileProperty.Code, "");
                    Add(MdmWorkForceOrderImportDataFileProperty.Command, "");
                    Add(MdmWorkForceOrderImportDataFileProperty.SupplyPointCode, "0123456789101112");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceSerialNumber, "SN8799900444453");
                    Add(MdmWorkForceOrderImportDataFileProperty.WorkForceOperatorEmail, "auth@terranovasoftware.eu");
                    Add(MdmWorkForceOrderImportDataFileProperty.DueDate, "2022-06-12");
                    Add(MdmWorkForceOrderImportDataFileProperty.RequestOperatorNote, "guida con prudenza");
                    Add(MdmWorkForceOrderImportDataFileProperty.NumberOfTokenValidityDays, "40");
                    Add(MdmWorkForceOrderImportDataFileProperty.ReadingType, "Totalizers");
                    Add(MdmWorkForceOrderImportDataFileProperty.Criteria, "Billing");
                    Add(MdmWorkForceOrderImportDataFileProperty.BillingPeriod, "Last");
                    Add(MdmWorkForceOrderImportDataFileProperty.NetworkConnectionKind, "ThreePhase230VWithNeutralNetwork");
                    Add(MdmWorkForceOrderImportDataFileProperty.PrimaryElementRatioTransformer, "5");
                    Add(MdmWorkForceOrderImportDataFileProperty.SecondaryElementRatioTransformer, "125");
                    Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT1, "3.4");
                    Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT2, "4.9");
                    Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT3, "5.9");
                    Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT4, "6.3");
                    Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT5, "4.1");
                    Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT6, "3");
                    Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT1, "3");
                    Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT2, "3");
                    Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT3, "3");
                    Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT4, "3");
                    Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT5, "3");
                    Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT6, "3");
                    Add(MdmWorkForceOrderImportDataFileProperty.DisconnectableSupply, "true");
                    Add(MdmWorkForceOrderImportDataFileProperty.TariffCode, "0555");
                    Add(MdmWorkForceOrderImportDataFileProperty.BidirectionalSupply, "true");
                    Add(MdmWorkForceOrderImportDataFileProperty.MaximumProducedPower, "3");
                    Add(MdmWorkForceOrderImportDataFileProperty.SupplyStartDate, "2001-01-01");
                    Add(MdmWorkForceOrderImportDataFileProperty.SupplyEndDate, "2031-01-01");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCode, "0001");
                    Add(MdmWorkForceOrderImportDataFileProperty.PegiCode, "25");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayTraderDescription, "Lorenzo - Terranova");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayTraderPhoneNumber, "899-998899");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomerCode, "000012");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplaySupplyContractStartDate, "2020-06-01");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage1, "msg1");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage2, "msg2");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage3, "msg3");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage4, "msg4");
                    Add(MdmWorkForceOrderImportDataFileProperty.DeviceDisplayCustomMessage5, "msg5");
                    Add(MdmWorkForceOrderImportDataFileProperty.AlternativeSupplyPointCode, "0111005");
                    Add(MdmWorkForceOrderImportDataFileProperty.deviceDisplayLanguage, "it_IT");
                    Add(MdmWorkForceOrderImportDataFileProperty.ReductionFactor, "15");
                    Add(MdmWorkForceOrderImportDataFileProperty.BillingStartDate, "2021-09-01");
                    Add(MdmWorkForceOrderImportDataFileProperty.SupplyStatus, "Activated");
                    Add(MdmWorkForceOrderImportDataFileProperty.CurrentBidirectionalSupply, "true");
                    Add(MdmWorkForceOrderImportDataFileProperty.MondayTariffConfiguration, "0-45-2|16-30-1|18-30-4|19-30-5|20-30-6|23-59-3");
                    Add(MdmWorkForceOrderImportDataFileProperty.TuesdayTariffConfiguration, "7-40-2|15-29-1|23-59-3");
                    Add(MdmWorkForceOrderImportDataFileProperty.WednesdayTariffConfiguration, "6-00-2|13-58-1|23-59-3");
                    Add(MdmWorkForceOrderImportDataFileProperty.ThursdayTariffConfiguration, "7-33-2|14-08-1|23-59-3");
                    Add(MdmWorkForceOrderImportDataFileProperty.FridayTariffConfiguration, "6-34-2|12-42-1|23-59-3");
                    Add(MdmWorkForceOrderImportDataFileProperty.SaturdayTariffConfiguration, "5-0-2|11-33-1|23-59-3");
                    Add(MdmWorkForceOrderImportDataFileProperty.SundayTariffConfiguration, "5-32-2|10-27-1|23-59-3");
                    Add(MdmWorkForceOrderImportDataFileProperty.HolidayTariffConfiguration, "4-40-2|9-15-1|23-59-3");
                }
            }
        }
    }
}
