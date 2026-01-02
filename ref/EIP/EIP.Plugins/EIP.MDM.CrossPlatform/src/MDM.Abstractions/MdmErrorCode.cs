using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmErrorCode : TrnErrorCode
    {
        public const string UnknownDevice = "UnknownDevice";
        public const string NoDataRetrieved = "NoDataRetrieved";
        public const string AlreadyExistingDevice = "AlreadyExistingDevice";
        public const string RejectedRequest = "RejectedRequest";
    }
}
