using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG
{
    [ExcludeFromCodeCoverage]
    public class M_TRIG_ALMPKEY : M_TRIG
    {
        public int? VAL { get; set; }

        public MdmAlarmType? TYP { get; set; }

        public string KSE { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(VAL), VAL)
                .Add(nameof(TYP), TYP)
                .Add(nameof(KSE), KSE);
        }
    }
}
