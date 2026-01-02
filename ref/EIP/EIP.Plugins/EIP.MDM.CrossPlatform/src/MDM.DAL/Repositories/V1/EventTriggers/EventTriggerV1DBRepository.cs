using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTriggers
{
    public class EventTriggerV1DBRepository : MdmV1DbRepository<IMdmUnitOfWork>, IEventTriggerRepository
    {
        public List<EventTriggerForWebV1> SearchForWeb(TriggerV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                filters = filters ?? new TriggerV1Filters();

                var items = new List<EventTriggerForWebV1>();

                var idns = new List<string>();
                foreach (var companyId in filters.CompanyId.Value)
                    idns.Add(TrnModelKey.FromId<SINFOKEY>(companyId, UnitOfWork.Encryptor).IDN);

                var mtrigExs = M_TRIGHDB.Search(idns, filters.Action, filters.Type, filters.Source, filters.SupplyPointCode, filters.DeviceSerialNumber, filters.CreationDate, settings.MaxItems, UnitOfWork);

                foreach (var mtrigEx in mtrigExs)
                    items.Add(EventTriggerV1MappingHelper.MapForWeb(mtrigEx, UnitOfWork.Context));

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<EventTriggerForCreationV1> CreateForDataSet(List<EventTriggerForCreationV1> items)
        {
            List<EventTriggerForCreationV1> outcome = null;
            if (items == null || items.Count == 0)
            {
                return items;
            }

            try
            {
                List<M_TRIG> ormItems = new();
                items.ForEach(t =>
                {
                    var ormItem = EventTriggerV1MappingHelper.MapToMTrig(t, UnitOfWork.Context);
                    ormItem.FST = MdmEventTriggerStatus.New;
                    ormItems.Add(ormItem);
                });

                M_TRIGDB.BulkInsert(ormItems, UnitOfWork);
                outcome = items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return outcome;
        }

        public List<EventTriggerForProcessingV1> MarkNewItems(long marker, List<string> triggerActions, string propedeuticTriggerAction, int maxItems)
        {
            try
            {
                var result = M_TRIGDB.MarkNewItems(marker, triggerActions, propedeuticTriggerAction, maxItems, UnitOfWork);
                return result.Select(tt => EventTriggerV1MappingHelper.Map(tt, UnitOfWork.Context)).ToList();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<EventTriggerV1> MarkNewItemsByID(long marker, List<string> companies, List<string> triggerActions, int maxItems)
        {
            try
            {
                var idns = new List<string>();

                if (!companies.IsNullOrEmpty())
                    companies.ForEach(x =>
                    {
                        var key = TrnModelKey.FromId<SINFOKEY>(x, UnitOfWork.Encryptor);
                        idns.Add(key.IDN);
                    });

                var result = M_TRIGDB.MarkNewItemsById(marker, idns, triggerActions, maxItems, UnitOfWork);
                return result.Select(tt => EventTriggerV1MappingHelper.Map(tt, UnitOfWork.Context)).ToList();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<EventTriggerForAlarmProcessingV1> MarkNewAlarmItems(long marker, string triggerAction, int maxItems)
        {
            try
            {
                var result = M_TRIGDB.MarkNewItemsAndGetProcessingAlarms(marker, triggerAction, maxItems, UnitOfWork);
                return result.Select(tt => EventTriggerV1MappingHelper.Map(tt, UnitOfWork.Context)).ToList();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<EventTriggerForAlarmProcessingIdV1> MarkNewAlarmItemsWithProcessingInfo(long marker, string triggerAction, int alarmValue, MdmAlarmType alarmType, int maxItems)
        {
            try
            {
                var result = M_TRIGDB.MarkNewAlarmItems(marker, triggerAction, alarmValue, alarmType, maxItems, UnitOfWork);
                return result.Select(tt => EventTriggerV1MappingHelper.Map(tt, UnitOfWork.Context)).ToList();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool ChangeStatus(string id, MdmEventTriggerStatus status, string message)
        {
            try
            {
                var key = TrnModelKey.FromId<M_TRIG>(id, UnitOfWork.Encryptor);

                bool result = M_TRIGDB.ChangeStatus(key, status, message, UnitOfWork);
                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ChangeStatusByMarker(long marker, MdmEventTriggerStatus status, string message)
        {
            try
            {
                int affectedItems = M_TRIGDB.ChangeStatusByMarker(marker, status, message, UnitOfWork);
                return affectedItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void Archiviate(long marker)
        {
            try
            {
                M_TRIGDB.Archiviate(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

        }

        public int UnmarkForCleanup(long marker, CancellationToken cancellationToken)
        {
            try
            {
                int affectedItems = M_TRIGDB.UnmarkForCleanup(marker, cancellationToken, UnitOfWork);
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
