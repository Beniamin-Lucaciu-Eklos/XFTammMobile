using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public static class AbstractionsTypeCache
    {
        public static readonly Type TrnMaxLengthAttribute = typeof(TrnMaxLengthAttribute);
        public static readonly Type TrnMapAttribute = typeof(TrnMapAttribute);
        public static readonly Type StringDateAttribute = typeof(StringDateAttribute);
        public static readonly Type TrnLanguage = typeof(TrnLanguage);
        public static readonly Type ITrnDto = typeof(ITrnDto);
    }
}
