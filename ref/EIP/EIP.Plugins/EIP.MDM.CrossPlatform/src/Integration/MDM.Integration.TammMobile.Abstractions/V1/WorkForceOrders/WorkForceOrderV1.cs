using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// A Work order (web interface)
    /// </summary>    
    [ExcludeFromCodeCoverage]
    public class WorkForceOrderV1 : WorkForceOrderReducedV1
    {
        /// <summary>
        /// Work force order
        /// </summary>
        [TrnMap(MdmProperty.WorkForceData)]
        public byte[] WorkForceData { get; set; }

        /// <summary>
        /// Work force order deadline
        /// </summary>
        [TrnMap(MdmProperty.DueDate)]
        public DateTime? DueDate { get; set; }


        /// <summary>
        /// Request operator note
        /// </summary>
        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }


        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString());
        }
    }
}