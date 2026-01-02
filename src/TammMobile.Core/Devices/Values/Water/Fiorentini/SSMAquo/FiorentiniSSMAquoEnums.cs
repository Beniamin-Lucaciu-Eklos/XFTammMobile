namespace TammMobile.Core.Devices.Values.Water.Fiorentini.SSMAquo
{
    public enum FiorentiniSsmAquoEventKind
    {
        Leak = 0,
        Burst = 1,
        Overflow = 2,
        InverseFlux = 3,
        Tamper = 4,
        ReverseFlow = 5,
        LowBattery = 6,
        MbComm = 7,
        IceError = 8,
        NoWaterError = 9,
        Unknown = 10
    }

    public enum FiorentiniSsmAquoValveStatus
    {
        Undefined = 0,
        Close = 1,
        Open = 2,
        ErrOpening = 3,
        ErrClosing = 4,
        ErrOpeningBlock = 5,
        ErrClosingBlock = 6,
        ErrOpenedBlock = 7,
        ErrClosedBlock = 8,
        ErrReopen = 9,
        Operating = 10
    }
}
