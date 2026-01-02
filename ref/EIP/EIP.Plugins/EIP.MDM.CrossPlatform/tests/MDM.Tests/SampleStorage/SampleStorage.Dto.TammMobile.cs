using EIP.Plugin.MDM.Tests.SampleData.NET46.TammMobile;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Settings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.OPE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.WFM;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public static TammMobileLicenseRequestV1 BuildSampleTammMobileLicenseRequest(ITrnContext context, string idh = SampleORM.SampleIDH, string idn = SampleORM.SampleIDN, string khht = SampleORM.SampleKey3Digit)
        {
            string wfmId = new WFMKEY { IDH = idh, IDN = idn }.GetId();

            return new TammMobileLicenseRequestV1
            {
                ActivationKey = SampleORM.SampleMOBACTID,
                ApplicationVersion = SampleORM.SampleMOBAPPV,
                DeviceId = SampleORM.SampleMOBDEVICEID,
                HandHeldId = new M_MOBHHTKEY { IDN = idn, KHHT = khht }.GetId(),
                HandHeldInfo = BuildSampleHandHeldInfoV1(),
                Operator = "Operator",
                Platform = TammMobilePlatform.Android,
                WfmId = wfmId,
            };
        }

        public static TammMobileDeviceSecurityKeysRequestV1 BuildSampleTammMobileDeviceSecurityKeysRequestV1(ITrnContext context, string idh = SampleORM.SampleIDH, string idn = SampleORM.SampleIDN, string khht = SampleORM.SampleKey3Digit)
        {
            var opeId = new OPEKEY { IDN = idn, KOP = SampleORM.SampleKOP }.GetId(context.Encryptor);

            return new TammMobileDeviceSecurityKeysRequestV1()
            {
                DeviceSerialNumber = SampleORM.SampleCODMSE,
                SupplyPointCode = SampleORM.SampleCODUTE,
                DeviceModelCode = SampleORM.SampleMOM,
                DeviceKind = TammMobileDeviceKind.GdM,
                Source = TammMobileHandHeldRequestSource.WorkOrder,
                SourceId = "123456790",
                SourceExternalId = "ABCDEFGHILMNO",
                HandHeldId = new M_MOBHHTKEY { IDN = idn, KHHT = khht }.GetId(),
                HandHeldInfo = BuildSampleHandHeldInfoV1(),
                ApplicationVersion = SampleORM.SampleMOBAPPV,
                Platform = TammMobilePlatform.Android,
                SourceCode = "DeviceReprogramming",
                SourceActivityCode = "DiagnosticsReset",
            };
        }

        public static HandHeldInfoV1 BuildSampleHandHeldInfoV1()
        {
            return new HandHeldInfoV1
            {
                Brand = "Brand",
                Description = "Description",
                Imei = "23423423442",
                Model = "Model",
                OsVersion = "Os",
                SerialNumber = "24df24f34f33f",
            };
        }

        public static class TammMobile
        {
            public static TammMobileSettingsEditV1 BuildTammMobileSettingsEditV1(List<SwModuleActivationInfoV1> modules)
            {
                return new TammMobileSettingsEditV1()
                {
                    AssignedLicensesTotalNumber = 10,
                    LicenseAssignmentMode = TammMobileLicenseAssignmentMode.Manual,
                    NumberOfTokenLicenseValidityDays = 10,
                    NumberOfExpiredLicenseTolleranceDays = 5,
                    SwModuleActivationInfo = modules.ToReduced(),
                    WebServerUrl = "10.0.0.19:8080",
                    MeterProgrammerId = "1001"
                };
            }

            public static void InsertMobileModules(IMdmUnitOfWork uow)
            {
                ITrnQueryBuilder qb = null;
                qb = uow.CreateQueryBuilder();

                qb.Append($@"
                            insert into XMDL (APPN, CMDL, LNG, NMDL, DMDL) select 'M', 'TMAP', 'IT', 'R-XMB2', 'RETIAMM MOBILE - RMB - Modulo Base per piattaforma Android' where not exists (select * from XMDL where APPN='M' and CMDL='TMAP' and LNG='IT');	
                            insert into XMDL (APPN, CMDL, LNG, NMDL, DMDL) select 'M', 'TMAP', 'EN', 'R-XMB2', 'TAMM MOBILE - RMB - Base module for Android platform' where not exists (select * from XMDL where APPN='M' and CMDL='TMAP' and LNG='EN');	
                            insert into XMDL (APPN, CMDL, LNG, NMDL, DMDL) select 'M', 'TMWP', 'IT', 'R-XMB1', 'RETIAMM MOBILE - RMB - Modulo Base per piattaforma Windows Desktop' where not exists (select * from XMDL where APPN='M' and CMDL='TMWP' and LNG='IT');	
                            insert into XMDL (APPN, CMDL, LNG, NMDL, DMDL) select 'M', 'TMWP', 'EN', 'R-XMB1', 'TAMM MOBILE - RMB - Base module for Windows Desktop platform' where not exists (select * from XMDL where APPN='M' and CMDL='TMWP' and LNG='EN');
                            insert into XMDL (APPN, CMDL, LNG, NMDL, DMDL) select 'M', 'TSMP', 'IT', 'R-EMB4', 'RETIAMM MOBILE - RMB - Gestione GDM interfaccia Enel SM-PR' where not exists (select * from XMDL where APPN='M' and CMDL='TSMP' and LNG='IT');	
                            insert into XMDL (APPN, CMDL, LNG, NMDL, DMDL) select 'M', 'TSMP', 'EN', 'R-EMB4', 'TAMM MOBILE - RMB - Enel SM-PR interface management for 1G and 2G home meters' where not exists (select * from XMDL where APPN='M' and CMDL='TSMP' and LNG='EN');
                            ");

                qb.Execute();
            }

            public static partial class TammMobileOutcome
            {
                public static TammMobileOutcomeV1Builder Outcome(TrnDtoSettings dtoSettings) => new TammMobileOutcomeV1Builder(dtoSettings);
            }
        }
    }
}