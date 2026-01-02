using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UserAccessLogV1 : UserV1
    {
        /// <summary>
        /// Ip Address
        /// </summary>
        [TrnMap(MdmProperty.IpAddress)]
        public string IpAddress { get; set; }

        /// <summary>
        /// Login Date
        /// </summary>
        [TrnMap(MdmProperty.LoginDate)]
        public DateTime? LoginDate { get; set; }

        /// <summary>
        /// Login Outcome
        /// </summary>
        [TrnMap(MdmProperty.LoginResult)]
        public TrnLoginResult LoginResult { get; set; }
    }
}
