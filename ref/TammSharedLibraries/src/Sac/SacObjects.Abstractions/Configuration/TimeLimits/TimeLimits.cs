namespace SACObjects.Abstractions.Configuration.TimeLimits;

public class TimeLimits
{
    internal TimeLimits Acquire(TimeLimitsElement other)
    {
        if (other is not null)
        {
            Disco = other.Disco;
            Id = other.Id;
            LowerLimitOfMinutes = other.LowerLimitOfMinutes;
            Type = other.Type;
            UpperLimitOfMinutes = other.UpperLimitOfMinutes;
        }

        return this;
    }

    public string Disco { get; set; }

    public string Id { get; set; }

    public int LowerLimitOfMinutes { get; set; }

    public string Type { get; set; }

    public int UpperLimitOfMinutes { get; set; }
}
