using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCDADD;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class M_PROCDADDDBTest : MdmNonParallelTester
    {
        [Fact]
        public void TestM_PROCDADDCreateLoadSearchUpdate()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_PROC", "M_PROCDADD");

                    SampleDto.CreateSampleCompany(SampleORM.SampleIDN, uow);

                    M_PROC m_proc = SampleORM.BuildSampleM_PROC(new M_PROC()
                    {
                        IDN = SampleORM.SampleIDN,
                        FST = MdmWorkOrderStatus.New,
                        KS = MdmServiceKind.Gas
                    });

                    m_proc = M_PROCDB.Create(m_proc, uow);

                    var dkey = CommandV1MappingHelper.MapMdmCommandCodeToInternalCode(MdmCommandCode.Cancellation);

                    var m_procdadd = SampleORM.BuildSampleM_PROCDADD(new M_PROCDADD()
                    {
                        IDN = m_proc.IDN,
                        KPROC = m_proc.KPROC,
                        DKEY = dkey,
                        FST = MdmCommandStatus.Pending,
                        DTR = DateTime.Now,
                        DTRS = DateTime.Now,
                    });

                    Validate(m_procdadd, M_PROCDADDDB.Create(m_procdadd, uow), uow.Context);
                    Validate(m_procdadd, M_PROCDADDDB.Load(m_procdadd, uow), uow.Context);
                    Validate(m_procdadd, M_PROCDADDDB.LoadForInternalCommand(m_proc, m_procdadd, uow), uow.Context);
                    Validate(m_procdadd, M_PROCDADDDB.LoadForInternalCommandHes(m_proc, m_procdadd, uow), uow.Context);
                    Validate(m_procdadd, M_PROCDADDDB.Search(new TrnModelKeyArrayFilter<M_PROCDADDKEY>(m_procdadd, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault(), uow.Context);
                    Validate(m_procdadd, M_PROCDADDDB.Search(new TrnModelKeyArrayFilter<M_PROCDADDKEY>(m_procdadd, uow.Encryptor), new TrnModelKeyArrayFilter<M_PROCKEY>(m_proc, uow.Encryptor), null, null, null, null, null, null, null, null, null, null, null, null, 0, uow).FirstOrDefault(), uow.Context);
                    Validate(m_procdadd, M_PROCDADDDB.SearchForInternalCommandHes(new TrnModelKeyArrayFilter<M_PROCKEY>(m_proc, uow.Encryptor), null, null, null, null, null, 0, uow).FirstOrDefault(), uow.Context);

                    m_procdadd.FST = MdmCommandStatus.Completed;
                    Validate(m_procdadd, M_PROCDADDDB.Update(m_procdadd, uow), uow.Context);

                    inTransaction.Cancel = true;
                });
            }            
        }

        private void Validate(M_PROCDADD a, M_PROCDADD b, ITrnContext context)
        {
            AssertTrue(a != null && b != null
                && a.IsValid() && b.IsValid()
                && a.GetId(context.Encryptor) == b.GetId(context.Encryptor));
            Validate(a.DKEYL, b.DKEYL);
            Validate(a.HESTKT, b.HESTKT);
            Validate(a.HESTKTGRP, b.HESTKTGRP);
            Validate(a.KSE, b.KSE);
            AssertTrue(a.FST == b.FST);
            Validate(a.FSTD, b.FSTD);
            Validate(a.DTRS, b.DTRS);
            Validate(a.DATRS, b.DATRS);
            Validate(a.DTAR, b.DTAR);
            Validate(a.DATAR, b.DATAR);
            Validate(a.DTOR, b.DTOR);
            Validate(a.DATOR, b.DATOR);
            Validate(a.DTEX, b.DTEX);
            Validate(a.DAT, b.DAT);
            Validate(a.PTAG, b.PTAG);
        }
    }
}