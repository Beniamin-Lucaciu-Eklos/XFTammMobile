using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions.App;

namespace SACObjects.Abstractions;

public interface ISacAppOptionsService : ITrnAppOptionsService
{
    bool IsMobileEnvironment { get; }

    int? MaxSerializableItems { get; }

    bool HideDisturbedValidationLandis { get; }

    bool HideFlowValidation { get; }

    bool HideInternalErrorValidation { get; }

    bool HideGenericErrorValidation { get; }

    bool HideClockValidation { get; }

    string FiorentiniAquosValveTiming { get; }

    int NBIoTCommandResponseTimeout { get; }

    int? DelayForSwitchLandis { get; }

    bool MetersitHourlyProfile { get; }

    ushort? MetersitMaxDaysNumberPerRequest { get; }

    int? ReceiveTimeout { get; }

    int? SendingAttempts { get; }

    int? MaxBlocksDownloadSession { get; }

    double? MaxConnectionLengthInSeconds { get; }

    int? IEC62056MaxRetry { get; }

    int? CtzRatTimer { get; }

    bool Prepaid { get; }

    bool UseRedisForDtmCache { get; }
}

public class SacAppOptionsService : TrnAppOptionsService<SacAppOptions>, ISacAppOptionsService
{
    public SacAppOptionsService(IOptionsMonitor<SacAppOptions> options)
        : base(options)
    {
    }

    public bool IsMobileEnvironment => Options.IsMobileEnvironment;

    public int? MaxSerializableItems => Options.MaxSerializableItems;

    public bool HideDisturbedValidationLandis => Options.HideDisturbedValidationLandis;

    public bool HideFlowValidation => Options.HideFlowValidation;

    public bool HideInternalErrorValidation => Options.HideInternalErrorValidation;

    public bool HideGenericErrorValidation => Options.HideGenericErrorValidation;

    public bool HideClockValidation => Options.HideClockValidation;

    public string FiorentiniAquosValveTiming => Options.FiorentiniAquosValveTiming;

    public int NBIoTCommandResponseTimeout => Options.NbIoTCommandResponseTimeout;

    public int? DelayForSwitchLandis => Options.DelayForSwitchLandis;

    public bool MetersitHourlyProfile => Options.MetersitHourlyProfile;

    public ushort? MetersitMaxDaysNumberPerRequest => Options.MetersitMaxDaysNumberPerRequest;

    public int? ReceiveTimeout => Options.ReceiveTimeout;

    public int? SendingAttempts => Options.SendingAttempts;

    public int? MaxBlocksDownloadSession => Options.MaxBlocksDownloadSession;

    public double? MaxConnectionLengthInSeconds => Options.MaxConnectionLengthInSeconds;

    public int? IEC62056MaxRetry => Options.IEC62056MaxRetry;

    public int? CtzRatTimer => Options.CtzRatTimer;

    public bool Prepaid => Options.Prepaid;
    public bool UseRedisForDtmCache => Options.UseRedisForDtmCache;
}
