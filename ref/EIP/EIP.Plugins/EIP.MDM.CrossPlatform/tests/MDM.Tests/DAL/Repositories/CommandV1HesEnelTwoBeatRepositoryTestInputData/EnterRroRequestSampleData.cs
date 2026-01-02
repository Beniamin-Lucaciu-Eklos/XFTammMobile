using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Xunit;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Tests.DAL.Repositories
{
    public class EnterRroRequestSampleData
    {
        public static readonly DateTime DefaultFromPeriod = new DateTime(2019, 11, 1, 0, 0, 0);
        public static readonly DateTime DefaultToPeriod = new DateTime(2019, 12, 5, 0, 0, 0);
        public static readonly DateTime DefaultFixedDay = new DateTime(2019, 11, 5, 0, 0, 0);

        public string CompanyInternalId { get; set; }

        public string SupplyPointCode { get; set; }

        public string MeterSerialNumber { get; set; }

        public string Code { get; set; }

        public MdmDataReadingFilterMode? Criteria { get; set; }

        public DateTime? FromPeriod { get; set; }

        public DateTime? ToPeriod { get; set; }

        public DateTime? Day { get; set; }

        public MdmDataReadingBillingPeriod? BillingPeriod { get; set; }

        public MdmElectricReadingSign? Sign { get; set; }

        public uint? NumberOfTokenValidityDays { get; set; }

        //public static IEnumerable<object[]> Parameters =>
        //new List<object[]>
        //{
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", MdmDataReadingCode.Totalizers, MdmDataReadingFilterMode.Equal, null, null, Day, null, MdmElectricReadingSign.Input, null }, // TestName = "Totalizers with Equal Criteria"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", MdmDataReadingCode.Totalizers, MdmDataReadingFilterMode.First, FromPeriod, ToPeriod, null, null, MdmElectricReadingSign.Input, null }, // TestName = "Totalizers with First Criteria"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", MdmDataReadingCode.Totalizers, MdmDataReadingFilterMode.Last, FromPeriod, ToPeriod, null, null, MdmElectricReadingSign.Output, null }, // TestName = "Totalizers with Last Criteria"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", MdmDataReadingCode.Totalizers, MdmDataReadingFilterMode.Billing, null, null, null, MdmDataReadingBillingPeriod.Last, MdmElectricReadingSign.Input, null }, //  TestName = "Totalizers with Billing Criteria"
        //    new object[] { "00D4", "IT005E00053283", "08T9M5C2416604029", MdmDataReadingCode.Totalizers, MdmDataReadingFilterMode.Current, null, null, Day, null, MdmElectricReadingSign.Input, null } // TestName = "Totalizers with Current Criteria"
        //};
    }

    public class EnterRroRequestTheoryData : TheoryData<EnterRroRequestSampleData>
    {
        public EnterRroRequestTheoryData()
        {
            Add(new EnterRroRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                Code = MdmDataReadingCode.Totalizers,
                Criteria = MdmDataReadingFilterMode.Billing,
                FromPeriod = null,
                ToPeriod = null,
                BillingPeriod = MdmDataReadingBillingPeriod.Last,
                Sign = MdmElectricReadingSign.Input
            });

            DateTime today = DateTime.Today;
            Add(new EnterRroRequestSampleData()
            {
                CompanyInternalId = "00D4",
                SupplyPointCode = "IT005E00053283",
                MeterSerialNumber = "08T9M5C2416604029",
                Code = MdmDataReadingCode.Totalizers,
                Criteria = MdmDataReadingFilterMode.Equal,
                FromPeriod = null,
                ToPeriod = null,
                Day = today.AddDays(-today.Day + 1),
                BillingPeriod = MdmDataReadingBillingPeriod.Last,
                Sign = MdmElectricReadingSign.Input
            });
        }
    }
}