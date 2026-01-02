using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using static Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator.MdmWorkforceSynchronizationEnums;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_FORNEX
{
    [ExcludeFromCodeCoverage]
    public class M_FORNEXKEY : TrnModelKey
    {
        public const string Code = "M_FORNEXKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// FORN Key
        /// </summary>
        public string KFO { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KFO)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KFO = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KFO);
        }
    }

    /// <summary>
    /// FORN (Work force Operator) extension
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_FORNEX : M_FORNEXKEY, ITrnModel
    {
        /// <summary>
        /// Marking timestamp (format yyMMddHHmmssfff)
        /// </summary>
        public Int64? PTAG { get; set; }

        /// <summary>
        /// Check values (Json): 
        /// * Description (FORN.RAG), 
        /// * Operational Unit Id list ( each element of the list is calculated from W8UP as W8UP.(IDN+KUO))
        /// </summary>
        public string VCHECK { get; set; }

        /// <summary>
        /// Date last edit (yyyyMMddHHmmss)
        /// </summary>
        public long UPD { get; set; }
    }

    /// <summary>
    /// FORN (Work force Operator) extension
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_FORNEX_FORN : M_FORNEX, ITrnModel
    {
        /// <summary>
        /// Description (FORN.RAG)
        /// </summary>
        public string RAG { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string EMC { get; set; }

        /// <summary>
        /// Company ID from FORN
        /// </summary>
        public string FORNIDN;

        /// <summary>
        /// Provider kind: M Materia prima Shipper, A Accertatori, I Installatori, O Operatori, T trasportatori, D Distributori, R Centri Responsabilità, X Fornitori servizi Esterni, 'G' se grossista
        /// </summary>
        public string FFO;
    }
}
