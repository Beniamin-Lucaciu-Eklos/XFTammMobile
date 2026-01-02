using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.FileStorage
{
    [ExcludeFromCodeCoverage]
    public class TempUserFileKey : TrnModelKey
    {
        public const string Code = "TEMPUSERFILEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// User Id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Original file name
        /// </summary>
        public string OriginalName { get; set; }

        /// <summary>
        /// File name
        /// </summary>
        public string Name { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(UserId), KeyToString(OriginalName), KeyToString(Name) };
        }

        public override void MapKeys(string[] keys)
        {
            UserId = ToStringKey(keys[0]);
            OriginalName = ToStringKey(keys[1]);
            Name = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(UserId) && IsKeyValid(OriginalName) && IsKeyValid(Name);
        }
    }

    public class TempUserFile : TempUserFileKey, ITrnModel
    {
        public byte[] Content { get; set; }
    }
}
