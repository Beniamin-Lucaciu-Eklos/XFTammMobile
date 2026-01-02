using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.Maps
{
    [ExcludeFromCodeCoverage]
    public class DBMeterMainInfo : TrnModelKey
    {
        public const string Code = "DBMeterMainInfo";

        protected override string GetCode() { return Code; }

        public string Id { get; set; }

        public string SerialNumber { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(Id), KeyToString(SerialNumber) };
        }

        public override void MapKeys(string[] keys)
        {
            Id = ToStringKey(keys[0]);
            SerialNumber = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(Id) && IsKeyValid(SerialNumber);
        }
    }
}
