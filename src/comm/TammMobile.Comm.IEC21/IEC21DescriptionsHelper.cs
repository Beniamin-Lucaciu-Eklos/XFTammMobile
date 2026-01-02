using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = TammMobile.Resources.ResourcesHelper;
using Terranova.CrossPlatform.Core.Abstractions;
using TammMobile.Core;

namespace TammMobile.Comm.IEC21
{
    //TMBL unify with others
    public static class IEC21DescriptionsHelper
    {
        public static string GetValueAsString(object value, bool bytesAsAscii)
        {
            string stringValue = value.ValueToString(bytesAsAscii);
            return stringValue;
        }

        public static string GetValueAsString(bool value)
        {
            return ClientResources.GetResourceString(value ? "Enabled" : "Disabled");
        }

        public static string GetValueAsString(DateTime? value)
        {
            return value.FormatAsUIDateTime();
        }
    }
}
