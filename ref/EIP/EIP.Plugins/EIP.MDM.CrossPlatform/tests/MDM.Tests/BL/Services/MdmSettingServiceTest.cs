using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCFG;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class MdmSettingServiceTest : MdmNonParallelTester
    {
        [Fact]
        public void MdmSettingServiceTest_Create()
        {
            using (var uow = DependencyResolverV1.GetMdmSettingUnitOfWorkV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    Action<MdmSettingV1, MdmSettingV1> validateSettings = (sett1, sett2) =>
                    {
                        Validate(sett1.Param, sett2.Param);
                        Validate(sett1.Configuration, sett2.Configuration);
                        Validate(sett1.HostId, sett2.HostId);
                    };

                    var settingItem = new MdmSettingV1() { Configuration = "test", HostId = "ServerName", Param = "Param1" };
                    var createdItem = uow.MdmSettingV1Service.Create(settingItem);
                    validateSettings(settingItem, createdItem);

                    settingItem.Configuration = "test2";
                    System.Threading.Thread.Sleep(1000); // Mandatory, wait 1 second because DTIN must be different of the previuos insert
                    createdItem = uow.MdmSettingV1Service.Create(settingItem);
                    validateSettings(settingItem, createdItem);

                    var qb = uow.CreateQueryBuilder();
                    qb.Append("select * from M_MDMCFG where PARAM = 'Param1' ");

                    List<M_MDMCFG> items = qb.Search<M_MDMCFG>();
                    AssertTrue(items.Count == 2, "M_MDMCFG <> 2");

                    var item = uow.MdmSettingV1Service.Load("Param1", "ServerName");
                    AssertTrue(item != null, "M_MDMCFG item insert not exist");
                    AssertTrue(item.Configuration == createdItem.Configuration, "M_MDMCFG created is not equal to loaded");

                    var before = M_MDMCFGDB.LoadValidConfiguration("Param1", "ServerName", uow);
                    AssertTrue(before.VALPARAM == createdItem.Configuration, "M_MDMCFG created is not equal to loaded");

                    settingItem = new MdmSettingV1() { Configuration = "", HostId = "ServerName", Param = "Param1" };
                    uow.MdmSettingV1Service.Create(settingItem);

                    var after = M_MDMCFGDB.Load(before, uow);
                    AssertTrue(after != null && after.DTEN != DateTime.MaxValue, "M_MDMCFG item insert not exist");

                    inTransaction.Cancel = true;
                });
            }
        }




    }
}