using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public class InternalTammMobileReadingRawDataV1 : InternalReadingRawDataV1
    {
        public InternalTammMobileReadingRawDataV1()
        {
        }

        public InternalTammMobileReadingRawDataV1(TammMobileReadingRawDataV1 reading, DateTime receivingDate, MdmExternalDataSource source, Guid? requestId, int? orderIndex)
            :base(reading, source, requestId, orderIndex)
        {
            CompanyId = reading.CompanyId;
            Service = reading.Service;
            SupplyPointCode = reading.SupplyPointCode;
            ReceivingDate = receivingDate;
        }

        public string CompanyId { get; set; }

        public MdmServiceKind Service { get; set; }

        public string SupplyPointCode { get; set; }

        public DateTime ReceivingDate { get; set; }
    }
}
