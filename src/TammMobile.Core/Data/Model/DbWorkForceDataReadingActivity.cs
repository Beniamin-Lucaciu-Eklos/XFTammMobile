using System;
using DBEnum;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public enum WorkForceDataReadingActivityStatus
    {
        [DBValue("Not Completed")]
        NotCompleted,
        [DBValue("Completed")]
        Completed,
        [DBValue("Completed with errors")]
        CompletedWithErrors,
    }

    public class DbWorkForceDataReadingActivity
    {
        [Load(true)]
        [IdentityColumn()]
        public long Id { get; set; }

        [Load(true)]
        public string ActivitiesId { get; set; }

        [Load(true)]
        public string MassiveId { get; set; }

        [Load(true)]
        public string DeviceSerialNumber { get; set; }

        [Load(true)]
        public string SupplyPointCode { get; set; }

        [Load(true)]
        public string DeviceSecurityKey { get; set; }

        [Load(true)]
        public string PositionAddress { get; set; }

        [Load(true)]
        public string PositionMunicipality { get; set; }

        [Load(true)]
        public string ActivityData { get; set; }

        [Load(true)]
        public string OutcomeData { get; set; }

        [Load(true)]
        public WorkForceDataReadingActivityStatus Status { get; set; }

        [Load(true)]
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? SentDate { get; set; }

        [Load(true)]
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime CreationDate { get; set; }
    }
}
