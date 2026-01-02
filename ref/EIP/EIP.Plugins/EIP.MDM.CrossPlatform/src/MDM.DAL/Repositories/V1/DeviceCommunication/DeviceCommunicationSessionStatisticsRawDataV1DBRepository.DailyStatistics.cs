using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public partial class DeviceCommunicationSessionStatisticsRawDataV1DbRepository
    {
        public int MarkDeviceCommunicationsForStatistics(long marker, uint dailyDeviceCommunicationStatisticsThreshold, int maxItems)
        {
            try
            {
                var markedItemsCount = M_ICOMDPDB.MarkItemsForStatistics(marker, maxItems, dailyDeviceCommunicationStatisticsThreshold, UnitOfWork);
                return markedItemsCount;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ImportDailyDeviceCommunicationStatisticItems(long marker)
        {
            try
            {
                M_ICOMDPDB.ImportItems(marker, UnitOfWork);

                M_ICOMDPDB.ImportHistoricalCommunicationItems(marker, MdmDeviceCommunicationStatus.Final, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void DeleteProcessedDailyDeviceCommunicationStatisticItems(long marker)
        {
            try
            {
                _ = M_ICOMDPDB.DeleteItems(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void UnmarkDailyDeviceCommunicationStatisticForCleanup(long marker)
        {
            try
            {
                _ = M_ICOMDPDB.UnmarkForCleanup(marker, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void CreateExpectedDailyDeviceCommunications(List<InternalDeviceExpectedCommunicationSessionStatisticsV1> expectedCommunications)
        {
            try
            {
                if (expectedCommunications == null || expectedCommunications.Count == 0)
                    return;

                var mxlycomdItems = expectedCommunications
                    .Select(tt => DeviceCommunicationSessionStatisticsRawDataV1MappingHelper.MapInternalDeviceExpectedCommunicationSessionStatisticsV1(tt, UnitOfWork.Context))
                    .ToList();

                M_XLYCOMDDB.BulkInsert(mxlycomdItems, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void DeleteExpectedDailyDeviceCommunicationsGreaterOrEqualThanDay(string warehouseDeviceId, DateTime referenceDay)
        {
            try
            {
                var mseKey = TrnModelKey.FromId<MSEKEY>(warehouseDeviceId, UnitOfWork.Encryptor);
                M_XLYCOMDDB.DeleteGreaterOrEqualThanDay(mseKey, referenceDay, UnitOfWork);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}