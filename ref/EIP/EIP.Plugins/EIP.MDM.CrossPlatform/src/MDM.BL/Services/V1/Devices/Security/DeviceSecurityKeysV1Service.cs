using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RegisteredMeters.Massive;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RetiAmmProxy;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaRetiAMM;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Devices.Security
{
    public class DeviceSecurityKeysV1Service : MdmV1Service<IMdmUnitOfWork>, IDeviceSecurityKeysV1Service
    {
        private readonly IRegisteredMeterV1Repository _repoRegisteredMeters;
        private readonly IEnelTwoBeatSecurityMaterialV1Repository _repoEnelSecurityMaterial;
        private readonly ICompanySettingV1Repository _repoCompanySettings;
        private readonly IHesPluginV1Repository _repoPlugins;
        private readonly IDeviceSecurityKeysRepositoryFactory _securityKeyRepositoryFactory;
        private readonly IDeviceSecurityTokenRepositoryFactory _securityTokenRepositoryFactory;

        public DeviceSecurityKeysV1Service(IRegisteredMeterV1Repository repoRegisteredMeters, IEnelTwoBeatSecurityMaterialV1Repository repoEnelSecurityMaterial, ICompanySettingV1Repository repoCompanySettings, IHesPluginV1Repository repoPlugins,
            IDeviceSecurityKeysRepositoryFactory securityKeyRepositoryFactory, IDeviceSecurityTokenRepositoryFactory securityTokenRepositoryFactory)
        {
            _repoRegisteredMeters = repoRegisteredMeters;
            _repoEnelSecurityMaterial = repoEnelSecurityMaterial;
            _repoCompanySettings = repoCompanySettings;
            _repoPlugins = repoPlugins;
            _securityKeyRepositoryFactory = securityKeyRepositoryFactory;
            _securityTokenRepositoryFactory = securityTokenRepositoryFactory;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoRegisteredMeters.UnitOfWork = UnitOfWork;
            _repoEnelSecurityMaterial.UnitOfWork = UnitOfWork;
            _repoCompanySettings.UnitOfWork = UnitOfWork;
            _repoPlugins.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> SearchForWebTammApi(string companyId, MdmHesPluginTarget hesPluginTarget, MdmServiceKind service, DeviceSecurityKeysV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                if (!UnitOfWork.Context.User.IsAdmin)
                {
                    string message = "This feature is allowed only for ADMIN user!";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, message);
                }

                if (companyId.IsNullOrWhiteSpace())
                {
                    string message = $"Missing companyId value";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, message);
                }

                if (!hesPluginTarget.HasDefinedValue())
                {
                    string message = $"Unknown Hes plugin value ({(int)hesPluginTarget})";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, message);
                }

                if (!service.HasDefinedValue())
                {
                    string message = $"Unknown service value ({(int)service})";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, message);
                }

                InternalHesPluginV1 plugin = null;

                var iplg = _repoPlugins.Search(new InternalHesPluginV1Filters() { CompanyId = new TrnStringArrayFilter(companyId) });

                switch (hesPluginTarget)
                {
                    case MdmHesPluginTarget.Primary:
                        plugin = iplg.Where(x => x.IsPrimary).FirstOrDefault();
                        break;

                    case MdmHesPluginTarget.Secondary:
                        plugin = iplg.Where(x => !x.IsPrimary).FirstOrDefault();
                        break;
                }

                if (plugin == null)
                {
                    string message = $"{hesPluginTarget} Hes plugin not found!";
                    throw new TrnUnauthorizedResourceException(UnitOfWork.Resources, message);
                }

                var outcome = Search(plugin, service, filters, settings);

                TrnDto dto = outcome.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForWfmApi(MdmServiceKind service, DeviceSecurityKeysV1WfmFilters wfmFilters, TammMobileDeviceSecurityKeysRequestV1 deviceSecurityKeysRequest)
        {
            try
            {
                var requestExtended = new TammMobileDeviceSecurityKeysRequestExtendedV1()
                {
                    OperatorId = UnitOfWork.Context.User.OperatorId
                };
                requestExtended.Acquire(deviceSecurityKeysRequest);

                string companyId = UnitOfWork.Framework.LoadCompanyIdFromOperatorId(requestExtended.OperatorId);

                IEnumerable<SecurityKeyV1> items = SearchForWfm(service, companyId, wfmFilters, requestExtended);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private bool AtLeastOneKeyIsRequested(DeviceSecurityKeysV1Filters filters)
        {
            var isTokenRequested = IsTokenRequested(filters);
            return !filters.Kind.IsApplicable() || filters.Kind.Value.Count > 1 || (filters.Kind.Value.Count == 1 && !isTokenRequested);
        }

        private bool IsTokenRequested(DeviceSecurityKeysV1Filters filters)
        {
            var isTokenRequested = !filters.Kind.IsApplicable() || filters.Kind.Value.Any(x => x.Wrap() == MdmSecurityKeyKind.Token);
            return isTokenRequested;
        }

        public TrnDataOutcome<TrnDto> EnqueueImportRequest(InternalSwMassiveOperationInfoV1 operation, SecurityKeysImportRequestV1 request)
        {
            try
            {
                ValidateImportRequest(request, operation.File.Kind.Value, operation.OperatorId);

                var uploadFileInfo = new UploadedUserFileInfoV1
                {
                    File = new TrnWebApiFileInfo() { Kind = operation.File.Kind },
                    Id = request.FileId,
                    UploadTimestamp = DateTime.Now,
                    UserId = operation.UserId
                };

                SwMassiveOperationInfoV1 outcome = UnitOfWork.Framework.EnqueueSoftwareMassiveOperation
                (
                    operation.PluginCode,
                    operation.Kind.Value,
                    operation.Target.Value,
                    uploadFileInfo,
                    operation.DataType,
                    operation.Service,
                    operation.UserId,
                    operation.OperatorId
                );

                TrnDto dto = outcome.FilterProperties(UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSwMassiveOperationInfoImportItemV1 Import(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData)
        {
            DeviceSecurityKeysFileColumns rowFile = GetMassiveOperationRowFile(massiveOperationItem.File);

            var deviceSecurityKeyRepository = LoadSecurityKeyRepositoryIfSwMassiveOperationIsValid(massiveOperation, massiveOperationItem, rowFile, out InternalHesPluginV1 plugin);

            var outcome = deviceSecurityKeyRepository.Import(rowFile);

            if (!outcome.Result)
            {
                massiveOperationItem.Status = MdmMassiveOperationImportDataFileStatusKind.Error;
                massiveOperationItem.ErrorMessage = outcome.FailureInfo.Message;
            }

            else if (outcome.Result)
                massiveOperationItem.Status = MdmMassiveOperationImportDataFileStatusKind.Completed;

            return massiveOperationItem;
        }

        public InternalSwMassiveOperationInfoImportItemV1 Check(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, SwMassiveOperationsPreProcessData preProcessData)
        {
            DeviceSecurityKeysFileColumns rowFile = GetMassiveOperationRowFile(massiveOperationItem.File);

            var deviceSecurityKeyRepository = LoadSecurityKeyRepositoryIfSwMassiveOperationIsValid(massiveOperation, massiveOperationItem, rowFile, out InternalHesPluginV1 plugin);

            var securityInfo = GetSecuritySearchParametersIfNecessary(plugin);

            var outcome = deviceSecurityKeyRepository.SearchKeys(rowFile.IDTLT.Value, null, securityInfo);

            CheckImportedKeysConsistency(outcome.Keys, rowFile);

            if (!outcome.Result)
            {
                massiveOperationItem.Status = MdmMassiveOperationImportDataFileStatusKind.Error;
                massiveOperationItem.ErrorMessage = outcome.FailureInfo.Message;
            }

            else if (outcome.Result)
                massiveOperationItem.Status = MdmMassiveOperationImportDataFileStatusKind.Completed;

            return massiveOperationItem;
        }

        public void CheckImportedKeysConsistency(List<SecurityKeyV1> hesKeys, DeviceSecurityKeysFileColumns rowFile)
        {
            Action<string, MdmSecurityKeyKind, string> keyConsistency = (hesKeyValue, keyKind, rowFileKeyValue) =>
            {
                if (!hesKeyValue.Equals(rowFileKeyValue))
                {
                    string message = $"KEY_{keyKind.ToString().ToUpper()} - " + UnitOfWork.Resources.GetResource("NotCorrespondToTheOneRecordedInHes", UnitOfWork.Context.User.GetCultureInfo());
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
                }
            };

            foreach (var hesKey in hesKeys)
            {
                switch (hesKey.Kind)
                {
                    case MdmSecurityKeyKind.Management:

                        keyConsistency(hesKey.Value, hesKey.Kind, rowFile.KEY_MANAGEMENT.Value);
                        break;

                    case MdmSecurityKeyKind.Installer:
                        keyConsistency(hesKey.Value, hesKey.Kind, rowFile.KEY_INSTALLER.Value);
                        break;

                    case MdmSecurityKeyKind.Network:

                        keyConsistency(hesKey.Value, hesKey.Kind, rowFile.KEY_NETWORK.Value);
                        break;

                    case MdmSecurityKeyKind.Guarantor:

                        keyConsistency(hesKey.Value, hesKey.Kind, rowFile.KEY_GARANTE.Value);
                        break;

                    case MdmSecurityKeyKind.Broadcast:

                        keyConsistency(hesKey.Value, hesKey.Kind, rowFile.KEY_BROADCAST.Value);
                        break;

                    case MdmSecurityKeyKind.Password:

                        keyConsistency(hesKey.Value, hesKey.Kind, rowFile.PSW0.Value);
                        break;
                }
            }
        }

        public WarehouseDeviceV1 GetDeviceByRemoteReadingId(string remoteReadingId)
        {
            var device = new WarehouseDeviceV1();

            if (!string.IsNullOrEmpty(remoteReadingId))
            {
                try
                {
                    device = UnitOfWork.Masterfiles.LoadWarehouseDeviceByExternalIdentifier(null, new TrnStringFilter(remoteReadingId));
                }
                catch
                {
                    string message = UnitOfWork.Resources.GetResource("NotFoundIdtlt", UnitOfWork.Context.User.GetCultureInfo());
                    throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
                }
            }

            return device;
        }

        public DeviceSecurityKeysFileColumns GetMassiveOperationRowFile(List<KeyValuePair<string, string>> file)
        {
            DeviceSecurityKeysFileColumns rowFile;

            try
            {
                rowFile = DeviceSecurityKeysV1HesTerranovaHelper.MapDeviceSecurityKeysFileColumns(file);

                int neededColumns = Enum.GetValues(typeof(MdmDeviceSecurityKeysImportDataFileProperty)).Length;

                if (file.Count() != neededColumns)
                    throw new Exception();
            }
            catch
            {
                string message = UnitOfWork.Resources.GetResource("FileStructureNotCorrect", UnitOfWork.Context.User.GetCultureInfo());
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            return rowFile;
        }

        public DeviceSecurityKeysSearchOnHesOutcomeV1 Search(InternalHesPluginV1 plugin, MdmServiceKind service, DeviceSecurityKeysV1Filters filters, TrnSearchSettingsV1 settings)
        {
            DeviceSecurityKeysSearchOnHesOutcomeV1 searchOnHesOutcome = null;

            try
            {
                ValidateSearchFilters(filters);

                var isTokenRequested = IsTokenRequested(filters);
                var atLeastOneKeyIsRequested = AtLeastOneKeyIsRequested(filters);

                var securityKeys = new List<SecurityKeyV1>();

                if (atLeastOneKeyIsRequested)
                {
                    searchOnHesOutcome = SearchSecurityKeys(plugin, service, filters, settings);
                    if (searchOnHesOutcome.Result && !searchOnHesOutcome.Keys.IsNullOrEmpty())
                        securityKeys.AddRange(searchOnHesOutcome.Keys);
                }

                if (isTokenRequested)
                {
                    var token = BuildEnelTwoBeatToken(null);
                    securityKeys.Add(token);
                }

                return new DeviceSecurityKeysSearchOnHesOutcomeV1
                {
                    Result = atLeastOneKeyIsRequested ? searchOnHesOutcome.Result : true,
                    Keys = securityKeys,
                    FailureInfo = searchOnHesOutcome?.FailureInfo,
                    RawRequest = searchOnHesOutcome?.RawRequest,
                    RawResponse = searchOnHesOutcome?.RawResponse,
                    RawTokenRequest = searchOnHesOutcome?.RawTokenRequest,
                    RawTokenResponse = searchOnHesOutcome?.RawTokenResponse,
                };
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private DeviceMainInfoV1 LoadDeviceMainInfo(MdmServiceKind service, DeviceSecurityKeysV1Filters filters)
        {
            DeviceMainInfoV1 device = null;

            try
            {
                if (!filters.SupplyPointCode.IsApplicable())
                {
                    try
                    {
                        device = UnitOfWork.Masterfiles.LoadWarehouseDeviceByExternalIdentifier(filters.DeviceSerialNumber, filters.RemoteReadingId);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex);
                        device = null;
                    }
                }

                if (device == null)
                {
                    var registeredMeterFilters = new RegisteredMeterV1Filters();
                    registeredMeterFilters.SupplyPointCode = new TrnStringArrayFilter(filters.SupplyPointCode?.Value);

                    if (filters.DeviceSerialNumber.IsApplicable())
                        registeredMeterFilters.SerialNumber = new TrnStringArrayFilter(filters.DeviceSerialNumber?.Value);
                    else if (filters.RemoteReadingId.IsApplicable())
                        registeredMeterFilters.CommunicationParametersRemoteReadingId = new TrnStringArrayFilter(filters.RemoteReadingId?.Value);


                    var searchSettings = new TrnSearchSettingsV1() { MaxItems = 1 };
                    var meters = _repoRegisteredMeters.Search(service, registeredMeterFilters, searchSettings);

                    device = meters.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
            }

            return device;
        }

        private void ValidatePlugin(InternalHesPluginV1 plugin, MdmServiceKind service, DeviceSecurityKeysV1Filters filters)
        {
            if (plugin == null || plugin.DeviceSecurityKeysAddress.IsNullOrWhiteSpace())
            {
                var device = LoadDeviceMainInfo(service, filters);

                if (device == null)
                    throw new TrnNotFoundException(UnitOfWork.Resources, MdmErrorCode.UnknownDevice);
                else
                    throw new TrnNotFoundException(UnitOfWork.Resources, MdmErrorCode.InvalidConfiguration, $"Could not retrieve plugin for: SupplyPointCode: {filters.SupplyPointCode?.Value}, DeviceSerialNumber: {filters.DeviceSerialNumber?.Value}", null);
            }
        }

        private InternalHesPluginV1 SearchPluginOrCompanyDefault(string deviceSerialNumber, string supplyPointCode, string remoteReadingId, MdmServiceKind service, string companyId)
        {
            try
            {
                InternalHesPluginV1 plugin = null;

                if (!deviceSerialNumber.IsNullOrEmpty())
                {
                    try
                    {
                        plugin = UnitOfWork.Masterfiles.LoadHesPluginByDeviceSerialNumberOrCompanyDefault(deviceSerialNumber, companyId);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteInfo($"Could not retrieve plugin using filters DeviceSerialNumber {deviceSerialNumber} and CompanyId {companyId}");
                        _ = ex;
                    }
                }
                else if (!supplyPointCode.IsNullOrEmpty())
                {
                    try
                    {
                        plugin = UnitOfWork.Masterfiles.LoadHesPluginBySupplyPointCodeOrCompanyDefault(supplyPointCode, companyId);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteInfo($"Could not retrieve plugin using filters SupplyPointCode {supplyPointCode} and CompanyId {companyId}");
                        _ = ex;
                    }
                }
                else if (!remoteReadingId.IsNullOrEmpty())
                {
                    try
                    {
                        plugin = UnitOfWork.Masterfiles.LoadHesPluginByRemoteReadingIdOrCompanyDefault(remoteReadingId, companyId);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteInfo($"Could not retrieve plugin using filters RemoteReadingId {remoteReadingId} and CompanyId {companyId}");
                        _ = ex;
                    }
                }

                if (plugin == null)
                {
                    if (companyId.IsNullOrEmpty())
                    {
                        if (!deviceSerialNumber.IsNullOrEmpty() || !remoteReadingId.IsNullOrEmpty())
                        {
                            try
                            {
                                var device = UnitOfWork.Masterfiles.LoadWarehouseDeviceByExternalIdentifier(new TrnStringFilter(deviceSerialNumber), new TrnStringFilter(remoteReadingId));
                                companyId = device?.Company?.Id;
                            }
                            catch (Exception ex)
                            {
                                UnitOfWork.Logger.WriteInfo($"Could not retrieve warehouse device using filters RemoteReadingId {remoteReadingId} and DeviceSerialNumber {deviceSerialNumber}");
                                _ = ex;
                            }
                        }

                        if (companyId.IsNullOrEmpty() && !supplyPointCode.IsNullOrEmpty())
                        {
                            try
                            {
                                var supplyPoint = UnitOfWork.Masterfiles.LoadSupplyPointByCode(service, supplyPointCode);
                                companyId = supplyPoint?.Company?.Id;
                            }
                            catch (Exception ex)
                            {
                                UnitOfWork.Logger.WriteInfo($"Could not retrieve supply point using filters SupplyPointCode {supplyPointCode}");
                                _ = ex;
                            }
                        }

                    }

                    plugin = UnitOfWork.Masterfiles.LoadDefaultCompanyHesPlugin(companyId);
                }

                return plugin;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceSecurityKeysSearchOnHesOutcomeV1 SearchSecurityKeys(InternalHesPluginV1 plugin, MdmServiceKind service, DeviceSecurityKeysV1Filters filters, TrnSearchSettingsV1 settings)
        {
            DeviceSecurityKeysSearchOnHesOutcomeV1 searchOnHesOutcome = null;

            try
            {
                IDeviceSecurityKeysV1Repository deviceSecurityKeyRepository = _securityKeyRepositoryFactory.Create(plugin, UnitOfWork);

                string remoteReadingId = deviceSecurityKeyRepository.ComputeRemoteReadingId(filters);

                if (remoteReadingId.IsNullOrWhiteSpace())
                {
                    var device = LoadDeviceMainInfo(service, filters);

                    if (device != null)
                    {
                        remoteReadingId = device.RemoteReadingId;

                        //NOTE: IDTLT should be correctly set in MSE but MDM still evaluate it
                        if (remoteReadingId.IsNullOrWhiteSpace())
                            remoteReadingId = deviceSecurityKeyRepository.ComputeRemoteReadingId(device.SerialNumber, device.HesProtocol?.Code);
                    }
                }

                if (!remoteReadingId.IsNullOrWhiteSpace())
                {
                    var securityInfo = GetSecuritySearchParametersIfNecessary(plugin);

                    // avoid to request the keys if the token should be retrieved but could not
                    if (securityInfo == null || securityInfo.GetTokenOutcome == null || securityInfo.GetTokenOutcome.Result)
                    {
                        searchOnHesOutcome = deviceSecurityKeyRepository.SearchKeys(remoteReadingId, filters.Kind, securityInfo);
                    }
                    else
                    {
                        searchOnHesOutcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(securityInfo.GetTokenOutcome.FailureInfo, null, null);
                    }

                    searchOnHesOutcome.RawTokenRequest = securityInfo?.GetTokenOutcome?.RawRequest;
                    searchOnHesOutcome.RawTokenResponse = securityInfo?.GetTokenOutcome?.RawResponse;
                }
                else
                {
                    string message = $"Could not retrieve Remote Reading Id using filters: {filters.TrySerializeAsJson(UnitOfWork.Context)}";
                    UnitOfWork.Logger.WriteError(message, TammMobileLogTags.SecurityKeys, filters.DeviceSerialNumber?.Value, filters.SupplyPointCode?.Value, filters.RemoteReadingId?.Value);

                    var failureInfo = new FailureInfoV1
                    {
                        Code = MdmErrorCode.NoDataRetrieved,
                        Message = message
                    };

                    searchOnHesOutcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, null, null);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, TammMobileLogTags.SecurityKeys, EnelLogTags.WebService);
                var failureInfo = new FailureInfoV1
                {
                    Code = MdmErrorCode.NoDataRetrieved,
                    Message = ex.Message
                };

                searchOnHesOutcome = DeviceSecurityKeysSearchOnHesOutcomeV1.BuildForFailedOutcome(failureInfo, null, null);
            }

            return searchOnHesOutcome;
        }

        public SecurityKeyV1 BuildEnelTwoBeatToken(uint? numberOfValidityDays)
        {
            uint validityDays = numberOfValidityDays ?? 0;

            if (validityDays == 0)
                validityDays = MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;

            SecurityKeyV1 token = _repoEnelSecurityMaterial.GetToken(MdmJwtTokenAlgorithm.RSA256, validityDays);

            return token;
        }



        public List<SecurityKeyV1> SearchForWfm(MdmServiceKind service, string companyId, DeviceSecurityKeysV1WfmFilters wfmFilters, TammMobileDeviceSecurityKeysRequestExtendedV1 deviceSecurityKeysRequest)
        {
            try
            {
                RetiAmmProxySettingsV1 retiAmmProxySettings = default;
                bool applyRetiAmmProxy = false;
                switch (service)
                {
                    case MdmServiceKind.Gas:
                        {
                            retiAmmProxySettings = UnitOfWork.Framework.LoadRetiAmmProxySettings(companyId);
                            applyRetiAmmProxy = retiAmmProxySettings?.IsTammMobileGasKeyRequestProxyEnabled ?? false;
                        }
                        break;
                    case MdmServiceKind.Water:
                        {
                            retiAmmProxySettings = UnitOfWork.Framework.LoadRetiAmmProxySettings(companyId);
                            applyRetiAmmProxy = retiAmmProxySettings?.IsTammMobileWaterKeyRequestProxyEnabled ?? false;
                        }
                        break;
                    default:
                        applyRetiAmmProxy = false;
                        break;
                }

                DeviceSecurityKeysSearchOnHesOutcomeV1 outcome = applyRetiAmmProxy ? SearchForWfmByRetiAmmProxy(service, companyId, retiAmmProxySettings, wfmFilters, deviceSecurityKeysRequest) : SearchForWfmByMasterfiles(service, companyId, wfmFilters, deviceSecurityKeysRequest);

                if (deviceSecurityKeysRequest != null)
                {
                    try
                    {
                        UnitOfWork.TammMobile.UpdateHandHeldInfo(deviceSecurityKeysRequest);
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteWarning(ex, $"Unable to update Tamm Mobile hand held info by request: {deviceSecurityKeysRequest.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Context.Logger)}");
                    }
                }

                SafeCreateTammMobileDeviceKeysLog(service, wfmFilters, deviceSecurityKeysRequest, outcome);

                if (!outcome.Result)
                    throw new TrnNotFoundException(UnitOfWork.Resources, MdmErrorCode.ResourceNotFound, outcome?.FailureInfo?.Message, null);

                return outcome.Keys;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceSecurityKeysSearchOnHesOutcomeV1 SearchForWfmByMasterfiles(MdmServiceKind service, string companyId, DeviceSecurityKeysV1WfmFilters wfmFilters, TammMobileDeviceSecurityKeysRequestExtendedV1 deviceSecurityKeysRequest)
        {
            try
            {
                var filters = new DeviceSecurityKeysV1Filters
                {
                    DeviceSerialNumber = wfmFilters?.DeviceSerialNumber,
                    SupplyPointCode = wfmFilters?.SupplyPointCode,
                    RemoteReadingId = wfmFilters?.RemoteReadingId,
                    Kind = wfmFilters?.Kind,
                };

                ValidateSearchFilters(filters);

                var atLeastOneKeyIsRequested = AtLeastOneKeyIsRequested(filters);

                InternalHesPluginV1 plugin = null;

                if (atLeastOneKeyIsRequested)
                {
                    plugin = SearchPluginOrCompanyDefault(filters.DeviceSerialNumber?.Value, filters.SupplyPointCode?.Value, filters.RemoteReadingId?.Value, service, companyId);
                    ValidatePlugin(plugin, service, filters);
                }

                if (!filters.RemoteReadingId.IsApplicable())
                {
                    var device = LoadDeviceMainInfo(service, filters);
                    string remoteReadingId = device?.RemoteReadingId;
                    filters.RemoteReadingId = new TrnStringFilter(remoteReadingId);
                }

                var outcome = Search(plugin, service, filters, new TrnSearchSettingsV1());

                return outcome;
                    }
                    catch (Exception ex)
                    {
                UnitOfWork.Logger.WriteError(ex);
                throw;
                    }
                }

        public DeviceSecurityKeysSearchOnHesOutcomeV1 SearchForWfmByRetiAmmProxy(MdmServiceKind service, string companyId, RetiAmmProxySettingsV1 proxySettings, DeviceSecurityKeysV1WfmFilters wfmFilters, TammMobileDeviceSecurityKeysRequestExtendedV1 deviceSecurityKeysRequest)
        {
            try
            {
                var repo = TerranovaRetiAMMV1HesResolver.LoadTerranovaRetiAMMV1Repository(MdmHesPluginKind.Terranova, proxySettings, UnitOfWork);

                DeviceSecurityKeysSearchOnHesOutcomeV1 outcome = null;
                outcome = repo.SearchKeys(companyId, wfmFilters, deviceSecurityKeysRequest);

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ValidateSearchFilters(DeviceSecurityKeysV1Filters filters)
        {
            if (filters == null)
            {
                string message = "Filters are required!";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            filters.SupplyPointCode?.Validate(TrnFilterMode.Equal);
            filters.DeviceSerialNumber?.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.Like }, TrnFilterMode.Equal);
            filters.RemoteReadingId?.Validate(TrnFilterMode.Equal);
            filters.Kind?.Validate(TrnFilterMode.Equal);

            var atLeastOneKeyIsRequested = AtLeastOneKeyIsRequested(filters);

            if (atLeastOneKeyIsRequested && !filters.DeviceSerialNumber.IsApplicable() && !filters.SupplyPointCode.IsApplicable() && !filters.RemoteReadingId.IsApplicable())
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.DeviceSerialNumber, MdmProperty.RemoteReadingId, MdmProperty.SupplyPointCode);
        }

        public void ValidateImportRequest(SecurityKeysImportRequestV1 request, TrnWebApiFileKind kind, string operatorId)
        {
            if (request == null)
                throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Request);

            UnitOfWork.Context.User.ThrowIfCannotAccessByCompanyId(request.CompanyId);

            if (request.FileId.IsNullOrWhiteSpace())
            {
                string message = "File Id is missing";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message, MdmProperty.FileId.ToKvp(request.FileId));
            }

            var AllowedFormats = new TrnWebApiFileKind[] { TrnWebApiFileKind.Csv, TrnWebApiFileKind.Excel };

            if (!AllowedFormats.Contains(kind))
            {
                string message = $"Format {kind} not compatible";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            bool allowedImport = false;
            try
            {
                var swProfile = UnitOfWork.Framework.LoadSwProfileByOperator(operatorId);
                allowedImport = UnitOfWork.Framework.SearchSwFeatures(swProfile.Id, new TrnSearchSettingsV1()).Any(x => x.Code == MdmConstants.MasterDataPermissionExtendedCode);
            }
            catch (Exception ex)
            {
                _ = ex;
            }

            if (!allowedImport)
            {
                string message = "user not able to import, special permission is needed";
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }
        }

        public IDeviceSecurityKeysV1Repository LoadSecurityKeyRepositoryIfSwMassiveOperationIsValid(InternalSwMassiveOperationInfoV1 massiveOperation, InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem, DeviceSecurityKeysFileColumns rowFile, out InternalHesPluginV1 plugin)
        {
            plugin = null;

            if (string.IsNullOrEmpty(rowFile.IDTLT.Value))
            {
                string message = UnitOfWork.Resources.GetResource("MissingIdtlt", UnitOfWork.Context.User.GetCultureInfo());
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            string remoteReadingId = rowFile.IDTLT.Value;

            var device = GetDeviceByRemoteReadingId(remoteReadingId);

            plugin = SearchPluginOrCompanyDefault(null, null, remoteReadingId, massiveOperation.Service.Value, massiveOperation.CompanyId);

            ValidateSwMassiveOperation(rowFile, massiveOperation.Service.Value, plugin, device);

            IDeviceSecurityKeysV1Repository deviceSecurityKeyRepository = _securityKeyRepositoryFactory.Create(plugin, UnitOfWork);

            return deviceSecurityKeyRepository;
        }

        public void ValidateSwMassiveOperation(DeviceSecurityKeysFileColumns rowFile, MdmServiceKind massiveOperationService, InternalHesPluginV1 plugin, WarehouseDeviceV1 device)
        {
            Func<string, bool> isNumericaValue = (usn) => int.TryParse(usn, out int n);

            List<string> atLeastOneMandatoryColumns = new();

            atLeastOneMandatoryColumns.Add(rowFile.KEY_BROADCAST.Value);
            atLeastOneMandatoryColumns.Add(rowFile.KEY_GARANTE.Value);
            atLeastOneMandatoryColumns.Add(rowFile.KEY_INSTALLER.Value);
            atLeastOneMandatoryColumns.Add(rowFile.KEY_MANAGEMENT.Value);
            atLeastOneMandatoryColumns.Add(rowFile.KEY_NETWORK.Value);
            atLeastOneMandatoryColumns.Add(rowFile.USN0.Value);
            atLeastOneMandatoryColumns.Add(rowFile.PSW0.Value);
            atLeastOneMandatoryColumns.Add(rowFile.USN1.Value);
            atLeastOneMandatoryColumns.Add(rowFile.PSW1.Value);

            bool foundedValidRow = atLeastOneMandatoryColumns.Any(val => !string.IsNullOrEmpty(val));

            if (!foundedValidRow)
            {
                string message = UnitOfWork.Resources.GetResource("MissingAtLeastOneMandatoryField", UnitOfWork.Context.User.GetCultureInfo());
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            if (plugin == null || plugin.Id.IsNullOrEmpty())
            {
                string message = UnitOfWork.Resources.GetResource("MissingHesConfiguration", UnitOfWork.Context.User.GetCultureInfo());
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            if (plugin.Kind != MdmHesPluginKind.Terranova)
            {
                string message = UnitOfWork.Resources.GetResource("HesKindMustBeTerranovaType", UnitOfWork.Context.User.GetCultureInfo());
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            if (!rowFile.PROF.Value.IsNullOrEmpty() && !isNumericaValue(rowFile.PROF.Value))
            {
                string message = UnitOfWork.Resources.GetResource("ProfFieldMustBeNumeric", UnitOfWork.Context.User.GetCultureInfo());
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            if ((!rowFile.USN0.Value.IsNullOrEmpty() && !isNumericaValue(rowFile.USN0.Value)) || (!rowFile.USN1.Value.IsNullOrEmpty() && !isNumericaValue(rowFile.USN1.Value)))
            {
                string message = UnitOfWork.Resources.GetResource("UsernameFieldMustBeNumeric", UnitOfWork.Context.User.GetCultureInfo());
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }

            if (device.Service.Value.Value != massiveOperationService)
            {
                string message = UnitOfWork.Resources.GetResource("WrongLinkedIdtlToUserService", UnitOfWork.Context.User.GetCultureInfo());
                throw new TrnWrongParameterException(UnitOfWork.Resources, message, message);
            }
        }

        private void SafeCreateTammMobileDeviceKeysLog(MdmServiceKind service, DeviceSecurityKeysV1WfmFilters wfmFilters, TammMobileDeviceSecurityKeysRequestExtendedV1 deviceSecurityKeysRequest, DeviceSecurityKeysSearchOnHesOutcomeV1 outcome)
        {
            if (deviceSecurityKeysRequest != null && !deviceSecurityKeysRequest.HandHeldId.IsNullOrEmpty() && !deviceSecurityKeysRequest.DeviceId.IsNullOrEmpty())
            {
                var securityKeysSearchInfo = new DeviceSecurityKeysWfmSearchInfoV1()
                {
                    Service = service,
                    Filters = wfmFilters,
                    Request = deviceSecurityKeysRequest,
                    HesOutcome = outcome,
                };

                var log = new TammMobileDeviceSecurityKeysLogRawDataV1(securityKeysSearchInfo)
                {
                    LogKind = TammMobileLogKind.DeviceSecurityKeys,
                    ActivityKind = TammMobileActivityKind.DeviceSecurityKeysDownload,
                    OperatorDescription = UnitOfWork.Context.User.OperatorDescription,
                };

                try
                {
                    UnitOfWork.TammMobile.CreateLog(log);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to create Tamm Mobile Device Keys log {log.TrySerializeAsJson(UnitOfWork.Context)}");
                }
            }
        }

        private DeviceSecurityKeysSearchParameters GetSecuritySearchParametersIfNecessary(InternalHesPluginV1 plugin)
        {
            DeviceSecurityKeysSearchParameters result = null;

            try
            {
                switch (plugin?.SecurityImplementationKind.GetValueOrDefault(MdmHesMeterKeyClientSecurityImplementationKind.None))
                {
                    case MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken:
                        result = new DeviceSecurityKeysSearchParameters();
                        result.GetTokenOutcome = GetSecurityTokenIfNecessary(plugin);
                        result.Company = UnitOfWork.Framework.LoadDefaultCommandSettings(plugin.CompanyId)?.CompanyCode;
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot get security parameters needed to search for device keys: {ex.Message}");
                throw;
            }

            return result;
        }

        private DeviceSecurityTokenOnHesOutcomeV1 GetSecurityTokenIfNecessary(InternalHesPluginV1 plugin)
        {
            try
            {
                switch (plugin?.SecurityImplementationKind.GetValueOrDefault(MdmHesMeterKeyClientSecurityImplementationKind.None))
                {
                    case MdmHesMeterKeyClientSecurityImplementationKind.EnelTwoBeatSecureWithToken:
                        IDeviceSecurityTokenV1Repository securityTokenRepository = _securityTokenRepositoryFactory.Create(plugin, UnitOfWork);

                        var tokenResponse = securityTokenRepository.GetToken(plugin.AccessTokenUserId);

                        if (tokenResponse == null)
                        {
                            throw new Exception("Null security token response");
                        }

                        return tokenResponse;

                    default:
                        return null;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot get EnelTwoBeat security token: {ex.Message}");
                throw;
            }
        }

        TrnDataOutcome<DeviceSecurityKeysV1> IDeviceSecurityKeysV1Service.Create(DeviceSecurityKeysV1 dto)
        {
            throw new NotImplementedException();
        }

        TrnDataOutcome<DeviceSecurityKeysV1> IDeviceSecurityKeysV1Service.Update(DeviceSecurityKeysV1 dto)
        {
            throw new NotImplementedException();
        }
    }
}