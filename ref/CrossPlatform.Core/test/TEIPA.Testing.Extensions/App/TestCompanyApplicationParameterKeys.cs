namespace Terranova.CrossPlatform.Core.TEIPA.Testing.Extensions.Tests;

/// <summary>
/// Application parameters that are configured for each company
/// </summary>
public class TestCompanyApplicationParameterKeys
{
    public const string RetiAmmExternalIDN = "RETIAMM_IDNEXT";
}

/// <summary>
/// Application parameters that are configured independently from companies
/// </summary>
public class AMDMCGlobalApplicationParameterKeys
{
    public const string TraceSettings = "TRACES";
    public const string OpenTelemetrySettings = "METRICS";
}
