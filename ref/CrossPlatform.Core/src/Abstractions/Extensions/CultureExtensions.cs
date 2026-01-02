using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class CultureExtensions
{
    public static void SetAsAppDomainCultures(this string languageTag)
    {
        var culture = CultureInfo.GetCultureInfo(languageTag);

        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }

    public static TrnLanguage? ToTrnLanguageOrDefault(this string isoCode)
    {
        string twoLetterISOLanguageName = isoCode.SubstringSafe(0, 2)?.ToLower();

        if (!twoLetterISOLanguageName.IsNullOrWhiteSpace())
        {
            foreach (var langConstant in DBEnum.DBEnum<TrnLanguage>.GetConstants())
            {
                var attribute = langConstant.GetEnumCustomAttribute<TrnLanguage, TrnIsoCodeAttribute>();
                if (attribute?.Value?.StartsWith(twoLetterISOLanguageName, StringComparison.OrdinalIgnoreCase) ?? false)
                {
                    return langConstant;
                }
            }
        }

        return null;
    }

    public static string ToLanguageTag(this TrnLanguage language)
    {
        var isoCodeAttributeValue = language.GetIsoCode();
        return isoCodeAttributeValue;
    }

    public static CultureInfo ToCultureInfo(this TrnLanguage language)
    {
        string name = language.ToLanguageTag();
        var ci = CultureInfo.GetCultureInfo(name);
        return ci;
    }
}