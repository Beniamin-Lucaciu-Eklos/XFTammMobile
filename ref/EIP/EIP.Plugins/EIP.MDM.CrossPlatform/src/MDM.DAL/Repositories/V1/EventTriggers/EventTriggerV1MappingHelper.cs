using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EventTriggers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.FORN;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_FORNEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PLG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIG;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_TRIGH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_W8UOEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xALMx;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EventTrigger
{
    public static class EventTriggerV1MappingHelper
    {
        public static M_TRIG MapToMTrig(EventTriggerForCreationV1 eventTrigger, ITrnContext context)
        {
            M_TRIG mtrig = new();
            mtrig.FillKeyFromSourceId(eventTrigger.SourceId, context);
            mtrig.TYPT = eventTrigger.Type;
            mtrig.TACT = eventTrigger.Action;
            mtrig.DAT = eventTrigger.AdditionalInfo;
            mtrig.DTT = DateTime.Now;
            return mtrig;
        }

        public static M_TRIG MapToMTrig(EventTriggerForProcessingV1 eventTrigger, ITrnContext context)
        {
            M_TRIG mtrig = new();
            mtrig.FillKeyFromSource(eventTrigger.SourceTable, eventTrigger.SourceId, context);
            mtrig.TYPT = eventTrigger.Type;
            mtrig.TACT = eventTrigger.Action;
            mtrig.DAT = eventTrigger.AdditionalInfo;
            mtrig.DTT = eventTrigger.TriggerDate;
            return mtrig;
        }

        private static M_TRIG FillKeyFromSourceId(this M_TRIG mtrig, string sourceId, ITrnContext context)
        {
            string code = TrnModelKey.ExtractCode(sourceId, context.Encryptor);
            switch (code)
            {
                case nameof(MSEKEY):
                    {
                        var key = TrnModelKey.FromId<MSEKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KSE;
                        mtrig.TSRC = nameof(MSE);
                    }
                    break;
                case nameof(MMUKEY):
                    {
                        var key = TrnModelKey.FromId<MMUKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KMU;
                        mtrig.TSRC = nameof(MMU);
                    }
                    break;
                case nameof(M_PLGKEY):
                    {
                        var key = TrnModelKey.FromId<M_PLGKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KPL;
                        mtrig.TSRC = nameof(M_PLG);
                    }
                    break;
                case nameof(M_FORNEXKEY):
                    {
                        var key = TrnModelKey.FromId<M_FORNEXKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KFO;
                        mtrig.TSRC = nameof(FORN);
                    }
                    break;
                case nameof(M_W8UOEXKEY):
                    {
                        var key = TrnModelKey.FromId<M_W8UOEXKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KUO;
                        mtrig.TSRC = nameof(W8UO);
                    }
                    break;
                case nameof(UTEKEY):
                    {
                        var key = TrnModelKey.FromId<UTEKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KUT;
                        mtrig.TSRC = nameof(UTE);
                    }
                    break;
                default:
                    throw new Exception($"M_TRIG mapping: Key not recognized: {code}");
            }

            return mtrig;
        }

        private static M_TRIG FillKeyFromSource(this M_TRIG mtrig, string sourceTable, string sourceId, ITrnContext context)
        {
            switch (sourceTable)
            {
                case nameof(MSE):
                    {
                        var key = TrnModelKey.FromId<MSEKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KSE;
                        mtrig.TSRC = nameof(MSE);
                    }
                    break;
                case nameof(MMU):
                    {
                        var key = TrnModelKey.FromId<MMUKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KMU;
                        mtrig.TSRC = nameof(MMU);
                    }
                    break;
                case nameof(M_PLG):
                    {
                        var key = TrnModelKey.FromId<M_PLGKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KPL;
                        mtrig.TSRC = nameof(M_PLG);
                    }
                    break;
                case nameof(FORN):
                    {
                        var key = TrnModelKey.FromId<M_FORNEXKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KFO;
                        mtrig.TSRC = nameof(FORN);
                    }
                    break;
                case nameof(W8UO):
                    {
                        var key = TrnModelKey.FromId<M_W8UOEXKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KUO;
                        mtrig.TSRC = nameof(W8UO);
                    }
                    break;
                case nameof(UTE):
                    {
                        var key = TrnModelKey.FromId<UTEKEY>(sourceId, context.Encryptor);
                        mtrig.IDN = key.IDN;
                        mtrig.KSRC = key.KUT;
                        mtrig.TSRC = nameof(UTE);
                    }
                    break;
                default:
                    throw new Exception($"M_TRIG mapping: Source table not recognized: {sourceTable}");
            }

            return mtrig;
        }

        public static EventTriggerV1 Map(M_TRIG eventTrigger, ITrnContext context)
        {
            var result = new EventTriggerV1();
            result.Id = (new M_TRIGKEY() { ID = eventTrigger.ID }).GetId(context.Encryptor);
            result.SourceTable = eventTrigger.TSRC;
            result.SourceId = GetSourceId(eventTrigger, context);
            result.TriggerDate = eventTrigger.DTT;
            result.Action = eventTrigger.TACT;
            result.Type = eventTrigger.TYPT;
            result.AdditionalInfo = eventTrigger.DAT;

            return result;
        }

        public static EventTriggerForWebV1 MapForWeb(M_TRIGHEx eventTrigger, ITrnContext context)
        {
            var result = new EventTriggerForWebV1();
            result.Id = (new M_TRIGHKEY() { ID = eventTrigger.ID }).GetId(context.Encryptor);
            result.SourceTable = eventTrigger.TSRC;
            result.SourceId = GetSourceId(eventTrigger, context);
            result.TriggerDate = eventTrigger.DTT;
            result.Action = eventTrigger.TACT;
            result.Type = eventTrigger.TYPT;
            result.AdditionalInfo = eventTrigger.DAT;
            result.ProcessingDate = eventTrigger.DTP;
            result.Status = eventTrigger.FST;
            result.ErrorMessage = eventTrigger.FSTD;
            result.Company = CompanyV1MappingHelper.MapCompanyMainInfoV1(eventTrigger, context);

            return result;
        }

        public static EventTriggerForAlarmProcessingIdV1 Map(M_TRIG_ALMPKEY eventTrigger, ITrnContext context)
        {
            var result = new EventTriggerForAlarmProcessingIdV1();
            result.Id = (new M_TRIGKEY() { ID = eventTrigger.ID }).GetId(context.Encryptor);
            result.SourceTable = eventTrigger.TSRC;
            result.SourceId = GetSourceId(eventTrigger, context);
            result.TriggerDate = eventTrigger.DTT;
            result.Action = eventTrigger.TACT;
            result.Type = eventTrigger.TYPT;
            result.AdditionalInfo = eventTrigger.DAT;

            string processingAlarmId = null;
            if (eventTrigger.VAL.HasValue && eventTrigger.TYP.HasValue &&
                !eventTrigger.KSE.IsNullOrEmpty() && !eventTrigger.IDN.IsNullOrEmpty())
            {
                processingAlarmId = (new M_ALMPKEY()
                {
                    VAL = eventTrigger.VAL.Value,
                    TYP = eventTrigger.TYP.Value,
                    KSE = eventTrigger.KSE,
                    IDN = eventTrigger.IDN
                }).GetId(context.Encryptor);
            }

            result.ProcessingAlarmId = processingAlarmId;

            return result;
        }

        public static EventTriggerForProcessingV1 Map(M_TRIGEx eventTrigger, ITrnContext context)
        {
            var result = new EventTriggerForProcessingV1();
            result.Id = (new M_TRIGKEY() { ID = eventTrigger.ID }).GetId(context.Encryptor);
            result.SourceTable = eventTrigger.TSRC;
            result.SourceId = GetSourceId(eventTrigger, context);
            result.TriggerDate = eventTrigger.DTT;
            result.Action = eventTrigger.TACT;
            result.Type = eventTrigger.TYPT;
            result.AdditionalInfo = eventTrigger.DAT;
            result.IsLastTrigger = eventTrigger.IdMax == eventTrigger.ID;
            result.ServiceKind = eventTrigger.ServiceKind;
            return result;
        }

        public static EventTriggerForAlarmProcessingV1 Map(M_TRIG_ALMP trigger, ITrnContext context)
        {
            var result = new EventTriggerForAlarmProcessingV1();
            result.Id = (new M_TRIGKEY() { ID = trigger.ID }).GetId(context.Encryptor);
            result.SourceTable = trigger.TSRC;
            result.SourceId = GetSourceId(trigger, context);
            result.TriggerDate = trigger.DTT;
            result.Action = trigger.TACT;
            result.Type = trigger.TYPT;
            result.AdditionalInfo = trigger.DAT;

            if (trigger.TYP.HasValue && trigger.VAL.HasValue && trigger.SRC.HasValue)
            {
                result.ProcessingAlarmId = (new M_ALMPKEY() { IDN = trigger.IDN, KSE = trigger.KSE, TYP = trigger.TYP.Value, VAL = trigger.VAL.Value }).GetId(context.Encryptor);
                result.AlarmSource = trigger.SRC.Value;

                if (trigger.KALM.HasValue)
                    result.AlarmId = (new M_ALMKEY() { ID = trigger.KALM.Value }).GetId(context.Encryptor);
                else
                    result.AlarmId = null;

                result.AlarmStartDate = trigger.DTS;
            }
            else
            {
                result.ProcessingAlarmId = null;
                result.AlarmSource = null;
                result.AlarmId = null;
                result.AlarmStartDate = null;
            }
                    
            return result;
        }

        public static string GetSourceId(M_TRIG eventTrigger, ITrnContext context)
        {
            var sourceTable = eventTrigger.TSRC;

            var idn = eventTrigger.IDN;
            var ksrc = eventTrigger.KSRC;
            var sourceId = GetSourceId(sourceTable, idn, ksrc, context);

            return sourceId;
        }

        public static string GetSourceId(M_TRIGH eventTrigger, ITrnContext context)
        {
            var sourceTable = eventTrigger.TSRC;

            var idn = eventTrigger.IDN;
            var ksrc = eventTrigger.KSRC;
            var sourceId = GetSourceId(sourceTable, idn, ksrc, context);

            return sourceId;
        }

        public static string GetCompanyId(EventTriggerV1 eventTrigger, IMdmContext context)
        {
            M_TRIG mtrig = new();
            mtrig.FillKeyFromSource(eventTrigger.SourceTable, eventTrigger.SourceId, context);
            var keySINFO = new SINFOKEY() { IDN = mtrig.IDN };
            var companyId = keySINFO.GetId(context.Encryptor);
            return companyId;
        }

        public static string GetIdn(EventTriggerV1 eventTrigger, IMdmContext context)
        {
            M_TRIG mtrig = new();
            mtrig.FillKeyFromSource(eventTrigger.SourceTable, eventTrigger.SourceId, context);
            return mtrig.IDN;
        }

        private static void Fill(this InternalTriggerMainInfo toFill, InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> info)
        {
            if (toFill != null)
            {
                // ActualFields may be null when the device is removed from MSE
                toFill.ServiceKind = (info.ActualFields?.Service ?? info.StoredFields?.Service) ?? MdmServiceKind.Undefined;
                toFill.SupplyPointCode = info.SupplyPointCode;
                toFill.RemoteReadingId = info.ActualFields?.RemoteReadingId.IfNullOrWhiteSpace(() => info.StoredFields?.RemoteReadingId);
                toFill.HesProtocolCode = info.ActualFields?.HesProtocolCode.IfNullOrWhiteSpace(() => info.StoredFields?.HesProtocolCode);
                toFill.SerialNumber = info.ActualFields?.SerialNumber.IfNullOrWhiteSpace(() => info.StoredFields?.SerialNumber);
                toFill.OldRemoteReadingId = info.StoredFields?.RemoteReadingId;
                toFill.OldHesProtocolCode = info.StoredFields?.HesProtocolCode;
                toFill.OldSerialNumber = info.StoredFields?.SerialNumber;
                toFill.WarehouseDeviceId = info.Id;
                toFill.OldInstallationDate = info.StoredFields?.InstallationDate;
                toFill.InstallationDate = info.ActualFields?.InstallationDate;
                toFill.OldDeviceStatus = info.StoredFields?.DeviceStatus;
                toFill.DeviceStatus = info.ActualFields?.DeviceStatus;
            }
        }

        private static void Fill(this InternalTriggerMainInfo toFill, InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> info)
        {
            if (toFill != null)
            {
                // ActualFields may be null when the supply point is removed from MMU
                toFill.ServiceKind = (info.ActualFields?.ServiceKind ?? info.StoredFields?.ServiceKind) ?? MdmServiceKind.Undefined;
                toFill.SupplyPointCode = info.SupplyPointCode;
                toFill.RemoteReadingId = info.ActualFields?.RemoteReadingId.IfNullOrWhiteSpace(() => info.StoredFields?.RemoteReadingId);
                toFill.HesProtocolCode = info.ActualFields?.HesProtocolCode.IfNullOrWhiteSpace(() => info.StoredFields?.HesProtocolCode);
                toFill.SerialNumber = info.ActualFields?.SerialNumber.IfNullOrWhiteSpace(() => info.StoredFields?.SerialNumber);
                toFill.OldRemoteReadingId = info.StoredFields?.RemoteReadingId;
                toFill.OldHesProtocolCode = info.StoredFields?.HesProtocolCode;
                toFill.OldSerialNumber = info.StoredFields?.SerialNumber;
                toFill.WarehouseDeviceId = info.ActualFields?.DeviceId ?? info.StoredFields?.DeviceId;
                toFill.OldInstallationDate = info.StoredFields?.InstallationDate;
                toFill.InstallationDate = info.ActualFields?.InstallationDate ?? info.StoredFields?.InstallationDate;
                toFill.DisableClockSynchronization = info.ActualFields?.DisableClockSynchronization ?? false;
                toFill.DeviceStatus = info.ActualFields?.DeviceStatus;
                toFill.PrimaryPhoneNumber = info.ActualFields?.PrimaryPhoneNumber;
                toFill.OldPrimaryPhoneNumber = info.StoredFields?.PrimaryPhoneNumber;
                toFill.SecondaryPhoneNumber = info.ActualFields?.SecondaryPhoneNumber;
                toFill.OldSecondaryPhoneNumber = info.StoredFields?.SecondaryPhoneNumber;
                toFill.OldIpAddress = info.StoredFields?.IpAddress;
                toFill.IpAddress = info.ActualFields?.IpAddress;
                toFill.OldIpPort = info.StoredFields?.IpPort;
                toFill.IpPort = info.ActualFields?.IpPort;
                toFill.OldCommunicationModeForElectricService = info.StoredFields?.CommunicationModeForElectricService;
                toFill.CommunicationModeForElectricService = info.ActualFields?.CommunicationModeForElectricService;
                toFill.OldPhysicalAddress = info.StoredFields?.PhysicalAddress;
                toFill.PhysicalAddress = info.ActualFields?.PhysicalAddress;
            }
        }

        public static string BuildAdditionalInfo(string triggerType, InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1> info, ITrnContext context)
        {
            var additionalInfo = string.Empty;

            switch (triggerType)
            {
                case MdmEventTriggerType.SupplyPointChange:
                    {
                        var triggerInfo = new InternalSupplyPointConfigurationTriggerInfo()
                        {
                            Id = info.Id,
                            Service = (info.ActualFields?.Service ?? info.StoredFields?.Service) ?? MdmServiceKind.Undefined,
                            OldCode = info.StoredFields?.SupplyPointCode,
                            Code = info.ActualFields?.SupplyPointCode,
                            OldMunicipality = info.StoredFields?.Municipality,
                            Municipality = info.ActualFields?.Municipality,
                            OldStreet= info.StoredFields?.Street,
                            Street = info.ActualFields?.Street,
                            OldStreetNumber = info.StoredFields?.StreetNumber,
                            StreetNumber = info.ActualFields?.StreetNumber,
                            OldStreetNumberExtension = info.StoredFields?.StreetNumberExtension,
                            StreetNumberExtension = info.ActualFields?.StreetNumberExtension,
                            OldPhysicalDeliveryPointsCategory = info.StoredFields?.PhysicalDeliveryPointsCategory,
                            PhysicalDeliveryPointsCategory = info.ActualFields?.PhysicalDeliveryPointsCategory,
                            OldSupplyPointGroup = info.StoredFields?.SupplyPointGroup,
                            SupplyPointGroup = info.ActualFields?.SupplyPointGroup,
                            OldLineExternalId = info.StoredFields?.LineExternalId,
                            LineExternalId = info.ActualFields?.LineExternalId
                        };                        
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Event trigger Additional info generation from supplypoint with Type {triggerType} not supported");
            }

            return additionalInfo;
        }
        public static string BuildAdditionalInfo(string triggerType, InternalCoreTablesExtension<InternalWarehouseDeviceForTammSynchronizationV1> info, ITrnContext context)
        {
            var additionalInfo = string.Empty;

            switch (triggerType)
            {
                case MdmEventTriggerType.DeviceConfiguration:
                    {
                        var triggerInfo = new InternalDeviceConfigurationTriggerInfo()
                        {
                            // NOTE: info.ActualFields may be null for deleted devices
                            OldDisableClockSynchronization = info.StoredFields.DisableClockSynchronization,
                            DisableClockSynchronization = info.ActualFields?.DisableClockSynchronization ?? false,
                            OldCommunicationModeForElectricService = info.StoredFields.CommunicationModeForElectricDevices?.GetDbValue(),
                            CommunicationModeForElectricService = info.ActualFields?.CommunicationModeForElectricDevices?.GetDbValue()
                        };
                        triggerInfo.Fill(info);
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                case MdmEventTriggerType.DeviceInstallation:
                    {
                        var triggerInfo = new InternalDeviceInstallationTriggerInfo()
                        {
                            OldDisableClockSynchronization = info.StoredFields.DisableClockSynchronization,
                            DisableClockSynchronization = info.ActualFields.DisableClockSynchronization,
                            OldCommunicationModeForElectricService = info.StoredFields.CommunicationModeForElectricDevices?.GetDbValue(),
                            CommunicationModeForElectricService = info.ActualFields.CommunicationModeForElectricDevices?.GetDbValue()
                        };
                        triggerInfo.Fill(info);
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                case MdmEventTriggerType.WakeUpConfiguration:
                    {
                        var triggerInfo = new InternalDeviceWakeUpConfigurationTriggerInfo();
                        triggerInfo.Fill(info);
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Event trigger Additional info generation from Warehouse device with Type {triggerType} not supported");
            }

            return additionalInfo;
        }

        public static string BuildAdditionalInfo(string triggerType, InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> itemInfo, ITrnContext context, InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1> substitutedItemInfo = null)
        {
            var additionalInfo = string.Empty;

            switch (triggerType)
            {
                case MdmEventTriggerType.DeviceConfiguration:
                    {
                        var triggerInfo = new InternalDeviceConfigurationTriggerInfo()
                        {
                            OldRemovalDate = itemInfo.StoredFields.RemovalDate,
                            RemovalDate = itemInfo.ActualFields.RemovalDate ?? itemInfo.StoredFields.RemovalDate,
                        };
                        triggerInfo.Fill(itemInfo);
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                case MdmEventTriggerType.DeviceInstallation:
                    {
                        var triggerInfo = new InternalDeviceInstallationTriggerInfo()
                        {
                            OldRemovalDate = itemInfo.StoredFields.RemovalDate,
                            RemovalDate = itemInfo.ActualFields.RemovalDate ?? itemInfo.StoredFields.RemovalDate,
                        };
                        triggerInfo.Fill(itemInfo);
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                case MdmEventTriggerType.WakeUpConfiguration:
                    {
                        var triggerInfo = new InternalDeviceWakeUpConfigurationTriggerInfo();
                        triggerInfo.Fill(itemInfo);
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                case MdmEventTriggerType.DeviceRemoval:
                    {
                        var triggerInfo = new InternalDeviceRemovalTriggerInfo()
                        {
                            OldRemovalDate = itemInfo.StoredFields.RemovalDate,
                            RemovalDate = itemInfo.ActualFields.RemovalDate ?? itemInfo.StoredFields.RemovalDate,
                        };
                        triggerInfo.Fill(itemInfo);
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                case MdmEventTriggerType.DeviceSubstitution:
                    {
                        if (substitutedItemInfo == null)
                            throw new Exception("Missing substituted item info for trigger of type DeviceSubstitution");

                        var triggerInfo = new InternalDeviceSubstitutionTriggerInfo()
                        {
                            RemovalInfo = new InternalDeviceRemovalTriggerInfo()
                            {
                                OldRemovalDate = substitutedItemInfo.StoredFields.RemovalDate,
                                RemovalDate = substitutedItemInfo.ActualFields.RemovalDate ?? substitutedItemInfo.StoredFields.RemovalDate,
                            },
                            InstallationInfo = new InternalDeviceInstallationTriggerInfo()
                            {
                                OldRemovalDate = itemInfo.StoredFields.RemovalDate,
                                RemovalDate = itemInfo.ActualFields.RemovalDate ?? itemInfo.StoredFields.RemovalDate,
                            },
                            RemovalSupplyPointDeviceId = substitutedItemInfo.Id
                        };
                        triggerInfo.RemovalInfo.Fill(substitutedItemInfo);
                        triggerInfo.InstallationInfo.Fill(itemInfo);
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Event trigger Additional info generation from Supply point with Type {triggerType} not supported");
            }

            return additionalInfo;
        }

        public static string BuildAdditionalInfo(InternalHesConfigurationTriggerInfo protocolCodesConfiguration, IMdmContext context)
        {
            var additionalInfo = protocolCodesConfiguration.SerializeAsJson(context);

            return additionalInfo;
        }

        public static string BuildAdditionalInfo(string triggerAction, InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1> info, IMdmContext context)
        {
            var additionalInfo = string.Empty;
            var w8uoKey = W8UOKEY.FromId<W8UOKEY>(info.Id, context.Encryptor);
            var externalId = (w8uoKey?.IDN ?? string.Empty) + (w8uoKey?.KUO ?? string.Empty);

            switch (triggerAction)
            {
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitCreate:
                    {
                        var triggerInfo = new InternalWorkforceOperationalUnitCreateTriggerInfo()
                        {
                            Id = info.Id,
                            ExternalId = externalId,
                            Description = info.ActualFields.Description,
                            Kind = info.ActualFields.Kind
                        };
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitDelete:
                    {
                        var triggerInfo = new InternalWorkforceOperationalUnitDeleteTriggerInfo()
                        {
                            Id = info.Id,
                            ExternalId = externalId,
                            OldDescription = info.StoredFields.Description,
                            OldKind = info.StoredFields.Kind
                        };
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperationalUnitUpdate:
                    {
                        var triggerInfo = new InternalWorkforceOperationalUnitUpdateTriggerInfo()
                        {
                            Id = info.Id,
                            ExternalId = externalId,
                            OldDescription = info.StoredFields.Description,
                            Description = info.ActualFields.Description,
                            OldKind = info.StoredFields.Kind,
                            Kind = info.ActualFields.Kind
                        };
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Event trigger Additional info generation from Workforce operational unit with Action {triggerAction} not supported");
            }

            return additionalInfo;
        }

        public static string BuildAdditionalInfo(string triggerAction, InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1> info, IMdmContext context)
        {
            var additionalInfo = string.Empty;
            var operatorKey = FORNKEY.FromId<FORNKEY>(info.Id, context.Encryptor);
            var externalId = (operatorKey?.IDN ?? string.Empty) + (operatorKey?.KFO ?? string.Empty);

            switch (triggerAction)
            {
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorCreate:
                    {
                        var triggerInfo = new InternalWorkforceOperatorCreateTriggerInfo()
                        {
                            Id = info.Id,
                            ExternalId = externalId,
                            Description = info.ActualFields.Description,
                            Email = info.ActualFields.Email,
                            OperationalUnits = info.ActualFields.OperationalUnits
                        };
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorDelete:
                    {
                        var triggerInfo = new InternalWorkforceOperatorDeleteTriggerInfo()
                        {
                            Id = info.Id,
                            ExternalId = externalId,
                            OldDescription = info.StoredFields.Description,
                            OldEmail = info.StoredFields.Email,
                            OldOperationalUnits = info.StoredFields.OperationalUnits
                        };
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                case MdmEventTriggerAction.ExtMasterfileWorkforceOperatorUpdate:
                    {
                        var triggerInfo = new InternalWorkforceOperatorUpdateTriggerInfo()
                        {
                            Id = info.Id,
                            ExternalId = externalId,
                            OldDescription = info.StoredFields.Description,
                            Description = info.ActualFields.Description,
                            OldEmail = info.StoredFields.Email,
                            Email = info.ActualFields.Email,
                            OldOperationalUnits = info.StoredFields.OperationalUnits,
                            OperationalUnits = info.ActualFields.OperationalUnits
                        };
                        additionalInfo = triggerInfo.SerializeAsJson(context);
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Event trigger Additional info generation from Workforce operator with Action {triggerAction} not supported");
            }

            return additionalInfo;
        }

        public static CompanyMainInfoV1 MapCompanyMainInfoV1(M_TRIGHEx mtrighEx, ITrnContext context)
        {
            return new CompanyMainInfoV1()
            {
                Id = new SINFO { IDN = mtrighEx.IDN }.GetId(context.Encryptor),
                Description = mtrighEx.DNE1,
            };
        }

        private static string GetSourceId(string sourceTable, string idn, string ksrc, ITrnContext context)
        {
            var sourceId = string.Empty;
            switch (sourceTable)
            {
                case nameof(MSE):
                    sourceId = new MSEKEY() { IDN = idn, KSE = ksrc }.GetId(context.Encryptor);
                    break;

                case nameof(MMU):
                    sourceId = new MMUKEY() { IDN = idn, KMU = ksrc }.GetId(context.Encryptor);
                    break;

                case nameof(M_PLG):
                    sourceId = new M_PLGKEY() { IDN = idn, KPL = ksrc }.GetId(context.Encryptor);
                    break;

                case nameof(UTE):
                    sourceId = new UTEKEY() { IDN = idn, KUT = ksrc }.GetId(context.Encryptor);
                    break;

                case nameof(W8UO):
                    sourceId = new W8UOKEY() { IDN = idn, KUO = ksrc }.GetId(context.Encryptor);
                    break;

                case nameof(FORN):
                    sourceId = new FORNKEY() { IDN = idn, KFO = ksrc }.GetId(context.Encryptor);
                    break;

                default:
                    throw new TrnNotSupportedException($"Get SourceId for trigger source table {sourceTable} not supported");
            }

            return sourceId;
        }
    }
}
