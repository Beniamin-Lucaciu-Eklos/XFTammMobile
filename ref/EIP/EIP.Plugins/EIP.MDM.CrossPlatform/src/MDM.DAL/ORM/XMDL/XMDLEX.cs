using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL
{
    [ExcludeFromCodeCoverage]
    public class XMDLEXKEY : XMDL, ITrnModel
    {
        /// <summary>
        /// Company Id
        /// </summary>
        public string IDN { get; set; }

        protected override string[] GetKeys()
        {
            return base.GetKeys().Concat(new List<string> { KeyToString(IDN) }).ToArray();
        }

        public override void MapKeys(string[] keys)
        {
            base.MapKeys(keys);
            IDN = ToStringKey(keys[3]);
        }

        public override bool IsValid()
        {
            return base.IsValid() && IsKeyValid(IDN);
        }
    }

    [ExcludeFromCodeCoverage]
    public class XMDLEX : XMDLEXKEY
    {
        /// <summary>
        /// CFGNEG.VALPARAM
        /// </summary>
        [StringBool]
        public bool VALPARAM { get; set; }

        /// <summary>
        /// SINFO.DNE1
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }
    }
}