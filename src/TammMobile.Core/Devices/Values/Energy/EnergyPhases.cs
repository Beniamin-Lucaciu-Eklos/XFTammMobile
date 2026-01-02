namespace TammMobile.Core.Devices.Values.Energy
{
    public class EnergyPhases
    {
        public EnergyPhases()
            : this(null, null, null)
        {
        }

        public EnergyPhases(double? phaseAngleL1, double? phaseAngleL2, double? phaseAngleL3)
        {
            PhaseAngleL1 = SafeInputPhaseValue(phaseAngleL1 ?? 0);
            PhaseAngleL2 = SafeInputPhaseValue(phaseAngleL2 ?? 0);
            PhaseAngleL3 = SafeInputPhaseValue(phaseAngleL3 ?? 0);
        }

        private double SafeInputPhaseValue(double phaseValue)
        {
            if (phaseValue > 180)
                return 0;

            if (phaseValue < -180)
                return 0;

            return phaseValue;
        }

        public bool IsAssenzaFase()
        {
            return PhaseAngleL1 == 0 && PhaseAngleL2 == 0 && PhaseAngleL3 == 0;
        }

        private double GetPhaseAngleAbs(double relPhase)
        {
            return relPhase > 0 ? relPhase : 360 + relPhase;
        }

        private double ShiftAbsAngleWithDefaultPhase(double absAngle, int defaultPhase)
        {
            double shift = defaultPhase + absAngle;
            return shift < 360 ? shift : shift - 360;
        }

        public double GetPhaseAngleL1Abs()
        {
            double phaseAngleL1Abs = GetPhaseAngleAbs(PhaseAngleL1);
            return ShiftAbsAngleWithDefaultPhase(phaseAngleL1Abs, 0);
        }

        public double GetPhaseAngleL2Abs()
        {
            double phaseAngleL2Abs = GetPhaseAngleAbs(PhaseAngleL2);
            return ShiftAbsAngleWithDefaultPhase(phaseAngleL2Abs, 120);
        }

        public double GetPhaseAngleL3Abs()
        {
            double phaseAngleL3Abs = GetPhaseAngleAbs(PhaseAngleL3);
            return ShiftAbsAngleWithDefaultPhase(phaseAngleL3Abs, 240);
        }

        public bool IsOrdineL1L2Corretto()
        {
            return GetPhaseAngleL2Abs() > GetPhaseAngleL1Abs();
        }

        public bool IsOrdineL1L3Corretto()
        {
            return GetPhaseAngleL3Abs() > GetPhaseAngleL1Abs();
        }

        public bool IsOrdineL2L3Corretto()
        {
            return GetPhaseAngleL3Abs() > GetPhaseAngleL2Abs();
        }

        public bool IsOrdineCorretto()
        {
            return IsOrdineL1L2Corretto() && IsOrdineL2L3Corretto();
        }

        public bool IsInversione()
        {
            return !IsOrdineL1L2Corretto() || !IsOrdineL1L3Corretto() || !IsOrdineL2L3Corretto();
        }

        public int[] GetPhaseOrder()
        {
            int[] order = new int[3];
            //default
            order[0] = 1;
            order[1] = 2;
            order[2] = 3;

            double phaseAngleL1Abs = GetPhaseAngleL1Abs();
            double phaseAngleL2Abs = GetPhaseAngleL2Abs();
            double phaseAngleL3Abs = GetPhaseAngleL3Abs();

            if (phaseAngleL1Abs >= phaseAngleL2Abs)
            {
                if (phaseAngleL1Abs >= phaseAngleL3Abs)
                {
                    if (phaseAngleL2Abs >= phaseAngleL3Abs)
                    {
                        order[0] = 3;
                        order[1] = 2;
                        order[2] = 1;
                    }
                    else
                    {
                        order[0] = 2;
                        order[1] = 3;
                        order[2] = 1;
                    }
                }
                else
                {
                    order[0] = 2;
                    order[1] = 1;
                    order[2] = 3;
                }
            }
            else
            {
                if (phaseAngleL2Abs >= phaseAngleL3Abs)
                {
                    if (phaseAngleL1Abs >= phaseAngleL3Abs)
                    {
                        order[0] = 3;
                        order[1] = 1;
                        order[2] = 2;
                    }
                    else
                    {
                        order[0] = 1;
                        order[1] = 3;
                        order[2] = 2;
                    }
                }
            }

            return order;
        }

        public double[] SortArray(double[] phaseValues)
        {
            for (int i = 0; i < phaseValues.Length; i++)
            {
                for (int k = i + 1; k < phaseValues.Length; k++)
                {
                    if (phaseValues[i] > phaseValues[k])
                    {
                        double phaseValue = phaseValues[i];
                        phaseValues[i] = phaseValues[k];
                        phaseValues[k] = phaseValue;
                    }
                }
            }

            return phaseValues;
        }

        public double PhaseAngleL1 { get; protected set; }

        public double PhaseAngleL2 { get; protected set; }

        public double PhaseAngleL3 { get; protected set; }
    }
}
