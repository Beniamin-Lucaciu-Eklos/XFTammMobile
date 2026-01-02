using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmProperty : TammSharedProperty
    {
        //Ids
        public const string CompanyId = "CompanyId";
        public const string ProfileId = "ProfileId";
        public const string AccountId = "AccountId";
        public const string CompanyProfileId = "CompanyProfileId";
        public const string MenuId = "MenuId";
        public const string SwModuleId = "SwModuleId";
        public const string SwProfileId = "SwProfileId";
        public const string SupplyPointId = "SupplyPointId";
        public const string WarehouseMeterId = "WarehouseMeterId";
        public const string PlantId = "PlantId";
        public const string PluginId = "PluginId";
        public const string ConnectedEquipmentId = "ConnectedEquipmentId";
        public const string ServedMunicipalityId = "ServedMunicipalityId";
        public const string ServedMunicipalityStreetId = "ServedMunicipalityStreetId";
        public const string DeviceFirmwareId = "DeviceFirmwareId";
        public const string WfmId = "WfmId";
        public const string RequestOperatorId = "RequestOperatorId";
        public const string CompanyInternalId = "CompanyInternalId";
        public const string StandAloneCommandId = "StandAloneCommandId";
        public const string HesPluginId = "HesPluginId";
        public const string CommandExternalId = "CommandExternalId";
        public const string ErpMode = "ErpMode";

        //Generic
        public const string Services = "Services";
        public const string ParentKey = "ParentKey";
        public const string ParentKind = "ParentKind";
        public const string DaylightSavingTime = "DaylightSavingTime";
        public const string TimeZone = "TimeZone";
        public const string EndOfGasDay = "EndOfGasDay";
        public const string EndOfElectricDay = "EndOfElectricDay";
        public const string EndOfWaterDay = "EndOfWaterDay";
        public const string EnabledEnvironments = "EnabledEnvironments";
        public const string NotificationType = "NotificationType";
        public const string SerialNumber = "SerialNumber";
        public const string ProfileName = "ProfileName";
        public const string ServiceKind = "ServiceKind";
        public const string ServiceKindList = "ServiceKindList";
        public const string CompanyProfileDescription = "CompanyProfileDescription";
        public const string GPSCoordinates = "GPSCoordinates";
        public const string Manufacturer = "Manufacturer";
        public const string Gauge = "Gauge";
        public const string Target = "Target";
        public const string TargetExternalId = "TargetExternalId";
        public const string PhoneNumber = "PhoneNumber";
        public const string Fax = "Fax";
        public const string Address = "Address";
        public const string ZipCode = "ZipCode";
        public const string City = "City";
        public const string Province = "Province";
        public const string Nationality = "Nationality";
        public const string Password = "Password";
        public const string ActivationStatus = "ActivationStatus";
        public const string Note = "Note";
        public const string Read = "Read";
        public const string Reachability = "Reachability";
        public const string Service = "Service";
        public const string ConnectionDate = "ConnectionDate";
        public const string RemovalDate = "RemovalDate";
        public const string From = "From";
        public const string To = "To";
        public const string Closure = "Closure";
        public const string ActivationDate = "ActivationDate";
        public const string ClosureDate = "ClosureDate";
        public const string Condition = "Condition";
        public const string FullAddress = "FullAddress";
        public const string State = "State";
        public const string PostalCode = "PostalCode";
        public const string Street = "Street";
        public const string Block = "Block";
        public const string StreetNumber = "StreetNumber";
        public const string Suite = "Suite";
        public const string Room = "Room";
        public const string XCoordinate = "XCoordinate";
        public const string YCoordinate = "YCoordinate";
        public const string ZCoordinate = "ZCoordinate";
        public const string Brand = "Brand";
        public const string Model = "Model";
        public const string Digits = "Digits";
        public const string MinimumSize = "MinimumSize";
        public const string MaximumSize = "MaximumSize";
        public const string Location = "Location";
        public const string EnrollmentDate = "EnrollmentDate";
        public const string VoiceNumber = "VoiceNumber";
        public const string DataNumber = "DataNumber";
        public const string File = "File";
        public const string Attachments = "Attachments";
        public const string IsActive = "IsActive";
        public const string Plugin = "Plugin";
        public const string EditInfo = "EditInfo";
        public const string Path = "Path";
        public const string ClassType = "ClassType";
        public const string SupportedFilters = "SupportedFilters";
        public const string Detail1 = "Detail1";
        public const string Detail2 = "Detail2";
        public const string Detail3 = "Detail3";
        public const string ExternalCode = "ExternalCode";
        public const string DueDate = "DueDate";
        public const string NotificationDueDate = "NotificationDueDate";
        public const string CompanyExternalCode = "CompanyExternalCode";
        public const string CreationDate = "CreationDate";
        public const string ExecutionDate = "ExecutionDate";
        public const string RequestDate = "RequestDate";
        public const string FailureCode = "FailureCode";
        public const string FailureMessage = "FailureMessage";
        public const string Request = "Request";
        public const string NotificationDate = "NotificationDate";
        public const string DeviceService = "DeviceService";
        public const string Action = "Action";
        public const string Source = "Source";
        public const string PhysicalQuantity = "PhysicalQuantity";
        public const string PhysicalQuantityCode = "PhysicalQuantityCode";
        public const string PhysicalQuantityDescription = "PhysicalQuantityDescription";
        public const string UnitOfMeasurement = "UnitOfMeasurement";
        public const string Outcome = "Outcome";
        public const string Execution = "Execution";
        public const string Category = "Category";
        public const string Validity = "Validity";
        public const string NewValidity = "NewValidity";
        public const string Rate = "Rate";
        public const string Year = "Year";
        public const string YearFrom = "YearFrom";
        public const string YearTo = "YearTo";
        public const string Month = "Month";
        public const string MonthFrom = "MonthFrom";
        public const string MonthTo = "MonthTo";
        public const string DayFrom = "DayFrom";
        public const string DayTo = "DayTo";
        public const string DateFrom = "DateFrom";
        public const string DateTo = "DateTo";
        public const string Interval = "Interval";
        public const string FileName = "FileName";
        public const string ContentId = "ContentId";
        public const string UpdateDate = "UpdateDate";
        public const string HesAlignmentDate = "HesAlignmentDate";
        public const string AdditionalInfo = "AdditionalInfo";
        public const string Dat = "Dat";
        public const string UploadedFileId = "UploadedFileId";
        public const string Param = "Param";
        public const string SendDate = "SendDate";
        public const string ReceivingDate = "ReceivingDate";
        public const string PeriodFrom = "PeriodFrom";
        public const string PeriodTo = "PeriodTo";
        public const string ValueDescription = "ValueDescription";
        public const string FileSize = "FileSize";
        public const string DeviceFirmwareFileName = "DeviceFirmwareFileName";
        public const string LastReceivingDate = "LastReceivingDate";
        public const string RequestRawContent = "RequestRawContent";
        public const string ResponseRawContent = "ResponseRawContent";
        public const string OutcomeRawContent = "OutcomeRawContent";
        public const string CabinCode = "CabinCode";
        public const string ReadingInterval = "ReadingInterval";
        public const string PhysicalDeliveryPointsCategory = "PhysicalDeliveryPointsCategory";
        public const string IsSupplyActive = "IsSupplyActive";
        public const string Duration = "Duration";
        public const string VersionedLoadProfileInfo = "VersionedLoadProfileInfo";
        public const string VersionedLoadProfileChart = "VersionedLoadProfileChart";
        public const string Origin = "Origin";
        public const string OutcomeDate = "OutcomeDate";
        public const string Index = "Index";
        public const string PrimaryAddress = "PrimaryAddress";
        public const string PrimaryAddressFeatures = "PrimaryAddressFeatures";
        public const string SecondaryAddress = "SecondaryAddress";
        public const string SecondaryAddressFeatures = "SecondaryAddressFeatures";
        public const string SecurityImplementationKind = "SecurityImplementationKind";
        public const string AccessTokenUrl = "AccessTokenUrl";
        public const string AccessTokenUserId = "AccessTokenUserId";
        public const string ConnectionFactory = "ConnectionFactory";
        public const string QueueSystemVirtualHost = "QueueSystemVirtualHost";
        public const string QueueSystemUsername = "QueueSystemUsername";
        public const string QueueSystemPassword = "QueueSystemPassword";
        public const string DeviceSecurityKeysAddress = "DeviceSecurityKeysAddress";
        public const string ClientCertificateRawContent = "ClientCertificateRawContent";
        public const string ClientCertificatePassword = "ClientCertificatePassword";
        public const string ServiceCertificateRawContent = "ServiceCertificateRawContent";
        public const string ServiceCertificatePassword = "ServiceCertificatePassword";
        public const string ClientCertificateDnsIdentity = "ClientCertificateDnsIdentity";
        public const string ServiceCertificateDnsIdentity = "ServiceCertificateDnsIdentity";
        public const string QueueServiceUserName = "QueueServiceUserName";
        public const string QueueServicePassword = "QueueServicePassword";
        public const string PrimaryHesPlugin = "PrimaryHesPlugin";
        public const string SecondaryHesPlugin = "SecondaryHesPlugin";
        public const string IsPrimaryHesPluginEnabled = "IsPrimaryHesPluginEnabled";
        public const string IsSecondaryHesPluginEnabled = "IsSecondaryHesPluginEnabled";
        public const string DefaultCommandSettings = "DefaultCommandSettings";
        public const string OperationalUnitMasterfilesManagementSettings = "OperationalUnitMasterfilesManagementSettings";
        public const string OperatorMasterfilesManagementSettings = "OperatorMasterfilesManagementSettings";
        public const string DeviceMasterfilesManagementSettings = "DeviceMasterfilesManagementSettings";
        public const string SupplyPointMasterfilesManagementSettings = "SupplyPointMasterfilesManagementSettings";
        public const string TriggerManagementSettings = "TriggerManagementSettings";
        public const string Marker = "Marker";
        public const string IsAdmin = "IsAdmin";
        public const string NewUsername = "NewUsername";
        public const string NewPassword = "NewPassword";
        public const string CurrentPassword = "CurrentPassword";
        public const string AllowedAuthenticationKinds = "AllowedAuthenticationKinds";
        public const string Total = "Total";
        public const string ElectricInterrruption = "ElectricInterrruption";
        public const string HesPlugin = "HesPlugin";
        public const string CommunicationMode = "CommunicationMode";
        public const string HesProtocolCodesEnabled = "HesProtocolCodesEnabled";
        public const string MasterfilesTriggerAlignmentMode = "MasterfilesTriggerAlignmentMode";        
        public const string DisableClockSynchronization = "DisableClockSynchronization";
        public const string ApplyDeviceClockSynchronizationStrategy = "ApplyDeviceClockSynchronizationStrategy";      
        public const string Categories = "Categories";
        public const string ShowNotification = "ShowNotification";
        public const string PluginCode = "PluginCode";
        public const string Details = "Details";
        public const string Sec = "Sec";
        public const string Count = "Count";
        public const string Hours = "Hours";
        public const string Days = "Days";
        public const string MaximumFlow = "MaximumFlow";
        public const string RecordedFlow = "RecordedFlow";
        public const string StatusChanges = "StatusChanges";
        public const string Occurrences = "Occurrences";
        public const string Triggers = "Triggers";
        public const string Type = "Type";
        public const string TargetId = "TargetId";
        public const string ProcessingDate = "ProcessingDate";
        public const string CreationStartTime = "CreationStartTime";
        public const string CreationEndTime = "CreationEndTime";
        public const string CreationStrategy = "CreationStrategy";
        public const string ExecutionStartDay = "ExecutionStartDay";
        public const string ExecutionStartTime = "ExecutionStartTime";
        public const string ExecutionEndDay = "ExecutionEndDay";
        public const string ExecutionEndTime = "ExecutionEndTime";
        public const string ExecutionSign = "ExecutionSign";
        public const string WSUrl = "WSUrl";
        public const string ProfileCode = "ProfileCode";
        public const string WSServerFeatures = "WSServerFeatures";
        public const string OperationSign = "OperationSign";
        public const string NumberOfProcesses = "NumberOfProcesses";
        public const string NumberOfCampaigns = "NumberOfCampaigns";
        public const string NumberOfProcessInWorking = "NumberOfProcessInWorking";
        public const string NumberOfProcessFailed = "NumberOfProcessFailed";
        public const string NumberOfProcessCompleted = "NumberOfProcessCompleted";

        //Export
        public const string AffectedItems = "AffectedItems";
        public const string DataType = "DataType";
        public const string MeasureType = "MeasureType";
        public const string Period = "Period";

        //Company
        public const string LinkedCompanies = "LinkedCompanies";

        //CompanyProfile
        public const string LinkedCompaniesSize = "LinkedCompaniesSize";

        //Entity
        public const string CompanyProfile = "CompanyProfile";
        public const string Company = "Company";
        public const string Consumer = "Consumer";
        public const string SwProfile = "SwProfile";
        public const string Notification = "Notification";
        public const string Operator = "Operator";
        public const string User = "User";
        public const string LoginInfo = "LoginInfo";
        public const string SwPreference = "SwPreference";
        public const string SwMenuItem = "SwMenuItem";
        public const string SwModuleActivationInfo = "SwModuleActivationInfo";
        public const string SwNotification = "SwNotification";
        public const string SwControlSetting = "SwControlSetting";
        public const string SwCompanySetting = "SwCompanySetting";
        public const string PrepaidMeter = "PrepaidMeter";
        public const string SupplyPoint = "SupplyPoint";
        public const string SupplyContract = "SupplyContract";
        public const string Device = "Device";
        public const string Contract = "Contract";
        public const string Customer = "Customer";
        public const string Plant = "Plant";
        public const string Position = "Position";
        public const string Meter = "Meter";
        public const string GPSPoint = "GPSPoint";
        public const string Sim = "Sim";
        public const string Command = "Command";
        public const string SecurityKeys = "SecurityKeys";
        public const string RegisteredMeter = "RegisteredMeter";
        public const string ConnectedEquipment = "ConnectedEquipment";
        public const string WorkOrder = "WorkOrder";
        public const string MassiveWorkOrderRequest = "MassiveWorkOrderRequest";
        public const string Reading = "Reading";
        public const string HourlyLoadProfile = "HourlyLoadProfile";
        public const string QuarterHourLoadProfile = "QuarterHourLoadProfile";
        public const string InstalledMeter = "InstalledMeter";
        public const string WarehouseMeter = "WarehouseMeter";
        public const string WarehouseDevice = "WarehouseDevice";
        public const string WarehouseConnectedEquipment = "WarehouseConnectedEquipment";
        public const string InstalledConnectedEquipment = "InstalledConnectedEquipment";
        public const string ServedMunicipality = "ServedMunicipality";
        public const string ServedMunicipalityStreet = "ServedMunicipalityStreet";
        public const string CurrentSupplyPoint = "CurrentSupplyPoint";
        public const string CurrentCustomer = "CurrentCustomer";
        public const string TammMobileSettingsEdit = "TammMobileSettingsEdit";
        public const string DeviceFirmware = "DeviceFirmware";
        public const string DeviceFirmwareEdit = "DeviceFirmwareEdit";
        public const string OperatorEdit = "OperatorEdit";
        public const string HesPluginCompanySettings = "HesPluginCompanySettings";
        public const string ErpCommunicationInfo = "ErpCommunicationInfo";
        public const string AuthInfo = "AuthInfo";
        public const string ErpNotificationRequest = "ErpNotificationRequest";
        public const string SupplyPointData = "SupplyPointData";
        public const string Log = "Log";
        public const string MetricsSettings = nameof(MetricsSettings);
        public const string TracesSettings = nameof(TracesSettings);

        //Enums
        public const string MapDatum = "MapDatum";
        public const string SizeClass = "SizeClass";
        public const string MeasurementConversion = "MeasurementConversion";
        public const string CommunicationParameters = "CommunicationParameters";
        public const string Accessibility = "Accessibility";
        public const string ConnectedEquipmentKind = "ConnectedEquipmentKind";

        //SwModule
        public const string Application = "Application";
        public const string SwModule = "SwModule";

        //Device        
        public const string HesProtocol = "HesProtocol";
        public const string FirmwareVersion = "FirmwareVersion";
        public const string HesTkt = "HesTkt";

        //User
        public const string Operators = "Operators";

        //Operator
        public const string SmartMeteringEnabledServices = "SmartMeteringEnabledServices";
        public const string SmartGridEnabledServices = "SmartGridEnabledServices";
        public const string SmartThingsEnabledServices = "SmartThingsEnabledServices";
        public const string SmartLightingEnabledServices = "SmartLightingEnabledServices";
        public const string SmartNetworkEnabledServices = "SmartNetworkEnabledServices";

        //Auth
        public const string Mode = "Mode";

        //AccessLog
        public const string IpAddress = "IpAddress";
        public const string IpPort = "IpPort";
        public const string LoginDate = "LoginDate";

        //SwMenuItems
        public const string ParentId = "ParentId";
        public const string Url = "Url";
        public const string SmartMeteringApplicableServices = "SmartMeteringApplicableServices";
        public const string SmartGridApplicableServices = "SmartGridApplicableServices";
        public const string SmartThingsApplicableServices = "SmartThingsApplicableServices";
        public const string SmartLightingApplicableServices = "SmartLightingApplicableServices";
        public const string SmartNetworkApplicableServices = "SmartNetworkApplicableServices";

        //SwProfile
        public const string SwMenuItems = "SwMenuItems";
        public const string SwFeatures = "SwFeatures";
        public const string SwModules = "SwModules";
        public const string EncodingInfo = "EncodingInfo";
        public const string SortValue = "SortValue";

        //ChangeLog
        public const string Version = "Version";
        public const string DeploymentDate = "DeploymentDate";
        public const string RequiredSwModule = "RequiredSwModule";

        //SWNotification
        public const string LinkedFile = "LinkedFile";

        //SwControlSetting
        public const string ControlId = "ControlId";
        public const string ElementId = "ElementId";

        //SwMassiveOperation
        public const string RequestTimestamp = "RequestTimestamp";
        public const string DataCode = "DataCode";
        public const string Elapsed = "Elapsed";
        public const string ErrorCode = "ErrorCode";
        public const string ErrorMessage = "ErrorMessage";

        //Prepayment
        public const string PrepaymentThreshold = "PrepaymentThreshold";
        public const string PrepaymentThresholdExpirationDate = "PrepaymentThresholdExpirationDate";
        public const string PrepaymentAlarmThreshold = "PrepaymentAlarmThreshold";
        public const string PrepaymentAlarmThresholdExpirationDate = "PrepaymentAlarmThresholdExpirationDate";
        public const string TariffKind = "TariffKind";

        //SupplyPoint
        public const string MasterCode = "MasterCode";
        public const string IsMaster = "IsMaster";
        public const string BillingSystem = "BillingSystem";
        public const string PhysicalQuantityRange = "PhysicalQuantityRange";
        public const string SupplyPointCode = "SupplyPointCode";
        public const string SupplyPointConnectedEquipment = "SupplyPointConnectedEquipment";
        public const string SupplyPointMeter = "SupplyPointMeter";
        public const string SupplyPointStatus = "SupplyPointStatus";
        public const string SupplyPointCustomer = "SupplyPointCustomer";
        public const string SupplyPointContract = "SupplyPointContract";
        public const string SupplyPointBillingSystem = "SupplyPointBillingSystem";
        public const string SupplyPointCondition = "SupplyPointCondition";
        public const string SupplyPointPlant = "SupplyPointPlant";

        //Hes
        public const string SentToHes = "SentToHes";
        public const string HesCode = "HesCode";
        public const string HesClassType = "HesClassType";

        //Customer
        public const string CustomerId = "CustomerId";
        public const string BusinessName = "BusinessName";
        public const string TaxOrVatCode = "TaxOrVatCode";
        public const string RegisterDate = "RegisterDate";

        //AttachmentInfo
        public const string UploadTimestamp = "UploadTimestamp";
        public const string UserId = "UserId";

        //AttachmentInfoExtended
        public const string UniqueName = "UniqueName";
        public const string Content = "Content";

        //Meter
        public const string MeterId = "MeterId";

        //Device
        public const string DeviceId = "DeviceId";
        public const string HandHeldId = "HandHeldId";
        public const string HandHeldInfo = "HandHeldInfo";
        public const string HandHeldDescription = "HandHeldDescription";
        public const string HandheldDownloadDate = "HandheldDownloadDate";
        public const string InstallationDate = "InstallationDate";
        public const string MeterSerialNumber = "MeterSerialNumber";
        public const string DeviceSecurityKey = "DeviceSecurityKey";
        public const string DeviceNetworkAddress = "DeviceNetworkAddress";
        public const string DevicePhoneNumber = "DevicePhoneNumber";
        public const string PhysicalAddress = "PhysicalAddress";
        public const string PositionAddress = "PositionAddress";
        public const string PositionMunicipality = "PositionMunicipality";

        //DeviceFirmwareAdditionalInfo
        public const string Cia = "Cia";
        public const string Kdl = "Kdl";
        public const string HashTag = "HashTag";

        //EnelTwoBeat
        public const string QueueName = "QueueName";
        public const string XmlMessage = "XmlMessage";

        //Command
        public const string Deadline = "Deadline";
        public const string FailureDetails = "FailureDetails";
        public const string DeviceStatus = "DeviceStatus";
        public const string SupplyPointRole = "SupplyPointRole";
        public const string SupplyPointGroup = "SupplyPointGroup";
        public const string AdditionalDeviceSerialNumber = "AdditionalDeviceSerialNumber";
        public const string AdditionalDeviceId = "AdditionalDeviceId";
        public const string DeviceStatusKind = "DeviceStatusKind";
        public const string LineExternalId = "LineExternalId";
        public const string TransformerExternalId = "TransformerExternalId";

        //DeviceSecurityKey

        //SecurityKey
        public const string SecurityProfileId = "SecurityProfileId";

        //Tamm Mobile License
        public const string TammMobileLicense = "TammMobileLicense";
        public const string License = "License";
        public const string DeviceInfo = "DeviceInfo";
        public const string LogKind = "LogKind";
        public const string ActivityKind = "ActivityKind";
        public const string ActivationKey = "ActivationKey";
        public const string ActivationId = "ActivationId";
        public const string ExpirationDate = "ExpirationDate";
        public const string Platform = "Platform";
        public const string LicenseStatus = "LicenseStatus";
        public const string LicenseAssignmentMode = "LicenseAssignmentMode";
        public const string AssignedLicensesTotalNumber = "AssignedLicensesTotalNumber";
        public const string AvailableLicensesCount = "AvailableLicensesCount";
        public const string ActivatedLicensesCount = "ActivatedLicensesCount";
        public const string NumberOfTokenLicenseValidityDays = "NumberOfTokenLicenseValidityDays";        
        public const string WebServerUrl = "WebServerUrl";
        public const string MeterProgrammerId = "MeterProgrammerId"; 
        public const string AppId = "AppId";
        public const string UniversalWindowsPlatformEnabled = "UniversalWindowsPlatformEnabled";
        public const string WindowsPlatformEnabled = "WindowsPlatformEnabled";
        public const string AndroidPlatformEnabled = "AndroidPlatformEnabled";
        public const string LicenseId = "LicenseId";
        public const string NumberOfExpiredLicenseTolleranceDays = "NumberOfExpiredLicenseTolleranceDays";

        //Tamm Mobile Logs
        public const string SourceCodeDescription = "SourceCodeDescription";
        public const string SourceActivityCode = "SourceActivityCode";
        public const string SourceActivityCodeDescription = "SourceActivityCodeDescription";
        public const string LogRolloverDays = "LogRolloverDays";

        //Tamm Mobile
        public const string ThresholdMassiveWorkForceDataReading = "ThresholdMassiveWorkForceDataReading";

        //WorkOrder
        public const string ExecutionMode = "ExecutionMode";
        public const string MacroPhases = "MacroPhases";
        public const string MacroPhasesDescription = "MacroPhasesDescription";
        public const string MacroPhase = "MacroPhase";
        public const string RequestedStartDate = "RequestedStartDate";
        public const string EndDate = "EndDate";
        public const string FailureInfo = "FailureInfo";
        public const string WorkForceData = "WorkForceData";
        public const string WorkForceDataHasKeys = "WorkForceDataHasKeys";
        public const string MassiveWorkOrderId = "MassiveWorkOrderId";
        public const string MassiveWorkOrderLinkedId = "MassiveWorkOrderLinkedId";
        public const string LinkedId = "LinkedId";
        public const string ExternalActivityCode = "ExternalActivityCode";
        public const string StartDate = "StartDate";
        public const string ExternalCompanyCode = "ExternalCompanyCode";
        public const string CompanyKey = "CompanyKey";
        public const string ErpCode = "ErpCode";
        public const string ErpDescription = "ErpDescription";
        public const string CurrentPhase = "CurrentPhase";
        public const string Difference = "Difference";
        public const string WorkOrderId = "WorkOrderId";
        public const string Phase = "Phase";
        public const string SourceCode = "SourceCode";
        public const string TargetCode = "TargetCode";
        public const string SourceDescription = "SourceDescription";
        public const string TargetDescription = "TargetDescription";
        public const string WorkForceValue = "WorkForceValue";
        public const string RemovedDeviceSerialNumber = "RemovedDeviceSerialNumber";
        public const string InstalledDeviceSerialNumber = "InstalledDeviceSerialNumber";
        public const string WorkForceResult = "WorkForceResult";
        public const string TariffCode = "TariffCode";
        public const string StatusWord = "StatusWord";
        public const string ExtendedStatusWord = "ExtendedStatusWord";
        public const string HwVersion = "HwVersion";
        public const string SwVersion = "SwVersion";
        public const string FixedSwVersion = "FixedSwVersion";
        public const string LoadProfileSamplingFrequency = "LoadProfileSamplingFrequency";
        public const string CalendarCode = "CalendarCode";
        public const string ReadingDay = "ReadingDay";
        public const string ReadingMonth = "ReadingMonth";
        public const string ReadingRecurrence = "ReadingRecurrence";
        public const string BillingPeriod = "BillingPeriod";
        public const string WorkForceOrderContent = "WorkForceOrderContent";
        public const string BidirectionalSupplyTariffCode = "BidirectionalSupplyTariffCode";
        public const string UnidirectionalSupplyTariffCode = "UnidirectionalSupplyTariffCode";
        public const string SupplyStartDate = "SupplyStartDate";
        public const string SupplyEndDate = "SupplyEndDate";
        public const string Tsen = "Tsen";
        public const string PegiCode = "PegiCode";
        public const string DeviceDisplayCustomMessage1 = "DeviceDisplayCustomMessage1";
        public const string DeviceDisplayCustomMessage2 = "DeviceDisplayCustomMessage2";
        public const string DeviceDisplayCustomMessage3 = "DeviceDisplayCustomMessage3";
        public const string DeviceDisplayCustomMessage4 = "DeviceDisplayCustomMessage4";
        public const string DeviceDisplayCustomMessage5 = "DeviceDisplayCustomMessage5";
        public const string DeviceDisplayTraderDescription = "DeviceDisplayTraderDescription";
        public const string DeviceDisplayTraderPhoneNumber = "DeviceDisplayTraderPhoneNumber";
        public const string DeviceDisplayCustomerCode = "DeviceDisplayCustomerCode";
        public const string DeviceDisplaySupplyContractStartDate = "DeviceDisplaySupplyContractStartDate";
        public const string DeviceDisplayMessageMode = "DeviceDisplayMessageMode";
        public const string CompanyCode = "CompanyCode";
        public const string MonoPhaseDeviceEngagedPower = "MonoPhaseDeviceEngagedPower";
        public const string MonoPhaseDeviceAvailablePower = "MonoPhaseDeviceAvailablePower";
        public const string ThreePhaseDeviceEngagedPower = "ThreePhaseDeviceEngagedPower";
        public const string ThreePhaseDeviceAvailablePower = "ThreePhaseDeviceAvailablePower";
        public const string SemiDirectDeviceEngagedPower = "SemiDirectDeviceEngagedPower";
        public const string SemiDirectDeviceAvailablePower = "SemiDirectDeviceAvailablePower";
        public const string CustomTariff1 = "CustomTariff1";
        public const string CustomTariff2 = "CustomTariff2";
        public const string CustomTariff3 = "CustomTariff3";
        public const string CustomTariff4 = "CustomTariff4";
        public const string DeviceDisplayCustomCode1 = "DeviceDisplayCustomCode1";
        public const string DeviceDisplayCustomCode2 = "DeviceDisplayCustomCode2";
        public const string DeviceDisplayCustomCode3 = "DeviceDisplayCustomCode3";
        public const string DeviceDisplayCustomCode4 = "DeviceDisplayCustomCode4";
        public const string CustomNumberOfTokenValidityDays1 = "CustomNumberOfTokenValidityDays1";
        public const string CustomNumberOfTokenValidityDays2 = "CustomNumberOfTokenValidityDays2";
        public const string EnabledCategoriesForCompanyCode = "EnabledCategoriesForCompanyCode";
        public const string ExpectedMeterCode = "ExpectedMeterCode";
        public const string TotalizersKind = "TotalizersKind";
        public const string TotalizerPhysicalQuantities = "TotalizerPhysicalQuantities";
        public const string LoadProfilePhysicalQuantities = "LoadProfilePhysicalQuantities";

        public const string LinkedExternalId = "LinkedExternalId";
        public const string RequestOperator = "RequestOperator";
        public const string HesCommunicationResult = "HesCommunicationResult";
        public const string OperatorAssignmentDate = "OperatorAssignmentDate";
        public const string WorkForceExecutionDate = "WorkForceExecutionDate";
        public const string HesCommunicationRequestDate = "HesCommunicationRequestDate";
        public const string WorkForceCommandInfo = "WorkForceCommandInfo";
        public const string HesCommandInfo = "HesCommandInfo";
        public const string Logs = "Logs";
        public const string WorkForceOperator = "WorkForceOperator";
        public const string PhaseKind = "PhaseKind";
        public const string WorkForceRequest = "WorkForceRequest";
        public const string WorkForceOperatorId = "WorkForceOperatorId";
        public const string Readings = "Readings";
        public const string RequestOperatorNote = "RequestOperatorNote";
        public const string WorkForceOperatorNote = "WorkForceOperatorNote";
        public const string RawTokenRequest = "RawTokenRequest";
        public const string RawTokenResponse = "RawTokenResponse";
        public const string RawRequest = "RawRequest";
        public const string RawResponse = "RawResponse";
        public const string ResponseBody = "ResponseBody";
        public const string SecurityToken = "SecurityToken";
        public const string TariffConfigurations = "TariffConfigurations";
        public const string CommandId = "CommandId";
        public const string RawData = "RawData";
        public const string NetworkConnectionKind = "NetworkConnectionKind";
        public const string AlternativeSupplyPointCode = "AlternativeSupplyPointCode";
        public const string WorkForceInfo = "WorkForceInfo";
        public const string TechnologyCode = "TechnologyCode";
        public const string RetryIntervalMinutes = "RetryIntervalMinutes";
        public const string LoadProfilesDepthDays = "LoadProfilesDepthDays";

        //Massive WorkOrder
        public const string MassiveRequestId = "MassiveRequestId";
        public const string WorkOrderRequests = "WorkOrderRequests";
        public const string StatusList = "StatusList";
        public const string SupplyPointsInvolvedCounter = "SupplyPointsInvolvedCounter";
        public const string EndedWorkOrdersCounter = "EndedWorkOrdersCounter";
        public const string CompletedWorkOrdersCounter = "CompletedWorkOrdersCounter";
        public const string FailedWorkOrdersCounter = "FailedWorkOrdersCounter";
        public const string EndedWorkOrdersPercentage = "EndedWorkOrdersPercentage";
        public const string CompletedWorkOrdersPercentage = "CompletedWorkOrdersPercentage";
        public const string FailedWorkOrdersPercentage = "FailedWorkOrdersPercentage";
        public const string SupplyPointsInvolvedPercentage = "SupplyPointsInvolvedPercentage";
        public const string AutomaticMassiveWorkOrderElectricSettings = "AutomaticMassiveWorkOrderElectricSettings";

        //WorkOrderLog
        public const string LastWorkOrderLog = "LastWorkOrderLog";

        //Readings
        public const string ValidationStatus = "ValidationStatus";
        public const string ValidationDetail = "ValidationDetail";
        public const string ReadingType = "ReadingType";
        public const string ValueRate1 = "ValueRate1";
        public const string ValueRate2 = "ValueRate2";
        public const string ValueRate3 = "ValueRate3";
        public const string ValueRate4 = "ValueRate4";
        public const string ValueRate5 = "ValueRate5";
        public const string ValueRate6 = "ValueRate6";
        public const string ImportMarkTimestamp = "ImportMarkTimestamp";

        //Wfm
        public const string PackageInfo = "PackageInfo";
        public const string Package = "Package";
        public const string Size = "Size";

        //LoadProfiles
        public const string Checks = "Checks";
        public const string Values = "Values";
        public const string Granularity = "Granularity";
        public const string LatestTimestamp = "LatestTimestamp";
        public const string MonthlyValue1 = "MonthlyValue1";
        public const string MonthlyValue2 = "MonthlyValue2";
        public const string MonthlyValue3 = "MonthlyValue3";
        public const string MonthlyValue4 = "MonthlyValue4";
        public const string MonthlyValue5 = "MonthlyValue5";
        public const string MonthlyValue6 = "MonthlyValue6";
        public const string MonthlyValue7 = "MonthlyValue7";
        public const string MonthlyValue8 = "MonthlyValue8";
        public const string MonthlyValue9 = "MonthlyValue9";
        public const string MonthlyValue10 = "MonthlyValue10";
        public const string MonthlyValue11 = "MonthlyValue11";
        public const string MonthlyValue12 = "MonthlyValue12";
        public const string DailyValue1 = "DailyValue1";
        public const string DailyValue2 = "DailyValue2";
        public const string DailyValue3 = "DailyValue3";
        public const string DailyValue4 = "DailyValue4";
        public const string DailyValue5 = "DailyValue5";
        public const string DailyValue6 = "DailyValue6";
        public const string DailyValue7 = "DailyValue7";
        public const string DailyValue8 = "DailyValue8";
        public const string DailyValue9 = "DailyValue9";
        public const string DailyValue10 = "DailyValue10";
        public const string DailyValue11 = "DailyValue11";
        public const string DailyValue12 = "DailyValue12";
        public const string DailyValue13 = "DailyValue13";
        public const string DailyValue14 = "DailyValue14";
        public const string DailyValue15 = "DailyValue15";
        public const string DailyValue16 = "DailyValue16";
        public const string DailyValue17 = "DailyValue17";
        public const string DailyValue18 = "DailyValue18";
        public const string DailyValue19 = "DailyValue19";
        public const string DailyValue20 = "DailyValue20";
        public const string DailyValue21 = "DailyValue21";
        public const string DailyValue22 = "DailyValue22";
        public const string DailyValue23 = "DailyValue23";
        public const string DailyValue24 = "DailyValue24";
        public const string DailyValue25 = "DailyValue25";
        public const string DailyValue26 = "DailyValue26";
        public const string DailyValue27 = "DailyValue27";
        public const string DailyValue28 = "DailyValue28";
        public const string DailyValue29 = "DailyValue29";
        public const string DailyValue30 = "DailyValue30";
        public const string DailyValue31 = "DailyValue31";
        public const string HourlyValue1 = "HourlyValue1";
        public const string HourlyValue2 = "HourlyValue2";
        public const string HourlyValue3 = "HourlyValue3";
        public const string HourlyValue4 = "HourlyValue4";
        public const string HourlyValue5 = "HourlyValue5";
        public const string HourlyValue6 = "HourlyValue6";
        public const string HourlyValue7 = "HourlyValue7";
        public const string HourlyValue8 = "HourlyValue8";
        public const string HourlyValue9 = "HourlyValue9";
        public const string HourlyValue10 = "HourlyValue10";
        public const string HourlyValue11 = "HourlyValue11";
        public const string HourlyValue12 = "HourlyValue12";
        public const string HourlyValue13 = "HourlyValue13";
        public const string HourlyValue14 = "HourlyValue14";
        public const string HourlyValue15 = "HourlyValue15";
        public const string HourlyValue16 = "HourlyValue16";
        public const string HourlyValue17 = "HourlyValue17";
        public const string HourlyValue18 = "HourlyValue18";
        public const string HourlyValue19 = "HourlyValue19";
        public const string HourlyValue20 = "HourlyValue20";
        public const string HourlyValue21 = "HourlyValue21";
        public const string HourlyValue22 = "HourlyValue22";
        public const string HourlyValue23 = "HourlyValue23";
        public const string HourlyValue24 = "HourlyValue24";
        public const string HourlyValue25 = "HourlyValue25";
        public const string QuarterHourlyValue0015 = "QuarterHourlyValue0015";
        public const string QuarterHourlyValue1530 = "QuarterHourlyValue1530";
        public const string QuarterHourlyValue3045 = "QuarterHourlyValue3045";
        public const string QuarterHourlyValue4500 = "QuarterHourlyValue4500";
        public const string Value1 = "Value1";
        public const string Value2 = "Value2";
        public const string Value3 = "Value3";
        public const string Value4 = "Value4";
        public const string Value5 = "Value5";
        public const string Value6 = "Value6";
        public const string Value7 = "Value7";
        public const string Value8 = "Value8";
        public const string Value9 = "Value9";
        public const string Value10 = "Value10";
        public const string Value11 = "Value11";
        public const string Value12 = "Value12";
        public const string Value13 = "Value13";
        public const string Value14 = "Value14";
        public const string Value15 = "Value15";
        public const string Value16 = "Value16";
        public const string Value17 = "Value17";
        public const string Value18 = "Value18";
        public const string Value19 = "Value19";
        public const string Value20 = "Value20";
        public const string Value21 = "Value21";
        public const string Value22 = "Value22";
        public const string Value23 = "Value23";
        public const string Value24 = "Value24";
        public const string Value25 = "Value25";
        public const string Validity1 = "Validity1";
        public const string Validity2 = "Validity2";
        public const string Validity3 = "Validity3";
        public const string Validity4 = "Validity4";
        public const string Validity5 = "Validity5";
        public const string Validity6 = "Validity6";
        public const string Validity7 = "Validity7";
        public const string Validity8 = "Validity8";
        public const string Validity9 = "Validity9";
        public const string Validity10 = "Validity10";
        public const string Validity11 = "Validity11";
        public const string Validity12 = "Validity12";
        public const string Validity13 = "Validity13";
        public const string Validity14 = "Validity14";
        public const string Validity15 = "Validity15";
        public const string Validity16 = "Validity16";
        public const string Validity17 = "Validity17";
        public const string Validity18 = "Validity18";
        public const string Validity19 = "Validity19";
        public const string Validity20 = "Validity20";
        public const string Validity21 = "Validity21";
        public const string Validity22 = "Validity22";
        public const string Validity23 = "Validity23";
        public const string Validity24 = "Validity24";
        public const string Validity25 = "Validity25";
        public const string Rate1 = "Rate1";
        public const string Rate2 = "Rate2";
        public const string Rate3 = "Rate3";
        public const string Rate4 = "Rate4";
        public const string Rate5 = "Rate5";
        public const string Rate6 = "Rate6";
        public const string Rate7 = "Rate7";
        public const string Rate8 = "Rate8";
        public const string Rate9 = "Rate9";
        public const string Rate10 = "Rate10";
        public const string Rate11 = "Rate11";
        public const string Rate12 = "Rate12";
        public const string Rate13 = "Rate13";
        public const string Rate14 = "Rate14";
        public const string Rate15 = "Rate15";
        public const string Rate16 = "Rate16";
        public const string Rate17 = "Rate17";
        public const string Rate18 = "Rate18";
        public const string Rate19 = "Rate19";
        public const string Rate20 = "Rate20";
        public const string Rate21 = "Rate21";
        public const string Rate22 = "Rate22";
        public const string Rate23 = "Rate23";
        public const string Rate24 = "Rate24";
        public const string Rate25 = "Rate25";
        public const string NumberSamples = "NumberSamples";
        public const string PrevalidationResult = "PrevalidationResult";
        public const string TAMMAcquisitionDate = "TAMMAcquisitionDate";
        public const string DCAcquisitionDate = "DCAcquisitionDate";
        public const string LastValidationDate = "LastValidationDate";
        public const string LastValidationResult = "LastValidationResult";
        public const string AvailableVersions = "AvailableVersions";
        public const string LastVersionType = "LastVersionType";
        public const string LastVersionTyping = "LastVersionTyping";
        public const string LastVersionConsumption = "LastVersionConsumption";
        public const string SIIValidationDate = "SIIValidationDate";
        public const string SIIValidationOutcome = "SIIValidationOutcome";
        public const string SIISentDate = "SIISentDate";
        public const string AvailablePower = "AvailablePower";
        public const string Programming2GDate = "Programming2GDate";
        public const string Commissioning2GDate = "Commissioning2GDate";
        public const string Series1 = "Series1";
        public const string Series2 = "Series2";
        public const string Series3 = "Series3";
        public const string Series4 = "Series4";
        public const string Series5 = "Series5";
        public const string Series6 = "Series6";
        public const string DaylightSaving = "DaylightSaving";

        //Work Order Electric Content
        public const string Criteria = "Criteria";
        public const string Sign = "Sign";
        public const string EngagedPowerT1 = "EngagedPowerT1";
        public const string EngagedPowerT2 = "EngagedPowerT2";
        public const string EngagedPowerT3 = "EngagedPowerT3";
        public const string EngagedPowerT4 = "EngagedPowerT4";
        public const string EngagedPowerT5 = "EngagedPowerT5";
        public const string EngagedPowerT6 = "EngagedPowerT6";
        public const string AvailablePowerT1 = "AvailablePowerT1";
        public const string AvailablePowerT2 = "AvailablePowerT2";
        public const string AvailablePowerT3 = "AvailablePowerT3";
        public const string AvailablePowerT4 = "AvailablePowerT4";
        public const string AvailablePowerT5 = "AvailablePowerT5";
        public const string AvailablePowerT6 = "AvailablePowerT6";
        public const string DisconnectableSupply = "DisconnectableSupply";
        public const string BidirectionalSupply = "BidirectionalSupply";
        public const string ReductionFactor = "ReductionFactor";
        public const string FromPeriod = "FromPeriod";
        public const string ToPeriod = "ToPeriod";
        public const string Commands = "Commands";
        public const string Measures = "Measures";
        public const string LoadProfileReprogramming = "LoadProfileReprogramming";
        public const string DailyClosureReprogramming = "DailyClosureReprogramming";
        public const string BillingStartDate = "BillingStartDate";
        public const string BillingPeriodicity = "BillingPeriodicity";
        public const string DeviceDisplayLanguage = "DeviceDisplayLanguage";
        public const string DeviceDisplayCode = "DeviceDisplayCode";
        public const string CurrentBidirectionalSupply = "CurrentBidirectionalSupply";
        public const string CurrentSupplyStatus = "CurrentSupplyStatus";
        public const string MaximumProducedPower = "MaximumProducedPower";
        public const string SubstationCode = "SubstationCode";
        public const string SubstationDescription = "SubstationDescription";
        public const string GeographicalAreaCode = "GeographicalAreaCode";
        public const string TransformerCode = "TransformerCode";
        public const string SubstationExternalId = "SubstationExternalId";
        public const string SupplyStatus = "SupplyStatus";
        public const string StartTime = "StartTime";
        public const string AttemptCallWindow = "AttemptCallWindow";
        public const string InterruptWindow = "InterruptWindow";

        //Buffered Quarter Hour
        public const string PrimaryElementRatioTransformer = "PrimaryElementRatioTransformer";
        public const string SecondaryElementRatioTransformer = "SecondaryElementRatioTransformer";

        //PrePaidReadings
        public const string Threshold = "Threshold";
        public const string AlertThreshold = "AlertThreshold";
        public const string ExpireDateTime = "ExpireDateTime";
        public const string AlertExpireDateTime = "AlertExpireDateTime";
        public const string InstallationReading = "InstallationReading";
        public const string InstallationReadingDate = "InstallationReadingDate";
        public const string ClosureReading = "ClosureReading";
        public const string ClosureReadingDate = "ClosureReadingDate";
        public const string LastReading = "LastReading";
        public const string LastReadingDate = "LastReadingDate";

        //DeviceData
        public const string DeviceData = "DeviceData";
        public const string AcquisitionDate = "AcquisitionDate";
        public const string RawValue = "RawValue";
        public const string StorageKind = "StorageKind";
        public const string CustomInfo = "CustomInfo";       
        public const string LastAcquisitionDate = "LastAcquisitionDate";
        public const string Statistics = "Statistics";
        public const string DataSourceKind = "DataSourceKind";
        public const string StatisticsDescription = "StatisticsDescription";
        public const string TransientVoltageInterruptionsSecs = "TransientVoltageInterruptionsSecs";
        public const string ShortVoltageInterruptionsSecs = "ShortVoltageInterruptionsSecs";
        public const string LongVoltageInterruptionsSecs = "LongVoltageInterruptionsSecs";
        public const string TransientVoltageInterruptionsCount = "TransientVoltageInterruptionsCount";
        public const string ShortVoltageInterruptionsCount = "ShortVoltageInterruptionsCount";
        public const string LongVoltageInterruptionsCount = "LongVoltageInterruptionsCount";

        //DeviceEvent
        public const string DeviceEvent = "DeviceEvent";
        public const string Clock = "Clock";
        public const string Communications = "Communications";
        public const string Misalignment = "Misalignment";
        public const string SecThreshold = "SecThreshold";
        public const string IsEnabled = "IsEnabled";
        public const string CounterThreshold = "CounterThreshold";
        public const string DaysThreshold = "DaysThreshold";
        public const string Severity = "Severity";
        public const string Settings = "Settings";
        public const string Events = "Events";

        public const string MissingDeviceCommunications = "MissingDeviceCommunications";
        public const string FailedDeviceCommunications = "FailedDeviceCommunications";
        public const string DeviceCommunicationsStability = "DeviceCommunicationsStability";
        public const string DeviceNeverCommunicating = "DeviceNeverCommunicating";
        public const string DaysOfToleranceAfterInstallation = "DaysOfToleranceAfterInstallation";

        //DeviceAlarm
        public const string DeviceAlarm = "DeviceAlarm";
        public const string Alarms = "Alarms";
        public const string LastOccurenceDate = "LastOccurenceDate";
        public const string OccurencesCount = "OccurencesCount";
        public const string DeviceAlarmElectricSettings = "DeviceAlarmElectricSettings";
        public const string DeviceEventAlarm = "DeviceEventAlarm";
        public const string DeviceEventAlarmElectricSettings = "DeviceEventAlarmElectricSettings";
        public const string Consumption = "Consumption";
        public const string AutoResolutionInCaseOfDeviceRemoval = "AutoResolutionInCaseOfDeviceRemoval";
        public const string InvalidTrace = "InvalidTrace";
        public const string InvalidTotalizer = "InvalidTotalizer";
        public const string DaysWithoutConsumption = "DaysWithoutConsumption";
        public const string ActiveEnergyImport = "ActiveEnergyImport";
        public const string ActiveEnergyExport = "ActiveEnergyExport";
        public const string ValidSamplesCounterThresholdForAutoResolution = "ValidSamplesCounterThresholdForAutoResolution";

        //DeviceCommunication
        public const string DeviceCommunicationSessionStatistics = "DeviceCommunicationSessionStatistics";
        public const string DeviceCommunicationTest = "DeviceCommunicationTest";
        public const string DurationSecs = "DurationSecs";
        public const string ReceivedPacketsCount = "ReceivedPacketsCount";
        public const string SentPacketsCount = "SentPacketsCount";
        public const string ReceivedBytesCount = "ReceivedBytesCount";
        public const string SentBytesCount = "SentBytesCount";
        public const string LastHesStrategyCompletedStep = "LastHesStrategyCompletedStep";
        public const string Result = "Result";
        public const string FailReason = "FailReason";
        public const string CompletedSuccessfullyCount = "CompletedSuccessfullyCount";
        public const string FailedCount = "FailedCount";
        public const string ExpectedCommunicationsInfo = "ExpectedCommunicationsInfo";
        public const string DeviceContactAddress = "DeviceContactAddress";
        public const string DeviceCommunicationInfo = "DeviceCommunicationInfo";
        public const string LastHesStrategyStep = "LastHesStrategyStep";

        //DeviceCommunicationPeriodInfo
        public const string ElectricMeterCategory = "ElectricMeterCategory";
        public const string IsDeviceInstalled = "IsDeviceInstalled";
        public const string DailyInformations = "DailyInformations";
        public const string ExpectedCommunicationsCount = "ExpectedCommunicationsCount";
        public const string CommunicationsCount = "CommunicationsCount";

        // DeviceMasterfiles
        public const string IsElectricServiceEnabled = "IsElectricServiceEnabled";
        public const string ElectricServiceEnabledTriggers = "ElectricServiceEnabledTriggers";
        public const string IsWaterServiceEnabled = "IsWaterServiceEnabled";
        public const string WaterServiceEnabledTriggers = "WaterServiceEnabledTriggers";
        public const string IsGasServiceEnabled = "IsGasServiceEnabled";
        public const string GasServiceEnabledTriggers = "GasServiceEnabledTriggers";
        public const string SupplyPointDeviceSettings = "SupplyPointDeviceSettings";
        public const string EnabledTriggers = "EnabledTriggers";

        //Report
        public const string Reading1 = "Reading1";
        public const string Reading2 = "Reading2";
        public const string ActiveEnergy = "ActiveEnergy";
        public const string ActiveEnergyTimestamp = "ActiveEnergyTimestamp";
        public const string ActiveEnergyT1 = "ActiveEnergyT1";
        public const string ActiveEnergyT2 = "ActiveEnergyT2";
        public const string ActiveEnergyT3 = "ActiveEnergyT3";
        public const string ActiveEnergyT4 = "ActiveEnergyT4";
        public const string ActiveEnergyT5 = "ActiveEnergyT5";
        public const string ActiveEnergyT6 = "ActiveEnergyT6";
        public const string ActiveEnergyOutput = "ActiveEnergyOutput";
        public const string ActiveEnergyOutputTimestamp = "ActiveEnergyOutputTimestamp";
        public const string ActiveEnergyOutputT1 = "ActiveEnergyOutputT1";
        public const string ActiveEnergyOutputT2 = "ActiveEnergyOutputT2";
        public const string ActiveEnergyOutputT3 = "ActiveEnergyOutputT3";
        public const string ActiveEnergyOutputT4 = "ActiveEnergyOutputT4";
        public const string ActiveEnergyOutputT5 = "ActiveEnergyOutputT5";
        public const string ActiveEnergyOutputT6 = "ActiveEnergyOutputT6";
        public const string ReactiveEnergy = "ReactiveEnergy";
        public const string ReactiveEnergyTimestamp = "ReactiveEnergyTimestamp";
        public const string ReactiveEnergyT1 = "ReactiveEnergyT1";
        public const string ReactiveEnergyT2 = "ReactiveEnergyT2";
        public const string ReactiveEnergyT3 = "ReactiveEnergyT3";
        public const string ReactiveEnergyT4 = "ReactiveEnergyT4";
        public const string ReactiveEnergyT5 = "ReactiveEnergyT5";
        public const string ReactiveEnergyT6 = "ReactiveEnergyT6";
        public const string ReactiveEnergyOutput = "ReactiveEnergyOutput";
        public const string ReactiveEnergyOutputTimestamp = "ReactiveEnergyOutputTimestamp";
        public const string ReactiveEnergyOutputT1 = "ReactiveEnergyOutputT1";
        public const string ReactiveEnergyOutputT2 = "ReactiveEnergyOutputT2";
        public const string ReactiveEnergyOutputT3 = "ReactiveEnergyOutputT3";
        public const string ReactiveEnergyOutputT4 = "ReactiveEnergyOutputT4";
        public const string ReactiveEnergyOutputT5 = "ReactiveEnergyOutputT5";
        public const string ReactiveEnergyOutputT6 = "ReactiveEnergyOutputT6";
        public const string ActivePeakPower = "ActivePeakPower";
        public const string ActivePeakPowerTimestamp = "ActivePeakPowerTimestamp";
        public const string ActivePeakPowerT1 = "ActivePeakPowerT1";
        public const string ActivePeakPowerT2 = "ActivePeakPowerT2";
        public const string ActivePeakPowerT3 = "ActivePeakPowerT3";
        public const string ActivePeakPowerT4 = "ActivePeakPowerT4";
        public const string ActivePeakPowerT5 = "ActivePeakPowerT5";
        public const string ActivePeakPowerT6 = "ActivePeakPowerT6";
        public const string ActivePeakPowerOutput = "ActivePeakPowerOutput";
        public const string ActivePeakPowerOutputTimestamp = "ActivePeakPowerOutputTimestamp";
        public const string ActivePeakPowerOutputT1 = "ActivePeakPowerOutputT1";
        public const string ActivePeakPowerOutputT2 = "ActivePeakPowerOutputT2";
        public const string ActivePeakPowerOutputT3 = "ActivePeakPowerOutputT3";
        public const string ActivePeakPowerOutputT4 = "ActivePeakPowerOutputT4";
        public const string ActivePeakPowerOutputT5 = "ActivePeakPowerOutputT5";
        public const string ActivePeakPowerOutputT6 = "ActivePeakPowerOutputT6";

        //Alarm
        public const string MonoPhaseDevice = "MonoPhaseDevice";
        public const string ThreePhaseDevice = "ThreePhaseDevice";
        public const string SemiDirectDevice = "SemiDirectDevice";
        public const string GmeDevice = "GmeDevice";
        public const string AnomalousTrace = "AnomalousTrace";
        public const string FailedMeasurementAlarm = "FailedMeasurementAlarm";

        //Work force
        public const string MeasurementPointsInvolvedCount = "MeasurementPointsInvolvedCount";
        public const string MeasurementPointsAcquiredWithSuccesCount = "MeasurementPointsAcquiredWithSuccesCount";
        public const string MeasurementPointsAcquiredWithErrorCount = "MeasurementPointsAcquiredWithErrorCount";
        public const string MeasurementPointsAcquiredWithSuccessPercentage = "MeasurementPointsAcquiredWithSuccessPercentage";
        public const string MeasurementPointsAcquiredWithErrorPercentage = "MeasurementPointsAcquiredWithErrorPercentage";
        public const string PercentageCompletionThreshold = "PercentageCompletionThreshold";
        public const string MassiveWorkForceDataReadingOrderId = "MassiveWorkForceDataReadingOrderId";
        public const string Outcomes = "Outcomes";
        public const string OperationalUnits = "OperationalUnits";
        public const string OperatorExternalId = "OperatorExternalId";
        public const string OperationalUnitExternalId = "OperationalUnitExternalId";
        public const string AppointmentDate = "AppointmentDate";
        public const string CustomerPhoneNumber = "CustomerPhoneNumber";
        public const string CustomerDescription = "CustomerDescription";
        public const string Notes = "Notes";
        public const string CreationStartDayFromTheEndOfTheMonth = "CreationStartDayFromTheEndOfTheMonth";
        public const string CreationEndDayFromTheEndOfTheMonth = "CreationEndDayFromTheEndOfTheMonth";
		
        //Trigger
        public const string ActionCode = "ActionCode";
        public const string ActionDescription = "ActionDescription";
        public const string TypeCode = "TypeCode";
        public const string TypeDescription = "TypeDescription";
        public const string ProcessingSkipped = "ProcessingSkipped";

        //CommunicationsTraceLogged
        public const string CommunicationId = "CommunicationId";
        public const string LinkedCommunicationId = "LinkedCommunicationId";
        public const string CommunicationTimestamp = "CommunicationTimestamp";
        public const string ExternalSystem = "ExternalSystem";
        public const string Technology = "Technology";
        public const string CommunicationType = "CommunicationType";
        public const string Direction = "Direction";
        public const string ContentType = "ContentType";
        public const string CommunicationStatus = "CommunicationStatus";
        public const string CommunicationStatusDetails = "CommunicationStatusDetails";
        public const string RawValueIsPreview = "RawValueIsPreview";        
    }
}