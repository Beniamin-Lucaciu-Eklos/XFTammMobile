using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MMS
{
    public static class MMSDB
    {
        public static MMS Load(MMSKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<MMS>();
                qb.AddFilterClause(key);

                MMS item = qb.Load<MMS>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }



        public static MMS Create(MMS item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.KMS = qb.NewId(x => x.Idn(item.IDN).Sequence("MMS").Size(6));

                qb.Append(
                    @"insert into MMS (IDN,KMS,KUT,KMU,CODMM,CODMM2,ANFAB,DMI,SIMI,UBMI,FSL,DTIN,DTEN,DMON,DMOF,CODPC,CODRR,CLA,POMAX,POMIN,NLE,NRI,NUC,NUS,LICO,LIRI,LIUC,LIUS,PERIN,FON,CCO,BAR,TER,KP,TLE,RIFM,SIG,KLMON,KLMEN,DTTL,UPS,UPD,UND,NTE,PDC)
                    values (@IDN,@KMS,@KUT,@KMU,@CODMM,@CODMM2,@ANFAB,@DMI,@SIMI,@UBMI,@FSL,@DTIN,@DTEN,@DMON,@DMOF,@CODPC,@CODRR,@CLA,@POMAX,@POMIN,@NLE,@NRI,@NUC,@NUS,@LICO,@LIRI,@LIUC,@LIUS,@PERIN,@FON,@CCO,@BAR,@TER,@KP,@TLE,@RIFM,@SIG,@KLMON,@KLMEN,@DTTL,@UPS,@UPD,@UND,@NTE,@PDC)");

                qb.AddParams(item);
                qb.Execute();

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }


        public static int Delete(MMSKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from MMS where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }
    }
}