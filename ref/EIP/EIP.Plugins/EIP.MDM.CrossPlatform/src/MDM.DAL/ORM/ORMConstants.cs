
﻿using System;

﻿using System.Diagnostics.CodeAnalysis;


namespace Terranova.EIP.Plugin.MDM.DAL.ORM
{
    [ExcludeFromCodeCoverage]
    public static class ORMConstants
    {
        public const string DefaultTammMobileAppVersion = "Nd";
        public const string DefaultTammMobileHandHeldDescription = "Nd";

        public const string DefaultTammMobileDEVICEID = "###";
        public const string DefaultKHHT = "###";

        public const string EnabledParameterFlag = "X";

        public const string StringBoolFlag = "X";

        public const string StringBoolTrueValue = "Y";
        public const string StringBoolFalseValue = "N";        

        public static DateTime DtenForCurrentMdmConfiguration = DateTime.MaxValue;

        public const string IDNForUnmappedItems = "####";
        public const string Key6DigitsForUnmappedItems = "######";
    }
}
