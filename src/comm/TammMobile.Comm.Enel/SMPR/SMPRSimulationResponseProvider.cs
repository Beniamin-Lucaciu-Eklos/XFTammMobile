using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Enel.SMPR
{
    //TMBL SM-PR SIMULATE Response Provider
    public interface ISMPRSimulationResponseProvider
    {
        Task<ITrnBundle> GetResponseAsync(ISMPRRequest request);
    }
}
