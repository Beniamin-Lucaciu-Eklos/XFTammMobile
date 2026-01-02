using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XPERMISSIONS;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.ORM
{
    [Collection(NonParallelCollection)]
    public class XPERMISSIONSDBTest : MdmNonParallelTester
    {
        [Fact]
        public void XPERMISSIONSDB_LoadSearchUpdate()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    ITrnQueryBuilder qb = null;

                    qb = uow.CreateQueryBuilder();
                    qb.Append("delete from xpermissions");
                    qb.Execute();

                    var permissions = new List<XPERMISSIONS>
                    {
                        new XPERMISSIONS{ 
                            APPN = TrnApplicationKind.Web,
                            TYP = TrnSwFeatureKind.Editing,
                            IDPER = "ANF",
                            DAC = "DACTEST",
                            DES = "DESTEST",
                            ORD = 0
                        },

                        new XPERMISSIONS{
                            APPN = TrnApplicationKind.Web,
                            TYP = TrnSwFeatureKind.Special,
                            IDPER = "ANF",
                            DAC = "DACTEST",
                            DES = "DESTEST",
                            ORD = 0
                        },
                    };

                    //qb.Append("insert into XPERMISSIONS (APPN, TYP,IDPER,DAC,DES,ORD) values ('W', 'E', 'ANF', 'DACTEST', 'DESTEST', 0) , ('W', 'S', 'ANF', 'DACTEST', 'DESTEST', 0)");

                    XPERMISSIONSDB.BulkCreate(permissions, uow);                   

                    var appnFilter = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Web);
                    var typFilter = new TrnEnumArrayFilter<TrnSwFeatureKind>(new TrnSwFeatureKind[] { TrnSwFeatureKind.Special, TrnSwFeatureKind.Editing });
                    var desFilter = new TrnStringFilter() { Value = "DES", Mode = TrnFilterMode.Like };

                    List<XPERMISSIONS> xpermissionsList = XPERMISSIONSDB.Search(null, null, null, 0, uow);
                    Assert.True(xpermissionsList.Count() == 2);

                    typFilter = new TrnEnumArrayFilter<TrnSwFeatureKind>(new TrnSwFeatureKind[] { TrnSwFeatureKind.Special });
                    xpermissionsList = XPERMISSIONSDB.Search(appnFilter, typFilter, desFilter, 0, uow);
                    Assert.True(xpermissionsList.Count() == 1);

                    appnFilter = new TrnEnumArrayFilter<TrnApplicationKind>(TrnApplicationKind.Mobile);
                    xpermissionsList = XPERMISSIONSDB.Search(appnFilter, null, null, 0, uow);
                    Assert.True(xpermissionsList.Count() == 0);

                    inTransaction.Cancel = true;
                });
            }
        }
    }
}