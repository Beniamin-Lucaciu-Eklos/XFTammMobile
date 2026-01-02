namespace TammMobile.Comm.Enel.SMPR
{
    public enum SMPRResultCode
    {
        Unknown = -99999,
        OK = 0,
        CESerialNumberIsDifferentThanExpected = -500,
        ErrorDuringCEProgramming = -400,
        InterruptionDuringCEProgramming = -320,
        CommunicationWithTheProbeFailed = -131,
        CommunicationWithTheCEFailed = -130,
        TheRequestedFlowIsNonExistentOrUnmanaged = -102,
        BatteryAboutToDieThresholdMin5Percent = -220,
        K2AbsentOrIncorrect = -103,
        ErrorSendingDataToCallingApp = -1,
        OperationInterruptedByTheUser = -100,
        WrongParameter = -211,
        ErrorInDetectingKapiAndKasiValues = -303,
        ConsumptionRegisterNotCongruentWithHistoricalData = -202,
        NumberOfPowerReadingsNotSufficient = -209,
        TheTypeOfCEIsNotCompatibleWithThatExpected = -350,
        TemporaryErrorWhenReadingCE = -998,
        AuthenticationErrorOrEmptyOrInvalidToken = -997,
        TryingToInstallLockedMeter = -213,
        AuthenticationToTheMeterFailed = -219,
        ErrorInTheReceivedSocketSelection = -230,
        NetworkVoltageError = -231,
        PowersNotCompliantToTheCurrentDeviceConfiguration = -351,
        MeterOpticalPortConnectionActive = -210,
    }
}
