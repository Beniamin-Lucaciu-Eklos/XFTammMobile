using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class WorkOrderDataReadingElectricContentExtendedV1 : WorkOrderDataReadingElectricContentV1, ITrnAcquireService<WorkOrderDeviceDataReadingElectricContentExtendedV1, WorkOrderDataReadingElectricContentExtendedV1>
    {
        public string CompanyCode { get; set; }

        public uint? PrimaryElementRatioTransformer { get; set; }

        public uint? SecondaryElementRatioTransformer { get; set; }

        public uint? EngagedPowerT1 { get; set; }

        public uint? EngagedPowerT2 { get; set; }

        public uint? EngagedPowerT3 { get; set; }

        public uint? EngagedPowerT4 { get; set; }

        public uint? EngagedPowerT5 { get; set; }

        public uint? EngagedPowerT6 { get; set; }

        public uint? AvailablePowerT1 { get; set; }

        public uint? AvailablePowerT2 { get; set; }

        public uint? AvailablePowerT3 { get; set; }

        public uint? AvailablePowerT4 { get; set; }

        public uint? AvailablePowerT5 { get; set; }

        public uint? AvailablePowerT6 { get; set; }

        public uint? MaximumProducedPower { get; set; }

        public bool? DisconnectableSupply { get; set; }

        public string TariffCode { get; set; }

        public uint? LoadProfileSamplingFrequency { get; set; }

        public string CalendarCode { get; set; }

        public uint? ReadingDay { get; set; }

        public uint? ReadingMonth { get; set; }

        public uint? ReadingRecurrence { get; set; }

        public bool? BidirectionalSupply { get; set; }

        public uint? ReductionFactor { get; set; }

        public MdmSupplyStatus? SupplyStatus { get; set; }

        public DateTime? SupplyStartDate { get; set; }

        public DateTime? SupplyEndDate { get; set; }

        public DateTime? BillingStartDate { get; set; }

        public uint? BillingPeriodicity { get; set; }

        public string PegiCode { get; set; }

        public string DeviceDisplayCode { get; set; }

        public List<string> DeviceDisplayCustomMessages { get; set; }

        public string DeviceDisplayTraderDescription { get; set; }

        public string DeviceDisplayTraderPhoneNumber { get; set; }

        public string DeviceDisplayCustomerCode { get; set; }

        public DateTime? DeviceDisplaySupplyContractStartDate { get; set; }

        public MdmDeviceDisplayMessageMode? DeviceDisplayMessageMode { get; set; }

        public MdmDeviceLanguage? DeviceDisplayLanguage { get; set; }

        public uint? Tsen { get; set; }

        public bool? CurrentBidirectionalSupply { get; set; }

        public MdmSupplyStatus? CurrentSupplyStatus { get; set; }

        public List<DayTariffConfigurationV1> TariffConfigurations { get; set; }

        public string AlternativeSupplyPointCode { get; set; }

        public List<MdmReadingMeasureType> TotalizerPhysicalQuantities { get; set; }

        public List<MdmQuarterHourLoadProfileMeasureType> LoadProfilePhysicalQuantities { get; set; }

        public WorkOrderDataReadingElectricContentExtendedV1 Acquire(WorkOrderDeviceDataReadingElectricContentExtendedV1 other)
        {
            if (other != null)
            {
                CompanyCode = other.CompanyCode;
                NumberOfTokenValidityDays = other.NumberOfTokenValidityDays;
                Code = other.Code;
                if (other.Code == MdmDataReadingCode.Totalizers)
                {
                    if (other.TotalizersKind.HasValue)
                    {
                        switch (other.TotalizersKind.Value)
                        {
                            case MdmDeviceDataReadingTotalizersKind.Instantaneous:
                                {
                                    Criteria = MdmDataReadingFilterMode.Current;
                                }
                                break;

                            case MdmDeviceDataReadingTotalizersKind.LastBillingPeriod:
                                {
                                    Criteria = MdmDataReadingFilterMode.Billing;
                                    BillingPeriod = MdmDataReadingBillingPeriod.Last;
                                }
                                break;

                            case MdmDeviceDataReadingTotalizersKind.PreviousBillingPeriod:
                                {
                                    Criteria = MdmDataReadingFilterMode.Billing;
                                    BillingPeriod = MdmDataReadingBillingPeriod.Previous;
                                }
                                break;
                        }
                    }
                }

                ExecutionStrategyCode = other.ExecutionStrategyCode;
                PrimaryElementRatioTransformer = other.PrimaryElementRatioTransformer;
                SecondaryElementRatioTransformer = other.SecondaryElementRatioTransformer;
                EngagedPowerT1 = other.EngagedPowerT1;
                EngagedPowerT2 = other.EngagedPowerT2;
                EngagedPowerT3 = other.EngagedPowerT3;
                EngagedPowerT4 = other.EngagedPowerT4;
                EngagedPowerT5 = other.EngagedPowerT5;
                EngagedPowerT6 = other.EngagedPowerT6;
                AvailablePowerT1 = other.AvailablePowerT1;
                AvailablePowerT2 = other.AvailablePowerT2;
                AvailablePowerT3 = other.AvailablePowerT3;
                AvailablePowerT4 = other.AvailablePowerT4;
                AvailablePowerT5 = other.AvailablePowerT5;
                AvailablePowerT6 = other.AvailablePowerT6;
                MaximumProducedPower = other.MaximumProducedPower;
                DisconnectableSupply = other.DisconnectableSupply;
                TariffCode = other.TariffCode;
                LoadProfileSamplingFrequency = other.LoadProfileSamplingFrequency;
                CalendarCode = other.CalendarCode;
                ReadingDay = other.ReadingDay;
                ReadingMonth = other.ReadingMonth;
                ReadingRecurrence = other.ReadingRecurrence;
                BidirectionalSupply = other.BidirectionalSupply;
                ReductionFactor = other.ReductionFactor;
                SupplyStatus = other.SupplyStatus;
                SupplyStartDate = other.SupplyStartDate;
                SupplyEndDate = other.SupplyEndDate;
                BillingStartDate = other.BillingStartDate;
                BillingPeriodicity = other.BillingPeriodicity;
                PegiCode = other.PegiCode;
                DeviceDisplayCode = other.DeviceDisplayCode;

                if (other.DeviceDisplayCustomMessages != null)
                {
                    DeviceDisplayCustomMessages = new List<string>();
                    foreach (string ddcm in other.DeviceDisplayCustomMessages)
                        DeviceDisplayCustomMessages.Add(ddcm);
                }

                DeviceDisplayTraderDescription = other.DeviceDisplayTraderDescription;
                DeviceDisplayTraderPhoneNumber = other.DeviceDisplayTraderPhoneNumber;
                DeviceDisplayCustomerCode = other.DeviceDisplayCustomerCode;
                DeviceDisplaySupplyContractStartDate = other.DeviceDisplaySupplyContractStartDate;
                DeviceDisplayMessageMode = other.DeviceDisplayMessageMode;
                DeviceDisplayLanguage = other.DeviceDisplayLanguage;
                Tsen = other.Tsen;
                CurrentBidirectionalSupply = other.CurrentBidirectionalSupply;
                CurrentSupplyStatus = other.CurrentSupplyStatus;
                AlternativeSupplyPointCode = other.AlternativeSupplyPointCode;

                if (other.TariffConfigurations != null)
                {
                    TariffConfigurations = new List<DayTariffConfigurationV1>();
                    foreach (var tc in other.TariffConfigurations)
                        TariffConfigurations.Add(tc.Clone());
                }

                if (other.TotalizerPhysicalQuantities != null)
                {
                    TotalizerPhysicalQuantities = new List<MdmReadingMeasureType>();
                    foreach (var tpq in other.TotalizerPhysicalQuantities)
                        TotalizerPhysicalQuantities.Add(tpq);
                }

                if (other.LoadProfilePhysicalQuantities != null)
                {
                    LoadProfilePhysicalQuantities = new List<MdmQuarterHourLoadProfileMeasureType>();
                    foreach (var lpq in other.LoadProfilePhysicalQuantities)
                        LoadProfilePhysicalQuantities.Add(lpq);
                }

                Sign = null;
                FromPeriod = null;
                ToPeriod = null;
                Day = null;
            }

            return this;
        }
    }
}
