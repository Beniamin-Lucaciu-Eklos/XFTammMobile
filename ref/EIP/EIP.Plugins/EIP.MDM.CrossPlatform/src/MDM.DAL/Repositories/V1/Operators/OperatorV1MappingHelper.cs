using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwProfiles;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Operators
{
    public static class OperatorV1MappingHelper
    {
        public static OperatorV1 MapOperatorV1FromOPE(OPE ope, CompanyMainInfoV1 company, SwProfileReducedV1 swProfile, ITrnContext context)
        {
            Dictionary<MdmEnvironmentKind, TrnEnumCollection<MdmServiceKind>> enabledServices = OPEHelper.GetEnabledServices(ope, context);

            return new OperatorV1()
            {
                Id = ope.GetId(context.Encryptor),
                Description = ope.DOP,
                PhoneNumber = ope.TEL,
                Fax = ope.FAX,
                Address = ope.IND,
                ZipCode = ope.CAP,
                City = ope.CIT,
                Province = ope.PRO,
                Nationality = ope.NAZ,
                UserName = ope.USN,
                Email = ope.EML,

                Company = company,

                SwProfile = swProfile,

                SmartMeteringEnabledServices = enabledServices.ContainsKey(MdmEnvironmentKind.SmartMetering)
                                                ? enabledServices[MdmEnvironmentKind.SmartMetering]
                                                : null,
                SmartGridEnabledServices = enabledServices.ContainsKey(MdmEnvironmentKind.SmartGrid)
                                                ? enabledServices[MdmEnvironmentKind.SmartGrid]
                                                : null,
                SmartThingsEnabledServices = enabledServices.ContainsKey(MdmEnvironmentKind.SmartThings)
                                                ? enabledServices[MdmEnvironmentKind.SmartThings]
                                                : null,
                SmartLightingEnabledServices = enabledServices.ContainsKey(MdmEnvironmentKind.SmartLighting)
                                                ? enabledServices[MdmEnvironmentKind.SmartLighting]
                                                : null,
                SmartNetworkEnabledServices = enabledServices.ContainsKey(MdmEnvironmentKind.SmartNetwork)
                                                ? enabledServices[MdmEnvironmentKind.SmartNetwork]
                                                : null
            };
        }

        public static OperatorV1 MapOperatorV1FromOPEEx(OPEEx opeEx, ITrnContext context)
        {
            string kocw = string.IsNullOrWhiteSpace(opeEx.KOCW) ? "XXXX" : opeEx.KOCW;    

            SINFOKEY keySinfo = new SINFOKEY() { IDN = opeEx.IDN };
            OPCKEY keyOpc = new OPCKEY() { IDN = opeEx.IDN, KOC = kocw };
            OperatorV1 operatorV1 = MapOperatorV1FromOPE(opeEx, null, null, context);

            if (operatorV1.Company == null)
            {
                operatorV1.Company = new CompanyMainInfoV1()
                {
                    Id = keySinfo.GetId(context.Encryptor),
                    Description = opeEx.DNE1
                };
            }

            if (operatorV1.SwProfile == null)
            {
                operatorV1.SwProfile = new SwProfileReducedV1()
                {
                    Id = keyOpc.GetId(context.Encryptor),
                    Company = operatorV1.Company,
                    Application = opeEx.APPN.Wrap(context),
                    Description = opeEx.DOC
                };
            }

            return operatorV1;
        }

        public static OPEEx MapOperatorV1(OperatorV1 ope, ITrnContext context)
        {
            OPEKEY keyOpe = TrnModelKey.FromId<OPEKEY>(ope.Id, context.Encryptor);
            OPCKEY keyOpc = TrnModelKey.FromId<OPCKEY>(ope.SwProfile?.Id, context.Encryptor);

            OPEEx opeEx = new OPEEx()
            {
                IDN = keyOpe.IDN,
                KOP = keyOpe.KOP,
                USN = ope.UserName,
                DOP = ope.Description,
                TEL = ope.PhoneNumber,
                FAX = ope.Fax,
                IND = ope.Address,
                CAP = ope.ZipCode,
                CIT = ope.City,
                PRO = ope.Province,
                NAZ = ope.Nationality,
                EML = ope.Email,
                DNE1 = ope.Company?.Description,
                DOC = ope.SwProfile?.Description,
                APPN = ope.SwProfile.Application.IfNull(() => TrnApplicationKind.Desktop),
                KOCW = keyOpc.KOC
            };

            OPEHelper.SetEnabledServices(opeEx, MdmEnvironmentKind.SmartMetering, ope.SmartMeteringEnabledServices, context);
            OPEHelper.SetEnabledServices(opeEx, MdmEnvironmentKind.SmartGrid, ope.SmartGridEnabledServices, context);
            OPEHelper.SetEnabledServices(opeEx, MdmEnvironmentKind.SmartThings, ope.SmartThingsEnabledServices, context);
            OPEHelper.SetEnabledServices(opeEx, MdmEnvironmentKind.SmartLighting, ope.SmartLightingEnabledServices, context);
            OPEHelper.SetEnabledServices(opeEx, MdmEnvironmentKind.SmartNetwork, ope.SmartNetworkEnabledServices, context);

            return opeEx;
        }
    }
}