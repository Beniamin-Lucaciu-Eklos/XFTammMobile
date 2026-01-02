using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.FileStorage
{
    [ExcludeFromCodeCoverage]
    public class UserFileKEY : TrnModelKey
    {
        public const string Code = "USERFILEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// User Id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Clear text file name
        /// </summary>
        public string Name { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(UserId), KeyToString(Name) };
        }

        public override void MapKeys(string[] keys)
        {
            UserId = ToStringKey(keys[0]);
            Name = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(UserId) && IsKeyValid(Name);
        }
    }

    public class UserFile : UserFileKEY, ITrnModel
    {
        public byte[] Content { get; set; }
    }
}
