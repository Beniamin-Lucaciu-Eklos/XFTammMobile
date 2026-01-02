using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive
{
    public partial class MassiveWorkOrderV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IMassiveWorkOrderV1Repository
    {
        public InternalMassiveWorkOrderV1 Load(string id)
        {
            try
            {
                InternalMassiveWorkOrderV1 item = null;

                M_CAMKEY key = TrnModelKey.FromId<M_CAMKEY>(id, UnitOfWork.Encryptor);

                M_CAM mcam = M_CAMDB.Load(key, UnitOfWork);

                if (mcam != null)
                    item = MassiveWorkOrderV1MappingHelper.MapInternalMassiveWorkOrderV1(mcam, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        } 

        public InternalMassiveWorkOrderExtendedV1 LoadForExtended(string id)
        {
            try
            {
                InternalMassiveWorkOrderExtendedV1 item = null;

                M_CAMKEY key = TrnModelKey.FromId<M_CAMKEY>(id, UnitOfWork.Encryptor);

                M_CAMEx camEx = M_CAMDB.LoadForExtended(key, UnitOfWork);

                if (camEx != null)
                    item = MassiveWorkOrderV1MappingHelper.MapInternalMassiveWorkOrderV1(camEx, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalMassiveWorkOrderV1> Search(InternalMassiveWorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new InternalMassiveWorkOrderV1Filters();

                var items = new List<InternalMassiveWorkOrderV1>();

                var key = new TrnModelKeyArrayFilter<M_CAMKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnEnumArrayFilter<MdmInternalWorkOrderCode> filterCode = filters.Code.ConvertToInternalWorkOrderCode();

                List<M_CAM> mcamItems = M_CAMDB.Search(key, filters.ExternalId, filters.LinkedId, filters.Service, filters.ExecutionMode, filterCode, filters.ErpCode, filters.StartDate, filters.EndDate, keySinfo, filters.Status, settings.MaxItems, UnitOfWork);

                foreach (var mcam in mcamItems)
                    items.Add(MassiveWorkOrderV1MappingHelper.MapInternalMassiveWorkOrderV1(mcam, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalMassiveWorkOrderExtendedV1> SearchForExtended(MassiveWorkOrderV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new MassiveWorkOrderV1Filters();

                var items = new List<InternalMassiveWorkOrderExtendedV1>();

                var key = new TrnModelKeyArrayFilter<M_CAMKEY>(filters.Id, UnitOfWork.Encryptor);
                var keySinfo = new TrnModelKeyArrayFilter<SINFOKEY>(filters.CompanyId, UnitOfWork.Encryptor);

                TrnEnumArrayFilter<MdmInternalWorkOrderCode> filterCode = filters.Code.ConvertToInternalWorkOrderCode();

                List<M_CAMEx> camExItems = M_CAMDB.SearchForExtended(key, filters.ExternalId, filters.LinkedId, filters.Service, filters.ExecutionMode, filterCode, filters.StartDate, filters.EndDate, filters.OperatorDescription, filters.EndedWorkOrdersPercentage, filters.CompletedWorkOrdersPercentage, filters.FailedWorkOrdersPercentage, filters.WorkOrderDeviceSerialNumber, filters.WorkOrderSupplyPointCode, filters.WorkOrderRequestId, filters.WorkOrderExternalId, filters.WorkOrderExternalActivityCode, keySinfo, filters.CompanyDescription, filters.Status, settings.MaxItems, UnitOfWork);

                foreach (var camEx in camExItems)
                    items.Add(MassiveWorkOrderV1MappingHelper.MapInternalMassiveWorkOrderV1(camEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalMassiveWorkOrderV1 Create(InternalMassiveWorkOrderV1 dto)
        {
            try
            {
                M_CAM cam = MassiveWorkOrderV1MappingHelper.MapInternalMassiveWorkOrderV1(dto, UnitOfWork.Context);

                cam = M_CAMDB.Create(cam, UnitOfWork);

                var dtoCreated = MassiveWorkOrderV1MappingHelper.MapInternalMassiveWorkOrderV1(cam, UnitOfWork.Context);

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ComputeAndUpdateStatistics(string id)
        {
            try
            {
                M_CAMKEY key = TrnModelKey.FromId<M_CAMKEY>(id, UnitOfWork.Context.Encryptor);

                int affectedItems = M_CAMDB.ComputeAndUpdateStatistics(key, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalMassiveWorkOrderV1> MarkInProgressItems(string marker, DateTime creationThreshold, TrnSearchSettingsV1 settings)
        {
            try
            {
                var items = new List<InternalMassiveWorkOrderV1>();

                List<M_CAM> camItems = M_CAMDB.MarkInProgressItemsForProcessing(marker, creationThreshold, settings.MaxItems, UnitOfWork);

                foreach (M_CAM cam in camItems)
                    items.Add(MassiveWorkOrderV1MappingHelper.MapInternalMassiveWorkOrderV1(cam, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UpdateStatusInfo(string id, MdmMassiveWorkOrderStatus status, DateTime? endDate, string operatorDescription)
        {
            try
            {
                M_CAMKEY key = TrnModelKey.FromId<M_CAMKEY>(id, UnitOfWork.Encryptor);

                var affectedItems = M_CAMDB.UpdateStatusInfo(key, status, endDate, DateTime.Now, operatorDescription, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Remove for items with mark older than the cleanupMarker . Do not calling Update and do not re-load item from DataBase to be as fast as possible.
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int UnmarkForCleanup(string cleanupMarker)
        {
            try
            {
                int affectedItems = M_CAMDB.UnmarkForCleanup(cleanupMarker, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        /// <summary>
        /// Remove processing mark. Do not calling Update and do not re-load item from DataBase to be as fast as possible.
        /// </summary>
        /// <returns>Number of affected items</returns>
        public int Unmark(List<string> markers)
        {
            try
            {
                int affectedItems = M_CAMDB.Unmark(markers, UnitOfWork);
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