using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmOperationDataType
    {
        public const string ResourcePrefix = nameof(MdmOperationDataType);

        public const string CompanyProfiles = "001";
        public const string Companies = "002";
        public const string SwModules = "003";
        public const string SwProfiles = "004";
        public const string Operators = "005";
        public const string Customers = "006";
        public const string SupplyPoints = "007";
        public const string SwChangeLog = "008";
        public const string SwFeatures = "009";
        public const string SwMassiveOperations = "010";
        public const string SwModuleActivationInfo = "011";
        public const string SwNotifications = "012";
        public const string Users = "013";
        public const string CustomerAttachments = "014";
        public const string SwCustomReport = "015";
        public const string SupplyPointCustomers = "016";
        public const string SupplyPointMeters = "017";
        public const string SupplyPointConnectedEquipments = "018";
        public const string Commands = "019";
        public const string SupplyPointStatus = "020";
        public const string SupplyPointPlants = "021";
        public const string SupplyPointContracts = "022";
        public const string SupplyPointConditions = "023";
        public const string RegisteredMeters = "024";
        public const string WarehouseMeters = "025";
        public const string WarehouseDevices = "026";
        public const string WarehouseConnectedEquipments = "027";
        public const string Readings = "028";
        public const string SupplyPointBillingSystems = "029";
        public const string RegisteredConnectedEquipments = "030";
        public const string Plants = "031";
        public const string ServedMunicipalities = "032";
        public const string ServedMunicipalitiesStreets = "033";
        public const string WorkOrderLogs = "034";
        public const string HesPlugin = "035";
        public const string MontlyLoadProfile = "038";
        public const string HourlyLoadProfile = "039";
        public const string DailyLoadProfile = "040";
        public const string DeviceData = "041";
        public const string DeviceFirmware = "042";
        public const string Records = "043";
        public const string Parameters = "044";
        public const string VersionedLoadProfile = "045";
        public const string LoadProfileInfo = "046";
        public const string LoadProfileExport = "047";
        public const string WorkOrders = "048";
        public const string ImportMassiveWorkForceOrder = "049";
        public const string WorkForceOrders = "050";
        public const string ImportSecuritykeys = "051";
        public const string CheckSecuritykeys = "052";
        public const string Alarms = "053";
        public const string MonthlyCommunications = "054";
        public const string Interruption = "055";
        public const string WorkForceOperator = "056";
        public const string LoadProfileRejected = "057";
        public const string CommunicationsRejected = "058";
        public const string WorkForceDataReading = "059";
        public const string Campaigns = "060";
        public const string CommunicationTest = "061";
        public const string CommunicationsTraceLogged = "062";        
    }

    public static class MdmOperationDataTypeExtensions
    {
        public static string GetOperationDataTypeResource(this string operationDataType, ITrnResourcesService manager, CultureInfo culture)
        {
            string resource = manager.GetConstantResource(MdmOperationDataType.ResourcePrefix, operationDataType, culture);
            return resource;
        }
    }
}