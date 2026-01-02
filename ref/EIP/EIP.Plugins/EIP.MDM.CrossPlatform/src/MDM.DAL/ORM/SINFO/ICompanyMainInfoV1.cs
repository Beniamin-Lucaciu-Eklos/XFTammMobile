using System.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO
{
    public interface ICompanyMainInfoV1
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Company name
        /// </summary>
        [Column(DbType.String)]
        public string SINFO_DNE1 { get; set; }
    }
}
