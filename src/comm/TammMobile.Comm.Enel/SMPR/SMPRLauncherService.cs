using System;
using System.Threading.Tasks;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions.Collections;
using Terranova.CrossPlatform.Core.Diagnostics;
using static TammMobile.Comm.Enel.SMPR.SMPRConstants;

namespace TammMobile.Comm.Enel.SMPR
{
    public interface ISMPRLauncherService
    {
        ISMPRRequest AccountTransfer();
        ISMPRRequest ContractDataVariations();
        ISMPRRequest CurrentPeriodReading();
        ISMPRRequest DiagnosticsReset();
        ISMPRRequest GetRequestEmergencySubstitution();
        ISMPRRequest Installation();
        ISMPRRequest PreviousPeriodReading();
        ISMPRRequest Removal();
        ISMPRRequest Reprogramming();
        ISMPRRequest TariffReprogramming();
        ISMPRRequest DeviceDisplayReprogramming();
        ISMPRRequest DeviceLanguageReprogramming();
        ISMPRRequest SupplyActivationPostArrearage();
        ISMPRRequest SupplyActivation();
        ISMPRRequest SupplyDisconnectionForArrearage();
        ISMPRRequest SupplyDisconnection();
        ISMPRRequest SupplyReductionForArrearage();

        Task<ISMPRResponse> PerformRequest(ISMPRRequest request, ITrnLogger logger);
        TaskCompletionSource<ITrnBundle> CompletionSource { get; }
    }

    public abstract class SMPRLauncherService : ISMPRLauncherService
    {
        protected string DefaultEnelSmartModulePackageName = SMPRConstants.DefaultEnelSmartModulePackageName;

        protected string DefaultEnelSmartModuleIntentAction = SMPRConstants.DefaultEnelSmartModuleIntentAction;

        protected ITrnBundleFactory BundleFactory { get; }

        public SMPRLauncherService(ITrnBundleFactory bundleFactory)
        {
            BundleFactory = bundleFactory;
        }

        public ISMPRRequest Installation()
        {
            return new SMPRRequest(InstallationCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                if (request.Kapi.HasValue && request.Kasi.HasValue)
                    builder.AddADAPTER_REQ(request.Kapi.Value, request.Kasi.Value);

                builder.AddMEASUREMENT_POINT_REQ(request);

                builder.AddSUPPLY_REQ(request.DisconnectableSupply, request.PowerReductionFactor);
                builder.AddTARIFF(request.SupplyType, request.TariffCode);

                builder.AddEXTRA_BUNDLE
                (x => x
                    .SAMPLE_FREQUENCY(request.LoadProfileSamplingFrequency.Value)
                    .ACTIVATION_DATE(request.SupplyStartDate)
                    .DEACTIVATION_DATE(request.SupplyEndDate)
                    .STATUS(request.SupplyStatus)
                    .INITIAL_DATE(request.BillingStartDate)
                    .PERIODICITY(request.BillingPeriodicity)
                    .TSEN(request.Tsen)
                    .CALENDAR_CODE(request.CalendarCode)
                    .PEGI_CODE(request.PegiCode)
                    .DISPLAY_CODE(request.DeviceDisplayCode)
                    .SOCKET_SELECTION(request.NetworkConnectionKind)
                );

                builder.AddSUBSTITUTION
                (x => x
                    .RIM_A1_CUR(request.RemovalReadingsActiveEnergyT1)
                    .RIM_A2_CUR(request.RemovalReadingsActiveEnergyT2)
                    .RIM_A3_CUR(request.RemovalReadingsActiveEnergyT3)
                    .RIM_A4_CUR(request.RemovalReadingsActiveEnergyT4)
                    .RIM_A5_CUR(request.RemovalReadingsActiveEnergyT5)
                    .RIM_A6_CUR(request.RemovalReadingsActiveEnergyT6)
                    .RIM_TS_CUR(request.RemovalReadingsTimestamp)
                    .RIM_A1_PRE(request.LastBillingReadingsActiveEnergyT1)
                    .RIM_A2_PRE(request.LastBillingReadingsActiveEnergyT2)
                    .RIM_A3_PRE(request.LastBillingReadingsActiveEnergyT3)
                    .RIM_A4_PRE(request.LastBillingReadingsActiveEnergyT4)
                    .RIM_A5_PRE(request.LastBillingReadingsActiveEnergyT5)
                    .RIM_A6_PRE(request.LastBillingReadingsActiveEnergyT6)
                    .RIM_TS_PRE(request.LastBillingReadingsTimestamp)
                );

                builder.AddTRADER
                (x => x
                    .TRADER_NAME(request.DeviceDisplayTraderDescription)
                    .TRADER_PHONE(request.DeviceDisplayTraderPhoneNumber)
                    .EID_CUSTOMER(request.DeviceDisplayCustomerCode)
                    .CONTRACT_START_DATE(request.DeviceDisplaySupplyContractStartDate)
                    .MESSAGE_1(request.DeviceDisplayCustomMessage1)
                    .MESSAGE_2(request.DeviceDisplayCustomMessage2)
                    .MESSAGE_3(request.DeviceDisplayCustomMessage3)
                    .MESSAGE_4(request.DeviceDisplayCustomMessage4)
                    .MESSAGE_5(request.DeviceDisplayCustomMessage5)
                );

                builder.AddTOU_BUNDLE(request);

                return builder.Bundle;
            });
        }

