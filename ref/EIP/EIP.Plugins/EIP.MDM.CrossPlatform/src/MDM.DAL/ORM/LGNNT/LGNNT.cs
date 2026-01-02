using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.RealTime.Notifications;
using Terranova.WebApi.IO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGNNT
{
    [ExcludeFromCodeCoverage]
    public class LGNNTKEY : TrnModelKey
    {
        public const string Code = "LGNNTKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Hierarchy ID
        /// </summary>
        public string IDH { get; set; }

        /// <summary>
        /// Key Table LGN
        /// </summary>
        public string KLGN { get; set; }

        /// <summary>
        /// Timestamp notification (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTNT { get; set; }

        /// <summary>
        /// Credentials, Export, Import, ...
        /// </summary>
        public TrnNotificationArea TYPNT { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDH), KeyToString(KLGN), KeyToString(DTNT, StringDateMode.yyyyMMddHHmmss), KeyEnumToString(TYPNT)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
            KLGN = ToStringKey(keys[1]);
            DTNT = ToDateTimeKey(keys[2], StringDateMode.yyyyMMddHHmmss);
            TYPNT = ToEnumKey<TrnNotificationArea>(keys[3]).Value;
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDH) && IsKeyValid(KLGN) && IsKeyValid(DTNT) && IsKeyValid(TYPNT);
        }
    }

    /// <summary>
    /// Notifications
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class LGNNT : LGNNTKEY, ITrnModel
    {
        /// <summary>
        /// Plugin Code: 'MDM' = TAMM Terranova, etc.
        /// </summary>
        public string PLG { get; set; }

        /// <summary>
        /// Notification Message
        /// </summary>
        [Column(DbType.String)]
        public string MSGNT { get; set; }

        /// <summary>
        /// Flag read: NULL = Not Read, 'X' = Read
        /// </summary>
        [StringBool()]
        public bool FRDNT { get; set; }

        /// <summary>
        /// Detail of Area: CredentialsExpired, OperationCompletedWithSuccess, OperationCompletedWithError,
        /// </summary>
        public TrnNotificationDetail DETNT { get; set; }

        /// <summary>
        /// Reference to LGMOH (Massive Operations History) (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTC { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(DETNT), DETNT)
                .Add(nameof(FRDNT), FRDNT)
                .Add(nameof(MSGNT), MSGNT);
        }
    }

    [ExcludeFromCodeCoverage]
    public class LGNNTEx : LGNNT
    {
        /// <summary>
        /// LGMOH - Filename
        /// </summary>
        public string NOM { get; set; }

        /// <summary>
        /// LGMOH - Format: kind of file, see <see cref="TrnWebApiFileKind"/>
        /// </summary>
        public TrnWebApiFileKind FMT { get; set; }
    }
}