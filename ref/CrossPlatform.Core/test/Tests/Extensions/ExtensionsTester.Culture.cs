using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests
{
    public partial class ExtensionsTester
    {
        public static IEnumerable<object[]> BuildIsoCodeToTrnLanguageTestData()
        {
            yield return new object[] { "it-IT", TrnLanguage.IT };
            yield return new object[] { "it", TrnLanguage.IT };
            yield return new object[] { "en-US", TrnLanguage.EN };
            yield return new object[] { "en", TrnLanguage.EN };
            yield return new object[] { "en-CA", TrnLanguage.EN };
            yield return new object[] { "zh-CN", TrnLanguage.ZH };
            yield return new object[] { "zh", TrnLanguage.ZH };
            yield return new object[] { "fake", null };
            yield return new object[] { string.Empty, null };
            yield return new object[] { null, null };
        }

        [Theory, MemberData(nameof(BuildIsoCodeToTrnLanguageTestData))]
        public void CanConvertIsoCodeToTrnLanguage(string isoCode, TrnLanguage? expectedLanguage)
        {
            var language = isoCode.ToTrnLanguageOrDefault();

            Assert.True(expectedLanguage == language, $"isoCode '{isoCode}', expected '{expectedLanguage}', language '{language}'");
        }

        public static IEnumerable<object[]> BuildIsoCodeToTrnLanguageOrDefaultTestData()
        {
            yield return new object[] { "it-IT", TrnLanguage.ZH, TrnLanguage.IT };
            yield return new object[] { "it", TrnLanguage.ZH, TrnLanguage.IT };
            yield return new object[] { "en-US", TrnLanguage.ZH, TrnLanguage.EN };
            yield return new object[] { "en", TrnLanguage.ZH, TrnLanguage.EN };
            yield return new object[] { "en-CA", TrnLanguage.ZH, TrnLanguage.EN };
            yield return new object[] { "zh-CN", TrnLanguage.EN, TrnLanguage.ZH };
            yield return new object[] { "zh", TrnLanguage.EN, TrnLanguage.ZH };
            yield return new object[] { "fake", TrnLanguage.EN, TrnLanguage.EN };
            yield return new object[] { string.Empty, TrnLanguage.EN, TrnLanguage.EN };
            yield return new object[] { null, TrnLanguage.EN, TrnLanguage.EN };
        }

        [Theory, MemberData(nameof(BuildIsoCodeToTrnLanguageOrDefaultTestData))]
        public void CanConvertIsoCodeToTrnLanguageOrDefault(string isoCode, TrnLanguage defaultLanguage, TrnLanguage expectedLanguage)
        {
            var language = isoCode.ToTrnLanguageOrDefault() ?? defaultLanguage;

            Assert.True(expectedLanguage == language, $"isoCode '{isoCode}', default '{defaultLanguage}', expected '{expectedLanguage}', language '{language}'");
        }

        public static IEnumerable<object[]> BuildIsoCodeToTrnLanguageOrNotProvidedDefaultTestData()
        {
            yield return new object[] { "it-IT", TrnLanguage.IT };
            yield return new object[] { "it", TrnLanguage.IT };
            yield return new object[] { "en-US", TrnLanguage.EN };
            yield return new object[] { "en", TrnLanguage.EN };
            yield return new object[] { "en-CA", TrnLanguage.EN };
            yield return new object[] { "zh-CN", TrnLanguage.ZH };
            yield return new object[] { "zh", TrnLanguage.ZH };
            yield return new object[] { "fake", null };
            yield return new object[] { string.Empty, null };
            yield return new object[] { null, null };
        }

        [Theory, MemberData(nameof(BuildIsoCodeToTrnLanguageOrNotProvidedDefaultTestData))]
        public void CanConvertIsoCodeToTrnLanguageOrNotProvidedDefault(string isoCode, TrnLanguage? expectedLanguage)
        {
            var language = isoCode.ToTrnLanguageOrDefault();

            Assert.True(expectedLanguage == language, $"isoCode '{isoCode}', expected '{expectedLanguage}', language '{language}'");
        }
    }
}
