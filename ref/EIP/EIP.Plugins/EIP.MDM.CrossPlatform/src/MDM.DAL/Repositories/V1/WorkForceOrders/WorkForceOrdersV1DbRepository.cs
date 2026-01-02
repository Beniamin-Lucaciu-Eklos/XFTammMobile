using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Security;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders
{
    public class WorkForceOrdersV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IWorkForceOrdersV1Repository
    {
        public InternalWorkForceOrderExtendedV1 LoadForExtended(string id)
        {
            try
            {
                M_WFOKEY keyMWfo = TrnModelKey.FromId<M_WFOKEY>(id, UnitOfWork.Encryptor);
                M_WFO_M_CMD_Ex wfoCmdEx = M_WFODB.LoadForExtended(keyMWfo, UnitOfWork);

                InternalWorkForceOrderExtendedV1 item = null;

                if (wfoCmdEx != null)
                {
                    item = WorkForceOrdersV1MappingHelper.MapWorkForceOrderExtendedV1(wfoCmdEx, UnitOfWork.Context);
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalWorkForceOrderV1 Load(string id)
        {
            try
            {
                var keyFilter = new TrnModelKeyArrayFilter<M_WFOKEY>(id, UnitOfWork.Encryptor);

                List<M_WFOEx> wfoExItems = M_WFODB.Search(keyFilter, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, 0, UnitOfWork);

                InternalWorkForceOrderV1 item = null;

                if (wfoExItems != null && wfoExItems.Count == 1)
                {
                    item = WorkForceOrdersV1MappingHelper.MapWorkForceOrderV1(wfoExItems.First(), UnitOfWork.Context);
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalWorkForceOrderV1> Search(WorkForceOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new WorkForceOrderV1Filters();

                List<InternalWorkForceOrderV1> items = new List<InternalWorkForceOrderV1>();

                var key = new TrnModelKeyArrayFilter<M_WFOKEY>(filters.Id, UnitOfWork.Encryptor);

                TrnEnumArrayFilter<MdmInternalWorkOrderCode> filterCode = filters.Code.ConvertToInternalWorkOrderCode();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnModelKeyArrayFilter<OPEKEY> assignedOperatorKey = null;
                if (filters.WorkForceOperatorId.IsApplicable())
                {
                    assignedOperatorKey = new TrnModelKeyArrayFilter<OPEKEY>(filters.WorkForceOperatorId, UnitOfWork.Encryptor);
                }

                List<M_WFOEx> wfoExItems = M_WFODB.Search(key, filterCode, filters.SupplyPointCode, filters.DeviceSerialNumber, filters.Service, null, assignedOperatorKey, filters.Status, filters.WorkForceResult, filters.HesCommunicationResult, filters.CreationDate, null, null, null, filters.WorkForceExecutionDate, null, null, null, null, keySinfo, filters.ExternalId, settings.MaxItems, UnitOfWork);

                foreach (M_WFOEx wfoExItem in wfoExItems)
                {
                    items.Add(WorkForceOrdersV1MappingHelper.MapWorkForceOrderV1(wfoExItem, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
         
        public List<InternalWorkForceOrderExtendedV1> SearchForExtended(WorkForceOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new WorkForceOrderV1Filters();

                var items = new List<InternalWorkForceOrderExtendedV1>();

                var key = new TrnModelKeyArrayFilter<M_WFOKEY>(filters.Id, UnitOfWork.Encryptor);

                TrnEnumArrayFilter<MdmInternalWorkOrderCode> filterCode = filters.Code.ConvertToInternalWorkOrderCode();

                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnModelKeyArrayFilter<OPEKEY> assignedOperatorKey = null;
                if (filters.WorkForceOperatorId.IsApplicable())
                {
                    assignedOperatorKey = new TrnModelKeyArrayFilter<OPEKEY>(filters.WorkForceOperatorId, UnitOfWork.Encryptor);
                }

                var wfoExItems = M_WFODB.SearchForExtended(key, filterCode, filters.SupplyPointCode, filters.DeviceSerialNumber, filters.Service, null, assignedOperatorKey, filters.Status, filters.WorkForceResult, filters.HesCommunicationResult, filters.CreationDate, null, null, null, filters.WorkForceExecutionDate, null, null, null, null, keySinfo, filters.ExternalId, settings.MaxItems, UnitOfWork);

                foreach (var wfoExItem in wfoExItems)
                {
                    items.Add(WorkForceOrdersV1MappingHelper.MapWorkForceOrderExtendedV1(wfoExItem, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalWorkForceOrderV1 Update(InternalWorkForceOrderV1 dto)
        {
            try
            {
                M_WFO wfo = WorkForceOrdersV1MappingHelper.MapWorkForceOrderV1(dto, UnitOfWork.Context);

                wfo = M_WFODB.Update(wfo, UnitOfWork);

                WorkForceOrdersV1MappingHelper.FillWorkForceOrderV1(dto, wfo, UnitOfWork.Context);

                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalWorkForceOrderV1> Mark(string marker, TrnEnumArrayFilter<MdmWorkForceOrderStatus> status, TrnSearchSettingsV1 settings)
        {
            try
            {
                status = status ?? new TrnEnumArrayFilter<MdmWorkForceOrderStatus>();

                List<InternalWorkForceOrderV1> items = new List<InternalWorkForceOrderV1>();

                List<M_WFO> wfoItems = M_WFODB.Mark(marker, status, settings.MaxItems, UnitOfWork);

                foreach (M_WFO wfo in wfoItems)
                    items.Add(WorkForceOrdersV1MappingHelper.MapWorkForceOrderV1(wfo, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Unmark(List<string> markers)
        {
            try
            {
                int affectedItems = M_WFODB.Unmark(markers, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkForCleanup(string cleanupMarker)
        {
            try
            {
                int affectedItems = M_WFODB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalWorkForceOrderMainV1 BuildNewWorkForceOrderMainInfo(string companyId)
        {
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor);
            var newKey = M_WFODB.BuildNewKey(keySinfo.IDN, UnitOfWork);

            return new InternalWorkForceOrderMainV1
            {
                Id = newKey.GetId(UnitOfWork.Encryptor),
                CleanId = newKey.GetId(TrnUnsecureClearTextEncryptor.Instance),
                ExternalId = $"{newKey.IDN}{newKey.KWFO}",
            };
        }

        public InternalWorkForceOrderV1 Create(InternalWorkForceOrderV1 dto)
        {
            try
            {
                var wfo = WorkForceOrdersV1MappingHelper.MapWorkForceOrderV1(dto, UnitOfWork.Context);

                wfo = M_WFODB.Create(wfo, UnitOfWork);

                InternalWorkForceOrderV1 dtoCreated = WorkForceOrdersV1MappingHelper.MapWorkForceOrderV1(wfo, UnitOfWork.Context);

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string id)
        {
            try
            {
                M_WFOKEY keyMWfo = TrnModelKey.FromId<M_WFOKEY>(id, UnitOfWork.Encryptor);

                int affectedRows = M_WFODB.Delete(keyMWfo, UnitOfWork);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateStatusInfo(InternalWorkForceOrderStatusInfoV1 statusInfo)
        {
            try
            {
                M_WFOKEY key = TrnModelKey.FromId<M_WFOKEY>(statusInfo.Id, UnitOfWork.Encryptor);

                string fstd = WorkOrderV1MappingHelper.MapFailureInfo(statusInfo.FailureInfo);

                var affectedItems = M_WFODB.UpdateStatusInfo(key, statusInfo.Status, fstd, statusInfo.WorkForceResult, statusInfo.HesCommunicationResult, statusInfo.HandheldDownloadDate, statusInfo.WorkForceOutcomeDate, statusInfo.EndDate, DateTime.Now, statusInfo.WorkForceOperatorNote, statusInfo.OperatorDescription, statusInfo.HesCommunicationRequestDate, statusInfo.HesCommunicationOutcomeDate, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateExternalContent(string id, WorkForceOrderExternalContentV1 externalContent)
        {
            try
            {
                M_WFOKEY key = TrnModelKey.FromId<M_WFOKEY>(id, UnitOfWork.Encryptor);
                string dat = WorkForceOrdersV1MappingHelper.MapWorkForceOrderExternalContentV1(externalContent, UnitOfWork.Context);

                var affectedItems = M_WFODB.UpdateDat(key, dat, DateTime.Now, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}