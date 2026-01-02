using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceFirmwareV1 : ITrnDto
    {
        public InternalDeviceFirmwareV1() { }

        public string Id { get; set; }

        public string CompanyId { get; set; }

        public string FileName { get; set; }

        public string ContentId { get; set; }

        public string Description { get; set; }

        public MdmDeviceFirmwareStatus Status { get; set; }

        public string HesProtocolCode { get; set; }

        public byte[] Content { get; set; }

        public DateTime? CreationDate { get; set; }

        public string LastEditingOperator { get; set; }

        public DateTime? LastUpdateDate { get; set; }

        public bool NeedAlignOnHes { get; set; }

        public DateTime? HesLastUpdate { get; set; }

        public string AdditionalInformation { get; set; }

        public DateTime? ProcessTag { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(FileName), FileName).Add(nameof(HesProtocolCode), HesProtocolCode);
        }
    }
}