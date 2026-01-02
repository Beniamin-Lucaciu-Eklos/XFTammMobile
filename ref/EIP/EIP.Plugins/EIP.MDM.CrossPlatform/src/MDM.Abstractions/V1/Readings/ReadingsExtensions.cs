using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public static class ReadingsExtensions
    {
        public static InternalDeviceReadingV1 ToDeviceReading(this InternalReadingRawDataV1 reading, string companyId, string deviceId)
        {
            var deviceReading = new InternalDeviceReadingV1()
            {
                Reading = reading,
                CompanyId = companyId,
                DeviceId = deviceId,
            };

            return deviceReading;
        }

        public static InternalDeviceReadingForProcessingV1 ToDeviceReadingForProcessing(this InternalReadingRawDataV1 reading, string companyId, string deviceId, Guid? hesTicket)
        {
            var deviceReading = new InternalDeviceReadingForProcessingV1()
            {
                HesTicket = hesTicket,
                Reading = reading,
                CompanyId = companyId,
                DeviceId = deviceId,
            };

            return deviceReading;
        }

        public static void ComputeTotalValue(this ReadingV1 reading)
        {
            double tot = ComputeTotalValue(reading.ValueRate1, reading.ValueRate2, reading.ValueRate3, reading.ValueRate4, reading.ValueRate5, reading.ValueRate6);
            reading.Value = tot;
        }

        public static double ComputeTotalValue(double? valueRate1, double? valueRate2, double? valueRate3, double? valueRate4, double? valueRate5, double? valueRate6)
        {
            double tot = valueRate1.IfNull(() => 0) + valueRate2.IfNull(() => 0) + valueRate3.IfNull(() => 0) + valueRate4.IfNull(() => 0) + valueRate5.IfNull(() => 0) + valueRate6.IfNull(() => 0);
            return tot;
        }

        public static double ComputeMaxValue(double? valueRate1, double? valueRate2, double? valueRate3, double? valueRate4, double? valueRate5, double? valueRate6)
        {
            var values = new double[] { valueRate1.IfNull(() => 0), valueRate2.IfNull(() => 0), valueRate3.IfNull(() => 0), valueRate4.IfNull(() => 0), valueRate5.IfNull(() => 0), valueRate6.IfNull(() => 0) };
            return values.Max();
        }

        public static double ComputeTotalOrMaxValue(MdmReadingMeasureType physicalQuantity, double? valueRate1, double? valueRate2, double? valueRate3, double? valueRate4, double? valueRate5, double? valueRate6)
        {
            bool isPeakMeasure = IsPeakMeasure(physicalQuantity);

            if (isPeakMeasure)
                return ComputeMaxValue(valueRate1, valueRate2, valueRate3, valueRate4, valueRate5, valueRate6);
            else
                return ComputeTotalValue(valueRate1, valueRate2, valueRate3, valueRate4, valueRate5, valueRate6);
        }

        public static bool IsPeakMeasure(MdmReadingMeasureType physicalQuantity)
        {
            return physicalQuantity == MdmReadingMeasureType.PeakPower_Active_Exc ||
                    physicalQuantity == MdmReadingMeasureType.PeakPower_Active_Wit ||
                    physicalQuantity == MdmReadingMeasureType.PeakPower_Average_Active_Exc ||
                    physicalQuantity == MdmReadingMeasureType.PeakPower_Average_Active_Wit ||
                    physicalQuantity == MdmReadingMeasureType.PeakPower_CapReactive_Exc ||
                    physicalQuantity == MdmReadingMeasureType.PeakPower_CapReactive_Wit ||
                    physicalQuantity == MdmReadingMeasureType.PeakPower_IndReactive_Exc ||
                    physicalQuantity == MdmReadingMeasureType.PeakPower_IndReactive_Wit;
        }

        public static MdmUnitOfMeasurement? MapMdmUnitOfMeasurement(MdmReadingMeasureType typl)
        {
            var unitOfMeasurement = MdmReadingMeasureTypeMap.ContainsKey(typl) ? MdmReadingMeasureTypeMap[typl] : (MdmUnitOfMeasurement?)null;
            return unitOfMeasurement;
        }

        private static readonly Dictionary<MdmReadingMeasureType, MdmUnitOfMeasurement> MdmReadingMeasureTypeMap = new Dictionary<MdmReadingMeasureType, MdmUnitOfMeasurement>
        {
            //(°K)
            { MdmReadingMeasureType.InstantaneousTemperature, MdmUnitOfMeasurement.Kelvin    }, 

             //(°C)
            { MdmReadingMeasureType.Environment_Temperature, MdmUnitOfMeasurement.Celsius    },

            //(Lh)
            { MdmReadingMeasureType.Flow_Measured, MdmUnitOfMeasurement.Lh    },

            //(barA)
            { MdmReadingMeasureType.InstantaneousPressure, MdmUnitOfMeasurement.BarA}, 

            //(Mc)
            { MdmReadingMeasureType.Tot_VolumeInError_Measured, MdmUnitOfMeasurement.Mc },
            { MdmReadingMeasureType.Tot_Volume_Measured, MdmUnitOfMeasurement.Mc },
            { MdmReadingMeasureType.Tot_VolumeBackflow_Measured, MdmUnitOfMeasurement.Mc },

            //(Mc/h)
            { MdmReadingMeasureType.MaxFlow_Measured, MdmUnitOfMeasurement.Mch },
            { MdmReadingMeasureType.MinFlow_Measured, MdmUnitOfMeasurement.Mch },

            //(Smc)
            { MdmReadingMeasureType.Tot_Volume_Corrected, MdmUnitOfMeasurement.SMc },
            { MdmReadingMeasureType.Tot_VolumeInError_Corrected, MdmUnitOfMeasurement.SMc },

            //(SMc/h)
            { MdmReadingMeasureType.MaxFlow_Corrected, MdmUnitOfMeasurement.SMch },
            { MdmReadingMeasureType.MinFlow_Corrected, MdmUnitOfMeasurement.SMch },

            //(varh)
            { MdmReadingMeasureType.Tot_CapReactiveEn_Exc, MdmUnitOfMeasurement.Varh },
            { MdmReadingMeasureType.Tot_CapReactiveEn_Wit, MdmUnitOfMeasurement.Varh },
            { MdmReadingMeasureType.Tot_IndReactiveEn_Exc, MdmUnitOfMeasurement.Varh },
            { MdmReadingMeasureType.Tot_IndReactiveEn_Wit, MdmUnitOfMeasurement.Varh }, 

            //(W)
            { MdmReadingMeasureType.Energy_Wit, MdmUnitOfMeasurement.W },
            { MdmReadingMeasureType.PeakPower_Active_Exc, MdmUnitOfMeasurement.W },
            { MdmReadingMeasureType.PeakPower_Active_Wit, MdmUnitOfMeasurement.W },
            { MdmReadingMeasureType.PeakPower_Average_Active_Exc, MdmUnitOfMeasurement.W },
            { MdmReadingMeasureType.PeakPower_Average_Active_Wit, MdmUnitOfMeasurement.W }, 

            //(var)
            { MdmReadingMeasureType.PeakPower_CapReactive_Exc, MdmUnitOfMeasurement.Var },
            { MdmReadingMeasureType.PeakPower_CapReactive_Wit, MdmUnitOfMeasurement.Var },
            { MdmReadingMeasureType.PeakPower_IndReactive_Exc, MdmUnitOfMeasurement.Var },
            { MdmReadingMeasureType.PeakPower_IndReactive_Wit, MdmUnitOfMeasurement.Var }, 

            // (Wh)
            { MdmReadingMeasureType.ActiveEn_Wit, MdmUnitOfMeasurement.Wh },
            { MdmReadingMeasureType.Tot_EnActive_Exc, MdmUnitOfMeasurement.Wh },
            { MdmReadingMeasureType.Tot_EnActive_Wit, MdmUnitOfMeasurement.Wh },
        };




    }
}
