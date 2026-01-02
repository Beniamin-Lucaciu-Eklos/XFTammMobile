using System;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.ClientApplications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.ElectricContents;
using WriteMeterRegistersService1_0;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    static partial class EnelTwoBeatV1XmlMappingHelper
    {
        private readonly static string MandatoryParameterMRIDForUnpair = "Fake_Parameter";
        private readonly static string MandatoryParameterNameForUnpair = "00";

        private static string GetWriteMeterRegisters(InternalCommandHesV1 request, WorkOrderEndDeviceConfigurationElectricContentExtendedV1 edc)
        {
            ValidateEndDeviceConfiguration(edc);

            var messageId = BuildRequestIdentifier(request);
    
            var meterSerialNumber = request.TargetExternalId;
            var supplyPointCode = request.SupplyPointCode;

            var requestData = BuildWriteMeterRegistersRequestData(messageId, meterSerialNumber, supplyPointCode, edc);

            return requestData.SerializeAsXml(Encoding.UTF8);
        }

        private static WriteMeterRegistersRequestData BuildWriteMeterRegistersRequestData(string messageId, string meterSerialNumber, string supplyPointCode, WorkOrderEndDeviceConfigurationElectricContentExtendedV1 endDeviceConfiguration)
        {
            var source = ClientApplicationsConstants.EipApplicationTamm;
            string correlationId = Guid.NewGuid().ToString();
            string requestId = "001";

            EndDeviceControlTypeType[] endDeviceControlTypeTypes = null;
            if (endDeviceConfiguration.Code == MdmEndDeviceConfigurationCode.Unpair)
            {
                // Add a fake parameter because it is mandatory also for the association removal
                endDeviceControlTypeTypes = new EndDeviceControlTypeType[1]
                {
                    new EndDeviceControlTypeType()
                    {
                        mRID = MandatoryParameterMRIDForUnpair,
                        name = MandatoryParameterNameForUnpair
                    }
                };
            }
            else
            {
                var systemTitle = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.SystemTitle);
                var macAddress = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.MacAddress);
                var managementKey = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.ManagementKey);
                var initializationKey = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.InitializationKey);

                endDeviceControlTypeTypes = new EndDeviceControlTypeType[]
                {
                    new EndDeviceControlTypeType() {
                        mRID = MdmEndDeviceConfigurationRegistryCode.SystemTitleRegistryName,
                        name = systemTitle?.RawValue
                    },
                    new EndDeviceControlTypeType() {
                        mRID = MdmEndDeviceConfigurationRegistryCode.MacAddressRegistryName,
                        name = macAddress?.RawValue
                    },
                    new EndDeviceControlTypeType() {
                        mRID = MdmEndDeviceConfigurationRegistryCode.ManagementKeyRegistryName,
                        name = managementKey?.RawValue
                    },
                    new EndDeviceControlTypeType() {
                        mRID = MdmEndDeviceConfigurationRegistryCode.InitializationKeyRegistryName,
                        name = initializationKey?.RawValue
                    }
                };
            }

            var writeMeterRegistersRequest = new WriteMeterRegistersRequestData()
            {
                Header = new HeaderRequestType()
                {
                    Verb = HeaderRequestTypeVerb.get,
                    Noun = HeaderRequestTypeNoun.EndDeviceControl,
                    User = new UserType()
                    {
                        userID = endDeviceConfiguration.UserId,
                        Organisation = new OrganisationType()
                        {
                            mRID = endDeviceConfiguration.CompanyCode
                        }
                    },

                    Source = source,
                    CorrelationID = correlationId,
                    MessageID = messageId,

                },
                Request = new RequestType()
                {
                    ID = requestId,
                },
                Payload = new PayloadRequestType()
                {
                    EndDeviceControl = new EndDeviceControlType()
                    {
                        mRID = endDeviceConfiguration.ProfileCode,

                        EndDevices = new EndDevicesType()
                        {
                            mRID = meterSerialNumber,
                        },
                        UsagePoint = new UsagePointType()
                        {
                            mRID = supplyPointCode,
                        },
                        EndDeviceControlType1 = endDeviceControlTypeTypes
                    },
                }
            };

            return writeMeterRegistersRequest;
        }

        private static void ValidateEndDeviceConfiguration(WorkOrderEndDeviceConfigurationElectricContentExtendedV1 endDeviceConfiguration)
        {
            if (endDeviceConfiguration == null)
                throw new Exception("Missing endDeviceConfiguration");

            if (endDeviceConfiguration.Code.IsNullOrEmpty())
                throw new Exception("Missing Code in endDeviceConfiguration");

            if (endDeviceConfiguration.ProfileCode.IsNullOrEmpty())
                throw new Exception("Missing ProfileCode in endDeviceConfiguration");

            if (endDeviceConfiguration.Code == MdmEndDeviceConfigurationCode.Pair ||
                endDeviceConfiguration.Code == MdmEndDeviceConfigurationCode.Reinitialize ||
                endDeviceConfiguration.Code == MdmEndDeviceConfigurationCode.EditPairing)
            {
                var systemTitle = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.SystemTitle);
                if (systemTitle == null)
                    throw new Exception("Missing SystemTitle in endDeviceConfiguration");

                var macAddress = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.MacAddress);
                if (macAddress == null)
                    throw new Exception("Missing MacAddress in endDeviceConfiguration");

                var managementKey = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.ManagementKey);
                if (managementKey == null)
                    throw new Exception("Missing ManagementKey in endDeviceConfiguration");

                var initializationKey = endDeviceConfiguration.Configurations.FirstOrDefault(item => item.Kind == MdmEndDeviceConfigurationKind.InitializationKey);
                if (initializationKey == null)
                    throw new Exception("Missing InitializationKey in endDeviceConfiguration");
            }
        }
    }
}
