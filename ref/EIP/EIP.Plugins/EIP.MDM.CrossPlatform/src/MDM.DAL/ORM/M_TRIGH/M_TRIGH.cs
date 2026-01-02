using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH
{
    [ExcludeFromCodeCoverage]
    public class M_TRIGHKEY : TrnModelKey
    {
        public const string Code = nameof(M_TRIGHKEY);

        protected override string GetCode() { return Code; }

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
    public class M_TRIGH : M_TRIGHKEY, ITrnModel
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key, depending on TYPT: device installation/removal => KMU, change of calling window => KSE, change of valve state => KSE, change of orphan state => KSE
        /// </summary>
        public string KSRC { get; set; }

        /// <summary>
        /// See M_TRIG.TSRC
        /// </summary>
        public string TSRC { get; set; }

        /// <summary>
        /// Type: see <see cref="MdmEventTriggerType"/>
        /// </summary>
        public string TYPT { get; set; }

        /// <summary>
        /// Trigger date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTT { get; set; }

        /// <summary>
        /// Action, see <see cref="MdmEventTriggerAction"/> 
        /// </summary>
        public string TACT { get; set; }
      
        /// <summary>
        /// Informations, depending on TYPT (additional content data serialized JSON)
        /// </summary>
        public string DAT { get; set; }

        /// <summary>
        /// Status: N = New, C = Completed, E = Error, X = Skipped
        /// </summary>
        public MdmEventTriggerStatus FST { get; set; }

        /// <summary>
        /// Error message
        /// </summary>
        public string FSTD { get; set; }

        /// <summary>
        /// Processing date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTP { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(IDN), IDN)
                .Add(nameof(KSRC), KSRC)
                .Add(nameof(TYPT), TYPT)
                .Add(nameof(TACT), TACT)
                .Add(nameof(DTT), DTT)
                .Add(nameof(DAT), DAT)
                .Add(nameof(FST), FST)
                .Add(nameof(FSTD), FSTD)
                .Add(nameof(DTP), DTP);
        }
    }
}