using System;
using System.Collections.Generic;
using System.Windows.Input;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Services.Devices;
using TammMobile.ViewModels.Devices.Electric.SMPR.Tariff;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public abstract partial class SMPRActivityBaseViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private bool _hasWorkOrder;
        public bool HasWorkOrder
        {
            get => _hasWorkOrder;
            set => SetProperty(ref _hasWorkOrder, value);
        }

        private string _workOrderDescription;
        public string WorkOrderDescription
        {
            get => _workOrderDescription;
            set => SetProperty(ref _workOrderDescription, value);
        }

        private string _workOrderExternalId;
        public string WorkOrderExternalId
        {
            get => _workOrderExternalId;
            set => SetProperty(ref _workOrderExternalId, value);
        }

        private bool _isActivityPerformed;
        public bool IsActivityPerformed
        {
            get => _isActivityPerformed;
            set => SetProperty(ref _isActivityPerformed, value);
        }

        private bool _isActivityPerformSuccessful;
        public bool IsActivityPerformSuccessful
        {
            get => _isActivityPerformSuccessful;
            protected set => SetProperty(ref _isActivityPerformSuccessful, value);
        }

        private List<TrnUIEnumValue<DeviceModelKind>> _models;
        public List<TrnUIEnumValue<DeviceModelKind>> Models
        {
            get => _models;
            private set => SetProperty(ref _models, value);
        }

        private TrnUIEnumValue<DeviceModelKind> _selectedModel;
        public TrnUIEnumValue<DeviceModelKind> SelectedModel
        {
            get => _selectedModel;
            set => SetProperty(ref _selectedModel, value);
        }

        private bool _isSelectedModelEditable;
        public bool IsSelectedModelEditable
        {
            get => _isSelectedModelEditable;
            set => SetProperty(ref _isSelectedModelEditable, value);
        }

        private string _serialNumber;
        public string SerialNumber
        {
            get => _serialNumber;
            set => SetProperty(ref _serialNumber, value);
        }

        private bool _isSerialNumberEditable;
        public bool IsSerialNumberEditable
        {
            get => _isSerialNumberEditable;
            set => SetProperty(ref _isSerialNumberEditable, value);
        }

        private bool _hasDeviceSecurityKeys;
        public bool HasDeviceSecurityKeys
        {
            get => _hasDeviceSecurityKeys;
            set => SetProperty(ref _hasDeviceSecurityKeys, value);
        }

        private bool _isDeviceSecurityKeysEnabled;
        public bool IsDeviceSecurityKeysEnabled
        {
            get => _isDeviceSecurityKeysEnabled;
            set => SetProperty(ref _isDeviceSecurityKeysEnabled, value);
        }

        public TammMobileDeviceSecurityKeysV1 DeviceSecurityKeys { get; private set; }

        private string _pod;
        public string POD
        {
            get => _pod;
            set => SetProperty(ref _pod, value);
        }

        private bool _isPODEditable;
        public bool IsPODEditable
        {
            get => _isPODEditable;
            set => SetProperty(ref _isPODEditable, value);
        }

        private bool _isPODSupported;
        public bool IsPODSupported
        {
            get => _isPODSupported;
            set => SetProperty(ref _isPODSupported, value);
        }

        private string _alternativeSupplyPointCode;
        public string AlternativeSupplyPointCode
        {
            get => _alternativeSupplyPointCode;
            set => SetProperty(ref _alternativeSupplyPointCode, value);
        }

        private bool _isAlternativeSupplyPointCodeEditable;
        public bool IsAlternativeSupplyPointCodeEditable
        {
            get => _isAlternativeSupplyPointCodeEditable;
            set => SetProperty(ref _isAlternativeSupplyPointCodeEditable, value);
        }

        private bool _isAlternativeSupplyPointCodeSupported;
        public bool IsAlternativeSupplyPointCodeSupported
        {
            get => _isAlternativeSupplyPointCodeSupported;
            set => SetProperty(ref _isAlternativeSupplyPointCodeSupported, value);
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

        private bool _isKapiKasiEditable;
        public bool IsKapiKasiEditable
        {
            get => _isKapiKasiEditable;
            set => SetProperty(ref _isKapiKasiEditable, value);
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

        public IEnumerable<uint?> PowerReductionFactors { get; } = new uint?[] { 0, 15, 100 };

        private uint? _powerReductionFactor;
        public uint? PowerReductionFactor
        {
            get => _powerReductionFactor;
            set => SetProperty(ref _powerReductionFactor, value);
        }

        private bool _isPowerReductionFactorEditable;
        public bool IsPowerReductionFactorEditable
        {
            get => _isPowerReductionFactorEditable;
            set => SetProperty(ref _isPowerReductionFactorEditable, value);
        }

        private bool _isPowerReductionFactorSupported;
        public bool IsPowerReductionFactorSupported
        {
            get => _isPowerReductionFactorSupported;
            set => SetProperty(ref _isPowerReductionFactorSupported, value);
        }

        public List<TrnUIEnumValue<TMDisconnectableSupply>> DisconnectableSupplyItems { get; private set; }

        private TrnUIEnumValue<TMDisconnectableSupply> _disconnectableSupply;
        public TrnUIEnumValue<TMDisconnectableSupply> DisconnectableSupply
        {
            get => _disconnectableSupply;
            set => SetProperty(ref _disconnectableSupply, value);
        }

        private bool _isDisconnectableSupplyEditable;
        public bool IsDisconnectableSupplyEditable
        {
            get => _isDisconnectableSupplyEditable;
            set => SetProperty(ref _isDisconnectableSupplyEditable, value);
        }

        private bool _isDisconnectableSupplySupported;
        public bool IsDisconnectableSupplySupported
        {
            get => _isDisconnectableSupplySupported;
            set => SetProperty(ref _isDisconnectableSupplySupported, value);
        }

        private string _tariffCode;
        public string TariffCode
        {
            get => _tariffCode;
            set => SetProperty(ref _tariffCode, value);
        }

        private bool _isTariffCodeEditable;
        public bool IsTariffCodeEditable
        {
            get => _isTariffCodeEditable;
            set => SetProperty(ref _isTariffCodeEditable, value);
        }

        private bool _isTariffCodeSupported;
        public bool IsTariffCodeSupported
        {
            get => _isTariffCodeSupported;
            set => SetProperty(ref _isTariffCodeSupported, value);
        }

        public List<TrnUIEnumValue<DeviceElectricSupplyKind>> SupplyTypes { get; private set; }

        private TrnUIEnumValue<DeviceElectricSupplyKind> _supplyType;
        public TrnUIEnumValue<DeviceElectricSupplyKind> SupplyType
        {
            get => _supplyType;
            set => SetProperty(ref _supplyType, value);
        }

        private bool _isSupplyTypeEditable;
        public bool IsSupplyTypeEditable
        {
            get => _isSupplyTypeEditable;
            set => SetProperty(ref _isSupplyTypeEditable, value);
        }

        private bool _isSupplyTypeSupported;
        public bool IsSupplyTypeSupported
        {
            get => _isSupplyTypeSupported;
            set => SetProperty(ref _isSupplyTypeSupported, value);
        }

        public List<TrnUIEnumValue<MdmDeviceLanguage>> Languages { get; private set; }

        private TrnUIEnumValue<MdmDeviceLanguage> _selectedLanguage;
        public TrnUIEnumValue<MdmDeviceLanguage> SelectedLanguage
        {
            get => _selectedLanguage;
            set => SetProperty(ref _selectedLanguage, value);
        }

        private bool _isSelectedLanguageEditable;
        public bool IsSelectedLanguageEditable
        {
            get => _isSelectedLanguageEditable;
            set => SetProperty(ref _isSelectedLanguageEditable, value);
        }

        private bool _isSelectedLanguageSupported;
        public bool IsSelectedLanguageSupported
        {
            get => _isSelectedLanguageSupported;
            set => SetProperty(ref _isSelectedLanguageSupported, value);
        }

        private double? _availablePowerkWT1;
        public double? AvailablePowerkWT1
        {
            get => _availablePowerkWT1;
            set { SetProperty(ref _availablePowerkWT1, value); OnAvailablePowerChanged(); }
        }

        private bool _isAvailablePowerkWT1Editable;
        public bool IsAvailablePowerkWT1Editable
        {
            get => _isAvailablePowerkWT1Editable;
            set => SetProperty(ref _isAvailablePowerkWT1Editable, value);
        }

        private bool _isAvailablePowerkWT1Supported;
        public bool IsAvailablePowerkWT1Supported
        {
            get => _isAvailablePowerkWT1Supported;
            set => SetProperty(ref _isAvailablePowerkWT1Supported, value);
        }

        private double? _availablePowerkWT2;
        public double? AvailablePowerkWT2
        {
            get => _availablePowerkWT2;
            set { SetProperty(ref _availablePowerkWT2, value); OnAvailablePowerChanged(); }
        }

        private bool _isAvailablePowerkWT2Editable;
        public bool IsAvailablePowerkWT2Editable
        {
            get => _isAvailablePowerkWT2Editable;
            set => SetProperty(ref _isAvailablePowerkWT2Editable, value);
        }

        private bool _isAvailablePowerkWT2Supported;
        public bool IsAvailablePowerkWT2Supported
        {
            get => _isAvailablePowerkWT2Supported;
            set => SetProperty(ref _isAvailablePowerkWT2Supported, value);
        }

        private double? _availablePowerkWT3;
        public double? AvailablePowerkWT3
        {
            get => _availablePowerkWT3;
            set { SetProperty(ref _availablePowerkWT3, value); OnAvailablePowerChanged(); }
        }

        private bool _isAvailablePowerkWT3Editable;
        public bool IsAvailablePowerkWT3Editable
        {
            get => _isAvailablePowerkWT3Editable;
            set => SetProperty(ref _isAvailablePowerkWT3Editable, value);
        }

        private bool _isAvailablePowerkWT3Supported;
        public bool IsAvailablePowerkWT3Supported
        {
            get => _isAvailablePowerkWT3Supported;
            set => SetProperty(ref _isAvailablePowerkWT3Supported, value);
        }

        private double? _availablePowerkWT4;
        public double? AvailablePowerkWT4
        {
            get => _availablePowerkWT4;
            set { SetProperty(ref _availablePowerkWT4, value); OnAvailablePowerChanged(); }
        }

        private bool _isAvailablePowerkWT4Editable;
        public bool IsAvailablePowerkWT4Editable
        {
            get => _isAvailablePowerkWT4Editable;
            set => SetProperty(ref _isAvailablePowerkWT4Editable, value);
        }

        private bool _isAvailablePowerkWT4Supported;
        public bool IsAvailablePowerkWT4Supported
        {
            get => _isAvailablePowerkWT4Supported;
            set => SetProperty(ref _isAvailablePowerkWT4Supported, value);
        }

        private double? _availablePowerkWT5;
        public double? AvailablePowerkWT5
        {
            get => _availablePowerkWT5;
            set { SetProperty(ref _availablePowerkWT5, value); OnAvailablePowerChanged(); }
        }

        private bool _isAvailablePowerkWT5Editable;
        public bool IsAvailablePowerkWT5Editable
        {
            get => _isAvailablePowerkWT5Editable;
            set => SetProperty(ref _isAvailablePowerkWT5Editable, value);
        }

        private bool _isAvailablePowerkWT5Supported;
        public bool IsAvailablePowerkWT5Supported
        {
            get => _isAvailablePowerkWT5Supported;
            set => SetProperty(ref _isAvailablePowerkWT5Supported, value);
        }

        private double? _availablePowerkWT6;
        public double? AvailablePowerkWT6
        {
            get => _availablePowerkWT6;
            set { SetProperty(ref _availablePowerkWT6, value); OnAvailablePowerChanged(); }
        }

        private bool _isAvailablePowerkWT6Editable;
        public bool IsAvailablePowerkWT6Editable
        {
            get => _isAvailablePowerkWT6Editable;
            set => SetProperty(ref _isAvailablePowerkWT6Editable, value);
        }

        private bool _isAvailablePowerkWT6Supported;
        public bool IsAvailablePowerkWT6Supported
        {
            get => _isAvailablePowerkWT6Supported;
            set => SetProperty(ref _isAvailablePowerkWT6Supported, value);
        }

        private double? _contractualPowerkWT1;
        public double? ContractualPowerkWT1
        {
            get => _contractualPowerkWT1;
            set => SetProperty(ref _contractualPowerkWT1, value);
        }

        private bool _isContractualPowerkWT1Editable;
        public bool IsContractualPowerkWT1Editable
        {
            get => _isContractualPowerkWT1Editable;
            set => SetProperty(ref _isContractualPowerkWT1Editable, value);
        }

        private bool _isContractualPowerkWT1Supported;
        public bool IsContractualPowerkWT1Supported
        {
            get => _isContractualPowerkWT1Supported;
            set => SetProperty(ref _isContractualPowerkWT1Supported, value);
        }

        private double? _contractualPowerkWT2;
        public double? ContractualPowerkWT2
        {
            get => _contractualPowerkWT2;
            set => SetProperty(ref _contractualPowerkWT2, value);
        }

        private bool _isContractualPowerkWT2Editable;
        public bool IsContractualPowerkWT2Editable
        {
            get => _isContractualPowerkWT2Editable;
            set => SetProperty(ref _isContractualPowerkWT2Editable, value);
        }

        private bool _isContractualPowerkWT2Supported;
        public bool IsContractualPowerkWT2Supported
        {
            get => _isContractualPowerkWT2Supported;
            set => SetProperty(ref _isContractualPowerkWT2Supported, value);
        }

        private double? _contractualPowerkWT3;
        public double? ContractualPowerkWT3
        {
            get => _contractualPowerkWT3;
            set => SetProperty(ref _contractualPowerkWT3, value);
        }

        private bool _isContractualPowerkWT3Editable;
        public bool IsContractualPowerkWT3Editable
        {
            get => _isContractualPowerkWT3Editable;
            set => SetProperty(ref _isContractualPowerkWT3Editable, value);
        }

        private bool _isContractualPowerkWT3Supported;
        public bool IsContractualPowerkWT3Supported
        {
            get => _isContractualPowerkWT3Supported;
            set => SetProperty(ref _isContractualPowerkWT3Supported, value);
        }

        private double? _contractualPowerkWT4;
        public double? ContractualPowerkWT4
        {
            get => _contractualPowerkWT4;
            set => SetProperty(ref _contractualPowerkWT4, value);
        }

        private bool _isContractualPowerkWT4Editable;
        public bool IsContractualPowerkWT4Editable
        {
            get => _isContractualPowerkWT4Editable;
            set => SetProperty(ref _isContractualPowerkWT4Editable, value);
        }

        private bool _isContractualPowerkWT4Supported;
        public bool IsContractualPowerkWT4Supported
        {
            get => _isContractualPowerkWT4Supported;
            set => SetProperty(ref _isContractualPowerkWT4Supported, value);
        }

        private double? _contractualPowerkWT5;
        public double? ContractualPowerkWT5
        {
            get => _contractualPowerkWT5;
            set => SetProperty(ref _contractualPowerkWT5, value);
        }

        private bool _isContractualPowerkWT5Editable;
        public bool IsContractualPowerkWT5Editable
        {
            get => _isContractualPowerkWT5Editable;
            set => SetProperty(ref _isContractualPowerkWT5Editable, value);
        }

        private bool _isContractualPowerkWT5Supported;
        public bool IsContractualPowerkWT5Supported
        {
            get => _isContractualPowerkWT5Supported;
            set => SetProperty(ref _isContractualPowerkWT5Supported, value);
        }

        private double? _contractualPowerkWT6;
        public double? ContractualPowerkWT6
        {
            get => _contractualPowerkWT6;
            set => SetProperty(ref _contractualPowerkWT6, value);
        }

        private bool _isContractualPowerkWT6Editable;
        public bool IsContractualPowerkWT6Editable
        {
            get => _isContractualPowerkWT6Editable;
            set => SetProperty(ref _isContractualPowerkWT6Editable, value);
        }

        private bool _isContractualPowerkWT6Supported;
        public bool IsContractualPowerkWT6Supported
        {
            get => _isContractualPowerkWT6Supported;
            set => SetProperty(ref _isContractualPowerkWT6Supported, value);
        }

        private string _readingsTimestamp;
        public string ReadingsTimestamp
        {
            get => _readingsTimestamp;
            set => SetProperty(ref _readingsTimestamp, value);
        }

        private string _activeEnergykWhT1;
        public string ActiveEnergykWhT1
        {
            get => _activeEnergykWhT1;
            set => SetProperty(ref _activeEnergykWhT1, value);
        }

        private string _activeEnergykWhT2;
        public string ActiveEnergykWhT2
        {
            get => _activeEnergykWhT2;
            set => SetProperty(ref _activeEnergykWhT2, value);
        }

        private string _activeEnergykWhT3;
        public string ActiveEnergykWhT3
        {
            get => _activeEnergykWhT3;
            set => SetProperty(ref _activeEnergykWhT3, value);
        }

        private string _activeEnergykWhT4;
        public string ActiveEnergykWhT4
        {
            get => _activeEnergykWhT4;
            set => SetProperty(ref _activeEnergykWhT4, value);
        }

        private string _activeEnergykWhT5;
        public string ActiveEnergykWhT5
        {
            get => _activeEnergykWhT5;
            set => SetProperty(ref _activeEnergykWhT5, value);
        }

        private string _activeEnergykWhT6;
        public string ActiveEnergykWhT6
        {
            get => _activeEnergykWhT6;
            set => SetProperty(ref _activeEnergykWhT6, value);
        }

        private string _reactiveEnergykvarhT1;
        public string ReactiveEnergykvarhT1
        {
            get => _reactiveEnergykvarhT1;
            set => SetProperty(ref _reactiveEnergykvarhT1, value);
        }

        private string _reactiveEnergykvarhT2;
        public string ReactiveEnergykvarhT2
        {
            get => _reactiveEnergykvarhT2;
            set => SetProperty(ref _reactiveEnergykvarhT2, value);
        }

        private string _reactiveEnergykvarhT3;
        public string ReactiveEnergykvarhT3
        {
            get => _reactiveEnergykvarhT3;
            set => SetProperty(ref _reactiveEnergykvarhT3, value);
        }

        private string _reactiveEnergykvarhT4;
        public string ReactiveEnergykvarhT4
        {
            get => _reactiveEnergykvarhT4;
            set => SetProperty(ref _reactiveEnergykvarhT4, value);
        }

        private string _reactiveEnergykvarhT5;
        public string ReactiveEnergykvarhT5
        {
            get => _reactiveEnergykvarhT5;
            set => SetProperty(ref _reactiveEnergykvarhT5, value);
        }

        private string _reactiveEnergykvarhT6;
        public string ReactiveEnergykvarhT6
        {
            get => _reactiveEnergykvarhT6;
            set => SetProperty(ref _reactiveEnergykvarhT6, value);
        }

        private string _peakPowerkWT1;
        public string PeakPowerkWT1
        {
            get => _peakPowerkWT1;
            set => SetProperty(ref _peakPowerkWT1, value);
        }

        private string _activePeakPowerT1Timestamp;
        public string ActivePeakPowerT1Timestamp
        {
            get => _activePeakPowerT1Timestamp;
            set => SetProperty(ref _activePeakPowerT1Timestamp, value);
        }

        private string _peakPowerkWT2;
        public string PeakPowerkWT2
        {
            get => _peakPowerkWT2;
            set => SetProperty(ref _peakPowerkWT2, value);
        }

        private string _activePeakPowerT2Timestamp;
        public string ActivePeakPowerT2Timestamp
        {
            get => _activePeakPowerT2Timestamp;
            set => SetProperty(ref _activePeakPowerT2Timestamp, value);
        }

        private string _peakPowerkWT3;
        public string PeakPowerkWT3
        {
            get => _peakPowerkWT3;
            set => SetProperty(ref _peakPowerkWT3, value);
        }

        private string _activePeakPowerT3Timestamp;
        public string ActivePeakPowerT3Timestamp
        {
            get => _activePeakPowerT3Timestamp;
            set => SetProperty(ref _activePeakPowerT3Timestamp, value);
        }

        private string _peakPowerkWT4;
        public string PeakPowerkWT4
        {
            get => _peakPowerkWT4;
            set => SetProperty(ref _peakPowerkWT4, value);
        }

        private string _activePeakPowerT4Timestamp;
        public string ActivePeakPowerT4Timestamp
        {
            get => _activePeakPowerT4Timestamp;
            set => SetProperty(ref _activePeakPowerT4Timestamp, value);
        }

        private string _peakPowerkWT5;
        public string PeakPowerkWT5
        {
            get => _peakPowerkWT5;
            set => SetProperty(ref _peakPowerkWT5, value);
        }

        private string _activePeakPowerT5Timestamp;
        public string ActivePeakPowerT5Timestamp
        {
            get => _activePeakPowerT5Timestamp;
            set => SetProperty(ref _activePeakPowerT5Timestamp, value);
        }

        private string _peakPowerkWT6;
        public string PeakPowerkWT6
        {
            get => _peakPowerkWT6;
            set => SetProperty(ref _peakPowerkWT6, value);
        }

        private string _activePeakPowerT6Timestamp;
        public string ActivePeakPowerT6Timestamp
        {
            get => _activePeakPowerT6Timestamp;
            set => SetProperty(ref _activePeakPowerT6Timestamp, value);
        }

        private string _activeEnergyInOutputT1;
        public string ActiveEnergyInOutputT1
        {
            get => _activeEnergyInOutputT1;
            set => SetProperty(ref _activeEnergyInOutputT1, value);
        }

        private string _reactiveEnergyInOutputT1;
        public string ReactiveEnergyInOutputT1
        {
            get => _reactiveEnergyInOutputT1;
            set => SetProperty(ref _reactiveEnergyInOutputT1, value);
        }

        private string _peakPowerInOutputT1;
        public string PeakPowerInOutputT1
        {
            get => _peakPowerInOutputT1;
            set => SetProperty(ref _peakPowerInOutputT1, value);
        }

        private string _activePeakPowerInOutputT1Timestamp;
        public string ActivePeakPowerInOutputT1Timestamp
        {
            get => _activePeakPowerInOutputT1Timestamp;
            set => SetProperty(ref _activePeakPowerInOutputT1Timestamp, value);
        }

        private string _activeEnergyInOutputT2;
        public string ActiveEnergyInOutputT2
        {
            get => _activeEnergyInOutputT2;
            set => SetProperty(ref _activeEnergyInOutputT2, value);
        }

        private string _reactiveEnergyInOutputT2;
        public string ReactiveEnergyInOutputT2
        {
            get => _reactiveEnergyInOutputT2;
            set => SetProperty(ref _reactiveEnergyInOutputT2, value);
        }

        private string _peakPowerInOutputT2;
        public string PeakPowerInOutputT2
        {
            get => _peakPowerInOutputT2;
            set => SetProperty(ref _peakPowerInOutputT2, value);
        }

        private string _activePeakPowerInOutputT2Timestamp;
        public string ActivePeakPowerInOutputT2Timestamp
        {
            get => _activePeakPowerInOutputT2Timestamp;
            set => SetProperty(ref _activePeakPowerInOutputT2Timestamp, value);
        }

        private string _activeEnergyInOutputT3;
        public string ActiveEnergyInOutputT3
        {
            get => _activeEnergyInOutputT3;
            set => SetProperty(ref _activeEnergyInOutputT3, value);
        }

        private string _reactiveEnergyInOutputT3;
        public string ReactiveEnergyInOutputT3
        {
            get => _reactiveEnergyInOutputT3;
            set => SetProperty(ref _reactiveEnergyInOutputT3, value);
        }

        private string _peakPowerInOutputT3;
        public string PeakPowerInOutputT3
        {
            get => _peakPowerInOutputT3;
            set => SetProperty(ref _peakPowerInOutputT3, value);
        }

        private string _activePeakPowerInOutputT3Timestamp;
        public string ActivePeakPowerInOutputT3Timestamp
        {
            get => _activePeakPowerInOutputT3Timestamp;
            set => SetProperty(ref _activePeakPowerInOutputT3Timestamp, value);
        }

        private string _activeEnergyInOutputT4;
        public string ActiveEnergyInOutputT4
        {
            get => _activeEnergyInOutputT4;
            set => SetProperty(ref _activeEnergyInOutputT4, value);
        }

        private string _reactiveEnergyInOutputT4;
        public string ReactiveEnergyInOutputT4
        {
            get => _reactiveEnergyInOutputT4;
            set => SetProperty(ref _reactiveEnergyInOutputT4, value);
        }

        private string _peakPowerInOutputT4;
        public string PeakPowerInOutputT4
        {
            get => _peakPowerInOutputT4;
            set => SetProperty(ref _peakPowerInOutputT4, value);
        }

        private string _activePeakPowerInOutputT4Timestamp;
        public string ActivePeakPowerInOutputT4Timestamp
        {
            get => _activePeakPowerInOutputT4Timestamp;
            set => SetProperty(ref _activePeakPowerInOutputT4Timestamp, value);
        }

        private string _activeEnergyInOutputT5;
        public string ActiveEnergyInOutputT5
        {
            get => _activeEnergyInOutputT5;
            set => SetProperty(ref _activeEnergyInOutputT5, value);
        }

        private string _reactiveEnergyInOutputT5;
        public string ReactiveEnergyInOutputT5
        {
            get => _reactiveEnergyInOutputT5;
            set => SetProperty(ref _reactiveEnergyInOutputT5, value);
        }

        private string _peakPowerInOutputT5;
        public string PeakPowerInOutputT5
        {
            get => _peakPowerInOutputT5;
            set => SetProperty(ref _peakPowerInOutputT5, value);
        }

        private string _activePeakPowerInOutputT5Timestamp;
        public string ActivePeakPowerInOutputT5Timestamp
        {
            get => _activePeakPowerInOutputT5Timestamp;
            set => SetProperty(ref _activePeakPowerInOutputT5Timestamp, value);
        }

        private string _activeEnergyInOutputT6;
        public string ActiveEnergyInOutputT6
        {
            get => _activeEnergyInOutputT6;
            set => SetProperty(ref _activeEnergyInOutputT6, value);
        }

        private string _reactiveEnergyInOutputT6;
        public string ReactiveEnergyInOutputT6
        {
            get => _reactiveEnergyInOutputT6;
            set => SetProperty(ref _reactiveEnergyInOutputT6, value);
        }

        private string _peakPowerInOutputT6;
        public string PeakPowerInOutputT6
        {
            get => _peakPowerInOutputT6;
            set => SetProperty(ref _peakPowerInOutputT6, value);
        }

        private string _activePeakPowerInOutputT6Timestamp;
        public string ActivePeakPowerInOutputT6Timestamp
        {
            get => _activePeakPowerInOutputT6Timestamp;
            set => SetProperty(ref _activePeakPowerInOutputT6Timestamp, value);
        }

        public List<uint?> SampleFrequencies { get; private set; }
        private uint? _sampleFrequency;
        public uint? SampleFrequency
        {
            get => _sampleFrequency;
            set => SetProperty(ref _sampleFrequency, value);
        }

        private bool _isSampleFrequencyEditable;
        public bool IsSampleFrequencyEditable
        {
            get => _isSampleFrequencyEditable;
            set => SetProperty(ref _isSampleFrequencyEditable, value);
        }

        private bool _isSampleFrequencySupported;
        public bool IsSampleFrequencySupported
        {
            get => _isSampleFrequencySupported;
            set => SetProperty(ref _isSampleFrequencySupported, value);
        }

        private DateTime? _supplyStartDate;
        public DateTime? SupplyStartDate
        {
            get => _supplyStartDate;
            set => SetProperty(ref _supplyStartDate, value);
        }

        private bool _isSupplyStartDateEditable;
        public bool IsSupplyStartDateEditable
        {
            get => _isSupplyStartDateEditable;
            set => SetProperty(ref _isSupplyStartDateEditable, value);
        }

        private bool _isSupplyStartDateSupported;
        public bool IsSupplyStartDateSupported
        {
            get => _isSupplyStartDateSupported;
            set => SetProperty(ref _isSupplyStartDateSupported, value);
        }

        private DateTime? _supplyEndDate;
        public DateTime? SupplyEndDate
        {
            get => _supplyEndDate;
            set => SetProperty(ref _supplyEndDate, value);
        }

        private bool _isSupplyEndDateEditable;
        public bool IsSupplyEndDateEditable
        {
            get => _isSupplyEndDateEditable;
            set => SetProperty(ref _isSupplyEndDateEditable, value);
        }

        private bool _isSupplyEndDateSupported;
        public bool IsSupplyEndDateSupported
        {
            get => _isSupplyEndDateSupported;
            set => SetProperty(ref _isSupplyEndDateSupported, value);
        }

        public List<TrnUIEnumValue<MdmSupplyStatus>> SupplyStatuses { get; private set; }
        private TrnUIEnumValue<MdmSupplyStatus> _supplyStatus;
        public TrnUIEnumValue<MdmSupplyStatus> SupplyStatus
        {
            get => _supplyStatus;
            set => SetProperty(ref _supplyStatus, value);
        }

        public List<TrnUIEnumValue<MdmNetworkConnectionKind>> NetworkConnectionKinds { get; private set; }
        private TrnUIEnumValue<MdmNetworkConnectionKind> _networkConnectionKind;
        public TrnUIEnumValue<MdmNetworkConnectionKind> NetworkConnectionKind
        {
            get => _networkConnectionKind;
            set => SetProperty(ref _networkConnectionKind, value);
        }

        private bool _isSupplyStatusEditable;
        public bool IsSupplyStatusEditable
        {
            get => _isSupplyStatusEditable;
            set => SetProperty(ref _isSupplyStatusEditable, value);
        }

        private bool _isSupplyStatusSupported;
        public bool IsSupplyStatusSupported
        {
            get => _isSupplyStatusSupported;
            set => SetProperty(ref _isSupplyStatusSupported, value);
        }

        private DateTime? _billingStartDate;
        public DateTime? BillingStartDate
        {
            get => _billingStartDate;
            set => SetProperty(ref _billingStartDate, value);
        }

        private bool _isBillingStartDateEditable;
        public bool IsBillingStartDateEditable
        {
            get => _isBillingStartDateEditable;
            set => SetProperty(ref _isBillingStartDateEditable, value);
        }

        private bool _isBillingStartDateSupported;
        public bool IsBillingStartDateSupported
        {
            get => _isBillingStartDateSupported;
            set => SetProperty(ref _isBillingStartDateSupported, value);
        }

        public List<uint?> BillingPeriodicities { get; private set; }
        private uint? _billingPeriodicity;
        public uint? BillingPeriodicity
        {
            get => _billingPeriodicity;
            set => SetProperty(ref _billingPeriodicity, value);
        }

        private bool _isBillingPeriodicityEditable;
        public bool IsBillingPeriodicityEditable
        {
            get => _isBillingPeriodicityEditable;
            set => SetProperty(ref _isBillingPeriodicityEditable, value);
        }

        private bool _isBillingPeriodicitySupported;
        public bool IsBillingPeriodicitySupported
        {
            get => _isBillingPeriodicitySupported;
            set => SetProperty(ref _isBillingPeriodicitySupported, value);
        }

        private bool _isNetworkConnectionKindEditable;
        public bool IsNetworkConnectionKindEditable
        {
            get => _isNetworkConnectionKindEditable;
            set => SetProperty(ref _isNetworkConnectionKindEditable, value);
        }

        private bool _isNetworkConnectionKindSupported;
        public bool IsNetworkConnectionKindSupported
        {
            get => _isNetworkConnectionKindSupported;
            set => SetProperty(ref _isNetworkConnectionKindSupported, value);
        }

        public List<uint?> Tsens { get; private set; }
        private uint? _tsen;
        public uint? Tsen
        {
            get => _tsen;
            set => SetProperty(ref _tsen, value);
        }

        private bool _isTsenEditable;
        public bool IsTsenEditable
        {
            get => _isTsenEditable;
            set => SetProperty(ref _isTsenEditable, value);
        }

        private bool _isTsenSupported;
        public bool IsTsenSupported
        {
            get => _isTsenSupported;
            set => SetProperty(ref _isTsenSupported, value);
        }

        private string _calendarCode;
        public string CalendarCode
        {
            get => _calendarCode;
            set => SetProperty(ref _calendarCode, value);
        }

        private bool _isCalendarCodeEditable;
        public bool IsCalendarCodeEditable
        {
            get => _isCalendarCodeEditable;
            set => SetProperty(ref _isCalendarCodeEditable, value);
        }

        private bool _isCalendarCodeSupported;
        public bool IsCalendarCodeSupported
        {
            get => _isCalendarCodeSupported;
            set => SetProperty(ref _isCalendarCodeSupported, value);
        }

        private string _pegiCode;
        public string PegiCode
        {
            get => _pegiCode;
            set => SetProperty(ref _pegiCode, value);
        }

        private bool _isPegiCodeEditable;
        public bool IsPegiCodeEditable
        {
            get => _isPegiCodeEditable;
            set => SetProperty(ref _isPegiCodeEditable, value);
        }

        private bool _isPegiCodeSupported;
        public bool IsPegiCodeSupported
        {
            get => _isPegiCodeSupported;
            set => SetProperty(ref _isPegiCodeSupported, value);
        }

        private string _displayCode;
        public string DisplayCode
        {
            get => _displayCode;
            set => SetProperty(ref _displayCode, value);
        }

        private bool _isDisplayCodeEditable;
        public bool IsDisplayCodeEditable
        {
            get => _isDisplayCodeEditable;
            set => SetProperty(ref _isDisplayCodeEditable, value);
        }

        private bool _isDisplayCodeSupported;
        public bool IsDisplayCodeSupported
        {
            get => _isDisplayCodeSupported;
            set => SetProperty(ref _isDisplayCodeSupported, value);
        }

        private DateTime? _currentReadingTimestamp;
        public DateTime? CurrentReadingTimestamp
        {
            get => _currentReadingTimestamp;
            set => SetProperty(ref _currentReadingTimestamp, value);
        }

        private bool _isCurrentReadingTimestampEditable;
        public bool IsCurrentReadingTimestampEditable
        {
            get => _isCurrentReadingTimestampEditable;
            set => SetProperty(ref _isCurrentReadingTimestampEditable, value);
        }

        private bool _isCurrentReadingTimestampSupported;
        public bool IsCurrentReadingTimestampSupported
        {
            get => _isCurrentReadingTimestampSupported;
            set => SetProperty(ref _isCurrentReadingTimestampSupported, value);
        }

        private uint? _currentActiveEnergyInputT1;
        public uint? CurrentActiveEnergyInputT1
        {
            get => _currentActiveEnergyInputT1;
            set => SetProperty(ref _currentActiveEnergyInputT1, value);
        }

        private bool _isCurrentActiveEnergyInputT1Editable;
        public bool IsCurrentActiveEnergyInputT1Editable
        {
            get => _isCurrentActiveEnergyInputT1Editable;
            set => SetProperty(ref _isCurrentActiveEnergyInputT1Editable, value);
        }

        private bool _isCurrentActiveEnergyInputT1Supported;
        public bool IsCurrentActiveEnergyInputT1Supported
        {
            get => _isCurrentActiveEnergyInputT1Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT1Supported, value);
        }

        private uint? _currentActiveEnergyInputT2;
        public uint? CurrentActiveEnergyInputT2
        {
            get => _currentActiveEnergyInputT2;
            set => SetProperty(ref _currentActiveEnergyInputT2, value);
        }

        private bool _isCurrentActiveEnergyInputT2Editable;
        public bool IsCurrentActiveEnergyInputT2Editable
        {
            get => _isCurrentActiveEnergyInputT2Editable;
            set => SetProperty(ref _isCurrentActiveEnergyInputT2Editable, value);
        }

        private bool _isCurrentActiveEnergyInputT2Supported;
        public bool IsCurrentActiveEnergyInputT2Supported
        {
            get => _isCurrentActiveEnergyInputT2Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT2Supported, value);
        }

        private uint? _currentActiveEnergyInputT3;
        public uint? CurrentActiveEnergyInputT3
        {
            get => _currentActiveEnergyInputT3;
            set => SetProperty(ref _currentActiveEnergyInputT3, value);
        }

        private bool _isCurrentActiveEnergyInputT3Editable;
        public bool IsCurrentActiveEnergyInputT3Editable
        {
            get => _isCurrentActiveEnergyInputT3Editable;
            set => SetProperty(ref _isCurrentActiveEnergyInputT3Editable, value);
        }

        private bool _isCurrentActiveEnergyInputT3Supported;
        public bool IsCurrentActiveEnergyInputT3Supported
        {
            get => _isCurrentActiveEnergyInputT3Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT3Supported, value);
        }

        private uint? _currentActiveEnergyInputT4;
        public uint? CurrentActiveEnergyInputT4
        {
            get => _currentActiveEnergyInputT4;
            set => SetProperty(ref _currentActiveEnergyInputT4, value);
        }

        private bool _isCurrentActiveEnergyInputT4Editable;
        public bool IsCurrentActiveEnergyInputT4Editable
        {
            get => _isCurrentActiveEnergyInputT4Editable;
            set => SetProperty(ref _isCurrentActiveEnergyInputT4Editable, value);
        }

        private bool _isCurrentActiveEnergyInputT4Supported;
        public bool IsCurrentActiveEnergyInputT4Supported
        {
            get => _isCurrentActiveEnergyInputT4Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT4Supported, value);
        }

        private uint? _currentActiveEnergyInputT5;
        public uint? CurrentActiveEnergyInputT5
        {
            get => _currentActiveEnergyInputT5;
            set => SetProperty(ref _currentActiveEnergyInputT5, value);
        }

        private bool _isCurrentActiveEnergyInputT5Editable;
        public bool IsCurrentActiveEnergyInputT5Editable
        {
            get => _isCurrentActiveEnergyInputT5Editable;
            set => SetProperty(ref _isCurrentActiveEnergyInputT5Editable, value);
        }

        private bool _isCurrentActiveEnergyInputT5Supported;
        public bool IsCurrentActiveEnergyInputT5Supported
        {
            get => _isCurrentActiveEnergyInputT5Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT5Supported, value);
        }

        private uint? _currentActiveEnergyInputT6;
        public uint? CurrentActiveEnergyInputT6
        {
            get => _currentActiveEnergyInputT6;
            set => SetProperty(ref _currentActiveEnergyInputT6, value);
        }

        private bool _isCurrentActiveEnergyInputT6Editable;
        public bool IsCurrentActiveEnergyInputT6Editable
        {
            get => _isCurrentActiveEnergyInputT6Editable;
            set => SetProperty(ref _isCurrentActiveEnergyInputT6Editable, value);
        }

        private bool _isCurrentActiveEnergyInputT6Supported;
        public bool IsCurrentActiveEnergyInputT6Supported
        {
            get => _isCurrentActiveEnergyInputT6Supported;
            set => SetProperty(ref _isCurrentActiveEnergyInputT6Supported, value);
        }

        private DateTime? _previousReadingTimestamp;
        public DateTime? PreviousReadingTimestamp
        {
            get => _previousReadingTimestamp;
            set => SetProperty(ref _previousReadingTimestamp, value);
        }

        private bool _isPreviousReadingTimestampEditable;
        public bool IsPreviousReadingTimestampEditable
        {
            get => _isPreviousReadingTimestampEditable;
            set => SetProperty(ref _isPreviousReadingTimestampEditable, value);
        }

        private bool _isPreviousReadingTimestampSupported;
        public bool IsPreviousReadingTimestampSupported
        {
            get => _isPreviousReadingTimestampSupported;
            set => SetProperty(ref _isPreviousReadingTimestampSupported, value);
        }

        private uint? _previousActiveEnergyInputT1;
        public uint? PreviousActiveEnergyInputT1
        {
            get => _previousActiveEnergyInputT1;
            set => SetProperty(ref _previousActiveEnergyInputT1, value);
        }

        private bool _isPreviousActiveEnergyInputT1Editable;
        public bool IsPreviousActiveEnergyInputT1Editable
        {
            get => _isPreviousActiveEnergyInputT1Editable;
            set => SetProperty(ref _isPreviousActiveEnergyInputT1Editable, value);
        }
        private bool _isPreviousActiveEnergyInputT1Supported;
        public bool IsPreviousActiveEnergyInputT1Supported
        {
            get => _isPreviousActiveEnergyInputT1Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT1Supported, value);
        }

        private uint? _previousActiveEnergyInputT2;
        public uint? PreviousActiveEnergyInputT2
        {
            get => _previousActiveEnergyInputT2;
            set => SetProperty(ref _previousActiveEnergyInputT2, value);
        }

        private bool _isPreviousActiveEnergyInputT2Editable;
        public bool IsPreviousActiveEnergyInputT2Editable
        {
            get => _isPreviousActiveEnergyInputT2Editable;
            set => SetProperty(ref _isPreviousActiveEnergyInputT2Editable, value);
        }
        private bool _isPreviousActiveEnergyInputT2Supported;
        public bool IsPreviousActiveEnergyInputT2Supported
        {
            get => _isPreviousActiveEnergyInputT2Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT2Supported, value);
        }

        private uint? _previousActiveEnergyInputT3;
        public uint? PreviousActiveEnergyInputT3
        {
            get => _previousActiveEnergyInputT3;
            set => SetProperty(ref _previousActiveEnergyInputT3, value);
        }

        private bool _isPreviousActiveEnergyInputT3Editable;
        public bool IsPreviousActiveEnergyInputT3Editable
        {
            get => _isPreviousActiveEnergyInputT3Editable;
            set => SetProperty(ref _isPreviousActiveEnergyInputT3Editable, value);
        }

        private bool _isPreviousActiveEnergyInputT3Supported;
        public bool IsPreviousActiveEnergyInputT3Supported
        {
            get => _isPreviousActiveEnergyInputT3Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT3Supported, value);
        }

        private uint? _previousActiveEnergyInputT4;
        public uint? PreviousActiveEnergyInputT4
        {
            get => _previousActiveEnergyInputT4;
            set => SetProperty(ref _previousActiveEnergyInputT4, value);
        }

        private bool _isPreviousActiveEnergyInputT4Editable;
        public bool IsPreviousActiveEnergyInputT4Editable
        {
            get => _isPreviousActiveEnergyInputT4Editable;
            set => SetProperty(ref _isPreviousActiveEnergyInputT4Editable, value);
        }

        private bool _isPreviousActiveEnergyInputT4Supported;
        public bool IsPreviousActiveEnergyInputT4Supported
        {
            get => _isPreviousActiveEnergyInputT4Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT4Supported, value);
        }

        private uint? _previousActiveEnergyInputT5;
        public uint? PreviousActiveEnergyInputT5
        {
            get => _previousActiveEnergyInputT5;
            set => SetProperty(ref _previousActiveEnergyInputT5, value);
        }

        private bool _isPreviousActiveEnergyInputT5Editable;
        public bool IsPreviousActiveEnergyInputT5Editable
        {
            get => _isPreviousActiveEnergyInputT5Editable;
            set => SetProperty(ref _isPreviousActiveEnergyInputT5Editable, value);
        }

        private bool _isPreviousActiveEnergyInputT5Supported;
        public bool IsPreviousActiveEnergyInputT5Supported
        {
            get => _isPreviousActiveEnergyInputT5Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT5Supported, value);
        }

        private uint? _previousActiveEnergyInputT6;
        public uint? PreviousActiveEnergyInputT6
        {
            get => _previousActiveEnergyInputT6;
            set => SetProperty(ref _previousActiveEnergyInputT6, value);
        }

        private bool _isPreviousActiveEnergyInputT6Editable;
        public bool IsPreviousActiveEnergyInputT6Editable
        {
            get => _isPreviousActiveEnergyInputT6Editable;
            set => SetProperty(ref _isPreviousActiveEnergyInputT6Editable, value);
        }

        private bool _isPreviousActiveEnergyInputT6Supported;
        public bool IsPreviousActiveEnergyInputT6Supported
        {
            get => _isPreviousActiveEnergyInputT6Supported;
            set => SetProperty(ref _isPreviousActiveEnergyInputT6Supported, value);
        }

        private string _traderDescription;
        public string TraderDescription
        {
            get => _traderDescription;
            set => SetProperty(ref _traderDescription, value);
        }

        private bool _isTraderDescriptionEditable;
        public bool IsTraderDescriptionEditable
        {
            get => _isTraderDescriptionEditable;
            set => SetProperty(ref _isTraderDescriptionEditable, value);
        }

        private bool _isTraderDescriptionSupported;
        public bool IsTraderDescriptionSupported
        {
            get => _isTraderDescriptionSupported;
            set => SetProperty(ref _isTraderDescriptionSupported, value);
        }

        private string _traderPhone;
        public string TraderPhone
        {
            get => _traderPhone;
            set => SetProperty(ref _traderPhone, value);
        }

        private bool _isTraderPhoneEditable;
        public bool IsTraderPhoneEditable
        {
            get => _isTraderPhoneEditable;
            set => SetProperty(ref _isTraderPhoneEditable, value);
        }

        private bool _isTraderPhoneSupported;
        public bool IsTraderPhoneSupported
        {
            get => _isTraderPhoneSupported;
            set => SetProperty(ref _isTraderPhoneSupported, value);
        }

        private string _customerCode;
        public string CustomerCode
        {
            get => _customerCode;
            set => SetProperty(ref _customerCode, value);
        }

        private bool _isCustomerCodeEditable;
        public bool IsCustomerCodeEditable
        {
            get => _isCustomerCodeEditable;
            set => SetProperty(ref _isCustomerCodeEditable, value);
        }

        private bool _isCustomerCodeSupported;
        public bool IsCustomerCodeSupported
        {
            get => _isCustomerCodeSupported;
            set => SetProperty(ref _isCustomerCodeSupported, value);
        }

        private DateTime? _supplyContractStartDatep;
        public DateTime? SupplyContractStartDate
        {
            get => _supplyContractStartDatep;
            set => SetProperty(ref _supplyContractStartDatep, value, () => RaisePropertyChanged(nameof(SupplyContractStartDateAsText)));
        }

        public string SupplyContractStartDateAsText { get => SupplyContractStartDate?.AsFormattedDateTimeString("d"); }

        private bool _isSupplyContractStartDateEditable;
        public bool IsSupplyContractStartDateEditable
        {
            get => _isSupplyContractStartDateEditable;
            set => SetProperty(ref _isSupplyContractStartDateEditable, value);
        }

        private bool _isSupplyContractStartDateSupported;
        public bool IsSupplyContractStartDateSupported
        {
            get => _isSupplyContractStartDateSupported;
            set => SetProperty(ref _isSupplyContractStartDateSupported, value);
        }

        private string _message1;
        public string Message1
        {
            get => _message1;
            set => SetProperty(ref _message1, value);
        }

        private bool _isMessage1Editable;
        public bool IsMessage1Editable
        {
            get => _isMessage1Editable;
            set => SetProperty(ref _isMessage1Editable, value);
        }

        private bool _isMessage1Supported;
        public bool IsMessage1Supported
        {
            get => _isMessage1Supported;
            set => SetProperty(ref _isMessage1Supported, value);
        }

        private string _message2;
        public string Message2
        {
            get => _message2;
            set => SetProperty(ref _message2, value);
        }

        private bool _isMessage2Editable;
        public bool IsMessage2Editable
        {
            get => _isMessage2Editable;
            set => SetProperty(ref _isMessage2Editable, value);
        }
        private bool _isMessage2Supported;
        public bool IsMessage2Supported
        {
            get => _isMessage2Supported;
            set => SetProperty(ref _isMessage2Supported, value);
        }

        private string _message3;
        public string Message3
        {
            get => _message3;
            set => SetProperty(ref _message3, value);
        }

        private bool _isMessage3Editable;
        public bool IsMessage3Editable
        {
            get => _isMessage3Editable;
            set => SetProperty(ref _isMessage3Editable, value);
        }
        private bool _isMessage3Supported;
        public bool IsMessage3Supported
        {
            get => _isMessage3Supported;
            set => SetProperty(ref _isMessage3Supported, value);
        }

        private string _message4;
        public string Message4
        {
            get => _message4;
            set => SetProperty(ref _message4, value);
        }

        private bool _isMessage4Editable;
        public bool IsMessage4Editable
        {
            get => _isMessage4Editable;
            set => SetProperty(ref _isMessage4Editable, value);
        }

        private bool _isMessage4Supported;
        public bool IsMessage4Supported
        {
            get => _isMessage4Supported;
            set => SetProperty(ref _isMessage4Supported, value);
        }

        private string _message5;
        public string Message5
        {
            get => _message5;
            set => SetProperty(ref _message5, value);
        }

        private bool _isMessage5Editable;
        public bool IsMessage5Editable
        {
            get => _isMessage5Editable;
            set => SetProperty(ref _isMessage5Editable, value);
        }

        private bool _isMessage5Supported;
        public bool IsMessage5Supported
        {
            get => _isMessage5Supported;
            set => SetProperty(ref _isMessage5Supported, value);
        }

        private string _statusWord;
        public string StatusWord
        {
            get => _statusWord;
            set => SetProperty(ref _statusWord, value);
        }

        private string _extendedStatusWord;
        public string ExtendedStatusWord
        {
            get => _extendedStatusWord;
            set => SetProperty(ref _extendedStatusWord, value);
        }

        private string _extendedStatusWord2;
        public string ExtendedStatusWord2
        {
            get => _extendedStatusWord2;
            set => SetProperty(ref _extendedStatusWord2, value);
        }

        private string _extendedStatusWord3;
        public string ExtendedStatusWord3
        {
            get => _extendedStatusWord3;
            set => SetProperty(ref _extendedStatusWord3, value);
        }

        public int RemovedReadingsMaxLength { get; } = 6;

        public SMPRWeekTariffConfigurationViewModel WeekTariffConfiguration { get; private set; }

        private bool _isTariffConfigurationEditable;
        public bool IsTariffConfigurationEditable
        {
            get => _isTariffConfigurationEditable;
            set => SetProperty(ref _isTariffConfigurationEditable, value);
        }

        ICommand _completeWorkOrderCommand;
        public ICommand CompleteWorkOrderCommand { get => _completeWorkOrderCommand; protected set => SetProperty(ref _completeWorkOrderCommand, value); }

        ICommand _importDeviceSecurityKeysCommandFromFile;
        public ICommand ImportDeviceSecurityKeysCommandFromFile { get => _importDeviceSecurityKeysCommandFromFile; protected set => SetProperty(ref _importDeviceSecurityKeysCommandFromFile, value); }

        ICommand _downloadDeviceSecurityKeysCommand;
        public ICommand DownloadDeviceSecurityKeysCommand { get => _downloadDeviceSecurityKeysCommand; protected set => SetProperty(ref _downloadDeviceSecurityKeysCommand, value); }

        ICommand _proceedCommand;
        public ICommand ProceedCommand { get => _proceedCommand; protected set => SetProperty(ref _proceedCommand, value); }
    }
}