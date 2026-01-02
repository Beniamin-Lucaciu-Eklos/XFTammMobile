using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.Tamm.Mappers.Erp.V1.EIP.MDM
{
    public interface ISupplyPointMeterByReadingSign
    {
        Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_InputAsync(string idn, List<string> keyMassiveWorkOrders, DateTime datetimeRif, bool addSupplyPointGroupInfo, int maxItemsPerIteration, ITrnUnitOfWork uow, CancellationToken cancellationToken);
        Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_Production_Async(string idn, List<string> keyMassiveWorkOrders, DateTime datetimeRif, bool addSupplyPointGroupInfo, int maxItemsPerIteration, ITrnUnitOfWork uow, CancellationToken cancellationToken);
        Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_Exchange_Async(string idn, List<string> keyMassiveWorkOrders, DateTime datetimeRif, bool addSupplyPointGroupInfo, int maxItemsPerIteration, ITrnUnitOfWork uow, CancellationToken cancellationToken);
        
    }

    public class SupplyPointMeterByReadingSign : ISupplyPointMeterByReadingSign
    {
        public Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_InputAsync(string idn, 
            List<string> keyMassiveWorkOrders, DateTime currentDateTime, bool addSupplyPointGroupInfo, int maxItemsPerIteration, ITrnUnitOfWork uow, CancellationToken cancellationToken)
        {
            try
            {

                uow.Logger.WriteInfo("Recover supply point meter Input for automatic massive workorder - START");

                var qb = uow.CreateQueryBuilder();

                string mcamJoin = "";
                string mcamWhere = "";
                string utpar = "";
                if (keyMassiveWorkOrders.Count > 0)
                {
                    var kcams = keyMassiveWorkOrders.Select((t, i) =>
                    {
                        qb.AddParam($"@KCAM_{i}", keyMassiveWorkOrders[i]);
                        return $"@KCAM_{i}";
                    }).ToList();
                    
                    mcamJoin = $@"left join M_PROC CAM on MMU.IDN = CAM.IDN and MMU.CODMSE = CAM.CODMSE and UTE.CODUTE = CAM.CODUTE and CAM.KCAM in ({string.Join(",", kcams)})";

                    mcamWhere = "and CAM.IDN is null";
                }
                if (addSupplyPointGroupInfo)
                {
                    utpar = @$"left join UTPAR ON UTPAR.KUT = UTE.KUT and UTPAR.IDN = UTE.IDN and UTPAR.PAR = 'GRP' and 
                        UTPAR.DTIN = (select top 1 DTIN FROM UTPAR UTPARI where UTPARI.KUT = UTE.KUT and UTPARI.IDN = UTE.IDN and UTPARI.PAR = 'GRP'
                        and @DATE8 between UTPARI.DTIN and UTPARI.DTEN and UTPARI.DTEN = '99999999' order by UTPARI.DTIN desc)";
                }

                qb.AddLine($@"SELECT UTE.CODUTE, MMU.CODMSE
                                     {(addSupplyPointGroupInfo ? ", UTPAR.VAS as UTPAR_VAS" : "")}
                              FROM UTE
                              INNER JOIN MMU ON MMU.IDN = @IDN AND MMU.KUT = UTE.KUT AND MMU.DMOF = '99999999' --AND MMU.DTL IS NOT NULL                              
                              {mcamJoin}
                              INNER JOIN STE ON STE.IDN = @IDN AND STE.KST=UTE.KST
                              INNER JOIN CSE ON CSE.IDN = @IDN AND CSE.KCOM=UTE.KCOM
                              INNER JOIN PPR ON PPR.IDN = @IDN AND PPR.KPP = UTE.KPP AND PPR.FCAT = 'E'
                              
                              INNER JOIN MTM ON MTM.IDN = @IDN AND MTM.KTM = MMU.KTM AND MTM.TTM = 'E'
                              {utpar}
                              WHERE UTE.IDN = @IDN AND UTE.KS = 'E' --AND UTEP.IDN IS NULL


                              AND (
                                    NOT EXISTS (SELECT 1 FROM UTE UTEF WHERE UTEF.IDN = @IDN AND UTEF.KUTP = UTE.KUT)
                                    OR
                                    (   EXISTS (SELECT 1 FROM UTE UTEF
                                                INNER JOIN PPR ON PPR.IDN = @IDN AND PPR.KPP = UTEF.KPP AND PPR.FCAT IN ('C', 'P', 'F')
                                                WHERE UTEF.IDN = @IDN AND UTEF.KUTP = UTE.KUT)
                                        AND NOT EXISTS (SELECT 1 FROM UTZP
                                                INNER JOIN UTE UTEF ON UTEF.IDN = @IDN AND UTEF.KUT = UTZP.KUT AND UTEF.KUTP = UTE.KUT
                                                INNER JOIN PPR ON PPR.IDN = @IDN AND PPR.KPP = UTEF.KPP AND PPR.FCAT IN ('P', 'F')
                                                WHERE UTZP.IDN = @IDN AND UTZP.XIA IS NULL AND @DATE8 BETWEEN UTZP.DZPI AND UTZP.DZPE)
                                        AND NOT EXISTS (SELECT 1 FROM UTZ WHERE UTZ.IDN = @IDN AND UTZ.KUT = UTE.KUT AND UTZ.XIA IS NULL AND @DATE8 BETWEEN UTZ.DZON AND UTZ.DZOF)
                                    )
                                )



                              {mcamWhere}
                              ");

                qb.AddParam("IDN", idn);
                qb.AddParam("DATE8", currentDateTime, StringDateMode.yyyyMMdd);

                qb.ApplyTopClause(maxItemsPerIteration);


                var orms = qb.Search<SupplyPointMeterByReadingSignDataV1Orm>();

                return Task.FromResult(orms.Select(t => MapTo(t)).ToList());
            }
            catch (Exception ex)
            {
                uow.Logger.WriteError(ex);
                throw;
            }
            finally {
                uow.Logger.WriteInfo("Recover supply point meter Input for automatic massive workorder - END");
            }
        }

        public Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_Production_Async(string idn, List<string> keyMassiveWorkOrders, 
            DateTime currentDateTime, bool addSupplyPointGroupInfo, int maxItemsPerIteration, ITrnUnitOfWork uow, CancellationToken cancellationToken)
        {
            try
            {

                uow.Logger.WriteInfo("Recover supply point meter Output for automatic massive workorder - START");

                var qb = uow.CreateQueryBuilder();

                string mcamJoin = "";
                string mcamWhere = "";
                string utpar = "";
                if (keyMassiveWorkOrders.Count > 0)
                {
                    var kcams = keyMassiveWorkOrders.Select((t, i) =>
                    {
                        qb.AddParam($"@KCAM_{i}", keyMassiveWorkOrders[i]);
                        return $"@KCAM_{i}";
                    }).ToList();

                    mcamJoin = $@"left join M_PROC CAM on MMU.IDN = CAM.IDN and MMU.CODMSE = CAM.CODMSE and UTE.CODUTE = CAM.CODUTE and CAM.KCAM in ({string.Join(",", kcams)})";

                    mcamWhere = "and CAM.IDN is null";
                }
                if (addSupplyPointGroupInfo) {
                    utpar = @$"left join UTPAR ON UTPAR.KUT = UTE.KUT and UTPAR.IDN = UTE.IDN and UTPAR.PAR = 'GRP' and 
                        UTPAR.DTIN = (select top 1 DTIN FROM UTPAR UTPARI where UTPARI.KUT = UTE.KUT and UTPARI.IDN = UTE.IDN and UTPARI.PAR = 'GRP'
                        and @DATE8 between UTPARI.DTIN and UTPARI.DTEN and UTPARI.DTEN = '99999999' order by UTPARI.DTIN desc)";
                }
             
                qb.AddLine($@"

                                --//POD di produzione raggiungibili
                                SELECT  UTE.CODUTE, MMU.CODMSE
                                     {(addSupplyPointGroupInfo ? ", UTPAR.VAS as UTPAR_VAS" : "")}
                                FROM UTE
                                INNER JOIN MMU ON MMU.IDN = @IDN AND MMU.KUT = UTE.KUT AND MMU.DMOF = '99999999' --AND MMU.DTL IS NOT NULL
                                {mcamJoin}
                                INNER JOIN STE ON STE.IDN = @IDN AND STE.KST=UTE.KST
                                INNER JOIN CSE ON CSE.IDN = @IDN AND CSE.KCOM=UTE.KCOM
                                INNER JOIN PPR ON PPR.KPP = UTE.KPP AND PPR.IDN = UTE.IDN AND PPR.FCAT IN ('P', 'F')
                              
                                INNER JOIN MTM ON MTM.IDN = @IDN AND MTM.KTM = MMU.KTM AND MTM.TTM = 'E'
                                --LEFT JOIN MMS ON MMS.IDN = @IDN AND MMS.KMU=MMU.KMU AND MMS.DTEN='99999999'
                        
                                {utpar}
                                WHERE UTE.IDN = @IDN AND UTE.KS = 'E' 
                                      AND EXISTS (SELECT IDN FROM UTZP WHERE UTZP.IDN = @IDN AND UTZP.KUT = UTE.KUT AND UTZP.XIA IS NULL AND @DATE8 BETWEEN UTZP.DZPI AND UTZP.DZPE)
                                      AND NOT EXISTS (SELECT 1 FROM UTE U INNER JOIN PPR P ON P.IDN = @IDN AND P.KPP = U.KPP AND P.FCAT = 'X' WHERE U.IDN = @IDN AND U.KUTP = UTE.KUT)
                                {mcamWhere}

                              ");
   

                qb.AddParam("IDN", idn);
                qb.AddParam("DATE8", currentDateTime, StringDateMode.yyyyMMdd);

                qb.ApplyTopClause(maxItemsPerIteration);

                var orms = qb.Search<SupplyPointMeterByReadingSignDataV1Orm>();

                return Task.FromResult(orms.Select(t => MapTo(t)).ToList());
            }
            catch (Exception ex)
            {
                uow.Logger.WriteError(ex);
                throw;
            }
            finally {
                uow.Logger.WriteInfo("Recover supply point meter Output for automatic massive workorder - END");
            }
        }

        public Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_Exchange_Async(string idn, List<string> keyMassiveWorkOrders,
           DateTime currentDateTime, bool addSupplyPointGroupInfo, int maxItemsPerIteration, ITrnUnitOfWork uow, CancellationToken cancellationToken)
        {
            try
            {

                uow.Logger.WriteInfo("Recover supply point meter Output for automatic massive workorder - START");

                var qb = uow.CreateQueryBuilder();

                string mcamJoin = "";
                string mcamJoinP = "";
                string mcamWhere = "";
                string utpar = "";
                string utparP = "";
                if (keyMassiveWorkOrders.Count > 0)
                {
                    var kcams = keyMassiveWorkOrders.Select((t, i) =>
                    {
                        qb.AddParam($"@KCAM_{i}", keyMassiveWorkOrders[i]);
                        return $"@KCAM_{i}";
                    }).ToList();
                    mcamJoin = $@"left join M_PROC CAM on MMU.IDN = CAM.IDN and MMU.CODMSE = CAM.CODMSE and UTE.CODUTE = CAM.CODUTE and CAM.KCAM in ({string.Join(",", kcams)})";
                    mcamJoinP = $@"left join M_PROC CAM on MMU.IDN = CAM.IDN and MMU.CODMSE = CAM.CODMSE and UTEP.CODUTE = CAM.CODUTE and CAM.KCAM in ({string.Join(",", kcams)})";                
                    mcamWhere = "and CAM.IDN is null";
                }
                if (addSupplyPointGroupInfo)
                {
                    utpar = @$"left join UTPAR ON UTPAR.KUT = UTE.KUT and UTPAR.IDN = UTE.IDN and UTPAR.PAR = 'GRP' and 
                        UTPAR.DTIN = (select top 1 DTIN FROM UTPAR UTPARI where UTPARI.KUT = UTE.KUT and UTPARI.IDN = UTE.IDN and UTPARI.PAR = 'GRP'
                        and @DATE8 between UTPARI.DTIN and UTPARI.DTEN and UTPARI.DTEN = '99999999' order by UTPARI.DTIN desc)";

                    utparP = @$"left join UTPAR ON UTPAR.KUT = UTEP.KUT and UTPAR.IDN = UTEP.IDN and UTPAR.PAR = 'GRP' and 
                        UTPAR.DTIN = (select top 1 DTIN FROM UTPAR UTPARI where UTPARI.KUT = UTEP.KUT and UTPARI.IDN = UTEP.IDN and UTPARI.PAR = 'GRP'
                        and @DATE8 between UTPARI.DTIN and UTPARI.DTEN and UTPARI.DTEN = '99999999' order by UTPARI.DTIN desc)";
                }

                qb.AddLine($@"


                    select * from (
			                --Scambio
			     
                            SELECT top {maxItemsPerIteration} UTEP.CODUTE, MMU.CODMSE
                                 {(addSupplyPointGroupInfo ? ", UTPAR.VAS as UTPAR_VAS" : "")}
                            FROM  UTE 
                            INNER JOIN PPR ON PPR.KPP = UTE.KPP AND PPR.IDN = UTE.IDN AND PPR.FCAT = 'C'
                            INNER JOIN MMU MMUS ON MMUS.IDN = @IDN AND MMUS.KUT = UTE.KUT AND MMUS.DMOF = '99999999' --Per prendere in considerazione solo i casi in cui anche il POD di Scambio abbia la posa attiva
                            INNER JOIN MMU ON MMU.IDN = @IDN AND MMU.KUT = UTE.KUTP AND MMU.DMOF = '99999999'
                                 --AND MMU.DTL IS NOT NULL
                            INNER JOIN MTM ON MTM.IDN = @IDN AND MTM.KTM = MMU.KTM AND MTM.TTM = 'E'
                            INNER JOIN UTE UTEP ON UTEP.IDN = @IDN AND UTEP.KUT = UTE.KUTP
                            INNER JOIN PPR PPRP ON PPRP.IDN = @IDN AND PPRP.KPP = UTEP.KPP AND PPRP.FCAT = 'E'
                            INNER JOIN STE ON STE.IDN = @IDN AND STE.KST = UTEP.KST
                            INNER JOIN CSE ON CSE.IDN = @IDN AND CSE.KCOM = UTEP.KCOM
                            {mcamJoinP}
                            {utparP}
                            WHERE UTE.IDN = @IDN AND UTE.KS = 'E' 
                                AND EXISTS (SELECT IDN FROM UTZ WHERE UTZ.IDN = @IDN AND UTZ.KUT = UTE.KUTP AND UTZ.XIA IS NULL AND @DATE8 BETWEEN UTZ.DZON AND UTZ.DZOF)
                            {mcamWhere}
				            --Unità Telegestione Assorbimento

                            UNION ALL

                            SELECT top {maxItemsPerIteration}  UTE.CODUTE, MMU.CODMSE
                                 {(addSupplyPointGroupInfo ? ", UTPAR.VAS as UTPAR_VAS" : "")}
                             FROM UTE 
                            INNER JOIN PPR ON PPR.KPP = UTE.KPP AND PPR.IDN = UTE.IDN AND PPR.FCAT = 'X'
                            INNER JOIN UTE UTEP ON UTEP.IDN = @IDN AND UTEP.KUT = UTE.KUTP
                            INNER JOIN PPR PPRP ON PPRP.IDN = @IDN AND PPRP.KPP = UTEP.KPP AND PPRP.FCAT = 'E'
                            INNER JOIN MMU ON MMU.IDN = @IDN AND MMU.KUT = UTE.KUT AND MMU.DMOF = '99999999'
                                 --AND MMU.DTL IS NOT NULL
                            INNER JOIN MTM ON MTM.IDN = @IDN AND MTM.KTM = MMU.KTM AND MTM.TTM = 'E'
                            INNER JOIN STE ON STE.IDN = @IDN AND STE.KST = UTE.KST
                            INNER JOIN CSE ON CSE.IDN = @IDN AND CSE.KCOM = UTE.KCOM
                            {mcamJoin}
                            {utpar}
                            WHERE UTE.IDN = @IDN AND UTE.KS = 'E' 
                                AND EXISTS (SELECT IDN FROM UTZ WHERE UTZ.IDN = @IDN AND UTZ.KUT = UTEP.KUT AND UTZ.XIA IS NULL AND @DATE8 BETWEEN UTZ.DZON AND UTZ.DZOF)
                            {mcamWhere}
                            
                            UNION ALL
                            -- POD di Assorbimento con Padre Produzione
                            SELECT top {maxItemsPerIteration} UTEP.CODUTE, MMU.CODMSE
                                {(addSupplyPointGroupInfo ? ", UTPAR.VAS as UTPAR_VAS" : "")}
                            FROM UTE
                            INNER JOIN PPR ON PPR.KPP = UTE.KPP AND PPR.IDN = UTE.IDN AND PPR.FCAT = 'X'
                            INNER JOIN MMU MMUS ON MMUS.IDN = @IDN AND MMUS.KUT = UTE.KUT AND MMUS.DMOF = '99999999' --Per prendere in considerazione solo i casi in cui anche il POD di Scambio abbia la posa attiva
                            INNER JOIN MMU ON MMU.IDN = @IDN AND MMU.KUT = UTE.KUTP AND MMU.DMOF = '99999999'
                                 --AND MMU.DTL IS NOT NULL
                            INNER JOIN MTM ON MTM.IDN = @IDN AND MTM.KTM = MMU.KTM AND MTM.TTM = 'E'
                            INNER JOIN UTE UTEP ON UTEP.IDN = @IDN AND UTEP.KUT = UTE.KUTP
                            INNER JOIN PPR PPRP ON PPRP.IDN = @IDN AND PPRP.KPP = UTEP.KPP AND PPRP.FCAT IN ('P','F')
                            INNER JOIN STE ON STE.IDN = @IDN AND STE.KST = UTEP.KST
                            INNER JOIN CSE ON CSE.IDN = @IDN AND CSE.KCOM = UTEP.KCOM
                            {mcamJoinP}
                            {utparP}
                            WHERE UTE.IDN = @IDN AND UTE.KS = 'E' 
                                AND EXISTS (SELECT IDN FROM UTZP WHERE UTZP.IDN = @IDN AND UTZP.KUT = UTEP.KUT AND UTZP.XIA IS NULL AND @DATE8 BETWEEN UTZP.DZPI AND UTZP.DZPE)
                            {mcamWhere}
                    ) TBL
                ");
                qb.AddParam("IDN", idn);
                qb.AddParam("DATE8", currentDateTime, StringDateMode.yyyyMMdd);

                qb.ApplyTopClause(maxItemsPerIteration);

                var orms = qb.Search<SupplyPointMeterByReadingSignDataV1Orm>();

                return Task.FromResult(orms.Select(t => MapTo(t)).ToList());
            }
            catch (Exception ex)
            {
                uow.Logger.WriteError(ex);
                throw;
            }
            finally
            {
                uow.Logger.WriteInfo("Recover supply point meter Output for automatic massive workorder - END");
            }
        }

        private SupplyPointMeterByReadingSignDataV1 MapTo(SupplyPointMeterByReadingSignDataV1Orm input) {
            var result = new SupplyPointMeterByReadingSignDataV1();
            result.SupplyPointGroup = input.UTPAR_VAS;
            result.SupplyPointCode = input.CODUTE;
            result.DeviceSerialNumber = input.CODMSE;
            return result;
        }
    }
    internal class SupplyPointMeterByReadingSignDataV1Orm {

        public string CODUTE { get; set; }
        public string CODMSE { get; set; }
        public string UTPAR_VAS { get; set; }
    }
}
