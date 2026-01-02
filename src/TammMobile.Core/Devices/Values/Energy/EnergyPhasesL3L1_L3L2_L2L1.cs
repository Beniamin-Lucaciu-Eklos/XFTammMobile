using System;

namespace TammMobile.Core.Devices.Values.Energy
{
    public class EnergyPhasesL3L1_L3L2_L2L1
    {
        public bool IsAssenzaFase()
        {
            return PhaseAngleL3L1 == 0 && PhaseAngleL3L2 == 0 && PhaseAngleL2L1 == 0;
        }

        public bool IsOrdineCorretto()
        {
            /*
			 * la verifica per l’inversione delle fasi deve essere fatta in questo modo:
			 * - Se L3-L1 > 359 oppure L3-L1 <121 => Segnala errore in ROSSO (Fasi Invertite) 
			 * - Se L2-L1>239 oppure L2-L1<1 => Segnala errore in ROSSO ( Fasi Invertite) 
			 * - Se L3-L2>239 oppure L3-L2<1 => Segnala errore in ROSSO ( Fasi Invertite)
			 * 
			 * In pratica basta che una delle condizioni sia valida per mettere
			 * rosso il campo del ciclo delle fasi. In tutti gli altri casi si mette
			 * il campo verde e si scrive L1-L2-L3
			 * 
			 */

            if (PhaseAngleL3L1 > 359 || PhaseAngleL3L1 < 121)
                return false;

            if (PhaseAngleL2L1 > 239 || PhaseAngleL2L1 < 1)
                return false;

            if (PhaseAngleL3L2 > 239 || PhaseAngleL3L2 < 1)
                return false;

            return true;
        }

        /*
		 * public boolean isOrdineCorretto() { int[] order = getPhaseOrder(); return
		 * order[0] == 1 && order[1] == 2 && order[2]==3; }
		 * 
		 * public boolean isInversione() { return !isOrdineCorretto(); }
		 * 
		 * public int[] getPhaseOrder() { int[] order = new int[3]; //default
		 * order[0] = 1; order[1] = 2; order[2] = 3;
		 * 
		 * if (phaseAngleL3L1 < phaseAngleL3L2 && phaseAngleL2L1 < 0) { order[0] =
		 * 2; order[1] = 1; order[2] = 3; } else if (phaseAngleL3L1 < phaseAngleL2L1
		 * && phaseAngleL3L2 < 0) { order[0] = 1; order[1] = 3; order[2] = 2; } else
		 * if (phaseAngleL3L2 > phaseAngleL2L1 && phaseAngleL3L1 < 0) { order[0] =
		 * 3; order[1] = 1; order[2] = 2; } else if (phaseAngleL3L1 < 0 &&
		 * phaseAngleL2L1 < 0 && phaseAngleL3L2 > 0) { order[0] = 2; order[1] = 3;
		 * order[2] = 1; } else if (phaseAngleL3L1 < 0 && phaseAngleL2L1 < 0 &&
		 * phaseAngleL3L2 < 0) { order[0] = 3; order[1] = 2; order[2] = 1; }
		 * 
		 * return order; }
		 * 
		 */

        public double? PhaseAngleL3L1 { get; set; }

        public double? PhaseAngleL3L2 { get; set; }

        public double? PhaseAngleL2L1 { get; set; }
    }
}
