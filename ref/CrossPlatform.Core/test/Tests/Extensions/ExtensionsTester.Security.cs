//using System;
//using System.Collections.Generic;
//using System.Text;
//using Xunit;
//using Terranova.CrossPlatform.Core.Abstractions;
//using System.Threading.Tasks;

//namespace Terranova.CrossPlatform.Core.Tests
//{
//    public partial class ExtensionsTester
//    {
//        [Fact]
//        public void TestTokenExpirationDate()
//        {
//            string token = @"eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTg2MzQxNzY2LCJpYXQiOjE1NTQ4MDU3NjZ9.d399kSb2Cb6kh4MRZhWU3FeXaq6g7wdrT4_hKd_Hhm0kzDEcD3fkzVKyp8lG - 2PuXhBVrYKAH - 8 - h2Ti1N6BGvcRYNRXSAc_s3J0DlnN8Z1 - fqdt654lh_o41fLK9PsMkBfKxMX5jk42FEp7rBXYDeU - 9hFgwk9RdXcrjsNbTnI2kqBJWh1W - ZNynDiQEzVt4fr1HMsoWxNeFxGBHV1vrvKE713yNbTiz81O78ehTNDSF0GEdP - G_AhoRBfc6TTsHM - tEZxCUCcWg0pIzR9HPDQ80SydtO - RT4wyN5dUyyUjcUaqzpKldPXVyj_Ae - _L3UCwJokEMGwUGo79RE - KW8Uzb1YAOxgQMsNStlSTCZXHaHafzioxlq1C1EMKr4H0xKDO2OSX3GlhWK0NVU1hkAVIMndXEJn_BRs0ZhFp5Qj98ojORdNhJMF0_skKdqb77PqrOV2Lmfffuf890L7ttmJEQHC5egB7yYyLP8a3_76Ino4GiORn9nTXlmZisW - K75giLZgbBjd0oJbh9g9ophh_nlUyY9HDF - UW - Xro2bCDaFyQ1fVpfTncXpUbIuei0JneWVwwZfYbM0AXGvFVicW36nrhEHnExl0SlwMqh8MDvczYZkEYnLaHC_8Aiei2wvPfwvowkN2CUkHWosGvNfVl - R3lvnq0Dc - AIVDgZhI";
//            DateTime expected = DateTimeOffset.FromUnixTimeSeconds(1586341766).Date;

//            var dtExpireDate = token.GetTokenExpireDateTimeOffset().Date;
//            Assert.Equal(expected, dtExpireDate);
//        }
//    }
//}