using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.ElectricContents;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private void FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(IWeekTariffConfigurationV1 specializedContent, string supplyPointCode, MdmServiceKind service)
        {
            if (!specializedContent.HasAtLeastOneConfiguration())
            {
                var currentSupplyPointTariffConfiguration = UnitOfWork.SupplyPointInformations.Load(service, supplyPointCode, SupplyPointTariffConfigurationPeriod.Current, false, null);

                if (currentSupplyPointTariffConfiguration != null)
                {
                    specializedContent.Acquire(currentSupplyPointTariffConfiguration);
                }
            }
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForAccountTransferWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            string content = wo.ExternalContent?.Request?.Content?.Raw;

            if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);
                if (wo.Service == MdmServiceKind.Electric)
                {
                    var specializedContent = (WorkOrderAccountTransferElectricContentExtendedV1)workOrderContent;

                    FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                    specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                    content = specializedContent.SerializeAsJson(UnitOfWork.Context);
                }
            }

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.AccountTransfer, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
            commands.Add(command);

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForContractDataVariationsWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            string content = wo.ExternalContent?.Request?.Content?.Raw;

            if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);
                if (wo.Service == MdmServiceKind.Electric)
                {
                    var specializedContent = (WorkOrderContractDataVariationsElectricContentExtendedV1)workOrderContent;

                    FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                    specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                    content = specializedContent.SerializeAsJson(UnitOfWork.Context);
                }
            }

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.ContractDataVariations, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
            commands.Add(command);

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForDataReadingWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings, MdmHesPluginKind? hesPlugin = null)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();
            switch (wo.Service)
            {
                case MdmServiceKind.Electric:
                    {
                        var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);
                        var specializedContent = (WorkOrderDataReadingElectricContentExtendedV1)workOrderContent;

                        string commandCode = WorkOrderContentV1Extensions.ComputePrimaryDataReadingCommandCode(specializedContent);

                        if (hesPlugin.HasValue && hesPlugin.Value == MdmHesPluginKind.Atlantica && (wo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce || !wo.IsMassiveWorkOrder))
                        {
                            commandCode = MdmCommandCode.CompleteMeasuresReading;
                        }

                        specializedContent.FillSpecializedContentWithDefaultData(wo, defaultWoSettings);
                        string content = specializedContent.SerializeAsJson(UnitOfWork.Context);

                        if (commandCode != null)
                        {
                            var command = InternalCommandV1.Create(wo.Id, commandCode, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
                            commands.Add(command);
                        }
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Build of Commands for Work Order Code {wo.Code} and Service {wo.Service} not supported");
            }

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForDeviceDataReadingWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings, MdmHesPluginKind? hesPlugin = null)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();
            switch (wo.Service)
            {
                case MdmServiceKind.Electric:
                    {
                        var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);
                        var specializedContent = (WorkOrderDeviceDataReadingElectricContentExtendedV1)workOrderContent;

                        string commandCode = WorkOrderContentV1Extensions.ComputePrimaryDeviceDataReadingCommandCode(specializedContent);

                        if (hesPlugin.HasValue && hesPlugin.Value == MdmHesPluginKind.Atlantica && wo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce)
                        {
                            commandCode = MdmCommandCode.CompleteMeasuresReading;
                        }

                        if(wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote && (!hesPlugin.HasValue || hesPlugin.Value == MdmHesPluginKind.EnelTwoBeat))
                        {
                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                        }

                        specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                        var dataReadingSpecializedContent = new WorkOrderDataReadingElectricContentExtendedV1().Acquire(specializedContent);

                        string content = dataReadingSpecializedContent.SerializeAsJson(UnitOfWork.Context);

                        if (commandCode != null)
                        {
                            var command = InternalCommandV1.Create(wo.Id, commandCode, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
                            commands.Add(command);
                        }
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Build of Commands for Work Order Code {wo.Code} and Service {wo.Service} not supported");
            }

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForDeviceReprogrammingWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);

            switch (wo.Service)
            {
                case MdmServiceKind.Electric:
                    {
                        var specializedContent = (WorkOrderDeviceReprogrammingElectricContentExtendedV1)workOrderContent;
                        int commandIndex = 0;

                        specializedContent.Commands?.ForEach(x =>
                        {
                            InternalCommandV1 command = null;

                            switch (x.Code)
                            {
                                case MdmCommandCode.DeviceReprogramming:
                                    {
                                        string content = x.Raw;

                                        if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
                                        {
                                            var commandContent = x.Raw.DeserializeJson<DeviceReprogrammingElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(commandContent, wo.SupplyPointCode, wo.Service);
                                            commandContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                            content = commandContent.SerializeAsJson(UnitOfWork.Context);
                                        }

                                        command = InternalCommandV1.Create(wo.Id, x.Code, wo.IsDefaultCommandRemote(), content, wo.DeviceId, commandIndex == 0);
                                    }
                                    break;

                                case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                                    {
                                        string content = x.Raw;

                                        if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
                                        {
                                            var commandContent = x.Raw.DeserializeJson<DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(commandContent, wo.SupplyPointCode, wo.Service);
                                            commandContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                            content = commandContent.SerializeAsJson(UnitOfWork.Context);
                                        }

                                        command = InternalCommandV1.Create(wo.Id, x.Code, wo.IsDefaultCommandRemote(), content, wo.DeviceId, commandIndex == 0);
                                    }
                                    break;

                                case MdmCommandCode.DeviceDisplayReprogramming:
                                    {
                                        string content = x.Raw;

                                        if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
                                        {
                                            var commandContent = x.Raw.DeserializeJson<DeviceDisplayReprogrammingElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(commandContent, wo.SupplyPointCode, wo.Service);
                                            commandContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                            content = commandContent.SerializeAsJson(UnitOfWork.Context);
                                        }

                                        command = InternalCommandV1.Create(wo.Id, x.Code, wo.IsDefaultCommandRemote(), content, wo.DeviceId, commandIndex == 0);
                                    }
                                    break;

                                case MdmCommandCode.TariffReprogramming:
                                    {
                                        string content = x.Raw;

                                        if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
                                        {
                                            var commandContent = x.Raw.DeserializeJson<TariffReprogrammingElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(commandContent, wo.SupplyPointCode, wo.Service);
                                            commandContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                            content = commandContent.SerializeAsJson(UnitOfWork.Context);
                                        }

                                        command = InternalCommandV1.Create(wo.Id, x.Code, wo.IsDefaultCommandRemote(), content, wo.DeviceId, commandIndex == 0);
                                    }
                                    break;

                                case MdmCommandCode.DiagnosticsReset:
                                    {
                                        string content = x.Raw;

                                        if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
                                        {
                                            var commandContent = x.Raw.DeserializeJson<DiagnosticsResetElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            commandContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                            content = commandContent.SerializeAsJson(UnitOfWork.Context);
                                        }

                                        command = InternalCommandV1.Create(wo.Id, x.Code, wo.IsDefaultCommandRemote(), content, wo.DeviceId, commandIndex == 0);
                                    }
                                    break;

                                case MdmCommandCode.MeasurementReprogramming:
                                    {
                                        string content = x.Raw;

                                        if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
                                        {
                                            var commandContent = x.Raw.DeserializeJson<MeasurementReprogrammingElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            commandContent.FillCommandContentWithDefaultDataIfNeeded(defaultWoSettings);

                                            content = commandContent.SerializeAsJson(UnitOfWork.Context);
                                        }

                                        command = InternalCommandV1.Create(wo.Id, x.Code, wo.IsDefaultCommandRemote(), content, wo.DeviceId, commandIndex == 0);
                                    }
                                    break;

                                default:
                                    {
                                        command = InternalCommandV1.Create(wo.Id, x.Code, wo.IsDefaultCommandRemote(), x.Raw, wo.DeviceId, commandIndex == 0);
                                    }
                                    break;
                            }

                            commands.Add(command);
                            commandIndex += 1;
                        });
                    }
                    break;
                case MdmServiceKind.Gas:
                    {
                        var specializedContent = (WorkOrderDeviceReprogrammingGasContentExtendedV1)workOrderContent;
                        int commandIndex = 0;

                        specializedContent.Commands?.ForEach(x =>
                        {
                            var command = InternalCommandV1.Create(wo.Id, x.Code, wo.IsDefaultCommandRemote(), x.Raw, wo.DeviceId, commandIndex == 0);
                            commands.Add(command);
                            commandIndex += 1;
                        });
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Build of Commands for Work Order Code {wo.Code} and Service {wo.Service} not supported");
            }

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForDeviceReprogrammingCustomWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);

            switch (wo.Service)
            {
                case MdmServiceKind.Gas:
                    {
                        var dataContent = (WorkOrderDeviceReprogrammingGasContentExtendedV1)workOrderContent;
                        int commandIndex = 0;

                        dataContent.Commands?.ForEach(x =>
                        {
                            var command = InternalCommandV1.Create(wo.Id, x.Code, wo.IsDefaultCommandRemote(), x.Raw, wo.DeviceId, commandIndex == 0);
                            commands.Add(command);
                            commandIndex += 1;
                        });
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Build of Commands for Work Order Code {wo.Code} and Service {wo.Service} not supported");
            }

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForAllSubstitutionWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            if (wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);

                if (wo.Service == MdmServiceKind.Electric)
                {
                    switch (wo.Code)
                    {
                        case MdmWorkOrderCode.Substitution:
                            {
                                var specializedContent = (WorkOrderSubstitutionElectricContentExtendedV1)workOrderContent;

                                FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                                specializedContent.FillSpecializedContentWithDefaultData(wo.Code, defaultWoSettings);

                                var content = specializedContent.SerializeAsJson(UnitOfWork.Context);

                                var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.Substitution, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
                                commands.Add(command);
                            }
                            break;
                        case MdmWorkOrderCode.EmergencySubstitution:
                            {
                                var specializedContent = (WorkOrderEmergencySubstitutionElectricContentExtendedV1)workOrderContent;

                                FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                                specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                var content = specializedContent.SerializeAsJson(UnitOfWork.Context);

                                var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.EmergencySubstitution, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
                                commands.Add(command);
                            }
                            break;
                        case MdmWorkOrderCode.UnplannedSubstitution:
                            {
                                var specializedContent = (WorkOrderUnplannedSubstitutionElectricContentExtendedV1)workOrderContent;

                                FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                                specializedContent.FillSpecializedContentWithDefaultData(wo.Code, defaultWoSettings);

                                var content = specializedContent.SerializeAsJson(UnitOfWork.Context);

                                var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.UnplannedSubstitution, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
                                commands.Add(command);
                            }
                            break;
                        case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                            {
                                var specializedContent = (WorkOrderSubstitutionWithoutReprogrammingElectricContentExtendedV1)workOrderContent;

                                FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                                specializedContent.FillSpecializedContentWithDefaultData(wo.Code, defaultWoSettings);

                                var content = specializedContent.SerializeAsJson(UnitOfWork.Context);

                                var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.SubstitutionWithoutReprogramming, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
                                commands.Add(command);
                            }
                            break;
                        case MdmWorkOrderCode.Shifting:
                            {
                                var specializedContent = (WorkOrderShiftingElectricContentExtendedV1)workOrderContent;

                                FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                                specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                var content = specializedContent.SerializeAsJson(UnitOfWork.Context);

                                var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.Shifting, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
                                commands.Add(command);
                            }
                            break;
                    }
                }
            }
            else
            {
                var removalCommand = InternalCommandV1.Create(wo.Id, MdmCommandCode.Removal, wo.IsDefaultCommandRemote(), wo.ExternalContent?.Request?.Content?.Raw, wo.DeviceId, false);

                var installationCommand = InternalCommandV1.Create(wo.Id, MdmCommandCode.Installation, wo.IsDefaultCommandRemote(), wo.ExternalContent?.Request?.Content?.Raw, null);
                installationCommand.CreationDate = DateTime.Now.AddSeconds(1);

                commands.Add(removalCommand);
                commands.Add(installationCommand);
            }

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForInstallationWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            string content = wo.ExternalContent?.Request?.Content?.Raw;

            if (wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);

                var specializedContent = (WorkOrderInstallationElectricContentExtendedV1)workOrderContent;

                FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                content = specializedContent.SerializeAsJson(UnitOfWork.Context);
            }

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.Installation, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
            commands.Add(command);

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForEmergencyInstallationWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            if (wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);

                var specializedContent = (WorkOrderEmergencyInstallationElectricContentExtendedV1)workOrderContent;

                FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                string content = specializedContent.SerializeAsJson(UnitOfWork.Context);

                var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.EmergencyInstallation, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
                commands.Add(command);
            }
            else
            {
                string content = wo.ExternalContent?.Request?.Content?.Raw;

                var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.Installation, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
                commands.Add(command);
            }

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForRemovalWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            string content = wo.ExternalContent?.Request?.Content?.Raw;

            if (wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);

                var specializedContent = (WorkOrderRemovalElectricContentExtendedV1)workOrderContent;

                specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                content = specializedContent.SerializeAsJson(UnitOfWork.Context);
            }

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.Removal, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
            commands.Add(command);

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForSupplyActivationWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            string content = wo.ExternalContent?.Request?.Content?.Raw;

            if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);
                if (wo.Service == MdmServiceKind.Electric)
                {
                    var specializedContent = (WorkOrderSupplyActivationElectricContentExtendedV1)workOrderContent;

                    FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                    specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                    content = specializedContent.SerializeAsJson(UnitOfWork.Context);
                }
            }

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.SupplyActivation, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
            commands.Add(command);

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForSupplyActivationPostArrearageWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            string content = wo.ExternalContent?.Request?.Content?.Raw;

            if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);
                if (wo.Service == MdmServiceKind.Electric)
                {
                    var specializedContent = (WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1)workOrderContent;

                    FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                    specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                    content = specializedContent.SerializeAsJson(UnitOfWork.Context);
                }
            }

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.SupplyActivationPostArrearage, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
            commands.Add(command);

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForSupplyDisconnectionWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            string content = wo.ExternalContent?.Request?.Content?.Raw;

            if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);
                if (wo.Service == MdmServiceKind.Electric)
                {
                    var specializedContent = (WorkOrderSupplyDisconnectionElectricContentExtendedV1)workOrderContent;

                    FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                    specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                    content = specializedContent.SerializeAsJson(UnitOfWork.Context);
                }
            }

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.SupplyDisconnection, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
            commands.Add(command);

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForSupplyDisconnectionForArrearageWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            string content = wo.ExternalContent?.Request?.Content?.Raw;

            if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);
                if (wo.Service == MdmServiceKind.Electric)
                {
                    var specializedContent = (WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1)workOrderContent;

                    FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                    specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                    content = specializedContent.SerializeAsJson(UnitOfWork.Context);
                }
            }

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.SupplyDisconnectionForArrearage, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
            commands.Add(command);

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForSupplyReductionForArrearageWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            string content = wo.ExternalContent?.Request?.Content?.Raw;

            if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote || wo.Flow == MdmWorkOrderFlow.ExternalHes)
            {
                var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);
                if (wo.Service == MdmServiceKind.Electric)
                {
                    var specializedContent = (WorkOrderSupplyReductionForArrearageElectricContentExtendedV1)workOrderContent;

                    FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, wo.SupplyPointCode, wo.Service);
                    specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                    content = specializedContent.SerializeAsJson(UnitOfWork.Context);
                }
            }

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.SupplyReductionForArrearage, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
            commands.Add(command);

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForHesUpdateWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);
            switch (wo.Service)
            {
                case MdmServiceKind.Electric:
                    {
                        var dataContent = (WorkOrderHesUpdateElectricContentExtendedV1)workOrderContent;

                        switch (dataContent.Command.Code)
                        {
                            case MdmCommandCode.AddDeviceToHes:
                            case MdmCommandCode.AddDeviceinHes:
                                {
                                    var commandContent = dataContent.Command.Raw.DeserializeJson<AddDeviceToHesElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                    commandContent.FillCommandContentWithDefaultDataIfNeeded(defaultWoSettings);

                                    dataContent.Command.Raw = commandContent.SerializeAsJson(UnitOfWork.Context);
                                }
                                break;

                            case MdmCommandCode.RemoveDeviceFromHes:
                                {
                                    var commandContent = dataContent.Command.Raw.DeserializeJson<RemoveDeviceFromHesElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                    commandContent.FillCommandContentWithDefaultDataIfNeeded(defaultWoSettings);

                                    dataContent.Command.Raw = commandContent.SerializeAsJson(UnitOfWork.Context);
                                }
                                break;

                            case MdmCommandCode.UpdateDeviceToHes:
                            case MdmCommandCode.UpdateDeviceinHes:
                                {
                                    var commandContent = dataContent.Command.Raw.DeserializeJson<UpdateDeviceToHesElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                    commandContent.FillCommandContentWithDefaultDataIfNeeded(defaultWoSettings);

                                    dataContent.Command.Raw = commandContent.SerializeAsJson(UnitOfWork.Context);
                                }
                                break;
                        }

                        var command = InternalCommandV1.Create(wo.Id, dataContent.Command.Code, true, dataContent.Command.Raw, wo.DeviceId);
                        commands.Add(command);
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Build of Commands for Work Order Code {wo.Code} and Service {wo.Service} not supported");
            }

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForOutboundCallingSlotsConfigurationWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.OutboundCallingSlotsConfiguration, wo.IsDefaultCommandRemote(), wo.ExternalContent?.Request?.Content?.Raw, wo.DeviceId);
            commands.Add(command);

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForEndDeviceConfigurationWorkOrder(InternalWorkOrderV1 wo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent?.Request?.Content, UnitOfWork.Context);

            switch (wo.Service)
            {
                case MdmServiceKind.Electric:
                    {
                        var specializedContent = (WorkOrderEndDeviceConfigurationElectricContentExtendedV1)workOrderContent;   

                        specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                        var hesPlugin = UnitOfWork.Masterfiles.LoadHesPluginByDeviceSerialNumberOrCompanyDefault(wo.DeviceSerialNumber, wo.Company?.Id);

                        specializedContent.UserId = hesPlugin?.AccessTokenUserId;

                        var content = specializedContent.SerializeAsJson(UnitOfWork.Context);

                        var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.EndDeviceConfiguration, wo.IsDefaultCommandRemote(), content, wo.DeviceId);
                        commands.Add(command);
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Build of Commands for Work Order Code {wo.Code} and Service {wo.Service} not supported");
            }

            return commands;
        }

        private IEnumerable<InternalCommandV1> BuildDefaultCommandsForHesUnplannedWorkOrder(InternalWorkOrderV1 wo)
        {
            List<InternalCommandV1> commands = new List<InternalCommandV1>();

            string content = null;
            UnplannedWorkOrderRequestV1 request = null;

            if (wo.ExternalContent?.UnplannedRequest != null)
            {
                request = wo.ExternalContent.UnplannedRequest.RemoveCommandContents();
            }

            content = request?.TrySerializeAsJson(UnitOfWork.Context);

            switch (wo.Code)
            {
                case MdmWorkOrderCode.EmergencyInstallation:
                    {
                        var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.EmergencyInstallation, true, content, wo.DeviceId);
                        commands.Add(command);
                    }
                    break;

                case MdmWorkOrderCode.EmergencyRemoval:
                    {
                        var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.EmergencyRemoval, true, content, wo.DeviceId);
                        commands.Add(command);
                    }
                    break;

                case MdmWorkOrderCode.EmergencySubstitution:
                default:
                    {
                        var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.EmergencySubstitution, true, content, wo.DeviceId);
                        commands.Add(command);
                    }
                    break;
            }


            return commands;
        }

        private InternalCommandV1 BuildCancellationCommand(InternalWorkOrderV1 wo, InternalCommandV1 commandToCancel, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            var specializedContent = new CancellationCommandContentExtendedV1()
            {
                RequestIdToCancel = commandToCancel.HesTicket.Value.ToString(),
                WorkOrderCodeToCancel = wo.Code,
            };

            specializedContent.FillCommandContentWithDefaultDataIfNeeded(defaultWoSettings);

            string content = specializedContent.TrySerializeAsJson(UnitOfWork.Context);

            var command = InternalCommandV1.Create(wo.Id, MdmCommandCode.Cancellation, true, content, commandToCancel.DeviceId.IfNullOrEmpty(() => wo.DeviceId), false, wo.IsMassiveWorkOrder);
            command.LinkedCommandId = commandToCancel.Id;
            command.LinkedCommandCode = commandToCancel.Code;

            return command;
        }
    }
}
