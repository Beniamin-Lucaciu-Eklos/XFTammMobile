using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.Tamm.Mappers.Erp.V1.EIP.MCDM;
using Xunit;

namespace Terranova.Tamm.SharedLibraries.Test.Erp
{
    [Collection(NonParallelCollection)]
    public class McdmTester : TslTester
    {
        [Fact]
        public void TestSendSupplyPointTariffData_New()
        {
            bool bAssert = true;
            try
            {
                using var scope = Application.Services.CreateScope();

                using IMcdmExchangeUnitOfWork uow = GetMcdmExchangeUnitOfWork(scope);

                uow.Transactional(inTransaction =>
                {
                    #region BuildCase
                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AddLine("INSERT INTO SINFO (IDN) SELECT 'XXXX'");
                    qb.Execute();
                    #endregion

                    ExecuteNew(uow);

                    #region Assert
                    //Verifico che siano stati scritti i dati sul DB
                    qb.AddLine("SELECT M_CFT.IDN");
                    qb.AddLine("FROM M_CFT");
                    qb.AddLine("WHERE M_CFT.IDN = 'XXXX'");
                    qb.AddLine("AND M_CFT.KUT = 'XXXXXX'");
                    qb.AddLine("AND M_CFT.TYP = 'P'");
                    qb.AddLine("AND M_CFT.DTIN = '20210101'");
                    qb.AddLine("AND M_CFT.DTEN = '99999999'");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 1 AND CMAX = 12)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 13 AND CMAX = 20)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 21 AND CMAX = 48)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 49 AND CMAX = 64)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 65 AND CMAX = 72)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 73 AND CMAX = 96)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 1 AND CMAX = 32)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 33 AND CMAX = 40)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 41 AND CMAX = 52)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 53 AND CMAX = 76)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 77 AND CMAX = 80)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 81 AND CMAX = 96)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 1 AND CMAX = 20)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 21 AND CMAX = 43)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 44 AND CMAX = 60)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 61 AND CMAX = 96)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 1 AND CMAX = 24)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 25 AND CMAX = 48)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 49 AND CMAX = 62)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 63 AND CMAX = 96)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'P' AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 1 AND CMAX = 96)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 1 AND CMAX = 96)");

                    string s = qb.Load<string>();
                    if (string.IsNullOrEmpty(s))
                    {
                        bAssert = false;
                    }
                    #endregion

                    inTransaction.Cancel = true;
                });
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }

            Assert.True(bAssert);
        }

        [Fact]
        public void TestSendSupplyPointTariffData_Edit()
        {
            bool bAssert = true;

            try
            {
                using var scope = Application.Services.CreateScope();

                using IMcdmExchangeUnitOfWork uow = GetMcdmExchangeUnitOfWork(scope);

                uow.Transactional(inTransaction =>
                {
                    #region BuildCase
                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AddLine("INSERT INTO SINFO (IDN) SELECT 'XXXX'");
                    qb.Execute();
                    #endregion

                    ExecuteNew(uow);

                    ExecuteEdit(uow);

                    #region Assert
                    //Verifico che siano stati scritti i dati sul DB
                    qb.AddLine("SELECT ISNULL((");
                    qb.AddLine("    SELECT M_CFT.IDN");
                    qb.AddLine("    FROM M_CFT");
                    qb.AddLine("    WHERE M_CFT.IDN = 'XXXX'");
                    qb.AddLine("    AND M_CFT.KUT = 'XXXXXX'");
                    qb.AddLine("    AND M_CFT.TYP = 'P'");
                    qb.AddLine("    AND M_CFT.DTIN = '20210101'");
                    qb.AddLine("    AND M_CFT.DTEN = '20210131'");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 1 AND CMAX = 12)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 13 AND CMAX = 20)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 21 AND CMAX = 48)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 49 AND CMAX = 64)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 65 AND CMAX = 72)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 73 AND CMAX = 96)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 1 AND CMAX = 32)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 33 AND CMAX = 40)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 41 AND CMAX = 52)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 53 AND CMAX = 76)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 77 AND CMAX = 80)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 81 AND CMAX = 96)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 1 AND CMAX = 20)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 21 AND CMAX = 43)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 44 AND CMAX = 60)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 61 AND CMAX = 96)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 1 AND CMAX = 24)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 25 AND CMAX = 48)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 49 AND CMAX = 62)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 63 AND CMAX = 96)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'P' AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 1 AND CMAX = 96)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 1 AND CMAX = 96)");
                    qb.AddLine("), '#')");
                    qb.AddLine("UNION");
                    qb.AddLine("SELECT ISNULL((");
                    qb.AddLine("    SELECT M_CFT.IDN");
                    qb.AddLine("    FROM M_CFT");
                    qb.AddLine("    WHERE M_CFT.IDN = 'XXXX'");
                    qb.AddLine("    AND M_CFT.KUT = 'XXXXXX'");
                    qb.AddLine("    AND M_CFT.TYP = 'P'");
                    qb.AddLine("    AND M_CFT.DTIN = '20210201'");
                    qb.AddLine("    AND M_CFT.DTEN = '99999999'");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 1 AND CMAX = 18)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 19 AND CMAX = 28)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 29 AND CMAX = 60)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 61 AND CMAX = 67)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 68 AND CMAX = 72)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 73 AND CMAX = 96)");
                    qb.AddLine("), '#')");

                    List<string> s = qb.Search<string>();
                    if (s.Count == 0 || s.Count > 1)
                    {
                        bAssert = false;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(s[0]))
                        {
                            bAssert = false;
                        }
                    }
                    #endregion

                    inTransaction.Cancel = true;
                });
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }

            Assert.True(bAssert);
        }

        [Fact]
        public void TestSendSupplyPointTariffData_ReWrite()
        {
            bool bAssert = true;

            try
            {
                using var scope = Application.Services.CreateScope();

                using IMcdmExchangeUnitOfWork uow = GetMcdmExchangeUnitOfWork(scope);

                uow.Transactional(inTransaction =>
                {
                    #region BuildCase
                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AddLine("INSERT INTO SINFO (IDN) SELECT 'XXXX'");
                    qb.Execute();
                    #endregion

                    ExecuteNew(uow);

                    ExecuteEdit(uow);

                    ExecuteReWrite(uow);

                    #region Assert
                    //Verifico che siano stati scritti i dati sul DB
                    qb.AddLine("SELECT ISNULL((");
                    qb.AddLine("    SELECT M_CFT.IDN");
                    qb.AddLine("    FROM M_CFT");
                    qb.AddLine("    WHERE M_CFT.IDN = 'XXXX'");
                    qb.AddLine("    AND M_CFT.KUT = 'XXXXXX'");
                    qb.AddLine("    AND M_CFT.TYP = 'P'");
                    qb.AddLine("    AND M_CFT.DTIN = '20210101'");
                    qb.AddLine("    AND M_CFT.DTEN = '20210131'");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 1 AND CMAX = 96)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 1 AND CMAX = 96)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 1 AND CMAX = 96)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 4 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 1 AND CMAX = 96)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 1 AND CMAX = 96)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 6 AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 1 AND CMAX = 96)");
                    qb.AddLine("), '#')");
                    qb.AddLine("UNION");
                    qb.AddLine("SELECT ISNULL((");
                    qb.AddLine("    SELECT M_CFT.IDN");
                    qb.AddLine("    FROM M_CFT");
                    qb.AddLine("    WHERE M_CFT.IDN = 'XXXX'");
                    qb.AddLine("    AND M_CFT.KUT = 'XXXXXX'");
                    qb.AddLine("    AND M_CFT.TYP = 'P'");
                    qb.AddLine("    AND M_CFT.DTIN = '20210201'");
                    qb.AddLine("    AND M_CFT.DTEN = '99999999'");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 1 AND CMAX = 18)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 19 AND CMAX = 28)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 29 AND CMAX = 60)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 61 AND CMAX = 67)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 68 AND CMAX = 72)");
                    qb.AddLine("    AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 73 AND CMAX = 96)");
                    qb.AddLine("), '#')");

                    List<string> s = qb.Search<string>();
                    if (s.Count == 0 || s.Count > 1)
                    {
                        bAssert = false;
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(s[0]))
                        {
                            bAssert = false;
                        }
                    }
                    #endregion

                    inTransaction.Cancel = true;
                });
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }

            Assert.True(bAssert);
        }

        [Fact]
        public void TestSendSupplyPointTariffData_StandardConfig()
        {
            bool bAssert = true;
            try
            {
                using var scope = Application.Services.CreateScope();

                using IMcdmExchangeUnitOfWork uow = GetMcdmExchangeUnitOfWork(scope);

                uow.Transactional(inTransaction =>
                {
                    #region BuildCase
                    ITrnQueryBuilder qb = uow.CreateQueryBuilder();
                    qb.AddLine("INSERT INTO SINFO (IDN) SELECT 'XXXX'");
                    qb.Execute();
                    #endregion

                    ExecuteNew(uow);

                    ExecuteStandardConfig(uow);

                    #region Assert
                    //Verifico che siano stati scritti i dati sul DB
                    qb.AddLine("SELECT M_CFT.IDN");
                    qb.AddLine("FROM M_CFT");
                    qb.AddLine("WHERE M_CFT.IDN = 'XXXX'");
                    qb.AddLine("AND M_CFT.KUT = 'XXXXXX'");
                    qb.AddLine("AND M_CFT.TYP = 'P'");
                    qb.AddLine("AND M_CFT.DTIN = '20210101'");
                    qb.AddLine("AND M_CFT.DTEN = '20210531'");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 1 AND CMAX = 12)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 13 AND CMAX = 20)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 21 AND CMAX = 48)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 49 AND CMAX = 64)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 65 AND CMAX = 72)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 1 AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 73 AND CMAX = 96)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 1 AND CMAX = 32)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 33 AND CMAX = 40)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 41 AND CMAX = 52)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 53 AND CMAX = 76)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 77 AND CMAX = 80)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 2 AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 81 AND CMAX = 96)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 1 AND CMAX = 20)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F2' AND CMIN = 21 AND CMAX = 43)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F3' AND CMIN = 44 AND CMAX = 60)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 3 AND SDAY = '####' AND TYPF = 'F1' AND CMIN = 61 AND CMAX = 96)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 1 AND CMAX = 24)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 25 AND CMAX = 48)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 49 AND CMAX = 62)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 5 AND SDAY = '####' AND TYPF = 'F4' AND CMIN = 63 AND CMAX = 96)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'P' AND SDAY = '####' AND TYPF = 'F5' AND CMIN = 1 AND CMAX = 96)");
                    qb.AddLine("AND EXISTS(SELECT IDN FROM M_CFR WHERE M_CFR.IDN = 'XXXX' AND M_CFR.IDT = M_CFT.ID AND WDAY = 'F' AND SDAY = '####' AND TYPF = 'F6' AND CMIN = 1 AND CMAX = 96)");

                    string s = qb.Load<string>();
                    if (string.IsNullOrEmpty(s))
                    {
                        bAssert = false;
                    }
                    #endregion

                    inTransaction.Cancel = true;
                });
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }

            Assert.True(bAssert);
        }

        private void ExecuteNew(IMcdmExchangeUnitOfWork uow)
        {
            MdmToMcdmExchange exchanger = new MdmToMcdmExchange();

            string idn = "XXXX";
            string kut = "XXXXXX";
            DateTime dta = new DateTime(2021, 1, 1);
            IWeekTariffConfigurationV1 weekTariff = new WeekTariffConfigurationV1();

            List<DayTariffConfigurationV1> listDayTariffConfigurationV1 = new List<DayTariffConfigurationV1>();

            DayTariffConfigurationV1 d = new DayTariffConfigurationV1();

            d.Day = MdmTariffDay.Monday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(3, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(5, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "3", EndTime = new TimeSpan(12, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "4", EndTime = new TimeSpan(16, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "5", EndTime = new TimeSpan(18, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "6", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Tuesday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(8, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(10, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "3", EndTime = new TimeSpan(13, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "4", EndTime = new TimeSpan(19, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "5", EndTime = new TimeSpan(20, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "6", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Wednesday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(5, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(10, 35, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "3", EndTime = new TimeSpan(14, 50, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Friday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "4", EndTime = new TimeSpan(6, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "4", EndTime = new TimeSpan(12, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "4", EndTime = new TimeSpan(15, 30, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "4", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.BeforeHoliday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "5", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Holiday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "6", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            weekTariff.TariffConfigurations = listDayTariffConfigurationV1;

            CancellationToken cancellationToken = CancellationToken.None;
            exchanger.SendSupplyPointTariffDataAsync(idn, kut, dta, weekTariff, uow, cancellationToken);
        }

        private void ExecuteEdit(IMcdmExchangeUnitOfWork uow)
        {
            MdmToMcdmExchange exchanger = new MdmToMcdmExchange();

            string idn = "XXXX";
            string kut = "XXXXXX";
            DateTime dta = new DateTime(2021, 2, 1);
            IWeekTariffConfigurationV1 weekTariff = new WeekTariffConfigurationV1();

            List<DayTariffConfigurationV1> listDayTariffConfigurationV1 = new List<DayTariffConfigurationV1>();

            DayTariffConfigurationV1 d = new DayTariffConfigurationV1();

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Holiday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(24, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(18, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "3", EndTime = new TimeSpan(16, 45, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "4", EndTime = new TimeSpan(15, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "5", EndTime = new TimeSpan(07, 0, 0) });
            d.Configurations.Add(new TariffConfigurationV1() { Code = "6", EndTime = new TimeSpan(04, 30, 0) });
            listDayTariffConfigurationV1.Add(d);

            weekTariff.TariffConfigurations = listDayTariffConfigurationV1;

            CancellationToken cancellationToken = CancellationToken.None;
            exchanger.SendSupplyPointTariffDataAsync(idn, kut, dta, weekTariff, uow, cancellationToken);
        }

        private void ExecuteReWrite(IMcdmExchangeUnitOfWork uow)
        {
            MdmToMcdmExchange exchanger = new MdmToMcdmExchange();

            string idn = "XXXX";
            string kut = "XXXXXX";
            DateTime dta = new DateTime(2021, 1, 1);
            IWeekTariffConfigurationV1 weekTariff = new WeekTariffConfigurationV1();

            List<DayTariffConfigurationV1> listDayTariffConfigurationV1 = new List<DayTariffConfigurationV1>();

            DayTariffConfigurationV1 d = new DayTariffConfigurationV1();

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Monday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "1", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Tuesday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "2", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Wednesday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "3", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Thursday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "4", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Friday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "5", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            d = new DayTariffConfigurationV1();
            d.Day = MdmTariffDay.Saturday;
            d.Configurations = new List<TariffConfigurationV1>();
            d.Configurations.Add(new TariffConfigurationV1() { Code = "6", EndTime = new TimeSpan(24, 0, 0) });
            listDayTariffConfigurationV1.Add(d);

            weekTariff.TariffConfigurations = listDayTariffConfigurationV1;

            CancellationToken cancellationToken = CancellationToken.None;
            exchanger.SendSupplyPointTariffDataAsync(idn, kut, dta, weekTariff, uow, cancellationToken);
        }

        private void ExecuteStandardConfig(IMcdmExchangeUnitOfWork uow)
        {
            MdmToMcdmExchange exchanger = new MdmToMcdmExchange();

            string idn = "XXXX";
            string kut = "XXXXXX";
            DateTime dta = new DateTime(2021, 6, 1);
            IWeekTariffConfigurationV1 weekTariff = new WeekTariffConfigurationV1();
            weekTariff.TariffConfigurations = new List<DayTariffConfigurationV1>();
            weekTariff.TariffCode = "001";

            CancellationToken cancellationToken = CancellationToken.None;
            exchanger.SendSupplyPointTariffDataAsync(idn, kut, dta, weekTariff, uow, cancellationToken);
        }
    }
}
