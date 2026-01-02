using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;
using Terranova.EIP.Plugin.MDM.DAL;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Security
{
    [Collection(NonParallelCollection)]
    public class SecurityTest : MdmNonParallelTester
    {
        [Fact]
        public void TestMdmDbUserCapabilities()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                var uc = new MdmDbUserCapabilities(uow.Context);
                var keyLgn = TrnModelKey.FromId<LGNKEY>(uow.Context.User.Id, uow.Context.Encryptor);

                ITrnModelKey nullKey = null;

                Assert.False(uc.CanAccessByIdh(null));
                Assert.False(uc.CanAccessByIdh(nullKey));
                Assert.False(uc.CanAccessByIdhKlgn(nullKey));
                Assert.False(uc.CanAccessByIdn(null));
                Assert.False(uc.CanAccessByIdn(nullKey));

                var keyLgmoh = new LGMOHKEY() { IDH = keyLgn.IDH, KLGN = keyLgn.KLGN };
                Assert.True(uc.CanAccessByIdh(keyLgmoh));
                Assert.True(uc.CanAccessByIdh(keyLgmoh.IDH));
                Assert.True(uc.CanAccessByIdhKlgn(keyLgmoh));
                Assert.False(uc.CanAccessByIdn(keyLgmoh));

                var keySinfo = TrnModelKey.FromId<SINFOKEY>(uow.Context.User.CompanyIdItems[0], uow.Encryptor);
                Assert.True(uc.CanAccessByIdn(keySinfo));
                Assert.True(uc.CanAccessByIdn(keySinfo.IDN));

                uc.ThrowIfCannotAccessByIdh(keyLgmoh.IDH);
                uc.ThrowIfCannotAccessByIdhKlgn(keyLgmoh);
                uc.ThrowIfCannotAccessByIdn(keySinfo.IDN);

                Assert.Throws<TrnUnauthorizedResourceException>(() => uc.ThrowIfCannotAccessByIdh(null));
                Assert.Throws<TrnUnauthorizedResourceException>(() => uc.ThrowIfCannotAccessByIdhKlgn(nullKey));
                Assert.Throws<TrnUnauthorizedResourceException>(() => uc.ThrowIfCannotAccessByIdn(null));
            }
        }

        [Fact]
        public void TestExtendedToken()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                SampleDto.PerformSampleLogin(uow);

                var user = new MdmUser()
                {
                    Id = "UserId"
                };
                user.CompanyIdItems.Add("0001");
                user.CompanyIdItems.Add("0002");

                var jsonUser = user.SerializeAsJson(uow.Context);
                List<Invoke.WSAUTHFrontend.TokenClaims> claims = new List<Invoke.WSAUTHFrontend.TokenClaims>();
                claims.Add(new Invoke.WSAUTHFrontend.TokenClaims() { Name = "mdm_acc", Value = jsonUser, IsCrypt = true });

                Invoke.WSAUTHFrontend.OutcomeClaims tokenExtended = Model.Auth.AuthLogic.AuthInvoke(o => o.TokenClaims(SampleDto.SampleToken, claims));

                Model.Auth.AuthToken authToken = Model.Auth.AuthToken.Load(tokenExtended.Token);
                List<Model.Auth.TokenClaims> deserializedClaims = authToken.Claims;

                MdmUser deserializedUser = deserializedClaims.First(x => x.Name == "mdm_acc").Value.DeserializeJson<MdmUser>(uow.Context);

                Assert.Equal(user.Id, deserializedUser.Id);
                Assert.Equal(user.CompanyIdItems[1], deserializedUser.CompanyIdItems[1]);
            }
        }
    }
}