        public ISMPRRequest GetRequestEmergencySubstitution() => Installation();

        public ISMPRRequest SupplyActivation()
        {
            return new SMPRRequest(SupplyActivationCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                if (request.Kapi.HasValue && request.Kasi.HasValue)
                    builder.AddADAPTER_REQ(request.Kapi.Value, request.Kasi.Value);

                builder.AddMEASUREMENT_POINT_REQ(request);

                builder.AddSUPPLY_REQ(request.DisconnectableSupply, request.PowerReductionFactor);
                builder.AddTARIFF(request.SupplyType, request.TariffCode);

                builder.AddEXTRA_BUNDLE
                (x => x
                    .SAMPLE_FREQUENCY(request.LoadProfileSamplingFrequency.Value)
                    .ACTIVATION_DATE(request.SupplyStartDate)
                    .DEACTIVATION_DATE(request.SupplyEndDate)
                    .STATUS(request.SupplyStatus)
                    .INITIAL_DATE(request.BillingStartDate)
                    .PERIODICITY(request.BillingPeriodicity)
                    .TSEN(request.Tsen)
                    .CALENDAR_CODE(request.CalendarCode)
                    .PEGI_CODE(request.PegiCode)
                    .DISPLAY_CODE(request.DeviceDisplayCode)
                    .ENABLE_DETECT_PLC_TECH()
                );

                builder.AddTRADER
                (x => x
                    .TRADER_NAME(request.DeviceDisplayTraderDescription)
                    .TRADER_PHONE(request.DeviceDisplayTraderPhoneNumber)
                    .EID_CUSTOMER(request.DeviceDisplayCustomerCode)
                    .CONTRACT_START_DATE(request.DeviceDisplaySupplyContractStartDate)
                    .MESSAGE_1(request.DeviceDisplayCustomMessage1)
                    .MESSAGE_2(request.DeviceDisplayCustomMessage2)
                    .MESSAGE_3(request.DeviceDisplayCustomMessage3)
                    .MESSAGE_4(request.DeviceDisplayCustomMessage4)
                    .MESSAGE_5(request.DeviceDisplayCustomMessage5)
                );

                builder.AddTOU_BUNDLE(request);

                return builder.Bundle;
            });
        }

        public ISMPRRequest Reprogramming()
        {
            return new SMPRRequest(ReprogrammingCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                if (request.Kapi.HasValue && request.Kasi.HasValue)
                    builder.AddADAPTER_REQ(request.Kapi.Value, request.Kasi.Value);

                builder.AddMEASUREMENT_POINT_REQ(request);

                builder.AddSUPPLY_REQ(request.DisconnectableSupply, request.PowerReductionFactor);
                builder.AddTARIFF(request.SupplyType, request.TariffCode);

                builder.AddEXTRA_BUNDLE
                (x => x
                    .SAMPLE_FREQUENCY(request.LoadProfileSamplingFrequency.Value)
                    .ACTIVATION_DATE(request.SupplyStartDate)
                    .DEACTIVATION_DATE(request.SupplyEndDate)
                    .STATUS(request.SupplyStatus)
                    .INITIAL_DATE(request.BillingStartDate)
                    .PERIODICITY(request.BillingPeriodicity)
                    .TSEN(request.Tsen)
                    .CALENDAR_CODE(request.CalendarCode)
                    .PEGI_CODE(request.PegiCode)
                    .DISPLAY_CODE(request.DeviceDisplayCode)
                    .ENABLE_DETECT_PLC_TECH()
                );

                builder.AddTRADER
                (x => x
                    .TRADER_NAME(request.DeviceDisplayTraderDescription)
                    .TRADER_PHONE(request.DeviceDisplayTraderPhoneNumber)
                    .EID_CUSTOMER(request.DeviceDisplayCustomerCode)
                    .CONTRACT_START_DATE(request.DeviceDisplaySupplyContractStartDate)
                    .MESSAGE_1(request.DeviceDisplayCustomMessage1)
                    .MESSAGE_2(request.DeviceDisplayCustomMessage2)
                    .MESSAGE_3(request.DeviceDisplayCustomMessage3)
                    .MESSAGE_4(request.DeviceDisplayCustomMessage4)
                    .MESSAGE_5(request.DeviceDisplayCustomMessage5)
                );

                builder.AddTOU_BUNDLE(request);

                return builder.Bundle;
            });
        }

        public ISMPRRequest TariffReprogramming()
        {
            return new SMPRRequest(TariffReprogrammingCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                builder.AddTARIFF(request.SupplyType, request.TariffCode);

                builder.AddEXTRA_BUNDLE
                (x => x
                    .ACTIVATION_DATE(request.SupplyStartDate)
                    .DEACTIVATION_DATE(request.SupplyEndDate)
                    .STATUS(request.SupplyStatus)
                    .INITIAL_DATE(request.BillingStartDate)
                    .PERIODICITY(request.BillingPeriodicity)
                    .PEGI_CODE(request.PegiCode)
                    .DISPLAY_CODE(request.DeviceDisplayCode)
                    .ENABLE_DETECT_PLC_TECH()
                );

                builder.AddTRADER
                (x => x
                    .TRADER_NAME(request.DeviceDisplayTraderDescription)
                    .TRADER_PHONE(request.DeviceDisplayTraderPhoneNumber)
                    .EID_CUSTOMER(request.DeviceDisplayCustomerCode)
                    .CONTRACT_START_DATE(request.DeviceDisplaySupplyContractStartDate)
                    .MESSAGE_1(request.DeviceDisplayCustomMessage1)
                    .MESSAGE_2(request.DeviceDisplayCustomMessage2)
                    .MESSAGE_3(request.DeviceDisplayCustomMessage3)
                    .MESSAGE_4(request.DeviceDisplayCustomMessage4)
                    .MESSAGE_5(request.DeviceDisplayCustomMessage5)
                );

                builder.AddTOU_BUNDLE(request);

                return builder.Bundle;
            });
        }

        public ISMPRRequest DeviceDisplayReprogramming()
        {
            return new SMPRRequest(DeviceDisplayReprogrammingCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                builder.AddTARIFF(request.SupplyType, request.TariffCode);

                builder.AddEXTRA_BUNDLE
                (x => x
                    .STATUS(request.SupplyStatus)
                    .PEGI_CODE(request.PegiCode)
                    .DISPLAY_CODE(request.DeviceDisplayCode)
                    .ENABLE_DETECT_PLC_TECH()
                );

                builder.AddTRADER
                (x => x
                    .TRADER_NAME(request.DeviceDisplayTraderDescription)
                    .TRADER_PHONE(request.DeviceDisplayTraderPhoneNumber)
                    .EID_CUSTOMER(request.DeviceDisplayCustomerCode)
                    .CONTRACT_START_DATE(request.DeviceDisplaySupplyContractStartDate)
                    .MESSAGE_1(request.DeviceDisplayCustomMessage1)
                    .MESSAGE_2(request.DeviceDisplayCustomMessage2)
                    .MESSAGE_3(request.DeviceDisplayCustomMessage3)
                    .MESSAGE_4(request.DeviceDisplayCustomMessage4)
                    .MESSAGE_5(request.DeviceDisplayCustomMessage5)
                );

                builder.AddTOU_BUNDLE(request);

                return builder.Bundle;
            });
        }

        public ISMPRRequest DeviceLanguageReprogramming()
        {
            return new SMPRRequest(DeviceLanguageReprogrammingCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                builder.AddEXTRA_BUNDLE(x => x.LANGUAGE(request.DeviceSelectedLanguage));

                return builder.Bundle;
            });
        }

        public ISMPRRequest SupplyActivationPostArrearage()
        {
            return new SMPRRequest(SupplyActivationPostArrearageCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                if (request.Kapi.HasValue && request.Kasi.HasValue)
                    builder.AddADAPTER_REQ(request.Kapi.Value, request.Kasi.Value);

                builder.AddMEASUREMENT_POINT_REQ(request);

                builder.AddSUPPLY_REQ(request.DisconnectableSupply, request.PowerReductionFactor);
                builder.AddTARIFF(request.SupplyType, request.TariffCode);

                builder.AddEXTRA_BUNDLE
                (x => x
                    .SAMPLE_FREQUENCY(request.LoadProfileSamplingFrequency.Value)
                    .ACTIVATION_DATE(request.SupplyStartDate)
                    .DEACTIVATION_DATE(request.SupplyEndDate)
                    .STATUS(request.SupplyStatus)
                    .INITIAL_DATE(request.BillingStartDate)
                    .PERIODICITY(request.BillingPeriodicity)
                    .TSEN(request.Tsen)
                    .CALENDAR_CODE(request.CalendarCode)
                    .PEGI_CODE(request.PegiCode)
                    .DISPLAY_CODE(request.DeviceDisplayCode)
                    .ENABLE_DETECT_PLC_TECH()
                );

                builder.AddTRADER
                (x => x
                    .TRADER_NAME(request.DeviceDisplayTraderDescription)
                    .TRADER_PHONE(request.DeviceDisplayTraderPhoneNumber)
                    .EID_CUSTOMER(request.DeviceDisplayCustomerCode)
                    .CONTRACT_START_DATE(request.DeviceDisplaySupplyContractStartDate)
                    .MESSAGE_1(request.DeviceDisplayCustomMessage1)
                    .MESSAGE_2(request.DeviceDisplayCustomMessage2)
                    .MESSAGE_3(request.DeviceDisplayCustomMessage3)
                    .MESSAGE_4(request.DeviceDisplayCustomMessage4)
                    .MESSAGE_5(request.DeviceDisplayCustomMessage5)
                );

                builder.AddTOU_BUNDLE(request);

                return builder.Bundle;
            });
        }

        public ISMPRRequest SupplyDisconnection()
        {
            return new SMPRRequest(SupplyDisconnectionCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                if (request.Kapi.HasValue && request.Kasi.HasValue)
                    builder.AddADAPTER_REQ(request.Kapi.Value, request.Kasi.Value);

                builder.AddMEASUREMENT_POINT_REQ(request);

                builder.AddSUPPLY_REQ(request.PowerReductionFactor);
                builder.AddTARIFF(request.SupplyType, request.TariffCode);

                builder.AddEXTRA_BUNDLE
                (x => x
                    .SAMPLE_FREQUENCY(request.LoadProfileSamplingFrequency.Value)
                    .ACTIVATION_DATE(request.SupplyStartDate)
                    .DEACTIVATION_DATE(request.SupplyEndDate)
                    .STATUS(request.SupplyStatus)
                    .INITIAL_DATE(request.BillingStartDate)
                    .PERIODICITY(request.BillingPeriodicity)
                    .TSEN(request.Tsen)
                    .CALENDAR_CODE(request.CalendarCode)
                    .PEGI_CODE(request.PegiCode)
                    .DISPLAY_CODE(request.DeviceDisplayCode)
                    .ENABLE_DETECT_PLC_TECH()
                );

                builder.AddTRADER
                (x => x
                    .TRADER_NAME(request.DeviceDisplayTraderDescription)
                    .TRADER_PHONE(request.DeviceDisplayTraderPhoneNumber)
                    .EID_CUSTOMER(request.DeviceDisplayCustomerCode)
                    .CONTRACT_START_DATE(request.DeviceDisplaySupplyContractStartDate)
                    .MESSAGE_1(request.DeviceDisplayCustomMessage1)
                    .MESSAGE_2(request.DeviceDisplayCustomMessage2)
                    .MESSAGE_3(request.DeviceDisplayCustomMessage3)
                    .MESSAGE_4(request.DeviceDisplayCustomMessage4)
                    .MESSAGE_5(request.DeviceDisplayCustomMessage5)
                );

                builder.AddTOU_BUNDLE(request);

                return builder.Bundle;
            });
        }

        public ISMPRRequest SupplyDisconnectionForArrearage()
        {
            return new SMPRRequest(SupplyDisconnectionForArrearageCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                if (request.Kapi.HasValue && request.Kasi.HasValue)
                    builder.AddADAPTER_REQ(request.Kapi.Value, request.Kasi.Value);

                builder.AddMEASUREMENT_POINT_REQ(request);

                builder.AddSUPPLY_REQ(request.PowerReductionFactor);
                builder.AddTARIFF(request.SupplyType, request.TariffCode);

                builder.AddEXTRA_BUNDLE
                (x => x
                    .SAMPLE_FREQUENCY(request.LoadProfileSamplingFrequency.Value)
                    .ACTIVATION_DATE(request.SupplyStartDate)
                    .DEACTIVATION_DATE(request.SupplyEndDate)
                    .STATUS(request.SupplyStatus)
                    .INITIAL_DATE(request.BillingStartDate)
                    .PERIODICITY(request.BillingPeriodicity)
                    .TSEN(request.Tsen)
                    .CALENDAR_CODE(request.CalendarCode)
                    .PEGI_CODE(request.PegiCode)
                    .DISPLAY_CODE(request.DeviceDisplayCode)
                    .ENABLE_DETECT_PLC_TECH()
                );

                builder.AddTRADER
                (x => x
                    .TRADER_NAME(request.DeviceDisplayTraderDescription)
                    .TRADER_PHONE(request.DeviceDisplayTraderPhoneNumber)
                    .EID_CUSTOMER(request.DeviceDisplayCustomerCode)
                    .CONTRACT_START_DATE(request.DeviceDisplaySupplyContractStartDate)
                    .MESSAGE_1(request.DeviceDisplayCustomMessage1)
                    .MESSAGE_2(request.DeviceDisplayCustomMessage2)
                    .MESSAGE_3(request.DeviceDisplayCustomMessage3)
                    .MESSAGE_4(request.DeviceDisplayCustomMessage4)
                    .MESSAGE_5(request.DeviceDisplayCustomMessage5)
                );

                builder.AddTOU_BUNDLE(request);

                return builder.Bundle;
            });
        }

        public ISMPRRequest ContractDataVariations()
        {
            return new SMPRRequest(ContractDataVariationsCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                if (request.Kapi.HasValue && request.Kasi.HasValue)
                    builder.AddADAPTER_REQ(request.Kapi.Value, request.Kasi.Value);

                builder.AddMEASUREMENT_POINT_REQ(request);

                builder.AddSUPPLY_REQ(request.DisconnectableSupply, request.PowerReductionFactor);
                builder.AddTARIFF(request.SupplyType, request.TariffCode);

                builder.AddEXTRA_BUNDLE
                (x => x
                    .SAMPLE_FREQUENCY(request.LoadProfileSamplingFrequency.Value)
                    .ACTIVATION_DATE(request.SupplyStartDate)
                    .DEACTIVATION_DATE(request.SupplyEndDate)
                    .STATUS(request.SupplyStatus)
                    .INITIAL_DATE(request.BillingStartDate)
                    .PERIODICITY(request.BillingPeriodicity)
                    .TSEN(request.Tsen)
                    .CALENDAR_CODE(request.CalendarCode)
                    .PEGI_CODE(request.PegiCode)
                    .DISPLAY_CODE(request.DeviceDisplayCode)
                    .ENABLE_DETECT_PLC_TECH()
                );

                builder.AddTRADER
                (x => x
                    .TRADER_NAME(request.DeviceDisplayTraderDescription)
                    .TRADER_PHONE(request.DeviceDisplayTraderPhoneNumber)
                    .EID_CUSTOMER(request.DeviceDisplayCustomerCode)
                    .CONTRACT_START_DATE(request.DeviceDisplaySupplyContractStartDate)
                    .MESSAGE_1(request.DeviceDisplayCustomMessage1)
                    .MESSAGE_2(request.DeviceDisplayCustomMessage2)
                    .MESSAGE_3(request.DeviceDisplayCustomMessage3)
                    .MESSAGE_4(request.DeviceDisplayCustomMessage4)
                    .MESSAGE_5(request.DeviceDisplayCustomMessage5)
                );

                builder.AddTOU_BUNDLE(request);

                return builder.Bundle;
            });
        }

        public ISMPRRequest SupplyReductionForArrearage()
        {
            return new SMPRRequest(SupplyReductionForArrearageCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                if (request.Kapi.HasValue && request.Kasi.HasValue)
                    builder.AddADAPTER_REQ(request.Kapi.Value, request.Kasi.Value);

                builder.AddMEASUREMENT_POINT_REQ(request);

                builder.AddSUPPLY_REQ(request.DisconnectableSupply, request.PowerReductionFactor);
                builder.AddTARIFF(request.SupplyType, request.TariffCode);

                builder.AddEXTRA_BUNDLE
                (x => x
                    .SAMPLE_FREQUENCY(request.LoadProfileSamplingFrequency.Value)
                    .ACTIVATION_DATE(request.SupplyStartDate)
                    .DEACTIVATION_DATE(request.SupplyEndDate)
                    .STATUS(request.SupplyStatus)
                    .INITIAL_DATE(request.BillingStartDate)
                    .PERIODICITY(request.BillingPeriodicity)
                    .TSEN(request.Tsen)
                    .CALENDAR_CODE(request.CalendarCode)
                    .PEGI_CODE(request.PegiCode)
                    .DISPLAY_CODE(request.DeviceDisplayCode)
                    .ENABLE_DETECT_PLC_TECH()
                );

                builder.AddTRADER
                (x => x
                    .TRADER_NAME(request.DeviceDisplayTraderDescription)
                    .TRADER_PHONE(request.DeviceDisplayTraderPhoneNumber)
                    .EID_CUSTOMER(request.DeviceDisplayCustomerCode)
                    .CONTRACT_START_DATE(request.DeviceDisplaySupplyContractStartDate)
                    .MESSAGE_1(request.DeviceDisplayCustomMessage1)
                    .MESSAGE_2(request.DeviceDisplayCustomMessage2)
                    .MESSAGE_3(request.DeviceDisplayCustomMessage3)
                    .MESSAGE_4(request.DeviceDisplayCustomMessage4)
                    .MESSAGE_5(request.DeviceDisplayCustomMessage5)
                );

                builder.AddTOU_BUNDLE(request);

                return builder.Bundle;
            });
        }

        public ISMPRRequest Removal()
        {
            return new SMPRRequest(RemovalCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                builder.AddEXTRA_BUNDLE(x => x.ENABLE_DETECT_PLC_TECH());

                return builder.Bundle;
            });
        }

        public ISMPRRequest DiagnosticsReset()
        {
            return new SMPRRequest(DiagnosticsResetCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                if (request.Kapi.HasValue && request.Kasi.HasValue)
                    builder.AddADAPTER_REQ(request.Kapi.Value, request.Kasi.Value);

                builder.AddEXTRA_BUNDLE(x => x.ENABLE_DETECT_PLC_TECH());

                return builder.Bundle;
            });
        }

        public ISMPRRequest PreviousPeriodReading()
        {
            return new SMPRRequest(PreviousPeriodReadingCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                builder.AddEXTRA_BUNDLE(x => x.ENABLE_DETECT_PLC_TECH());

                return builder.Bundle;
            });
        }

        public ISMPRRequest CurrentPeriodReading()
        {
            return new SMPRRequest(CurrentPeriodReadingCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                builder.AddEXTRA_BUNDLE(x => x.ENABLE_DETECT_PLC_TECH());

                return builder.Bundle;
            });
        }

        public ISMPRRequest AccountTransfer()
        {
            return new SMPRRequest(AccountTransferCommand, request =>
            {
                var builder = new SMPRRequestBuilder(request, BundleFactory);

                builder.AddMETER_EXT(request.MeterCode, request.MeterSerialNumber);

                builder.AddK2_BUNDLE(request.K1, request.K2);

                builder.AddEXTRA_BUNDLE(x => x.ENABLE_DETECT_PLC_TECH());

                return builder.Bundle;
            });
        }

        //TMBL SM-PR Invoke SmartModule
        public async Task<ISMPRResponse> PerformRequest(ISMPRRequest request, ITrnLogger logger)
        {
            using (var trace = logger.Tracing(TMLogTag.ThirdParty))
            {
                try
                {
                    var response = await OnInvokeSmartModuleAsync(request, logger).ConfigureAwait(false);
                    return response;
                }
                catch (Exception ex)
                {
                    logger.WriteError(ex);
                    throw;
                }
            }
        }

        protected abstract Task<ISMPRResponse> OnInvokeSmartModuleAsync(ISMPRRequest request, ITrnLogger logger);

        public TaskCompletionSource<ITrnBundle> CompletionSource { get; protected set; }

        public void Cancel()
        {
            CompletionSource?.TrySetResult(null);
        }

        public void SetResult(ITrnBundle result)
        {
            CompletionSource?.TrySetResult(result);
        }
    }
}