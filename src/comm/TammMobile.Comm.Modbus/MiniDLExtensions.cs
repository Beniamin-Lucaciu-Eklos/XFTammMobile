using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Core;

namespace TammMobile.Comm.Modbus
{
    public static class MiniDLExtensions
    {
        private static readonly Lazy<Dictionary<UnitMeasure, ushort>> _unitMeasuresMap = new Lazy<Dictionary<UnitMeasure, ushort>>(BuildUnitMeasureMap);

        private static Dictionary<UnitMeasure, ushort> BuildUnitMeasureMap()
        {
            Dictionary<UnitMeasure, ushort> map = new Dictionary<UnitMeasure, ushort>();

            map.Add(UnitMeasure.TemperatureC, 0);
            map.Add(UnitMeasure.TemperatureK, 1);
            map.Add(UnitMeasure.TemperatureF, 2);
            map.Add(UnitMeasure.TemperatureR, 3);
            map.Add(UnitMeasure.PressureBar, 16);
            map.Add(UnitMeasure.PressureMbar, 17);
            map.Add(UnitMeasure.PressureMPa, 18);
            map.Add(UnitMeasure.PressureKPa, 19);
            map.Add(UnitMeasure.PressureKgCm2, 20);
            map.Add(UnitMeasure.PressurePsi, 21);
            map.Add(UnitMeasure.PressureMMH2O, 22);
            map.Add(UnitMeasure.PressureInH2O, 23);
            map.Add(UnitMeasure.PressurePa, 24);
            map.Add(UnitMeasure.PressureHPa, 25);
            map.Add(UnitMeasure.LenghtM, 32);
            map.Add(UnitMeasure.LenghtMm, 33);
            map.Add(UnitMeasure.LenghtFt, 34);
            map.Add(UnitMeasure.LenghtIn, 35);
            map.Add(UnitMeasure.DensityKgM3, 48);
            map.Add(UnitMeasure.DensityLbmFt3, 49);
            map.Add(UnitMeasure.HeatingValueKJDM3, 64);
            map.Add(UnitMeasure.HeatingValueMJM3, 65);
            map.Add(UnitMeasure.HeatingValueBtuFt3, 66);
            map.Add(UnitMeasure.HeatingValueKcalM3, 67);
            map.Add(UnitMeasure.ViscosityCP, 80);
            map.Add(UnitMeasure.ViscosityUP, 81);
            map.Add(UnitMeasure.FlowrateM3Hr, 96);
            map.Add(UnitMeasure.FlowrateFt3Hr, 97);
            map.Add(UnitMeasure.FlowrateM3S, 98);
            map.Add(UnitMeasure.FlowrateFt3S, 99);
            map.Add(UnitMeasure.FlowM3, 112);
            map.Add(UnitMeasure.FlowDm3, 113);
            map.Add(UnitMeasure.FlowIn3, 114);
            map.Add(UnitMeasure.FlowFt3, 115);
            map.Add(UnitMeasure.ConstantsNull, 128);
            map.Add(UnitMeasure.ConstantsPercent, 129);
            map.Add(UnitMeasure.MassFlowRateKgHr, 144);
            map.Add(UnitMeasure.MassFlowRateLbmHr, 145);
            map.Add(UnitMeasure.MassFlowRateKgS, 146);
            map.Add(UnitMeasure.MassFlowRateLbmS, 147);
            map.Add(UnitMeasure.EnergyFlowRateKJHr, 160);
            map.Add(UnitMeasure.EnergyFlowRateBtuHr, 161);
            map.Add(UnitMeasure.EnergyFlowRateKCalHr, 162);
            map.Add(UnitMeasure.EnergyFlowRateKJS, 163);
            map.Add(UnitMeasure.EnergyFlowRateBtuS, 164);
            map.Add(UnitMeasure.EnergyFlowRateKCalS, 165);
            map.Add(UnitMeasure.PulseWeightPulseFlow, 176);
            map.Add(UnitMeasure.PulseWeightFlowPulse, 177);

            return map;
        }

        public static UnitMeasure GetUnitMeasureFrom(this ushort value)
        {
            if (_unitMeasuresMap.Value.Values.Contains(value))
            {
                var umKvp = _unitMeasuresMap.Value.First(x => x.Value == value);
                return umKvp.Key;
            }
            else
                return UnitMeasure.Undefined;
        }

        public static ushort GetUnitMeasureNumberFrom(this UnitMeasure key)
        {
            if (_unitMeasuresMap.Value.ContainsKey(key))
                return _unitMeasuresMap.Value[key];
            else
                return 0xFFFF;
        }
    }
}
