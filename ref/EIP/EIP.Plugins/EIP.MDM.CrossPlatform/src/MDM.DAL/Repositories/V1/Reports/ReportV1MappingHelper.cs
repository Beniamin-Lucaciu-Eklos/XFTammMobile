using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Reports
{
    public class ReportV1MappingHelper
    {
        public static SwMassiveOperationInfoV1 MapMassiveOperationInfoV1(InternalSwMassiveOperationInfoV1 operation, ITrnContext context)
        {
            return new SwMassiveOperationInfoV1()
            {
                Id = operation.Id,
                PluginCode = operation.PluginCode,
                Kind = operation.Kind.Wrap(context),
                Target = operation.Target.Wrap(context),
                DataType = operation.DataType,
                File = new TrnWebApiFileInfo { Name = operation.File.Name, Kind = operation.File.Kind },
                ProgressPercentage = operation.ProgressPercentage,
                Status = operation.Status.Wrap(context),
                CreationDate = operation.CreationDate,
                Elapsed = operation.Elapsed,
                ErrorCode = operation.ErrorCode,
                ErrorMessage = operation.ErrorMessage,
            };
        }
    }
}