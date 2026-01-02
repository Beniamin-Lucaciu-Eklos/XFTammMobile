using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions
{
    [ExcludeFromCodeCoverage]
    public class ElectricInterruptionExtendedV1: ElectricInterruptionV1
    {
        /// <summary>
        /// ReceivingDate
        /// </summary>
        [TrnMap(MdmProperty.ReceivingDate)]
        public DateTime ReceivingDate { get; set; }

        /// <summary>
        /// StandAloneCommandId
        /// </summary>
        [TrnMap(MdmProperty.StandAloneCommandId)]
        public string StandAloneCommandId { get; set; }
    }
}
