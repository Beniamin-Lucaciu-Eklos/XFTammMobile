using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings
{
    public class SwSettingV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISwSettingV1Repository
    {
        private const string IdnEdyna = "00D4";
        private const string IdnVEK = "00J9";
        private const string IdnSIT = "00JA";
        private const string IdnMGS = "00JB";
        private const string IdnMegareti = "001E";

        public SwSettingV1 Load(string id)
        {
            try
            {
                SwSettingV1 item = null;

                M_SCFGKEY keyCfg = TrnModelKey.FromId<M_SCFGKEY>(id, UnitOfWork.Encryptor);

                if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(keyCfg.PARAM))
                {
                    M_SCFG cfg = M_SCFGDB.Load(keyCfg, UnitOfWork);
                    if (cfg != null)
                    {
                        item = SwSettingV1MappingHelper.MapSwSettingV1(cfg, UnitOfWork.Context);
                    }
                }
                else
                {
                    CFGNEG cfg = CFGNEGDB.Load(keyCfg, UnitOfWork);
                    if (cfg != null)
                    {
                        item = SwSettingV1MappingHelper.MapSwSettingV1(cfg, UnitOfWork.Context);
                    }
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwSettingV1 Create(SwSettingV1 item)
        {
            try
            {
                string createdItemId = "";
                if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(item.Key))
                {
                    M_SCFG mscfg = SwSettingV1MappingHelper.MapSwSettingV1ToM_SCFG(item, UnitOfWork.Context);
                    mscfg = M_SCFGDB.Create(mscfg, UnitOfWork);
                    createdItemId = mscfg.GetId(UnitOfWork.Encryptor);
                }
                else
                {
                    CFGNEG cfg = SwSettingV1MappingHelper.MapSwSettingV1ToCFGNEG(item, UnitOfWork.Context);
                    cfg = CFGNEGDB.Create(cfg, UnitOfWork);
                    createdItemId = cfg.GetId(UnitOfWork.Encryptor);
                }

                SwSettingV1 dtoCreated = Load(createdItemId);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwSettingV1 Create(string companyId, SwSettingBaseInfoV1 dto)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
                if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(dto.Key))
                {
                    M_SCFG mscfg = SwSettingV1MappingHelper.MapSwSettingBaseInfoV1ToM_SCFG(dto, keySinfo.IDN, UnitOfWork.Context);
                    mscfg = M_SCFGDB.Create(mscfg, UnitOfWork);
                    SwSettingV1 dtoCreated = SwSettingV1MappingHelper.MapSwSettingV1(mscfg, UnitOfWork.Context);
                    return dtoCreated;
                }
                else
                {
                    CFGNEG cfg = SwSettingV1MappingHelper.MapSwSettingBaseInfoV1ToCFGNEG(dto, keySinfo.IDN, UnitOfWork.Context);
                    cfg = CFGNEGDB.Create(cfg, UnitOfWork);
                    SwSettingV1 dtoCreated = SwSettingV1MappingHelper.MapSwSettingV1(cfg, UnitOfWork.Context);
                    return dtoCreated;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwSettingV1 Update(SwSettingV1 item)
        {
            try
            {
                SwSettingV1 dtoUpdated = null;
                string key = "";

                if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(item.Key))
                {
                    M_SCFG mscfg = SwSettingV1MappingHelper.MapSwSettingV1ToM_SCFG(item, UnitOfWork.Context);

                    mscfg = M_SCFGDB.Update(mscfg, UnitOfWork);

                    if (mscfg == null)
                        return null;
                    key = mscfg.GetId(UnitOfWork.Encryptor);
                }
                else
                {
                    CFGNEG cfg = SwSettingV1MappingHelper.MapSwSettingV1ToCFGNEG(item, UnitOfWork.Context);

                    cfg = CFGNEGDB.Update(cfg, UnitOfWork);

                    if (cfg == null)
                        return null;
                    key = cfg.GetId(UnitOfWork.Encryptor);
                }
                dtoUpdated = Load(key);
                return dtoUpdated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwSettingV1 CreateOrUpdate(SwSettingV1 item)
        {
            try
            {
                SwSettingV1 updatedItem = null;

                UnitOfWork.Transactional(inTransaction =>
                {
                    updatedItem = Update(item);
                    
                    if (updatedItem == null)
                    {
                        updatedItem = Create(item);
                    }
                });

                return updatedItem;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string companyId, string param)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);

                M_SCFGKEY key = new M_SCFGKEY()
                {
                    IDN = keySinfo.IDN,
                    PARAM = param
                };

                if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(param))
                {
                    return M_SCFGDB.Delete(key, UnitOfWork);
                }
                else
                {
                    return CFGNEGDB.Delete(key, UnitOfWork);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwSettingV1> SearchByParams(string companyId, string param)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);

                var swSettings = new List<SwSettingV1>();

                if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(param))
                {
                    List<M_SCFG> mscfgItems = M_SCFGDB.Search(keySinfo?.IDN, new TrnStringArrayFilter(param), 0, UnitOfWork);
                    if (mscfgItems == null)
                        return null;

                    foreach (var mscfg in mscfgItems)
                        swSettings.Add(SwSettingV1MappingHelper.MapSwSettingV1(mscfg, UnitOfWork.Context));
                }
                else
                {
                    List<CFGNEG> cfgItems = CFGNEGDB.Search(keySinfo?.IDN, new TrnStringArrayFilter(param), 0, UnitOfWork);
                    if (cfgItems == null)
                        return null;

                    foreach (var cfg in cfgItems)
                        swSettings.Add(SwSettingV1MappingHelper.MapSwSettingV1(cfg, UnitOfWork.Context));
                }
                return swSettings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<SwSettingBaseInfoV1> Search(string companyId, TrnStringArrayFilter parameters)
        {
            try
            {
                TrnStringArrayFilter cfgnegFilter = new TrnStringArrayFilter() { Mode = TrnFilterMode.Equal, Value = new List<string>() };
                TrnStringArrayFilter mscfgFilter = new TrnStringArrayFilter() { Mode = TrnFilterMode.Equal, Value = new List<string>() };

                foreach (var item in parameters.Value)
                {
                    if (MdmSwSettingConstants.MdmConfigurationCodes.Contains(item))
                    {
                        mscfgFilter.Value.Add(item);
                    }
                    else
                    {
                        cfgnegFilter.Value.Add(item);
                    }
                }

                var swSettings = new List<SwSettingBaseInfoV1>();

                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
                if (cfgnegFilter.IsValid)
                {
                    List<CFGNEG> cfgnegItems = CFGNEGDB.Search(keySinfo.IDN, cfgnegFilter, 0, UnitOfWork);
                    if (cfgnegItems != null)
                    {
                        foreach (var cfgneg in cfgnegItems)
                            swSettings.Add(SwSettingV1MappingHelper.MapSwSettingV1(cfgneg, UnitOfWork.Context));
                    }
                }

                if (mscfgFilter.IsValid)
                {
                    List<M_SCFG> mscfgItems = M_SCFGDB.Search(keySinfo.IDN, mscfgFilter, 0, UnitOfWork);
                    if (mscfgItems != null)
                    {
                        foreach (var mscfg in mscfgItems)
                            swSettings.Add(SwSettingV1MappingHelper.MapSwSettingV1(mscfg, UnitOfWork.Context));
                    }
                }

                return swSettings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DefaultWorkOrderCommandSettingsV1 SearchForCompanyDefaultWorkOrderCommandSettings(string companyId, bool useHardcodedSettings = false)
        {
            try
            {
                SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);

                if (!keySinfo.IsValid())
                    throw new TrnDataInvalidKeyException(UnitOfWork.Resources, keySinfo);

                var woCmdSettings = new DefaultWorkOrderCommandSettingsV1();

                if (useHardcodedSettings)
                {
                    Func<DateTime> buildDefaultBillingStartDate = () =>
                    {
                        DateTime today = DateTime.Today;
                        return new DateTime(today.Year, today.Month, 1);
                    };

                    switch (keySinfo.IDN)
                    {
                        case IdnVEK:
                            {
                                woCmdSettings.CompanyCode = "VEK";
                                woCmdSettings.GeographicalAreaCode = "VEK001";
                                woCmdSettings.BidirectionalSupplyTariffCode = "EDYB3FM";
                                woCmdSettings.UnidirectionalSupplyTariffCode = "EDYM3FM";
                                woCmdSettings.CalendarCode = "it_cal";
                                woCmdSettings.PegiCode = "ND";
                                woCmdSettings.MonoPhaseDeviceEngagedPower = 10000;
                                woCmdSettings.MonoPhaseDeviceAvailablePower = 11000;
                                woCmdSettings.BidirectionalSupply = true;
                                woCmdSettings.BillingStartDate = buildDefaultBillingStartDate();
                                woCmdSettings.DeviceDisplayCode = "EDY2GB_1";
                                woCmdSettings.DeviceDisplayCustomerCode = "No Customer";
                                woCmdSettings.DeviceDisplayCustomMessage1 = "No Msg 1";
                                woCmdSettings.DeviceDisplayCustomMessage2 = "No Msg 2";
                                woCmdSettings.DeviceDisplayCustomMessage3 = "No Msg 3";
                                woCmdSettings.DeviceDisplayCustomMessage4 = "No Msg 4";
                                woCmdSettings.DeviceDisplayCustomMessage5 = "No Msg 5";
                                woCmdSettings.DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization;
                                woCmdSettings.DeviceDisplaySupplyContractStartDate = null;
                                woCmdSettings.DeviceDisplayTraderDescription = "No Name";
                                woCmdSettings.DeviceDisplayTraderPhoneNumber = "No Phone";
                                woCmdSettings.DisconnectableSupply = true;
                                woCmdSettings.LoadProfileSamplingFrequency = 15;
                                woCmdSettings.PrimaryElementRatioTransformer = 125;
                                woCmdSettings.SecondaryElementRatioTransformer = 5;
                                woCmdSettings.ReadingDay = 31;
                                woCmdSettings.ReadingMonth = 1;
                                woCmdSettings.ReadingRecurrence = 1;
                                woCmdSettings.ReductionFactor = 100;
                                woCmdSettings.SemiDirectDeviceAvailablePower = 655000;
                                woCmdSettings.SemiDirectDeviceEngagedPower = 500000;
                                woCmdSettings.SupplyEndDate = new DateTime(2099, 12, 31);
                                woCmdSettings.SupplyStartDate = new DateTime(2001, 1, 1);
                                woCmdSettings.ThreePhaseDeviceAvailablePower = 33000;
                                woCmdSettings.ThreePhaseDeviceEngagedPower = 30000;
                                woCmdSettings.Tsen = 1;
                                woCmdSettings.BillingPeriodicity = 1;
                                woCmdSettings.EnabledCategoriesForCompanyCode = new List<MdmCommandCategory>() { MdmCommandCategory.HesInventoryManagement };
                                woCmdSettings.TechnologyCode = "ST";
                            }
                            break;

                        case IdnSIT:
                            {
                                woCmdSettings.CompanyCode = "SIT";
                                woCmdSettings.GeographicalAreaCode = "SIT001";
                                woCmdSettings.BidirectionalSupplyTariffCode = "EDYB3FM";
                                woCmdSettings.UnidirectionalSupplyTariffCode = "EDYM3FM";
                                woCmdSettings.CalendarCode = "it_cal";
                                woCmdSettings.PegiCode = "ND";
                                woCmdSettings.MonoPhaseDeviceEngagedPower = 10000;
                                woCmdSettings.MonoPhaseDeviceAvailablePower = 11000;
                                woCmdSettings.BidirectionalSupply = true;
                                woCmdSettings.BillingStartDate = buildDefaultBillingStartDate();
                                woCmdSettings.DeviceDisplayCode = "EDY2GB_1";
                                woCmdSettings.DeviceDisplayCustomerCode = "No Customer";
                                woCmdSettings.DeviceDisplayCustomMessage1 = "No Msg 1";
                                woCmdSettings.DeviceDisplayCustomMessage2 = "No Msg 2";
                                woCmdSettings.DeviceDisplayCustomMessage3 = "No Msg 3";
                                woCmdSettings.DeviceDisplayCustomMessage4 = "No Msg 4";
                                woCmdSettings.DeviceDisplayCustomMessage5 = "No Msg 5";
                                woCmdSettings.DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization;
                                woCmdSettings.DeviceDisplaySupplyContractStartDate = null;
                                woCmdSettings.DeviceDisplayTraderDescription = "No Name";
                                woCmdSettings.DeviceDisplayTraderPhoneNumber = "No Phone";
                                woCmdSettings.DisconnectableSupply = true;
                                woCmdSettings.LoadProfileSamplingFrequency = 15;
                                woCmdSettings.PrimaryElementRatioTransformer = 125;
                                woCmdSettings.SecondaryElementRatioTransformer = 5;
                                woCmdSettings.ReadingDay = 31;
                                woCmdSettings.ReadingMonth = 1;
                                woCmdSettings.ReadingRecurrence = 1;
                                woCmdSettings.ReductionFactor = 100;
                                woCmdSettings.SemiDirectDeviceAvailablePower = 655000;
                                woCmdSettings.SemiDirectDeviceEngagedPower = 500000;
                                woCmdSettings.SupplyEndDate = new DateTime(2099, 12, 31);
                                woCmdSettings.SupplyStartDate = new DateTime(2001, 1, 1);
                                woCmdSettings.ThreePhaseDeviceAvailablePower = 33000;
                                woCmdSettings.ThreePhaseDeviceEngagedPower = 30000;
                                woCmdSettings.Tsen = 1;
                                woCmdSettings.BillingPeriodicity = 1;
                                woCmdSettings.EnabledCategoriesForCompanyCode = new List<MdmCommandCategory>() { MdmCommandCategory.HesInventoryManagement };
                                woCmdSettings.TechnologyCode = "ST";
                            }
                            break;

                        case IdnMGS:
                            {
                                woCmdSettings.CompanyCode = "MGS";
                                woCmdSettings.GeographicalAreaCode = "MGS001";
                                woCmdSettings.BidirectionalSupplyTariffCode = "EDYB3FM";
                                woCmdSettings.UnidirectionalSupplyTariffCode = "EDYM3FM";
                                woCmdSettings.CalendarCode = "it_cal";
                                woCmdSettings.PegiCode = "ND";
                                woCmdSettings.MonoPhaseDeviceEngagedPower = 10000;
                                woCmdSettings.MonoPhaseDeviceAvailablePower = 11000;
                                woCmdSettings.BidirectionalSupply = true;
                                woCmdSettings.BillingStartDate = buildDefaultBillingStartDate();
                                woCmdSettings.DeviceDisplayCode = "EDY2GB_1";
                                woCmdSettings.DeviceDisplayCustomerCode = "No Customer";
                                woCmdSettings.DeviceDisplayCustomMessage1 = "No Msg 1";
                                woCmdSettings.DeviceDisplayCustomMessage2 = "No Msg 2";
                                woCmdSettings.DeviceDisplayCustomMessage3 = "No Msg 3";
                                woCmdSettings.DeviceDisplayCustomMessage4 = "No Msg 4";
                                woCmdSettings.DeviceDisplayCustomMessage5 = "No Msg 5";
                                woCmdSettings.DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization;
                                woCmdSettings.DeviceDisplaySupplyContractStartDate = null;
                                woCmdSettings.DeviceDisplayTraderDescription = "No Name";
                                woCmdSettings.DeviceDisplayTraderPhoneNumber = "No Phone";
                                woCmdSettings.DisconnectableSupply = true;
                                woCmdSettings.LoadProfileSamplingFrequency = 15;
                                woCmdSettings.PrimaryElementRatioTransformer = 125;
                                woCmdSettings.SecondaryElementRatioTransformer = 5;
                                woCmdSettings.ReadingDay = 31;
                                woCmdSettings.ReadingMonth = 1;
                                woCmdSettings.ReadingRecurrence = 1;
                                woCmdSettings.ReductionFactor = 100;
                                woCmdSettings.SemiDirectDeviceAvailablePower = 655000;
                                woCmdSettings.SemiDirectDeviceEngagedPower = 500000;
                                woCmdSettings.SupplyEndDate = new DateTime(2099, 12, 31);
                                woCmdSettings.SupplyStartDate = new DateTime(2001, 1, 1);
                                woCmdSettings.ThreePhaseDeviceAvailablePower = 33000;
                                woCmdSettings.ThreePhaseDeviceEngagedPower = 30000;
                                woCmdSettings.Tsen = 1;
                                woCmdSettings.BillingPeriodicity = 1;
                                woCmdSettings.EnabledCategoriesForCompanyCode = new List<MdmCommandCategory>() { MdmCommandCategory.HesInventoryManagement };
                                woCmdSettings.TechnologyCode = "ST";
                            }
                            break;

                        case IdnMegareti:
                            {
                                woCmdSettings.CompanyCode = "VERONA";
                                woCmdSettings.GeographicalAreaCode = "VERONA";
                                woCmdSettings.UnidirectionalSupplyTariffCode = "PT_TRI";
                                woCmdSettings.BidirectionalSupplyTariffCode = "PT_TRI";
                                woCmdSettings.CalendarCode = "ita_vr";
                                woCmdSettings.PegiCode = "0";
                                woCmdSettings.MonoPhaseDeviceEngagedPower = 6000;
                                woCmdSettings.MonoPhaseDeviceAvailablePower = 6600;
                                woCmdSettings.BidirectionalSupply = false;
                                woCmdSettings.BillingStartDate = buildDefaultBillingStartDate();
                                woCmdSettings.DeviceDisplayCode = "2G_MO_1";
                                woCmdSettings.DeviceDisplayCustomerCode = "No Customer";
                                woCmdSettings.DeviceDisplayCustomMessage1 = "No Msg 1";
                                woCmdSettings.DeviceDisplayCustomMessage2 = "No Msg 2";
                                woCmdSettings.DeviceDisplayCustomMessage3 = "No Msg 3";
                                woCmdSettings.DeviceDisplayCustomMessage4 = "No Msg 4";
                                woCmdSettings.DeviceDisplayCustomMessage5 = "No Msg 5";
                                woCmdSettings.DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization;
                                woCmdSettings.DeviceDisplaySupplyContractStartDate = null;
                                woCmdSettings.DeviceDisplayTraderDescription = "No Name";
                                woCmdSettings.DeviceDisplayTraderPhoneNumber = "No Phone";
                                woCmdSettings.DisconnectableSupply = true;
                                woCmdSettings.LoadProfileSamplingFrequency = 15;
                                woCmdSettings.PrimaryElementRatioTransformer = 125;
                                woCmdSettings.SecondaryElementRatioTransformer = 5;
                                woCmdSettings.ReadingDay = 31;
                                woCmdSettings.ReadingMonth = 1;
                                woCmdSettings.ReadingRecurrence = 1;
                                woCmdSettings.ReductionFactor = 100;
                                woCmdSettings.SemiDirectDeviceAvailablePower = 655000;
                                woCmdSettings.SemiDirectDeviceEngagedPower = 500000;
                                woCmdSettings.SupplyEndDate = new DateTime(2099, 12, 31);
                                woCmdSettings.SupplyStartDate = new DateTime(2001, 1, 1);
                                woCmdSettings.ThreePhaseDeviceAvailablePower = 33000;
                                woCmdSettings.ThreePhaseDeviceEngagedPower = 30000;
                                woCmdSettings.Tsen = 1;
                                woCmdSettings.BillingPeriodicity = 1;
                                woCmdSettings.EnabledCategoriesForCompanyCode = new List<MdmCommandCategory>() { MdmCommandCategory.HesInventoryManagement, MdmCommandCategory.MeasurementReprogramming, MdmCommandCategory.CustomerManagementOrder, MdmCommandCategory.DataReading, MdmCommandCategory.NetworkInventoryManagement, MdmCommandCategory.QualityOfService };
                                woCmdSettings.TechnologyCode = "ST";
                            }
                            break;

                        default:
                        case IdnEdyna:
                            {
                                woCmdSettings.CompanyCode = "edyna";
                                woCmdSettings.GeographicalAreaCode = "21008OLT";
                                woCmdSettings.BidirectionalSupplyTariffCode = "EDYB3FM";
                                woCmdSettings.UnidirectionalSupplyTariffCode = "EDYM3FM";
                                woCmdSettings.CalendarCode = "it_cal";
                                woCmdSettings.PegiCode = "ND";
                                woCmdSettings.MonoPhaseDeviceEngagedPower = 10000;
                                woCmdSettings.MonoPhaseDeviceAvailablePower = 11000;
                                woCmdSettings.BidirectionalSupply = true;
                                woCmdSettings.BillingStartDate = buildDefaultBillingStartDate();
                                woCmdSettings.DeviceDisplayCode = "EDY2GB_1";
                                woCmdSettings.DeviceDisplayCustomerCode = "No Customer";
                                woCmdSettings.DeviceDisplayCustomMessage1 = "No Msg 1";
                                woCmdSettings.DeviceDisplayCustomMessage2 = "No Msg 2";
                                woCmdSettings.DeviceDisplayCustomMessage3 = "No Msg 3";
                                woCmdSettings.DeviceDisplayCustomMessage4 = "No Msg 4";
                                woCmdSettings.DeviceDisplayCustomMessage5 = "No Msg 5";
                                woCmdSettings.DeviceDisplayMessageMode = MdmDeviceDisplayMessageMode.Visualization;
                                woCmdSettings.DeviceDisplaySupplyContractStartDate = null;
                                woCmdSettings.DeviceDisplayTraderDescription = "No Name";
                                woCmdSettings.DeviceDisplayTraderPhoneNumber = "No Phone";
                                woCmdSettings.DisconnectableSupply = true;
                                woCmdSettings.LoadProfileSamplingFrequency = 15;
                                woCmdSettings.PrimaryElementRatioTransformer = 125;
                                woCmdSettings.SecondaryElementRatioTransformer = 5;
                                woCmdSettings.ReadingDay = 31;
                                woCmdSettings.ReadingMonth = 1;
                                woCmdSettings.ReadingRecurrence = 1;
                                woCmdSettings.ReductionFactor = 100;
                                woCmdSettings.SemiDirectDeviceAvailablePower = 655000;
                                woCmdSettings.SemiDirectDeviceEngagedPower = 500000;
                                woCmdSettings.SupplyEndDate = new DateTime(2099, 12, 31);
                                woCmdSettings.SupplyStartDate = new DateTime(2001, 1, 1);
                                woCmdSettings.ThreePhaseDeviceAvailablePower = 33000;
                                woCmdSettings.ThreePhaseDeviceEngagedPower = 30000;
                                woCmdSettings.Tsen = 1;
                                woCmdSettings.EnabledCategoriesForCompanyCode = new List<MdmCommandCategory>() { MdmCommandCategory.HesInventoryManagement };
                                woCmdSettings.TechnologyCode = "ST";
                            }
                            break;
                    }
                }
                else
                {
                    var cfgnegItems = CFGNEGDB.Search(keySinfo.IDN, new TrnStringArrayFilter(MdmSwSettingConstants.WorkOrderCodes.ToArray()), 0, UnitOfWork);
                    woCmdSettings = SwSettingV1MappingHelper.MapDefaultWorkOrderCommandSettingsV1(cfgnegItems, UnitOfWork.Context);
                }

                return woCmdSettings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DefaultWorkOrderCommandSettingsV1 Create(string companyId, DefaultWorkOrderCommandSettingsV1 dto)
        {
            try
            {
                var cfgnegItems = SwSettingV1MappingHelper.MapDefaultWorkOrderCommandSettingsToCFGNEGV1(companyId, dto, UnitOfWork.Context);

                UnitOfWork.Transactional(inTransaction =>
                {
                    CFGNEGDB.BulkDelete(new TrnModelKeyArrayFilter<M_SCFGKEY>(cfgnegItems, UnitOfWork.Encryptor), UnitOfWork);
                    CFGNEGDB.BulkCreate(cfgnegItems, UnitOfWork);
                });
                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}