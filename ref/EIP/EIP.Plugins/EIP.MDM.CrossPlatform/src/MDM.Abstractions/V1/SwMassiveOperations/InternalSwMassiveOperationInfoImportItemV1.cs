using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    [ExcludeFromCodeCoverage]
    public class InternalSwMassiveOperationInfoImportItemV1 : ITrnDto
    {
        public string Id { get; set; }
        public MdmMassiveOperationImportDataFileStatusKind Status { get; set; }
        public string Data { get; set; }
        public List<KeyValuePair<string, string>> File { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime CreationDate { get; set; }
        public string CreationOperator { get; set; }

    }
}