using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin
{
    [ExcludeFromCodeCoverage]
    public class HesProtocolCodesUpdateOutcomeV1
    {
        public bool Result { get; set; }
        public string RawRequest { get; set; }

        public HesProtocolCodesUpdateOutcomeV1()
        {
            Result = false;
            RawRequest = null;
        }

        public HesProtocolCodesUpdateOutcomeV1(string rawRequest, bool result)
        {
            Result = result;
            RawRequest = rawRequest;
        }
    }
}
