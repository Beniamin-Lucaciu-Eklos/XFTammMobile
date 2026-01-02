using System;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Tests.Dto;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Tests.Data
{
    public class SampleModelKey : TrnModelKey
    {
        public const string Code = "SampleModelKey";

        protected override string GetCode() { return Code; }

        public string IDH { get; set; }

        public SampleEnum SampleEnumValue { get; set; }

        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTG { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDH), KeyEnumToString(SampleEnumValue), KeyToString(DTG, StringDateMode.yyyyMMdd) };
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
            SampleEnumValue = ToEnumKey<SampleEnum>(keys[1]) ?? SampleEnum.First;
            DTG = ToDateTimeKey(keys[2], StringDateMode.yyyyMMdd);
        }

        public override bool IsValid()
        {
            return true;
        }
    }
}