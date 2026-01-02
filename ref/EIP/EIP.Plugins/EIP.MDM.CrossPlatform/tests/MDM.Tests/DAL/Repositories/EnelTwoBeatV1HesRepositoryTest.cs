using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class EnelTwoBeatV1HesRepositoryTest : MdmParallelTester
    {
        /// <summary>
        /// RSA 256 Key (Enel SM-PR Token)
        /// </summary>
        [Fact]
        public void EnelTwoBeatV1HesRepository_GetSecurityKeyRSA256()
        {
            using (var uow = DependencyResolverV1.GetMdmV1UnitOfWork(TestContext))
            {
                const uint expiryDays = 10;
                DateTime dtExpected = DateTime.Now.AddDays(expiryDays).Date;

                EnelTwoBeatV1SecurityMaterialRepository repo = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };

                SecurityKeyV1 rsa256Item = repo.GetToken(MdmJwtTokenAlgorithm.RSA256, expiryDays);
                Assert.Equal(dtExpected, rsa256Item.Value.GetTokenExpireDateTimeOffset().DateTime.Date);

                SecurityKeyV1 hs256Item = repo.GetToken(MdmJwtTokenAlgorithm.HS256, expiryDays);
                Assert.Equal(dtExpected, hs256Item.Value.GetTokenExpireDateTimeOffset().DateTime.Date);
            }
        }

        [Fact]
        public void EnelTwoBeatV1HesRepository_ExtractExpirationDate()
        {
            string token = @"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTg2MzQxNzY2LCJpYXQiOjE1NTQ4MDU3NjZ9.d399kSb2Cb6kh4MRZhWU3FeXaq6g7wdrT4_hKd_Hhm0kzDEcD3fkzVKyp8lG - 2PuXhBVrYKAH - 8 - h2Ti1N6BGvcRYNRXSAc_s3J0DlnN8Z1 - fqdt654lh_o41fLK9PsMkBfKxMX5jk42FEp7rBXYDeU - 9hFgwk9RdXcrjsNbTnI2kqBJWh1W - ZNynDiQEzVt4fr1HMsoWxNeFxGBHV1vrvKE713yNbTiz81O78ehTNDSF0GEdP - G_AhoRBfc6TTsHM - tEZxCUCcWg0pIzR9HPDQ80SydtO - RT4wyN5dUyyUjcUaqzpKldPXVyj_Ae - _L3UCwJokEMGwUGo79RE - KW8Uzb1YAOxgQMsNStlSTCZXHaHafzioxlq1C1EMKr4H0xKDO2OSX3GlhWK0NVU1hkAVIMndXEJn_BRs0ZhFp5Qj98ojORdNhJMF0_skKdqb77PqrOV2Lmfffuf890L7ttmJEQHC5egB7yYyLP8a3_76Ino4GiORn9nTXlmZisW - K75giLZgbBjd0oJbh9g9ophh_nlUyY9HDF - UW - Xro2bCDaFyQ1fVpfTncXpUbIuei0JneWVwwZfYbM0AXGvFVicW36nrhEHnExl0SlwMqh8MDvczYZkEYnLaHC_8Aiei2wvPfwvowkN2CUkHWosGvNfVl - R3lvnq0Dc - AIVDgZhI";
            DateTime expected = DateTimeOffset.FromUnixTimeSeconds(1586341766).Date;

            var dtExpireDate = token.GetTokenExpireDateTimeOffset().Date;
            Assert.Equal(expected, dtExpireDate);
        }
    }
}