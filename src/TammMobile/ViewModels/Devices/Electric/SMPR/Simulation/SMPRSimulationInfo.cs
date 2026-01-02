using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Comm.Enel.SMPR;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.Simulation
{
    //TMBL SM-PR SIMULATE Info
    public interface ISMPRSimulationInfo
    {
        SMPRActivityBaseViewModel ActivityPerformViewModel { get; set; }
        ISMPRRequest Request { get; set; }
        ITrnBundle Response { get; set; }
    }

    public class SMPRSimulationInfo : ISMPRSimulationInfo
    {
        public ISMPRRequest Request { get; set; }

        public ITrnBundle Response { get; set; }

        public SMPRActivityBaseViewModel ActivityPerformViewModel { get; set; }
    }
}