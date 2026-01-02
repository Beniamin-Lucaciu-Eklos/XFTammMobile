using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Collections;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices.TammMobile;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using static TammMobile.Comm.Enel.SMPR.SMPRConstants;

namespace TammMobile.Comm.Enel.SMPR
{
    public interface ISMPRRequestBuilder : ITrnBundleBuilder<ITrnBundle>
    {
        ISMPRRequestBuilder AddADAPTER_REQ(uint kapi, uint kasi);
        ISMPRRequestBuilder AddEXTRA_BUNDLE(Action<SMPRExtraBundleBuilder> build);
        ISMPRRequestBuilder AddTOU_BUNDLE(Action<SMPRTouBundleBuilder> build);
        ISMPRRequestBuilder AddK2_BUNDLE(string k1, string k2);
        ISMPRRequestBuilder AddMEASUREMENT_POINT_REQ(ISMPRRequest request);
        ISMPRRequestBuilder AddMETER_EXT(string meterCode, string meterSerialNumber);
        ISMPRRequestBuilder AddSUBSTITUTION(Action<SMPRSubstitutionBundleBuilder> build);
        ISMPRRequestBuilder AddSUPPLY_REQ(int powerReductionFactor);
        ISMPRRequestBuilder AddSUPPLY_REQ(TMDisconnectableSupply disconnectableSupply, int powerReductionFactor);
        ISMPRRequestBuilder AddTARIFF(DeviceElectricSupplyKind? supplykind, string tariffCode);
        ISMPRRequestBuilder AddTRADER(Action<SMPRTraderBundleBuilder> build);
    }

    public class SMPRRequestBuilder : TrnBundleBuilder, ISMPRRequestBuilder
    {
        public SMPRRequestBuilder(ISMPRRequest request, ITrnBundleFactory bundleFactory)
            : base(bundleFactory)
        {
            AddHeaders(request);
        }

        private ISMPRRequestBuilder AddHeaders(ISMPRRequest request)
        {
            Bundle.PutString("COMMAND", request.SMPRCommandCode);
            Bundle.PutString("SEND_DATA_TO", BundleFactory.ReceiverKey);
            Bundle.PutString("JWT_TOKEN", request.SMPRToken);

            return this;
        }

        public ISMPRRequestBuilder AddMETER_EXT(string meterCode, string meterSerialNumber)
        {
            var METER_EXT = BundleFactory.CreateBundle();
            METER_EXT.PutString("METER_CODE", meterCode);
            METER_EXT.PutString("METER_SERIAL_NUMBER", meterSerialNumber);
            Bundle.PutBundle("METER_EXT", METER_EXT);

            return this;
        }

        public ISMPRRequestBuilder AddK2_BUNDLE(string k1, string k2)
        {
            var K2_BUNDLE = BundleFactory.CreateBundle();
            K2_BUNDLE.PutString("FIELD_K1", k1);
            K2_BUNDLE.PutString("FIELD_K2", k2);
            Bundle.PutBundle("K2_BUNDLE", K2_BUNDLE);

            return this;
        }

        public ISMPRRequestBuilder AddEXTRA_BUNDLE(Action<SMPRExtraBundleBuilder> build)
        {
            var builder = new SMPRExtraBundleBuilder(BundleFactory);
            build(builder);
            Bundle.PutBundle("EXTRA", builder.Bundle);

            return this;
        }

        public ISMPRRequestBuilder AddTOU_BUNDLE(ISMPRRequest request)
        {
            if (request.TariffConfigurations.Count == DefaultWeekTariffConfigurationsCount)
            {
                AddTOU_BUNDLE(x => x
                                .IPRE1_ANNUAL()
                                .IPRE1_MONDAY(request.TariffConfigurations[MdmTariffDay.Monday].Configurations)
                                .IPRE1_TUESDAY(request.TariffConfigurations[MdmTariffDay.Tuesday].Configurations)
                                .IPRE1_WEDNESDAY(request.TariffConfigurations[MdmTariffDay.Wednesday].Configurations)
                                .IPRE1_THURSDAY(request.TariffConfigurations[MdmTariffDay.Thursday].Configurations)
                                .IPRE1_FRIDAY(request.TariffConfigurations[MdmTariffDay.Friday].Configurations)
                                .IPRE1_SATURDAY(request.TariffConfigurations[MdmTariffDay.Saturday].Configurations)
                                .IPRE1_SUNDAY(request.TariffConfigurations[MdmTariffDay.Sunday].Configurations)
                                .IPRE1_HOLIDAY(request.TariffConfigurations[MdmTariffDay.Holiday].Configurations)
                            );
            }

            return this;
        }

