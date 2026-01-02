using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunicationPeriod;
using Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.DeviceCommunication._0001_MonthlyCommunications;
using Terranova.Tamm.Abstractions.V1.DeviceHesProtocols;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.Controllers.V1.DeviceCommunication
{
    public static class DeviceDataInput
    {
        public static void GenerateDataInput(DeviceCommunicationPeriodInfoV1UnitOfWork uow)
        {
            Dictionary<string, string> devices = new()
            {
                { "000121", "MIT19890315" },
                { "000122", "NIT19880214" },
                { "000123", "OIT19870113" },
                { "000124", "PIT19861130" },
                { "000125", "QIT19861029" },
                { "000126", "RIT19860928" }
            };

            ITrnQueryBuilder qb = uow.CreateQueryBuilder();

            qb.Append($@"
                EXEC SET_NEW_UTE @IDN = '{ SampleORM.TestIDN }', @CODUTE = 'IT250T19890315', @CODMSE = 'MIT19890315', @IDTLT = 'IDMIT19890315', @DMON = '20200101', @DMOF = '20220223', @PROTOCOL = '06', @BRAND = 'ITRON', @MODEL = 'SL7000', @FULLADDRESS = 'C3R3B0;C3V0R4;Casaletto Ceredano;48232;VIA ARZERIN;;;;', @KEY = '000121', @KPP = '441', @KTM = '03', @RAG = 'Q1P0B1 0BB7P70', @NOM = 'Mario', @COG = 'Rossi', @DPP = 'Prelievo', @FCAT = 'E', @FCM = '1';
                EXEC SET_NEW_UTE @IDN = '{ SampleORM.TestIDN }', @CODUTE = 'IT250T19880214', @CODMSE = 'NIT19880214', @IDTLT = 'NIT19880214', @DMON = '20200101', @DMOF = '20990101', @PROTOCOL = '07', @BRAND = 'CEWE', @MODEL = 'Prometer W', @FULLADDRESS = 'C3R3B0;C3V0R4;Casaletto Ceredano;48232;LUNGADIGE AGRIGENTO;;;;', @KEY = '000122', @KPP = '442', @KTM = '03', @RAG = 'T2P0B2 0BB7P70', @NOM = 'Paolo', @COG = 'Bianchi', @DPP = 'Misura', @FCAT = 'M', @FCM = '1';
                EXEC SET_NEW_UTE @IDN = '{ SampleORM.TestIDN }', @CODUTE = 'IT250T19861231', @CODMSE = 'OIT19870113', @IDTLT = 'OIT19870113', @DMON = '20200101', @DMOF = '20990101', @PROTOCOL = '05', @BRAND = 'ELSTER', @MODEL = 'A1700', @FULLADDRESS = 'C3R3B0;C3V0R4;Casaletto Ceredano;48232;CORSO Adolfo Antognoli;;;;', @KEY = '000123', @KPP = '443', @KTM = '03', @RAG = 'A3P0B3 0BB7P70', @NOM = 'Maria', @COG = 'Rosi', @DPP = 'Produzione', @FCAT = 'P', @FCM = '1';
                EXEC SET_NEW_UTE @IDN = '{ SampleORM.TestIDN }', @CODUTE = 'IT250T19861130', @CODMSE = 'PIT19861130', @IDTLT = 'PIT19861130', @DMON = '20200101', @DMOF = '20220225', @PROTOCOL = '02', @BRAND = 'new', @MODEL = 'new', @FULLADDRESS = 'C3R3B0;C3V0R4;Casaletto Ceredano;48232;CORSO ADIGE;;;;', @KEY = '000124', @KPP = '444', @KTM = '03', @RAG = 'B4P0B4 0BB7P70', @NOM = 'Società', @COG = 'Nuova srl', @DPP = 'Prelievo', @FCAT = 'E', @FCM = '1';
                EXEC SET_NEW_UTE @IDN = '{ SampleORM.TestIDN }', @CODUTE = 'IT250T19861029', @CODMSE = 'QIT19861029', @IDTLT = 'QIT19861029', @DMON = '20200101', @DMOF = '20990101', @PROTOCOL = '0B', @BRAND = 'new', @MODEL = 'new', @FULLADDRESS = 'C3R3B0;C3V0R4;Casaletto Ceredano;48232;LUNGADIGE AGUSELLI;;;;', @KEY = '000125', @KPP = '445', @KTM = '03', @RAG = 'N5P0B5 0BB7P70', @NOM = 'Rosa', @COG = 'Mari', @DPP = 'Prelievo', @FCAT = 'E', @FCM = '1';
                EXEC SET_NEW_UTE @IDN = '{ SampleORM.TestIDN }', @CODUTE = 'IT250T19860928', @CODMSE = 'RIT19860928', @IDTLT = 'RIT19860928', @DMON = '20200101', @DMOF = '20220212', @PROTOCOL = '03', @BRAND = 'new', @MODEL = 'new', @FULLADDRESS = 'C3R3B0;C3V0R4;Casaletto Ceredano;48232;CORSO Adolfo Antognoli;;;;', @KEY = '000126', @KPP = '446', @KTM = '03', @RAG = 'M6P0B6 0BB7P70', @NOM = 'Marco', @COG = 'Aranci', @DPP = 'Produzione', @FCAT = 'P', @FCM = '1';");
            
            foreach (var device in devices)
            {
                qb.Append($@"
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220214';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220215';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220216';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220217';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220218';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220219';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220220';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220221';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220222';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220223';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220224';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220225';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220226';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220227';
                    EXEC SET_MONTHLY_COMMUNICATIONS '{SampleORM.TestIDN}', '{device.Key}', '{device.Value}', '20220228';");
            }

            qb.Append($@"
                INSERT INTO MMU (IDN, KMU, KUT, KSE, DMON, DMOF, CODMSE, MAM, MOM, FMS, POI, POM, NCM, NDM, PRT, TEL, TELD, OPE, FTYM, IDTLT,UPS, UPD, KTM)
                VALUES('{ SampleORM.TestIDN }', '000130', '000121', '000124', '20220226', '20990101', 'PIT19861130', 'new', 'new', 'A', 6, 6, 0, 0, '02' , '4585623890', '4585623801', 'vodafone', '', '', 'auth@terranov...', '202111301251', '03');
                INSERT INTO MMU (IDN, KMU, KUT, KSE, DMON, DMOF, CODMSE, MAM, MOM, FMS, POI, POM, NCM, NDM, PRT, TEL, TELD, OPE, FTYM, IDTLT,UPS, UPD, KTM)
                VALUES('{ SampleORM.TestIDN }', '000131', '000126', '000126', '20220215', '20990101', 'RIT19860928', 'new', 'new', 'A', 6, 6, 0, 0, '02' , '4585623890', '4585623801', 'vodafone', '', '', 'auth@terranov...', '202111301251', '03');");
            qb.Execute();
        }
    }

    public static class DeviceDataOutput
    {
        public static ExpectedOutput DeviceSerialNumber_214 { get; } = new ExpectedOutput()
        {
            SupplyPointCode = "IT250T19880214",
            DeviceSerialNumber = "NIT19880214",
            MdmPhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricCabinMeasure,
            MdmMeterCategoryForElectricServiceKind = MdmMeterCategoryForElectricServiceKind.GME,
            Protocol = DeviceHesProtocolCode.CEWE,
            ExpectedDayCommunications = new ExpectedDayCommunications(new string[] { "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", }),
            ActualDayCommunicationsCount = new ExpectedDayCommunications(new string[] { "1", "2", "5", "1", "1", "1", "20", "0", "0", "1", "2", "1", "1", "1", "1", })
        };

        public static ExpectedOutput DeviceSerialNumber_113 { get; } = new ExpectedOutput()
        {
            SupplyPointCode = "IT250T19861231",
            DeviceSerialNumber = "OIT19870113",
            MdmPhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricProduction,
            MdmMeterCategoryForElectricServiceKind = MdmMeterCategoryForElectricServiceKind.GME,
            Protocol = DeviceHesProtocolCode.ELSTER_A1700,
            ExpectedDayCommunications = new ExpectedDayCommunications(new string[] { "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", }),
            ActualDayCommunicationsCount = new ExpectedDayCommunications(new string[] { "20", "20", "0", "20", "1", "0", "1", "1", "1", "3", "1", "1", "1", "1", "1", })
        };

        public static ExpectedOutput DeviceSerialNumber_029 { get; } = new ExpectedOutput()
        {
            SupplyPointCode = "IT250T19861029",
            DeviceSerialNumber = "QIT19861029",
            MdmPhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricOutput,
            MdmMeterCategoryForElectricServiceKind = MdmMeterCategoryForElectricServiceKind.GME,
            Protocol = DeviceHesProtocolCode.ISKRA_DLMS,
            ExpectedDayCommunications = new ExpectedDayCommunications(new string[] { "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", }),
            ActualDayCommunicationsCount = new ExpectedDayCommunications(new string[] { "5", "3", "1", "1", "1", "1", "1", "1", "3", "1", "1", "1", "1", "1", "1", })
        };

        public static ExpectedOutput DeviceSerialNumber_928 { get; } = new ExpectedOutput()
        {
            SupplyPointCode = "IT250T19860928",
            DeviceSerialNumber = "RIT19860928",
            MdmPhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricProduction,
            MdmMeterCategoryForElectricServiceKind = MdmMeterCategoryForElectricServiceKind.GME,
            Protocol = DeviceHesProtocolCode.ISKRA_IEC62056,
            ExpectedDayCommunications = new ExpectedDayCommunications(new string[] { string.Empty, "0", "0", "0", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", }),
            ActualDayCommunicationsCount = new ExpectedDayCommunications(new string[] { string.Empty, "1", "1", "1", "1", "1", "1", "1", "1", "0", "0", "0", "5", "5", "5", })
        };

        public static ExpectedOutput DeviceSerialNumber_315 { get; } = new ExpectedOutput()
        {
            SupplyPointCode = "IT250T19890315",
            DeviceSerialNumber = "MIT19890315",
            MdmPhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricOutput,
            MdmMeterCategoryForElectricServiceKind = MdmMeterCategoryForElectricServiceKind.GME,
            Protocol = DeviceHesProtocolCode.ACTARIS,
            ExpectedDayCommunications = new ExpectedDayCommunications(new string[] { "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty }),
            ActualDayCommunicationsCount = new ExpectedDayCommunications(new string[] { "20", "3", "0", "20", "1", "0", "1", "1", "1", "3", string.Empty, string.Empty, string.Empty, string.Empty, string.Empty })
        };

        public static ExpectedOutput DeviceSerialNumber_130 { get; } = new ExpectedOutput()
        {
            SupplyPointCode = "IT250T19861130",
            DeviceSerialNumber = "PIT19861130",
            MdmPhysicalDeliveryPointsCategory = MdmPhysicalDeliveryPointsCategory.ElectricOutput,
            MdmMeterCategoryForElectricServiceKind = MdmMeterCategoryForElectricServiceKind.GME,
            Protocol = DeviceHesProtocolCode.SIEMENS,
            ExpectedDayCommunications = new ExpectedDayCommunications(new string[] { "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "1", "0", }),
            ActualDayCommunicationsCount = new ExpectedDayCommunications(new string[] { "1", "2", "1", "20", "20", "20", "1", "5", "5", "5", "5", "5", "1", "1", "0", })
        };
    }
}