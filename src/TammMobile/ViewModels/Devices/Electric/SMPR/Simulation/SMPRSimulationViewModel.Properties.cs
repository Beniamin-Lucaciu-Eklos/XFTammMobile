#if DEBUG_TEST_FEATURES
using System;
using System.Collections.Generic;
using System.Windows.Input;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Devices;
using TammMobile.ViewModels.Devices.Electric.SMPR.Tariff;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.Simulation
{
    //TMBL SM-PR SIMULATE ViewModel 
    public partial class SMPRSimulationViewModel
    {
        private bool _isMainTabSelected;
        public bool IsMainTabSelected
        {
            get => _isMainTabSelected;
            set => SetProperty(ref _isMainTabSelected, value);
        }

        private bool _isSecondTabSelected;
        public bool IsSecondTabSelected
        {
            get => _isSecondTabSelected;
            set => SetProperty(ref _isSecondTabSelected, value);
        }

        private bool _isAdditionalTabSelected;
        public bool IsAdditionalTabSelected
        {
            get => _isAdditionalTabSelected;
            set => SetProperty(ref _isAdditionalTabSelected, value);
        }

        private string _SUPPLY_POINT_ID;
        public string SUPPLY_POINT_ID
        {
            get => _SUPPLY_POINT_ID;
            set => SetProperty(ref _SUPPLY_POINT_ID, value);
        }

        private bool _isPODSupported;
        public bool IsPODSupported
        {
            get => _isPODSupported;
            set => SetProperty(ref _isPODSupported, value);
        }

        private bool _isKapiKasiSupported = false;
        public bool IsKapiKasiSupported
        {
            get => _isKapiKasiSupported;
            set
            {
                SetProperty(ref _isKapiKasiSupported, value);
            }
        }

        private uint? _kapi;
        public uint? KAPI
        {
            get => _kapi;
            set => SetProperty(ref _kapi, value);
        }

        private uint? _kasi;
        public uint? KASI
        {
            get => _kasi;
            set => SetProperty(ref _kasi, value);
        }

        private double? _POWER_AVAILABLE_1;
        public double? POWER_AVAILABLE_1
        {
            get => _POWER_AVAILABLE_1;
            set => SetProperty(ref _POWER_AVAILABLE_1, value);
        }

        private bool _isAvailablePowerkWT1Supported;
        public bool IsAvailablePowerkWT1Supported
        {
            get => _isAvailablePowerkWT1Supported;
            set => SetProperty(ref _isAvailablePowerkWT1Supported, value);
        }

        private double? _POWER_AVAILABLE_2;
        public double? POWER_AVAILABLE_2
        {
            get => _POWER_AVAILABLE_2;
            set => SetProperty(ref _POWER_AVAILABLE_2, value);
        }

        private bool _isAvailablePowerkWT2Supported;
        public bool IsAvailablePowerkWT2Supported
        {
            get => _isAvailablePowerkWT2Supported;
            set => SetProperty(ref _isAvailablePowerkWT2Supported, value);
        }

        private double? _POWER_AVAILABLE_3;
        public double? POWER_AVAILABLE_3
        {
            get => _POWER_AVAILABLE_3;
            set => SetProperty(ref _POWER_AVAILABLE_3, value);
        }

        private bool _isAvailablePowerkWT3Supported;
        public bool IsAvailablePowerkWT3Supported
        {
            get => _isAvailablePowerkWT3Supported;
            set => SetProperty(ref _isAvailablePowerkWT3Supported, value);
        }

        private double? _POWER_AVAILABLE_4;
        public double? POWER_AVAILABLE_4
        {
            get => _POWER_AVAILABLE_4;
            set => SetProperty(ref _POWER_AVAILABLE_4, value);
        }

        private bool _isAvailablePowerkWT4Supported;
        public bool IsAvailablePowerkWT4Supported
        {
            get => _isAvailablePowerkWT4Supported;
            set => SetProperty(ref _isAvailablePowerkWT4Supported, value);
        }

        private double? _POWER_AVAILABLE_5;
        public double? POWER_AVAILABLE_5
        {
            get => _POWER_AVAILABLE_5;
            set => SetProperty(ref _POWER_AVAILABLE_5, value);
        }

        private bool _isAvailablePowerkWT5Supported;
        public bool IsAvailablePowerkWT5Supported
        {
            get => _isAvailablePowerkWT5Supported;
            set => SetProperty(ref _isAvailablePowerkWT5Supported, value);
        }

        private double? _POWER_AVAILABLE_6;
        public double? POWER_AVAILABLE_6
        {
            get => _POWER_AVAILABLE_6;
            set => SetProperty(ref _POWER_AVAILABLE_6, value);
        }

        private bool _isAvailablePowerkWT6Supported;
        public bool IsAvailablePowerkWT6Supported
        {
            get => _isAvailablePowerkWT6Supported;
            set => SetProperty(ref _isAvailablePowerkWT6Supported, value);
        }

        private double? _POWER_CONTRACTUAL_1;
        public double? POWER_CONTRACTUAL_1
        {
            get => _POWER_CONTRACTUAL_1;
            set => SetProperty(ref _POWER_CONTRACTUAL_1, value);
        }

        private bool _isContractualPowerkWT1Supported;
        public bool IsContractualPowerkWT1Supported
        {
            get => _isContractualPowerkWT1Supported;
            set => SetProperty(ref _isContractualPowerkWT1Supported, value);
        }

        private double? _POWER_CONTRACTUAL_2;
        public double? POWER_CONTRACTUAL_2
        {
            get => _POWER_CONTRACTUAL_2;
            set => SetProperty(ref _POWER_CONTRACTUAL_2, value);
        }

        private bool _isContractualPowerkWT2Supported;
        public bool IsContractualPowerkWT2Supported
        {
            get => _isContractualPowerkWT2Supported;
            set => SetProperty(ref _isContractualPowerkWT2Supported, value);
        }

        private double? _POWER_CONTRACTUAL_3;
        public double? POWER_CONTRACTUAL_3
        {
            get => _POWER_CONTRACTUAL_3;
            set => SetProperty(ref _POWER_CONTRACTUAL_3, value);
        }

        private bool _isContractualPowerkWT3Supported;
        public bool IsContractualPowerkWT3Supported
        {
            get => _isContractualPowerkWT3Supported;
            set => SetProperty(ref _isContractualPowerkWT3Supported, value);
        }

        private double? _POWER_CONTRACTUAL_4;
        public double? POWER_CONTRACTUAL_4
        {
            get => _POWER_CONTRACTUAL_4;
            set => SetProperty(ref _POWER_CONTRACTUAL_4, value);
        }

        private bool _isContractualPowerkWT4Supported;
        public bool IsContractualPowerkWT4Supported
        {
            get => _isContractualPowerkWT4Supported;
            set => SetProperty(ref _isContractualPowerkWT4Supported, value);
        }

        private double? _POWER_CONTRACTUAL_5;
        public double? POWER_CONTRACTUAL_5
        {
            get => _POWER_CONTRACTUAL_5;
            set => SetProperty(ref _POWER_CONTRACTUAL_5, value);
        }

        private bool _isContractualPowerkWT5Supported;
        public bool IsContractualPowerkWT5Supported
        {
            get => _isContractualPowerkWT5Supported;
            set => SetProperty(ref _isContractualPowerkWT5Supported, value);
        }

        private double? _POWER_CONTRACTUAL_6;
        public double? POWER_CONTRACTUAL_6
        {
            get => _POWER_CONTRACTUAL_6;
            set => SetProperty(ref _POWER_CONTRACTUAL_6, value);
        }

        private bool _isContractualPowerkWT6Supported;
        public bool IsContractualPowerkWT6Supported
        {
            get => _isContractualPowerkWT6Supported;
            set => SetProperty(ref _isContractualPowerkWT6Supported, value);
        }

        private bool _isTariffCodeSupported;
        public bool IsTariffCodeSupported
        {
            get => _isTariffCodeSupported;
            set => SetProperty(ref _isTariffCodeSupported, value);
        }
        private string _TARIFF_CODE;
        public string TARIFF_CODE
        {
            get => _TARIFF_CODE;
            set => SetProperty(ref _TARIFF_CODE, value);
        }

        private bool _isDisconnectableSupplySupported;
        public bool IsDisconnectableSupplySupported
        {
            get => _isDisconnectableSupplySupported;
            set => SetProperty(ref _isDisconnectableSupplySupported, value);
        }

        public List<TrnUIEnumValue<TMDisconnectableSupply>> _disconnectableSupplyItems;
        public List<TrnUIEnumValue<TMDisconnectableSupply>> DisconnectableSupplyItems
        {
            get => _disconnectableSupplyItems;
            protected set => SetProperty(ref _disconnectableSupplyItems, value);
        }

        private TrnUIEnumValue<TMDisconnectableSupply> _FLG_BREAKER;
        public TrnUIEnumValue<TMDisconnectableSupply> FLG_BREAKER
        {
            get => _FLG_BREAKER;
            set => SetProperty(ref _FLG_BREAKER, value);
        }

        private bool _isSupplyTypeSupported;
        public bool IsSupplyTypeSupported
        {
            get => _isSupplyTypeSupported;
            set => SetProperty(ref _isSupplyTypeSupported, value);
        }
        public List<TrnUIEnumValue<DeviceElectricSupplyKind>> _supplyTypes;
        public List<TrnUIEnumValue<DeviceElectricSupplyKind>> SupplyTypes
        {
            get => _supplyTypes;
            protected set => SetProperty(ref _supplyTypes, value);
        }

        private TrnUIEnumValue<DeviceElectricSupplyKind> _SUPPLY_DIR;
        public TrnUIEnumValue<DeviceElectricSupplyKind> SUPPLY_DIR
        {
            get => _SUPPLY_DIR;
            set => SetProperty(ref _SUPPLY_DIR, value);
        }

        public List<TrnUIEnumValue<MdmDeviceLanguage>> _languages;
        public List<TrnUIEnumValue<MdmDeviceLanguage>> Languages
        {
            get => _languages;
            protected set => SetProperty(ref _languages, value);
        }

        private TrnUIEnumValue<MdmDeviceLanguage> _LANGUAGE;
        public TrnUIEnumValue<MdmDeviceLanguage> LANGUAGE
        {
            get => _LANGUAGE;
            set => SetProperty(ref _LANGUAGE, value);
        }

        private bool _isSelectedLanguageSupported;
        public bool IsSelectedLanguageSupported
        {
            get => _isSelectedLanguageSupported;
            set
            {
                SetProperty(ref _isSelectedLanguageSupported, value);
                RaisePropertyChanged(nameof(LANGUAGE));
                RaisePropertyChanged(nameof(IsSelectedLanguageSupported));
            }
        }

        private string _MESSAGE_1;
        public string MESSAGE_1
        {
            get => _MESSAGE_1;
            set => SetProperty(ref _MESSAGE_1, value);
        }

        private bool _isMessage1Supported;
        public bool IsMessage1Supported
        {
            get => _isMessage1Supported;
            set => SetProperty(ref _isMessage1Supported, value);
        }

        private string _MESSAGE_2;
        public string MESSAGE_2
        {
            get => _MESSAGE_2;
            set => SetProperty(ref _MESSAGE_2, value);
        }

        private bool _isMessage2Supported;
        public bool IsMessage2Supported
        {
            get => _isMessage2Supported;
            set => SetProperty(ref _isMessage2Supported, value);
        }

        private string _MESSAGE_3;
        public string MESSAGE_3
        {
            get => _MESSAGE_3;
            set => SetProperty(ref _MESSAGE_3, value);
        }

        private bool _isMessage3Supported;
        public bool IsMessage3Supported
        {
            get => _isMessage3Supported;
            set => SetProperty(ref _isMessage3Supported, value);
        }

        private string _MESSAGE_4;
        public string MESSAGE_4
        {
            get => _MESSAGE_4;
            set => SetProperty(ref _MESSAGE_4, value);
        }
        private bool _isMessage4Supported;
        public bool IsMessage4Supported
        {
            get => _isMessage4Supported;
            set => SetProperty(ref _isMessage4Supported, value);
        }

        private string _MESSAGE_5;
        public string MESSAGE_5
        {
            get => _MESSAGE_5;
            set => SetProperty(ref _MESSAGE_5, value);
        }

        private bool _isMessage5Supported;
        public bool IsMessage5Supported
        {
            get => _isMessage5Supported;
            set => SetProperty(ref _isMessage5Supported, value);
        }

        private string _TRADER_NAME;
        public string TRADER_NAME
        {
            get => _TRADER_NAME;
            set => SetProperty(ref _TRADER_NAME, value);
        }

        private bool _isTraderDescriptionSupported;
        public bool IsTraderDescriptionSupported
        {
            get => _isTraderDescriptionSupported;
            set => SetProperty(ref _isTraderDescriptionSupported, value);
        }

        private string _TRADER_PHONE;
        public string TRADER_PHONE
        {
            get => _TRADER_PHONE;
            set => SetProperty(ref _TRADER_PHONE, value);
        }

        private bool _isTraderPhoneSupported;
        public bool IsTraderPhoneSupported
        {
            get => _isTraderPhoneSupported;
            set => SetProperty(ref _isTraderPhoneSupported, value);
        }

        private string _EID_CUSTOMER;
        public string EID_CUSTOMER
        {
            get => _EID_CUSTOMER;
            set => SetProperty(ref _EID_CUSTOMER, value);
        }

        private bool _isCustomerCodeSupported;
        public bool IsCustomerCodeSupported
        {
            get => _isCustomerCodeSupported;
            set => SetProperty(ref _isCustomerCodeSupported, value);
        }

        private DateTime? _CONTRACT_START_DATE;
        public DateTime? CONTRACT_START_DATE
        {
            get => _CONTRACT_START_DATE;
            set
            {
                SetProperty(ref _CONTRACT_START_DATE, value);
                RaisePropertyChanged(nameof(SupplyContractStartDateAsText));
            }
        }
        public string SupplyContractStartDateAsText { get => CONTRACT_START_DATE?.AsFormattedDateTimeString("d"); }

        private bool _isSupplyContractStartDateSupported;
        public bool IsSupplyContractStartDateSupported
        {
            get => _isSupplyContractStartDateSupported;
            set => SetProperty(ref _isSupplyContractStartDateSupported, value);
        }

        private uint? _RIM_A1_CUR;
        public uint? RIM_A1_CUR
        {
            get => _RIM_A1_CUR;
            set => SetProperty(ref _RIM_A1_CUR, value);
        }

        private bool _isCurrentActiveEnergyInputT1Supported;
        public bool IsCurrentActiveEnergyInputT1Supported
        {
            get => _isCurrentActiveEnergyInputT1Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT1Supported, value);
        }

        private uint? _RIM_A2_CUR;
        public uint? RIM_A2_CUR
        {
            get => _RIM_A2_CUR;
            set => SetProperty(ref _RIM_A2_CUR, value);
        }

        private bool _isCurrentActiveEnergyInputT2Supported;
        public bool IsCurrentActiveEnergyInputT2Supported
        {
            get => _isCurrentActiveEnergyInputT2Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT2Supported, value);
        }

        private uint? _RIM_A3_CUR;
        public uint? RIM_A3_CUR
        {
            get => _RIM_A3_CUR;
            set => SetProperty(ref _RIM_A3_CUR, value);
        }

        private bool _isCurrentActiveEnergyInputT3Supported;
        public bool IsCurrentActiveEnergyInputT3Supported
        {
            get => _isCurrentActiveEnergyInputT3Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT3Supported, value);
        }

        private uint? _RIM_A4_CUR;
        public uint? RIM_A4_CUR
        {
            get => _RIM_A4_CUR;
            set => SetProperty(ref _RIM_A4_CUR, value);
        }

        private bool _isCurrentActiveEnergyInputT4Supported;
        public bool IsCurrentActiveEnergyInputT4Supported
        {
            get => _isCurrentActiveEnergyInputT4Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT4Supported, value);
        }

        private uint? _RIM_A5_CUR;
        public uint? RIM_A5_CUR
        {
            get => _RIM_A5_CUR;
            set => SetProperty(ref _RIM_A5_CUR, value);
        }

        private bool _isCurrentActiveEnergyInputT5Supported;
        public bool IsCurrentActiveEnergyInputT5Supported
        {
            get => _isCurrentActiveEnergyInputT5Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT5Supported, value);
        }

        private uint? _RIM_A6_CUR;
        public uint? RIM_A6_CUR
        {
            get => _RIM_A6_CUR;
            set => SetProperty(ref _RIM_A6_CUR, value);
        }

        private bool _isCurrentActiveEnergyInputT6Supported;
        public bool IsCurrentActiveEnergyInputT6Supported
        {
            get => _isCurrentActiveEnergyInputT6Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT6Supported, value);
        }

        private uint? _RIM_A1_PRE;
        public uint? RIM_A1_PRE
        {
            get => _RIM_A1_PRE;
            set => SetProperty(ref _RIM_A1_PRE, value);
        }

        private bool _isPreviousActiveEnergyInputT1Supported;
        public bool IsPreviousActiveEnergyInputT1Supported
        {
            get => _isPreviousActiveEnergyInputT1Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT1Supported, value);
        }

        private uint? _RIM_A2_PRE;
        public uint? RIM_A2_PRE
        {
            get => _RIM_A2_PRE;
            set => SetProperty(ref _RIM_A2_PRE, value);
        }

        private bool _isPreviousActiveEnergyInputT2Supported;
        public bool IsPreviousActiveEnergyInputT2Supported
        {
            get => _isPreviousActiveEnergyInputT2Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT2Supported, value);
        }

        private uint? _RIM_A3_PRE;
        public uint? RIM_A3_PRE
        {
            get => _RIM_A3_PRE;
            set => SetProperty(ref _RIM_A3_PRE, value);
        }

        private bool _isPreviousActiveEnergyInputT3Supported;
        public bool IsPreviousActiveEnergyInputT3Supported
        {
            get => _isPreviousActiveEnergyInputT3Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT3Supported, value);
        }

        private uint? _RIM_A4_PRE;
        public uint? RIM_A4_PRE
        {
            get => _RIM_A4_PRE;
            set => SetProperty(ref _RIM_A4_PRE, value);
        }

        private bool _isPreviousActiveEnergyInputT4Supported;
        public bool IsPreviousActiveEnergyInputT4Supported
        {
            get => _isPreviousActiveEnergyInputT4Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT4Supported, value);
        }

        private uint? _RIM_A5_PRE;
        public uint? RIM_A5_PRE
        {
            get => _RIM_A5_PRE;
            set => SetProperty(ref _RIM_A5_PRE, value);
        }

        private bool _isPreviousActiveEnergyInputT5Supported;
        public bool IsPreviousActiveEnergyInputT5Supported
        {
            get => _isPreviousActiveEnergyInputT5Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT5Supported, value);
        }

        private uint? _RIM_A6_PRE;
        public uint? RIM_A6_PRE
        {
            get => _RIM_A6_PRE;
            set => SetProperty(ref _RIM_A6_PRE, value);
        }

        private bool _isPreviousActiveEnergyInputT6Supported;
        public bool IsPreviousActiveEnergyInputT6Supported
        {
            get => _isPreviousActiveEnergyInputT6Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT6Supported, value);
        }

        private DateTime? _RIM_TS_PRE;
        public DateTime? RIM_TS_PRE
        {
            get => _RIM_TS_PRE;
            set => SetProperty(ref _RIM_TS_PRE, value);
        }

        private bool _isPreviousReadingTimestampSupported;
        public bool IsPreviousReadingTimestampSupported
        {
            get => _isPreviousReadingTimestampSupported;
            set => SetProperty(ref _isPreviousReadingTimestampSupported, value);
        }

        private DateTime? _RIM_TS_CUR;
        public DateTime? RIM_TS_CUR
        {
            get => _RIM_TS_CUR;
            set => SetProperty(ref _RIM_TS_CUR, value);
        }

        private bool _isCurrentReadingTimestampSupported;
        public bool IsCurrentReadingTimestampSupported
        {
            get => _isCurrentReadingTimestampSupported;
            set => SetProperty(ref _isCurrentReadingTimestampSupported, value);
        }

        public IEnumerable<uint?> PowerReductionFactors { get; } = new uint?[] { 0, 15, 100 };

        private bool _isPowerReductionFactorSupported;
        public bool IsPowerReductionFactorSupported
        {
            get => _isPowerReductionFactorSupported;
            set => SetProperty(ref _isPowerReductionFactorSupported, value);
        }

        private uint? _REDUCTION_FACTOR;
        public uint? REDUCTION_FACTOR
        {
            get => _REDUCTION_FACTOR;
            set => SetProperty(ref _REDUCTION_FACTOR, value);
        }

        private string _PEGI_CODE;
        public string PEGI_CODE
        {
            get => _PEGI_CODE;
            set => SetProperty(ref _PEGI_CODE, value);
        }

        private bool _isPegiCodeSupported;
        public bool IsPegiCodeSupported
        {
            get => _isPegiCodeSupported;
            set => SetProperty(ref _isPegiCodeSupported, value);
        }

        private List<TrnUIEnumValue<MdmSupplyStatus>> _supplyStatuses;
        public List<TrnUIEnumValue<MdmSupplyStatus>> SupplyStatuses
        {
            get => _supplyStatuses;
            protected set => SetProperty(ref _supplyStatuses, value);
        }
        private TrnUIEnumValue<MdmSupplyStatus> _STATUS;
        public TrnUIEnumValue<MdmSupplyStatus> STATUS
        {
            get => _STATUS;
            set => SetProperty(ref _STATUS, value);
        }

        private bool _isSupplyStatusSupported;
        public bool IsSupplyStatusSupported
        {
            get => _isSupplyStatusSupported;
            set => SetProperty(ref _isSupplyStatusSupported, value);
        }

        private DateTime? _ACTIVATION_DATE;
        public DateTime? ACTIVATION_DATE
        {
            get => _ACTIVATION_DATE;
            set => SetProperty(ref _ACTIVATION_DATE, value);
        }

        private bool _isSupplyStartDateSupported;
        public bool IsSupplyStartDateSupported
        {
            get => _isSupplyStartDateSupported;
            set => SetProperty(ref _isSupplyStartDateSupported, value);
        }

        private DateTime? _DEACTIVATION_DATE;
        public DateTime? DEACTIVATION_DATE
        {
            get => _DEACTIVATION_DATE;
            set => SetProperty(ref _DEACTIVATION_DATE, value);
        }

        private bool _isSupplyEndDateSupported;
        public bool IsSupplyEndDateSupported
        {
            get => _isSupplyEndDateSupported;
            set => SetProperty(ref _isSupplyEndDateSupported, value);
        }

        private string _DISPLAY_CODE;
        public string DISPLAY_CODE
        {
            get => _DISPLAY_CODE;
            set => SetProperty(ref _DISPLAY_CODE, value);
        }

        private bool _isDisplayCodeSupported;
        public bool IsDisplayCodeSupported
        {
            get => _isDisplayCodeSupported;
            set => SetProperty(ref _isDisplayCodeSupported, value);
        }

        public List<uint?> _SampleFrequencies;
        public List<uint?> SampleFrequencies
        {
            get => _SampleFrequencies;
            protected set => SetProperty(ref _SampleFrequencies, value);
        }

        private uint? _SAMPLE_FREQUENCY;
        public uint? SAMPLE_FREQUENCY
        {
            get => _SAMPLE_FREQUENCY;
            set => SetProperty(ref _SAMPLE_FREQUENCY, value);
        }

        private bool _isSampleFrequencySupported;
        public bool IsSampleFrequencySupported
        {
            get => _isSampleFrequencySupported;
            set => SetProperty(ref _isSampleFrequencySupported, value);
        }

        private string _CALENDAR_CODE;
        public string CALENDAR_CODE
        {
            get => _CALENDAR_CODE;
            set => SetProperty(ref _CALENDAR_CODE, value);
        }

        private bool _isCalendarCodeSupported;
        public bool IsCalendarCodeSupported
        {
            get => _isCalendarCodeSupported;
            set => SetProperty(ref _isCalendarCodeSupported, value);
        }

        private DateTime? _INITIAL_DATE;
        public DateTime? INITIAL_DATE
        {
            get => _INITIAL_DATE;
            set => SetProperty(ref _INITIAL_DATE, value);
        }

        private bool _isBillingStartDateSupported;
        public bool IsBillingStartDateSupported
        {
            get => _isBillingStartDateSupported;
            set => SetProperty(ref _isBillingStartDateSupported, value);
        }

        private string _JWT_TOKEN;
        public string JWT_TOKEN
        {
            get => _JWT_TOKEN;
            set => SetProperty(ref _JWT_TOKEN, value);
        }

        private string _SEND_DATA_TO;
        public string SEND_DATA_TO
        {
            get => _SEND_DATA_TO;
            set => SetProperty(ref _SEND_DATA_TO, value);
        }

        private string _MT_PACKAGE_VERSION;
        public string MT_PACKAGE_VERSION
        {
            get => _MT_PACKAGE_VERSION;
            set => SetProperty(ref _MT_PACKAGE_VERSION, value);
        }

        private string _MT_PACKAGE_NAME;
        public string MT_PACKAGE_NAME
        {
            get => _MT_PACKAGE_NAME;
            set => SetProperty(ref _MT_PACKAGE_NAME, value);
        }

        private int? _BIDIR;
        public int? BIDIR
        {
            get => _BIDIR;
            set => SetProperty(ref _BIDIR, value);
        }

        private List<TrnUIEnumValue<SMPRResultCode>> _resultCodes;
        public List<TrnUIEnumValue<SMPRResultCode>> ResultCodes
        {
            get => _resultCodes;
            protected set => SetProperty(ref _resultCodes, value);
        }

        private TrnUIEnumValue<SMPRResultCode> _resultCode;
        public TrnUIEnumValue<SMPRResultCode> ResultCode
        {
            get => _resultCode;
            set => SetProperty(ref _resultCode, value);
        }

        private string _resultError;
        public string ResultError
        {
            get => _resultError;
            set => SetProperty(ref _resultError, value);
        }

        private string _METER_SERIAL_NUMBER;
        public string METER_SERIAL_NUMBER
        {
            get => _METER_SERIAL_NUMBER;
            set => SetProperty(ref _METER_SERIAL_NUMBER, value);
        }

        private string _METER_CODE;
        public string METER_CODE
        {
            get => _METER_CODE;
            set => SetProperty(ref _METER_CODE, value);
        }

        private string _NORMAL_STATUS_WORD;
        public string NORMAL_STATUS_WORD
        {
            get => _NORMAL_STATUS_WORD;
            set => SetProperty(ref _NORMAL_STATUS_WORD, value);
        }

        private string _EXTENDED_STATUS_WORD;
        public string EXTENDED_STATUS_WORD
        {
            get => _EXTENDED_STATUS_WORD;
            set => SetProperty(ref _EXTENDED_STATUS_WORD, value);
        }

        private string _EXTENDED_STATUS_WORD_2;
        public string EXTENDED_STATUS_WORD_2
        {
            get => _EXTENDED_STATUS_WORD_2;
            set => SetProperty(ref _EXTENDED_STATUS_WORD_2, value);
        }

        private string _EXTENDED_STATUS_WORD_3;
        public string EXTENDED_STATUS_WORD_3
        {
            get => _EXTENDED_STATUS_WORD_3;
            set => SetProperty(ref _EXTENDED_STATUS_WORD_3, value);
        }

        private string _HARDWARE_VERSION;
        public string HARDWARE_VERSION
        {
            get => _HARDWARE_VERSION;
            set => SetProperty(ref _HARDWARE_VERSION, value);
        }

        private string _SOFTWARE_VERSION;
        public string SOFTWARE_VERSION
        {
            get => _SOFTWARE_VERSION;
            set => SetProperty(ref _SOFTWARE_VERSION, value);
        }

        private string _APP2_SOFTWARE_VERSION;
        public string APP2_SOFTWARE_VERSION
        {
            get => _APP2_SOFTWARE_VERSION;
            set => SetProperty(ref _APP2_SOFTWARE_VERSION, value);
        }

        private string _SWVRFIXED;
        public string SWVRFIXED
        {
            get => _SWVRFIXED;
            set => SetProperty(ref _SWVRFIXED, value);
        }

        private string _METER_TYPE;
        public string METER_TYPE
        {
            get => _METER_TYPE;
            set => SetProperty(ref _METER_TYPE, value);
        }

        private List<uint?> _billingPeriodicities;
        public List<uint?> BillingPeriodicities
        {
            get => _billingPeriodicities;
            set => SetProperty(ref _billingPeriodicities, value);
        }

        private uint? _PERIODICITY;
        public uint? PERIODICITY
        {
            get => _PERIODICITY;
            set => SetProperty(ref _PERIODICITY, value);
        }

        private bool _isBillingPeriodicitySupported;
        public bool IsBillingPeriodicitySupported
        {
            get => _isBillingPeriodicitySupported;
            set => SetProperty(ref _isBillingPeriodicitySupported, value);
        }

        private List<uint?> _Tsens;
        public List<uint?> Tsens
        {
            get => _Tsens;
            set => SetProperty(ref _Tsens, value);
        }

        private uint? _TSEN;
        public uint? TSEN
        {
            get => _TSEN;
            set => SetProperty(ref _TSEN, value);
        }

        private bool _isTsenSupported;
        public bool IsTsenSupported
        {
            get => _isTsenSupported;
            set => SetProperty(ref _isTsenSupported, value);
        }

        private string _ADCE;
        public string ADCE
        {
            get => _ADCE;
            set => SetProperty(ref _ADCE, value);
        }

        private string _CUST_ID_INFORCE;
        public string CUST_ID_INFORCE
        {
            get => _CUST_ID_INFORCE;
            set => SetProperty(ref _CUST_ID_INFORCE, value);
        }

        private bool _isInterestedToPreviousReadings = false;
        public bool IsInterestedToPreviousReadings
        {
            get => _isInterestedToPreviousReadings;
            set => SetProperty(ref _isInterestedToPreviousReadings, value);
        }

        private DateTime? _DT_EXECUTION_PREVIOUS;
        public DateTime? DT_EXECUTION_PREVIOUS
        {
            get => _DT_EXECUTION_PREVIOUS;
            set => SetProperty(ref _DT_EXECUTION_PREVIOUS, value);
        }

        private DateTime? _EXECUTION_DATE;
        public DateTime? EXECUTION_DATE
        {
            get => _EXECUTION_DATE;
            set => SetProperty(ref _EXECUTION_DATE, value);
        }

        private string _GROUP_TYPE;
        public string GROUP_TYPE
        {
            get => _GROUP_TYPE;
            set => SetProperty(ref _GROUP_TYPE, value);
        }

        private double? _ET_CURRENT;
        public double? ET_CURRENT
        {
            get => _ET_CURRENT;
            set => SetProperty(ref _ET_CURRENT, value);
        }

        private double? _RAT_CURRENT;
        public double? RAT_CURRENT
        {
            get => _RAT_CURRENT;
            set => SetProperty(ref _RAT_CURRENT, value);
        }

        private double? _W_CURRENT;
        public double? W_CURRENT
        {
            get => _W_CURRENT;
            set => SetProperty(ref _W_CURRENT, value);
        }

        private DateTime? _DT_W_CURRENT;
        public DateTime? DT_W_CURRENT
        {
            get => _DT_W_CURRENT;
            set => SetProperty(ref _DT_W_CURRENT, value);
        }

        private double? _ET1_CURRENT;
        public double? ET1_CURRENT
        {
            get => _ET1_CURRENT;
            set => SetProperty(ref _ET1_CURRENT, value);
        }

        private double? _RAT1_CURRENT;
        public double? RAT1_CURRENT
        {
            get => _RAT1_CURRENT;
            set => SetProperty(ref _RAT1_CURRENT, value);
        }

        private double? _W1_CURRENT;
        public double? W1_CURRENT
        {
            get => _W1_CURRENT;
            set => SetProperty(ref _W1_CURRENT, value);
        }

        private DateTime? _DT_W1_CURRENT;
        public DateTime? DT_W1_CURRENT
        {
            get => _DT_W1_CURRENT;
            set => SetProperty(ref _DT_W1_CURRENT, value);
        }

        private double? _ET2_CURRENT;
        public double? ET2_CURRENT
        {
            get => _ET2_CURRENT;
            set => SetProperty(ref _ET2_CURRENT, value);
        }

        private double? _RAT2_CURRENT;
        public double? RAT2_CURRENT
        {
            get => _RAT2_CURRENT;
            set => SetProperty(ref _RAT2_CURRENT, value);
        }

        private double? _W2_CURRENT;
        public double? W2_CURRENT
        {
            get => _W2_CURRENT;
            set => SetProperty(ref _W2_CURRENT, value);
        }

        private DateTime? _DT_W2_CURRENT;
        public DateTime? DT_W2_CURRENT
        {
            get => _DT_W2_CURRENT;
            set => SetProperty(ref _DT_W2_CURRENT, value);
        }

        private double? _ET3_CURRENT;
        public double? ET3_CURRENT
        {
            get => _ET3_CURRENT;
            set => SetProperty(ref _ET3_CURRENT, value);
        }

        private double? _RAT3_CURRENT;
        public double? RAT3_CURRENT
        {
            get => _RAT3_CURRENT;
            set => SetProperty(ref _RAT3_CURRENT, value);
        }

        private double? _W3_CURRENT;
        public double? W3_CURRENT
        {
            get => _W3_CURRENT;
            set => SetProperty(ref _W3_CURRENT, value);
        }

        private DateTime? _DT_W3_CURRENT;
        public DateTime? DT_W3_CURRENT
        {
            get => _DT_W3_CURRENT;
            set => SetProperty(ref _DT_W3_CURRENT, value);
        }

        private double? _ET4_CURRENT;
        public double? ET4_CURRENT
        {
            get => _ET4_CURRENT;
            set => SetProperty(ref _ET4_CURRENT, value);
        }

        private double? _RAT4_CURRENT;
        public double? RAT4_CURRENT
        {
            get => _RAT4_CURRENT;
            set => SetProperty(ref _RAT4_CURRENT, value);
        }

        private double? _W4_CURRENT;
        public double? W4_CURRENT
        {
            get => _W4_CURRENT;
            set => SetProperty(ref _W4_CURRENT, value);
        }

        private DateTime? _DT_W4_CURRENT;
        public DateTime? DT_W4_CURRENT
        {
            get => _DT_W4_CURRENT;
            set => SetProperty(ref _DT_W4_CURRENT, value);
        }

        private double? _ET5_CURRENT;
        public double? ET5_CURRENT
        {
            get => _ET5_CURRENT;
            set => SetProperty(ref _ET5_CURRENT, value);
        }

        private double? _RAT5_CURRENT;
        public double? RAT5_CURRENT
        {
            get => _RAT5_CURRENT;
            set => SetProperty(ref _RAT5_CURRENT, value);
        }

        private double? _W5_CURRENT;
        public double? W5_CURRENT
        {
            get => _W5_CURRENT;
            set => SetProperty(ref _W5_CURRENT, value);
        }

        private DateTime? _DT_W5_CURRENT;
        public DateTime? DT_W5_CURRENT
        {
            get => _DT_W5_CURRENT;
            set => SetProperty(ref _DT_W5_CURRENT, value);
        }

        private double? _ET6_CURRENT;
        public double? ET6_CURRENT
        {
            get => _ET6_CURRENT;
            set => SetProperty(ref _ET6_CURRENT, value);
        }

        private double? _RAT6_CURRENT;
        public double? RAT6_CURRENT
        {
            get => _RAT6_CURRENT;
            set => SetProperty(ref _RAT6_CURRENT, value);
        }

        private double? _W6_CURRENT;
        public double? W6_CURRENT
        {
            get => _W6_CURRENT;
            set => SetProperty(ref _W6_CURRENT, value);
        }

        private DateTime? _DT_W6_CURRENT;
        public DateTime? DT_W6_CURRENT
        {
            get => _DT_W6_CURRENT;
            set => SetProperty(ref _DT_W6_CURRENT, value);
        }

        private string _ERC4_CURRENT;
        public string ERC4_CURRENT
        {
            get => _ERC4_CURRENT;
            set => SetProperty(ref _ERC4_CURRENT, value);
        }

        private string _ERC2_PROD_CURRENT;
        public string ERC2_PROD_CURRENT
        {
            get => _ERC2_PROD_CURRENT;
            set => SetProperty(ref _ERC2_PROD_CURRENT, value);
        }

        private string _OLU;
        public string OLU
        {
            get => _OLU;
            set => SetProperty(ref _OLU, value);
        }

        private string _DRAM;
        public string DRAM
        {
            get => _DRAM;
            set => SetProperty(ref _DRAM, value);
        }

        private string _CAPACITY;
        public string CAPACITY
        {
            get => _CAPACITY;
            set => SetProperty(ref _CAPACITY, value);
        }

        private string _DISI_INFORCE;
        public string DISI_INFORCE
        {
            get => _DISI_INFORCE;
            set => SetProperty(ref _DISI_INFORCE, value);
        }

        private string _ERC1_CURRENT;
        public string ERC1_CURRENT
        {
            get => _ERC1_CURRENT;
            set => SetProperty(ref _ERC1_CURRENT, value);
        }

        private string _MAG;
        public string MAG
        {
            get => _MAG;
            set => SetProperty(ref _MAG, value);
        }

        private string _ID_DEVICE;
        public string ID_DEVICE
        {
            get => _ID_DEVICE;
            set => SetProperty(ref _ID_DEVICE, value);
        }

        private string _BASIC_CURRENT;
        public string BASIC_CURRENT
        {
            get => _BASIC_CURRENT;
            set => SetProperty(ref _BASIC_CURRENT, value);
        }

        private string _MANUFACTURING_YEAR;
        public string MANUFACTURING_YEAR
        {
            get => _MANUFACTURING_YEAR;
            set => SetProperty(ref _MANUFACTURING_YEAR, value);
        }

        private string _E_PLUS;
        public string E_PLUS
        {
            get => _E_PLUS;
            set => SetProperty(ref _E_PLUS, value);
        }

        private string _ENELTEL_INFORCE;
        public string ENELTEL_INFORCE
        {
            get => _ENELTEL_INFORCE;
            set => SetProperty(ref _ENELTEL_INFORCE, value);
        }

        private string _ONSI;
        public string ONSI
        {
            get => _ONSI;
            set => SetProperty(ref _ONSI, value);
        }

        private string _ERC1_PROD_CURRENT;
        public string ERC1_PROD_CURRENT
        {
            get => _ERC1_PROD_CURRENT;
            set => SetProperty(ref _ERC1_PROD_CURRENT, value);
        }

        private string _DMIS;
        public string DMIS
        {
            get => _DMIS;
            set => SetProperty(ref _DMIS, value);
        }

        private string _ERC3_CURRENT;
        public string ERC3_CURRENT
        {
            get => _ERC3_CURRENT;
            set => SetProperty(ref _ERC3_CURRENT, value);
        }

        private string _ERC3_PROD_CURRENT;
        public string ERC3_PROD_CURRENT
        {
            get => _ERC3_PROD_CURRENT;
            set => SetProperty(ref _ERC3_PROD_CURRENT, value);
        }

        private double? _ET_NEG_CURRENT;
        public double? ET_NEG_CURRENT
        {
            get => _ET_NEG_CURRENT;
            set => SetProperty(ref _ET_NEG_CURRENT, value);
        }

        private double? _ERI_PROD_CURRENT;
        public double? ERI_PROD_CURRENT
        {
            get => _ERI_PROD_CURRENT;
            set => SetProperty(ref _ERI_PROD_CURRENT, value);
        }

        private double? _W_PRODOTTA_T_CURRENT;
        public double? W_PRODOTTA_T_CURRENT
        {
            get => _W_PRODOTTA_T_CURRENT;
            set => SetProperty(ref _W_PRODOTTA_T_CURRENT, value);
        }

        private DateTime? _DT_W_PRODOTTA_T_CURRENT;
        public DateTime? DT_W_PRODOTTA_T_CURRENT
        {
            get => _DT_W_PRODOTTA_T_CURRENT;
            set => SetProperty(ref _DT_W_PRODOTTA_T_CURRENT, value);
        }

        private double? _ET1_NEG_CURRENT;
        public double? ET1_NEG_CURRENT
        {
            get => _ET1_NEG_CURRENT;
            set => SetProperty(ref _ET1_NEG_CURRENT, value);
        }

        private double? _ERI1_PROD_CURRENT;
        public double? ERI1_PROD_CURRENT
        {
            get => _ERI1_PROD_CURRENT;
            set => SetProperty(ref _ERI1_PROD_CURRENT, value);
        }

        private double? _W_PRODOTTA_T1_CURRENT;
        public double? W_PRODOTTA_T1_CURRENT
        {
            get => _W_PRODOTTA_T1_CURRENT;
            set => SetProperty(ref _W_PRODOTTA_T1_CURRENT, value);
        }

        private DateTime? _DT_W_PRODOTTA_T1_CURRENT;
        public DateTime? DT_W_PRODOTTA_T1_CURRENT
        {
            get => _DT_W_PRODOTTA_T1_CURRENT;
            set => SetProperty(ref _DT_W_PRODOTTA_T1_CURRENT, value);
        }

        private double? _ET2_NEG_CURRENT;
        public double? ET2_NEG_CURRENT
        {
            get => _ET2_NEG_CURRENT;
            set => SetProperty(ref _ET2_NEG_CURRENT, value);
        }

        private double? _ERI2_PROD_CURRENT;
        public double? ERI2_PROD_CURRENT
        {
            get => _ERI2_PROD_CURRENT;
            set => SetProperty(ref _ERI2_PROD_CURRENT, value);
        }

        private double? _W_PRODOTTA_T2_CURRENT;
        public double? W_PRODOTTA_T2_CURRENT
        {
            get => _W_PRODOTTA_T2_CURRENT;
            set => SetProperty(ref _W_PRODOTTA_T2_CURRENT, value);
        }

        private DateTime? _DT_W_PRODOTTA_T2_CURRENT;
        public DateTime? DT_W_PRODOTTA_T2_CURRENT
        {
            get => _DT_W_PRODOTTA_T2_CURRENT;
            set => SetProperty(ref _DT_W_PRODOTTA_T2_CURRENT, value);
        }

        private double? _ET3_NEG_CURRENT;
        public double? ET3_NEG_CURRENT
        {
            get => _ET3_NEG_CURRENT;
            set => SetProperty(ref _ET3_NEG_CURRENT, value);
        }

        private double? _ERI3_PROD_CURRENT;
        public double? ERI3_PROD_CURRENT
        {
            get => _ERI3_PROD_CURRENT;
            set => SetProperty(ref _ERI3_PROD_CURRENT, value);
        }

        private double? _W_PRODOTTA_T3_CURRENT;
        public double? W_PRODOTTA_T3_CURRENT
        {
            get => _W_PRODOTTA_T3_CURRENT;
            set => SetProperty(ref _W_PRODOTTA_T3_CURRENT, value);
        }

        private DateTime? _DT_W_PRODOTTA_T3_CURRENT;
        public DateTime? DT_W_PRODOTTA_T3_CURRENT
        {
            get => _DT_W_PRODOTTA_T3_CURRENT;
            set => SetProperty(ref _DT_W_PRODOTTA_T3_CURRENT, value);
        }

        private double? _ET4_NEG_CURRENT;
        public double? ET4_NEG_CURRENT
        {
            get => _ET4_NEG_CURRENT;
            set => SetProperty(ref _ET4_NEG_CURRENT, value);
        }

        private double? _ERI4_PROD_CURRENT;
        public double? ERI4_PROD_CURRENT
        {
            get => _ERI4_PROD_CURRENT;
            set => SetProperty(ref _ERI4_PROD_CURRENT, value);
        }

        private double? _W_PRODOTTA_T4_CURRENT;
        public double? W_PRODOTTA_T4_CURRENT
        {
            get => _W_PRODOTTA_T4_CURRENT;
            set => SetProperty(ref _W_PRODOTTA_T4_CURRENT, value);
        }

        private DateTime? _DT_W_PRODOTTA_T4_CURRENT;
        public DateTime? DT_W_PRODOTTA_T4_CURRENT
        {
            get => _DT_W_PRODOTTA_T4_CURRENT;
            set => SetProperty(ref _DT_W_PRODOTTA_T4_CURRENT, value);
        }

        private double? _ET5_NEG_CURRENT;
        public double? ET5_NEG_CURRENT
        {
            get => _ET5_NEG_CURRENT;
            set => SetProperty(ref _ET5_NEG_CURRENT, value);
        }

        private double? _ERI5_PROD_CURRENT;
        public double? ERI5_PROD_CURRENT
        {
            get => _ERI5_PROD_CURRENT;
            set => SetProperty(ref _ERI5_PROD_CURRENT, value);
        }

        private double? _W_PRODOTTA_T5_CURRENT;
        public double? W_PRODOTTA_T5_CURRENT
        {
            get => _W_PRODOTTA_T5_CURRENT;
            set => SetProperty(ref _W_PRODOTTA_T5_CURRENT, value);
        }

        private DateTime? _DT_W_PRODOTTA_T5_CURRENT;
        public DateTime? DT_W_PRODOTTA_T5_CURRENT
        {
            get => _DT_W_PRODOTTA_T5_CURRENT;
            set => SetProperty(ref _DT_W_PRODOTTA_T5_CURRENT, value);
        }

        private double? _ET6_NEG_CURRENT;
        public double? ET6_NEG_CURRENT
        {
            get => _ET6_NEG_CURRENT;
            set => SetProperty(ref _ET6_NEG_CURRENT, value);
        }

        private double? _ERI6_PROD_CURRENT;
        public double? ERI6_PROD_CURRENT
        {
            get => _ERI6_PROD_CURRENT;
            set => SetProperty(ref _ERI6_PROD_CURRENT, value);
        }

        private double? _W_PRODOTTA_T6_CURRENT;
        public double? W_PRODOTTA_T6_CURRENT
        {
            get => _W_PRODOTTA_T6_CURRENT;
            set => SetProperty(ref _W_PRODOTTA_T6_CURRENT, value);
        }

        private DateTime? _DT_W_PRODOTTA_T6_CURRENT;
        public DateTime? DT_W_PRODOTTA_T6_CURRENT
        {
            get => _DT_W_PRODOTTA_T6_CURRENT;
            set => SetProperty(ref _DT_W_PRODOTTA_T6_CURRENT, value);
        }

        private string _DFLA;
        public string DFLA
        {
            get => _DFLA;
            set => SetProperty(ref _DFLA, value);
        }

        private string _PIC;
        public string PIC
        {
            get => _PIC;
            set => SetProperty(ref _PIC, value);
        }

        private string _MANUFACTURER;
        public string MANUFACTURER
        {
            get => _MANUFACTURER;
            set => SetProperty(ref _MANUFACTURER, value);
        }

        private string _ERC5_PROD_CURRENT;
        public string ERC5_PROD_CURRENT
        {
            get => _ERC5_PROD_CURRENT;
            set => SetProperty(ref _ERC5_PROD_CURRENT, value);
        }

        private string _WOG;
        public string WOG
        {
            get => _WOG;
            set => SetProperty(ref _WOG, value);
        }

        private string _INTA;
        public string INTA
        {
            get => _INTA;
            set => SetProperty(ref _INTA, value);
        }

        private string _PAD;
        public string PAD
        {
            get => _PAD;
            set => SetProperty(ref _PAD, value);
        }

        private string _VRSW_MODEM;
        public string VRSW_MODEM
        {
            get => _VRSW_MODEM;
            set => SetProperty(ref _VRSW_MODEM, value);
        }

        private string _SGR;
        public string SGR
        {
            get => _SGR;
            set => SetProperty(ref _SGR, value);
        }

        private string _FVP;
        public string FVP
        {
            get => _FVP;
            set => SetProperty(ref _FVP, value);
        }

        private string _ALL;
        public string ALL
        {
            get => _ALL;
            set => SetProperty(ref _ALL, value);
        }        

        private string _ERC6_CURRENT;
        public string ERC6_CURRENT
        {
            get => _ERC6_CURRENT;
            set => SetProperty(ref _ERC6_CURRENT, value);
        }

        

        private string _ERC2_CURRENT;
        public string ERC2_CURRENT
        {
            get => _ERC2_CURRENT;
            set => SetProperty(ref _ERC2_CURRENT, value);
        }

        private string _SERIAL_NUM_CE;
        public string SERIAL_NUM_CE
        {
            get => _SERIAL_NUM_CE;
            set => SetProperty(ref _SERIAL_NUM_CE, value);
        }

        private string _NAMEPLATE_VOLTAGE;
        public string NAMEPLATE_VOLTAGE
        {
            get => _NAMEPLATE_VOLTAGE;
            set => SetProperty(ref _NAMEPLATE_VOLTAGE, value);
        }

        private string _DZCR;
        public string DZCR
        {
            get => _DZCR;
            set => SetProperty(ref _DZCR, value);
        }

        private string _EMR;
        public string EMR
        {
            get => _EMR;
            set => SetProperty(ref _EMR, value);
        }

        private string _TSP;
        public string TSP
        {
            get => _TSP;
            set => SetProperty(ref _TSP, value);
        }

        private string _DATE;
        public string DATE
        {
            get => _DATE;
            set => SetProperty(ref _DATE, value);
        }

        private string _ERC_PROD_CURRENT;
        public string ERC_PROD_CURRENT
        {
            get => _ERC_PROD_CURRENT;
            set => SetProperty(ref _ERC_PROD_CURRENT, value);
        }

        private string _AFC;
        public string AFC
        {
            get => _AFC;
            set => SetProperty(ref _AFC, value);
        }

        private string _ORD;
        public string ORD
        {
            get => _ORD;
            set => SetProperty(ref _ORD, value);
        }

        private string _REVISION;
        public string REVISION
        {
            get => _REVISION;
            set => SetProperty(ref _REVISION, value);
        }

        private string _DDSP;
        public string DDSP
        {
            get => _DDSP;
            set => SetProperty(ref _DDSP, value);
        }

        private string _CPF4;
        public string CPF4
        {
            get => _CPF4;
            set => SetProperty(ref _CPF4, value);
        }

        private string _CPF3;
        public string CPF3
        {
            get => _CPF3;
            set => SetProperty(ref _CPF3, value);
        }

        private string _CPF2;
        public string CPF2
        {
            get => _CPF2;
            set => SetProperty(ref _CPF2, value);
        }

        private string _CPF1;
        public string CPF1
        {
            get => _CPF1;
            set => SetProperty(ref _CPF1, value);
        }

        private string _ERC_CURRENT;
        public string ERC_CURRENT
        {
            get => _ERC_CURRENT;
            set => SetProperty(ref _ERC_CURRENT, value);
        }

        private string _NOTIFICATION_STATUS_WORD_2;
        public string NOTIFICATION_STATUS_WORD_2
        {
            get => _NOTIFICATION_STATUS_WORD_2;
            set => SetProperty(ref _NOTIFICATION_STATUS_WORD_2, value);
        }

        private string _CAPE;
        public string CAPE
        {
            get => _CAPE;
            set => SetProperty(ref _CAPE, value);
        }

        private string _ERC5_CURRENT;
        public string ERC5_CURRENT
        {
            get => _ERC5_CURRENT;
            set => SetProperty(ref _ERC5_CURRENT, value);
        }


        private string _TIPO_CE;
        public string TIPO_CE
        {
            get => _TIPO_CE;
            set => SetProperty(ref _TIPO_CE, value);
        }

        private string _ERC6_PROD_CURRENT;
        public string ERC6_PROD_CURRENT
        {
            get => _ERC6_PROD_CURRENT;
            set => SetProperty(ref _ERC6_PROD_CURRENT, value);
        }

        private string _PUP;
        public string PUP
        {
            get => _PUP;
            set => SetProperty(ref _PUP, value);
        }

        private string _TIME;
        public string TIME
        {
            get => _TIME;
            set => SetProperty(ref _TIME, value);
        }

        private string _ERC4_PROD_CURRENT;
        public string ERC4_PROD_CURRENT
        {
            get => _ERC4_PROD_CURRENT;
            set => SetProperty(ref _ERC4_PROD_CURRENT, value);
        }

        //PreviousReadings
        private double? _ET_PREVIOUS;
        public double? ET_PREVIOUS
        {
            get => _ET_PREVIOUS;
            set => SetProperty(ref _ET_PREVIOUS, value);
        }

        private double? _RAT_PREVIOUS;
        public double? RAT_PREVIOUS
        {
            get => _RAT_PREVIOUS;
            set => SetProperty(ref _RAT_PREVIOUS, value);
        }

        private double? _W_PREVIOUS;
        public double? W_PREVIOUS
        {
            get => _W_PREVIOUS;
            set => SetProperty(ref _W_PREVIOUS, value);
        }

        private DateTime? _DT_W_PREVIOUS;
        public DateTime? DT_W_PREVIOUS
        {
            get => _DT_W_PREVIOUS;
            set => SetProperty(ref _DT_W_PREVIOUS, value);
        }

        private double? _ET1_PREVIOUS;
        public double? ET1_PREVIOUS
        {
            get => _ET1_PREVIOUS;
            set => SetProperty(ref _ET1_PREVIOUS, value);
        }

        private double? _RAT1_PREVIOUS;
        public double? RAT1_PREVIOUS
        {
            get => _RAT1_PREVIOUS;
            set => SetProperty(ref _RAT1_PREVIOUS, value);
        }

        private double? _W1_PREVIOUS;
        public double? W1_PREVIOUS
        {
            get => _W1_PREVIOUS;
            set => SetProperty(ref _W1_PREVIOUS, value);
        }
        private DateTime? _DT_W1_PREVIOUS;
        public DateTime? DT_W1_PREVIOUS
        {
            get => _DT_W1_PREVIOUS;
            set => SetProperty(ref _DT_W1_PREVIOUS, value);
        }

        private double? _ET2_PREVIOUS;
        public double? ET2_PREVIOUS
        {
            get => _ET2_PREVIOUS;
            set => SetProperty(ref _ET2_PREVIOUS, value);
        }
        private double? _RAT2_PREVIOUS;
        public double? RAT2_PREVIOUS
        {
            get => _RAT2_PREVIOUS;
            set => SetProperty(ref _RAT2_PREVIOUS, value);
        }

        private double? _W2_PREVIOUS;
        public double? W2_PREVIOUS
        {
            get => _W2_PREVIOUS;
            set => SetProperty(ref _W2_PREVIOUS, value);
        }

        private DateTime? _DT_W2_PREVIOUS;
        public DateTime? DT_W2_PREVIOUS
        {
            get => _DT_W2_PREVIOUS;
            set => SetProperty(ref _DT_W2_PREVIOUS, value);
        }

        private double? _ET3_PREVIOUS;
        public double? ET3_PREVIOUS
        {
            get => _ET3_PREVIOUS;
            set => SetProperty(ref _ET3_PREVIOUS, value);
        }

        private double? _RAT3_PREVIOUS;
        public double? RAT3_PREVIOUS
        {
            get => _RAT3_PREVIOUS;
            set => SetProperty(ref _RAT3_PREVIOUS, value);
        }

        private double? _W3_PREVIOUS;
        public double? W3_PREVIOUS
        {
            get => _W3_PREVIOUS;
            set => SetProperty(ref _W3_PREVIOUS, value);
        }

        private DateTime? _DT_W3_PREVIOUS;
        public DateTime? DT_W3_PREVIOUS
        {
            get => _DT_W3_PREVIOUS;
            set => SetProperty(ref _DT_W3_PREVIOUS, value);
        }

        private double? _ET4_PREVIOUS;
        public double? ET4_PREVIOUS
        {
            get => _ET4_PREVIOUS;
            set => SetProperty(ref _ET4_PREVIOUS, value);
        }

        private double? _RAT4_PREVIOUS;
        public double? RAT4_PREVIOUS
        {
            get => _RAT4_PREVIOUS;
            set => SetProperty(ref _RAT4_PREVIOUS, value);
        }

        private double? _W4_PREVIOUS;
        public double? W4_PREVIOUS
        {
            get => _W4_PREVIOUS;
            set => SetProperty(ref _W4_PREVIOUS, value);
        }

        private DateTime? _DT_W4_PREVIOUS;
        public DateTime? DT_W4_PREVIOUS
        {
            get => _DT_W4_PREVIOUS;
            set => SetProperty(ref _DT_W4_PREVIOUS, value);
        }

        private double? _ET5_PREVIOUS;
        public double? ET5_PREVIOUS
        {
            get => _ET5_PREVIOUS;
            set => SetProperty(ref _ET5_PREVIOUS, value);
        }

        private double? _RAT5_PREVIOUS;
        public double? RAT5_PREVIOUS
        {
            get => _RAT5_PREVIOUS;
            set => SetProperty(ref _RAT5_PREVIOUS, value);
        }

        private double? _W5_PREVIOUS;
        public double? W5_PREVIOUS
        {
            get => _W5_PREVIOUS;
            set => SetProperty(ref _W5_PREVIOUS, value);
        }

        private DateTime? _DT_W5_PREVIOUS;
        public DateTime? DT_W5_PREVIOUS
        {
            get => _DT_W5_PREVIOUS;
            set => SetProperty(ref _DT_W5_PREVIOUS, value);
        }

        private double? _ET6_PREVIOUS;
        public double? ET6_PREVIOUS
        {
            get => _ET6_PREVIOUS;
            set => SetProperty(ref _ET6_PREVIOUS, value);
        }

        private double? _RAT6_PREVIOUS;
        public double? RAT6_PREVIOUS
        {
            get => _RAT6_PREVIOUS;
            set => SetProperty(ref _RAT6_PREVIOUS, value);
        }

        private double? _W6_PREVIOUS;
        public double? W6_PREVIOUS
        {
            get => _W6_PREVIOUS;
            set => SetProperty(ref _W6_PREVIOUS, value);
        }

        private DateTime? _DT_W6_PREVIOUS;
        public DateTime? DT_W6_PREVIOUS
        {
            get => _DT_W6_PREVIOUS;
            set => SetProperty(ref _DT_W6_PREVIOUS, value);
        }

        private string _ERC4_PREVIOUS;
        public string ERC4_PREVIOUS
        {
            get => _ERC4_PREVIOUS;
            set => SetProperty(ref _ERC4_PREVIOUS, value);
        }

        private string _ERC2_PROD_PREVIOUS;
        public string ERC2_PROD_PREVIOUS
        {
            get => _ERC2_PROD_PREVIOUS;
            set => SetProperty(ref _ERC2_PROD_PREVIOUS, value);
        }

        private string _ERC1_PREVIOUS;
        public string ERC1_PREVIOUS
        {
            get => _ERC1_PREVIOUS;
            set => SetProperty(ref _ERC1_PREVIOUS, value);
        }

        private string _BASIC_PREVIOUS;
        public string BASIC_PREVIOUS
        {
            get => _BASIC_PREVIOUS;
            set => SetProperty(ref _BASIC_PREVIOUS, value);
        }

        private string _ERC1_PROD_PREVIOUS;
        public string ERC1_PROD_PREVIOUS
        {
            get => _ERC1_PROD_PREVIOUS;
            set => SetProperty(ref _ERC1_PROD_PREVIOUS, value);
        }

        private string _ERC3_PREVIOUS;
        public string ERC3_PREVIOUS
        {
            get => _ERC3_PREVIOUS;
            set => SetProperty(ref _ERC3_PREVIOUS, value);
        }

        private string _ERC3_PROD_PREVIOUS;
        public string ERC3_PROD_PREVIOUS
        {
            get => _ERC3_PROD_PREVIOUS;
            set => SetProperty(ref _ERC3_PROD_PREVIOUS, value);
        }

        private double? _ET_NEG_PREVIOUS;
        public double? ET_NEG_PREVIOUS
        {
            get => _ET_NEG_PREVIOUS;
            set => SetProperty(ref _ET_NEG_PREVIOUS, value);
        }

        private double? _ERI_PROD_PREVIOUS;
        public double? ERI_PROD_PREVIOUS
        {
            get => _ERI_PROD_PREVIOUS;
            set => SetProperty(ref _ERI_PROD_PREVIOUS, value);
        }

        private double? _W_PRODOTTA_T_PREVIOUS;
        public double? W_PRODOTTA_T_PREVIOUS
        {
            get => _W_PRODOTTA_T_PREVIOUS;
            set => SetProperty(ref _W_PRODOTTA_T_PREVIOUS, value);
        }

        private DateTime? _DT_W_PRODOTTA_T_PREVIOUS;
        public DateTime? DT_W_PRODOTTA_T_PREVIOUS
        {
            get => _DT_W_PRODOTTA_T_PREVIOUS;
            set => SetProperty(ref _DT_W_PRODOTTA_T_PREVIOUS, value);
        }

        private double? _ET1_NEG_PREVIOUS;
        public double? ET1_NEG_PREVIOUS
        {
            get => _ET1_NEG_PREVIOUS;
            set => SetProperty(ref _ET1_NEG_PREVIOUS, value);
        }

        private double? _ERI1_PROD_PREVIOUS;
        public double? ERI1_PROD_PREVIOUS
        {
            get => _ERI1_PROD_PREVIOUS;
            set => SetProperty(ref _ERI1_PROD_PREVIOUS, value);
        }

        private double? _W_PRODOTTA_T1_PREVIOUS;
        public double? W_PRODOTTA_T1_PREVIOUS
        {
            get => _W_PRODOTTA_T1_PREVIOUS;
            set => SetProperty(ref _W_PRODOTTA_T1_PREVIOUS, value);
        }

        private DateTime? _DT_W_PRODOTTA_T1_PREVIOUS;
        public DateTime? DT_W_PRODOTTA_T1_PREVIOUS
        {
            get => _DT_W_PRODOTTA_T1_PREVIOUS;
            set => SetProperty(ref _DT_W_PRODOTTA_T1_PREVIOUS, value);
        }

        private double? _ET2_NEG_PREVIOUS;
        public double? ET2_NEG_PREVIOUS
        {
            get => _ET2_NEG_PREVIOUS;
            set => SetProperty(ref _ET2_NEG_PREVIOUS, value);
        }

        private double? _ERI2_PROD_PREVIOUS;
        public double? ERI2_PROD_PREVIOUS
        {
            get => _ERI2_PROD_PREVIOUS;
            set => SetProperty(ref _ERI2_PROD_PREVIOUS, value);
        }

        private double? _W_PRODOTTA_T2_PREVIOUS;
        public double? W_PRODOTTA_T2_PREVIOUS
        {
            get => _W_PRODOTTA_T2_PREVIOUS;
            set => SetProperty(ref _W_PRODOTTA_T2_PREVIOUS, value);
        }

        private DateTime? _DT_W_PRODOTTA_T2_PREVIOUS;
        public DateTime? DT_W_PRODOTTA_T2_PREVIOUS
        {
            get => _DT_W_PRODOTTA_T2_PREVIOUS;
            set => SetProperty(ref _DT_W_PRODOTTA_T2_PREVIOUS, value);
        }

        private double? _ET3_NEG_PREVIOUS;
        public double? ET3_NEG_PREVIOUS
        {
            get => _ET3_NEG_PREVIOUS;
            set => SetProperty(ref _ET3_NEG_PREVIOUS, value);
        }

        private double? _ERI3_PROD_PREVIOUS;
        public double? ERI3_PROD_PREVIOUS
        {
            get => _ERI3_PROD_PREVIOUS;
            set => SetProperty(ref _ERI3_PROD_PREVIOUS, value);
        }

        private double? _W_PRODOTTA_T3_PREVIOUS;
        public double? W_PRODOTTA_T3_PREVIOUS
        {
            get => _W_PRODOTTA_T3_PREVIOUS;
            set => SetProperty(ref _W_PRODOTTA_T3_PREVIOUS, value);
        }

        private DateTime? _DT_W_PRODOTTA_T3_PREVIOUS;
        public DateTime? DT_W_PRODOTTA_T3_PREVIOUS
        {
            get => _DT_W_PRODOTTA_T3_PREVIOUS;
            set => SetProperty(ref _DT_W_PRODOTTA_T3_PREVIOUS, value);
        }

        private double? _ET4_NEG_PREVIOUS;
        public double? ET4_NEG_PREVIOUS
        {
            get => _ET4_NEG_PREVIOUS;
            set => SetProperty(ref _ET4_NEG_PREVIOUS, value);
        }

        private double? _ERI4_PROD_PREVIOUS;
        public double? ERI4_PROD_PREVIOUS
        {
            get => _ERI4_PROD_PREVIOUS;
            set => SetProperty(ref _ERI4_PROD_PREVIOUS, value);
        }

        private double? _W_PRODOTTA_T4_PREVIOUS;
        public double? W_PRODOTTA_T4_PREVIOUS
        {
            get => _W_PRODOTTA_T4_PREVIOUS;
            set => SetProperty(ref _W_PRODOTTA_T4_PREVIOUS, value);
        }

        private DateTime? _DT_W_PRODOTTA_T4_PREVIOUS;
        public DateTime? DT_W_PRODOTTA_T4_PREVIOUS
        {
            get => _DT_W_PRODOTTA_T4_PREVIOUS;
            set => SetProperty(ref _DT_W_PRODOTTA_T4_PREVIOUS, value);
        }

        private double? _ET5_NEG_PREVIOUS;
        public double? ET5_NEG_PREVIOUS
        {
            get => _ET5_NEG_PREVIOUS;
            set => SetProperty(ref _ET5_NEG_PREVIOUS, value);
        }

        private double? _ERI5_PROD_PREVIOUS;
        public double? ERI5_PROD_PREVIOUS
        {
            get => _ERI5_PROD_PREVIOUS;
            set => SetProperty(ref _ERI5_PROD_PREVIOUS, value);
        }

        private double? _W_PRODOTTA_T5_PREVIOUS;
        public double? W_PRODOTTA_T5_PREVIOUS
        {
            get => _W_PRODOTTA_T5_PREVIOUS;
            set => SetProperty(ref _W_PRODOTTA_T5_PREVIOUS, value);
        }

        private DateTime? _DT_W_PRODOTTA_T5_PREVIOUS;
        public DateTime? DT_W_PRODOTTA_T5_PREVIOUS
        {
            get => _DT_W_PRODOTTA_T5_PREVIOUS;
            set => SetProperty(ref _DT_W_PRODOTTA_T5_PREVIOUS, value);
        }

        private double? _ET6_NEG_PREVIOUS;
        public double? ET6_NEG_PREVIOUS
        {
            get => _ET6_NEG_PREVIOUS;
            set => SetProperty(ref _ET6_NEG_PREVIOUS, value);
        }

        private double? _ERI6_PROD_PREVIOUS;
        public double? ERI6_PROD_PREVIOUS
        {
            get => _ERI6_PROD_PREVIOUS;
            set => SetProperty(ref _ERI6_PROD_PREVIOUS, value);
        }

        private double? _W_PRODOTTA_T6_PREVIOUS;
        public double? W_PRODOTTA_T6_PREVIOUS
        {
            get => _W_PRODOTTA_T6_PREVIOUS;
            set => SetProperty(ref _W_PRODOTTA_T6_PREVIOUS, value);
        }

        private DateTime? _DT_W_PRODOTTA_T6_PREVIOUS;
        public DateTime? DT_W_PRODOTTA_T6_PREVIOUS
        {
            get => _DT_W_PRODOTTA_T6_PREVIOUS;
            set => SetProperty(ref _DT_W_PRODOTTA_T6_PREVIOUS, value);
        }

        private string _ERC5_PROD_PREVIOUS;
        public string ERC5_PROD_PREVIOUS
        {
            get => _ERC5_PROD_PREVIOUS;
            set => SetProperty(ref _ERC5_PROD_PREVIOUS, value);
        }

        private string _ERC6_PREVIOUS;
        public string ERC6_PREVIOUS
        {
            get => _ERC6_PREVIOUS;
            set => SetProperty(ref _ERC6_PREVIOUS, value);
        }

        private string _ERC2_PREVIOUS;
        public string ERC2_PREVIOUS
        {
            get => _ERC2_PREVIOUS;
            set => SetProperty(ref _ERC2_PREVIOUS, value);
        }

        private string _ERC_PROD_PREVIOUS;
        public string ERC_PROD_PREVIOUS
        {
            get => _ERC_PROD_PREVIOUS;
            set => SetProperty(ref _ERC_PROD_PREVIOUS, value);
        }

        private string _ERC_PREVIOUS;
        public string ERC_PREVIOUS
        {
            get => _ERC_PREVIOUS;
            set => SetProperty(ref _ERC_PREVIOUS, value);
        }

        private string _ERC5_PREVIOUS;
        public string ERC5_PREVIOUS
        {
            get => _ERC5_PREVIOUS;
            set => SetProperty(ref _ERC5_PREVIOUS, value);
        }

        private string _ERC6_PROD_PREVIOUS;
        public string ERC6_PROD_PREVIOUS
        {
            get => _ERC6_PROD_PREVIOUS;
            set => SetProperty(ref _ERC6_PROD_PREVIOUS, value);
        }

        private string _ERC4_PROD_PREVIOUS;
        public string ERC4_PROD_PREVIOUS
        {
            get => _ERC4_PROD_PREVIOUS;
            set => SetProperty(ref _ERC4_PROD_PREVIOUS, value);
        }

        private string _DEEP;
        public string DEEP
        {
            get => _DEEP;
            set => SetProperty(ref _DEEP, value);
        }

        private string _SCE1;
        public string SCE1
        {
            get => _SCE1;
            set => SetProperty(ref _SCE1, value);
        }

        private string _SCE2;
        public string SCE2
        {
            get => _SCE2;
            set => SetProperty(ref _SCE2, value);
        }

        private string _NOTIFICATION_STATUS_WORD;
        public string NOTIFICATION_STATUS_WORD
        {
            get => _NOTIFICATION_STATUS_WORD;
            set => SetProperty(ref _NOTIFICATION_STATUS_WORD, value);
        }

        private string _esito;
        public string Esito
        {
            get => _esito;
            set => SetProperty(ref _esito, value);
        }

        private string _MT_BUNDLE_DATA_TYPE;
        public string MT_BUNDLE_DATA_TYPE
        {
            get => _MT_BUNDLE_DATA_TYPE;
            set => SetProperty(ref _MT_BUNDLE_DATA_TYPE, value);
        }

        private string _COMMAND;
        public string COMMAND
        {
            get => _COMMAND;
            set => SetProperty(ref _COMMAND, value);
        }

        public SMPRWeekTariffConfigurationViewModel WeekTariffConfiguration { get; private set; }

        ICommand _proceedCommand;
        public ICommand ProceedCommand { get => _proceedCommand; protected set => SetProperty(ref _proceedCommand, value); }

        ICommand _importLogCommand;
        public ICommand ImportLogCommand { get => _importLogCommand; protected set => SetProperty(ref _importLogCommand, value); }
    }
}
#endif