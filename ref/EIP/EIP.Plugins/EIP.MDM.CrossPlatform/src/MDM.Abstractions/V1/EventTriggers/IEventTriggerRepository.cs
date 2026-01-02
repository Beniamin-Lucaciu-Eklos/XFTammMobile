using System.Collections.Generic;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers
{
    public interface IEventTriggerRepository : IMdmRepository<IMdmUnitOfWork>
    {
        List<EventTriggerForWebV1> SearchForWeb(TriggerV1Filters filters, TrnSearchSettingsV1 settings);
        List<EventTriggerForCreationV1> CreateForDataSet(List<EventTriggerForCreationV1> items);
        List<EventTriggerForProcessingV1> MarkNewItems(long marker, List<string> triggerActions, string propedeuticTriggerAction, int maxItems);
        List<EventTriggerV1> MarkNewItemsByID(long marker, List<string> companies, List<string> triggerActions, int maxItemsPerIteration);
        List<EventTriggerForAlarmProcessingV1> MarkNewAlarmItems(long marker, string triggerAction, int maxItems);
        List<EventTriggerForAlarmProcessingIdV1> MarkNewAlarmItemsWithProcessingInfo(long marker, string triggerAction, int alarmValue, MdmAlarmType alarmType, int maxItems);
        bool ChangeStatus(string id, MdmEventTriggerStatus status, string message);
        int ChangeStatusByMarker(long marker, MdmEventTriggerStatus status, string message);
        void Archiviate(long marker);
        int UnmarkForCleanup(long marker, CancellationToken cancellationToken);
    }
}
