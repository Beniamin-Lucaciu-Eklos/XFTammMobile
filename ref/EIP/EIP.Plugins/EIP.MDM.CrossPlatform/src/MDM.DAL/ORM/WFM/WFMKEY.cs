using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.WFM
{
    [ExcludeFromCodeCoverage]
    public class WFMKEY
    {
        public const int IdLength = 14;

        /// <summary>
        /// Holding ID
        /// </summary>
        public string IDH { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        public string GetId()
        {
            string[] idParts = new string[IdLength];

            idParts[0] = IDN[3].ToString();
            idParts[1] = IDH[0].ToString();
            idParts[2] = IDN[1].ToString();
            idParts[3] = IDN[1].ToString();
            idParts[4] = IDN[2].ToString();
            idParts[5] = IDN[0].ToString();
            idParts[6] = IDH[1].ToString();
            idParts[7] = IDH[0].ToString();
            idParts[8] = IDH[1].ToString();
            idParts[9] = IDN[3].ToString();
            idParts[10] = IDH[0].ToString();
            idParts[11] = IDN[2].ToString();
            idParts[12] = IDN[0].ToString();
            idParts[13] = IDN[3].ToString();

            string id = idParts.SafeJoin();
            return id;
        }

        public static IEnumerable<WFMKEY> FromId<T>(IEnumerable<string> id)
        {
            var items = new List<WFMKEY>();

            id?.Each(x => items.Add(FromId(x)));

            return items;
        }

        public static WFMKEY FromId(string id)
        {
            WFMKEY dto;

            if (!id.IsNullOrEmpty())
            {
                dto = new WFMKEY();
                dto.IDH = $"{id.SubstringSafe(1, 1)}{id.SubstringSafe(6, 1)}";
                dto.IDN = $"{id.SubstringSafe(12, 1)}{id.SubstringSafe(2, 1)}{id.SubstringSafe(4, 1)}{id.SubstringSafe(9, 1)}";
            }
            else
                dto = new WFMKEY();

            return dto;
        }

        public bool IsValid()
        {
            return !IDH.IsNullOrEmpty() && !IDN.IsNullOrEmpty();
        }
    }
}