        public ISMPRRequestBuilder AddTOU_BUNDLE(Action<SMPRTouBundleBuilder> build)
        {
            var builder = new SMPRTouBundleBuilder(BundleFactory);
            build(builder);
            Bundle.PutBundle("TOU", builder.Bundle);

            return this;
        }

        public ISMPRRequestBuilder AddADAPTER_REQ(uint kapi, uint kasi)
        {
            var ADAPTER_REQ = BundleFactory.CreateBundle();
            ADAPTER_REQ.PutInt("KAPI", (int)kapi);
            ADAPTER_REQ.PutInt("KASI", (int)kasi);
            Bundle.PutBundle("ADAPTER_REQ", ADAPTER_REQ);

            return this;
        }

        public ISMPRRequestBuilder AddMEASUREMENT_POINT_REQ(ISMPRRequest request)
        {
            var MEASUREMENT_POINT_REQ = BundleFactory.CreateBundle();

            MEASUREMENT_POINT_REQ.PutString("SUPPLY_POINT_ID", request.Pod);

            MEASUREMENT_POINT_REQ.PutString("ALTERNATIVE_POD_ID", request.AlternativeSupplyPointCode);

            MEASUREMENT_POINT_REQ.PutDouble("POWER_AVAILABLE_1", request.AvailablePowerT1);
            MEASUREMENT_POINT_REQ.PutDouble("POWER_AVAILABLE_2", request.AvailablePowerT2);
            MEASUREMENT_POINT_REQ.PutDouble("POWER_AVAILABLE_3", request.AvailablePowerT3);
            MEASUREMENT_POINT_REQ.PutDouble("POWER_AVAILABLE_4", request.AvailablePowerT4);
            MEASUREMENT_POINT_REQ.PutDouble("POWER_AVAILABLE_5", request.AvailablePowerT5);
            MEASUREMENT_POINT_REQ.PutDouble("POWER_AVAILABLE_6", request.AvailablePowerT6);

            MEASUREMENT_POINT_REQ.PutDouble("POWER_CONTRACTUAL_1", request.ContractualPowerT1);
            MEASUREMENT_POINT_REQ.PutDouble("POWER_CONTRACTUAL_2", request.ContractualPowerT2);
            MEASUREMENT_POINT_REQ.PutDouble("POWER_CONTRACTUAL_3", request.ContractualPowerT3);
            MEASUREMENT_POINT_REQ.PutDouble("POWER_CONTRACTUAL_4", request.ContractualPowerT4);
            MEASUREMENT_POINT_REQ.PutDouble("POWER_CONTRACTUAL_5", request.ContractualPowerT5);
            MEASUREMENT_POINT_REQ.PutDouble("POWER_CONTRACTUAL_6", request.ContractualPowerT6);

            Bundle.PutBundle("MEASUREMENT_POINT_REQ", MEASUREMENT_POINT_REQ);

            return this;
        }

        public ISMPRRequestBuilder AddSUPPLY_REQ(TMDisconnectableSupply disconnectableSupply, int powerReductionFactor)
        {
            var SUPPLY_REQ = BundleFactory.CreateBundle();

            SUPPLY_REQ.PutString("FLG_BREAKER", disconnectableSupply == TMDisconnectableSupply.Allowed ? "0" : "1");

            SUPPLY_REQ.PutInt("REDUCTION_FACTOR", powerReductionFactor);

            Bundle.PutBundle("SUPPLY_REQ", SUPPLY_REQ);

            return this;
        }

        public ISMPRRequestBuilder AddSUPPLY_REQ(int powerReductionFactor)
        {
            var SUPPLY_REQ = BundleFactory.CreateBundle();

            SUPPLY_REQ.PutInt("REDUCTION_FACTOR", powerReductionFactor);

            Bundle.PutBundle("SUPPLY_REQ", SUPPLY_REQ);

            return this;
        }

        public ISMPRRequestBuilder AddTARIFF(DeviceElectricSupplyKind? supplykind, string tariffCode)
        {
            var TARIFF = BundleFactory.CreateBundle();

            if (supplykind.HasValue)
                TARIFF.PutString("SUPPLY_DIR", supplykind.Value == DeviceElectricSupplyKind.Bidirectional ? "B" : "M");

            TARIFF.PutString("TARIFF_CODE", tariffCode);

            Bundle.PutBundle("TARIFF", TARIFF);

            return this;
        }

        public ISMPRRequestBuilder AddSUBSTITUTION(Action<SMPRSubstitutionBundleBuilder> build)
        {
            var builder = new SMPRSubstitutionBundleBuilder(BundleFactory);
            build(builder);
            Bundle.PutBundle("SUBSTITUTION", builder.Bundle);

            return this;
        }

