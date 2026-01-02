using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_ILPQDBRTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_ILPDQRSearch()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    MdmServiceKind service = MdmServiceKind.Electric;
                    DateTime to = DateTime.Now;
                    DateTime from = to.AddDays(-6);
                    MdmQuarterHourLoadProfileMeasureType measureType = MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export;
                    TrnStringFilter companyDescription = new TrnStringFilter() { Value = "companyDescription" };
                    TrnStringArrayFilter codute = new TrnStringArrayFilter() { Value = new List<string>() { "codute" } };
                    TrnStringFilter dut = new TrnStringFilter() { Value = "dut" };
                    TrnBooleanFilter isInstalledMeter = new TrnBooleanFilter() { Value = true };
                    TrnStringArrayFilter codmse = new TrnStringArrayFilter() { Value = new List<string>() { "codmse" } };
                    TrnStringArrayFilter meterBrand = new TrnStringArrayFilter() { Value = new List<string>() { "meterBrand" } };
                    TrnStringArrayFilter meterModel = new TrnStringArrayFilter() { Value = new List<string>() { "meterModel" } };
                    TrnStringArrayFilter meterHesProtocol = new TrnStringArrayFilter() { Value = new List<string>() { "meterHesProtocol" } };
                    TrnEnumArrayFilter<MdmPhysicalQuantityRangeKind> noGasPhysicalQuantityRange = null;
                    TrnEnumFilter<MdmPhysicalQuantityRangeKind> gasPhysicalQuantityRange = new TrnEnumFilter<MdmPhysicalQuantityRangeKind>() { Value = MdmPhysicalQuantityRangeKind.Low };
                    TrnEnumArrayFilter<MdmExternalDataSource> source = new TrnEnumArrayFilter<MdmExternalDataSource>() { Value = new List<MdmExternalDataSource>() { MdmExternalDataSource.Hes } };
                    TrnEnumArrayFilter<MdmSizeClassKind> meterSizeClass = new TrnEnumArrayFilter<MdmSizeClassKind>() { Value = new List<MdmSizeClassKind>() { MdmSizeClassKind.G10 } };
                    TrnEnumArrayFilter<MdmDeviceStatusKind> deviceStatus = new TrnEnumArrayFilter<MdmDeviceStatusKind>() { Value = new List<MdmDeviceStatusKind>() { MdmDeviceStatusKind.Available } };

                    var test = M_ILPQRDB.SearchforUTELoadProfileRejected(service, from, to, measureType, null, companyDescription, codute, dut, isInstalledMeter, codmse, meterBrand, meterModel, meterHesProtocol, noGasPhysicalQuantityRange, gasPhysicalQuantityRange, source, meterSizeClass, deviceStatus, 0, uow);

                    inTransaction.Cancel = true;
                },
                afterCommit => { },
                afterRollbackByError =>
                {
                    Assert.True(false, afterRollbackByError.Exception.Message);
                });
            }
        }
    }
}