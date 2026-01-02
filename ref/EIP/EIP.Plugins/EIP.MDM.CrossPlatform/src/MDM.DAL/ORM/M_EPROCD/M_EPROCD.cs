using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_EPROCD
{
    /// <summary>
    /// Processes: details of Macro-phase Execution
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_EPROCD
    {
        /// <summary>
        /// External Ticket
        /// </summary>
        [StringGuid]
        public Guid HESTKT { get; set; }
        /// <summary>
        /// External Group Ticket
        /// </summary>
        [StringGuid]
        public Guid? HESTKTGRP { get; set; }

        /// <summary>
        /// Outcome receiving date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTOR { get; set; }

        /// <summary>
        /// Serialized Json outcome received 
        /// </summary>
        public string DATOR { get; set; }

        /// <summary>
        /// Processing tag (calculated as a date in yyMMddHHmmssfff format)
        /// </summary>
        public long? PTAG { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(HESTKT), HESTKT)
                .Add(nameof(DTOR), DTOR)
                .Add(nameof(DATOR), DATOR);
        }
    }
}