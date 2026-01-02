using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XMNU
{
    public static class XMNUDB
    {
        public static List<XMNU> Search(TrnStringFilter description, TrnEnumArrayFilter<TrnApplicationKind> application, TrnEnumArrayFilter<MdmServiceKind> smartMeteringApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartGridApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartThingsApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartLightingApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartNetworkApplicableServices, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                qb.AppendSelectQuery<XMNU>();

                qb.AddFilterClause(description, "DES");
                qb.AddFilterClause(application, "APPN");
                qb.AddFilterContainsClause(smartMeteringApplicableServices, "LKSSM");
                qb.AddFilterContainsClause(smartGridApplicableServices, "LKSSG");
                qb.AddFilterContainsClause(smartThingsApplicableServices, "LKSST");
                qb.AddFilterContainsClause(smartLightingApplicableServices, "LKSSL");
                qb.AddFilterContainsClause(smartNetworkApplicableServices, "LKSSN");

                qb.ApplyTopClause(maxItems);

                List<XMNU> items = qb.Search<XMNU>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<XMNU>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<XMNUEx> SearchForEx(TrnStringFilter description, TrnEnumArrayFilter<TrnApplicationKind> application, TrnEnumArrayFilter<MdmServiceKind> smartMeteringApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartGridApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartThingsApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartLightingApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartNetworkApplicableServices, TrnModelKeyArrayFilter<OPCKEY> opcKey, TrnEnumArrayFilter<MdmSwFeatureActivationStatus> functionsEnabled, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();
                qb.Append($@"select distinct XMNU.APPN, XMNU.KMN, XMNU.DES, XMNU.KMNP, XMNU.URL, XMNU.LKSSM, XMNU.LKSSG, XMNU.LKSST, XMNU.LKSSL, XMNU.LKSSN, XMNU.LMO, OCF.FAB, XMNU.ORD
                    from XMNU
                     left join OCF on OCF.FFU = CONCAT('T',XMNU.KMN) 
                    left join OPC on OPC.IDN = OCF.IDN and OPC.KOC = OCF.KOC ");
                qb.AddLine("where 1=1");

                qb.AddFilterClause(opcKey, "OCF");
                qb.AddFilterClause(description, "XMNU.DES");
                qb.AddFilterClause(application, "XMNU.APPN");
                qb.AddFilterContainsClause(smartMeteringApplicableServices, "XMNU.LKSSM");
                qb.AddFilterContainsClause(smartGridApplicableServices, "XMNU.LKSSG");
                qb.AddFilterContainsClause(smartThingsApplicableServices, "XMNU.LKSST");
                qb.AddFilterContainsClause(smartLightingApplicableServices, "XMNU.LKSSL");
                qb.AddFilterContainsClause(smartNetworkApplicableServices, "XMNU.LKSSN");
                qb.AddFilterClause(functionsEnabled, "OCF.FAB");

                qb.ApplyTopClause(maxItems);

                List<XMNUEx> items = qb.Search<XMNUEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<XMNUEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }

        public static List<XMNUEx> SearchForUser(LGNKEY keyLgn, TrnStringFilter kmn, bool forFavorite, TrnStringFilter description, TrnEnumArrayFilter<TrnApplicationKind> application, TrnEnumArrayFilter<MdmServiceKind> smartMeteringApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartGridApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartThingsApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartLightingApplicableServices, TrnEnumArrayFilter<MdmServiceKind> smartNetworkApplicableServices, TrnModelKeyArrayFilter<OPCKEY> keyOpc, TrnEnumArrayFilter<MdmSwFeatureActivationStatus> functionsEnabled, int maxItems, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();


                qb.Append("select distinct XMNU.APPN, XMNU.KMN, XMNU.DES, XMNU.KMNP, XMNU.URL, XMNU.LKSSM, XMNU.LKSSG, XMNU.LKSST, XMNU.LKSSL, XMNU.LKSSN, XMNU.LMO, OCF.FAB, XMNU.ORD");

                if (forFavorite)
                    qb.Append(", case when LGXMNUP.IDH is not null then 'X' else '' end FAV");

                qb.AddLine(@"
                    from XMNU
                    inner join OCF on OCF.FFU = CONCAT('T',XMNU.KMN)
                    inner join OPC on OPC.IDN = OCF.IDN and OPC.KOC = OCF.KOC
                    inner join OPE on OPE.IDN = OPC.IDN AND OPE.KOCW = OPC.KOC
                    inner join LGNOPE on LGNOPE.IDN = OPE.IDN AND LGNOPE.KOP = OPE.KOP
                    inner join LGN on LGN.IDH = LGNOPE.IDH AND LGN.KLGN = LGNOPE.KLGN ");

                qb.AddLine($"{(forFavorite ? "inner" : "left")} join LGXMNUP on LGXMNUP.IDH = LGN.IDH and LGXMNUP.KLGN = LGN.KLGN and LGXMNUP.APPN = XMNU.APPN and LGXMNUP.KMN = XMNU.KMN");

                qb.AddLine($"where LGN.IDH={keyLgn.IDH.GetParamValue()} and LGN.KLGN={keyLgn.KLGN.GetParamValue()}");

                qb.AddFilterClause(kmn, "XMNU.KMN");
                qb.AddFilterClause(description, "XMNU.DES");
                qb.AddFilterClause(application, "XMNU.APPN");
                qb.AddFilterContainsClause(smartMeteringApplicableServices, "OPE.LKS");
                qb.AddFilterContainsClause(smartMeteringApplicableServices, "XMNU.LKSSM");
                qb.AddFilterContainsClause(smartGridApplicableServices, "XMNU.LKSSG");
                qb.AddFilterContainsClause(smartThingsApplicableServices, "XMNU.LKSST");
                qb.AddFilterContainsClause(smartLightingApplicableServices, "XMNU.LKSSL");
                qb.AddFilterContainsClause(smartNetworkApplicableServices, "XMNU.LKSSN");
                qb.AddFilterClause(keyOpc, "OPC");
                qb.AddFilterClause(functionsEnabled, "OCF.FAB");

                qb.ApplyTopClause(maxItems);

                List<XMNUEx> items = qb.Search<XMNUEx>();
                return items;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<XMNUEx>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }
    }
}