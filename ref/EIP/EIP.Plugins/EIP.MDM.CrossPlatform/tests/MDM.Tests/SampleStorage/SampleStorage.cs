using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public static readonly DateTime SampleDateTime = new DateTime(2019, 01, 01, 13, 14, 15, 678);
        public static readonly TimeZoneInfo SampleTimeZoneInfo = TrnDateTimeHelper.GetItalianTimeZoneInfo();
        public static readonly Guid SampleGuid1 = Guid.NewGuid();
    }
}