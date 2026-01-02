using System;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data
{
    public class DbOperator
    {
        public string Id { get; set; }

        public string CompanyId { get; set; }

        public string CompanyName { get; set; }

        public string UserName { get; set; }

        public string EMail { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public string Language { get; set; }

        public string ProfileId { get; set; }

        [StringDate(14)]
        public DateTime PasswordExpirationDate { get; set; }
    }
}