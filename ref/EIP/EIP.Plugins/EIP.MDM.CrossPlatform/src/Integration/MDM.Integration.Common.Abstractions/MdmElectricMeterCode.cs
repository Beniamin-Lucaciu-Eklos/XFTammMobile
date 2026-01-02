using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmElectricMeterCode
    {
        public const string GISM = "GISM";
        public const string GIST = "GIST";
        public const string GISS = "GISS";
        public const string GEMIS = "GEMIS";
        public const string GETIS = "GETIS";
        public const string GESIS = "GESIS";


        public const string EnelDirect = nameof(EnelDirect);
        public const string EnelSemiDirect = nameof(EnelSemiDirect);


        public static readonly List<string> Enel1GMeterCodes = new List<string> { GISM, GIST, GISS };

        public static readonly List<string> Enel2GMeterCodes = new List<string> { GEMIS, GETIS, GESIS };
    }
}
