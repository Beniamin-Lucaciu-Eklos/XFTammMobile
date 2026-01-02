using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MTM
{
    [ExcludeFromCodeCoverage]
    public class MTMKEY : TrnModelKey
    {
        public const string Code = "MTMKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KTM { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KTM) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KTM = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KTM);
        }
    }

    [ExcludeFromCodeCoverage]
    public class MTM : MTMKEY, ITrnModel
    {
        /// <summary>
        /// Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DTM { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CODMTM { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string TTM { get; set; }

        /// <summary>
        /// If KS=E and TTM=E then TTF=X for use CCO and KP coefficient
        /// </summary>
        public string TTF { get; set; }

        /// <summary>
        /// Curve value outgoing
        /// </summary>
        public string CUU { get; set; }

        /// <summary>
        /// Curve value incoming
        /// </summary>
        public string CUI { get; set; }

        /// <summary>
        /// Measure's technology that allows the reduction in power
        /// </summary>
        public string XRD { get; set; }

        /// <summary>
        /// Key ref KMTE
        /// </summary>
        public string KTE { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).Add(nameof(KS), KS);
        }
    }
}