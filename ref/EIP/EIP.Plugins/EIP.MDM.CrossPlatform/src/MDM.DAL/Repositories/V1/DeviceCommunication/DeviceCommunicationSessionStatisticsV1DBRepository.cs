using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public class DeviceCommunicationSessionStatisticsV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceCommunicationSessionStatisticsV1Repository
    {
        public DeviceCommunicationSessionStatisticsV1 Load(string id)
        {
            try
            {
                DeviceCommunicationSessionStatisticsV1 item = null;

                M_ICOMDKEY key = TrnModelKey.FromId<M_ICOMDKEY>(id, UnitOfWork.Encryptor);

                M_ICOMDEx micomdEx = M_ICOMDDB.LoadforExtended(key, UnitOfWork);

                if (micomdEx != null)
                    item = DeviceCommunicationSessionStatisticsV1MappingHelper.MapDeviceCommunicationSessionStatisticsV1(micomdEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceCommunicationSessionStatisticsExtendedV1 LoadForExtended(string id)
        {
            try
            {
                DeviceCommunicationSessionStatisticsExtendedV1 item = null;

                M_ICOMDKEY key = TrnModelKey.FromId<M_ICOMDKEY>(id, UnitOfWork.Encryptor);

                M_ICOMDExEx micomdExEx = M_ICOMDDB.LoadforExtendedExtended(key, UnitOfWork);

                if (micomdExEx != null)
                    item = DeviceCommunicationSessionStatisticsV1MappingHelper.MapDeviceCommunicationSessionStatisticsExtendedV1(micomdExEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceCommunicationTestV1 LoadTest(string id)
        {
            try
            {
                DeviceCommunicationTestV1 item = null;

                M_COMDTKEY key = TrnModelKey.FromId<M_COMDTKEY>(id, UnitOfWork.Encryptor);

                M_COMDTEx mcomdt = M_COMDTDB.LoadForExtended(key, UnitOfWork);

                if (mcomdt != null)
                    item = DeviceCommunicationSessionStatisticsV1MappingHelper.MapDeviceCommunicationTestV1(mcomdt, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DeviceCommunicationSessionStatisticsV1> Search(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new DeviceCommunicationSessionStatisticsV1Filters();

                var items = new List<DeviceCommunicationSessionStatisticsV1>();

                var keyMicomd = new TrnModelKeyArrayFilter<M_ICOMDKEY>(filters.Id, UnitOfWork.Encryptor);
                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.DeviceId, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<M_ICOMDEx> micomdExList = M_ICOMDDB.SearchforExtended(keyMicomd, filters.Source, filters.Date, filters.Result, filters.FailReason, filters.Mode, filters.LastHesStrategyStep, keySinfo, filters.CompanyDescription, keyMse, filters.DeviceService, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.DeviceSizeClass), filters.DeviceStatus, settings.MaxItems, UnitOfWork);

                foreach (var micomdEx in micomdExList)
                    items.Add(DeviceCommunicationSessionStatisticsV1MappingHelper.MapDeviceCommunicationSessionStatisticsV1(micomdEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DeviceCommunicationSessionStatisticsExtendedV1> SearchForExtended(DeviceCommunicationSessionStatisticsV1Constraints constraints, DeviceCommunicationSessionStatisticsExtendedV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new DeviceCommunicationSessionStatisticsExtendedV1Filters();

                var items = new List<DeviceCommunicationSessionStatisticsExtendedV1>();

                var keyMicomd = new TrnModelKeyArrayFilter<M_ICOMDKEY>(filters.Id, UnitOfWork.Encryptor);
                var keyMse = new TrnModelKeyArrayFilter<MSEKEY>(filters.DeviceId, UnitOfWork.Encryptor);
                var keyUte = new TrnModelKeyArrayFilter<UTEKEY>(filters.SupplyPointId, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnModelKeyArrayFilter<UFIKEY> keyUfi = null;
                TrnModelKeyArrayFilter<UTUKEY> keyUtu = null;
                if (filters.CustomerId.IsApplicable())
                {
                    string code = TrnModelKey.ExtractCode(filters.CustomerId.Value, UnitOfWork.Encryptor);
                    if (code == UFIKEY.Code)
                        keyUfi = new TrnModelKeyArrayFilter<UFIKEY>(filters.CustomerId, UnitOfWork.Encryptor);
                    else if (code == UTUKEY.Code)
                        keyUtu = new TrnModelKeyArrayFilter<UTUKEY>(filters.CustomerId, UnitOfWork.Encryptor);
                }

                List<M_ICOMDExEx> micomdExExList = M_ICOMDDB.SearchforExtendedExtended(keyMicomd, filters.Source, filters.Date, filters.Result, filters.FailReason, filters.Mode, filters.LastHesStrategyStep, keySinfo, filters.CompanyDescription, keyMse, filters.DeviceService, filters.DeviceSerialNumber, filters.DeviceBrand, filters.DeviceModel, WarehouseMeterV1MappingHelper.MapExternalMeterSizeClassToMeterSizeClass(filters.DeviceSizeClass), filters.DeviceStatus, keyUte, filters.SupplyPointCode, keyUfi, keyUtu, filters.CustomerCode, filters.CustomerDescription, settings.MaxItems, UnitOfWork);

                foreach (var micomdExEx in micomdExExList)
                    items.Add(DeviceCommunicationSessionStatisticsV1MappingHelper.MapDeviceCommunicationSessionStatisticsExtendedV1(micomdExEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DeviceCommunicationTestV1> SearchForTests(DeviceCommunicationSessionStatisticsTestV1Constraints constraints, DeviceCommunicationTestV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new DeviceCommunicationTestV1Filters();

                var items = new List<DeviceCommunicationTestV1>();

                var keyMcomdt = new TrnModelKeyArrayFilter<M_COMDTKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                List<M_COMDTEx> mcomdtList = M_COMDTDB.SearchForExtended(keyMcomdt, keySinfo, filters.RemoteReadingId, filters.Status, filters.DeviceCommunicationInfoFailReason, filters.Source, filters.Date, settings.MaxItems, UnitOfWork);

                foreach (var mcomdt in mcomdtList)
                    items.Add(DeviceCommunicationSessionStatisticsV1MappingHelper.MapDeviceCommunicationTestV1(mcomdt, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public DeviceCommunicationTestV1 Create(InternalDeviceCommunicationTestV1 communicationTest)
        {
            try
            {
                M_COMDT mcomdt = DeviceCommunicationSessionStatisticsV1MappingHelper.MapInternalDeviceCommunicationTestV1(communicationTest, UnitOfWork.Context);

                mcomdt = M_COMDTDB.Create(mcomdt, UnitOfWork);

                // Load extended info to be returned
                M_COMDTEx mcomdtEx = M_COMDTDB.LoadForExtended(mcomdt, UnitOfWork);

                DeviceCommunicationTestV1 item = DeviceCommunicationSessionStatisticsV1MappingHelper.MapDeviceCommunicationTestV1(mcomdtEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateCommunicationTestByCommunicationInfo(string hesTicket, MdmDeviceCommunicationTestStatus requestedStatus, DateTime receivingDate, IDeviceCommunicationSessionStatisticsInfoRawDataV1 communicationInfo)
        {
            try
            {
                M_COMDT_UPDATE mcomdtUpdate = DeviceCommunicationSessionStatisticsRawDataV1MappingHelper.MapToM_COMDT_UPDATE(requestedStatus, receivingDate, communicationInfo, UnitOfWork.Context);

                int affectedRowsCount = M_COMDTDB.UpdateByCommunicationInfo(hesTicket, mcomdtUpdate, UnitOfWork);

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkAsFailedPendingCommunicationTests(uint pendingDaysThreshold, int maxItems)
        {
            try
            {
                int affectedRowsCount = M_COMDTDB.MarkAsFailedPendingCommunicationTests(pendingDaysThreshold, maxItems, UnitOfWork);

                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}