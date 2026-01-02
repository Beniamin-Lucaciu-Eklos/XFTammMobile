using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Collections;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices.TammMobile;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace TammMobile.Comm.Enel.SMPR
{
    public interface ISMPRRequest
    {
        string SMPRCommandCode { get; }
        Func<ITrnBundle> BuildSMPRBundle { get; }
        string SMPRToken { get; set; }

        double AvailablePowerT1 { get; set; }
        double AvailablePowerT2 { get; set; }
        double AvailablePowerT3 { get; set; }
        double AvailablePowerT4 { get; set; }
        double AvailablePowerT5 { get; set; }
        double AvailablePowerT6 { get; set; }
        uint? BillingPeriodicity { get; set; }
        DateTime? BillingStartDate { get; set; }
        string CalendarCode { get; set; }
        double ContractualPowerT1 { get; set; }
        double ContractualPowerT2 { get; set; }
        double ContractualPowerT3 { get; set; }
        double ContractualPowerT4 { get; set; }
        double ContractualPowerT5 { get; set; }
        double ContractualPowerT6 { get; set; }
        string DeviceDisplayCode { get; set; }
        string DeviceDisplayCustomerCode { get; set; }
        string DeviceDisplayCustomMessage1 { get; set; }
        string DeviceDisplayCustomMessage2 { get; set; }
        string DeviceDisplayCustomMessage3 { get; set; }
        string DeviceDisplayCustomMessage4 { get; set; }
        string DeviceDisplayCustomMessage5 { get; set; }
        DateTime? DeviceDisplaySupplyContractStartDate { get; set; }
        string DeviceDisplayTraderDescription { get; set; }
        string DeviceDisplayTraderPhoneNumber { get; set; }
        string DeviceSelectedLanguage { get; set; }
        TMDisconnectableSupply DisconnectableSupply { get; set; }
        string K1 { get; set; }
        string K2 { get; set; }
        uint? Kapi { get; set; }
        uint? Kasi { get; set; }
        uint? LastBillingReadingsActiveEnergyT1 { get; set; }
        uint? LastBillingReadingsActiveEnergyT2 { get; set; }
        uint? LastBillingReadingsActiveEnergyT3 { get; set; }
        uint? LastBillingReadingsActiveEnergyT4 { get; set; }
        uint? LastBillingReadingsActiveEnergyT5 { get; set; }
        uint? LastBillingReadingsActiveEnergyT6 { get; set; }
        DateTime? LastBillingReadingsTimestamp { get; set; }
        uint? LoadProfileSamplingFrequency { get; set; }
        string MeterCode { get; set; }
        string MeterSerialNumber { get; set; }
        string PegiCode { get; set; }
        string Pod { get; set; }
        int PowerReductionFactor { get; set; }
        uint? RemovalReadingsActiveEnergyT1 { get; set; }
        uint? RemovalReadingsActiveEnergyT2 { get; set; }
        uint? RemovalReadingsActiveEnergyT3 { get; set; }
        uint? RemovalReadingsActiveEnergyT4 { get; set; }
        uint? RemovalReadingsActiveEnergyT5 { get; set; }
        uint? RemovalReadingsActiveEnergyT6 { get; set; }
        DateTime? RemovalReadingsTimestamp { get; set; }
        DateTime? SupplyEndDate { get; set; }
        DateTime? SupplyStartDate { get; set; }
        MdmSupplyStatus? SupplyStatus { get; set; }
        DeviceElectricSupplyKind? SupplyType { get; set; }

        string TariffCode { get; set; }
        IReadOnlyDictionary<MdmTariffDay, DayTariffConfigurationV1> TariffConfigurations { get; set; }

        uint? Tsen { get; set; }

        MdmNetworkConnectionKind? NetworkConnectionKind { get; set; }
        string AlternativeSupplyPointCode { get; set; }

        string MeterProgrammerId { get; set; }
    }

    public class SMPRRequest : ISMPRRequest
    {
        internal SMPRRequest(string commandCode, Func<ISMPRRequest, ITrnBundle> buildBundle)
        {
            SMPRCommandCode = commandCode;
            BuildSMPRBundle = () => buildBundle(this);
        }

        public string SMPRCommandCode { get; }
        public Func<ITrnBundle> BuildSMPRBundle { get; }
        public string SMPRToken { get; set; }

        public string MeterCode { get; set; }
        public string MeterSerialNumber { get; set; }
        public string K1 { get; set; }
        public string K2 { get; set; }
        public string Pod { get; set; }
        public uint? Kapi { get; set; }
        public uint? Kasi { get; set; }
        public double AvailablePowerT1 { get; set; }
        public double AvailablePowerT2 { get; set; }
        public double AvailablePowerT3 { get; set; }
        public double AvailablePowerT4 { get; set; }
        public double AvailablePowerT5 { get; set; }
        public double AvailablePowerT6 { get; set; }
        public double ContractualPowerT1 { get; set; }
        public double ContractualPowerT2 { get; set; }
        public double ContractualPowerT3 { get; set; }
        public double ContractualPowerT4 { get; set; }
        public double ContractualPowerT5 { get; set; }
        public double ContractualPowerT6 { get; set; }
        public int PowerReductionFactor { get; set; }
        public TMDisconnectableSupply DisconnectableSupply { get; set; }

        public string TariffCode { get; set; }
        public IReadOnlyDictionary<MdmTariffDay, DayTariffConfigurationV1> TariffConfigurations { get; set; }

        public DeviceElectricSupplyKind? SupplyType { get; set; }
        public MdmSupplyStatus? SupplyStatus { get; set; }
        public DateTime? SupplyStartDate { get; set; }
        public DateTime? SupplyEndDate { get; set; }
        public DateTime? BillingStartDate { get; set; }
        public uint? BillingPeriodicity { get; set; }
        public uint? Tsen { get; set; }
        public string PegiCode { get; set; }
        public string DeviceDisplayCode { get; set; }
        public string DeviceDisplayCustomMessage1 { get; set; }
        public string DeviceDisplayCustomMessage2 { get; set; }
        public string DeviceDisplayCustomMessage3 { get; set; }
        public string DeviceDisplayCustomMessage4 { get; set; }
        public string DeviceDisplayCustomMessage5 { get; set; }
        public string DeviceDisplayTraderDescription { get; set; }
        public string DeviceDisplayTraderPhoneNumber { get; set; }
        public string DeviceDisplayCustomerCode { get; set; }
        public DateTime? DeviceDisplaySupplyContractStartDate { get; set; }
        public string DeviceSelectedLanguage { get; set; }
        public uint? LoadProfileSamplingFrequency { get; set; }
        public string CalendarCode { get; set; }
        public DateTime? RemovalReadingsTimestamp { get; set; }
        public uint? RemovalReadingsActiveEnergyT1 { get; set; }
        public uint? RemovalReadingsActiveEnergyT2 { get; set; }
        public uint? RemovalReadingsActiveEnergyT3 { get; set; }
        public uint? RemovalReadingsActiveEnergyT4 { get; set; }
        public uint? RemovalReadingsActiveEnergyT5 { get; set; }
        public uint? RemovalReadingsActiveEnergyT6 { get; set; }
        public DateTime? LastBillingReadingsTimestamp { get; set; }
        public uint? LastBillingReadingsActiveEnergyT1 { get; set; }
        public uint? LastBillingReadingsActiveEnergyT2 { get; set; }
        public uint? LastBillingReadingsActiveEnergyT3 { get; set; }
        public uint? LastBillingReadingsActiveEnergyT4 { get; set; }
        public uint? LastBillingReadingsActiveEnergyT5 { get; set; }
        public uint? LastBillingReadingsActiveEnergyT6 { get; set; }

        public MdmNetworkConnectionKind? NetworkConnectionKind { get; set; }
        public string AlternativeSupplyPointCode { get; set; }

        public string MeterProgrammerId { get; set; }
    }
}
