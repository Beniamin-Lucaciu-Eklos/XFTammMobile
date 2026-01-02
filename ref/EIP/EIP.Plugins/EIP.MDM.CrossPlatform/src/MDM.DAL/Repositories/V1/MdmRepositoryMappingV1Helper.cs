using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1
{
    public static class MdmRepositoryMappingV1Helper
    {
        public static MdmPhysicalDeliveryPointsCategory? MapPhysicalDeliveryPointsCategory(string electric,
            string gas,
            string water)
        {

            if (!string.IsNullOrWhiteSpace(electric)) {
                return MapElectricPhysicalDeliveryPointsCategory(electric);
            }
            if (!string.IsNullOrWhiteSpace(gas))
            {
                return MapGasPhysicalDeliveryPointsCategory(gas);
            }
            if(!string.IsNullOrWhiteSpace(water)) {
                return MapWaterPhysicalDeliveryPointsCategory(water);
            }
            return null;
        }

        public static MdmOrmPhysicalDeliveryPointCategory ConvertToOrmPhysicalDeliveryPointsCategory(this TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory> filter)
        {

            if (filter == null)
            { 
                return null;
            }
            var orm = new MdmOrmPhysicalDeliveryPointCategory();

            orm.Electric = ConvertToOrmElectricPhysicalDeliveryPointsCategory(filter);
            orm.Water = ConvertToOrmWaterPhysicalDeliveryPointsCategory(filter);
            orm.Gas = ConvertToOrmGasPhysicalDeliveryPointsCategory(filter);

            return orm;
        }

        private static MdmPhysicalDeliveryPointsCategory? MapElectricPhysicalDeliveryPointsCategory(string value)
        {
            switch (value)
            {
                case MdmOrmElectricPhysicalDeliveryPointsCategory.VirtualOutput:
                    return MdmPhysicalDeliveryPointsCategory.ElectricVirtualOutput;
                case MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange:
                    return MdmPhysicalDeliveryPointsCategory.ElectricExchange;
                case MdmOrmElectricPhysicalDeliveryPointsCategory.Output:
                    return MdmPhysicalDeliveryPointsCategory.ElectricOutput;
                case MdmOrmElectricPhysicalDeliveryPointsCategory.InputInterconnection:
                    return MdmPhysicalDeliveryPointsCategory.ElectricInputInterconnection;
                case MdmOrmElectricPhysicalDeliveryPointsCategory.CabinMeasure:
                    return MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure;
                case MdmOrmElectricPhysicalDeliveryPointsCategory.OutputInterconnection:
                    return MdmPhysicalDeliveryPointsCategory.ElectricOutputInterconnection;
                case MdmOrmElectricPhysicalDeliveryPointsCategory.CabinMeasureInput:
                    return MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasureInput;
                case MdmOrmElectricPhysicalDeliveryPointsCategory.ProductionPhotovoltaic:
                case MdmOrmElectricPhysicalDeliveryPointsCategory.Production:
                    return MdmPhysicalDeliveryPointsCategory.ElectricProduction;
                case MdmOrmElectricPhysicalDeliveryPointsCategory.ChargingStation:
                    return MdmPhysicalDeliveryPointsCategory.ElectricChargingStation;
                case MdmOrmElectricPhysicalDeliveryPointsCategory.SDAAbsorption:
                    return MdmPhysicalDeliveryPointsCategory.ElectricSDAAbsorption;
                case MdmOrmElectricPhysicalDeliveryPointsCategory.SDARelease:
                    return MdmPhysicalDeliveryPointsCategory.ElectricSDARelease;
                default:
                    return null;

            }
        }

        private static string MapElectricPhysicalDeliveryPointsCategory(MdmPhysicalDeliveryPointsCategory value)
        {
            switch (value)
            {
                case MdmPhysicalDeliveryPointsCategory.ElectricVirtualOutput:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.VirtualOutput;
                case MdmPhysicalDeliveryPointsCategory.ElectricExchange:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.Exchange;
                case MdmPhysicalDeliveryPointsCategory.ElectricOutput:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.Output;
                case MdmPhysicalDeliveryPointsCategory.ElectricInputInterconnection:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.InputInterconnection;
                case MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.CabinMeasure;
                case MdmPhysicalDeliveryPointsCategory.ElectricOutputInterconnection:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.OutputInterconnection;
                case MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasureInput:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.CabinMeasureInput;
                case MdmPhysicalDeliveryPointsCategory.ElectricProduction:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.Production;
                case MdmPhysicalDeliveryPointsCategory.ElectricChargingStation:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.ChargingStation;
                case MdmPhysicalDeliveryPointsCategory.ElectricSDAAbsorption:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.SDAAbsorption;
                case MdmPhysicalDeliveryPointsCategory.ElectricSDARelease:
                    return MdmOrmElectricPhysicalDeliveryPointsCategory.SDARelease;
                default:
                    return null;
                  
            }
        }

        private static MdmPhysicalDeliveryPointsCategory? MapGasPhysicalDeliveryPointsCategory(string value)
        {
            switch (value)
            {
                case MdmOrmGasPhysicalDeliveryPointsCategory.Input:
                    return MdmPhysicalDeliveryPointsCategory.GasInput;
                case MdmOrmGasPhysicalDeliveryPointsCategory.OutputInterconnection:
                    return MdmPhysicalDeliveryPointsCategory.GasOutputInterconnection;
                case MdmOrmGasPhysicalDeliveryPointsCategory.Output:
                    return MdmPhysicalDeliveryPointsCategory.GasOutput;
                case MdmOrmGasPhysicalDeliveryPointsCategory.CabinVirtual:
                    return MdmPhysicalDeliveryPointsCategory.GasCabinVirtual;
                case MdmOrmGasPhysicalDeliveryPointsCategory.TransportationUser:
                    return MdmPhysicalDeliveryPointsCategory.GasTransportationUser;
                case MdmOrmGasPhysicalDeliveryPointsCategory.CabinMeasure:
                    return MdmPhysicalDeliveryPointsCategory.GasCabinMeasure;
                default:
                    return null;
            }
        }
        private static string MapGasPhysicalDeliveryPointsCategory(MdmPhysicalDeliveryPointsCategory value)
        {
            switch (value)
            {
                case MdmPhysicalDeliveryPointsCategory.GasInput:
                    return MdmOrmGasPhysicalDeliveryPointsCategory.Input;
                case MdmPhysicalDeliveryPointsCategory.GasOutputInterconnection:
                    return MdmOrmGasPhysicalDeliveryPointsCategory.OutputInterconnection;
                case MdmPhysicalDeliveryPointsCategory.GasOutput:
                    return MdmOrmGasPhysicalDeliveryPointsCategory.Output;
                case MdmPhysicalDeliveryPointsCategory.GasCabinVirtual:
                    return MdmOrmGasPhysicalDeliveryPointsCategory.CabinVirtual;
                case MdmPhysicalDeliveryPointsCategory.GasTransportationUser:
                    return MdmOrmGasPhysicalDeliveryPointsCategory.TransportationUser;
                case MdmPhysicalDeliveryPointsCategory.GasCabinMeasure:
                    return MdmOrmGasPhysicalDeliveryPointsCategory.CabinMeasure;
                default:
                    return null;
            }
        }
        private static MdmPhysicalDeliveryPointsCategory? MapWaterPhysicalDeliveryPointsCategory(string value)
        {
            switch (value)
            {

                case MdmOrmWaterPhysicalDeliveryPointsCategory.Output:
                    return MdmPhysicalDeliveryPointsCategory.WaterOutput;
                case MdmOrmWaterPhysicalDeliveryPointsCategory.Input:
                    return MdmPhysicalDeliveryPointsCategory.WaterInput;
                case MdmOrmWaterPhysicalDeliveryPointsCategory.IndustrialExhaust:
                    return MdmPhysicalDeliveryPointsCategory.WaterIndustrialExhaust;
                case MdmOrmWaterPhysicalDeliveryPointsCategory.Condominium:
                    return MdmPhysicalDeliveryPointsCategory.WaterCondominium;
                case MdmOrmWaterPhysicalDeliveryPointsCategory.Divisional:
                    return MdmPhysicalDeliveryPointsCategory.WaterDivisional;
                case MdmOrmWaterPhysicalDeliveryPointsCategory.MeteoricWater:
                    return MdmPhysicalDeliveryPointsCategory.WaterMeteoricWater;
                case MdmOrmWaterPhysicalDeliveryPointsCategory.SewerDrain:
                    return MdmPhysicalDeliveryPointsCategory.WaterSewerDrain;
                case MdmOrmWaterPhysicalDeliveryPointsCategory.Process:
                    return MdmPhysicalDeliveryPointsCategory.WaterProcess;
                default:
                    return null;
            }
        }

        private static string MapWaterPhysicalDeliveryPointsCategory(MdmPhysicalDeliveryPointsCategory value)
        {
            switch (value)
            {

                case MdmPhysicalDeliveryPointsCategory.WaterOutput:
                    return MdmOrmWaterPhysicalDeliveryPointsCategory.Output;
                case MdmPhysicalDeliveryPointsCategory.WaterInput:
                    return MdmOrmWaterPhysicalDeliveryPointsCategory.Input;
                case MdmPhysicalDeliveryPointsCategory.WaterIndustrialExhaust:
                    return MdmOrmWaterPhysicalDeliveryPointsCategory.IndustrialExhaust;
                case MdmPhysicalDeliveryPointsCategory.WaterCondominium:
                    return MdmOrmWaterPhysicalDeliveryPointsCategory.Condominium;
                case MdmPhysicalDeliveryPointsCategory.WaterDivisional:
                    return MdmOrmWaterPhysicalDeliveryPointsCategory.Divisional;
                case MdmPhysicalDeliveryPointsCategory.WaterMeteoricWater:
                    return MdmOrmWaterPhysicalDeliveryPointsCategory.MeteoricWater;
                case MdmPhysicalDeliveryPointsCategory.WaterSewerDrain:
                    return MdmOrmWaterPhysicalDeliveryPointsCategory.SewerDrain;
                case MdmPhysicalDeliveryPointsCategory.WaterProcess:
                    return MdmOrmWaterPhysicalDeliveryPointsCategory.Process;
                default:
                    return null;
            }
        }

        private static TrnStringArrayFilter ConvertToOrmElectricPhysicalDeliveryPointsCategory(this TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory> filter)

        {
            if (filter == null)
                return null;

            var ormValue = new TrnStringArrayFilter();

            ormValue.Mode = filter.Mode;
            ormValue.Text = filter.Text;

            ormValue.FromValue = filter.FromValue?
                .Select(x => MdmRepositoryMappingV1Helper.MapElectricPhysicalDeliveryPointsCategory(x)).Where(x => !string.IsNullOrWhiteSpace(x))
                .Concat(filter.FromValue
                    .Where(t => t == MdmPhysicalDeliveryPointsCategory.ElectricProduction)
                    .Select(t => MdmOrmElectricPhysicalDeliveryPointsCategory.ProductionPhotovoltaic)
                    ).ToList();

            ormValue.ToValue = filter.ToValue?
                .Select(x => MdmRepositoryMappingV1Helper.MapElectricPhysicalDeliveryPointsCategory(x)).Where(x => !string.IsNullOrWhiteSpace(x))
                .Concat(filter.ToValue
                    .Where(t => t == MdmPhysicalDeliveryPointsCategory.ElectricProduction)
                    .Select(t => MdmOrmElectricPhysicalDeliveryPointsCategory.ProductionPhotovoltaic)
                ).ToList();

            ormValue.Value = filter.Value?
                .Select(x => MdmRepositoryMappingV1Helper.MapElectricPhysicalDeliveryPointsCategory(x)).Where(x => !string.IsNullOrWhiteSpace(x))
                .Concat(filter.Value
                    .Where(t => t == MdmPhysicalDeliveryPointsCategory.ElectricProduction)
                    .Select(t => MdmOrmElectricPhysicalDeliveryPointsCategory.ProductionPhotovoltaic)
                ).ToList();

            return ormValue;
        }
        private static TrnStringArrayFilter ConvertToOrmWaterPhysicalDeliveryPointsCategory(this TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory> filter)
        {
            if (filter == null)
                return null;

            var ormValue = new TrnStringArrayFilter();

            ormValue.Mode = filter.Mode;
            ormValue.Text = filter.Text;

            ormValue.FromValue = filter.FromValue?
                .Select(x => MdmRepositoryMappingV1Helper.MapWaterPhysicalDeliveryPointsCategory(x)).Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            ormValue.ToValue = filter.ToValue?
                .Select(x => MdmRepositoryMappingV1Helper.MapWaterPhysicalDeliveryPointsCategory(x)).Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            ormValue.Value = filter.Value?
                .Select(x => MdmRepositoryMappingV1Helper.MapWaterPhysicalDeliveryPointsCategory(x)).Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            return ormValue;
        }
        private static TrnStringArrayFilter ConvertToOrmGasPhysicalDeliveryPointsCategory(this TrnEnumArrayFilter<MdmPhysicalDeliveryPointsCategory> filter)
        {

            if (filter == null)
                return null;

            var ormValue = new TrnStringArrayFilter();

            ormValue.Mode = filter.Mode;
            ormValue.Text = filter.Text;

            ormValue.FromValue = filter.FromValue?
                .Select(x => MdmRepositoryMappingV1Helper.MapGasPhysicalDeliveryPointsCategory(x)).Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            ormValue.ToValue = filter.ToValue?
                .Select(x => MdmRepositoryMappingV1Helper.MapGasPhysicalDeliveryPointsCategory(x)).Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            ormValue.Value = filter.Value?
                .Select(x => MdmRepositoryMappingV1Helper.MapGasPhysicalDeliveryPointsCategory(x)).Where(x => !string.IsNullOrWhiteSpace(x))
                .ToList();

            return ormValue;
        }
    }
}
