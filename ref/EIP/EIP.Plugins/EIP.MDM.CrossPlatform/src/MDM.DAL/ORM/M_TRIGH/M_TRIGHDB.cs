using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH
{
    public static class M_TRIGHDB
    {
        public static void BulkInsert(List<M_TRIGH> items, ITrnUnitOfWork uow)
        {
            try
            {
                ITrnQueryBuilder qb = uow.CreateQueryBuilder();

                qb.BulkInsert(items, b => b.TargetTable("M_TRIGH"));
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, null);
                throw;
            }
        }

        public static M_TRIGH Load(M_TRIGHKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_TRIGH>();
                qb.AddFilterClause(key);

                M_TRIGH item = qb.Load<M_TRIGH>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        private static void BuildTriggerQuery(ITrnQueryBuilder qb, bool searchForArchived, string idn, string triggerSource, TrnStringArrayFilter triggerActions, TrnStringArrayFilter triggerTypes, TrnStringArrayFilter targetSupplyPoints, TrnStringArrayFilter targetDeviceSerialNumbers, TrnDateTimeFilter creationTimestamp)
        {
            var query = new TrnStringBuilder();

            var triggerTableName = searchForArchived ? nameof(M_TRIGH) : nameof(M_TRIG.M_TRIG);
            var dtpSearch = searchForArchived ? "TA.DTP" : "NULL as DTP";

            switch (triggerSource)
            {
                case MdmEventTriggerSource.SupplyPoint:
                    qb.Append($@"
                        select TA.IDN, TA.TYPT, TA.TACT, TA.KSRC, TA.DTT, TA.FST, TA.DAT, {dtpSearch}, TA.TSRC, TA.FSTD
                        from {triggerTableName} TA
                        inner join UTE on UTE.IDN=TA.IDN and UTE.KUT=TA.KSRC
                        where TA.IDN='{idn}' and TA.TSRC='UTE'
                    ");
                    qb.AddFilterClause(targetSupplyPoints, "UTE.CODUTE");
                    break;
                case MdmEventTriggerSource.Meter:
                    qb.Append($@"
                        select TA.IDN, TA.TYPT, TA.TACT, TA.KSRC, TA.DTT, TA.FST, TA.DAT, {dtpSearch}, TA.TSRC, TA.FSTD
                        from {triggerTableName} TA
                        inner join MSE on MSE.IDN=TA.IDN and MSE.KSE=TA.KSRC
                        where TA.IDN='{idn}' and TA.TSRC='MSE'
                    ");
                    qb.AddFilterClause(targetDeviceSerialNumbers, "MSE.CODMSE");
                    break;
                case MdmEventTriggerSource.Installation:
                    qb.Append($@"
                        select TA.IDN, TA.TYPT, TA.TACT, TA.KSRC, TA.DTT, TA.FST, TA.DAT, {dtpSearch}, TA.TSRC, TA.FSTD
                        from {triggerTableName} TA
                        inner join MMU on MMU.IDN=TA.IDN and MMU.KMU=TA.KSRC
                        left join UTE on UTE.IDN=MMU.IDN and UTE.KUT=MMU.KUT
                        left join MSE on MSE.IDN=MMU.IDN and MSE.KSE=MMU.KSE
                        where TA.IDN='{idn}' and TA.TSRC='MMU'
                    ");
                    qb.AddFilterClause(targetSupplyPoints, "UTE.CODUTE");
                    qb.AddFilterClause(targetDeviceSerialNumbers, "MSE.CODMSE");
                    break;
            }

            qb.AddFilterClause(triggerActions, "TA.TACT");
            qb.AddFilterClause(triggerTypes, "TA.TYPT");
            qb.AddFilterClause(creationTimestamp, StringDateMode.yyyyMMddHHmmss, "TA.DTT");
        }

        public static List<M_TRIGHEx> Search(List<string> lstIDNs, TrnStringArrayFilter triggerActions, TrnStringArrayFilter triggerTypes, TrnStringArrayFilter triggerSources, TrnStringArrayFilter targetSupplyPoints, TrnStringArrayFilter targetDeviceSerialNumbers, TrnDateTimeFilter creationTimestamp, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                    select distinct A.IDN, A.TYPT, A.TACT, A.KSRC, A.DTT, A.FST, A.DAT, A.DTP, A.TSRC, SINFO.DNE1, FSTD
                    from (
                ");

                for (int i = 0; i < lstIDNs.Count; i++)
                {
                    for (int j = 0; j < triggerSources.Value.Count; j++)
                    {
                        var triggerSource = triggerSources.Value[j];

                        var searchForArchived = false;
                        BuildTriggerQuery(qb, searchForArchived, lstIDNs[i], triggerSource, triggerActions, triggerTypes, targetSupplyPoints, targetDeviceSerialNumbers, creationTimestamp);

                        qb.Append(" union all ");

                        searchForArchived = true;
                        BuildTriggerQuery(qb, searchForArchived, lstIDNs[i], triggerSource, triggerActions, triggerTypes, targetSupplyPoints, targetDeviceSerialNumbers, creationTimestamp);

                        if (i != lstIDNs.Count - 1 || j != triggerSources.Value.Count - 1)
                            qb.Append(" union all ");
                    }
                }

                qb.Append($@" ) A
                inner join SINFO on SINFO.IDN=A.IDN
                where 1=1 ");

                qb.ApplyTopClause(maxItems);

                var items = qb.Search<M_TRIGHEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_TRIGHEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}