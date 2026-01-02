using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaReadings
{
    [ExcludeFromCodeCoverage]
    public class OutcomeImportReadingBaseInfoV1
    {
        public bool IsSuccess { get; set; }

        public string ErrorMessage { get; set; }


        public OutcomeImportReadingBaseInfoV1() { }


        public OutcomeImportReadingBaseInfoV1(OutcomeImportReading dto)
        {
            if (dto != null)
            {
                IsSuccess = dto.IsSuccess;
                ErrorMessage = dto.ErrorMessage;
            }
        }
    }
}
