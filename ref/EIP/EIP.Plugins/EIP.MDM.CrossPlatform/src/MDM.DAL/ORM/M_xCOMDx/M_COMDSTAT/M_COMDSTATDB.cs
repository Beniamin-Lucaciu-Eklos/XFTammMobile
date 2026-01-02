using DBEnum;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx
{

    public static class M_COMDSTATDB
    {
        public static MdmDataTable Search(TammDeviceCommunicationChartType typeChart, DateTime day, MdmServiceKind service, TrnModelKeyArrayFilter<SINFOKEY> keySinfo, ITrnUnitOfWork uow)
        {
            ITrnQueryBuilder qb = null;
            try
            {
                qb = uow.CreateQueryBuilder();

                Dictionary<string, Func<object, object>> mapper = new Dictionary<string, Func<object, object>>();
                mapper.Add("Type", (val) => DBEnum<MdmDailyDeviceCommunicationOutcome>.ParseDBValue(val.ToString()));

                switch (typeChart)
                {
                    case TammDeviceCommunicationChartType.HesProtocolCode:
                        qb.Append($"select PRT Protocol, TYP Type, sum(VAL) Value from M_COMDSTAT where KS = @KS and DTLY = @DTLY ");
                        qb.AddFilterClause(keySinfo, "M_COMDSTAT");
                        qb.Append($@"group by IDN, PRT, TYP 
                                     order by IDN,  PRT, TYP");
                        break;
                    case TammDeviceCommunicationChartType.All:
                        qb.Append($"select TYP Type, sum(VAL) Value from M_COMDSTAT where KS = @KS and DTLY = @DTLY");
                        qb.AddFilterClause(keySinfo, "M_COMDSTAT");
                        qb.Append($@"group by IDN, TYP 
                                     order by IDN,  TYP");
                        break;
                    default:
                        break;
                }
                qb.AddParam("DTLY", day.ToString("yyyyMMdd"));
                qb.AddParam("KS", service.GetDBValue());

                var result = qb.ToMdmDataTable(mapper);

                return result;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError<M_COMDSTAT>(ex, TrnDataOperation.Select, qb);
                throw;
            }
        }


    }

}