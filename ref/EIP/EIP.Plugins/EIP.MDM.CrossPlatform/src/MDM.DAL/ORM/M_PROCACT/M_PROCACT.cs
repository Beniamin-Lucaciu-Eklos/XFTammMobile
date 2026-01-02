using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG
{
    [ExcludeFromCodeCoverage]
    public class M_PROCACTKEY : TrnModelKey
    {
        public const string Code = nameof(M_PROCACTKEY);

        protected override string GetCode() { return Code; }

        [IdentityColumn]
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(ID) };
        }

        public override void MapKeys(string[] keys)
        {
            ID = ToLongKey(keys[0]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(ID);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_PROCACT : M_PROCACTKEY, ITrnModel
    {
        /// <summary>
        /// Action type, see <see cref="MdmWorkOrderAction"/> 
        /// </summary>
        public MdmWorkOrderAction TYPA { get; set; }

        /// <summary>
        /// Hes plugin type, see <see cref="MdmHesPluginKind"/> for managed values
        /// </summary>
        public string TYPPLG { get; set; }

        /// <summary>
        /// Action data, depending on TYPA  (additional content data serialized JSON)
        /// </summary>
        [Column(DbType.String)]
        public string DAT { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Process Key
        /// </summary>
        public string KPROC { get; set; }

        /// <summary>
        /// Activity key (M_PROCD key)
        /// </summary>
        public string DKEY { get; set; }


        /// <summary>
        /// Creation date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Processing tag
        /// </summary>
        public long? PTAG { get; set; }
    }

    public class M_PROCACTEx : M_PROCACT
    {
        /// <summary>
        /// M_PROC - Service
        /// </summary>
        public MdmServiceKind? M_PROC_KS { get; set; }
    }
}