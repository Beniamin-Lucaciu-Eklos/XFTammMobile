using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using TUFramework.TerranovaORM;

namespace Terranova.Tamm.Mappers.Erp.V1.EIP.MCDM
{
    public interface IMdmToMcdmExchange
    {
        Task SendSupplyPointTariffDataAsync(string idn, string kut, DateTime dta, IWeekTariffConfigurationV1 weekTariff, ITrnUnitOfWork uow, CancellationToken cancellationToken);
    }

    public class MdmToMcdmExchange : IMdmToMcdmExchange
    {
        public Task SendSupplyPointTariffDataAsync(string idn, string kut, DateTime dta, IWeekTariffConfigurationV1 weekTariff, ITrnUnitOfWork uow, CancellationToken cancellationToken)
        {
            try
            {

                uow.Logger.WriteInfo("SendSupplyPointTariffDataAsync - START");

                CheckInputParams(idn, kut, weekTariff);

                uow.Transactional(inTransaction =>
                {
                    ExecuteSQLQuery(uow, idn, kut, dta, weekTariff);
                });

                uow.Logger.WriteInfo("SendSupplyPointTariffDataAsync - END");

                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                uow.Logger.WriteError(ex);
                throw;
            }
        }

        private void ExecuteSQLQuery(ITrnUnitOfWork uow, string idn, string kut, DateTime dtRef, IWeekTariffConfigurationV1 weekTariff)
        {
            ITrnQueryBuilder qb = null;
#if DEBUG
            string sTempTableToReevaluated = "##_TR";
            string sTempTableNewID = "##_NR";
#else
            string sTempTableToReevaluated = "#_TR";
            string sTempTableNewID = "#_NR";
#endif
            int iRes = 0;
            string sUPD = DateTime.Now.PackDateTime();
            string sNextDTIN = null;
            try
            {
                bool bStandard = !weekTariff.HasCustomConfiguration();
                uow.Logger.WriteDebug("ExecuteSQLQuery - HasStandardConfiguration: " + bStandard);

                qb = uow.CreateQueryBuilder();

                qb.AddLine("IF object_id('TEMPDB.." + sTempTableToReevaluated + "') IS NOT NULL DROP TABLE " + sTempTableToReevaluated);
                qb.Execute();

                //Creo tabella temporanea dove verranno inseriti i periodi oggetti di modifica per cui sarà necessario ricalcolare i consumi
                qb.AddLine($"SELECT TOP 0 IDN, CAST(ID AS INT) ID, DTEN INTO {sTempTableToReevaluated} FROM M_CFT");
                qb.Execute();
                uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                uow.Logger.WriteDebug("ExecuteSQLQuery - Create Temp Table Empty: " + sTempTableToReevaluated);

                //Individuo periodo attivo alla data di riferimento
                qb.AddLine($"UPDATE M_CFT SET IDN = @IDN");
                qb.AddLine($"OUTPUT inserted.IDN, inserted.ID, inserted.DTEN into {sTempTableToReevaluated}");
                qb.AddLine($"FROM M_CFT");
                qb.AddLine($"WHERE IDN = @IDN AND KUT = @KUT AND @DTREF BETWEEN DTIN AND DTEN");
                qb.AddParam("IDN", idn);
                qb.AddParam("KUT", kut);
                qb.AddParam("DTREF", dtRef.PackDate());
                iRes = qb.Execute();
                uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                uow.Logger.WriteDebug("ExecuteSQLQuery - Fill Temp Table with periods: " + iRes + " elements");
                if (iRes == 0 && !bStandard)
                {
                    //Non esistono periodi sulla data di riferimento, controllo la presenza di un eventuale periodo successivo
                    qb.AddLine("SELECT TOP 1 DTIN FROM M_CFT WHERE IDN = @IDN AND KUT = @KUT AND DTIN > @DTREF ORDER BY DTIN");
                    qb.AddParam("IDN", idn);
                    qb.AddParam("KUT", kut);
                    qb.AddParam("DTREF", dtRef.PackDate());
                    sNextDTIN = qb.Load<string>();
                    uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                    uow.Logger.WriteDebug("ExecuteSQLQuery - Find Next Period: " + sNextDTIN);
                }

                //Chiudo periodo precedente alla data di riferimento -1 se data inizio <> data riferimento
                qb.AddLine($"UPDATE M_CFT SET M_CFT.DTEN = CONVERT(VARCHAR(8), DATEADD(D, -1, CAST(@DTREF AS datetime)), 112)");
                qb.AddLine($"FROM {sTempTableToReevaluated} T");
                qb.AddLine($"INNER JOIN M_CFT ON M_CFT.IDN = @IDN AND M_CFT.ID = T.ID AND M_CFT.DTIN <> @DTREF");
                qb.AddParam("IDN", idn);
                qb.AddParam("DTREF", dtRef.PackDate());
                iRes = qb.Execute();
                uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                uow.Logger.WriteDebug("ExecuteSQLQuery - Set DTEN Periods: " + iRes + " elements");

                //Elimino periodo se data inizio = data riferimento
                qb.AddLine($"DELETE M_CFR");
                qb.AddLine($"FROM {sTempTableToReevaluated} T");
                qb.AddLine($"INNER JOIN M_CFT ON M_CFT.IDN = @IDN AND M_CFT.ID = T.ID AND M_CFT.DTIN = @DTREF");
                qb.AddLine($"INNER JOIN M_CFR ON M_CFR.IDN = @IDN AND M_CFR.IDT = T.ID");
                qb.AddParam("IDN", idn);
                qb.AddParam("DTREF", dtRef.PackDate());
                iRes = qb.Execute();
                uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                uow.Logger.WriteDebug("ExecuteSQLQuery - Delete same periods Details: " + iRes + " elements");

                qb.AddLine($"DELETE M_CFT");
                qb.AddLine($"FROM {sTempTableToReevaluated} T");
                qb.AddLine($"INNER JOIN M_CFT ON M_CFT.IDN = @IDN AND M_CFT.ID = T.ID AND M_CFT.DTIN = @DTREF");
                qb.AddParam("IDN", idn);
                qb.AddParam("DTREF", dtRef.PackDate());
                iRes = qb.Execute();
                uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                uow.Logger.WriteDebug("ExecuteSQLQuery - Delete same periods Headers: " + iRes + " elements");

                if (!bStandard)
                {
                    qb.AddLine("IF object_id('TEMPDB.." + sTempTableNewID + "') IS NOT NULL DROP TABLE " + sTempTableNewID);
                    qb.Execute();

                    //Creo tabella temporanea dove verranno inseriti i nuovi record
                    qb.AddLine($"SELECT TOP 0 IDN, CAST(ID AS INT) ID INTO {sTempTableNewID} FROM M_CFT");
                    qb.Execute();
                    uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                    uow.Logger.WriteDebug("ExecuteSQLQuery - Create Temp Table Empty: " + sTempTableNewID);

                    //Inserisco nuovo periodo TESTATA
                    qb.AddLine($"INSERT INTO M_CFT (IDN, TYP, KUT, DTIN, DTEN, UPS, UPD)");
                    qb.AddLine($"OUTPUT inserted.IDN, inserted.ID into {sTempTableNewID}");
                    qb.AddLine($"SELECT @IDN, @TYP, @KUT, @DTIN, ISNULL(T.DTEN, @DTEN) DTEN, @UPS, @UPD");
                    qb.AddLine($"FROM SINFO");
                    qb.AddLine($"LEFT JOIN {sTempTableToReevaluated} T ON T.IDN = SINFO.IDN");
                    qb.AddLine($"WHERE SINFO.IDN = @IDN");
                    qb.AddParam("IDN", idn);
                    qb.AddParam("TYP", "P");
                    qb.AddParam("KUT", kut);
                    qb.AddParam("DTIN", dtRef.PackDate());
                    qb.AddParam("DTEN", !string.IsNullOrEmpty(sNextDTIN) ? sNextDTIN.UnpackDate().Value.AddDays(-1).PackDate() : "99999999");
                    qb.AddParam("UPS", "TAMM");
                    qb.AddParam("UPD", sUPD);
                    iRes = qb.Execute();
                    uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                    uow.Logger.WriteDebug("ExecuteSQLQuery - Insert new headers: " + iRes + " elements");

                    qb.AddLine($"INSERT INTO M_CFR (IDN, IDT, WDAY, SDAY, TYPF, CMIN, CMAX, UPS, UPD)");
                    qb.AddLine($"SELECT @IDN, T.ID IDT, X.WDAY, '####' SDAY, X.TYPF, X.CMIN, X.CMAX, @UPS, @UPD");
                    qb.AddLine($"FROM (");
                    foreach (var c in weekTariff.TariffConfigurations)
                    {
                        string sWday = null;
                        int icMIN = 1;
                        switch (c.Day.Value)
                        {
                            case MdmTariffDay.BeforeHoliday: sWday = "P"; break;
                            case MdmTariffDay.Holiday: sWday = "F"; break;
                            case MdmTariffDay.Monday: sWday = "1"; break;
                            case MdmTariffDay.Tuesday: sWday = "2"; break;
                            case MdmTariffDay.Wednesday: sWday = "3"; break;
                            case MdmTariffDay.Thursday: sWday = "4"; break;
                            case MdmTariffDay.Friday: sWday = "5"; break;
                            case MdmTariffDay.Saturday: sWday = "6"; break;
                            case MdmTariffDay.Sunday: sWday = "0"; break;
                        }

                        if (weekTariff.TariffConfigurations.IndexOf(c) > 0)
                        {
                            qb.AddLine($"UNION ALL");
                        }

                        List<TariffConfigurationV1> listConfig = c.Configurations.OrderBy(p => p.EndTime).ToList();
                        foreach (var cc in listConfig)
                        {
                            qb.AddLine($"SELECT '{idn}' IDN, '{sWday}' WDAY, 'F{cc.Code}' TYPF, {icMIN} CMIN, {Math.Ceiling(cc.EndTime.Value.TotalMinutes / 15)} CMAX");
                            if (listConfig.IndexOf(cc) != listConfig.Count - 1)
                            {
                                qb.AddLine($"UNION ALL");
                            }
                            icMIN = (int)Math.Ceiling(cc.EndTime.Value.TotalMinutes / 15) + 1;
                        }
                    }
                    qb.AddLine($") X");
                    qb.AddLine($"INNER JOIN {sTempTableNewID} T ON T.IDN = @IDN");
                    qb.AddParam("IDN", idn);
                    qb.AddParam("UPS", "TAMM");
                    qb.AddParam("UPD", sUPD);
                    iRes = qb.Execute();
                    uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                    uow.Logger.WriteDebug("ExecuteSQLQuery - Insert new details: " + iRes + " elements");
                }

                //Gestire i consumi calcolati su fasce spezzate
                //Inserisco in coda il ricalcolo per le curve
                qb.AddLine($"INSERT INTO M_QCGC (IDN, IDTF, IDPDE, FST, UPS, UPD)");
                qb.AddLine($"SELECT DISTINCT M.IDN, T.ID, M.ID, 'N' FST, @UPS, @UPD");
                qb.AddLine($"FROM {sTempTableToReevaluated} T");
                qb.AddLine($"INNER JOIN M_CGC C ON C.IDN = @IDN AND C.IDTF = T.ID");
                qb.AddLine($"INNER JOIN M_ILPDE M ON M.IDN = @IDN AND M.ID = C.IDPDE");
                qb.AddLine($"WHERE T.IDN = @IDN AND NOT EXISTS (SELECT Q.IDN FROM M_QCGC Q WHERE Q.IDN = @IDN AND Q.IDTF = T.ID AND Q.IDPDE = M.ID)");
                qb.AddParam("IDN", idn);
                qb.AddParam("UPS", "TAMM");
                qb.AddParam("UPD", sUPD);
                iRes = qb.Execute();
                uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                uow.Logger.WriteDebug("ExecuteSQLQuery - Insert new queue Reevaluated: " + iRes + " elements");

                if (!bStandard)
                {
                    //Gestire i consumi calcolati su fasce nuove inserite
                    //Inserisco in coda il ricalcolo per le curve
                    qb.AddLine($"INSERT INTO M_QCGC (IDN, IDTF, IDPDE, FST, UPS, UPD)");
                    qb.AddLine($"SELECT M.IDN, T.ID, M.ID, 'N' FST, @UPS, @UPD");
                    qb.AddLine($"FROM {sTempTableNewID} T");
                    qb.AddLine($"INNER JOIN M_CFT ON M_CFT.IDN = @IDN AND M_CFT.ID = T.ID");
                    qb.AddLine($"INNER JOIN MMU ON MMU.IDN = @IDN AND MMU.KUT = M_CFT.KUT AND MMU.DMON <= M_CFT.DTEN AND MMU.DMOF >= M_CFT.DTIN");
                    qb.AddLine($"INNER JOIN M_ILPDE M ON M.IDN = @IDN AND M.KMU = MMU.KMU AND M.FACT = 'X' AND M.DTQ BETWEEN M_CFT.DTIN AND M_CFT.DTEN");
                    qb.AddLine($"WHERE T.IDN = @IDN AND NOT EXISTS (SELECT Q.IDN FROM M_QCGC Q WHERE Q.IDN = @IDN AND Q.IDTF = T.ID AND Q.IDPDE = M.ID)");
                    qb.AddParam("IDN", idn);
                    qb.AddParam("UPS", "TAMM");
                    qb.AddParam("UPD", sUPD);
                    iRes = qb.Execute();
                    uow.Logger.WriteTrace("ExecuteSQLQuery - Executed qry: " + qb.LastQuery);
                    uow.Logger.WriteDebug("ExecuteSQLQuery - Insert new queue New: " + iRes + " elements");
                }
            }
            catch (Exception ex)
            {
                uow.Logger.WriteDbError(ex, TrnDataOperation.Insert, qb);
                throw;
            }
        }

        private void CheckInputParams(string idn, string kut, IWeekTariffConfigurationV1 weekTariff)
        {
            if (string.IsNullOrEmpty(idn))
            {
                throw new Exception("CheckInputParams - Missing Param: Idn");
            }

            if (string.IsNullOrEmpty(kut))
            {
                throw new Exception("CheckInputParams - Missing Param: Kut");
            }

            if (weekTariff is null)
            {
                throw new Exception("CheckInputParams - Missing Param: WeekTariff");
            }
            else
            {
                if (weekTariff.HasCustomConfiguration())
                {
                    if (weekTariff.TariffConfigurations.Count == 0)
                    {
                        throw new Exception("CheckInputParams - Missing Param: TariffConfigurations");
                    }
                    else if (weekTariff.TariffConfigurations.Any(p => !p.Day.HasValue))
                    {
                        throw new Exception("CheckInputParams - Missing Param Any: TariffConfigurations.Day");
                    }
                    else if (weekTariff.TariffConfigurations.Any(p => p.Configurations.Any(c => !("1|2|3|4|5|6").Contains(c.Code))))
                    {
                        throw new Exception("CheckInputParams - TariffCode Not Supported (range 1 to 6)");
                    }
                }
            }
        }

    }
}
