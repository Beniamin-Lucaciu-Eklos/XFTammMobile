using HesTerranova;
using System;
using System.Globalization;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.GasContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices;
using Terranova.Tamm.Abstractions.Helpers;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes
{
    public static class CommandV1HesTerranovaMappingHelper
    {
        private const string TerranovaHesSupplyManagementCommandCode = "DISCONNECT_CONTROL";
        private const string TerranovaHesPrimayHesReferenceCommandCode = "RIFTEL10";
        private const string TerranovaHesSecondaryHesReferenceCommandCode = "RIFTEL20";
        private const string TerranovaHesAutoConnectCommandCode = "AUTOCONNECT";
        private const string TerranovaHesFirmwareUpdateCommandCode = "FRMW";
        private const string TerranovaHesOutboundCallingSlotsConfigurationCommandCode = "OUTBOUNDWINDOW";
        private const string TerranovaHesClockSynchronizationCommandCode = "SET_CLOCK";
        private const string TerranovaHesTodayLoadProfilesReadingCommandCode = "TODAY_LOAD_PROFILE";
        private const string TerranovaHesOutboundCallCommandCode = "CALL";
        private const string TerranovaHesOutboundPolicyGPRS = "P";
        private const string TerranovaHesOutboundPolicyGSM = "A";
        private const string TerranovaHesOutboundPolicyAccessServer = "S";
        private const string TerranovaHesEnableSetClock = "X";
        private const string TerranovaHesDisableSetClock = "";
        private const string TerranovaHesCommandStringSeparator = ";";

        private static string ComputeIDTLT(InternalCommandHesV1 command)
        {
            string idtlt = command.RemoteReadingId.IfNullOrEmpty(() => DeviceHesProtocolCodeHelper.TryComputeRemoteReadingIdFromDeviceInfo(command.DeviceSerialNumber.IfNullOrEmpty(() => command.TargetExternalId), command.HesProtocolCode));
            return idtlt;
        }

        public static ConfiguraPDRRequest BuildRequestForSingleSending(InternalCommandHesV1 command, ITrnContext context)
        {
            string idtlt = ComputeIDTLT(command);

            Parametro parameter = BuildParametro(command.Service, command.Code, command.Content, context);

            var request = new ConfiguraPDRRequest()
            {
                idtlt = idtlt,
                param = parameter,
                commandDeadline = command.DueDate,
                requestedTicket = command.HesTicket
            };

            return request;
        }

        public static CommandRequestParameter BuildRequestForMultipleSending(InternalCommandHesV1 command, ITrnContext context)
        {
            string idtlt = ComputeIDTLT(command);

            Parametro parameter = BuildParametro(command.Service, command.Code, command.Content, context);

            var request = new CommandRequestParameter()
            {
                idtlt = idtlt,
                parametro = parameter,
                commandDeadline = command.DueDate,
                requestedTicket = command.HesTicket.Value
            };

            return request;
        }

        public static CommandForUnknownDeviceRequest BuildRequest(DeviceCommunicationTestRequestV1 clientRequest, string hesTicket, ITrnContext context)
        {
            Parametro parameter = BuildParametroForCommunicationTest(clientRequest, context);

            var request = new CommandForUnknownDeviceRequest(clientRequest.RemoteReadingId, parameter, null, new Guid(hesTicket));

            return request;
        }

        public static TammHesCommandResponseV1 Map(ConfiguraPDRResponse response, ITrnContext context, DateTime? executionDate = null)
        {
            TammHesCommandResponseV1 trnResponse = null;

            if (response != null)
            {
                trnResponse = new TammHesCommandResponseV1()
                {
                    Raw = response.TrySerializeAsJson(context)
                };

                if (response.ConfiguraPDRResult != null)
                {
                    trnResponse.Ticket = response.ConfiguraPDRResult.TKT;
                    trnResponse.ErrorCode = response.ConfiguraPDRResult.error_code;
                    trnResponse.ErrorDescription = response.ConfiguraPDRResult.error_description;
                    trnResponse.ExecutionDate = executionDate;
                }
            }

            return trnResponse;
        }

        public static TammHesCommandResponseV1 Map(CommandRequestResult response, ITrnContext context, DateTime? executionDate = null)
        {
            TammHesCommandResponseV1 trnResponse = null;

            if (response != null)
            {
                trnResponse = new TammHesCommandResponseV1()
                {
                    Raw = response.TrySerializeAsJson(context),
                    Ticket = response.TKT,
                    ErrorCode = response.error_code,
                    ErrorDescription = response.error_description,
                    ExecutionDate = executionDate,
                };
            }

            return trnResponse;
        }

        public static Parametro BuildParametro(MdmServiceKind service, string commandCode, string commandContent, ITrnContext context)
        {
            switch (service)
            {
                case MdmServiceKind.Electric:
                    return BuildParametroForElectricCommand(commandCode, commandContent, context);

                case MdmServiceKind.Gas:
                    return BuildParametroFoGasCommand(commandCode, commandContent, context);

                default:
                    throw new TrnNotSupportedException($"The application does not support the {service} service for the target HES");
            }
        }        

        private static Parametro BuildParametroForElectricCommand(string commandCode, string commandContent, ITrnContext context)
        {
            Parametro item = null;

            switch (commandCode)
            {
                case MdmCommandCode.OutboundCallingSlotsConfiguration:
                    {
                        var ocsc = commandContent.DeserializeJson<OutboundCallingSlotsConfigurationElectricCommandContentV1>(context);
                        item = GetParametro(TerranovaHesOutboundCallingSlotsConfigurationCommandCode, BuildOutboundCallingSlotsConfigurationCommandValue(ocsc));
                    }
                    break;

                case MdmCommandCode.ClockSynchronization:
                    {
                        item = GetParametro(TerranovaHesClockSynchronizationCommandCode, BuildClockSynchronizationCommandValue());
                    }
                    break;

                case MdmCommandCode.LoadProfilesReading:
                    {
                        var lpr = commandContent.TryDeserializeJson<LoadProfilesReadingElectricCommandContentV1>(context);
                        if (lpr == null || !lpr.Criteria.HasValue || lpr.Criteria == MdmLadProfilesReadingFilterMode.Today)
                            item = GetParametro(TerranovaHesTodayLoadProfilesReadingCommandCode, BuildTodayLoadProfilesReadingCommandValue());
                        else
                            throw new TrnNotSupportedException($"The application does not support the requested command content for the target HES");
                    }
                    break;

                case MdmCommandCode.PartialLoadProfileRecovery:
                    {
                        item = GetParametro(TerranovaHesTodayLoadProfilesReadingCommandCode, BuildTodayLoadProfilesReadingCommandValue());
                    }
                    break;

                case MdmCommandCode.OutboundCall:
                    {
                        item = GetParametro(TerranovaHesOutboundCallCommandCode, BuildOutboundCallCommandValue());
                    }
                    break;

                default:
                    throw new TrnNotSupportedException($"The application does not support the command for the target HES");
            }

            return item;
        }

        private static Parametro BuildParametroFoGasCommand(string commandCode, string commandContent, ITrnContext context)
        {
            Parametro item = null;

            if (commandCode.ToLower().StartsWith("cus_"))
            {
                item = GetParametro(commandCode, commandContent);
            }
            else
            {
                switch (commandCode)
                {
                    case MdmCommandCode.SupplyManagement:
                        SupplyManagmentGasCommandContentV1 smgcc = commandContent.DeserializeJson<SupplyManagmentGasCommandContentV1>(context);
                        item = (GetParametro(TerranovaHesSupplyManagementCommandCode, BuildSupplyManagementCommandValue(smgcc)));
                        break;

                    case MdmCommandCode.PrimaryHesReference:
                        PrimaryHesReferenceGasCommandContentV1 phrgcc = commandContent.DeserializeJson<PrimaryHesReferenceGasCommandContentV1>(context);
                        item = (GetParametro(TerranovaHesPrimayHesReferenceCommandCode, BuildPrimaryHesReference(phrgcc)));
                        break;

                    case MdmCommandCode.SecondaryHesReference:
                        SecondaryHesReferenceGasCommandContentV1 shrgcc = commandContent.DeserializeJson<SecondaryHesReferenceGasCommandContentV1>(context);
                        item = (GetParametro(TerranovaHesSecondaryHesReferenceCommandCode, BuildSecondaryHesReference(shrgcc)));
                        break;

                    case MdmCommandCode.AutoConnect:
                        ConfigurationInBoundGasCommandContentV1 cigcc = commandContent.DeserializeJson<ConfigurationInBoundGasCommandContentV1>(context);
                        item = (GetParametro(TerranovaHesSecondaryHesReferenceCommandCode, BuildAutoConnect(cigcc)));
                        break;

                    case MdmCommandCode.FirmwareUpdate:
                        FirmwareUpdateGasCommandContentExtendedV1 ufcc = commandContent.DeserializeJson<FirmwareUpdateGasCommandContentExtendedV1>(context);
                        item = GetParametro(TerranovaHesFirmwareUpdateCommandCode, BuildUpdateFirmware(ufcc));
                        break;

                    default:
                        throw new TrnNotSupportedException($"The application does not support the command for the target HES");
                }
            }

            return item;
        }

        private static Parametro BuildParametroForCommunicationTest(DeviceCommunicationTestRequestV1 request, ITrnContext context)
        {
            Parametro param = new Parametro()
            {
                Nome = TerranovaHesOutboundCallCommandCode,
                Valore = request.RemoteReadingId + TerranovaHesCommandStringSeparator +
                    request.HesProtocolCode + TerranovaHesCommandStringSeparator +
                    BuildOutboundPolicy(request.Mode) + TerranovaHesCommandStringSeparator +
                    (request.DevicePhoneNumber ?? "") + TerranovaHesCommandStringSeparator +
                    (request.DeviceNetworkAddress ?? "") + TerranovaHesCommandStringSeparator +
                    (request.DeviceSecurityKey ?? "") + TerranovaHesCommandStringSeparator +
                    (request.ApplyDeviceClockSynchronizationStrategy is bool setClock ? (setClock ? TerranovaHesEnableSetClock : TerranovaHesDisableSetClock) : TerranovaHesDisableSetClock) + TerranovaHesCommandStringSeparator +
                    (request.PhysicalAddress ?? "") + TerranovaHesCommandStringSeparator
            };

            return param;
        }

        private static string BuildOutboundPolicy(MdmOutboundCallCommunicationMode? mode)
        {
            if (mode.HasValue)
            {
                switch (mode)
                {
                    case MdmOutboundCallCommunicationMode.GPRS:
                        return TerranovaHesOutboundPolicyGPRS;
                    case MdmOutboundCallCommunicationMode.GSM:
                        return TerranovaHesOutboundPolicyGSM;
                    case MdmOutboundCallCommunicationMode.AccessServer:
                        return TerranovaHesOutboundPolicyAccessServer;
                    default:
                        return null;
                }
            }

            return null;
        }

        private static Parametro GetParametro(string name, string value)
        {
            return new Parametro() { Nome = name, Valore = value };
        }

        public static bool WaitForDeviceOutcome(string commandCode)
        {
            switch (commandCode)
            {
                case MdmCommandCode.OutboundCallingSlotsConfiguration:
                    return false;

                default:
                    return true;
            }
        }

        #region Electric service

        private static string BuildOutboundCallingSlotsConfigurationCommandValue(IOutboundCallingSlotsConfigurationElectricCommandContentV1 content)
        {
            return $"{content.StartTime.Value};{content.EndTime.Value};{content.AttemptCallWindow.Value};{content.InterruptWindow.Value}";
        }

        private static string BuildClockSynchronizationCommandValue()
        {
            return "0";
        }

        private static string BuildTodayLoadProfilesReadingCommandValue()
        {
            return "0";
        }

        private static string BuildOutboundCallCommandValue()
        {
            return "X";
        }

        #endregion

        #region Gas service
        private static string BuildSupplyManagementCommandValue(SupplyManagmentGasCommandContentV1 spmgcc)
        {
            StringBuilder cmd = new StringBuilder();
            cmd.Append(MapSupplyManagementTypeCommand(spmgcc.TypeCommand.Value));
            cmd.Append(";");
            cmd.Append(MapSupplyManagementReason(spmgcc.Reason ?? MdmCommandReasonKind.NotDefined));
            cmd.Append(";");
            cmd.Append(spmgcc.From.ToString("yyyyMMddHHmm"));
            cmd.Append(";");
            cmd.Append(spmgcc.To.ToString("yyyyMMddHHmm"));
            cmd.Append(";");
            cmd.Append(spmgcc.CloseBillingPeriod.ToString());
            cmd.Append(";");
            cmd.Append(spmgcc.Password);
            return cmd.ToString();
        }

        private static string MapSupplyManagementTypeCommand(MdmCommandActionKind kind)
        {
            switch (kind)
            {
                case MdmCommandActionKind.CloseCommand:
                    return "CC";
                case MdmCommandActionKind.EnableReopen:
                    return "AR";
                case MdmCommandActionKind.EnablePassReopen:
                    return "ARP";
                case MdmCommandActionKind.CloseReopenWithPass:
                    return "CAP";
                default:
                    throw new TrnNotSupportedException($"Action kind {kind} for Supply Management command not supported");
            }
        }

        private static string MapSupplyManagementReason(MdmCommandReasonKind reason)
        {
            switch (reason)
            {
                case MdmCommandReasonKind.NotDefined:
                    return "ND";
                case MdmCommandReasonKind.Switch:
                    return "CU";
                case MdmCommandReasonKind.Safety:
                    return "SI";
                case MdmCommandReasonKind.Termination:
                    return "GF";
                case MdmCommandReasonKind.Laches:
                    return "MO";
                default:
                    throw new TrnNotSupportedException($"Reason {reason} for Supply Management command not supported");
            }
        }

        private static string BuildPrimaryHesReference(PrimaryHesReferenceGasCommandContentV1 phrgcc)
        {
            StringBuilder cmd = new StringBuilder();
            cmd.Append(MapHesReferenceTypeCall(phrgcc.TypeCall.Value));
            cmd.Append(";");
            switch (phrgcc.TypeCall.Value)
            {
                case MdmCommandCallKind.TCP:
                case MdmCommandCallKind.UDP:
                    cmd.Append(phrgcc.Ip);
                    cmd.Append(";");
                    cmd.Append(phrgcc.Port);
                    break;
                case MdmCommandCallKind.SMS:
                    cmd.Append(phrgcc.Telephone);
                    break;
            }

            return cmd.ToString();
        }

        private static string BuildSecondaryHesReference(SecondaryHesReferenceGasCommandContentV1 shrgcc)
        {
            StringBuilder cmd = new StringBuilder();
            cmd.Append(MapHesReferenceTypeCall(shrgcc.TypeCall.Value));
            cmd.Append(";");
            switch (shrgcc.TypeCall.Value)
            {
                case MdmCommandCallKind.TCP:
                case MdmCommandCallKind.UDP:
                    cmd.Append(shrgcc.Ip);
                    cmd.Append(";");
                    cmd.Append(shrgcc.Port);
                    break;
                case MdmCommandCallKind.SMS:
                    cmd.Append(shrgcc.Telephone);
                    break;
            }

            return cmd.ToString();
        }

        private static string MapHesReferenceTypeCall(MdmCommandCallKind kind)
        {
            switch (kind)
            {
                case MdmCommandCallKind.TCP:
                    return "GPRS";
                case MdmCommandCallKind.SMS:
                    return "SMS";
                case MdmCommandCallKind.UDP:
                    return "UDP";
                default:
                    throw new TrnNotSupportedException($"Call kind {kind} for Hes Reference command not supported");
            }
        }

        private static string BuildAutoConnect(ConfigurationInBoundGasCommandContentV1 cigcc)
        {
            StringBuilder cmd = new StringBuilder();
            foreach (ConfigurationInBoundGasCommandElementV1 window in cigcc.Windows)
            {
                cmd.Append(MapWindowType(window.Random));
                cmd.Append(";");
                cmd.Append(window.Duration);
                cmd.Append(";");
                cmd.Append("AAAA");
                cmd.Append(";");
                cmd.Append("MM");
                cmd.Append(";");
                cmd.Append(window.Day);
                cmd.Append(";");
                cmd.Append(window.Time.Split(':')[0]);
                cmd.Append(";");
                cmd.Append(window.Time.Split(':')[1]);
                cmd.Append(";");
                cmd.Append(window.Random);
                cmd.Append("-");
            }

            cmd.Remove(cmd.Length - 1, 1);

            return cmd.ToString();
        }

        private static string BuildUpdateFirmware(FirmwareUpdateGasCommandContentExtendedV1 ufcc)
        {

            string cmd = $"{ufcc.ContentId};{ufcc.ActivationDate.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}";
            return cmd;
        }

        private static string MapWindowType(int random)
        {
            return random > 0 ? "R" : "F";
        }

        #endregion

        
        public static CommandFailureInfoV1 MapCommandFailureInfo(TammHesCommandResponseV1 response)
        {
            string errorMessage = new string[] { $"{response.ErrorCode}", response.ErrorDescription }.SafeJoinNoNulls(TrnSeparators.ValuesSeparator);
            string errorCode = TammHesCommandResponseHelper.MapHesErrorCodeToMdmCommandErrorCode(response.ErrorCode);

            var failureInfo = new CommandFailureInfoV1() { Code = errorCode, Message = errorMessage };
            return failureInfo;
        }
    }
}
