#if DEBUG_TEST_FEATURES
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Devices.Electric.SMPR.Tariff;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.Simulation
{
    //TMBL SM-PR SIMULATE ViewModel 
    public partial class SMPRSimulationViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        protected const int PODMinLength = 14;
        protected const int PODMaxLength = 16;
        private readonly Lazy<ISMPRLauncherService> _svcSMPRLauncher;
        private readonly Lazy<ISMPRSimulationResponseProvider> _responseProvider;

        public SMPRSimulationViewModel(ITrnNavigationService navigationService,
                                        ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                        Lazy<ISMPRLauncherService> svcSMPRLauncher,
                                        Lazy<ISMPRSimulationResponseProvider> responseProvider)
            : base(navigationService, uowFactory)
        {
            DialogCanBeCanceled = true;

            _svcSMPRLauncher = svcSMPRLauncher;
            _responseProvider = responseProvider;
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                IsMainTabSelected = true;

                IEnumerable<TrnUIEnumValue<SMPRResultCode>> resultCodes = Enum.GetValues(typeof(SMPRResultCode))
                    .OfType<SMPRResultCode>()
                    .Select(x => new TrnUIEnumValue<SMPRResultCode>(x, UnitOfWork.Resources));

                ResultCodes = resultCodes.ToList();

                DisconnectableSupplyItems = new List<TrnUIEnumValue<TMDisconnectableSupply>>
                {
                    new TrnUIEnumValue<TMDisconnectableSupply>(TMDisconnectableSupply.Allowed, UnitOfWork.Resources),
                    new TrnUIEnumValue<TMDisconnectableSupply>(TMDisconnectableSupply.NotAllowed, UnitOfWork.Resources)
                };

                SupplyTypes = new List<TrnUIEnumValue<DeviceElectricSupplyKind>>
                {
                    new TrnUIEnumValue<DeviceElectricSupplyKind>(DeviceElectricSupplyKind.Bidirectional, UnitOfWork.Resources),
                    new TrnUIEnumValue<DeviceElectricSupplyKind>(DeviceElectricSupplyKind.Unidirectional, UnitOfWork.Resources)
                };

                var languages = SMPRConstants.AllowedLanguages.Select(x => new TrnUIEnumValue<MdmDeviceLanguage>(x, UnitOfWork.Resources));
                Languages = new List<TrnUIEnumValue<MdmDeviceLanguage>>(languages);


                SampleFrequencies = new List<uint?> { 15, 30, 60 };

                SupplyStatuses = new List<TrnUIEnumValue<MdmSupplyStatus>>
                {
                    new TrnUIEnumValue<MdmSupplyStatus>(MdmSupplyStatus.Activated, UnitOfWork.Resources),
                    new TrnUIEnumValue<MdmSupplyStatus>(MdmSupplyStatus.Disconnected, UnitOfWork.Resources)
                };

                BillingPeriodicities = new List<uint?> { 1, 2, 3, 4, 6, 12 };

                Tsens = new List<uint?> { 0, 1, 64, 128, 255 };

                var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();

                WeekTariffConfiguration = new SMPRWeekTariffConfigurationViewModel(Navigation, uowFactory);
                WeekTariffConfiguration.Initialize(parameters);

                ProceedCommand = new TrnTaskDelegateCommand(ProceedAsync);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SMPRActivityBaseViewModel Activity { get; protected set; }

        private bool IsSerialNumberNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => true,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => true,
                SMPRDataReadingPageViewModel _ => true,
                SMPRDiagnosticsResetViewModel _ => true,
                SMPRDisplayReprogrammingPageViewModel _ => true,
                SMPREmergencySubstitutionPageViewModel _ => false,
                SMPRInstallationPageViewModel _ => false,
                SMPRLanguageReprogrammingViewModel _ => true,
                SMPRPreviousPeriodReadingsPageViewModel _ => true,
                SMPRRemovalPageViewModel _ => true,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => true,
                _ => true
            };
        }

        private bool IsDeviceKeysNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => true,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => true,
                SMPRDataReadingPageViewModel _ => true,
                SMPRDiagnosticsResetViewModel _ => true,
                SMPRDisplayReprogrammingPageViewModel _ => true,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => false,
                SMPRLanguageReprogrammingViewModel _ => true,
                SMPRPreviousPeriodReadingsPageViewModel _ => true,
                SMPRRemovalPageViewModel _ => true,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => true,
                _ => true
            };
        }

        private bool IsKapiKasiNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => false,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => false,
                _ => true
            };
        }

        private bool IsDisconnectableSupplyNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => false,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => false,
                _ => true
            };
        }

        private bool IsPODNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => false,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => true,
                _ => true
            };
        }

        private bool IsAvailableAndContractualPowersNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => false,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => true,
                _ => true
            };
        }

        private bool IsReductionFactorNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => false,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => false,
                SMPRTariffReprogrammingPageViewModel _ => true,
                _ => true
            };
        }

        private bool IsTariffCodeNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => true,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => true,
                _ => true
            };
        }

        private bool IsTariffConfigurationsNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => true,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => true,
                _ => true
            };
        }

        private bool IsSupplyTypeNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => true,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => true,
                _ => true
            };
        }

        private bool IsLanguageNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => false,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => false,
                SMPREmergencySubstitutionPageViewModel _ => false,
                SMPRInstallationPageViewModel _ => false,
                SMPRLanguageReprogrammingViewModel _ => true,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => false,
                SMPRSupplyActivationPostArrearageViewModel _ => false,
                SMPRSupplyDisconnectionForArrearageViewModel _ => false,
                SMPRSupplyDisconnectionPageViewModel _ => false,
                SMPRSupplyReductionForArrearagePageViewModel _ => false,
                SMPRTariffReprogrammingPageViewModel _ => false,
                _ => true
            };
        }

        private bool IsTraderPropertiesNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => true,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => true,
                _ => true
            };
        }

        private bool IsMainSecondGenerationPropertiesNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => true,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => true,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => true,
                SMPRSupplyActivationPageViewModel _ => true,
                SMPRSupplyActivationPostArrearageViewModel _ => true,
                SMPRSupplyDisconnectionForArrearageViewModel _ => true,
                SMPRSupplyDisconnectionPageViewModel _ => true,
                SMPRSupplyReductionForArrearagePageViewModel _ => true,
                SMPRTariffReprogrammingPageViewModel _ => true,
                _ => true
            };
        }

        private bool IsRemovalReadingsNeeded()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => false,
                SMPRContractDataVariationsPageViewModel _ => false,
                SMPRCurrentPeriodReadingsPageViewModel _ => false,
                SMPRDataReadingPageViewModel _ => false,
                SMPRDiagnosticsResetViewModel _ => false,
                SMPRDisplayReprogrammingPageViewModel _ => false,
                SMPREmergencySubstitutionPageViewModel _ => true,
                SMPRInstallationPageViewModel _ => true,
                SMPRLanguageReprogrammingViewModel _ => false,
                SMPRPreviousPeriodReadingsPageViewModel _ => false,
                SMPRRemovalPageViewModel _ => false,
                SMPRReprogrammingPageViewModel _ => false,
                SMPRSupplyActivationPageViewModel _ => false,
                SMPRSupplyActivationPostArrearageViewModel _ => false,
                SMPRSupplyDisconnectionForArrearageViewModel _ => false,
                SMPRSupplyDisconnectionPageViewModel _ => false,
                SMPRSupplyReductionForArrearagePageViewModel _ => false,
                SMPRTariffReprogrammingPageViewModel _ => false,
                _ => true
            };
        }

        private bool InterestedToPreviousReadings()
        {
            return Activity switch
            {
                SMPRPreviousPeriodReadingsPageViewModel _ => true,
                _ => false
            };
        }

        private string GetActivityCode()
        {
            return Activity switch
            {
                SMPRAccountTransferPageViewModel _ => MdmCommandCode.AccountTransfer,
                SMPRContractDataVariationsPageViewModel _ => MdmCommandCode.ContractDataVariations,
                SMPRCurrentPeriodReadingsPageViewModel _ => MdmCommandCode.TotalizersReading,
                SMPRDataReadingPageViewModel _ => MdmCommandCode.TotalizersReading,
                SMPRDiagnosticsResetViewModel _ => MdmCommandCode.DiagnosticsReset,
                SMPRDisplayReprogrammingPageViewModel _ => MdmCommandCode.DeviceDisplayReprogramming,
                SMPREmergencySubstitutionPageViewModel _ => MdmCommandCode.Installation,
                SMPRInstallationPageViewModel _ => MdmCommandCode.Installation,
                SMPRLanguageReprogrammingViewModel _ => MdmCommandCode.DeviceDisplayLanguageReprogramming,
                SMPRPreviousPeriodReadingsPageViewModel _ => MdmCommandCode.TotalizersReading,
                SMPRRemovalPageViewModel _ => MdmCommandCode.Removal,
                SMPRReprogrammingPageViewModel _ => MdmCommandCode.DeviceReprogramming,
                SMPRSupplyActivationPageViewModel _ => MdmCommandCode.SupplyActivation,
                SMPRSupplyActivationPostArrearageViewModel _ => MdmCommandCode.SupplyActivationPostArrearage,
                SMPRSupplyDisconnectionForArrearageViewModel _ => MdmCommandCode.SupplyDisconnectionForArrearage,
                SMPRSupplyDisconnectionPageViewModel _ => MdmCommandCode.SupplyDisconnection,
                SMPRSupplyReductionForArrearagePageViewModel _ => MdmCommandCode.SupplyReductionForArrearage,
                SMPRTariffReprogrammingPageViewModel _ => MdmCommandCode.TariffReprogramming,
                _ => null
            };
        }

        private bool IsMandatoryButNullSerialNumber()
        {
            try
            {
                if (IsSerialNumberNeeded())
                    return METER_SERIAL_NUMBER.IsNullOrWhiteSpace();
                else
                    return false;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return true;
            }
        }

        private bool IsValidSerialNumber()
        {
            try
            {
                bool validateSerialNumber()
                {
                    bool isValid = METER_SERIAL_NUMBER?.Length == EnelHelper.SerialNumberLength;
                    if (isValid)
                    {
                        var modelName = EnelHelper.GetDeviceModelKindFromSerialNumber(METER_SERIAL_NUMBER, false);
                        isValid = modelName != DeviceModelKind.Undefined;
                    }
                    return isValid;
                }

                bool isValidSerialNumber;

                if (!IsSerialNumberNeeded())
                {
                    if (METER_SERIAL_NUMBER.IsNullOrWhiteSpace())
                        isValidSerialNumber = true;
                    else
                        isValidSerialNumber = validateSerialNumber();
                }
                else
                    isValidSerialNumber = validateSerialNumber();

                return isValidSerialNumber;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                return false;
            }
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.Add(new TMValidationMandatoryRule(nameof(METER_SERIAL_NUMBER),
                () => !IsMandatoryButNullSerialNumber(),
                "General_MessageSelectionMandatory".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(METER_SERIAL_NUMBER),
                IsValidSerialNumber,
                "General_InsertedDataInvalid".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(SUPPLY_POINT_ID),
                () => !SUPPLY_POINT_ID.IsNullOrWhiteSpace(),
                "General_MessageSelectionMandatory".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(SUPPLY_POINT_ID),
                () =>
                {
                    if (SUPPLY_POINT_ID.IsNullOrWhiteSpace())
                        return true;
                    else
                        return SUPPLY_POINT_ID.Length >= PODMinLength && SUPPLY_POINT_ID.Length <= PODMaxLength;
                }, "General_InsertedDataInvalid".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(ResultCode),
                () => ResultCode is not null,
                "General_MessageSelectionMandatory".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(EXECUTION_DATE),
                () => EXECUTION_DATE is not null,
                "General_MessageSelectionMandatory".GetClientResource()));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_AVAILABLE_1),
                () => !(IsAvailablePowerkWT1Supported && POWER_AVAILABLE_1 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_AVAILABLE_2),
                () => !(IsAvailablePowerkWT2Supported && POWER_AVAILABLE_2 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_AVAILABLE_3),
                () => !(IsAvailablePowerkWT3Supported && POWER_AVAILABLE_3 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_AVAILABLE_4),
                () => !(IsAvailablePowerkWT4Supported && POWER_AVAILABLE_4 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_AVAILABLE_5),
                () => !(IsAvailablePowerkWT5Supported && POWER_AVAILABLE_5 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_AVAILABLE_6),
                () => !(IsAvailablePowerkWT6Supported && POWER_AVAILABLE_6 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_CONTRACTUAL_1),
                () => !(IsContractualPowerkWT1Supported && POWER_CONTRACTUAL_1 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_CONTRACTUAL_2),
                () => !(IsContractualPowerkWT2Supported && POWER_CONTRACTUAL_2 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_CONTRACTUAL_3),
                () => !(IsContractualPowerkWT3Supported && POWER_CONTRACTUAL_3 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_CONTRACTUAL_4),
                () => !(IsContractualPowerkWT4Supported && POWER_CONTRACTUAL_4 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_CONTRACTUAL_5),
                () => !(IsContractualPowerkWT5Supported && POWER_CONTRACTUAL_5 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(POWER_CONTRACTUAL_6),
                () => !(IsContractualPowerkWT6Supported && POWER_CONTRACTUAL_6 is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(REDUCTION_FACTOR),
                () => !(IsPowerReductionFactorSupported && REDUCTION_FACTOR is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(SAMPLE_FREQUENCY),
                () => !(IsSampleFrequencySupported && SAMPLE_FREQUENCY is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(STATUS),
                () => !(IsSupplyStatusSupported && STATUS is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(INITIAL_DATE),
                () => !(IsBillingStartDateSupported && INITIAL_DATE is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(PERIODICITY),
                () => !(IsBillingPeriodicitySupported && PERIODICITY is null)));

            Rules.Add(new TMValidationMandatoryRule(nameof(CALENDAR_CODE),
                () => !(IsCalendarCodeSupported && CALENDAR_CODE.IsNullOrWhiteSpace())));

            Rules.Add(new TMValidationMandatoryRule(nameof(PEGI_CODE),
                () => !(IsPegiCodeSupported && PEGI_CODE.IsNullOrWhiteSpace())));

            Rules.Add(new TMValidationMandatoryRule(nameof(TARIFF_CODE),
                () => !(IsTariffCodeSupported && TARIFF_CODE.IsNullOrWhiteSpace())));

            Rules.Add(new TMValidationMandatoryRule(nameof(LANGUAGE),
               () => !(IsSelectedLanguageSupported && LANGUAGE.IsNullOrWhiteSpace())));
        }

        public override void OnDialogOpened(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnDialogOpened(parameters);

                ISMPRSimulationInfo simulationInfo = parameters.TryGetValue<ISMPRSimulationInfo>(nameof(ISMPRSimulationInfo));

                Request = simulationInfo.Request ?? throw new ArgumentException($"Invalid {nameof(ISMPRRequest)}");
                Title = simulationInfo.ActivityPerformViewModel is not null
                    ? simulationInfo.ActivityPerformViewModel.Title
                    : throw new ArgumentNullException(nameof(simulationInfo.ActivityPerformViewModel));

                Activity = simulationInfo.ActivityPerformViewModel;

                IsInterestedToPreviousReadings = InterestedToPreviousReadings();

                Bind();
                Validate();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void Bind()
        {
            BindActivityParameters();

            ResultCode = ResultCodes.FirstOrDefault(x => x.Value == SMPRResultCode.OK);

            JWT_TOKEN = Request.SMPRToken;

            METER_SERIAL_NUMBER = Request.MeterSerialNumber;
            METER_CODE = Request.MeterCode;
        }

        private void BindActivityParameters()
        {
            BindAndEnablePOD();

            BindAndEnableKapiKasi();

            BindAndEnableAvailableAndContractualPowers();

            BindAndEnableReductionFactor();

            BindAndEnableDisconnectableSupply();

            BindAndEnableSupplyType();

            BindAndEnableSelectedLanguage();

            BindAndEnableTariffCode();

            BindAndEnableTraderProperties();

            BindAndEnableMainSecondGenerationProperties();

            BindAndEnableRemovalReadings();

            BindAndEnableTariffConfigurations();

            BindReadings();
        }

        protected void BindAndEnablePOD()
        {
            var isNeeded = IsPODNeeded();

            if (isNeeded && Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                SUPPLY_POINT_ID = Request.Pod;
            }
            else
            {
                SUPPLY_POINT_ID = null;
            }

            IsPODSupported = isNeeded;
        }

        protected void BindAndEnableKapiKasi()
        {
            var isNeeded = IsKapiKasiNeeded();

            IsKapiKasiSupported = isNeeded && (Activity.UnitOfWork.Context.Stage.Device.Model.Kind.IsKapiKasiSupported());

            if (IsKapiKasiSupported)
            {
                KAPI = Request.Kapi;
                KASI = Request.Kasi;
            }
            else
            {
                KAPI = null;
                KASI = null;
            }
        }

        protected void BindAndEnableAvailableAndContractualPowers()
        {
            var isNeeded = IsAvailableAndContractualPowersNeeded();

            if (isNeeded && Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                POWER_AVAILABLE_1 = Request.AvailablePowerT1.ConvertWattToKiloWatt();
                POWER_AVAILABLE_2 = Request.AvailablePowerT2.ConvertWattToKiloWatt();
                POWER_AVAILABLE_3 = Request.AvailablePowerT3.ConvertWattToKiloWatt();
                POWER_AVAILABLE_4 = Request.AvailablePowerT4.ConvertWattToKiloWatt();
                POWER_AVAILABLE_5 = Request.AvailablePowerT5.ConvertWattToKiloWatt();
                POWER_AVAILABLE_6 = Request.AvailablePowerT6.ConvertWattToKiloWatt();

                POWER_CONTRACTUAL_1 = Request.ContractualPowerT1.ConvertWattToKiloWatt();
                POWER_CONTRACTUAL_2 = Request.ContractualPowerT2.ConvertWattToKiloWatt();
                POWER_CONTRACTUAL_3 = Request.ContractualPowerT3.ConvertWattToKiloWatt();
                POWER_CONTRACTUAL_4 = Request.ContractualPowerT4.ConvertWattToKiloWatt();
                POWER_CONTRACTUAL_5 = Request.ContractualPowerT5.ConvertWattToKiloWatt();
                POWER_CONTRACTUAL_6 = Request.ContractualPowerT6.ConvertWattToKiloWatt();
            }
            else
            {
                POWER_AVAILABLE_1 = null;
                POWER_AVAILABLE_2 = null;
                POWER_AVAILABLE_3 = null;
                POWER_AVAILABLE_4 = null;
                POWER_AVAILABLE_5 = null;
                POWER_AVAILABLE_6 = null;

                POWER_CONTRACTUAL_1 = null;
                POWER_CONTRACTUAL_2 = null;
                POWER_CONTRACTUAL_3 = null;
                POWER_CONTRACTUAL_4 = null;
                POWER_CONTRACTUAL_5 = null;
                POWER_CONTRACTUAL_6 = null;
            }

            IsAvailablePowerkWT1Supported = isNeeded;
            IsAvailablePowerkWT2Supported = isNeeded;
            IsAvailablePowerkWT3Supported = isNeeded;
            IsAvailablePowerkWT4Supported = isNeeded;
            IsAvailablePowerkWT5Supported = isNeeded;
            IsAvailablePowerkWT6Supported = isNeeded;
            IsContractualPowerkWT1Supported = isNeeded;
            IsContractualPowerkWT2Supported = isNeeded;
            IsContractualPowerkWT3Supported = isNeeded;
            IsContractualPowerkWT4Supported = isNeeded;
            IsContractualPowerkWT5Supported = isNeeded;
            IsContractualPowerkWT6Supported = isNeeded;
        }

        protected void BindAndEnableReductionFactor()
        {
            var isNeeded = IsReductionFactorNeeded();

            if (isNeeded && Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                REDUCTION_FACTOR = (uint?)Request.PowerReductionFactor;
            }
            else
            {
                REDUCTION_FACTOR = null;
            }

            IsPowerReductionFactorSupported = isNeeded;
        }

        protected void BindAndEnableDisconnectableSupply()
        {
            var isNeeded = IsDisconnectableSupplyNeeded();

            TMDisconnectableSupply? disconnectableSupply;

            IsDisconnectableSupplySupported = isNeeded &&
                Activity.UnitOfWork.Context.Stage.Device.Model.Kind.IsDisconnectableSupplySupported();

            if (!IsDisconnectableSupplySupported)
            {
                disconnectableSupply = null;
            }
            else
            {
                if (Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
                {
                    disconnectableSupply = Request.DisconnectableSupply;
                }
                else
                {
                    disconnectableSupply = null;
                }
            }

            FLG_BREAKER = DisconnectableSupplyItems.FirstOrDefault(x => x.Value == disconnectableSupply);
        }

        protected void BindAndEnableTariffCode()
        {
            var isNeeded = IsTariffCodeNeeded();

            if (isNeeded && Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                TARIFF_CODE = Request.TariffCode;
            }
            else
            {
                TARIFF_CODE = null;
            }

            IsTariffCodeSupported = isNeeded;
        }

        protected void BindAndEnableSupplyType()
        {
            var isNeeded = IsSupplyTypeNeeded();

            if (isNeeded && Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                SUPPLY_DIR = SupplyTypes.First(x => x.Value == Request.SupplyType);
            }
            else
            {
                SUPPLY_DIR = null;
            }

            IsSupplyTypeSupported = isNeeded;
        }

        protected void BindAndEnableSelectedLanguage()
        {
            var isNeeded = IsLanguageNeeded();

            if (isNeeded && Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                LANGUAGE = Languages.FirstOrDefault(x => x.Value.ToString() == Request.DeviceSelectedLanguage);
            }
            else
                LANGUAGE = null;

            IsSelectedLanguageSupported = isNeeded;
        }

        protected void BindReadings()
        {
            var readings = Activity.UnitOfWork.Context.Stage.Device?.Readings;
            if (IsInterestedToPreviousReadings)
            {
                ET_PREVIOUS = readings?.ActiveEnergy;
                RAT_PREVIOUS = readings?.ReactiveEnergy;
                W_PREVIOUS = readings?.ActivePeakPower;
                DT_W_PREVIOUS = readings?.ActivePeakPowerTimestamp;

                ET1_PREVIOUS = readings?.ActiveEnergyT1;
                RAT1_PREVIOUS = readings?.ReactiveEnergyT1;
                W1_PREVIOUS = readings?.ActivePeakPowerT1;
                DT_W1_PREVIOUS = readings?.ActivePeakPowerT1Timestamp;

                ET2_PREVIOUS = readings?.ActiveEnergyT2;
                RAT2_PREVIOUS = readings?.ReactiveEnergyT2;
                W2_PREVIOUS = readings?.ActivePeakPowerT2;
                DT_W2_PREVIOUS = readings?.ActivePeakPowerT2Timestamp;

                ET3_PREVIOUS = readings?.ActiveEnergyT3;
                RAT3_PREVIOUS = readings?.ReactiveEnergyT3;
                W3_PREVIOUS = readings?.ActivePeakPowerT3;
                DT_W3_PREVIOUS = readings?.ActivePeakPowerT3Timestamp;

                ET4_PREVIOUS = readings?.ActiveEnergyT4;
                RAT4_PREVIOUS = readings?.ReactiveEnergyT4;
                W4_PREVIOUS = readings?.ActivePeakPowerT4;
                DT_W4_PREVIOUS = readings?.ActivePeakPowerT4Timestamp;

                ET5_PREVIOUS = readings?.ActiveEnergyT5;
                RAT5_PREVIOUS = readings?.ReactiveEnergyT5;
                W5_PREVIOUS = readings?.ActivePeakPowerT5;
                DT_W5_PREVIOUS = readings?.ActivePeakPowerT5Timestamp;

                ET6_PREVIOUS = readings?.ActiveEnergyT6;
                RAT6_PREVIOUS = readings?.ReactiveEnergyT6;
                W6_PREVIOUS = readings?.ActivePeakPowerT6;
                DT_W6_PREVIOUS = readings?.ActivePeakPowerT6Timestamp;

                ET_NEG_PREVIOUS = readings?.ActiveEnergyOutput;
                ERI_PROD_PREVIOUS = readings?.ReactiveEnergyOutput;
                W_PRODOTTA_T_PREVIOUS = readings?.ActivePeakPowerOutput;
                DT_W_PRODOTTA_T_PREVIOUS = readings?.ActivePeakPowerOutputTimestamp;

                ET1_NEG_PREVIOUS = readings?.ActiveEnergyOutputT1;
                ERI1_PROD_PREVIOUS = readings?.ReactiveEnergyOutputT1;
                W_PRODOTTA_T1_PREVIOUS = readings?.ActivePeakPowerOutputT1;
                DT_W_PRODOTTA_T1_PREVIOUS = readings?.ActivePeakPowerOutputT1Timestamp;

                ET2_NEG_PREVIOUS = readings?.ActiveEnergyOutputT2;
                ERI2_PROD_PREVIOUS = readings?.ReactiveEnergyOutputT2;
                W_PRODOTTA_T2_PREVIOUS = readings?.ActivePeakPowerOutputT2;
                DT_W_PRODOTTA_T2_PREVIOUS = readings?.ActivePeakPowerOutputT2Timestamp;

                ET3_NEG_PREVIOUS = readings?.ActiveEnergyOutputT3;
                ERI3_PROD_PREVIOUS = readings?.ReactiveEnergyOutputT3;
                W_PRODOTTA_T3_PREVIOUS = readings?.ActivePeakPowerOutputT3;
                DT_W_PRODOTTA_T3_PREVIOUS = readings?.ActivePeakPowerOutputT3Timestamp;

                ET4_NEG_PREVIOUS = readings?.ActiveEnergyOutputT4;
                ERI4_PROD_PREVIOUS = readings?.ReactiveEnergyOutputT4;
                W_PRODOTTA_T4_PREVIOUS = readings?.ActivePeakPowerOutputT4;
                DT_W_PRODOTTA_T4_PREVIOUS = readings?.ActivePeakPowerOutputT4Timestamp;

                ET5_NEG_PREVIOUS = readings?.ActiveEnergyOutputT5;
                ERI5_PROD_PREVIOUS = readings?.ReactiveEnergyOutputT5;
                W_PRODOTTA_T5_PREVIOUS = readings?.ActivePeakPowerOutputT5;
                DT_W_PRODOTTA_T5_PREVIOUS = readings?.ActivePeakPowerOutputT5Timestamp;

                ET6_NEG_PREVIOUS = readings?.ActiveEnergyOutputT6;
                ERI6_PROD_PREVIOUS = readings?.ReactiveEnergyOutputT6;
                W_PRODOTTA_T6_PREVIOUS = readings?.ActivePeakPowerOutputT6;
                DT_W_PRODOTTA_T6_PREVIOUS = readings?.ActivePeakPowerOutputT6Timestamp;
            }
            else
            {
                ET_CURRENT = readings?.ActiveEnergy;
                RAT_CURRENT = readings?.ReactiveEnergy;
                W_CURRENT = readings?.ActivePeakPower;
                DT_W_CURRENT = readings?.ActivePeakPowerTimestamp;

                ET1_CURRENT = readings?.ActiveEnergyT1;
                RAT1_CURRENT = readings?.ReactiveEnergyT1;
                W1_CURRENT = readings?.ActivePeakPowerT1;
                DT_W1_CURRENT = readings?.ActivePeakPowerT1Timestamp;

                ET2_CURRENT = readings?.ActiveEnergyT2;
                RAT2_CURRENT = readings?.ReactiveEnergyT2;
                W2_CURRENT = readings?.ActivePeakPowerT2;
                DT_W2_CURRENT = readings?.ActivePeakPowerT2Timestamp;

                ET3_CURRENT = readings?.ActiveEnergyT3;
                RAT3_CURRENT = readings?.ReactiveEnergyT3;
                W3_CURRENT = readings?.ActivePeakPowerT3;
                DT_W3_CURRENT = readings?.ActivePeakPowerT3Timestamp;

                ET4_CURRENT = readings?.ActiveEnergyT4;
                RAT4_CURRENT = readings?.ReactiveEnergyT4;
                W4_CURRENT = readings?.ActivePeakPowerT4;
                DT_W4_CURRENT = readings?.ActivePeakPowerT4Timestamp;

                ET5_CURRENT = readings?.ActiveEnergyT5;
                RAT5_CURRENT = readings?.ReactiveEnergyT5;
                W5_CURRENT = readings?.ActivePeakPowerT5;
                DT_W5_CURRENT = readings?.ActivePeakPowerT5Timestamp;

                ET6_CURRENT = readings?.ActiveEnergyT6;
                RAT6_CURRENT = readings?.ReactiveEnergyT6;
                W6_CURRENT = readings?.ActivePeakPowerT6;
                DT_W6_CURRENT = readings?.ActivePeakPowerT6Timestamp;

                ET_NEG_CURRENT = readings?.ActiveEnergyOutput;
                ERI_PROD_CURRENT = readings?.ReactiveEnergyOutput;
                W_PRODOTTA_T_CURRENT = readings?.ActivePeakPowerOutput;
                DT_W_PRODOTTA_T_CURRENT = readings?.ActivePeakPowerOutputTimestamp;

                ET1_NEG_CURRENT = readings?.ActiveEnergyOutputT1;
                ERI1_PROD_CURRENT = readings?.ReactiveEnergyOutputT1;
                W_PRODOTTA_T1_CURRENT = readings?.ActivePeakPowerOutputT1;
                DT_W_PRODOTTA_T1_CURRENT = readings?.ActivePeakPowerOutputT1Timestamp;

                ET2_NEG_CURRENT = readings?.ActiveEnergyOutputT2;
                ERI2_PROD_CURRENT = readings?.ReactiveEnergyOutputT2;
                W_PRODOTTA_T2_CURRENT = readings?.ActivePeakPowerOutputT2;
                DT_W_PRODOTTA_T2_CURRENT = readings?.ActivePeakPowerOutputT2Timestamp;

                ET3_NEG_CURRENT = readings?.ActiveEnergyOutputT3;
                ERI3_PROD_CURRENT = readings?.ReactiveEnergyOutputT3;
                W_PRODOTTA_T3_CURRENT = readings?.ActivePeakPowerOutputT3;
                DT_W_PRODOTTA_T3_CURRENT = readings?.ActivePeakPowerOutputT3Timestamp;

                ET4_NEG_CURRENT = readings?.ActiveEnergyOutputT4;
                ERI4_PROD_CURRENT = readings?.ReactiveEnergyOutputT4;
                W_PRODOTTA_T4_CURRENT = readings?.ActivePeakPowerOutputT4;
                DT_W_PRODOTTA_T4_CURRENT = readings?.ActivePeakPowerOutputT4Timestamp;

                ET5_NEG_CURRENT = readings?.ActiveEnergyOutputT5;
                ERI5_PROD_CURRENT = readings?.ReactiveEnergyOutputT5;
                W_PRODOTTA_T5_CURRENT = readings?.ActivePeakPowerOutputT5;
                DT_W_PRODOTTA_T5_CURRENT = readings?.ActivePeakPowerOutputT5Timestamp;

                ET6_NEG_CURRENT = readings?.ActiveEnergyOutputT6;
                ERI6_PROD_CURRENT = readings?.ReactiveEnergyOutputT6;
                W_PRODOTTA_T6_CURRENT = readings?.ActivePeakPowerOutputT6;
                DT_W_PRODOTTA_T6_CURRENT = readings?.ActivePeakPowerOutputT6Timestamp;
            }
        }

        protected void BindStatusWords()
        {
            NORMAL_STATUS_WORD = Activity.StatusWord;
            EXTENDED_STATUS_WORD = Activity.ExtendedStatusWord;
            EXTENDED_STATUS_WORD_2 = Activity.ExtendedStatusWord2;
            EXTENDED_STATUS_WORD_3 = Activity.ExtendedStatusWord3;
        }

        protected void BindAndEnableTraderProperties()
        {
            var isNeeded = IsTraderPropertiesNeeded();
            Action resetMessages = () =>
            {
                MESSAGE_1 = null;
                MESSAGE_2 = null;
                MESSAGE_3 = null;
                MESSAGE_4 = null;
                MESSAGE_5 = null;
            };

            if (isNeeded && Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                MESSAGE_1 = Request.DeviceDisplayCustomMessage1;

                MESSAGE_2 = Request.DeviceDisplayCustomMessage2;

                MESSAGE_3 = Request.DeviceDisplayCustomMessage3;

                MESSAGE_4 = Request.DeviceDisplayCustomMessage4;

                MESSAGE_5 = Request.DeviceDisplayCustomMessage5;

                TRADER_NAME = Request.DeviceDisplayTraderDescription;

                TRADER_PHONE = Request.DeviceDisplayTraderPhoneNumber;

                EID_CUSTOMER = Request.DeviceDisplayCustomerCode;

                CONTRACT_START_DATE = Request.DeviceDisplaySupplyContractStartDate;

                bool atLeastOnDisplayTraderPropertyIsPresent = !MESSAGE_1.IsNullOrWhiteSpace() ||
                    !MESSAGE_2.IsNullOrWhiteSpace() ||
                    !MESSAGE_3.IsNullOrWhiteSpace() ||
                    !MESSAGE_4.IsNullOrWhiteSpace() ||
                    !MESSAGE_5.IsNullOrWhiteSpace() ||
                    !TRADER_NAME.IsNullOrWhiteSpace() ||
                    !TRADER_PHONE.IsNullOrWhiteSpace() ||
                    !SupplyContractStartDateAsText.IsNullOrWhiteSpace() ||
                    CONTRACT_START_DATE.HasValue;

                if (atLeastOnDisplayTraderPropertyIsPresent)
                {
                    var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);

                    if (MESSAGE_1.IsNullOrWhiteSpace())
                        MESSAGE_1 = EnelHelper.GetDefaultMessage1IfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (MESSAGE_2.IsNullOrWhiteSpace())
                        MESSAGE_2 = EnelHelper.GetDefaultMessage2IfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (MESSAGE_3.IsNullOrWhiteSpace())
                        MESSAGE_3 = EnelHelper.GetDefaultMessage3IfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (MESSAGE_4.IsNullOrWhiteSpace())
                        MESSAGE_4 = EnelHelper.GetDefaultMessage4IfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (MESSAGE_5.IsNullOrWhiteSpace())
                        MESSAGE_5 = EnelHelper.GetDefaultMessage5IfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (TRADER_NAME.IsNullOrWhiteSpace())
                        TRADER_NAME = EnelHelper.GetDefaultTraderDescriptionIfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (TRADER_PHONE.IsNullOrWhiteSpace())
                        TRADER_PHONE = EnelHelper.GetDefaultTraderPhoneIfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (EID_CUSTOMER.IsNullOrWhiteSpace())
                        EID_CUSTOMER = EnelHelper.GetDefaultCustomerCodeIfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (!CONTRACT_START_DATE.HasValue)
                        CONTRACT_START_DATE = EnelHelper.GetDefaultSupplyContractStartDateIfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);
                }
            }
            else
            {
                resetMessages();

                TRADER_NAME = null;

                TRADER_PHONE = null;

                EID_CUSTOMER = null;

                CONTRACT_START_DATE = null;
            }

            IsMessage1Supported = isNeeded;
            IsMessage2Supported = isNeeded;
            IsMessage3Supported = isNeeded;
            IsMessage4Supported = isNeeded;
            IsMessage5Supported = isNeeded;
            IsTraderDescriptionSupported = isNeeded;
            IsTraderPhoneSupported = isNeeded;
            IsCustomerCodeSupported = isNeeded;
            IsSupplyContractStartDateSupported = isNeeded;
        }

        protected virtual void BindAndEnableMainSecondGenerationProperties()
        {
            var isNeeded = IsMainSecondGenerationPropertiesNeeded();

            if (isNeeded && Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                STATUS = SupplyStatuses.FirstOrDefault(x => x.Value == Request.SupplyStatus);

                ACTIVATION_DATE = Request.SupplyStartDate;

                DEACTIVATION_DATE = Request.SupplyEndDate;

                INITIAL_DATE = Request.BillingStartDate;

                PERIODICITY = BillingPeriodicities.FirstOrDefault(x => x == Request.BillingPeriodicity);

                TSEN = Tsens.FirstOrDefault(x => x == Request.Tsen);

                PEGI_CODE = Request.PegiCode;

                DISPLAY_CODE = Request.DeviceDisplayCode;

                SAMPLE_FREQUENCY = SampleFrequencies.FirstOrDefault(x => x == Request.LoadProfileSamplingFrequency);

                CALENDAR_CODE = Request.CalendarCode;
            }
            else
            {
                STATUS = null;

                ACTIVATION_DATE = null;

                DEACTIVATION_DATE = null;

                INITIAL_DATE = null;

                PERIODICITY = null;

                TSEN = null;

                PEGI_CODE = null;

                DISPLAY_CODE = null;

                SAMPLE_FREQUENCY = null;

                CALENDAR_CODE = null;
            }

            IsSupplyStatusSupported = isNeeded;
            IsSupplyStartDateSupported = isNeeded;
            IsSupplyEndDateSupported = isNeeded;
            IsBillingStartDateSupported = isNeeded;
            IsBillingPeriodicitySupported = isNeeded;
            IsTsenSupported = isNeeded;
            IsPegiCodeSupported = isNeeded;
            IsDisplayCodeSupported = isNeeded;
            IsSampleFrequencySupported = isNeeded;
            IsCalendarCodeSupported = isNeeded;
        }

        protected virtual void BindAndEnableRemovalReadings()
        {
            var isNeeded = IsRemovalReadingsNeeded();

            if (isNeeded && Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                RIM_TS_CUR = Request.RemovalReadingsTimestamp;
                RIM_A1_CUR = Request.RemovalReadingsActiveEnergyT1;
                RIM_A2_CUR = Request.RemovalReadingsActiveEnergyT2;
                RIM_A3_CUR = Request.RemovalReadingsActiveEnergyT3;
                RIM_A4_CUR = Request.RemovalReadingsActiveEnergyT4;
                RIM_A5_CUR = Request.RemovalReadingsActiveEnergyT5;
                RIM_A6_CUR = Request.RemovalReadingsActiveEnergyT6;

                RIM_TS_PRE = Request.LastBillingReadingsTimestamp;
                RIM_A1_PRE = Request.LastBillingReadingsActiveEnergyT1;
                RIM_A2_PRE = Request.LastBillingReadingsActiveEnergyT2;
                RIM_A3_PRE = Request.LastBillingReadingsActiveEnergyT3;
                RIM_A4_PRE = Request.LastBillingReadingsActiveEnergyT4;
                RIM_A5_PRE = Request.LastBillingReadingsActiveEnergyT5;
                RIM_A6_PRE = Request.LastBillingReadingsActiveEnergyT6;
            }
            else
            {
                RIM_TS_CUR = null;
                RIM_A1_CUR = null;
                RIM_A2_CUR = null;
                RIM_A3_CUR = null;
                RIM_A4_CUR = null;
                RIM_A5_CUR = null;
                RIM_A6_CUR = null;

                RIM_TS_PRE = null;
                RIM_A1_PRE = null;
                RIM_A2_PRE = null;
                RIM_A3_PRE = null;
                RIM_A4_PRE = null;
                RIM_A5_PRE = null;
                RIM_A6_PRE = null;
            }

            IsCurrentReadingTimestampSupported = isNeeded;
            IsCurrentActiveEnergyInputT1Supported = isNeeded;
            IsCurrentActiveEnergyInputT2Supported = isNeeded;
            IsCurrentActiveEnergyInputT3Supported = isNeeded;
            IsCurrentActiveEnergyInputT4Supported = isNeeded;
            IsCurrentActiveEnergyInputT5Supported = isNeeded;
            IsCurrentActiveEnergyInputT6Supported = isNeeded;
            IsPreviousReadingTimestampSupported = isNeeded;
            IsPreviousActiveEnergyInputT1Supported = isNeeded;
            IsPreviousActiveEnergyInputT2Supported = isNeeded;
            IsPreviousActiveEnergyInputT3Supported = isNeeded;
            IsPreviousActiveEnergyInputT4Supported = isNeeded;
            IsPreviousActiveEnergyInputT5Supported = isNeeded;
            IsPreviousActiveEnergyInputT6Supported = isNeeded;
        }

        protected virtual void BindAndEnableTariffConfigurations()
        {
            var isNeeded = IsTariffConfigurationsNeeded();

            if (isNeeded)
            {
                List<DayTariffConfigurationV1> tariffConfigurations;

                if (Activity.UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
                {
                    tariffConfigurations = Request.TariffConfigurations?.Values?.ToList();
                }
                else
                {
                    tariffConfigurations = new List<DayTariffConfigurationV1>();
                }

                WeekTariffConfiguration.Bind(tariffConfigurations, true);
            }
        }

        private async Task ProceedAsync()
        {
            try
            {
                if (Validate())
                {
                    var appToApp = UnitOfWork.Context.Application.AppToApp;
                    var responseBuilder = UnitOfWork.Context.Services.GetRequiredService<SMPRSimulationResponseBuilder>();

                    AssignUIProgrammingParametersToContext();

                    SMPRMeterContent meterContent = new SMPRMeterContent();
                    FillMeterContentFromUI(meterContent);

                    responseBuilder.AddMeterBundle(meterContent);
                    responseBuilder.SetResult(ResultCode.Value, ResultError, EXECUTION_DATE.Value);

                    var simulationInfo = new SMPRSimulationInfo
                    {
                        Request = Request,
                        Response = responseBuilder.Bundle
                    };
                    var dialogOutcomeParameters = new TrnDialogOutcome<ISMPRSimulationInfo>(simulationInfo);

                    OnRequestClose(dialogOutcomeParameters);
                }

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void AssignUIProgrammingParametersToContext()
        {
            if (IsPODSupported)
            {
                Activity.POD = SUPPLY_POINT_ID;
            }

            if (IsKapiKasiSupported)
            {
                Activity.KAPI = KAPI;
                Activity.KASI = KASI;
            }

            if (IsAvailableAndContractualPowersNeeded())
            {
                Activity.AvailablePowerkWT1 = POWER_AVAILABLE_1;
                Activity.AvailablePowerkWT2 = POWER_AVAILABLE_2;
                Activity.AvailablePowerkWT3 = POWER_AVAILABLE_3;
                Activity.AvailablePowerkWT4 = POWER_AVAILABLE_4;
                Activity.AvailablePowerkWT5 = POWER_AVAILABLE_5;
                Activity.AvailablePowerkWT6 = POWER_AVAILABLE_6;

                Activity.ContractualPowerkWT1 = POWER_CONTRACTUAL_1;
                Activity.ContractualPowerkWT2 = POWER_CONTRACTUAL_2;
                Activity.ContractualPowerkWT3 = POWER_CONTRACTUAL_3;
                Activity.ContractualPowerkWT4 = POWER_CONTRACTUAL_4;
                Activity.ContractualPowerkWT5 = POWER_CONTRACTUAL_5;
                Activity.ContractualPowerkWT6 = POWER_CONTRACTUAL_6;
            }

            if (IsPowerReductionFactorSupported)
            {
                Activity.PowerReductionFactor = REDUCTION_FACTOR;
            }

            if (IsDisconnectableSupplySupported)
            {
                Activity.DisconnectableSupply = Activity.DisconnectableSupplyItems.FirstOrDefault(x => x.Value == FLG_BREAKER.Value);
            }

            if (IsSupplyTypeSupported)
            {
                Activity.SupplyType = Activity.SupplyTypes.FirstOrDefault(x => x.Value == SUPPLY_DIR?.Value);
            }

            if (IsSelectedLanguageSupported)
            {
                Activity.SelectedLanguage = Activity.Languages.FirstOrDefault(x => x.Value == LANGUAGE?.Value);
            }

            if (IsTariffCodeSupported)
            {
                Activity.TariffCode = TARIFF_CODE;
            }

            if (IsMainSecondGenerationPropertiesNeeded())
            {
                Activity.SupplyStatus = Activity.SupplyStatuses.FirstOrDefault(x => x.Value == STATUS?.Value);
                Activity.SupplyStartDate = ACTIVATION_DATE;
                Activity.SupplyEndDate = DEACTIVATION_DATE;
                Activity.BillingStartDate = INITIAL_DATE;
                Activity.BillingPeriodicity = PERIODICITY;
                Activity.Tsen = TSEN;
                Activity.PegiCode = PEGI_CODE;
                Activity.DisplayCode = DISPLAY_CODE;
                Activity.SampleFrequency = Activity.SampleFrequencies.FirstOrDefault(x => x.Value == SAMPLE_FREQUENCY);
                Activity.CalendarCode = CALENDAR_CODE;
            }

            if (IsTraderPropertiesNeeded())
            {
                Activity.Message1 = MESSAGE_1;
                Activity.Message2 = MESSAGE_2;
                Activity.Message3 = MESSAGE_3;
                Activity.Message4 = MESSAGE_4;
                Activity.Message5 = MESSAGE_5;
                Activity.TraderDescription = TRADER_NAME;
                Activity.TraderPhone = TRADER_PHONE;
                Activity.CustomerCode = EID_CUSTOMER;
                Activity.SupplyContractStartDate = CONTRACT_START_DATE;
            }

            if (IsRemovalReadingsNeeded())
            {
                Activity.CurrentReadingTimestamp = RIM_TS_CUR;
                Activity.CurrentActiveEnergyInputT1 = RIM_A1_CUR;
                Activity.CurrentActiveEnergyInputT2 = RIM_A2_CUR;
                Activity.CurrentActiveEnergyInputT3 = RIM_A3_CUR;
                Activity.CurrentActiveEnergyInputT4 = RIM_A4_CUR;
                Activity.CurrentActiveEnergyInputT5 = RIM_A5_CUR;
                Activity.CurrentActiveEnergyInputT6 = RIM_A6_CUR;

                Activity.PreviousReadingTimestamp = RIM_TS_PRE;
                Activity.PreviousActiveEnergyInputT1 = RIM_A1_PRE;
                Activity.PreviousActiveEnergyInputT2 = RIM_A2_PRE;
                Activity.PreviousActiveEnergyInputT3 = RIM_A3_PRE;
                Activity.PreviousActiveEnergyInputT4 = RIM_A4_PRE;
                Activity.PreviousActiveEnergyInputT5 = RIM_A5_PRE;
                Activity.PreviousActiveEnergyInputT6 = RIM_A6_PRE;
            }

            Request.SMPRToken = JWT_TOKEN;

            Request.MeterCode = METER_CODE;
            Request.MeterSerialNumber = METER_SERIAL_NUMBER;
        }

        private void FillMeterContentFromUI(SMPRMeterContent meterContent)
        {
            meterContent.METER_SERIAL_NUMBER = METER_SERIAL_NUMBER;
            meterContent.METER_CODE = METER_CODE;
            meterContent.CUST_ID_INFORCE = CUST_ID_INFORCE;

            meterContent.NORMAL_STATUS_WORD = NORMAL_STATUS_WORD;
            meterContent.EXTENDED_STATUS_WORD = EXTENDED_STATUS_WORD;
            meterContent.EXTENDED_STATUS_WORD_2 = EXTENDED_STATUS_WORD_2;
            meterContent.EXTENDED_STATUS_WORD_3 = EXTENDED_STATUS_WORD_3;
            meterContent.HARDWARE_VERSION = HARDWARE_VERSION;
            meterContent.SOFTWARE_VERSION = SOFTWARE_VERSION;
            meterContent.APP2_SOFTWARE_VERSION = APP2_SOFTWARE_VERSION;
            meterContent.SWVRFIXED = SWVRFIXED;
            meterContent.DISI_INFORCE = DISI_INFORCE.TryParseAsBoolean();

            meterContent.BIDIR = BIDIR;
            meterContent.METER_TYPE = METER_TYPE;

            meterContent.GROUP_TYPE = GROUP_TYPE;
            meterContent.OLU = OLU;
            meterContent.DRAM = DRAM;
            meterContent.CAPACITY = CAPACITY;
            meterContent.MAG = MAG;
            meterContent.ID_DEVICE = ID_DEVICE;
            meterContent.MANUFACTURING_YEAR = MANUFACTURING_YEAR;
            meterContent.E_PLUS = E_PLUS;
            meterContent.ENELTEL_INFORCE = ENELTEL_INFORCE;
            meterContent.ONSI = ONSI;
            meterContent.DMIS = DMIS;
            meterContent.DFLA = DFLA;
            meterContent.PIC = PIC;
            meterContent.MANUFACTURER = MANUFACTURER;
            meterContent.WOG = WOG;
            meterContent.INTA = INTA;
            meterContent.PAD = PAD;
            meterContent.VRSW_MODEM = VRSW_MODEM;
            meterContent.SGR = SGR;
            meterContent.FVP = FVP;
            meterContent.ALL = ALL;
            meterContent.SERIAL_NUM_CE = SERIAL_NUM_CE;
            meterContent.NAMEPLATE_VOLTAGE = NAMEPLATE_VOLTAGE;
            meterContent.DZCR = DZCR;
            meterContent.EMR = EMR;
            meterContent.TSP = TSP;
            meterContent.DATE = DATE;
            meterContent.AFC = AFC;
            meterContent.ORD = ORD;
            meterContent.REVISION = REVISION;
            meterContent.DDSP = DDSP;
            meterContent.CPF4 = CPF4;
            meterContent.CPF3 = CPF3;
            meterContent.CPF2 = CPF2;
            meterContent.CPF1 = CPF1;
            meterContent.NOTIFICATION_STATUS_WORD_2 = NOTIFICATION_STATUS_WORD_2;
            meterContent.CAPE = CAPE;
            meterContent.TIPO_CE = TIPO_CE;
            meterContent.PUP = PUP;
            meterContent.TIME = TIME;
            meterContent.DEEP = DEEP;
            meterContent.SCE1 = SCE1;
            meterContent.SCE2 = SCE2;
            meterContent.NOTIFICATION_STATUS_WORD = NOTIFICATION_STATUS_WORD;
            meterContent.TSEN = TSEN?.ToString();
            meterContent.ADCE = ADCE;
            meterContent.CUST_ID_INFORCE = CUST_ID_INFORCE;

            meterContent.CurrentReadings.ACTIVE_ENERGY = ET_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY = RAT_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER = W_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_TIMESTAMP = DT_W_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_T1 = ET1_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_T1 = RAT1_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T1 = W1_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T1_TIMESTAMP = DT_W1_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_T2 = ET2_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_T2 = RAT2_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T2 = W2_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T2_TIMESTAMP = DT_W2_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_T3 = ET3_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_T3 = RAT3_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T3 = W3_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T3_TIMESTAMP = DT_W3_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_T4 = ET4_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_T4 = RAT4_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T4 = W4_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T4_TIMESTAMP = DT_W4_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_T5 = ET5_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_T5 = RAT5_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T5 = W5_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T5_TIMESTAMP = DT_W5_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_T6 = ET6_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_T6 = RAT6_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T6 = W6_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_T6_TIMESTAMP = DT_W6_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_OUTPUT = ET_NEG_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_OUTPUT = ERI_PROD_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT = W_PRODOTTA_T_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP = DT_W_PRODOTTA_T_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_OUTPUT_T1 = ET1_NEG_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_OUTPUT_T1 = ERI1_PROD_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T1 = W_PRODOTTA_T1_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP = DT_W_PRODOTTA_T1_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_OUTPUT_T2 = ET2_NEG_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_OUTPUT_T2 = ERI2_PROD_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T2 = W_PRODOTTA_T2_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP = DT_W_PRODOTTA_T2_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_OUTPUT_T3 = ET3_NEG_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_OUTPUT_T3 = ERI3_PROD_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T3 = W_PRODOTTA_T3_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP = DT_W_PRODOTTA_T3_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_OUTPUT_T4 = ET4_NEG_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_OUTPUT_T4 = ERI4_PROD_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T4 = W_PRODOTTA_T4_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP = DT_W_PRODOTTA_T4_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_OUTPUT_T5 = ET5_NEG_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_OUTPUT_T5 = ERI5_PROD_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T5 = W_PRODOTTA_T5_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP = DT_W_PRODOTTA_T5_CURRENT;

            meterContent.CurrentReadings.ACTIVE_ENERGY_OUTPUT_T6 = ET6_NEG_CURRENT;
            meterContent.CurrentReadings.REACTIVE_ENERGY_OUTPUT_T6 = ERI6_PROD_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T6 = W_PRODOTTA_T6_CURRENT;
            meterContent.CurrentReadings.ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP = DT_W_PRODOTTA_T6_CURRENT;

            meterContent.PreviousReadings.ACTIVE_ENERGY = ET_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY = RAT_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER = W_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_TIMESTAMP = DT_W_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_T1 = ET1_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_T1 = RAT1_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T1 = W1_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T1_TIMESTAMP = DT_W1_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_T2 = ET2_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_T2 = RAT2_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T2 = W2_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T2_TIMESTAMP = DT_W2_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_T3 = ET3_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_T3 = RAT3_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T3 = W3_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T3_TIMESTAMP = DT_W3_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_T4 = ET4_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_T4 = RAT4_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T4 = W4_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T4_TIMESTAMP = DT_W4_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_T5 = ET5_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_T5 = RAT5_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T5 = W5_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T5_TIMESTAMP = DT_W5_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_T6 = ET6_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_T6 = RAT6_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T6 = W6_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_T6_TIMESTAMP = DT_W6_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_OUTPUT = ET_NEG_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_OUTPUT = ERI_PROD_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT = W_PRODOTTA_T_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP = DT_W_PRODOTTA_T_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_OUTPUT_T1 = ET1_NEG_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_OUTPUT_T1 = ERI1_PROD_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T1 = W_PRODOTTA_T1_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP = DT_W_PRODOTTA_T1_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_OUTPUT_T2 = ET2_NEG_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_OUTPUT_T2 = ERI2_PROD_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T2 = W_PRODOTTA_T2_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP = DT_W_PRODOTTA_T2_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_OUTPUT_T3 = ET3_NEG_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_OUTPUT_T3 = ERI3_PROD_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T3 = W_PRODOTTA_T3_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP = DT_W_PRODOTTA_T3_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_OUTPUT_T4 = ET4_NEG_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_OUTPUT_T4 = ERI4_PROD_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T4 = W_PRODOTTA_T4_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP = DT_W_PRODOTTA_T4_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_OUTPUT_T5 = ET5_NEG_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_OUTPUT_T5 = ERI5_PROD_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T5 = W_PRODOTTA_T5_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP = DT_W_PRODOTTA_T5_PREVIOUS;

            meterContent.PreviousReadings.ACTIVE_ENERGY_OUTPUT_T6 = ET6_NEG_PREVIOUS;
            meterContent.PreviousReadings.REACTIVE_ENERGY_OUTPUT_T6 = ERI6_PROD_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T6 = W_PRODOTTA_T6_PREVIOUS;
            meterContent.PreviousReadings.ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP = DT_W_PRODOTTA_T6_PREVIOUS;

            meterContent.DT_EXECUTION_PREVIOUS = DT_EXECUTION_PREVIOUS ?? DateTime.Today;
        }

        public override bool CanCloseDialog() => true;

        public ISMPRRequest Request { get; private set; }
    }
}
#endif