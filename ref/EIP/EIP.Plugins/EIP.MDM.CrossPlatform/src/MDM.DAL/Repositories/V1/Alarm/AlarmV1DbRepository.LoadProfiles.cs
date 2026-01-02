using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xREAx;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Alarm
{
    public partial class AlarmV1DbRepository
    {
        public int CleanupLoadProfilesForAlarmProcessingHistory(uint thresholdDays, int maxItems)
        {
            int result = 0;
            try
            {
                result = M_ILPQAHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }

            return result;
        }

        public void UnmarkLoadProfileForAlarmProcessingCleanup(long marker)
        {
            try
            {
                M_ILPQADB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public MarkedData<InternalLoadProfileForAlarmProcessingV1> MarkLoadProfileItems(long marker, int maxItems)
        {
            try
            {
                List<M_ILPQA_AlarmInfo> milpqas = null;

                var markedItemsCount = M_ILPQADB.MarkItems(marker, maxItems, UnitOfWork);
                if (markedItemsCount > 0)
                {
                    milpqas = M_ILPQADB.GetMarkedItemsForProcessing(marker, UnitOfWork);
                }
                List<InternalLoadProfileForAlarmProcessingV1> itemsToBeProcessed = new();

                if (milpqas != null)
                {
                    foreach (var item in milpqas)
                    {
                        var loadProfileForAlarm = LoadProfileInfoV1MappingHelper.MapForAlarmProcessing(item, UnitOfWork.Context);
                        if (loadProfileForAlarm != null)
                            itemsToBeProcessed.Add(loadProfileForAlarm);
                    }
                }

                MarkedData<InternalLoadProfileForAlarmProcessingV1> markedData = new()
                {
                    NumericMarker = marker,
                    MarkedCount = itemsToBeProcessed.Count,
                    Items = itemsToBeProcessed,
                };

                return markedData;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void RemoveAndLogLoadProfiles(long marker)
        {
            try
            {
                M_ILPQADB.RemoveAndLog(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
