namespace SACObjects.Communications.Protocols
{
    public enum SRDestination
    {
        Reading = 'R',
        Trace = 'T',
        Event = 'E'
    };

    public enum Sigilli : byte
    {
        ActivateAll = 0,
        EventRegisterReset = 1,
        FactoryConfigReset = 2,
        DefaultConfigReset = 3,
        StateChange = 4,
        Reserved5 = 5,
        Reserved6 = 6,
        Reserved7 = 7,
        Reserved8 = 8,
        VolumeConversionParamsChange = 9,
        AnalysisParamsChange = 10,
        SoftwareDownload = 11,
        ResetPasswordToDefault = 12,
        Available13 = 13,
        Reserved14 = 14,
        SetAllToDefault = 15
    }
}
