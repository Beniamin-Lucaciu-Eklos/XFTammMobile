using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.LoadProfiles.QuarterHour;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class FunctionalLoadProfilesToBeSentToMDMMTester : MdmNonParallelTester
    {
        [Fact(DisplayName = "MDMM - load profiles to be sent with 'Electric exchange' meter")]
        public async Task FunctionalTest_LoadProfilesToBeSentToMDMM_1Gvs2G_WithElectricExchangeMeter()
        {
            using (var uow = DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(TestContext))
            {
                await uow.TransactionalAsync(async inTransaction =>
                {
                    CreateScenario(uow);

                    var massiveProcessorMarker = GetMdmMassiveProcessingMarkerForTest();

                    var service = uow.QuarterHourLoadProfileV1Service;

                    await service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync(2, 100, 100, 1, CancellationToken.None).ConfigureAwait(false);

                    WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync_MainMethodsForTest(massiveProcessorMarker, 2, uow);

                    inTransaction.Cancel = true;
                });
            }
        }

        /// <summary>
        /// - we only test the main methods of virtual service 
        /// - It's the only way to verify that the number of marked elements is correct 
        /// - virtual service: <see cref = "QuarterHourLoadProfileV1Service.WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync" />
        /// - methods: <see cref = "QuarterHourLoadProfileV1DbRepository.MarkForInsertIntoExportingTableOnlyExportMdmm" />, <see cref = "QuarterHourLoadProfileV1DbRepository.InsertIntoExportingTableOnlyExportMdmm" />
        /// </summary>
        private static void WorkFlowManager_PerformExportQuarterHourLoadProfileElaboratedAsync_MainMethodsForTest(MdmMassiveProcessingMarker massiveProcessorMarker, int markedItemsCountExpected, IMdmUnitOfWork uow)
        {
            var repoQuarterHour = new QuarterHourLoadProfileV1DbRepository() { UnitOfWork = uow };

            var marker = massiveProcessorMarker.GetNextNumeric();

            var markedItemsCount = repoQuarterHour.MarkForInsertIntoExportingTableOnlyExportMdmm(marker, 1000);

            Assert.True(markedItemsCount == markedItemsCountExpected, $"method {nameof(QuarterHourLoadProfileV1DbRepository.MarkForInsertIntoExportingTableOnlyExportMdmm)} marked {markedItemsCount} elements instead of {markedItemsCountExpected}");

            repoQuarterHour.InsertIntoExportingTableOnlyExportMdmm(marker, 1);

            var ilpqtItems = M_ILPQTDB.Search(uow);
            markedItemsCount = ilpqtItems.Count;
            Assert.True(markedItemsCount == markedItemsCountExpected, $"method {nameof(QuarterHourLoadProfileV1DbRepository.InsertIntoExportingTableOnlyExportMdmm)} exported {markedItemsCount} elements instead of {markedItemsCountExpected}");
        }

        /// <summary>
        /// - we only test the main methods of virtual service 
        /// - It's the only way to verify that the number of marked elements is correct 
        /// - virtual service: <see cref = "QuarterHourLoadProfileV1Service.WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync" />
        /// - methods: <see cref = "M_ILPQTDB.MarkItems" />, <see cref = "M_ILPQTDB.GetMarkedItemsForMdmm" />
        /// </summary>
        private static void WorkFlowManager_SendQuarterHourLoadProfileToMDMMAsync_MainMethodsForTest(MdmMassiveProcessingMarker massiveProcessorMarker, int markedItemsCountExpected, IMdmUnitOfWork uow)
        {
            var marker = massiveProcessorMarker.GetNextNumeric();

            var markedItemsCount = M_ILPQTDB.MarkItems(Abstractions.V1.Readings.MdmReadingDestinationType.MDMM, DateTime.Now, marker, 100, uow);

            Assert.True(markedItemsCount == markedItemsCountExpected, $"method {nameof(M_ILPQTDB.MarkItems)} marked {markedItemsCount} elements instead of {markedItemsCountExpected}");

            var ilpqtExItems = M_ILPQTDB.GetMarkedItemsForMdmm(marker, uow);
            markedItemsCount = ilpqtExItems.Count;

            Assert.True(markedItemsCount == markedItemsCountExpected, $"method {nameof(M_ILPQTDB.GetMarkedItemsForMdmm)}  marked {markedItemsCount} elements instead of {markedItemsCountExpected}");
        }

        private static MdmMassiveProcessingMarker GetMdmMassiveProcessingMarkerForTest()
        {
            var settings = new MdmMassiveProcessingMarkerSettings() { MinValue = 0, MaxValue = 100, CleanupHours = 0, };
            var massiveProcessorMarker = new MdmMassiveProcessingMarker(settings);
            return massiveProcessorMarker;
        }

        private static void CreateScenario(IMdmUnitOfWork uow)
        {
            try
            {
                CleanUpDbTables(uow, "M_ILPQT", "M_ILPQP", "M_ILPQ", "UTE", "CFGNEG", "UTPAR2G", "UTPAR", "KMTE", "MTM", "PPR", "MSE", "MMU", "UTE");

                var userCode = "IT************";

                var now = DateTime.Now;
                var yearMonth = now.AddMonths(-1).ToString("yyyyMM");

                ITrnQueryBuilder qb = null;
                qb = uow.CreateQueryBuilder();
                qb.Append($@"
                        insert into UTE (IDN, KUT, KS, CODUTE, CODUTE2, DUT, KUTP, KCOM, KPP, KTV, PWM, PWD, PRP, EMT, TEN, TTR, IND, CAP, CIT, PRO, TEL, FAX, KST, NCN, DTON, KOBETR, XMB, UBM, FAC, KAC, TELF, UNS, USP, NTE, DTMS, UPS, UPD, TGPS, POSX, POSY, DTVEP, DTPMS, DTMR) values ('{SampleORM.SampleIDN}', '068E68', 'E', '{userCode}', null, 'F***** R*******', null, '023091', '029', '002', 4.95, 4.95, null, 'M', '230', '**', 'V** ****, **', '37139', '*******', 'VR', null, null, '00153D', '35', '20211001', '0006E9', 'B', '*******', 'A', '01', '3358224586', 'abitazione', 'ee - domestico', 'Tipo Utenza: BT domestici', '20211220', 'QRY-MV', '202306161533', 'W', 10.9381, 45.4435, '20220613', '20211220', '20230801');
                        insert into UTE (IDN, KUT, KS, CODUTE, CODUTE2, DUT, KUTP, KCOM, KPP, KTV, PWM, PWD, PRP, EMT, TEN, TTR, IND, CAP, CIT, PRO, TEL, FAX, KST, NCN, DTON, KOBETR, XMB, UBM, FAC, KAC, TELF, UNS, USP, NTE, DTMS, UPS, UPD, TGPS, POSX, POSY, DTVEP, DTPMS, DTMR) values ('{SampleORM.SampleIDN}', '09DACD', 'E', 'S_{userCode}', null, null, '068E68', '023091', '02B', '002', 4.95, 4.95, null, 'M', '230', '**', 'V** ****, **, 35', '37139', '*******', 'VR', null, null, '00153D', '35', null, '0006E9', 'B', null, null, null, null, 'abitazione', 'ee - domestico', 'Tipo Utenza: ', '20211220', 'QRY-MV', '202306161533', 'W', 10.9381, 45.4435, null, null, '20230801');

                        insert into MMU (IDN, KMU, KUT, KSE, DMON, DMOF, CODMSE, CODMSE2, KTM, MOM, MAM, AAM, POM, NCM, LIM, FMS, DTL, PTL, UPS, UPD, NDM, PRT, KAPI, KASI, DTPL2G) values ('{SampleORM.SampleIDN}', '14FD5B', '068E68', '076DB8', '20211001', '99999999', '19E4E5LA100254443', '00254443', '11', 'GEMIS', 'ENEL', '2019', '10', '6', '0', 'I', '20211220', 'P', 'SchATEA', '202110011158', null, '0F', '1', '1', '20221002');
                        insert into MMU (IDN, KMU, KUT, KSE, DMON, DMOF, CODMSE, CODMSE2, KTM, MOM, MAM, AAM, POM, NCM, LIM, FMS, DTL, PTL, UPS, UPD, NDM, PRT, KAPI, KASI, DTPL2G) values ('{SampleORM.SampleIDN}', '1C6DAC', '09DACD', '076DB8', '20211001', '99999999', '19E4E5LA100254443', '00254443', '11', 'GEMIS', 'ENEL', '2019', '10', '6', '0', 'I', '20211220', 'P', 'SchATEA', '202110011158', null, '0F', '1', '1', null);

                        insert into MSE (IDN, KSE, KS, CODMSE, FMS, KAR, KTM, MOM, MAM, AAM, POM, NCM, LIM, UPS, UPD, CODMSE2, PRT, XMID, FCLM) values ('{SampleORM.SampleIDN}', '076DB8', 'E', '19E4E5LA100254443', 'I', null, '11', 'GEMIS', 'ENEL', '2019', '10', '6', '0', 'SchATEA', '202110011158', '00254443', '0F', 'X', 'B');

                        insert into PPR (IDN, KPP, DPP, IPP, CODRE, FTYPR, FCAT, CODNS, TTL_TCON) values ('{SampleORM.SampleIDN}', '029', 'MEGA - Prelievo', 'Rete', '-', 'E', 'E', 'PROVA', 'B');
                        insert into PPR (IDN, KPP, DPP, IPP, CODRE, FTYPR, FCAT, CODNS, TTL_TCON) values ('{SampleORM.SampleIDN}', '02B', 'MEGA - Scambio', 'Rete', '-', 'E', 'C', '000000', 'B');

                        insert into MTM (IDN, KTM, KS, DTM, CODMTM, TTM, XRD, KTE) values ('{SampleORM.SampleIDN}', '11', 'E', 'GEMIS', 'GEMIS', 'E', 'X', '01');

                        insert into KMTE (KTE, CODMTE, KS, X2G, FASE, CODM) values ('01', 'GEMIS', 'E', 'X', 'M', 'LK');

                        insert into UTPAR (IDN, PAR, KUT, DTIN, DTEN, VAS, UPS, UPD) values ('{SampleORM.SampleIDN}', 'TRT', '068E68', '20231001', '99999999', 'Orario', 'MCDM', '202309190000');
                        insert into UTPAR (IDN, PAR, KUT, DTIN, DTEN, VAS, UPS, UPD) values ('{SampleORM.SampleIDN}', 'TRT', '09DACD', '20220601', '99999999', 'Orario', 'SchATEA', '202206131247');

                        insert into UTPAR2G (IDN, KUT, DTIN, DTEN, KOB, DDOF) values ('{SampleORM.SampleIDN}', '068E68', '20230101', '99999999', '000102', '20210728');
                        insert into UTPAR2G (IDN, KUT, DTIN, DTEN, KOB, DDOF) values ('{SampleORM.SampleIDN}', '09DACD', '20230101', '99999999', '000102', '20210728');

                        insert into CFGNEG (IDN, PARAM, VALPARAM) values ('{SampleORM.SampleIDN}', 'CON1', 'X');
                        insert into CFGNEG (IDN, PARAM, VALPARAM) values ('{SampleORM.SampleIDN}', 'DECO', '20221001');

                        insert into M_ILPQ (IDN, KSE, DTQ, TYPQ, DTE, DTIM, RSRC, H0015, H0030, H0045, H0100, H0115, H0130, H0145, H0200, H0215, H0230, H0245, H0300, H0315, H0330, H0345, H0400, H0415, H0430, H0445, H0500, H0515, H0530, H0545, H0600, H0615, H0630, H0645, H0700, H0715, H0730, H0745, H0800, H0815, H0830, H0845, H0900, H0915, H0930, H0945, H1000, H1015, H1030, H1045, H1100, H1115, H1130, H1145, H1200, H1215, H1230, H1245, H1300, H1315, H1330, H1345, H1400, H1415, H1430, H1445, H1500, H1515, H1530, H1545, H1600, H1615, H1630, H1645, H1700, H1715, H1730, H1745, H1800, H1815, H1830, H1845, H1900, H1915, H1930, H1945, H2000, H2015, H2030, H2045, H2100, H2115, H2130, H2145, H2200, H2215, H2230, H2245, H2300, H2315, H2330, H2345, H2400, C0015, C0030, C0045, C0100, C0115, C0130, C0145, C0200, C0215, C0230, C0245, C0300, C0315, C0330, C0345, C0400, C0415, C0430, C0445, C0500, C0515, C0530, C0545, C0600, C0615, C0630, C0645, C0700, C0715, C0730, C0745, C0800, C0815, C0830, C0845, C0900, C0915, C0930, C0945, C1000, C1015, C1030, C1045, C1100, C1115, C1130, C1145, C1200, C1215, C1230, C1245, C1300, C1315, C1330, C1345, C1400, C1415, C1430, C1445, C1500, C1515, C1530, C1545, C1600, C1615, C1630, C1645, C1700, C1715, C1730, C1745, C1800, C1815, C1830, C1845, C1900, C1915, C1930, C1945, C2000, C2015, C2030, C2045, C2100, C2115, C2130, C2145, C2200, C2215, C2230, C2245, C2300, C2315, C2330, C2345, C2400, NCO, NCK, NCE, AVOL, FSTPV, DTPV, NCG) values 
                        ('{SampleORM.SampleIDN}', '076DB8', '{yearMonth}270000', 'APQ', '{yearMonth}281452', '{yearMonth}28145238', 'H', '98', '111', '117', '112', '115', '116', '110', '111', '109', '81', '62', '64', '62', '63', '61', '62', '64', '60', '64', '61', '64', '60', '63', '61', '61', '55', '51', '48', '43', '35', '15', '5', '80', '238', '271', '323', '296', '289', '291', '266', '202', '105', '96', '73', '18', '0', '0', '0', '16', '3', '5', '1', '0', '0', '0', '0', '1', '1', '0', '0', '0', '0', '0', '0', '0', '28', '216', '214', '163', '166', '148', '143', '146', '167', '170', '171', '192', '331', '248', '202', '82', '102', '139', '104', '116', '114', '119', '138', '131', '130', '126', '126', '129', '131', '133', '124', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '96', '0', '0', '9488', 'O', '{yearMonth}28145522', '0');
                        insert into M_ILPQ (IDN, KSE, DTQ, TYPQ, DTE, DTIM, RSRC, H0015, H0030, H0045, H0100, H0115, H0130, H0145, H0200, H0215, H0230, H0245, H0300, H0315, H0330, H0345, H0400, H0415, H0430, H0445, H0500, H0515, H0530, H0545, H0600, H0615, H0630, H0645, H0700, H0715, H0730, H0745, H0800, H0815, H0830, H0845, H0900, H0915, H0930, H0945, H1000, H1015, H1030, H1045, H1100, H1115, H1130, H1145, H1200, H1215, H1230, H1245, H1300, H1315, H1330, H1345, H1400, H1415, H1430, H1445, H1500, H1515, H1530, H1545, H1600, H1615, H1630, H1645, H1700, H1715, H1730, H1745, H1800, H1815, H1830, H1845, H1900, H1915, H1930, H1945, H2000, H2015, H2030, H2045, H2100, H2115, H2130, H2145, H2200, H2215, H2230, H2245, H2300, H2315, H2330, H2345, H2400, C0015, C0030, C0045, C0100, C0115, C0130, C0145, C0200, C0215, C0230, C0245, C0300, C0315, C0330, C0345, C0400, C0415, C0430, C0445, C0500, C0515, C0530, C0545, C0600, C0615, C0630, C0645, C0700, C0715, C0730, C0745, C0800, C0815, C0830, C0845, C0900, C0915, C0930, C0945, C1000, C1015, C1030, C1045, C1100, C1115, C1130, C1145, C1200, C1215, C1230, C1245, C1300, C1315, C1330, C1345, C1400, C1415, C1430, C1445, C1500, C1515, C1530, C1545, C1600, C1615, C1630, C1645, C1700, C1715, C1730, C1745, C1800, C1815, C1830, C1845, C1900, C1915, C1930, C1945, C2000, C2015, C2030, C2045, C2100, C2115, C2130, C2145, C2200, C2215, C2230, C2245, C2300, C2315, C2330, C2345, C2400, NCO, NCK, NCE, AVOL, FSTPV, DTPV, NCG) values
                        ('{SampleORM.SampleIDN}', '076DB8', '{yearMonth}270000', 'IPQ', '{yearMonth}281452', '{yearMonth}28145240', 'H', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '1', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '3', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '3', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '0', '96', '0', '0', '7', 'O', '{yearMonth}28145522', '0');

                        insert into M_ILPQP (FST, UCD, IDN, KSE, DTQ, TYPQ, DTE, RSRC, DTIM, NCO, NCK, NCE, NCG, AVOL, H0015, H0030, H0045, H0100, H0115, H0130, H0145, H0200, H0215, H0230, H0245, H0300, H0315, H0330, H0345, H0400, H0415, H0430, H0445, H0500, H0515, H0530, H0545, H0600, H0615, H0630, H0645, H0700, H0715, H0730, H0745, H0800, H0815, H0830, H0845, H0900, H0915, H0930, H0945, H1000, H1015, H1030, H1045, H1100, H1115, H1130, H1145, H1200, H1215, H1230, H1245, H1300, H1315, H1330, H1345, H1400, H1415, H1430, H1445, H1500, H1515, H1530, H1545, H1600, H1615, H1630, H1645, H1700, H1715, H1730, H1745, H1800, H1815, H1830, H1845, H1900, H1915, H1930, H1945, H2000, H2015, H2030, H2045, H2100, H2115, H2130, H2145, H2200, H2215, H2230, H2245, H2300, H2315, H2330, H2345, H2400, H2415, H2430, H2445, H2500, C0015, C0030, C0045, C0100, C0115, C0130, C0145, C0200, C0215, C0230, C0245, C0300, C0315, C0330, C0345, C0400, C0415, C0430, C0445, C0500, C0515, C0530, C0545, C0600, C0615, C0630, C0645, C0700, C0715, C0730, C0745, C0800, C0815, C0830, C0845, C0900, C0915, C0930, C0945, C1000, C1015, C1030, C1045, C1100, C1115, C1130, C1145, C1200, C1215, C1230, C1245, C1300, C1315, C1330, C1345, C1400, C1415, C1430, C1445, C1500, C1515, C1530, C1545, C1600, C1615, C1630, C1645, C1700, C1715, C1730, C1745, C1800, C1815, C1830, C1845, C1900, C1915, C1930, C1945, C2000, C2015, C2030, C2045, C2100, C2115, C2130, C2145, C2200, C2215, C2230, C2245, C2300, C2315, C2330, C2345, C2400, C2415, C2430, C2445, C2500, FSTPV, DTPV)
                        select 'D' as FST, '{yearMonth}28150000' as UCD, IDN, KSE, DTQ, TYPQ, DTE, RSRC, DTIM, NCO, NCK, NCE, NCG, AVOL, H0015, H0030, H0045, H0100, H0115, H0130, H0145, H0200, H0215, H0230, H0245, H0300, H0315, H0330, H0345, H0400, H0415, H0430, H0445, H0500, H0515, H0530, H0545, H0600, H0615, H0630, H0645, H0700, H0715, H0730, H0745, H0800, H0815, H0830, H0845, H0900, H0915, H0930, H0945, H1000, H1015, H1030, H1045, H1100, H1115, H1130, H1145, H1200, H1215, H1230, H1245, H1300, H1315, H1330, H1345, H1400, H1415, H1430, H1445, H1500, H1515, H1530, H1545, H1600, H1615, H1630, H1645, H1700, H1715, H1730, H1745, H1800, H1815, H1830, H1845, H1900, H1915, H1930, H1945, H2000, H2015, H2030, H2045, H2100, H2115, H2130, H2145, H2200, H2215, H2230, H2245, H2300, H2315, H2330, H2345, H2400, H2415, H2430, H2445, H2500, C0015, C0030, C0045, C0100, C0115, C0130, C0145, C0200, C0215, C0230, C0245, C0300, C0315, C0330, C0345, C0400, C0415, C0430, C0445, C0500, C0515, C0530, C0545, C0600, C0615, C0630, C0645, C0700, C0715, C0730, C0745, C0800, C0815, C0830, C0845, C0900, C0915, C0930, C0945, C1000, C1015, C1030, C1045, C1100, C1115, C1130, C1145, C1200, C1215, C1230, C1245, C1300, C1315, C1330, C1345, C1400, C1415, C1430, C1445, C1500, C1515, C1530, C1545, C1600, C1615, C1630, C1645, C1700, C1715, C1730, C1745, C1800, C1815, C1830, C1845, C1900, C1915, C1930, C1945, C2000, C2015, C2030, C2045, C2100, C2115, C2130, C2145, C2200, C2215, C2230, C2245, C2300, C2315, C2330, C2345, C2400, C2415, C2430, C2445, C2500, FSTPV, DTPV
                        from M_ILPQ
                        where IDN = '{SampleORM.SampleIDN}';
                    ");
                qb.Execute();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
