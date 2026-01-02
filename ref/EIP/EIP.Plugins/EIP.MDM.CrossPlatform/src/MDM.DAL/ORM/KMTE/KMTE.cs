using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.KMTE
{
    [ExcludeFromCodeCoverage]
    public class KMTEKEY : TrnModelKey
    {
        public const string Code = "KMTEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// key
        /// </summary>
        public string KTE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(KTE) };
        }

        public override void MapKeys(string[] keys)
        {
            KTE = ToStringKey(keys[0]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(KTE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class KMTE : KMTEKEY, ITrnModel
    {
        /// <summary>
        /// GEMIS,GETIS,GESIS,GISM,GIST,GISS
        /// </summary>
        public string CODMTE { get; set; }

        /// <summary>
        /// Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Meter new generation
        /// </summary>
        public string X2G { get; set; }

        /// <summary>
        /// "M" Monofase - "T" Trifase Diretto - "S" Trifase Semidiretto
        /// </summary>
        public string FASE { get; set; }

        /// <summary>
        /// values that the 7th character of the serial number can take
        /// </summary>
        public string CODM { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(CODMTE), CODMTE)
                .Add(nameof(KS), KS);
        }
    }

    [ExcludeFromCodeCoverage]
    public class KMTEEx : KMTE
    {
        /// <summary>
        /// Key ref MTM
        /// </summary>
        public string KTM { get; set; }
    }
}