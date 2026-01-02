namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IOperationalUnitInfoCommandContentV1 : ICommandContent
    {
        string Description { get; set; }

        MdmOperationalUnitKind? Kind { get; set; }
    }
}
