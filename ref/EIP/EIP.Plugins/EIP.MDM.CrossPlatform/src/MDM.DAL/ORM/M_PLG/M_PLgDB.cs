using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG
{
    public static class M_PLGDB
    {
        public static M_PLG Load(M_PLGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<M_PLG>();
                qb.AddFilterClause(key);

                M_PLG item = qb.Load<M_PLG>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static M_PLG Load(MSEKEY keyMse, MMUKEY keyMmu, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                string mmuquery = keyMmu != null && keyMmu.IsValid() ? "left join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE" : null;

                qb.Append($@"
                    select M_PLG.* 
                    from M_PLGMSE
                    inner join M_PLG on M_PLG.IDN = M_PLGMSE.IDN and M_PLG.KPL = M_PLGMSE.KPL
                    inner join MSE on MSE.IDN = M_PLGMSE.IDN and MSE.KSE = M_PLGMSE.KSE 
                    {mmuquery} 
                    where 1=1 ");

                if (keyMse.IsValid())
                    qb.AddFilterClause(keyMse, "MSE");

                if (keyMmu != null && keyMmu.IsValid())
                    qb.AddFilterClause(keyMmu, "MMU");

                M_PLG item = qb.Load<M_PLG>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PLG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_PLG LoadPrimary(SINFOKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append($@"select * from M_PLG where IDN=@IDN and FPY='{ORMConstants.StringBoolFlag}'");

                qb.AddParam("IDN", key.IDN);

                M_PLG item = qb.Load<M_PLG>();
                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Select, qb, key);
                throw;
            }
        }

        public static List<M_PLG> Search(TrnModelKeyArrayFilter<M_PLGKEY> key, TrnStringFilter description, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnEnumArrayFilter<MdmHesPluginKind> kind, TrnBooleanFilter primary, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"
                    select M_PLG.* from M_PLG 
                    inner join SINFO on SINFO.IDN = M_PLG.IDN 
                    where 1=1");

                qb.AddFilterClause(key, "M_PLG");
                qb.AddFilterClause(description, "DPL");
                qb.AddFilterClause(keySinfo, "SINFO");
                qb.AddFilterClause(kind, "TYP");
                qb.AddFilterClause(primary, ORMConstants.StringBoolFlag, null, "FPY");

                qb.ApplyTopClause(maxItems);

                List<M_PLG> items = qb.Search<M_PLG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PLG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_PLG> SearchByFirmware(string idn, string fileName, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($@"select M_PLG.* from M_PLG
                    inner join 
                    (
	                    select M_PLGFRMW.IDN, M_PLGFRMW.KPL
	                    from ( 
		                    select IDN, FLN, coalesce(UPD, '99999999999999') as UPD 
		                    from M_FRMW
		                    where IDN = '{idn}' and FLN = '{fileName}'
	                    ) M_FRMW
	                    inner join 
	                    (
		                    select IDN, KPL, FLN, coalesce(UHD, '00000000000000') as UHD 
		                    from M_PLGFRMW
	                    ) M_PLGFRMW on M_PLGFRMW.IDN = M_FRMW.IDN and M_PLGFRMW.FLN = M_FRMW.FLN
	                    where M_FRMW.UPD >= M_PLGFRMW.UHD
                    ) M_PLGFRMW on M_PLGFRMW.IDN = M_PLG.IDN and M_PLGFRMW.KPL = M_PLG.KPL ");

                List<M_PLG> items = qb.Search<M_PLG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PLG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<M_PLG> SearchForDevice(TrnModelKeyArrayFilter<SINFOKEY> keySinfo, TrnModelKeyArrayFilter<MSEKEY> keyMse, TrnStringArrayFilter codmse, TrnStringArrayFilter codute, TrnStringArrayFilter idtlt, TrnEnumArrayFilter<MdmHesPluginKind> kind, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;

            try
            {
                qb = uow.CreateQueryBuilder();

                bool applyCodmseFilter = codmse.IsApplicable();
                bool applyCoduteFilter = codute.IsApplicable();
                bool applyIdtltFilter = idtlt.IsApplicable();
                bool applyMseKeyFilter = keyMse.IsApplicable();

                if (applyCodmseFilter || applyCoduteFilter || applyIdtltFilter || applyMseKeyFilter)
                {
                    qb.Append($@"select (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.IDN else PLG_DEFAULT.IDN end) as IDN 
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.KPL else PLG_DEFAULT.KPL end) as KPL
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.DPL else PLG_DEFAULT.DPL end) as DPL
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.FPY else PLG_DEFAULT.FPY end) as FPY
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.TYP else PLG_DEFAULT.TYP end) as TYP 
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.URL else PLG_DEFAULT.URL end) as URL
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.URL2 else PLG_DEFAULT.URL2 end) as URL2 
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.URLKWS else PLG_DEFAULT.URLKWS end) as URLKWS
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.CUSPARS else PLG_DEFAULT.CUSPARS end) as CUSPARS 
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.EFEAT else PLG_DEFAULT.EFEAT end) as EFEAT
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.EFEAT2 else PLG_DEFAULT.EFEAT2 end) as EFEAT2 
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.CERCLI else PLG_DEFAULT.CERCLI end) as CERCLI
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.PWDCLI else PLG_DEFAULT.PWDCLI end) as PWDCLI
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.CERSER else PLG_DEFAULT.CERSER end) as CERSER
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.PWDSER else PLG_DEFAULT.PWDSER end) as PWDSER 
                    , (case when PLG_DEVICE.KPL is not null then PLG_DEVICE.EPRT else PLG_DEFAULT.EPRT end) as EPRT                     
                    from MSE 
                    inner join SINFO on SINFO.IDN = MSE.IDN
                    --left join XLUT on XLUT.LKS = MSE.KS and XLUT.LUT = 'PRT' and XLUT.KLU = MSE.PRT 
                    left join M_PLGMSE on M_PLGMSE.IDN = MSE.IDN and M_PLGMSE.KSE = MSE.KSE ");

                    qb.Append($@" left join M_PLG PLG_DEVICE on PLG_DEVICE.IDN = M_PLGMSE.IDN and PLG_DEVICE.KPL = M_PLGMSE.KPL ");
                    qb.AddFilterClause(kind, "PLG_DEVICE.TYP");

                    qb.Append($@" left join M_PLG PLG_DEFAULT on PLG_DEFAULT.IDN = MSE.IDN and PLG_DEFAULT.FPY='{ORMConstants.StringBoolFlag}' ");
                    qb.AddFilterClause(kind, "PLG_DEFAULT.TYP");

                    if (applyCoduteFilter)
                    {
                        qb.Append($@"
                    inner join MMU on MMU.IDN = MSE.IDN and MMU.KSE = MSE.KSE and @DATE8 between MMU.DMON and MMU.DMOF
                    inner join UTE on UTE.IDN = MMU.IDN and UTE.KUT = MMU.KUT");
                    }

                    qb.Append($@" where (PLG_DEVICE.KPL is not null or PLG_DEFAULT.KPL is not null)");

                    if (applyMseKeyFilter)
                    {
                        qb.AddFilterClause(keyMse, "MSE");
                    }
                    else
                        qb.AddFilterClause(keySinfo, "MSE");

                    qb.AddFilterClause(codmse, "MSE.CODMSE");
                    qb.AddFilterClause(idtlt, "MSE.IDTLT");

                    if (applyCoduteFilter)
                    {
                        DateTime dtSearch = DateTime.Now; //default value
                        qb.AddParam("DATE8", dtSearch, StringDateMode.yyyyMMdd);
                        qb.AddFilterClause(codute, "UTE.CODUTE");
                    }

                    qb.ApplyTopClause(maxItems);
                }
                else
                {
                    return Search(null, null, keySinfo, kind, new TrnBooleanFilter(true), maxItems, uow);
                }

                List<M_PLG> items = qb.Search<M_PLG>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_PLG>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static M_PLG Create(M_PLG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                item.KPL = qb.NewId(x => x.Idn(item.IDN).Sequence("M_PLG").Size(3));

                qb.Append(
                    @"insert into M_PLG (IDN, KPL, DPL, FPY, TYP, URL, URL2, URLKWS, CUSPARS, EFEAT, EFEAT2, CERCLI, PWDCLI, CERSER, PWDSER, EPRT) 
                    values (@IDN, @KPL, @DPL, @FPY,  @TYP, @URL, @URL2, @URLKWS, @CUSPARS, @EFEAT, @EFEAT2, @CERCLI, @PWDCLI, @CERSER, @PWDSER, @EPRT)");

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

        public static M_PLG Update(M_PLG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!item.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, item);

                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_PLG set DPL=@DPL, FPY=@FPY, TYP=@TYP, URL=@URL, URL2=@URL2, URLKWS=@URLKWS, CUSPARS=@CUSPARS, EFEAT=@EFEAT, EFEAT2=@EFEAT2, CERCLI=@CERCLI, PWDCLI=@PWDCLI, CERSER=@CERSER, PWDSER=@PWDSER, EPRT=@EPRT where IDN=@IDN and KPL=@KPL");

                qb.AddParams(item);

                int affectedRowsCount = qb.Execute();
                if (affectedRowsCount != 1)
                    return null;

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        public static M_PLG UpdateCertificatesData(M_PLG item, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append(@"update M_PLG set CERCLI=@CERCLI, PWDCLI=@PWDCLI, CERSER=@CERSER, PWDSER=@PWDSER, CUSPARS=@CUSPARS where IDN=@IDN and KPL=@KPL");

                qb.AddParams(item);

                int affectedRowsCount = qb.Execute();
                if (affectedRowsCount != 1)
                    return null;

                return item;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb, item);
                throw;
            }
        }

        public static int Delete(M_PLGKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();
                qb.Append("delete from M_PLG where IDN = @IDN and KPL = @KPL");
                qb.AddParams(key);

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