        public ISMPRRequestBuilder AddTRADER(Action<SMPRTraderBundleBuilder> build)
        {
            var builder = new SMPRTraderBundleBuilder(BundleFactory);
            build(builder);
            Bundle.PutBundle("TRADER", builder.Bundle);

            return this;
        }
    }

    public class SMPRExtraBundleBuilder : TrnBundleBuilder
    {
        public SMPRExtraBundleBuilder(ITrnBundleFactory bundleFactory)
            : base(bundleFactory)
        {
        }

        public SMPRExtraBundleBuilder SAMPLE_FREQUENCY(uint? value) { Bundle.PutIntIfNotNull(() => "SAMPLE_FREQUENCY", (int?)value); return this; }
        public SMPRExtraBundleBuilder ACTIVATION_DATE(DateTime? value) { Bundle.PutStringIfNotNull(() => "ACTIVATION_DATE", value.ToSMPRddMMyyIfNotNull()); return this; }
        public SMPRExtraBundleBuilder DEACTIVATION_DATE(DateTime? value) { Bundle.PutStringIfNotNull(() => "DEACTIVATION_DATE", value.ToSMPRddMMyyIfNotNull()); return this; }
        public SMPRExtraBundleBuilder STATUS(MdmSupplyStatus? value) { Bundle.PutIntIfNotNull(() => "STATUS", value is not null ? (value == MdmSupplyStatus.Activated ? 1 : 0) : (int?)null); return this; }
        public SMPRExtraBundleBuilder INITIAL_DATE(DateTime? value) { Bundle.PutStringIfNotNull(() => "INITIAL_DATE", value.ToSMPRddMMyyIfNotNull()); return this; }
        public SMPRExtraBundleBuilder PERIODICITY(uint? value) { Bundle.PutIntIfNotNull(() => "PERIODICITY", (int?)value); return this; }
        public SMPRExtraBundleBuilder TSEN(uint? value) { Bundle.PutIntIfNotNull(() => "TSEN", (int?)value); return this; }
        public SMPRExtraBundleBuilder CALENDAR_CODE(string value) { Bundle.PutStringIfNotNull(() => "CALENDAR_CODE", value); return this; }
        public SMPRExtraBundleBuilder PEGI_CODE(string value) { Bundle.PutStringIfNotNull(() => "PEGI_CODE", value); return this; }
        public SMPRExtraBundleBuilder DISPLAY_CODE(string value) { Bundle.PutStringIfNotNull(() => "DISPLAY_CODE", value); return this; }
        public SMPRExtraBundleBuilder LANGUAGE(string value) { Bundle.PutStringIfNotNull(() => "LANGUAGE", value); return this; }
        public SMPRExtraBundleBuilder ENABLE_DETECT_PLC_TECH() { Bundle.PutInt("ENABLE_DETECT_PLC_TECH", 1); return this; }
        public SMPRExtraBundleBuilder SOCKET_SELECTION(MdmNetworkConnectionKind? value) { Bundle.PutIntIfNotNull(() => "SOCKET_SELECTION", value.ToSMPRSocketSelection()); return this; }
    }

    //TMBL 0 Tariff
    public class SMPRTouBundleBuilder : TrnBundleBuilder
    {
        public SMPRTouBundleBuilder(ITrnBundleFactory bundleFactory)
            : base(bundleFactory)
        {
        }

        public SMPRTouBundleBuilder IPRE1_ANNUAL()
        {
            Bundle.PutStringIfNotNull(() => "IPRE1_ANNUAL", DefaultAnnualTariffItems.ToSMPRAnnualTariff());
            return this;
        }

