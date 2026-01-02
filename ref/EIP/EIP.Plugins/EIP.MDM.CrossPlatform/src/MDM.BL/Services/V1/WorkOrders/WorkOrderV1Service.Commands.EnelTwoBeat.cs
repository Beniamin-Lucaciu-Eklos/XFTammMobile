using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Configuration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private static LoadProfileReprogrammingElectricCommandContentExtendedV1 BuildDefaultLoadProfileContent(DateTime? startDate, DateTime? endDate, bool? isBidirectionalSupply)
        {
            var measures = new List<MdmQuarterHourLoadProfileMeasureType>();

            bool applyBidirectionalConfiguration = isBidirectionalSupply ?? true;

            if (applyBidirectionalConfiguration)
            {
                measures.AddRange(new MdmQuarterHourLoadProfileMeasureType[] {
                         MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import,
                         MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export,
                    });
            }
            else
            {
                measures.AddRange(new MdmQuarterHourLoadProfileMeasureType[] {
                         MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import,
                         MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export,
                    });
            }

            LoadProfileReprogrammingElectricCommandContentExtendedV1 commandContent = new LoadProfileReprogrammingElectricCommandContentExtendedV1()
            {
                StartDate = startDate ?? DateTime.Now,
                EndDate = endDate,
                Measures = measures,
            };

            return commandContent;
        }

        private static DailyClosureReprogrammingElectricCommandContentExtendedV1 BuildDefaultDailyClosureContent(DateTime? startDate, DateTime? endDate)
        {
            DailyClosureReprogrammingElectricCommandContentExtendedV1 commandContent = new DailyClosureReprogrammingElectricCommandContentExtendedV1()
            {
                StartDate = startDate ?? DateTime.Now,
                EndDate = endDate,
                Measures = new List<MdmReadingMeasureType>()
                    {
                        MdmReadingMeasureType.Tot_EnActive_Wit,
                        MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                        MdmReadingMeasureType.Tot_EnActive_Exc,
                        MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                        MdmReadingMeasureType.Tot_CapReactiveEn_Wit,
                        MdmReadingMeasureType.Tot_CapReactiveEn_Exc
                    }
            };

            return commandContent;
        }

        private MeasurementReprogrammingElectricCommandContentExtendedV1 TryBuildMeasurementReprogrammingContent(string companyId, DateTime? startDate, DateTime? endDate, IMeasurementReprogrammingElectricConfigurationV1 reprogrammingConfiguration, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            MeasurementReprogrammingElectricCommandContentExtendedV1 content = null;
            try
            {
                MeasurementProgrammingElectricConfigurationV1 applicableSetting = null;
                if (reprogrammingConfiguration != null)
                {
                    var swSettingValue = UnitOfWork.Framework.LoadCompanySwSetting(companyId, MdmSwSettingConstants.ParamCodeForMeasurementProgrammingConfiguration);

                    if (!swSettingValue.IsNullOrEmpty())
                    {
                        var measurementProgrammingConfiguration = swSettingValue.TryDeserializeJson<MeasurementProgrammingConfigurationV1>(UnitOfWork.Context);

                        if (measurementProgrammingConfiguration?.ElectricConfigurations != null)
                        {
                            foreach (var programmingConfiguration in measurementProgrammingConfiguration.ElectricConfigurations)
                            {
                                if (IsProgrammingConfigurationApplicable(programmingConfiguration, reprogrammingConfiguration))
                                {
                                    applicableSetting = programmingConfiguration;
                                    break;
                                }
                            }
                        }
                    }
                }

                if (applicableSetting != null)
                {
                    content = BuildMeasurementProgrammingContentFromSetting(startDate, endDate, applicableSetting, defaultSettings);
                }

                if (content == null)
                {
                    content = BuildDefaultMeasurementProgrammingContent(startDate, endDate, reprogrammingConfiguration?.BidirectionalSupply, defaultSettings);
                }

                return content;
            }
            catch (Exception ex) {
                UnitOfWork.Logger.WriteError(ex, "Error building measurement programming command, creating default command");
                try
                {
                    content = BuildDefaultMeasurementProgrammingContent(startDate, endDate, reprogrammingConfiguration?.BidirectionalSupply, defaultSettings);
                    return content;
                }
                catch (Exception inEx)
                {
                    UnitOfWork.Logger.WriteError(inEx, "Error building default measurement programming command");
                    return null;
                }
            }
        }

        private bool IsProgrammingConfigurationApplicable(MeasurementProgrammingElectricConfigurationV1 programmingConfiguration, IMeasurementReprogrammingElectricConfigurationV1 reprogrammingConfiguration)
        {
            if (programmingConfiguration == null || reprogrammingConfiguration == null)
                return false;

            if (reprogrammingConfiguration.BidirectionalSupply == null ||
                programmingConfiguration.BidirectionalSupply != reprogrammingConfiguration.BidirectionalSupply)
                return false;

            if (!programmingConfiguration.SizeClass.IsNullOrEmpty())
            {
                if (reprogrammingConfiguration.DeviceSizeClass == null)
                    return false;

                if (!programmingConfiguration.SizeClass.Contains(reprogrammingConfiguration.DeviceSizeClass.Value))
                    return false;
            }

            if (!programmingConfiguration.SupplyPointCategories.IsNullOrEmpty())
            {
                if (reprogrammingConfiguration.SupplyPointRole == null)
                    return false;

                if (!programmingConfiguration.SupplyPointCategories.Contains(reprogrammingConfiguration.SupplyPointRole.Value))
                    return false;
            }

            if (programmingConfiguration.PowerCriteria != null && !programmingConfiguration.PowerCriteria.ComparisonCriteria.IsNullOrEmpty())
            {
                uint? powerToCompare = null;

                if (programmingConfiguration.PowerCriteria.PowerKind == MdmPowerKind.Engaged)
                {
                    powerToCompare = reprogrammingConfiguration.GetReferenceEngagedPower();

                    if (powerToCompare == null)
                        return false;
                }
                else if (programmingConfiguration.PowerCriteria.PowerKind == MdmPowerKind.Available)
                {
                    powerToCompare = reprogrammingConfiguration.GetReferenceAvailablePower();

                    if (powerToCompare == null)
                        return false;
                }

                if (powerToCompare == null)
                    return false;

                foreach (var powerCriteria in programmingConfiguration.PowerCriteria.ComparisonCriteria)
                {
                    switch (powerCriteria.ComparisonOperator)
                    {
                        case MdmPowerComparisonOperator.LessThan:
                            if (powerToCompare >= powerCriteria.PowerValueReference)
                                return false;
                            break;
                        case MdmPowerComparisonOperator.LessOrEqualThan:
                            if (powerToCompare > powerCriteria.PowerValueReference)
                                return false;
                            break;
                        case MdmPowerComparisonOperator.GreaterThan:
                            if (powerToCompare <= powerCriteria.PowerValueReference)
                                return false;
                            break;
                        case MdmPowerComparisonOperator.GreaterOrEqualThan:
                            if (powerToCompare < powerCriteria.PowerValueReference)
                                return false;
                            break;
                        default:
                            break;
                    }
                }
            }

            return true;
        }

        private MeasurementReprogrammingElectricCommandContentExtendedV1 BuildMeasurementProgrammingContentFromSetting(DateTime? startDate, DateTime? endDate, MeasurementProgrammingElectricConfigurationV1 applicableSetting, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            if (applicableSetting == null)
                return null;

            var kind = new List<MdmMeasurementReprogrammingKind>
            {
                MdmMeasurementReprogrammingKind.DailyClosure,
                MdmMeasurementReprogrammingKind.LoadProfile
            };

            var dailyClosureProgramming = new DailyClosureReprogrammingElectricCommandContentExtendedV1()
            {
                StartDate = startDate ?? DateTime.Now,
                EndDate = endDate,
                Measures = new List<MdmReadingMeasureType>()
            };
            if (!applicableSetting.DailyClosureMeasurementTypes.IsNullOrEmpty())
                dailyClosureProgramming.Measures.AddRange(applicableSetting.DailyClosureMeasurementTypes);

            var loadProfileProgramming = new LoadProfileReprogrammingElectricCommandContentExtendedV1()
            {
                StartDate = startDate ?? DateTime.Now,
                EndDate = endDate,
                Measures = new List<MdmQuarterHourLoadProfileMeasureType>()
            };
            if (!applicableSetting.LoadProfileMeasurementTypes.IsNullOrEmpty())
                loadProfileProgramming.Measures.AddRange(applicableSetting.LoadProfileMeasurementTypes);

            var commandContent = new MeasurementReprogrammingElectricCommandContentExtendedV1()
            {
                Kind = kind,
                DailyClosureReprogramming = dailyClosureProgramming,
                LoadProfileReprogramming = loadProfileProgramming,
            };

            commandContent.FillCommandContentWithDefaultDataIfNeeded(defaultSettings);

            return commandContent;
        }

        private MeasurementReprogrammingElectricCommandContentExtendedV1 BuildDefaultMeasurementProgrammingContent(DateTime? startDate, DateTime? endDate, bool? isBidirectionalSupply, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            var kind = new List<MdmMeasurementReprogrammingKind>
            {
                MdmMeasurementReprogrammingKind.LoadProfile,
                MdmMeasurementReprogrammingKind.DailyClosure
            };

            MeasurementReprogrammingElectricCommandContentExtendedV1 commandContent = new MeasurementReprogrammingElectricCommandContentExtendedV1()
            {
                Kind = kind,
                DailyClosureReprogramming = BuildDefaultDailyClosureContent(startDate, endDate),
                LoadProfileReprogramming = BuildDefaultLoadProfileContent(startDate, endDate, isBidirectionalSupply),
            };

            commandContent.FillCommandContentWithDefaultDataIfNeeded(defaultSettings);

            return commandContent;
        }

        private AddDeviceToHesElectricCommandContentExtendedV1 TryBuildAddDeviceToHesCommandContent(InternalWorkOrderV1 wo, InternalCommandV1 installationCommand, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            var finalize = wo.ExternalContent?.Finalize;
            var tammMobileOutcome = finalize?.GetTammMobileActivityOutcomeOrDefault(MdmCommandCode.Installation, UnitOfWork.Context);

            if (tammMobileOutcome == null)
            {
                tammMobileOutcome = GetTammMobileOutcome(installationCommand.OutcomeContent);
            }

            string installedDeviceSerialNumber = GetInstalledDeviceSerialNumber(wo, installationCommand);

            var content = TryBuildAddDeviceToHesCommandContent(wo, tammMobileOutcome, installedDeviceSerialNumber, finalize?.DeviceInstallationDate, defaultSettings);
            return content;
        }

        private AddDeviceToHesElectricCommandContentExtendedV1 TryBuildAddDeviceToHesCommandContent(InternalWorkOrderBaseInfoV1 wo, TammMobileActivityOutcomeV1 tammMobileOutcome, string erpInstalledDeviceSerialNumber, DateTime? erpInstallationDate, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            if (tammMobileOutcome == null)
                return null;

            var content = new AddDeviceToHesElectricCommandContentExtendedV1()
            {
                DeviceSerialNumber = erpInstalledDeviceSerialNumber,
            };

            content.FillCommandContentWithRequestData(wo, UnitOfWork.Context);

            content.FillCommandContentWithWorkForceData(tammMobileOutcome, erpInstallationDate);

            content.FillCommandContentWithDefaultDataIfNeeded(defaultSettings);

            return content;
        }

        private RemoveDeviceFromHesElectricCommandContentExtendedV1 TryBuildRemoveDeviceFromHesCommandContent(InternalWorkOrderV1 wo, InternalCommandV1 removalCommand, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            var finalize = wo.ExternalContent?.Finalize;
            var tammMobileOutcome = finalize?.GetTammMobileActivityOutcomeOrDefault(MdmCommandCode.Removal, UnitOfWork.Context);

            if (tammMobileOutcome == null)
            {
                tammMobileOutcome = GetTammMobileOutcome(removalCommand.OutcomeContent);
            }

            string removedDeviceSerialNumber = GetRemovedDeviceSerialNumber(wo, removalCommand);

            var content = TryBuildRemoveDeviceFromHesCommandContent(tammMobileOutcome, removedDeviceSerialNumber, finalize?.DeviceRemovalDate, defaultSettings);

            return content;
        }

        private RemoveDeviceFromHesElectricCommandContentExtendedV1 TryBuildRemoveDeviceFromHesCommandContent(TammMobileActivityOutcomeV1 tammMobileOutcome, string erpRemovedDeviceSerialNumber, DateTime? erpRemovalDate, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            var content = new RemoveDeviceFromHesElectricCommandContentExtendedV1()
            {
                DeviceSerialNumber = erpRemovedDeviceSerialNumber,
            };

            content.FillCommandContentWithWorkForceData(tammMobileOutcome, erpRemovalDate);

            content.FillCommandContentWithDefaultDataIfNeeded(defaultSettings);

            return content;
        }

        private UpdateDeviceToHesElectricCommandContentExtendedV1 TryBuildUpdateDeviceToHesCommandContent(InternalWorkOrderV1 wo, InternalCommandV1 mainCommand, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            var finalize = wo.ExternalContent.Finalize;
            var tammMobileOutcome = finalize?.GetTammMobileFirstActivityOutcomeOrDefault(UnitOfWork.Context);

            if (tammMobileOutcome == null)
            {
                tammMobileOutcome = GetTammMobileOutcome(mainCommand.OutcomeContent);
            }

            if (tammMobileOutcome == null)
                return null;

            var content = new UpdateDeviceToHesElectricCommandContentExtendedV1();

            content.FillCommandContentWithWorkForceData(tammMobileOutcome, finalize?.FinalizeDate);

            content.FillCommandContentWithDefaultDataIfNeeded(defaultSettings);

            return content;
        }

        private List<InternalCommandV1> GetNextCommandsForEnelTwoBeatPluginWorkForceWokOrder(InternalWorkOrderV1 wo, IEnumerable<InternalCommandV1> existingCommands, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            var commands = new List<InternalCommandV1>();

            if (wo != null && wo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce)
            {
                switch (wo.Code)
                {
                    case MdmWorkOrderCode.EmergencySubstitution:
                    case MdmWorkOrderCode.Substitution:
                    case MdmWorkOrderCode.UnplannedSubstitution:
                    case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                        {
                            var neededCommand = InternalCommandV1.Create(wo.Id, MdmCommandCode.RemoveDeviceFromHes, true, null, null, false);
                            if (!existingCommands.ContainsCommand(neededCommand))
                            {
                                var removalCommand = existingCommands.Where(x => x.Code == MdmCommandCode.Removal).FirstOrDefault();
                                neededCommand.DeviceId = removalCommand.DeviceId;

                                var commandContent = TryBuildRemoveDeviceFromHesCommandContent(wo, removalCommand, defaultSettings);
                                FillWithCommandContentOrFailedInfo(neededCommand, commandContent);

                                commands.Add(neededCommand);
                            }
                            else
                            {
                                neededCommand = InternalCommandV1.Create(wo.Id, MdmCommandCode.AddDeviceToHes, true, null, null, false);
                                if (!existingCommands.ContainsCommand(neededCommand))
                                {
                                    var installedDeviceId = GetInstalledDeviceId(wo, existingCommands.Where(x => x.Code == MdmCommandCode.Installation).FirstOrDefault());
                                    neededCommand.DeviceId = installedDeviceId;

                                    var commandContent = TryBuildAddDeviceToHesCommandContent(wo, existingCommands.Where(x => x.Code == MdmCommandCode.Installation).FirstOrDefault(), defaultSettings);
                                    FillWithCommandContentOrFailedInfo(neededCommand, commandContent);

                                    commands.Add(neededCommand);
                                }
                                else
                                {
                                    AddMeasurementReprogrammingForWorkForceCommandInstallationIfNeeded(wo, existingCommands, neededCommand, commands, defaultSettings);
                                }
                            }
                        }
                        return commands;

                    case MdmWorkOrderCode.Installation:
                    case MdmWorkOrderCode.EmergencyInstallation:
                        {
                            var neededCommand = InternalCommandV1.Create(wo.Id, MdmCommandCode.AddDeviceToHes, true, null, null, false);
                            if (!existingCommands.ContainsCommand(neededCommand))
                            {
                                var installedDeviceId = GetInstalledDeviceId(wo, existingCommands.Where(x => x.Code == MdmCommandCode.Installation).FirstOrDefault());
                                neededCommand.DeviceId = installedDeviceId;

                                var commandContent = TryBuildAddDeviceToHesCommandContent(wo, existingCommands.Where(x => x.Code == MdmCommandCode.Installation).FirstOrDefault(), defaultSettings);
                                FillWithCommandContentOrFailedInfo(neededCommand, commandContent);

                                commands.Add(neededCommand);
                            }
                            else
                            {
                                AddMeasurementReprogrammingForWorkForceCommandInstallationIfNeeded(wo, existingCommands, neededCommand, commands, defaultSettings);
                            }
                        }
                        return commands;

                    case MdmWorkOrderCode.Removal:
                        {
                            var neededCommand = InternalCommandV1.Create(wo.Id, MdmCommandCode.RemoveDeviceFromHes, true, null, null, false);
                            if (!existingCommands.ContainsCommand(neededCommand))
                            {
                                var removalCommand = existingCommands.Where(x => x.Code == MdmCommandCode.Removal).FirstOrDefault();
                                neededCommand.DeviceId = removalCommand.DeviceId;

                                var commandContent = TryBuildRemoveDeviceFromHesCommandContent(wo, existingCommands.Where(x => x.Code == MdmCommandCode.Removal).FirstOrDefault(), defaultSettings);
                                FillWithCommandContentOrFailedInfo(neededCommand, commandContent);

                                commands.Add(neededCommand);
                                return commands;
                            }
                            else
                            {
                                string removedDeviceSerialNumber = wo.DeviceSerialNumber;
                                var removedDeviceMeterCode = removedDeviceSerialNumber.GetEnelDeviceMeterCode(false);
                                if (removedDeviceMeterCode != MdmElectricMeterCode.GISM && removedDeviceMeterCode != MdmElectricMeterCode.GIST)
                                {
                                    neededCommand = InternalCommandV1.Create(wo.Id, MdmCommandCode.MeasurementReprogramming, true, null, null, false);
                                    if (!existingCommands.ContainsCommand(neededCommand))
                                    {
                                        var removalCommand = existingCommands.Where(x => x.Code == MdmCommandCode.Removal).FirstOrDefault();
                                        neededCommand.DeviceId = removalCommand.DeviceId;

                                        var woConfig = WorkOrderExtensions.GetWorkOrderCodeSettings(wo.Code);
                                        string primaryCommandCode = WorkOrderContentV1Extensions.ComputePrimaryCommandCode(wo.Service, wo.Code, wo.ExternalContent.Request.Content, UnitOfWork.Context);
                                        var isMeasurementReprogrammingCommandSupported = woConfig?.HasApplicableFeatureForWorkForceExecutionMode(WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, primaryCommandCode) ?? false;

                                        if (isMeasurementReprogrammingCommandSupported)
                                        {
                                            IMeasurementReprogrammingElectricConfigurationV1 measurementConfiguration = wo.ExternalContent?.Request?.Content.ExtractElectricContent(wo.Code, UnitOfWork.Context);

                                            var commandContent = TryBuildMeasurementReprogrammingContent(wo.Company.Id, DateTime.Now.AddDays(-1), DateTime.Now, measurementConfiguration, defaultSettings);
                                            FillWithCommandContentOrFailedInfo(neededCommand, commandContent);

                                            commands.Add(neededCommand);
                                        }

                                        return commands;
                                    }
                                }
                            }
                        }
                        break;

                    case MdmWorkOrderCode.DataReading:
                        //Nothing to do
                        break;

                    case MdmWorkOrderCode.SupplyActivation:
                        {
                            var measurementReprogrammingContent = BuildMeasurementReprogrammingCommandIfNeeded(wo, existingCommands, defaultSettings);
                            if (measurementReprogrammingContent != null)
                            {
                                commands.Add(measurementReprogrammingContent);
                                return commands;
                            }

                            var updateDeviceToHesCommand = BuildUpdateDeviceToHesCommandIfNeeded(wo, existingCommands, defaultSettings);
                            if (updateDeviceToHesCommand != null)
                            {
                                commands.Add(updateDeviceToHesCommand);
                                return commands;
                            }
                        }
                        break;

                    case MdmWorkOrderCode.DeviceReprogramming:
                        {
                            string primaryCommandCode = WorkOrderContentV1Extensions.ComputePrimaryCommandCode(wo.Service, wo.Code, wo.ExternalContent.Request.Content, UnitOfWork.Context);
                            if (primaryCommandCode == MdmCommandCode.DeviceReprogramming)
                            {
                                var measurementReprogrammingContent = BuildMeasurementReprogrammingCommandIfNeeded(wo, existingCommands, defaultSettings);
                                if (measurementReprogrammingContent != null)
                                {
                                    commands.Add(measurementReprogrammingContent);
                                    return commands;
                                }
                            }

                            var updateDeviceToHesCommand = BuildUpdateDeviceToHesCommandIfNeeded(wo, existingCommands, defaultSettings);
                            if (updateDeviceToHesCommand != null)
                            {
                                commands.Add(updateDeviceToHesCommand);
                                return commands;
                            }
                        }
                        break;

                    case MdmWorkOrderCode.ContractDataVariations:
                        {
                            var measurementReprogrammingContent = BuildMeasurementReprogrammingCommandIfNeeded(wo, existingCommands, defaultSettings);
                            if (measurementReprogrammingContent != null)
                            {
                                commands.Add(measurementReprogrammingContent);
                                return commands;
                            }

                            var updateDeviceToHesCommand = BuildUpdateDeviceToHesCommandIfNeeded(wo, existingCommands, defaultSettings);
                            if (updateDeviceToHesCommand != null)
                            {
                                commands.Add(updateDeviceToHesCommand);
                                return commands;
                            }
                        }
                        break;

                    default:
                        {
                            var updateDeviceToHesCommand = BuildUpdateDeviceToHesCommandIfNeeded(wo, existingCommands, defaultSettings);
                            if (updateDeviceToHesCommand != null)
                            {
                                commands.Add(updateDeviceToHesCommand);
                                return commands;
                            }
                        }
                        break;
                }
            }

            return commands;
        }

        private void AddMeasurementReprogrammingForWorkForceCommandInstallationIfNeeded(InternalWorkOrderV1 wo, IEnumerable<InternalCommandV1> existingCommands, InternalCommandV1 neededCommand, List<InternalCommandV1> commands, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            string installedDeviceSerialNumber = GetInstalledDeviceSerialNumber(wo, existingCommands.Where(x => x.Code == MdmCommandCode.Installation).FirstOrDefault());

            var installedDeviceMeterCode = installedDeviceSerialNumber.GetEnelDeviceMeterCode(false);

            if (installedDeviceMeterCode != MdmElectricMeterCode.GISM && installedDeviceMeterCode != MdmElectricMeterCode.GIST)
            {
                neededCommand = InternalCommandV1.Create(wo.Id, MdmCommandCode.MeasurementReprogramming, true, null, null, false);
                if (!existingCommands.ContainsCommand(neededCommand))
                {
                    var installedDeviceId = GetInstalledDeviceId(wo, existingCommands.Where(x => x.Code == MdmCommandCode.Installation).FirstOrDefault());
                    neededCommand.DeviceId = installedDeviceId;

                    var woConfig = WorkOrderExtensions.GetWorkOrderCodeSettings(wo.Code);
                    string primaryCommandCode = WorkOrderContentV1Extensions.ComputePrimaryCommandCode(wo.Service, wo.Code, wo.ExternalContent.Request.Content, UnitOfWork.Context);
                    var isMeasurementReprogrammingCommandSupported = woConfig?.HasApplicableFeatureForWorkForceExecutionMode(WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, primaryCommandCode) ?? false;

                    if (isMeasurementReprogrammingCommandSupported)
                    {
                        IMeasurementReprogrammingElectricConfigurationV1 measurementConfiguration = wo.ExternalContent?.Request?.Content.ExtractElectricContent(wo.Code, UnitOfWork.Context);

                        var commandContent = TryBuildMeasurementReprogrammingContent(wo.Company.Id, null, null, measurementConfiguration, defaultSettings);
                        FillWithCommandContentOrFailedInfo(neededCommand, commandContent);

                        commands.Add(neededCommand);
                    }
                }
            }
        }

        private List<InternalCommandV1> GetNextCommandsForEnelTwoBeatPluginRemoteWokOrder(InternalWorkOrderV1 wo, IEnumerable<InternalCommandV1> existingCommands, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            var commands = new List<InternalCommandV1>();

            if (wo != null && wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote)
            {
                var nextCommand = BuildMeasurementReprogrammingCommandIfNeeded(wo, existingCommands, defaultSettings);
                if (nextCommand != null)
                    commands.Add(nextCommand);
            }

            return commands;
        }

        private InternalCommandV1 BuildUpdateDeviceToHesCommandIfNeeded(InternalWorkOrderV1 wo, IEnumerable<InternalCommandV1> existingCommands, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            var neededCommand = InternalCommandV1.Create(wo.Id, MdmCommandCode.UpdateDeviceToHes, true, null, wo.DeviceId, false);
            if (!existingCommands.ContainsCommand(neededCommand))
            {
                var commandContent = TryBuildUpdateDeviceToHesCommandContent(wo, existingCommands.FirstOrDefault(), defaultSettings);
                FillWithCommandContentOrFailedInfo(neededCommand, commandContent);

                return neededCommand;
            }

            return null;
        }

        private InternalCommandV1 BuildMeasurementReprogrammingCommandIfNeeded(InternalWorkOrderV1 wo, IEnumerable<InternalCommandV1> existingCommands, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            var woConfig = WorkOrderExtensions.GetWorkOrderCodeSettings(wo.Code);

            string primaryCommandCode = WorkOrderContentV1Extensions.ComputePrimaryCommandCode(wo.Service, wo.Code, wo.ExternalContent.Request.Content, UnitOfWork.Context);

            bool isMeasurementReprogrammingCommandSupported = false;
            if (wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote)
            {
                isMeasurementReprogrammingCommandSupported = woConfig?.HasApplicableFeatureForRemoteExecutionMode(WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, primaryCommandCode) ?? false;
            }
            else if (wo.ExecutionMode == MdmWorkOrderExecutionMode.WorkForce)
            {
                isMeasurementReprogrammingCommandSupported = woConfig?.HasApplicableFeatureForWorkForceExecutionMode(WorkOrderFeature.MeasurementReprogramming, MdmServiceKind.Electric, MdmHesPluginKind.EnelTwoBeat, primaryCommandCode) ?? false;
            }

            if (isMeasurementReprogrammingCommandSupported)
            {
                var measurementConfiguration = wo.ExternalContent?.Request?.Content.ExtractElectricContent(wo.Code, UnitOfWork.Context);

                var isMeasurementReprogrammingForced = IsMeasurementReprogrammingForced(wo.Code, primaryCommandCode, measurementConfiguration);

                if (measurementConfiguration != null && 
                    (isMeasurementReprogrammingForced || measurementConfiguration.IsChanged()))
                {
                    var nextCommand = BuildMeasurementReprogrammingCommandIfNeeded(wo.DeviceSerialNumber, wo.DeviceId, null, null, measurementConfiguration, wo, existingCommands, defaultSettings);

                    return nextCommand;
                }
            }

            return null;
        }

        private bool IsMeasurementReprogrammingForced(string workOrderCode, string primaryCommandCode, InternalWorkOrderElectricContentExtendedV1 measurementConfiguration)
        {
            var result = 
                workOrderCode == MdmWorkOrderCode.DeviceReprogramming && 
                primaryCommandCode == MdmCommandCode.DeviceReprogramming &&
                measurementConfiguration?.ExecutionStrategyCode == MdmWorkOrderExecutionStrategyCode.SecondGenerationMeasurementReprogrammingForFirstGenerationElectricDevice;

            return result;
        }

        private InternalCommandV1 BuildMeasurementReprogrammingCommandIfNeeded(string deviceSerialNumber, string deviceId, DateTime? startDate, DateTime? endDate, IMeasurementReprogrammingElectricConfigurationV1 measurementConfiguration, InternalWorkOrderV1 wo, IEnumerable<InternalCommandV1> existingCommands, DefaultWorkOrderCommandSettingsV1 defaultSettings)
        {
            var deviceMeterCode = deviceSerialNumber.GetEnelDeviceMeterCode(false);
            if (deviceMeterCode != MdmElectricMeterCode.GISM && deviceMeterCode != MdmElectricMeterCode.GIST)
            {
                var neededCommand = InternalCommandV1.Create(wo.Id, MdmCommandCode.MeasurementReprogramming, true, null, deviceId, false);
                if (!existingCommands.ContainsCommand(neededCommand))
                {
                    var commandContent = TryBuildMeasurementReprogrammingContent(wo.Company.Id, startDate, endDate, measurementConfiguration, defaultSettings);
                    FillWithCommandContentOrFailedInfo(neededCommand, commandContent);

                    return neededCommand;
                }
            }

            return null;
        }

        public InternalCommandV1 ParseEnelTwoBeatPublishRROForInternalCommand(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParsePublishRroForInternalCommands(raw);
            return commands?.FirstOrDefault();
        }

        public List<InternalReadingRawDataV1> ParsePublishRroForReadings(string raw)
        {
            var readings = _repoEnelTwoBeatXml.ParsePublishRroForReadings(raw);
            return readings;
        }

        public InternalCommandV1 ParseEnelTwoBeatPublishCMOForInternalCommand(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParsePublishCmoForInternalCommands(raw);
            return commands?.FirstOrDefault();
        }

        public List<InternalReadingRawDataV1> ParsePublishCmoForReadings(string raw, bool isCommandForBillingReadings)
        {
            var readings = _repoEnelTwoBeatXml.ParsePublishCmoForReadings(raw, isCommandForBillingReadings);
            return readings;
        }

        public InternalCommandV1 ParseEnelTwoBeatEnterMeterResponse(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParseEnterMeterResponse(raw);
            return commands?.FirstOrDefault();
        }

        public InternalCommandV1 ParseEnelTwoBeatEnterLPResponse(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParseEnterLpResponse(raw);
            return commands?.FirstOrDefault();
        }

        public InternalCommandV1 ParseCancellationCmoResponseForInternalCommands(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParseCancellationCmoResponseForInternalCommands(raw);
            return commands?.FirstOrDefault();
        }

        public InternalCommandV1 ParseEnelTwoBeatWriteMeterRegistersResponse(string raw)
        {
            var commands = _repoEnelTwoBeatXml.ParseWriteMeterRegistersResponse(raw);
            return commands?.FirstOrDefault();
        }
    }
}
