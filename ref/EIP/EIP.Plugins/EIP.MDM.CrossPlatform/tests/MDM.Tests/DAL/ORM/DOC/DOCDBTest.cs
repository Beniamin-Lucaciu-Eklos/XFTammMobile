using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.DOC;
using TUFramework.TerranovaORM;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class DOCDBTest : MdmNonParallelTester
    {
        [Fact]
        public void DOCDB_CreateLoadSearchUpdate()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    DOC doc = SampleORM.BuildSampleDOC(uow.Context);

                    DOC createdDOC = DOCDB.Create(doc, uow);
                    if (!NotNullAndEquals(doc, createdDOC))
                        throw new InvalidOperationException("Create DOC failed!");

                    doc = createdDOC;

                    doc = DOCDB.Load(doc, uow);
                    if (doc == null)
                        throw new InvalidOperationException($"Load DOCE fails with IDN: {doc.IDN}, KDO: {doc.KDO}");

                    DOC searched = DOCDB.Search(null, new TrnStringFilter(doc.IDN), new TrnStringArrayFilter(new string[] { doc.REF.GetDbValue() }), new TrnStringFilter(doc.KRE), null, null, 0, uow).FirstOrDefault();
                    if (searched?.KDO != doc.KDO)
                        throw new InvalidOperationException($"Search DOC fails with IDN: {doc.IDN}, REF: {doc.REF}, KRE: {doc.KRE}");

                    doc.FIL = "Updated DOC.FIL";
                    DOC updatedDOC = DOCDB.Update(doc, uow);

                    if (!NotNullAndEquals(doc, updatedDOC))
                        throw new InvalidOperationException($"Update DOC fails with IDN: {doc.IDN}, KDO: {doc.KDO}");

                    DOCKEY docKey = new DOCKEY() { IDN = doc.IDN, KDO = doc.KDO };

                    if (DOCDB.Delete(docKey, uow) != 1)
                        throw new InvalidOperationException("Delete DOC failed");

                    inTransaction.Cancel = true;
                });
            }
        }

        private bool NotNullAndEquals(DOC a, DOC b)
        {
            return (a != null && b != null &&
                a.IDN == b.IDN &&
                a.KDO == b.KDO &&
                a.REF == b.REF &&
                a.KRE == b.KRE &&
                a.FIL == b.FIL &&
                a.TIT == b.TIT &&
                a.TYP == b.TYP &&
                a.FST == b.FST &&
                (a.PUB.HasValue == b.PUB.HasValue && a.PUB.Value.GetDbValue(StringDateMode.yyyyMMdd).Equals(b.PUB.Value.GetDbValue(StringDateMode.yyyyMMdd)) &&
                    a.DAT == b.DAT)
                );
        }
    }
}