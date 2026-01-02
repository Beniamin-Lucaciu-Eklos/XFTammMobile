using PersistentStore;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class NMS_UNITSpp3_Olivetti_Strategy : NMS_UNITSpp3_Strategy
    {
        public NMS_UNITSpp3_Olivetti_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            _Protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromMinutes(15);
            Option_MaintenanceWindow = MaintenanceWindowOptions.ConfigForV1FAQ;
        }

        protected override int MAX_Command_Buffer_Size
        {
            get
            {
                return _Protocol.ContextInfo.NegotiatedMaxPduSize / 2;
            }
        }

        //BROADCAST
        //Se ci fosse bisogno di un Array per i GW occorre virtualizzare
        protected override DataParametersBuilder BuildParametersForMaintenanceWindows(PreProtected_MaintenanceWindow mcr)
        {
            int number_of_transmission_window = mcr.WindowStartTimes.Length;
            if (number_of_transmission_window > 4)
                throw new Exception(string.Format("Superato il massimo numero di finestre di trasmissione in una finestra di manutenzione {0} invece di 4 ", number_of_transmission_window));

            DataParametersBuilder MaintenanceWindowsParameters = new DataParametersBuilder();
            MaintenanceWindowsParameters.OpenArray();
            PrepareParametersForMaintenanceWindow(MaintenanceWindowsParameters, mcr, Option_MaintenanceWindow);
            MaintenanceWindowsParameters.CloseArray();
            return MaintenanceWindowsParameters;
        }
    }
}
