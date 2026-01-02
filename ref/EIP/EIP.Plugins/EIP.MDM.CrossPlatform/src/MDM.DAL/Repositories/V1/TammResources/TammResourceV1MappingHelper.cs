using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammResources;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.IMP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.STE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XLUT;
using Terranova.Tamm.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using System.Linq;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammResources
{
    public static class TammResourceV1MappingHelper
    {
        public static TammResourceV1 MapTammResourceV1Plant(IMP imp, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = imp.GetId(context.Encryptor),
                Kind = TammResourceSetKind.Plant,
                Services = new List<MdmServiceKind>() { imp.KS },
                Value = imp.DIA,
            };
        }

        public static TammResourceV1 MapTammResourceV1Customer(UFIEx ufiEx, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = ufiEx.GetId(context.Encryptor),
                Kind = TammResourceSetKind.Customer,
                Services = new List<MdmServiceKind>(),
                Value = ufiEx.DESCR,
            };
        }

        public static TammResourceV1 MapTammResourceV1State(CSE cse, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = TammResourceSetKind.State.ToString(),
                Kind = TammResourceSetKind.State,
                Services = new List<MdmServiceKind>(),
                Value = cse.DREG,
            };
        }

        public static TammResourceV1 MapTammResourceV1Province(CSE cse, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = TammResourceSetKind.Province.ToString(),
                Kind = TammResourceSetKind.Province,
                Services = new List<MdmServiceKind>(),
                Value = cse.DPRO,
            };
        }

        public static TammResourceV1 MapTammResourceV1City(CSE cse, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = cse.GetId(context.Encryptor),
                Kind = TammResourceSetKind.City,
                Services = new List<MdmServiceKind>(),
                Value = cse.DCOM,
            };
        }

        public static TammResourceV1 MapTammResourceV1PostalCode(CSE cse, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = cse.GetId(context.Encryptor),
                Kind = TammResourceSetKind.PostalCode,
                Services = new List<MdmServiceKind>(),
                Value = cse.ZIP,
            };
        }

        public static TammResourceV1 MapTammResourceV1Street(STE ste, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = ste.GetId(context.Encryptor),
                Kind = TammResourceSetKind.Street,
                Services = new List<MdmServiceKind>(),
                Value = ste.DST,
            };
        }

        public static TammResourceV1 MapTammResourceV1Block(STE ste, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = TammResourceSetKind.Block.ToString(),
                Kind = TammResourceSetKind.Block,
                Services = new List<MdmServiceKind>(),
                Value = ste.LOC,
            };
        }

        public static TammResourceV1 MapTammResourceV1DeviceBrandModel(MMUEx mmuEx, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = TammResourceSetKind.DeviceBrandModel.ToString(),
                Kind = TammResourceSetKind.DeviceBrandModel,
                Services = new List<MdmServiceKind>() { mmuEx.KS },
                Value = mmuEx.BRAND_MODEL,
            };
        }

        public static TammResourceV1 MapTammResourceV1DeviceBrandModelSemicolon(MMUEx mmuEx, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = TammResourceSetKind.DeviceBrandModelSemicolon.ToString(),
                Kind = TammResourceSetKind.DeviceBrandModelSemicolon,
                Services = new List<MdmServiceKind>() { mmuEx.KS },
                Value = mmuEx.BRAND_MODEL,
            };
        }

        public static TammResourceV1 MapTammResourceV1DeviceBrand(MMUEx mmuEx, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = TammResourceSetKind.DeviceBrand.ToString(),
                Kind = TammResourceSetKind.DeviceBrand,
                Services = new List<MdmServiceKind>() { mmuEx.KS },
                Value = mmuEx.MAM,
            };
        }

        public static TammResourceV1 MapTammResourceV1DeviceModel(MMUEx mmuEx, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = TammResourceSetKind.DeviceModel.ToString(),
                Kind = TammResourceSetKind.DeviceModel,
                Services = new List<MdmServiceKind>() { mmuEx.KS },
                Value = mmuEx.MOM,
            };
        }

        public static TammResourceV1 MapTammResourceV1SimBrand(MSEEx mseEx, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = TammResourceSetKind.SimBrand.ToString(),
                Kind = TammResourceSetKind.SimBrand,
                Services = new List<MdmServiceKind>() { mseEx.KS },
                Value = mseEx.SIM_OPE,
            };
        }

        public static TammResourceV1 MapTammResourceV1HesProtocolCode(XLUT xlut, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = xlut.DL,
                Kind = TammResourceSetKind.HesProtocolCode,
                Services = MapServicesList(xlut.LKS),
                Value = xlut.DL.ToDeviceHesProtocolV1().Description,
            };
        }

        // TODO: make it automatic
        private static List<MdmServiceKind> MapServicesList(string services)
        {
            List<MdmServiceKind> servicesList = new List<MdmServiceKind>();

            if (services.Contains("E"))
                servicesList.Add(MdmServiceKind.Electric);
            if (services.Contains("G"))
                servicesList.Add(MdmServiceKind.Gas);
            if (services.Contains("L"))
                servicesList.Add(MdmServiceKind.Gpl);
            if (services.Contains("H"))
                servicesList.Add(MdmServiceKind.Water);
            if (services.Contains("P"))
                servicesList.Add(MdmServiceKind.Cathodic);
            if (services.Contains("T"))
                servicesList.Add(MdmServiceKind.DistrictHeating);
            if (services.Contains("F"))
                servicesList.Add(MdmServiceKind.Drainage);
            if (services.Contains("R"))
                servicesList.Add(MdmServiceKind.Noise);
            if (services.Contains("M"))
                servicesList.Add(MdmServiceKind.FineParticles);
            if (services.Contains("U"))
                servicesList.Add(MdmServiceKind.Radiation);
            if (services.Contains("V"))
                servicesList.Add(MdmServiceKind.AirQuality);
            if (services.Contains("Z"))
                servicesList.Add(MdmServiceKind.MHz_169);
            if (services.Contains("Y"))
                servicesList.Add(MdmServiceKind.Power_Line);
            if (services.Contains("X"))
                servicesList.Add(MdmServiceKind.PointToPoint);
            if (services.Contains("A"))
                servicesList.Add(MdmServiceKind.All);

            return servicesList;
        }

        public static TammResourceV1 MapTammResourceV1(SINFO sinfo, MdmEnvironmentKind environment, ITrnContext context)
        {
            return new TammResourceV1
            {
                Key = sinfo.GetId(context.Encryptor),
                Kind = TammResourceSetKind.Company,
                Services = environment.GetAvailableServices(),
                Value = sinfo.DNE1,
            };
        }

        public static TammResourceV1 MapTammResourceV1<T>(TrnEnum<T> resource, TammResourceSetKind resourceSet, List<MdmServiceKind> services, ITrnContext context, bool useDBDescriptionAsKey = false)
            where T : struct, IConvertible
        {
            return new TammResourceV1
            {
                Key = useDBDescriptionAsKey ? resource.GetDbDescription() : resource.Value().ToString(),
                Kind = resourceSet,
                Services = services,
                Value = resource.Description(),
            };
        }

        public static TammResourceV1 MapTammResourceV1MdmDeviceEvent(TrnEnum<MdmDeviceEvent> resource, TammResourceSetKind resourceSet, List<MdmServiceKind> services, ITrnContext context)
        {
            var enumIndex = (int)resource.Value.Value;
            var category = resource.Value.Value.GetDeviceEventSettings()?.Category;

            return new TammResourceV1
            {
                Key = resource.Value().ToString(),
                Kind = resourceSet,
                Services = services,
                Value = $"{resource.Description() + " " + "(" + enumIndex + ")" }",
                Categories = category == null ? null : new List<string> { category.ToString() },
                AdditionalInfo = new Dictionary<string, string>() { { "keyIndex", ((int)resource.Value()).ToString() } }
            };
        }

        public static TammResourceV1 MapTammResourceV1MdmAlarmCategory(TrnEnum<MdmAlarmCategory> resource, TammResourceSetKind resourceSet, MdmServiceKind service, ITrnContext context)
        {
            var sources = resource.Value.Value.GetAlarmSource();
            var categories = new List<string>();
            if (!sources.IsNullOrEmpty())
                categories.AddRange(sources.Select(x => x.ToString()));

            return new TammResourceV1
            {
                Key = resource.Value().ToString(),
                Kind = resourceSet,
                Services = new List<MdmServiceKind> { service },
                Value = resource.Description(),
                Categories = categories
            };
        }

        public static TammResourceV1 MapTammResourceV1MdmAlarmValue(int resource, TammResourceSetKind resourceSet, List<MdmServiceKind> services, ITrnContext context)
        {
            var alarmCategories = resource.GetAlarmCategory();
            var categories = new List<string>();
            if (!alarmCategories.IsNullOrEmpty())
                categories.AddRange(alarmCategories.Select(x => x.ToString()));

            return new TammResourceV1
            {
                Key = resource.ToString(),
                Kind = resourceSet,
                Services = services,
                Value = resource.GetAlarmDescription(context),
                Categories = categories
            };
        }

        public static TammResourceV1 MapTammResourceV1<T>(TrnEnum<T> resource, TammResourceSetKind resourceSet, MdmServiceKind service, ITrnContext context, bool useDBDescriptionAsKey = false)
            where T : struct, IConvertible
        {
            return MapTammResourceV1(resource, resourceSet, new List<MdmServiceKind>() { service }, context, useDBDescriptionAsKey);
        }

        public static TammResourceV1 MapTammResourceV1MdmWorkOrderCode(string workOrderCode, MdmServiceKind[] supportedServices, ITrnContext context)
        {
            Func<string, string> GetResourceOrDefault = (code) =>
            {
                string description = null;
                MdmInternalWorkOrderCode internalCode;
                bool parsed = DBEnum.DBEnum<MdmInternalWorkOrderCode>.TryParse(code, out internalCode, true);
                if (parsed)
                    description = internalCode.Wrap(context).Description;

                return !description.IsNullOrEmpty() ? description : code;
            };

            return new TammResourceV1
            {
                Key = workOrderCode,
                Kind = TammResourceSetKind.MdmWorkOrderCode,
                Services = new List<MdmServiceKind>(supportedServices),
                Value = GetResourceOrDefault(workOrderCode),
            };
        }

        public static TammResourceV1 MapTammResourceV1MdmDeviceDataCode(string deviceDataCode, ITrnContext context)
        {
            Func<string, string> GetResourceOrDefault = (code) =>
            {
                try
                {
                    var resource = MdmDeviceDataCodeExtensions.GetDeviceDataCodeResource(deviceDataCode, context.Resources, context.User.GetCultureInfo());

                    return resource;
                }
                catch
                {
                    return null;
                }
            };

            string res = GetResourceOrDefault(deviceDataCode);
            string resText = !res.IsNullOrEmpty() ? (" - " + res) : string.Empty;

            return new TammResourceV1
            {
                Key = deviceDataCode,
                Kind = TammResourceSetKind.MdmDeviceDataCode,
                Services = new List<MdmServiceKind>(),
                Value = $"{deviceDataCode}{resText}",
            };
        }

        public static TammResourceV1 MapTammResourceV1Plugin(M_PLG plg, ITrnContext context)
        {
            var resource = new TammResourceV1
            {
                Key = plg.GetId(context.Encryptor),
                Kind = TammResourceSetKind.Plugin,
                Value = plg.TYP.Wrap(context).Description ?? plg.DPL,
            };

            switch (plg.TYP)
            {
                case MdmHesPluginKind.EnelTwoBeat:
                    resource.Services = new List<MdmServiceKind>() { MdmServiceKind.Electric };
                    break;

                case MdmHesPluginKind.Atlantica:
                    resource.Services = new List<MdmServiceKind>() { MdmServiceKind.Electric };
                    break;

                case MdmHesPluginKind.Terranova:
                default:
                    resource.Services = new List<MdmServiceKind>() { MdmServiceKind.Electric, MdmServiceKind.Gas, MdmServiceKind.Water };
                    break;
            }

            return resource;
        }

        public static TammResourceV1 MapTammResourceV1MdmCommandCode(string commandCode, MdmServiceKind[] supportedServices, ITrnContext context)
        {
            Func<string, string> GetResourceOrDefault = (code) =>
            {
                return MdmCommandCodeExtensions.GetCommandCodeResource(commandCode, context.Resources, context.User.GetCultureInfo()).IfNullOrEmpty(() => commandCode);
            };

            return new TammResourceV1
            {
                Key = commandCode,
                Kind = TammResourceSetKind.MdmCommandCode,
                Services = new List<MdmServiceKind>(supportedServices),
                Value = GetResourceOrDefault(commandCode),
            };
        }

        public static TammResourceV1 MapTammResourceV1MdmEndDeviceConfigurationCode(string commandCode, MdmServiceKind[] supportedServices, ITrnContext context)
        {
            Func<string, string> GetResourceOrDefault = (code) =>
            {
                return MdmEndDeviceConfigurationCodeExtensions.GetMdmEndDeviceConfigurationCodeResource(commandCode, context.Resources, context.User.GetCultureInfo()).IfNullOrEmpty(() => commandCode);
            };

            return new TammResourceV1
            {
                Key = commandCode,
                Kind = TammResourceSetKind.MdmEndDeviceConfigurationCode,
                Services = new List<MdmServiceKind>(supportedServices),
                Value = GetResourceOrDefault(commandCode),
            };
        }

        public static TammResourceV1 MapTammResourceV1MdmEndDeviceConfigurationProfileCode(string commandCode, MdmServiceKind[] supportedServices, ITrnContext context)
        {
            Func<string, string> GetResourceOrDefault = (code) =>
            {
                return MdmEndDeviceConfigurationProfileCodeExtensions.GetMdmEndDeviceConfigurationProfileCodeResource(commandCode, context.Resources, context.User.GetCultureInfo()).IfNullOrEmpty(() => commandCode);
            };

            return new TammResourceV1
            {
                Key = commandCode,
                Kind = TammResourceSetKind.MdmEndDeviceConfigurationProfileCode,
                Services = new List<MdmServiceKind>(supportedServices),
                Value = GetResourceOrDefault(commandCode),
            };
        }
    }
}