using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_IREE
{
    public class M_IREEDB
    {
        public static M_IREE Load(M_IREEKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_IREE>();
                qb.AddFilterClause(key);

                M_IREE item = qb.Load<M_IREE>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_IREE> SearchForTestMethod(string idn, string kse, DateTime dtl, string hml, MdmReadingMeasureType typl, MdmReadingType tle, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            List<M_IREE> items = new List<M_IREE>();

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(
                    $@"select M_IREE.* from M_IREE ");


                qb.AddLine($@"where idn = {idn.GetParamValue()} and KSE = {kse.GetParamValue()} and DTL = {dtl.GetParamValue(StringDateMode.yyyyMMdd)} and HML = {hml.GetParamValue()} and TYPL = {typl.GetDbValue().GetParamValue()} and TLE = {tle.GetDbValue().GetParamValue()} ");

                qb.ApplyTopClause(maxItems);

                items = qb.Search<M_IREE>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_IREE>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}
