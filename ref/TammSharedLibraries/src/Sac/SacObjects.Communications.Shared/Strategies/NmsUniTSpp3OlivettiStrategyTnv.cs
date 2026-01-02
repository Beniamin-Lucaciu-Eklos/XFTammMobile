using PersistentStore;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class NmsUniTspp3OlivettiStrategyTnv : NmsUniTspp3StrategyTnv
    {
        public NmsUniTspp3OlivettiStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromMinutes(15);
            Option_MaintenanceWindow = MaintenanceWindowOptions.ConfigForV1FAQ;

            BaseDataMan.EventsInfoMapper = EventInfoMapper;
        }

        protected override int MAX_Command_Buffer_Size
        {
            get
            {
                return dlmsProtocolTnv.ContextInfo.NegotiatedMaxPduSize / 2;
            }
        }

        //BROADCAST

        //Se ci fosse bisogno di un Array per i GW occorre virtualizzare
        protected override DataParametersBuilder BuildParametersForMaintenanceWindows(PreProtected_MaintenanceWindow mcr)
        {
            int number_of_transmission_window = mcr.WindowStartTimes.Length;
            if (number_of_transmission_window > 4)
                throw new FormatException($"Superato il massimo numero di finestre di trasmissione in una finestra di manutenzione {number_of_transmission_window} invece di 4 ");

            DataParametersBuilder MaintenanceWindowsParameters = new DataParametersBuilder();
            MaintenanceWindowsParameters.OpenArray();
            PrepareParametersForMaintenanceWindow(MaintenanceWindowsParameters, mcr, Option_MaintenanceWindow);
            MaintenanceWindowsParameters.CloseArray();
            return MaintenanceWindowsParameters;
        }
    }
}
