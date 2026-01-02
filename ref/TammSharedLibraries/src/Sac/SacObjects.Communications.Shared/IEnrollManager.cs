using PersistentStore;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.Strategies
{
    public interface IEnrollManager
    {
        //Disarruolamento
        List<IStatusCommand> DismissRequest(List<MacAddress> meters_to_dismiss);
        //Arruolamento
        List<IStatusCommand> EnrollRequest(List<MacAddress> meter_to_eroll);
        //Verifica arruolati
        List<IStatusCommand> CheckEnrollmentFailure(List<INetworkDetections> newDetections);
        //Metodo per la raccolta delle detection
        List<INetworkDetections> ImportDetections(FSAType DetectionType, UInt32? lowLimit, UInt32? uppLimit, out bool Completeread);
        //Cancellazione detection
        bool RemoveDetection(MacAddress mID, FSAType FSA);
        //------------------------------------------------------------------------------------------------
        //Invio comandi (non sarebbe propriamente da EnrollManager ma più genericamnete da MetersManager
        bool SendCommands(List<IComandoNM> listCmdNm);
    }
}
