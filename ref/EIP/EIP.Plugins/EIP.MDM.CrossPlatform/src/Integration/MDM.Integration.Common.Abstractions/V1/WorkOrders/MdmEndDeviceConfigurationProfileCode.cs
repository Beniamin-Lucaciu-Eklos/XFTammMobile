using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    /// <summary>
    /// Profiles code of EndDeviceConfiguration Work order 
    /// </summary>
    [ExcludeFromCodeCoverage]
    public abstract class MdmEndDeviceConfigurationProfileCode
    {
        public const string ResourcePrefix = nameof(MdmEndDeviceConfigurationProfileCode);

        public const string ECD_P1 = "ECD_P1";
        public const string ECD_P1U = "ECD_P1U";
        public const string ECD_P2 = "ECD_P2";
        public const string ECD_P2U = "ECD_P2U";
        public const string ECD_P3 = "ECD_P3";
        public const string ECD_P3U = "ECD_P3U";
        public const string ECD_P4 = "ECD_P4";
        public const string ECD_P4U = "ECD_P4U";
        public const string ECD_P5 = "ECD_P5";
        public const string ECD_P5U = "ECD_P5U";
        public const string ECD_P6 = "ECD_P6";
        public const string ECD_P6U = "ECD_P6U";
        public const string ECD_P6_2 = "ECD_P6_2";
        public const string ECD_P6_3 = "ECD_P6_3";
        public const string ECD_P6_4 = "ECD_P6_4";
        public const string ECD_P6_5 = "ECD_P6_5";
        public const string ECD_P7 = "ECD_P7";
        public const string ECD_P7U = "ECD_P7U";
        public const string ECD_P7_2 = "ECD_P7_2";
        public const string ECD_P7_3 = "ECD_P7_3";
        public const string ECD_P7_4 = "ECD_P7_4";
        public const string ECD_P7_5 = "ECD_P7_5";
        public const string ECD_DIS = "ECD_DIS";

        public static readonly List<string> KnownEndDeviceConfigurationProfilesCode = new List<string> {
            ECD_P1,
            ECD_P1U,
            ECD_P2,
            ECD_P2U,
            ECD_P3,
            ECD_P3U,
            ECD_P4,
            ECD_P4U,
            ECD_P5,
            ECD_P5U,
            ECD_P6,
            ECD_P6U,
            ECD_P6_2,
            ECD_P6_3,
            ECD_P6_4,
            ECD_P6_5,
            ECD_P7,
            ECD_P7U,
            ECD_P7_2,
            ECD_P7_3,
            ECD_P7_4,
            ECD_P7_5,
            ECD_DIS,
        };

        public static readonly List<string> PairEndDeviceConfigurationProfilesCode = new List<string> {
            ECD_P1,
            ECD_P1U,
            ECD_P2,
            ECD_P2U,
            ECD_P3,
            ECD_P3U,
            ECD_P4,
            ECD_P4U,
            ECD_P5,
            ECD_P5U,
            ECD_P6,
            ECD_P6U,
            ECD_P6_2,
            ECD_P6_3,
            ECD_P6_4,
            ECD_P6_5,
            ECD_P7,
            ECD_P7U,
            ECD_P7_2,
            ECD_P7_3,
            ECD_P7_4,
            ECD_P7_5,
        };

        public static readonly List<string> UnpairEndDeviceConfigurationProfilesCode = new List<string> {
            ECD_DIS,
        };
    }
}
