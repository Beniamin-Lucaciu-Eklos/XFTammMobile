using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Xunit;
using static Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders.ImportMassiveWorkForceOrderMapper;
using static Terranova.EIP.Plugin.MDM.Tests.SampleStorage;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    [Collection(NonParallelCollection)]
    public class MappingImportMassiveWorkOrdersTest : MdmNonParallelTester
    {
        [Fact]
        public void TryMassiveImportMapping()
        {
            using (var uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(TestContext))
            {
                string WorkForceOperatorId = SampleDto.BuildSampleOperatorV1(uow.Context).Id;

                InternalSwMassiveOperationInfoV1 massiveOperation = SampleDto.BuildSampleInternalSwMassiveOperation(uow.Context);
                massiveOperation.Service = MdmServiceKind.Electric;

                List<KeyValuePair<string, string>> activitiesCommands = new()
                {
                    new KeyValuePair<string, string>(MdmWorkOrderCode.SupplyActivation, null),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.SupplyDisconnection, null),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.ContractDataVariations, null),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.AccountTransfer, null),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.DeviceReprogramming, MdmCommandCode.DeviceReprogramming),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.DeviceReprogramming, MdmCommandCode.DeviceDisplayReprogramming),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.DeviceReprogramming, MdmCommandCode.TariffReprogramming),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.DeviceReprogramming, MdmCommandCode.DeviceDisplayLanguageReprogramming),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.DataReading, null),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.SupplyReductionForArrearage, null),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.SupplyDisconnectionForArrearage, null),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.SupplyActivationPostArrearage, null),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.Installation, null),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.Removal, null),
                    new KeyValuePair<string, string>(MdmWorkOrderCode.Substitution, null),
                };

                foreach (var activity in activitiesCommands)
                {
                    InternalSwMassiveOperationInfoImportItemV1 massiveOperationItem;

                    massiveOperationItem = SampleMassive.BuildSampleSwMassiveOperationInfoImportItemV1(activity.Key, activity.Value);

                    List<WebWorkForceOrderRequestV1> requestItems = ImportMassiveWorkForceOrderV1(massiveOperation, massiveOperationItem.File, WorkForceOperatorId, uow.Context);

                    CheckPowersIncrementation(requestItems, massiveOperationItem.File);

                    foreach (var request in requestItems)
                    {
                        uow.Context.User.CompanyIdItems.Clear();
                        uow.Context.User.CompanyIdItems.Add(massiveOperation.CompanyId);
                        uow.WorkOrderV1Service.ValidateWebRequest(request);
                    }
                }

                void CheckPowersIncrementation(List<WebWorkForceOrderRequestV1> mappedRequestedItems, List<KeyValuePair<string, string>> FileImport)
                {
                    foreach (var mappedRequest in mappedRequestedItems)
                    {
                        Dictionary<MdmWorkForceOrderImportDataFileProperty, uint> requestedPowers = new Dictionary<MdmWorkForceOrderImportDataFileProperty, uint>();

                        switch (mappedRequest.Code)
                        {
                            case MdmWorkOrderCode.DeviceReprogramming:
                                var DeviceReprogramming = mappedRequest.Content.Raw.DeserializeJson<WorkOrderDeviceReprogrammingElectricContentV1>(uow.Context);
                                var Command = DeviceReprogramming.Commands.FirstOrDefault();
                                if (Command.Code == MdmCommandCode.DeviceReprogramming)
                                {
                                    fillDictionaryPowers(requestedPowers, Command.Raw);
                                    validatePowers(requestedPowers);
                                }
                                break;

                            case MdmWorkOrderCode.SupplyActivation:
                            case MdmWorkOrderCode.SupplyDisconnection:
                            case MdmWorkOrderCode.ContractDataVariations:
                            case MdmWorkOrderCode.AccountTransfer:
                            case MdmWorkOrderCode.SupplyReductionForArrearage:
                            case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                            case MdmWorkOrderCode.SupplyActivationPostArrearage:
                            case MdmWorkOrderCode.Installation:
                                fillDictionaryPowers(requestedPowers, mappedRequest.Content.Raw);
                                validatePowers(requestedPowers);
                                break;

                            default:
                                break;
                        }
                    }

                    void fillDictionaryPowers(Dictionary<MdmWorkForceOrderImportDataFileProperty, uint> requestedPowers, string item)
                    {
                        var request = item.DeserializeJson<Powers>(uow.Context);

                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT1, request.EngagedPowerT1);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT2, request.EngagedPowerT2);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT3, request.EngagedPowerT3);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT4, request.EngagedPowerT4);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT5, request.EngagedPowerT5);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.EngagedPowerT6, request.EngagedPowerT6);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT1, request.AvailablePowerT1);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT2, request.AvailablePowerT2);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT3, request.AvailablePowerT3);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT4, request.AvailablePowerT4);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT5, request.AvailablePowerT5);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.AvailablePowerT6, request.AvailablePowerT6);
                        requestedPowers.Add(MdmWorkForceOrderImportDataFileProperty.MaximumProducedPower, request.MaximumProducedPower);
                    }

                    void validatePowers(Dictionary<MdmWorkForceOrderImportDataFileProperty, uint> requestedPowers)
                    {
                        foreach (var item in requestedPowers)
                        {
                            uint requestPower = item.Value;
                            uint filePower = Convert.ToUInt32(Convert.ToDouble(FileImport[(int)item.Key].Value, CultureInfo.InvariantCulture) * 1000);
                            Assert.Equal(requestPower, filePower);
                        }
                    }
                }
            }
        }

        public class Powers
        {
            public uint EngagedPowerT1 { get; set; }
            public uint EngagedPowerT2 { get; set; }
            public uint EngagedPowerT3 { get; set; }
            public uint EngagedPowerT4 { get; set; }
            public uint EngagedPowerT5 { get; set; }
            public uint EngagedPowerT6 { get; set; }
            public uint AvailablePowerT1 { get; set; }
            public uint AvailablePowerT2 { get; set; }
            public uint AvailablePowerT3 { get; set; }
            public uint AvailablePowerT4 { get; set; }
            public uint AvailablePowerT5 { get; set; }
            public uint AvailablePowerT6 { get; set; }
            public uint MaximumProducedPower { get; set; }
        }
    }
}
