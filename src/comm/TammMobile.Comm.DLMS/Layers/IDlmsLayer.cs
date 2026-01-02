using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Comm;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using Tsm.Llc;

namespace TammMobile.Comm.Dlms.Layers
{
    public interface IDLMSLayer : IConnectableLayer<IDLMSIdentityData, DLMSSettings>
    {
        Task ConnectAsync(LlcChannel llcChannel, CancellationToken cancellationToken);

        Task<DlmsData> GetAsync(DlmsAttributeDescriptor attribute, CancellationToken cancellationToken);

        Task<DlmsData> GetAsync(DlmsAttributeDescriptor attribute, DlmsSelectiveAccessDescriptor descriptor, CancellationToken cancellationToken);

        Task SetAsync(DlmsAttributeDescriptor attribute, DlmsData value, CancellationToken cancellationToken);

        Task SetAsync(DlmsAttributeDescriptor attribute, DlmsData value, DlmsSelectiveAccessDescriptor descriptor, CancellationToken cancellationToken);

        Task<DlmsData> ReadAsync(ushort varName, CancellationToken cancellationToken);

        Task<DlmsData> ReadAsync(ushort varName, DlmsSelectiveAccessDescriptor descriptor, CancellationToken cancellationToken);

        Task WriteAsync(ushort varName, DlmsData value, DlmsSelectiveAccessDescriptor descriptor, CancellationToken cancellationToken);

        Task WriteAsync(ushort varName, DlmsData value, CancellationToken cancellationToken);

        Task<DlmsData> ExecAsync(DlmsAttributeDescriptor attribute, DlmsData value, CancellationToken cancellationToken);
    }
}