namespace TammMobile.Core.App;

public enum AppToAppExecutionResult
{
    Inapplicable = -999999999,
    Executed = -1,
    Canceled = 0,
    UnexpectedErrorInTheApplication = -100,
    UnknownIntegrationCode = -101,
    AbsentWorkForceApplicationIntegrationModule = -102,
    AbsentTAMMMobileLicense = -103,
    WrongCredentials = -104,
    AbsentOrMalformedWorkOrder = -105,
    ActivityCodeToBeExecutedIncompatibleWithTheIntervention = -106,
    WorkOrderIncompatibleWithActiveModules = -107,
    ApplicationNotConfigured = -108,
    UnauthorizedProfile = -109
}