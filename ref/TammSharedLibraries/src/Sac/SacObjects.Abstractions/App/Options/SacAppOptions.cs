using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace SACObjects.Abstractions;

[ExcludeFromCodeCoverage]
public class SacAppOptions : TrnAppOptions,
                                ITrnAcquireService<SacAppOptions>,
                                ITrnCloneService<SacAppOptions>
{
    public SacAppOptions Acquire(SacAppOptions other)
    {
        if (other is not null && other != this)
        {
            base.Acquire(other);

            IsMobileEnvironment = other.IsMobileEnvironment;
            MaxSerializableItems = other.MaxSerializableItems;

            HideDisturbedValidationLandis = other.HideDisturbedValidationLandis;
            HideFlowValidation = other.HideFlowValidation;
            HideInternalErrorValidation = other.HideInternalErrorValidation;
            HideGenericErrorValidation = other.HideGenericErrorValidation;
            HideClockValidation = other.HideClockValidation;

            FiorentiniAquosValveTiming = other.FiorentiniAquosValveTiming;
            NbIoTCommandResponseTimeout = other.NbIoTCommandResponseTimeout;
            DelayForSwitchLandis = other.DelayForSwitchLandis;
            MetersitHourlyProfile = other.MetersitHourlyProfile;
            MetersitMaxDaysNumberPerRequest = other.MetersitMaxDaysNumberPerRequest;
            CtzRatTimer = other.CtzRatTimer;
            ReceiveTimeout = other.ReceiveTimeout;
            SendingAttempts = other.SendingAttempts;
            MaxBlocksDownloadSession = other.MaxBlocksDownloadSession;
            MaxConnectionLengthInSeconds = other.MaxConnectionLengthInSeconds;
            IEC62056MaxRetry = other.IEC62056MaxRetry;

            Prepaid = other.Prepaid;
            UseRedisForDtmCache = other.UseRedisForDtmCache;
        }

        return this;
    }

    public new SacAppOptions Clone()
    {
        return new SacAppOptions().Acquire(this);
    }

    public const string SectionKey = "AppSettings";

    public const string ApplicationName = "SharedSAC";

    public bool IsMobileEnvironment { get; set; }

    public int? MaxSerializableItems { get; set; }

    public bool HideDisturbedValidationLandis { get; set; }

    public bool HideFlowValidation { get; set; }

    public bool HideInternalErrorValidation { get; set; }

    public bool HideGenericErrorValidation { get; set; }

    public bool HideClockValidation { get; set; }

    public string FiorentiniAquosValveTiming { get; set; }

    public int NbIoTCommandResponseTimeout { get; set; }

    public int? DelayForSwitchLandis { get; set; }

    public bool MetersitHourlyProfile { get; set; }

    public ushort? MetersitMaxDaysNumberPerRequest { get; set; }

    public int? ReceiveTimeout { get; set; }

    public ushort? SendingAttempts { get; set; }

    public int? MaxBlocksDownloadSession { get; set; }

    public double? MaxConnectionLengthInSeconds { get; set; }

    public int? IEC62056MaxRetry { get; set; }

    public int? CtzRatTimer { get; set; }

    public bool Prepaid { get; set; }

    public bool UseRedisForDtmCache { get; set; }
}