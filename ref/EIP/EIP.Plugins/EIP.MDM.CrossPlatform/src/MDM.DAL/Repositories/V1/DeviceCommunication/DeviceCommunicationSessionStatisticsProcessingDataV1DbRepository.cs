using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public class DeviceCommunicationSessionStatisticsProcessingDataV1Repository : MdmV1DbRepository<IMdmUnitOfWork>, IDeviceCommunicationSessionStatisticsProcessingDataV1Repository
    {
        public int MarkItemsForReporting(long marker, int maxItems)
        {
            try
            {
                return M_ICOMDPDB.MarkItemsForProcessing(marker, maxItems, MdmDeviceCommunicationStatus.New, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void InsertIntoReportingTable(long marker)
        {
            try
            {
                M_ICOMDPDB.InsertIntoReportingTable(marker, null, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void Unmark(long marker)
        {
            try
            {
                M_ICOMDPDB.Unmark(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MarkForAlarmsProcessing(long marker, int maxItems)
        {
            try
            {
                return M_ICOMDPDB.MarkItemsForProcessing(marker, maxItems, MdmDeviceCommunicationStatus.Imported, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ChangeStatusAndLog(long marker, MdmDeviceCommunicationStatus currentStatus, MdmDeviceCommunicationStatus newStatus, bool onlyUnrecognizedDevices = false, bool clearPtag = true)
        {
            try
            {
                int affectedRecords = M_ICOMDPDB.ChangeStatusAndLog(marker, currentStatus, newStatus, UnitOfWork, onlyUnrecognizedDevices, clearPtag);

                return affectedRecords;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int DeleteProcessedItems(long marker, MdmDeviceCommunicationStatus status)
        {
            try
            {
                int affectedRecords = M_ICOMDPDB.DeleteItems(marker, status, UnitOfWork);

                return affectedRecords;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int HistoryCleanup(uint thresholdDays, int maxItems)
        {
            try
            {
                return M_ICOMDPHDB.Cleanup(thresholdDays, maxItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void InsertIntoProcessingForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn)
        {
            try
            {
                var totalAffectedItems = M_ICOMDPDB.InsertIntoProcessingAlarmTable(marker, enabledServicesByIdn, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
