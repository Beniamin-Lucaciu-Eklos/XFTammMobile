using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Layers;
using TammMobile.Core.Comm;

namespace TammMobile.Comm.IEC21
{
    public interface IIEC21Layer : IConnectableLayer<IIEC21IdentityData, IEC21Settings>
    {
        Task ConnectAsync(CancellationToken cancellationToken);

        Task<string> ReadAsync(string address, char commandTypeId, CancellationToken cancellationToken);

        Task WriteAsync(string addressAndData, char commandTypeId, CancellationToken cancellationToken);
    }
}