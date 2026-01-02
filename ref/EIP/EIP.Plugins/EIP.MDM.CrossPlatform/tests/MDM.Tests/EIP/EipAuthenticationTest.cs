using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MdmSettings;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCFG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmSetting;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.EIP
{
    public class EipAuthenticationTest : MdmNonParallelTester
    {

        public static IEnumerable<object[]> GetEipAuthStoredTestData()
        {
            yield return new object[] { "auth@terranovasoftware.eu", "LAwwHU4oMBdPVltYVXI", TrnAuthenticationKind.Form, true };
            yield return new object[] { "abcdef", "123.%^?.M", TrnAuthenticationKind.Form, false };
            yield return new object[] { "abcdef", "ORw3AT0aHQ", TrnAuthenticationKind.ActiveDirectory, true };
        }

        //TODO [METRICS]
        [Theory, MemberData(nameof(GetEipAuthStoredTestData))]
        public void TestSaveLoadEipAuthentication(string username, string password, TrnAuthenticationKind authType, bool pwdEncrypted)
        {
            var context = TestContext;
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(context))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MDMCFG");

                    var authConfiguration = new EipAuthenticationConfigurationV1()
                    {
                        Username = username,
                        Password = password,
                        AuthenticationKind = authType,
                        IsPasswordEncrypted = pwdEncrypted
                    };
                    uow.Framework.SaveEipAuthenticationParameters(authConfiguration);

                    // LOAD auth parameters requiring the decryption
                    var loadedParams = uow.Framework.LoadEipAuthenticationParameters(true);

                    Assert.Equal(username, loadedParams.Username);
                    if (pwdEncrypted)
                    {
                        Assert.Equal(uow.Encryptor.Decrypt(password), loadedParams.Password);
                    }
                    else
                    {
                        Assert.Equal(password, loadedParams.Password);
                    }
                    Assert.Equal(authType, loadedParams.AuthenticationKind);

                    // LOAD auth parameters NOT requiring the decryption
                    loadedParams = uow.Framework.LoadEipAuthenticationParameters(false);

                    Assert.Equal(username, loadedParams.Username);
                    if (pwdEncrypted)
                    {
                        Assert.Equal(password, loadedParams.Password);
                    }
                    else
                    {
                        Assert.Equal(uow.Encryptor.Encrypt(password), loadedParams.Password);
                    }
                    Assert.Equal(authType, loadedParams.AuthenticationKind);

                    inTransaction.Cancel = true;
                });
            }
        }

        public static IEnumerable<object[]> GetEipAuthTestData()
        {
            yield return new object[] { "xyz", "zyx", false };
            yield return new object[] { "auth@terranovasoftware.eu", "auth#EIP#99999", true };
        }

        [Theory, MemberData(nameof(GetEipAuthTestData))]
        public void TestGetEipAuthenticationToken(string username, string password, bool expectedSuccess)
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    CleanUpDbTables(uow, "M_MDMCFG");

                    var authCfg = new EipAuthenticationConfigurationV1()
                    {
                        Username = username,
                        Password = password,
                        IsPasswordEncrypted = false,
                        AuthenticationKind = TrnAuthenticationKind.Form
                    };

                    var settings = new MdmSettingV1()
                    {
                        Param = MdmSwSettingConstants.ParamCodeForEipAuthentication,
                        Configuration = authCfg.SerializeAsJson(TestContext),
                        HostId = MdmConstants.AllHostsId
                    };
                    var orm = MdmSettingV1MappingHelper.Map(settings);
                    var result = M_MDMCFGDB.Create(orm, uow);

                    string token = null;
                    try
                    {
                        token = uow.Framework.GetEipAuthToken();
                        Assert.True(expectedSuccess);
                        Assert.True(!token.IsNullOrEmpty());
                    }
                    catch (Exception ex)
                    {
                        if (expectedSuccess)
                            Assert.True(false, ex.Message);
                    }

                    inTransaction.Cancel = true;
                });
            }
        }

        [Fact(Skip = "Used for manual tests")]
        public void GetTokenTest()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                uow.Transactional(inTransaction =>
                {
                    var token = uow.Framework.GetEipAuthToken();
                    Assert.True(!token.IsNullOrEmpty());
                });
            }
        }
    }
}
