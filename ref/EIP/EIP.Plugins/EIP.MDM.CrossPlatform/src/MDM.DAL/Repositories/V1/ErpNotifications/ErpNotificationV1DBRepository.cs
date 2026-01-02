using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ErpNotifications
{
    public class ErpNotificationV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IErpNotificationV1Repository
    {
        public InternalErpNotificationV1 Load(string id)
        {
            try
            {
                M_NTFEKEY keyMntfe = TrnModelKey.FromId<M_NTFEKEY>(id, UnitOfWork.Encryptor);
                var item = Load(keyMntfe);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private InternalErpNotificationV1 Load(M_NTFEKEY key)
        {
            try
            {
                M_NTFE mntfe = M_NTFEDB.Load(key, UnitOfWork);
                InternalErpNotificationV1 item = ErpNotificationV1MappingHelper.MapErpNotification(mntfe, UnitOfWork.Context);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CreateMissingRowsForRetiEnergiaCommissioning(List<string> companyIdItemsEnabledForRetiEnergia)
        {
            try
            {
                int createdRows = 0;

                if (companyIdItemsEnabledForRetiEnergia != null && companyIdItemsEnabledForRetiEnergia.Count > 0)
                {
                    List<string> companyInternalIdItems = GetCompanyInternalIdItems(companyIdItemsEnabledForRetiEnergia, UnitOfWork);

                    createdRows = M_NTFEDB.CreateMissingRowsForRetiEnergiaCommissioning(companyInternalIdItems, UnitOfWork);
                }

                return createdRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CreateMissingRowsForRetiEnergia2GEnabling(List<string> companyIdItemsEnabledForRetiEnergia)
        {
            try
            {
                int createdRows = 0;

                if (companyIdItemsEnabledForRetiEnergia != null && companyIdItemsEnabledForRetiEnergia.Count > 0)
                {
                    List<string> companyInternalIdItems = GetCompanyInternalIdItems(companyIdItemsEnabledForRetiEnergia, UnitOfWork);

                    createdRows = M_NTFEDB.CreateMissingRowsForRetiEnergia2GEnabling(companyInternalIdItems, UnitOfWork);
                }

                return createdRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int CreateMissingRowsForRetiEnergiaWorkOrdersPerformance(List<string> companyIdItemsEnabledForRetiEnergia)
        {
            try
            {
                int createdRows = 0;

                if (companyIdItemsEnabledForRetiEnergia != null && companyIdItemsEnabledForRetiEnergia.Count > 0)
                {
                    List<string> companyInternalIdItems = GetCompanyInternalIdItems(companyIdItemsEnabledForRetiEnergia, UnitOfWork);

                    createdRows = M_NTFEDB.CreateMissingRowsForRetiEnergiaWorkOrdersPerformance(companyInternalIdItems, UnitOfWork);
                }

                return createdRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int BulkUpdateForProcessedItems(List<InternalProcessedErpNotificationV1> processedErpNotifications)
        {
            try
            {
                var items = ErpNotificationV1MappingHelper.MapProcessedErpNotifications(processedErpNotifications, UnitOfWork.Context);

                var affectedItems = M_NTFEDB.BulkUpdateForProcessedItems(items, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int BulkUpdateForSentItems(List<InternalSentErpNotificationV1> sentErpNotifications)
        {
            try
            {
                var items = ErpNotificationV1MappingHelper.MapSentErpNotifications(sentErpNotifications, UnitOfWork.Context);

                var affectedItems = M_NTFEDB.BulkUpdateForSentItems(items, UnitOfWork);

                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalErpNotificationV1> MarkForNotification(List<string> companyIdItemsEnabledForRetiEnergia, string marker, TrnStringArrayFilter notificationType, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<InternalErpNotificationV1> items = new List<InternalErpNotificationV1>();

                if (companyIdItemsEnabledForRetiEnergia != null && companyIdItemsEnabledForRetiEnergia.Count > 0)
                {
                    List<string> companyInternalIdItems = GetCompanyInternalIdItems(companyIdItemsEnabledForRetiEnergia, UnitOfWork);

                    List<M_NTFE> mntfeItems = M_NTFEDB.MarkForNotification(companyInternalIdItems, marker, notificationType, settings.MaxItems, UnitOfWork);

                    foreach (M_NTFE mntfe in mntfeItems)
                        items.Add(ErpNotificationV1MappingHelper.MapErpNotification(mntfe, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalErpNotificationV1> MarkForProcessing(List<string> companyIdItemsEnabledForRetiEnergia, string marker, TrnStringArrayFilter notificationType, TrnSearchSettingsV1 settings)
        {
            try
            {
                List<InternalErpNotificationV1> items = new List<InternalErpNotificationV1>();

                if (companyIdItemsEnabledForRetiEnergia != null && companyIdItemsEnabledForRetiEnergia.Count > 0)
                {
                    List<string> companyInternalIdItems = GetCompanyInternalIdItems(companyIdItemsEnabledForRetiEnergia, UnitOfWork);

                    List<M_NTFE> mntfeItems = M_NTFEDB.MarkForProcessing(companyInternalIdItems, marker, notificationType, settings.MaxItems, UnitOfWork);

                    foreach (M_NTFE mntfe in mntfeItems)
                        items.Add(ErpNotificationV1MappingHelper.MapErpNotification(mntfe, UnitOfWork.Context));
                }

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
                int affectedItems = UnmarkItems(markers, M_NTFEDB.Unmark);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int UnmarkForCleanup(string cleanupMarker, TrnStringArrayFilter code)
        {
            try
            {
                int affectedItems = M_NTFEDB.UnmarkForCleanup(cleanupMarker, code, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public ErpNotificationMainInfoV1 Create(ErpNotificationRequestV1 dto)
        {
            try
            {
                M_NTFE mntfe = ErpNotificationV1MappingHelper.MapErpNotification(dto, UnitOfWork.Context);

                mntfe = M_NTFEDB.Create(mntfe, UnitOfWork);

                InternalErpNotificationV1 dtoCreated = ErpNotificationV1MappingHelper.MapErpNotification(mntfe, UnitOfWork.Context);
                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private static List<string> GetCompanyInternalIdItems(List<string> companyIdItems, ITrnUnitOfWork uow)
        {
            List<string> companyInternalIdItems = new List<string>();

            companyIdItems.ForEach(x =>
            {
                string internalId = CompanyV1MappingHelper.MapToInternalId(x, uow.Context);
                companyInternalIdItems.Add(internalId);
            });

            return companyInternalIdItems;
        }
    }
}