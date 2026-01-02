using SharedDataStore;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class Gm3ZdTableManager
    {
        /// <summary>
        /// Contiene i descrittori delle entrate della ZD Table
        /// </summary>
        public List<ZdTableEntry> ReceivedZdTableStruct;

        /// <summary>
        /// Effettua il DUmp della intera struttura della Tabella ZD, per essere copiata direttamente nel codice
        /// </summary>
        internal void DumpZdTableStruct()
        {
            if (ReceivedZdTableStruct == null)
                return;

            for (int i = 0; i < ReceivedZdTableStruct.Count; i++)
            {
                ZdTableEntry entry = ReceivedZdTableStruct[i];
                //Usato per generare i log usati per popolare il dizionario nel codice
                LoggerManager.Debug(entry.DebugStr());
                //LoggerManager.Debug(entry.ToString());
            }
        }


        #region MacR6_Z0

        /*
            Struttura della tabella ZD per MacR6Z0 (riportata in documentazione)

            ZDTable Entry: Code: 0, Description: Device Start, #2, Associated DP entries at index: [0][97]
            ZDTable Entry: Code: 1, Description: Time Change, #1, Associated DP entries at index: [0]
            ZDTable Entry: Code: 2, Description: V Change, #3, Associated DP entries at index: [0][0][21]
            ZDTable Entry: Code: 3, Description: Magnetic/Cable Interruption, #2, Associated DP entries at index: [0][50]
            ZDTable Entry: Code: 4, Description: Battery Discharged, #2, Associated DP entries at index: [0][8]
            ZDTable Entry: Code: 5, Description: Battery Replace, #2, Associated DP entries at index: [0][8]
            ZDTable Entry: Code: 6, Description: Battery Replace Attempt, #2, Associated DP entries at index: [0][8]
            ZDTable Entry: Code: 7, Description: impLF Change, #2, Associated DP entries at index: [0][31]
            ZDTable Entry: Code: 8, Description: Counters Transition by 0, #2, Associated DP entries at index: [0][2]
            ZDTable Entry: Code: 9, Description: Hs Change , #2, Associated DP entries at index: [2][33]
            ZDTable Entry: Code: 10, Description: DF Limit Excess, #2, Associated DP entries at index: [0][0]
            ZDTable Entry: Code: 11, Description: Schedule Change, #3, Associated DP entries at index: [23][24][25]
            ZDTable Entry: Code: 12, Description: Report Error, #3, Associated DP entries at index: [20][11][69]
            ZDTable Entry: Code: 13, Description: Erasing, #3, Associated DP entries at index: [52][96][21]
            ZDTable Entry: Code: 14, Description: Gasmeter Change, #1, Associated DP entries at index: [5]
            ZDTable Entry: Code: 15, Description: Instalation, #1, Associated DP entries at index: [0]
            ZDTable Entry: Code: 16, Description: V2 Change , #3, Associated DP entries at index: [2][2][21]
            ZDTable Entry: Code: 17, Description: impLF 2 Change, #2, Associated DP entries at index: [2][32]
            ZDTable Entry: Code: 18, Description: Demontage OnOff, #2, Associated DP entries at index: [0][100]
            ZDTable Entry: Code: 19, Description: Demontage, #1, Associated DP entries at index: [0]
         */

        public static ZdTableEntry[] DefaultMacR6Z0ZdTableStruct = new ZdTableEntry[]
        {
            new ZdTableEntry( 0, "Device Start", 2, new List<ushort>(){ 0, 97 } ),
            new ZdTableEntry( 1, "Time Change", 1, new List<ushort>(){ 0 } ),
            new ZdTableEntry( 2, "V Change", 3, new List<ushort>(){ 0, 0, 21 } ),
            new ZdTableEntry( 3, "Magnetic/Cable Interruption", 2, new List<ushort>(){ 0, 50 } ),
            new ZdTableEntry( 4, "Battery Discharged", 2, new List<ushort>(){ 0, 8 } ),
            new ZdTableEntry( 5, "Battery Replace", 2, new List<ushort>(){ 0, 8 } ),
            new ZdTableEntry( 6, "Battery Replace Attempt", 2, new List<ushort>(){ 0, 8 } ),
            new ZdTableEntry( 7, "impLF Change", 2, new List<ushort>(){ 0, 31 } ),
            new ZdTableEntry( 8, "Counters Transition by 0", 2, new List<ushort>(){ 0, 2 } ),
            new ZdTableEntry( 9, "Hs Change", 2, new List<ushort>(){ 2, 33 } ),
            new ZdTableEntry( 10, "DF Limit Excess", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 11, "Schedule Change", 3, new List<ushort>(){ 23, 24, 25 } ),
            new ZdTableEntry( 12, "Report Error", 3, new List<ushort>(){ 20, 11, 69 } ),
            new ZdTableEntry( 13, "Erasing", 3, new List<ushort>(){ 52, 96, 21 } ),
            new ZdTableEntry( 14, "Gasmeter Change", 1, new List<ushort>(){ 5 } ),
            new ZdTableEntry( 15, "Instalation", 1, new List<ushort>(){ 0 } ),
            new ZdTableEntry( 16, "V2 Change", 3, new List<ushort>(){ 2, 2, 21 } ),
            new ZdTableEntry( 17, "impLF 2 Change", 2, new List<ushort>(){ 2, 32 } ),
            new ZdTableEntry( 18, "Demontage OnOff ", 2, new List<ushort>(){ 0, 100 } ),
            new ZdTableEntry( 19, "Demontage", 1, new List<ushort>(){ 1 } ),
        };

        #endregion MacR6_Z0



        #region MacR6 NbIoT

        /* 
         *  Struttura della tabella ZD per MacR6 NbIoT (ricavata dal meter sul campo)
              
            ZDTable Entry: Code: 0, Description: Device Start, #1, Associated DP entries at index: [122]
            ZDTable Entry: Code: 1, Description: Time Change, #2, Associated DP entries at index: [0][2]
            ZDTable Entry: Code: 2, Description: Magnetic/Cable Interruption, #2, Associated DP entries at index: [0][84]
            ZDTable Entry: Code: 3, Description: Battery Discharged, #2, Associated DP entries at index: [0][9]
            ZDTable Entry: Code: 4, Description: Battery Replace, #2, Associated DP entries at index: [0][2]
            ZDTable Entry: Code: 5, Description: Schedule Change, #3, Associated DP entries at index: [28][29][30]
            ZDTable Entry: Code: 6, Description: Modem/GSM Error, #6, Associated DP entries at index: [11][113][101][102][103][104]
            ZDTable Entry: Code: 7, Description: V1 Change, #3, Associated DP entries at index: [0][100][0]
            ZDTable Entry: Code: 8, Description: V2 Change, #3, Associated DP entries at index: [2][100][2]
            ZDTable Entry: Code: 9, Description: impLF 1 Change, #2, Associated DP entries at index: [0][73]
            ZDTable Entry: Code: 10, Description: impLF 2 Change, #2, Associated DP entries at index: [2][74]
            ZDTable Entry: Code: 11, Description: Counters Transition by 0, #2, Associated DP entries at index: [0][2]
            ZDTable Entry: Code: 12, Description: Erasing, #3, Associated DP entries at index: [98][121][100]
            ZDTable Entry: Code: 13, Description: Instalation, #2, Associated DP entries at index: [0][2]
            ZDTable Entry: Code: 14, Description: Gasmeter 1 Change, #1, Associated DP entries at index: [6]
            ZDTable Entry: Code: 15, Description: Gasmeter 2 Change, #1, Associated DP entries at index: [7]
            ZDTable Entry: Code: 16, Description: Case Opened, #1, Associated DP entries at index: [0]
         */

        public static ZdTableEntry[] DefaultMacR6IoTZdTableStruct = new ZdTableEntry[]
        {
            new ZdTableEntry( 0, "Device Start", 1, new List<ushort>(){ 122 } ),
            new ZdTableEntry( 1, "Time Change", 2, new List<ushort>(){ 0, 2 } ),
            new ZdTableEntry( 2, "Magnetic/Cable Interruption", 2, new List<ushort>(){ 0, 84 } ),
            new ZdTableEntry( 3, "Battery Discharged", 2, new List<ushort>(){ 0, 9 } ),
            new ZdTableEntry( 4, "Battery Replace", 2, new List<ushort>(){ 0, 2 } ),
            new ZdTableEntry( 5, "Schedule Change", 3, new List<ushort>(){ 28, 29, 30 } ),
            new ZdTableEntry( 6, "Modem/GSM Error", 6, new List<ushort>(){ 11, 113, 101, 102, 103, 104 } ),
            new ZdTableEntry( 7, "V1 Change", 3, new List<ushort>(){ 0, 100, 0 } ),
            new ZdTableEntry( 8, "V2 Change", 3, new List<ushort>(){ 2, 100, 2 } ),
            new ZdTableEntry( 9, "impLF 1 Change", 2, new List<ushort>(){ 0, 73 } ),
            new ZdTableEntry( 10, "impLF 2 Change", 2, new List<ushort>(){ 2, 74 } ),
            new ZdTableEntry( 11, "Counters Transition by 0", 2, new List<ushort>(){ 0, 2 } ),
            new ZdTableEntry( 12, "Erasing", 3, new List<ushort>(){ 98, 121, 100 } ),
            new ZdTableEntry( 13, "Instalation", 2, new List<ushort>(){ 0, 2 } ),
            new ZdTableEntry( 14, "Gasmeter 1 Change", 1, new List<ushort>(){ 6 } ),
            new ZdTableEntry( 15, "Gasmeter 2 Change", 1, new List<ushort>(){ 7 } ),
            new ZdTableEntry( 16, "Case Opened", 1, new List<ushort>(){ 0 } ),
        };



        #endregion MacR6 NbIoT



        #region MacBat 5

        /* 
         *  Struttura della tabella ZD per MacBat 5 (ricavata dal meter sul campo)
              
            */

        public static ZdTableEntry[] DefaultMacBat5ZdTableStruct = new ZdTableEntry[]
        {
            new ZdTableEntry( 0, "Inicio de disp.", 5, new List<ushort>(){ 735, 0, 591, 592, 593 } ),
            new ZdTableEntry( 1, "Error del sistema", 1, new List<ushort>(){ 591 } ),
            new ZdTableEntry( 2, "Error de cálculo", 5, new List<ushort>(){ 89, 131, 0, 6, 6 } ),
            new ZdTableEntry( 3, "rango algZ", 6, new List<ushort>(){ 89, 131, 149, 0, 6, 6 } ),
            new ZdTableEntry( 4, "rango p1", 5, new List<ushort>(){ 89, 93, 0, 6, 6 } ),
            new ZdTableEntry( 5, "rango p2", 5, new List<ushort>(){ 112, 116, 0, 6, 6 } ),
            new ZdTableEntry( 6, "rango t", 5, new List<ushort>(){ 131, 132, 0, 6, 6 } ),
            new ZdTableEntry( 7, "Rango de Qm", 4, new List<ushort>(){ 57, 0, 6, 6 } ),
            new ZdTableEntry( 8, "Error tamb", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 9, "Rango de tamb", 4, new List<ushort>(){ 129, 0, 6, 6 } ),
            new ZdTableEntry( 10, "Bateria BAJA", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 11, "Sumin. ext. apagado", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 12, "Sumin. ext. bajo", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 13, "Error de teclado", 1, new List<ushort>(){ 0 } ),
            new ZdTableEntry( 14, "Actual. de software", 6, new List<ushort>(){ 714, 739, 733, 733, 735, 0 } ),
            new ZdTableEntry( 15, "Actual. de recursos", 6, new List<ushort>(){ 714, 739, 734, 737, 738, 735 } ),
            new ZdTableEntry( 16, "Datos borrados", 4, new List<ushort>(){ 714, 739, 721, 0 } ),
            new ZdTableEntry( 17, "AlarmLOG full", 4, new List<ushort>(){ 586, 0, 6, 6 } ),
            new ZdTableEntry( 18, "Caso abierto", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 19, "Intento de intrus.", 3, new List<ushort>(){ 714, 739, 0 } ),
            new ZdTableEntry( 20, "Iniciar sesión", 3, new List<ushort>(){ 714, 739, 0 } ),
            new ZdTableEntry( 21, "Config. modificada", 6, new List<ushort>(){ 714, 739, 736, 737, 738, 0 } ),
            new ZdTableEntry( 22, "Valor cambiado", 6, new List<ushort>(){ 714, 739, 736, 737, 738, 0 } ),
            new ZdTableEntry( 23, "Texto cambiado", 3, new List<ushort>(){ 714, 739, 736 } ),
            new ZdTableEntry( 24, "Tiempo cambiado", 4, new List<ushort>(){ 714, 739, 588, 0 } ),
            new ZdTableEntry( 25, "Contrarrestar", 4, new List<ushort>(){ 736, 737, 738, 0 } ),
            new ZdTableEntry( 26, "Composición de gas", 4, new List<ushort>(){ 714, 739, 589, 0 } ),
            new ZdTableEntry( 27, "Límite C", 3, new List<ushort>(){ 153, 0, 0 } ),
            new ZdTableEntry( 28, "Límite p1 W Min", 3, new List<ushort>(){ 89, 0, 0 } ),
            new ZdTableEntry( 29, "Límite p1 W Máx.", 3, new List<ushort>(){ 89, 0, 0 } ),
            new ZdTableEntry( 30, "Límite p1 A Min", 3, new List<ushort>(){ 89, 0, 0 } ),
            new ZdTableEntry( 31, "Límite p1 A Máx.", 3, new List<ushort>(){ 89, 0, 0 } ),
            new ZdTableEntry( 32, "Límite p2 W Min", 3, new List<ushort>(){ 112, 0, 0 } ),
            new ZdTableEntry( 33, "Límite p2 W Máx.", 3, new List<ushort>(){ 112, 0, 0 } ),
            new ZdTableEntry( 34, "Límite p2 A Min", 3, new List<ushort>(){ 112, 0, 0 } ),
            new ZdTableEntry( 35, "Límite p2 A Máx.", 3, new List<ushort>(){ 112, 0, 0 } ),
            new ZdTableEntry( 36, "Límite t", 3, new List<ushort>(){ 131, 0, 0 } ),
            new ZdTableEntry( 37, "Límite de Qb", 3, new List<ushort>(){ 56, 0, 0 } ),
            new ZdTableEntry( 38, "Límite de Qm", 3, new List<ushort>(){ 57, 0, 0 } ),
            new ZdTableEntry( 39, "Límite 1 dVbh", 3, new List<ushort>(){ 38, 0, 0 } ),
            new ZdTableEntry( 40, "Límite 2 dVbh", 3, new List<ushort>(){ 39, 0, 0 } ),
            new ZdTableEntry( 41, "Límite 3 dVbh", 3, new List<ushort>(){ 40, 0, 0 } ),
            new ZdTableEntry( 42, "Límite Vm-Vm2", 4, new List<ushort>(){ 54, 55, 0, 0 } ),
            new ZdTableEntry( 43, "Límite 1 dEh", 3, new List<ushort>(){ 45, 0, 0 } ),
            new ZdTableEntry( 44, "Límite 2 dEh", 3, new List<ushort>(){ 46, 0, 0 } ),
            new ZdTableEntry( 45, "Límite 3 dEh", 3, new List<ushort>(){ 47, 0, 0 } ),
            new ZdTableEntry( 46, "Límite 1 dVb.eph", 3, new List<ushort>(){ 50, 0, 0 } ),
            new ZdTableEntry( 47, "Límite 2 dVb.eph", 3, new List<ushort>(){ 51, 0, 0 } ),
            new ZdTableEntry( 48, "Límite Param1", 4, new List<ushort>(){ 969, 973, 0, 0 } ),
            new ZdTableEntry( 49, "Límite Param2", 4, new List<ushort>(){ 974, 978, 0, 0 } ),
            new ZdTableEntry( 50, "Límite Param3", 4, new List<ushort>(){ 979, 983, 0, 0 } ),
            new ZdTableEntry( 51, "Límite Param4", 4, new List<ushort>(){ 984, 988, 0, 0 } ),
            new ZdTableEntry( 52, "Alarma colectiva A", 3, new List<ushort>(){ 598, 599, 600 } ),
            new ZdTableEntry( 53, "Alarma colectiva B", 3, new List<ushort>(){ 598, 599, 600 } ),
            new ZdTableEntry( 54, "Modo de calibración", 4, new List<ushort>(){ 714, 739, 6, 6 } ),
            new ZdTableEntry( 55, "DI1: DI1", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 56, "DI2: DI2", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 57, "DI3: DI3", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 58, "DI4: DI4", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 59, "DI5: Tamper switch", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 60, "DI6: DI6", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 61, "DI7: DI7", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 62, "DI8: DI8", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 63, "Flujo en reversa", 6, new List<ushort>(){ 13, 13, 14, 1, 0, 6 } ),
            new ZdTableEntry( 64, "EDI1: EDI1", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 65, "EDI2: EDI2", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 66, "EDI3: EDI3", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 67, "EDI4: EDI4", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 68, "EDI5: EDI5", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 69, "EDI6: EDI6", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 70, "EDI7: EDI7", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 71, "EDI8: EDI8", 2, new List<ushort>(){ 0, 0 } ),
            new ZdTableEntry( 72, "Error de reserva", 3, new List<ushort>(){ 996, 0, 0 } ),
        };



        #endregion MacBat 5

    }
}
