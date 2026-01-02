using DBEnum;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx
{

    public static class M_ALMSTATDB
    {
        public static MdmDataTable Search(TammAlarmChartType typeChart, MdmServiceKind service, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                Dictionary<string, Func<object, object>> mapper = new Dictionary<string, Func<object, object>>();
                switch (typeChart)
                {
                    case TammAlarmChartType.AlarmSource:
                        mapper.Add("Source", (val) => DBEnum<MdmAlarmSource>.ParseDBValue(val.ToString()));
                        mapper.Add("Type", (val) => DBEnum<MdmStatisticType>.ParseDBValue(val.ToString()));
                        qb.Append($"select SRC Source, TYP Type, sum(VAL) Value from M_ALMSTAT where KS = @KS and TYP in ('{MdmStatisticType.AlarmsOnGoingResolution.GetDBValue()}','{MdmStatisticType.AlarmsTobeSolved.GetDBValue()}') ");
                        qb.AddFilterClause(keySinfo, "M_ALMSTAT");
                        qb.Append($@"group by IDN,  SRC, TYP 
                                     order by IDN,  SRC, TYP");
                        break;
                    case TammAlarmChartType.AlarmCategory:
                        mapper.Add("Category", (val) => DBEnum<MdmAlarmCategory>.ParseDBValue(val.ToString()));
                        qb.Append($"select CAT Category, sum(VAL) Value         from M_ALMSTAT where KS = @KS and TYP in ('{MdmStatisticType.AlarmsTobeSolved.GetDBValue()}') ");
                        qb.AddFilterClause(keySinfo, "M_ALMSTAT");
                        qb.Append($@"group by CAT 
                                     order by CAT");
                        break;
                    case TammAlarmChartType.PhysicalDeliveryPointsCategory:
                        switch (service)
                        {
                            case MdmServiceKind.Electric:
                                mapper.Add("PhysicalCategory", (val) => MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(
                                    val.ToString(), null, null));
                                break;

                            case MdmServiceKind.Gas:
                                mapper.Add("PhysicalCategory", (val) => MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(
                                    null, val.ToString(), null));
                                break;

                            case MdmServiceKind.Water:
                                mapper.Add("PhysicalCategory", (val) => MdmRepositoryMappingV1Helper.MapPhysicalDeliveryPointsCategory(
                                    null, null, val.ToString()));
                                break;
                            default:
                                break;
                        }


                        mapper.Add("Type", (val) => DBEnum<MdmStatisticType>.ParseDBValue(val.ToString()));
                        qb.Append($"select FCAT PhysicalCategory, TYP Type, sum(VAL) Value from M_ALMSTAT where KS = @KS and TYP in ('{MdmStatisticType.MetersTobeSolved.GetDBValue()}', '{MdmStatisticType.MetersTotal.GetDBValue()}') ");
                        qb.AddFilterClause(keySinfo, "M_ALMSTAT");
                        qb.Append($@"group by FCAT, TYP 
                                     order by FCAT, TYP");
                        break;
                    case TammAlarmChartType.HesProtocolCode:
                        mapper.Add("Protocol", (val) => (val?.ToString()).MapCodeToDescription());
                        qb.Append($"select PRT Protocol, sum(VAL) Value      from M_ALMSTAT where KS = @KS and TYP in ('{MdmStatisticType.AlarmsTobeSolved.GetDBValue()}') ");
                        qb.AddFilterClause(keySinfo, "M_ALMSTAT");
                        qb.Append($@"group by PRT 
                                     order by PRT");
                        break;
                }


                qb.AddParam("KS", service.GetDBValue());

                var result = qb.ToMdmDataTable(mapper);

                return result;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_ALMSTAT>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }


    }

}