using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public enum MdmElectricLoadProfileType
    {
        ImportedActive,
        ImportedReactiveCapacitive,
        ImportedReactiveInductive,
        ExportedActive,
        ExportedReactiveCapacitive,
        ExportedReactiveInductive,
    }

    public enum MdmLoadProfileSampleValidityKind
    {
        Valid,
        Invalid,
        NotAvailable
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Class)]
    public enum MdmLadProfilesReadingFilterMode
    {
        Period,
        Today
    }
}