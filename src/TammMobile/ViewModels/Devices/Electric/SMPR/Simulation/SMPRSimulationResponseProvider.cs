using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using Terranova.CrossPlatform.Core.Abstractions.Collections;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.Simulation
{
    //TMBL SM-PR SIMULATE Response Provider
    public class SMPRSimulationResponseProvider : ISMPRSimulationResponseProvider
    {
        private readonly IServiceProvider _serviceProvider;

        public SMPRSimulationResponseProvider(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<ITrnBundle> GetResponseAsync(ISMPRRequest request)
        {
            var simulationInfo = new SMPRSimulationInfo { Request = request };
            var dialogService = _serviceProvider.GetRequiredService<ITrnNavigationService>();
            var simulationDialogResult = await dialogService.ShowSMPRSimulationDialogAsync(simulationInfo);
            var responseBundle = simulationDialogResult.Outcome?.Response;
            return responseBundle;
        }
    }
}
