using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CFGNEG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.CSE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.IMP;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_CAM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_FRMW;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_SCFG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.STE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XMDL;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_ILPDE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MDMCOMTRACE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH;
using System.ComponentModel.Design;
using Terranova.EIP.Model.Unit;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies
{
    public static class CompanyV1MappingHelper
    {
        public static CompanyV1 MapCompanyV1(SINFO sinfo, ITrnContext context)
        {
            TimeSpan? endOfGasDay = sinfo.OFG.HasValue ? new TimeSpan(sinfo.OFG.Value, 0, 0) : (TimeSpan?)null;
            TimeSpan? endOfElectricDay = sinfo.OFE.HasValue ? new TimeSpan(sinfo.OFE.Value, 0, 0) : (TimeSpan?)null;
            TimeSpan? endOfWaterDay = sinfo.OFH.HasValue ? new TimeSpan(sinfo.OFH.Value, 0, 0) : (TimeSpan?)null;

            return new CompanyV1()
            {
                Id = sinfo.GetId(context.Encryptor),
                InternalId = sinfo.IDN,
                ExternalId = sinfo.IDNEX,
                Code = sinfo.DISCO,
                Description = sinfo.DNE1,
                EndOfGasDay = endOfGasDay,
                EndOfElectricDay = endOfElectricDay,
                EndOfWaterDay = endOfWaterDay,
                DaylightSavingTime = sinfo.LHC.Wrap(context),
                TimeZone = sinfo.TMZ.Wrap(context),
                Language = sinfo.LNG.Wrap(context)
            };
        }

        public static SINFO MapCompanyV1(CompanyV1 company, ITrnContext context)
        {
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(company.Id, context.Encryptor);

            return new SINFO()
            {
                IDN = keySinfo.IDN ?? company.InternalId,
                IDNEX = company.ExternalId,
                DISCO = company.Code,
                DNE1 = company.Description,
                OFG = company.EndOfGasDay?.Hours,
                OFE = company.EndOfElectricDay?.Hours,
                OFH = company.EndOfWaterDay?.Hours,
                LHC = company.DaylightSavingTime,
                TMZ = company.TimeZone,
                LNG = company.Language
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(XMDLEX xmdlEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = xmdlEx.IDN }.GetId(context.Encryptor),
                Description = xmdlEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(CSEEx cseEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = cseEx.IDN }.GetId(context.Encryptor),
                Description = cseEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(STEEx steEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = steEx.IDN }.GetId(context.Encryptor),
                Description = steEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(IMPEx impEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = impEx.IDN }.GetId(context.Encryptor),
                Description = impEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(UFIEx ufiEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = ufiEx.IDN }.GetId(context.Encryptor),
                Description = ufiEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(UTUEx utuEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = utuEx.IDN }.GetId(context.Encryptor),
                Description = utuEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(UTEEx uteEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = uteEx.IDN }.GetId(context.Encryptor),
                Description = uteEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(MSEEx mseEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = mseEx.IDN }.GetId(context.Encryptor),
                Description = mseEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(MSE mse, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = mse.IDN }.GetId(context.Encryptor),
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(CFGNEGEx cfgnegEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = cfgnegEx.IDN }.GetId(context.Encryptor),
                Description = cfgnegEx.DNE1,
            };
        }
        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_SCFGEx mscfgEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = mscfgEx.IDN }.GetId(context.Encryptor),
                Description = mscfgEx.DNE1,
            };
        }
        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_PROCEx m_procEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = m_procEx.IDN }.GetId(context.Encryptor),
                Description = m_procEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_CAMEx mcamEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = mcamEx.IDN }.GetId(context.Encryptor),
                Description = mcamEx.SINFO_DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_ILPQMonthlyGrouped ilpqM, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = ilpqM.IDN }.GetId(context.Encryptor),
                Description = ilpqM.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_ILPQDailyGrouped ilpqD, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = ilpqD.IDN }.GetId(context.Encryptor),
                Description = ilpqD.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_ILPQHourlyGrouped ilpqH, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = ilpqH.IDN }.GetId(context.Encryptor),
                Description = ilpqH.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_ILPDEHourlyGrouped ilpdeH, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = ilpdeH.IDN }.GetId(context.Encryptor),
                Description = ilpdeH.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(IQuarterHourlyGrouped iQH, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = iQH.IDN }.GetId(context.Encryptor),
                Description = iQH.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_FRMWEx frmwEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = frmwEx.IDN }.GetId(context.Encryptor),
                Description = frmwEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(string idn, string dne1, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = idn }.GetId(context.Encryptor),
                Description = dne1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_MOBACTEx m_mobactEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = m_mobactEx.IDN }.GetId(context.Encryptor),
                Description = m_mobactEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_ICOMDEx micomdEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = micomdEx.IDN }.GetId(context.Encryptor),
                Description = micomdEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_ICOMDREx micomdrEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = micomdrEx.IDN }.GetId(context.Encryptor),
                Description = micomdrEx.DNE1,
            };
        }


        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_IEVEEx ieveEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = ieveEx.IDN }.GetId(context.Encryptor),
                Description = ieveEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(UTELoadProfile uteLP, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = uteLP.IDN }.GetId(context.Encryptor),
                Description = uteLP.SINFO_DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_ILPQChartEx milpqChartEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = milpqChartEx.IDN }.GetId(context.Encryptor),
                Description = milpqChartEx.SINFO_DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(UTELoadProfileVersion uteLPInfo, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = uteLPInfo.IDN }.GetId(context.Encryptor),
                Description = uteLPInfo.SINFO_DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(UTELoadProfileRejected uteLPRejected, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = uteLPRejected.IDN }.GetId(context.Encryptor),
                Description = uteLPRejected.SINFO_DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_MDMCOMTRACEEx mdmComTraceEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = mdmComTraceEx.IDN }.GetId(context.Encryptor),
                Description = mdmComTraceEx.DNE1,
            };
        }

        public static SINFO MapCompanyMainInfoV1(CompanyMainInfoV1 company, ITrnContext context)
        {
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(company.Id, context.Encryptor);

            return new SINFO()
            {
                IDN = keySinfo.IDN,
                DNE1 = company.Description
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_COMDTEx comdtEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = comdtEx.IDN }.GetId(context.Encryptor),
                Description = comdtEx.DNE1,
            };
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_TRIGHEx mtrighEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = mtrighEx.IDN }.GetId(context.Encryptor),
                Description = mtrighEx.DNE1,
            };
        }

        public static string MapToInternalId(string id, ITrnContext context)
        {
            SINFOKEY keySinfo = TrnModelKey.FromId<SINFOKEY>(id, context.Encryptor);
            return keySinfo.IDN;
        }

        public static string MapToExternalId(string internalId, ITrnContext context)
        {
            var sinfoKey = new SINFOKEY() { IDN = internalId };
            var externalId = sinfoKey.GetId(context.Encryptor);
            return externalId;
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(ICompanyMainInfoV1 item, ITrnContext context)
        {
            var sinfoKey = new SINFOKEY() { IDN = item.IDN };
            var company = new CompanyMainInfoV1() { Id = sinfoKey.GetId(context.Encryptor), Description = item.SINFO_DNE1 };

            return company;
        }
    }
}