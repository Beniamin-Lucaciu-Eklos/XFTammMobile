using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG
{
    [ExcludeFromCodeCoverage]
    public class M_TRIG_ALMP : M_TRIG
    {
        public int? VAL { get; set; }

        public MdmAlarmSource? SRC { get; set; }

        public MdmAlarmType? TYP { get; set; }

        public long? KALM { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTS { get; set; }

        public string KSE { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(VAL), VAL)
                .Add(nameof(SRC), SRC)
                .Add(nameof(TYP), TYP)
                .Add(nameof(KALM), KALM);
        }
    }
}
