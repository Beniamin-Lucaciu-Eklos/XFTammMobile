using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.App;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using BLResources = TammMobile.Resources.BL.Resources;

namespace TammMobile.Core.Services.Configuration
{
    [Flags]
    public enum ConfigurationCheckModes
    {
        WebServiceAddress = 0x1,
        InitialConfiguration = 0x2,
        TSMActivationValidity = 0x8,
        TSMOnlineActivationValidity = 0x10
    }

    public enum ConfigurationCheckStatus
    {
        MissingWebService,
        MissingConfiguration,
        ConfigurationDone,
    }

    public class ConfigurationCheckResult
    {
        public ConfigurationCheckResult(ConfigurationCheckStatus status)
        {
            Status = status;
        }

        public static ConfigurationCheckResult AsDone() => new ConfigurationCheckResult(ConfigurationCheckStatus.ConfigurationDone);

        public ConfigurationCheckStatus Status { get; set; }
        public string ErrorMessage { get; set; }
    }

    //TMBL App Configuration Checker
    public class ConfigurationChecker
    {
        private readonly IConfigurationUnitOfWork _uow;
        private readonly ITMAppOptionsService _settings;

        public ConfigurationChecker(ITMAppOptionsService settings, IConfigurationUnitOfWork uow)
        {
            _settings = settings;
            _uow = uow;
        }

        public async Task<ConfigurationCheckResult> DoItAsync(ConfigurationCheckModes mode, CancellationToken cancellationToken)
        {
            ConfigurationCheckResult result = new ConfigurationCheckResult(ConfigurationCheckStatus.ConfigurationDone);

            try
            {
                using (_uow.HoldConnection())
                {
                    HashSet<string> messages = new HashSet<string>();
                    Action<ConfigurationCheckStatus> setResultIfNeeded = newStatus =>
                                        result.Status = result.Status == ConfigurationCheckStatus.ConfigurationDone
                                                        ? newStatus
                                                        : result.Status;

                    if (mode.HasFlag(ConfigurationCheckModes.WebServiceAddress) && !CheckWebServiceAddress(messages))
                    {
                        result.Status = ConfigurationCheckStatus.MissingWebService;
                    }

                    if (mode.HasFlag(ConfigurationCheckModes.InitialConfiguration))
                    {
                        if (!CheckEipMode(messages))
                            setResultIfNeeded(ConfigurationCheckStatus.MissingConfiguration);

                        if (!CheckWfmId(messages))
                            setResultIfNeeded(ConfigurationCheckStatus.MissingConfiguration);

                        if (!CheckLastSynchronizationTimestamp(messages))
                            setResultIfNeeded(ConfigurationCheckStatus.MissingConfiguration);
                    }

                    if (mode.HasFlag(ConfigurationCheckModes.InitialConfiguration)
                        || mode.HasFlag(ConfigurationCheckModes.TSMActivationValidity))
                    {
                        var isTsmActivationValid = await CheckTSMActivationValidityAndSyncLocalAsync(messages, cancellationToken).ConfigureAwait(false);
                        if (!isTsmActivationValid)
                            setResultIfNeeded(ConfigurationCheckStatus.MissingConfiguration);
                    }

                    if (mode.HasFlag(ConfigurationCheckModes.TSMOnlineActivationValidity)
                        && result.Status != ConfigurationCheckStatus.MissingWebService)
                    {
                        var onlineLicenseIsValid = await CheckTSMOnlineActivationValidityAndSyncLocalAsync(messages, cancellationToken).ConfigureAwait(false);

                        if (!onlineLicenseIsValid)
                        {
                            setResultIfNeeded(ConfigurationCheckStatus.MissingConfiguration);
                        }
                    }

                    result.ErrorMessage = BuildFullErrorMessage(messages);
                }
            }
            catch (Exception ex)
            {
                result.Status = ConfigurationCheckStatus.MissingConfiguration;
                result.ErrorMessage = ex.Message;
                //intentionally not rethrown
                _uow.Logger.WriteError(ex);
            }

            return result;
        }

        private static bool CheckWebServiceAddress(string uriString)
        {
            bool isValid = true;

            try
            {
                Uri uriWS = new Uri(uriString);
            }
            catch
            {
                isValid = false;
            }

            return isValid;
        }

        private bool CheckWebServiceAddress(HashSet<string> messages)
        {
            bool isValid = CheckWebServiceAddress(_settings.WebServerAddress);

            if (!isValid)
                messages.Add(BLResources.General_MessageAMMServiceAddressMandatory);

            return isValid;
        }

        private bool CheckWfmId(HashSet<string> messages)
        {
            bool isValid = true;

            if (_settings.WfmId.IsNullOrWhiteSpace())
            {
                isValid = false;
                messages.Add("General_MessageMissingWfmId".GetClientResource());
            }

            return isValid;
        }

        private bool CheckEipMode(HashSet<string> messages)
        {
            bool isValid = true;

            if (_settings.EipMode.IsNullOrWhiteSpace())
            {
                isValid = false;
                messages.Add("General_MessageMissingEipMode".GetClientResource());
            }

            return isValid;
        }

        private bool CheckLastSynchronizationTimestamp(HashSet<string> messages)
        {
            bool isValid = true;

            if (!_settings.LastSynchronizationTimestamp.HasValue)
            {
                isValid = false;
                messages.Add("General_MessageMissingSynchronization".GetClientResource());
            }

            return isValid;
        }

        private async Task<bool> CheckTSMActivationValidityAndSyncLocalAsync(HashSet<string> messages, CancellationToken cancellationToken)
        {
            bool isValid = await _uow.CheckTSMActivationValidityAndSyncLocalAsync(cancellationToken).ConfigureAwait(false);

            if (!isValid)
            {
                messages.Add("WARNINGLicenseExceptionMessage".GetClientResource());
            }

            return isValid;
        }

        private async Task<bool> CheckTSMOnlineActivationValidityAndSyncLocalAsync(HashSet<string> messages, CancellationToken cancellationToken)
        {
            bool isValid = await _uow.CheckTSMOnlineActivationValidityAndSyncLocalAsync(cancellationToken).ConfigureAwait(false);

            if (!isValid)
                messages.Add("WARNINGLicenseExceptionMessage".GetClientResource());

            return isValid;
        }

        private static string BuildFullErrorMessage(HashSet<string> messages)
        {
            StringBuilder sbErrorMessages = new StringBuilder();

            if (messages.Count > 0)
            {
                string header = $"{BLResources.MessageConfigurationFieldsMandatory}{messages.If(messages?.Count > 1, () => ":", () => string.Empty)}";
                sbErrorMessages.AppendLine(header);

                Func<string, string> getLine = new Func<string, string>(msg => messages.Count > 1 ? "- " + msg : msg);
                foreach (string message in messages)
                {
                    sbErrorMessages.AppendLine(getLine(message));
                }
            }

            return sbErrorMessages.ToString();
        }
    }
}