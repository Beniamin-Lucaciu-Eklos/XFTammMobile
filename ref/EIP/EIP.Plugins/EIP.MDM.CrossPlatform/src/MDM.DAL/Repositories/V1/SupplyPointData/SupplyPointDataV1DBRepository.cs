using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Mappers.Erp.V1.EIP.MCDM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointData
{
    public class SupplyPointDataV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, ISupplyPointDataV1Repository
    {
        public InternalSupplyPointDataV1 Load(string id)
        {
            try
            {
                M_IUTDKEY key = TrnModelKey.FromId<M_IUTDKEY>(id, UnitOfWork.Encryptor);

                var result = M_IUTDDB.Load(key, UnitOfWork);

                if (result == null)
                    return null;

                var dto = SupplyPointDataV1MappingHelper.MapInternalSupplyPointDataV1(result, UnitOfWork.Context);
                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SupplyPointTariffConfigurationV1 LoadTariffConfiguration(string supplyPointCode, SupplyPointTariffConfigurationPeriod period)
        {
            try
            {
                M_IUTD item = null;

                if (period == SupplyPointTariffConfigurationPeriod.Current)
                {
                    var items = M_IUTDDB.SearchLesserOrEqualThanDay(new TrnStringFilter(supplyPointCode), MdmSupplyPointDataCode.TariffConfiguration, DateTime.MaxValue, 1, UnitOfWork);
                    item = items.FirstOrDefault();
                }
                else
                {
                    var items = M_IUTDDB.SearchLesserOrEqualThanDay(new TrnStringFilter(supplyPointCode), MdmSupplyPointDataCode.TariffConfiguration, DateTime.MaxValue, 2, UnitOfWork);
                    item = !items.IsNullOrEmpty() && items.Count() > 1 ? items[1] : null;
                }

                if (item == null)
                    return null;

                var dto = SupplyPointDataV1MappingHelper.MapSupplyPointTariffConfigurationV1(item, supplyPointCode, UnitOfWork.Context);
                return dto;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSupplyPointDataV1 Create(InternalSupplyPointRawDataV1 item)
        {
            try
            {
                var defaultSettings = SupplyPointRawDataV1MappingHelper.MapSupplyPointDataCodeToSupplyPointDataDefaults(item.Code);
                var miutd = SupplyPointDataV1MappingHelper.MapInternalSupplyPointDataV1(item, defaultSettings.Category, UnitOfWork.Context);               

                switch (defaultSettings.StorageKind)
                {
                    case MdmSupplyPointDataStorageKind.History:
                        {
                            var currentMiutd = Create(miutd);
                            return SupplyPointDataV1MappingHelper.MapInternalSupplyPointDataV1(currentMiutd, UnitOfWork.Context);
                        }

                    case MdmSupplyPointDataStorageKind.Changes:
                        {
                            if (item.Code == MdmSupplyPointDataCode.TariffConfiguration)
                            {
                                var requestedConfiguration = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(item.RawValue, UnitOfWork.Context);
                                if (requestedConfiguration == null)
                                {
                                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Source.ToKvp(item.RawValue));
                                }

                                M_IUTD currentMiutd = M_IUTDDB.LoadCurrent(miutd.IDN, miutd.KUT, miutd.CODE, UnitOfWork);

                                if (currentMiutd != null && currentMiutd.DTU > miutd.DTA)
                                {
                                    RebuildDataChangesForTariffConfiguration(miutd);
                                    UnitOfWork.Logger.WriteWarning($"Supply point data requested older than current one. CODE: {currentMiutd.CODE}, current DTA: {currentMiutd.DTA}, current DTU: {currentMiutd.DTU}, requested DTA: {miutd.DTA} . The recalculation algorithm has been applied.");
                                
                                    return SupplyPointDataV1MappingHelper.MapInternalSupplyPointDataV1(miutd, UnitOfWork.Context);
                                }
                                else
                                {
                                    var currentConfiguration = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(currentMiutd?.VAL, UnitOfWork.Context);

                                    bool configurationChanged = currentMiutd == null || !requestedConfiguration.IsEquivalent(currentConfiguration);

                                    if (configurationChanged)
                                    {
                                        currentMiutd = Create(miutd);
                                    }
                                    else
                                    {
                                        currentMiutd = Update(currentMiutd, miutd);
                                    }
                                }

                                return SupplyPointDataV1MappingHelper.MapInternalSupplyPointDataV1(currentMiutd, UnitOfWork.Context);
                            }
                            else
                            {
                                M_IUTD currentMiutd = M_IUTDDB.LoadCurrent(miutd.IDN, miutd.KUT, miutd.CODE, UnitOfWork);

                                if (currentMiutd != null)
                                {
                                    if (currentMiutd.DTU > miutd.DTA)
                                    {
                                        string message = $@"Error on import new SupplyPointRawData. The item to be imported is older than the current one.
                                    M_IUTD New Row -> IDN:{miutd.IDN}, KUT:{miutd.KUT}, CODE:{miutd.CODE}, DTA:{miutd.DTA}, VAL:{miutd.VAL}
                                    M_IUTD Current Row-> IDN:{currentMiutd.IDN}, KUT:{currentMiutd.KUT}, CODE:{currentMiutd.CODE}, DTA:{currentMiutd.DTA}, VAL:{currentMiutd.VAL} . 
                                    The item was rejected.";

                                        UnitOfWork.Logger.WriteWarning(message);

                                        return null;
                                    }
                                    else
                                    {
                                        if (miutd.VAL != currentMiutd.VAL)
                                        {
                                            currentMiutd = Create(miutd);
                                        }
                                        else
                                        {
                                            currentMiutd = Update(currentMiutd, miutd);
                                        }
                                    }
                                }
                                else
                                {
                                    currentMiutd = Create(miutd);
                                }

                                return SupplyPointDataV1MappingHelper.MapInternalSupplyPointDataV1(currentMiutd, UnitOfWork.Context);
                            }
                        }
                }

                throw new TrnNotSupportedException($"Supply point data code {item.Code} with storage kind { defaultSettings.StorageKind } not supported yet!");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void RebuildDataChangesForTariffConfiguration(M_IUTD m_iutd)
        {
            m_iutd.DTU = m_iutd.DTA;
            List<M_IUTD> m_iutdRebuilded = new List<M_IUTD>();

            List<M_IUTD> m_iutdPreviouslst = M_IUTDDB.Search(m_iutd.IDN, m_iutd.KUT, m_iutd.CODE, m_iutd.DTA, UnitOfWork);
            var m_iutdPrevious = m_iutdPreviouslst != null && m_iutdPreviouslst.Count > 0 ? m_iutdPreviouslst[0] : null;

            if (m_iutdPrevious != null)
            {
                if (m_iutdPrevious.DTA != m_iutd.DTA) { m_iutdRebuilded.Add(m_iutdPrevious); }

                var requestedConfiguration = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(m_iutdPrevious.VAL, UnitOfWork.Context);
                var currentConfiguration = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(m_iutd.VAL, UnitOfWork.Context);
                if (requestedConfiguration.IsEquivalent(currentConfiguration))
                {
                    if (m_iutdPrevious.DTU >= m_iutd.DTA)
                    {
                        //Rebuild not necessary
                        return;
                    }
                    m_iutdPrevious.DTU = m_iutd.DTA;
                }
                else
                { // Is Different

                    if (m_iutdPrevious.DTU > m_iutd.DTA)  // if previuos.DTU > m_iutd.DTA mean that arrived tariff more recent that m_iutd.DTA 
                    {
                        // I split in three rows
                        m_iutdRebuilded.Add(m_iutd);

                        var cloned = SupplyPointDataV1MappingHelper.Clone(m_iutdPrevious, UnitOfWork.Context);


                        cloned.DTA = new DateTime(m_iutd.DTA.Date.AddDays(1) > m_iutdPrevious.DTU ? m_iutdPrevious.DTU.Ticks : m_iutd.DTA.Date.AddDays(1).Ticks);

                        cloned.DSENTE = null;
                        m_iutdRebuilded.Add(cloned);

                        m_iutdPrevious.DTU = m_iutd.DTA;

                    }
                    else
                    {
                        // i must go to check next row
                        m_iutdRebuilded.Add(m_iutd);
                    }
                }
            }
            else
            {
                m_iutdRebuilded.Add(m_iutd);
            }

            //prendo tutte le M_IUTD Maggiori o uguali della DTIN della M_IUTD;
            M_IUTD m_iutdNext = M_IUTDDB.LoadNextValidTariff(m_iutd.IDN, m_iutd.KUT, m_iutd.CODE, m_iutd.DTA, UnitOfWork);
            DateTime nextTariffDate = DateTime.MaxValue;
            if (m_iutdNext != null)
            {
                nextTariffDate = m_iutdNext.DTA;
                var previousRebuilded = m_iutdRebuilded[m_iutdRebuilded.Count - 1];

                var requestedConfigurationNext = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(m_iutdNext.VAL, UnitOfWork.Context);
                var currentConfigurationNext = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(previousRebuilded.VAL, UnitOfWork.Context);
                if (requestedConfigurationNext.IsEquivalent(currentConfigurationNext))
                {
                    previousRebuilded.DTU = previousRebuilded.DTU > m_iutdNext.DTU ? previousRebuilded.DTU : m_iutdNext.DTU;
                }
                else
                {
                    m_iutdRebuilded.Add(m_iutdNext);
                }
            }

            UnitOfWork.Transactional(inTransaction =>
            {
                M_IUTDDB.Delete(m_iutdRebuilded[0].IDN, m_iutdRebuilded[0].KUT, m_iutdRebuilded[0].CODE, m_iutdRebuilded[0].DTA, nextTariffDate, UnitOfWork);
                foreach (var item in m_iutdRebuilded)
                {
                    M_IUTDDB.Create(item, UnitOfWork);
                }
            });

        }

        public int SendToMcdm(long marker, int maxItems)
        {
            try
            {
                List<M_IUTD> lstM_IUTD = MarkItemsForSendToMcdm(marker, maxItems);
                foreach (M_IUTD item in lstM_IUTD)
                {

                    ElaborateSupplyPointData(item);

                    UnMarkForSentToMcdmItem(item);
                }

                return lstM_IUTD.Count;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void Cleanup(long cleanupTag)
        {
            M_IUTDDB.UnmarkForCleanup(cleanupTag, UnitOfWork);
        }

        private void ElaborateSupplyPointData(M_IUTD m_iutd)
        {
            var mcdm = new MdmToMcdmExchange();


            var cancellationTokenSource = new CancellationTokenSource();

            M_IUTD m_iutdValid = M_IUTDDB.LoadValidByDate(m_iutd.IDN, m_iutd.KUT, MdmSupplyPointDataCode.TariffConfiguration, m_iutd.DTA, UnitOfWork);

            var weekCurrent = SupplyPointRawDataV1MappingHelper.ExtractTariffConfigurationFromRawInfo(m_iutdValid.VAL, UnitOfWork.Context);
           
            UnitOfWork.Transactional(inTransaction =>
            {
                mcdm.SendSupplyPointTariffDataAsync(m_iutdValid.IDN, m_iutdValid.KUT, m_iutdValid.DTA, weekCurrent, UnitOfWork, cancellationTokenSource.Token).Wait();
            });
        }

        private List<M_IUTD> MarkItemsForSendToMcdm(long marker, int maxItems)
        {
            return M_IUTDDB.MarkNewItemsForSendToMcdm(marker, maxItems, UnitOfWork);
        }

        private void UnMarkForSentToMcdmItem(M_IUTD item)
        {
            M_IUTDDB.UnMarkForItemSentToMcdm(item, UnitOfWork);
        }

        private M_IUTD Create(M_IUTD item)
        {
            item.DTU = item.DTA;
            try
            {
                item = M_IUTDDB.Create(item, UnitOfWork);
            }
            catch (Exception ex)
            {
                if (!UnitOfWork.Context.Data.IsUniqueConstraintViolatedException(ex))
                    throw;
            }

            return item;
        }

        private M_IUTD Update(M_IUTD currentMiutd, M_IUTD miutd)
        {
            var updateInfo = new M_IUTD_UPDATE_INFO()
            {
                IDN = currentMiutd.IDN.IfNullOrEmpty(() => miutd.IDN),
                KUT = currentMiutd.KUT.IfNullOrEmpty(() => miutd.KUT),
                CODE = currentMiutd.CODE.IfNullOrEmpty(() => miutd.CODE),
                DTA = currentMiutd.DTA,
                DTE = miutd.DTE,
                DTU = miutd.DTA,
                RSRC = miutd.RSRC,
                TSRC = miutd.TSRC,
                KSE = miutd.KSE,
            };

            int affectedRows = M_IUTDDB.UpdateInfo(updateInfo, UnitOfWork);

            if (affectedRows != 0)
                currentMiutd.Acquire(updateInfo);

            return currentMiutd;
        }
    }
}