        public SMPRTouBundleBuilder IPRE1_MONDAY(IEnumerable<TariffConfigurationV1> value) { Bundle.PutStringIfNotNull(() => "IPRE1_MONDAY", value.ToSMPRTariff()); return this; }
        public SMPRTouBundleBuilder IPRE1_TUESDAY(IEnumerable<TariffConfigurationV1> value) { Bundle.PutStringIfNotNull(() => "IPRE1_TUESDAY", value.ToSMPRTariff()); return this; }
        public SMPRTouBundleBuilder IPRE1_WEDNESDAY(IEnumerable<TariffConfigurationV1> value) { Bundle.PutStringIfNotNull(() => "IPRE1_WEDNESDAY", value.ToSMPRTariff()); return this; }
        public SMPRTouBundleBuilder IPRE1_THURSDAY(IEnumerable<TariffConfigurationV1> value) { Bundle.PutStringIfNotNull(() => "IPRE1_THURSDAY", value.ToSMPRTariff()); return this; }
        public SMPRTouBundleBuilder IPRE1_FRIDAY(IEnumerable<TariffConfigurationV1> value) { Bundle.PutStringIfNotNull(() => "IPRE1_FRIDAY", value.ToSMPRTariff()); return this; }
        public SMPRTouBundleBuilder IPRE1_SATURDAY(IEnumerable<TariffConfigurationV1> value) { Bundle.PutStringIfNotNull(() => "IPRE1_SATURDAY", value.ToSMPRTariff()); return this; }
        public SMPRTouBundleBuilder IPRE1_SUNDAY(IEnumerable<TariffConfigurationV1> value) { Bundle.PutStringIfNotNull(() => "IPRE1_SUNDAY", value.ToSMPRTariff()); return this; }
        public SMPRTouBundleBuilder IPRE1_HOLIDAY(IEnumerable<TariffConfigurationV1> value) { Bundle.PutStringIfNotNull(() => "IPRE1_HOLIDAY", value.ToSMPRTariff()); return this; }
    }

    public class SMPRSubstitutionBundleBuilder : TrnBundleBuilder
    {
        public SMPRSubstitutionBundleBuilder(ITrnBundleFactory bundleFactory)
            : base(bundleFactory)
        {
        }

        public SMPRSubstitutionBundleBuilder RIM_A1_CUR(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A1_CUR", value.ToSMPRUintAsString()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_A2_CUR(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A2_CUR", value.ToSMPRUintAsString()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_A3_CUR(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A3_CUR", value.ToSMPRUintAsString()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_A4_CUR(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A4_CUR", value.ToSMPRUintAsString()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_A5_CUR(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A5_CUR", value.ToSMPRUintAsString()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_A6_CUR(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A6_CUR", value.ToSMPRUintAsString()); return this; }

        public SMPRSubstitutionBundleBuilder RIM_A1_PRE(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A1_PRE", value.ToSMPRUintAsString()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_A2_PRE(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A2_PRE", value.ToSMPRUintAsString()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_A3_PRE(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A3_PRE", value.ToSMPRUintAsString()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_A4_PRE(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A4_PRE", value.ToSMPRUintAsString()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_A5_PRE(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A5_PRE", value.ToSMPRUintAsString()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_A6_PRE(uint? value) { Bundle.PutStringIfNotNull(() => "RIM_A6_PRE", value.ToSMPRUintAsString()); return this; }

        public SMPRSubstitutionBundleBuilder RIM_TS_CUR(DateTime? value) { Bundle.PutStringIfNotNull(() => "RIM_TS_CUR", value.ToSMPRddMMyyHHmmssIfNotNull()); return this; }
        public SMPRSubstitutionBundleBuilder RIM_TS_PRE(DateTime? value) { Bundle.PutStringIfNotNull(() => "RIM_TS_PRE", value.ToSMPRddMMyyHHmmssIfNotNull()); return this; }
    }

    public class SMPRTraderBundleBuilder : TrnBundleBuilder
    {
        public SMPRTraderBundleBuilder(ITrnBundleFactory bundleFactory)
            : base(bundleFactory)
        {
        }

        public SMPRTraderBundleBuilder TRADER_NAME(string value) { Bundle.PutStringIfNotNull(() => "TRADER_NAME", value); return this; }
        public SMPRTraderBundleBuilder TRADER_PHONE(string value) { Bundle.PutStringIfNotNull(() => "TRADER_PHONE", value); return this; }
        public SMPRTraderBundleBuilder EID_CUSTOMER(string value) { Bundle.PutStringIfNotNull(() => "EID_CUSTOMER", value); return this; }
        public SMPRTraderBundleBuilder CONTRACT_START_DATE(DateTime? value) { Bundle.PutStringIfNotNull(() => "CONTRACT_START_DATE", value.ToSMPRddMMyyIfNotNull()); return this; }
        public SMPRTraderBundleBuilder MESSAGE_1(string value) { Bundle.PutStringIfNotNull(() => "MESSAGE_1", value); return this; }
        public SMPRTraderBundleBuilder MESSAGE_2(string value) { Bundle.PutStringIfNotNull(() => "MESSAGE_2", value); return this; }
        public SMPRTraderBundleBuilder MESSAGE_3(string value) { Bundle.PutStringIfNotNull(() => "MESSAGE_3", value); return this; }
        public SMPRTraderBundleBuilder MESSAGE_4(string value) { Bundle.PutStringIfNotNull(() => "MESSAGE_4", value); return this; }
        public SMPRTraderBundleBuilder MESSAGE_5(string value) { Bundle.PutStringIfNotNull(() => "MESSAGE_5", value); return this; }
    }
}