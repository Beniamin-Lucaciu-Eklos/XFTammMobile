using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XPERMISSIONS;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.OCF
{
    public static class OCFDB
    {
        public static List<OCF> Create(List<OCF> ocfItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                foreach (OCF ocf in ocfItems)
                {
                    qb = uow.CreateQueryBuilder();

                    qb.Append(@"insert into OCF (IDN, KOC, FFU, FAB) values (@IDN, @KOC, @FFU, @FAB)");
                    qb.AddParams(ocf);

                    int affectedRowsCount = qb.Execute();
                    if (affectedRowsCount != 1)
                        throw TrnDataOperationException.Create(TrnDataOperation.Insert, ocf, uow.Resources);
                }

                return ocfItems;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<OCF>(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        public static int Delete(OCFKEY key, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from OCF where 1=1").AddFilterClause(key);

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static int Delete(OPCKEY key, TrnStringArrayFilter ffu, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                if (!key.IsValid())
                    throw new TrnDataInvalidKeyException(uow.Resources, key);

                qb = uow.CreateQueryBuilder();

                qb.Append("delete from OCF where 1=1");
                qb.AddFilterClause(key);
                qb.AddFilterClause(ffu, "FFU");

                int affectedRowsCount = qb.Execute();
                return affectedRowsCount;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Delete, qb, key);
                throw;
            }
        }

        public static List<XPERMISSIONSEx> SearchProfilePermissions(OPCKEY opcKey, TrnStringFilter kauth, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                // Note: OCF.FFU not like 'T%': do not retrive here menu permissions...
                qb.Append(
                    $@"select distinct XPER.APPN, XPER.TYP, XPER.IDPER, XPER.DES, XPER.DAC, XPER.LMO, OCF.FAB
                    from OPC
                    inner join OCF on OCF.IDN = OPC.IDN and OCF.KOC = OPC.KOC and OCF.FFU not like 'T%'
                    right join XPERMISSIONS XPER on XPER.APPN in ('{TrnApplicationKind.Web.GetDbValue()}','{TrnApplicationKind.Mobile.GetDbValue()}') and XPER.TYP = substring(OCF.FFU,1,1) and XPER.IDPER = substring(OCF.FFU,2,3)");

                if (!kauth.IsNullOrWhiteSpace())
                {
                    qb.AddLine(
                        @"inner join OPE on OPC.IDN = OPE.IDN and OPC.KOC = OPE.KOCW
                        inner join LGNOPE on LGNOPE.IDN = OPE.IDN and LGNOPE.KOP = OPE.KOP
                        inner join LGN on LGN.IDH = LGNOPE.IDH and LGN.KLGN = LGNOPE.KLGN");

                    qb.AddFilterClause(kauth, "LGN.KAUTH");
                }

                qb.AddLine($"where XPER.APPN in ('{TrnApplicationKind.Web.GetDbValue()}','{TrnApplicationKind.Mobile.GetDbValue()}')");
                qb.AddFilterClause(opcKey, "OPC");

                qb.ApplyTopClause(maxItems);

                List<XPERMISSIONSEx> items = new List<XPERMISSIONSEx>();

                using (var reader = qb.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new XPERMISSIONSEx()
                        {
                            APPN = reader["APPN"].ToString().ParseDbValue<TrnApplicationKind>(),
                            TYP = reader["TYP"].ToString().ParseDbValue<TrnSwFeatureKind>(),
                            IDPER = reader["IDPER"].ToString(),
                            DES = reader["DES"].ToString(),
                            LMO = reader["LMO"].ToString(),
                            DAC = reader["DAC"].ToString(),
                            FAB = reader["FAB"].ToString().ParseDbValue<MdmSwFeatureActivationStatus>()
                        });
                    }
                }

                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<XPERMISSIONSEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static bool HasOperatorWithAdminPermission(LGNKEY lgnKey, TrnEnumArrayFilter<MdmServiceKind> smartMeteringApplicableServices, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.Append($"select count(*) from LGNOPE " +
                    $"inner join OPE on LGNOPE.IDN=OPE.IDN and LGNOPE.KOP=OPE.KOP " +
                    $"inner join OPC on OPC.IDN = OPE.IDN and OPC.KOC = OPE.KOCW " +
                    $"inner join OCF on OCF.IDN = OPC.IDN and OCF.KOC = OPC.KOC and OCF.FFU={MdmConstants.AdminPermissionExtendedCode.GetParamValue()} and OCF.FAB = {MdmSwFeatureActivationStatus.Activated.GetDbValue().GetParamValue()} " +
                    $"where LGNOPE.IDH = {lgnKey.IDH.GetParamValue()} and LGNOPE.KLGN = {lgnKey.KLGN.GetParamValue()}");

                qb.AddFilterContainsClause(smartMeteringApplicableServices, "OPE.LKS");

                var actualRowsCount = qb.ExecuteScalar<int>();

                return actualRowsCount > 0;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<OCF>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<string> SearchHiddenPermissions(OPCKEY opcKey, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                var filter = new TrnStringArrayFilter(MdmConstants.HiddenPermissionExtendedCodes);

                qb.Append($"select FFU from OCF WHERE FAB = '{MdmSwFeatureActivationStatus.Activated.GetDbValue()}'");
                qb.AddFilterClause(filter, "FFU");
                qb.AddFilterClause(opcKey);

                List<string> hiddenPermissions = new List<string>();

                using (var reader = qb.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var hiddenPermission = reader["FFU"]?.ToString();
                        if (!hiddenPermission.IsNullOrWhiteSpace())
                            hiddenPermissions.Add(hiddenPermission);
                    }
                }

                return hiddenPermissions;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<OCF>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}