namespace TammMobile.Comm.Dlms.Types.General
{
    public enum DLMSPP3Status
    {
        NotRegistered = 0,
        RegisteredHomeNetwork = 1,
        SearchingNewOperator = 2,
        RegistrationDenied = 3,
        Unknown = 4,
        RegisteredRoaming = 5
    }

    public enum DLMSPP3SamgasNBIoTCustomStatus
    {
        Undefined = 0x0,
        FrameTransmissionStarted = 0x40,
        TransmissionSessionCompletedAndPSMActive = 0xD0,
        TransmissionSessionCompletedAndPSMInactive = 0xD1,

        //64(0x40) = “Tentativo di invio trama eseguito” / “Frame transmission started ” : questo valore di stato è da considerarsi temporaneo, legato al timeout massimo di sessione (session_max_duration) che viene impostato di default nei contatori a 120’’, se scade il timeout e questo stato rimane finale, non vi è sicurezza che la trama abbia raggiunto la rete; nel caso in cui la modalità PSM fosse disabilitata nel contatore, e solo in questo caso, il valore “64” può anche essere indice di chiamata completata con successo ma sempre al termine del periodo max di sessione (non esiste altro modo per capire che il modem ha terminato la comunicazione);
        //208(0xD0) = “Sessione di trasmissione completata e PSM attivo” / “Transmission session completed and PSM active” : questo è un esito di successo completo;
        //209(0xD0) = “Trasmissione completata ma PSM non attivo” / “Transmission session completed but PSM inactive”: questo è un esito di successo parziale in quanto la trama è stata consegnata alla rete, ma il modem non ha ricevuto conferma che il proprio indirizzo IP resti registrato come richiesto dalla modalità PSM della tecnologia NB-IoT.
    }

    public enum DLMSSamgasGSMDiagnosticCustomStatus
    {
        ModemStartUp = 0x0,
        ErrorOfAccessCommunicationModule = 0x20,
        FrameTransmissionStarted = 0x40,
        ErrorCommunicationModuleConfiguration = 0x50,
        WrongSIMPIN = 0xA0,
        NBIoTNetworkAttached = 0xC0,
        TransmissionSessionCompletedAndPSMActive = 0xD0,
        TransmissionSessionCompletedAndPSMInactive = 0xD1,
        CommunicationAttemptDenied = 0xD2,
        TransmissionSessionCompletedAndPDPContextLoss = 0xD3,
    }

    //public enum DLMSPP3FiorentiniSSMIcon250LTEStatus
    //{
    //    StatusIdle = 0x0,
    //    ErrorOfNoModemNoResponse = 0x10,
    //    ErrorInModemResponse = 0x20,
    //    StatusLowCSQIntensity = 0x30,
    //    StatusCallToTheNetworkSuccessfully = 0x40,
    //    ErrorInNetworkConnessionOpen = 0x50,
    //    ErrorInClientConnesionOpen = 0x60,
    //    ErrorInNetworkReleaseAss = 0x70,
    //    ErrorInConnessionConfiguration = 0x80,
    //    ErrorSIMNotDetected = 0x90,
    //    ErrorWrongSIMPIN = 0xA0,
    //    ErrorWrongCCID = 0xB0,
    //    StatusNBIoTNetworkAttachedInProgress = 0xC0,
    //    TransmissionSessionCompletedAndPSMActive = 0xD0,
    //    TransmissionSessionCompletedAndPSMInactive = 0xD1,
    //}

    public enum DLMSPP3FiorentiniNBioTStatus
    {      
        ModemStartUp = 0x0,
        Nd1 = 0x10,
        ErrorOfAccessCommunicationModule = 0x20,
        Nd2 = 0x30,
        FramePushTransmission = 0x40,
        NoNetworkConnection = 0x50,
        Nd3 = 0x60,
        Nd4 = 0x70,
        Nd5 = 0x80,
        Nd6 = 0x90,
        WrongSIMPIN = 0xA0,
        NBIoTNetworkAttached = 0xC0,
        TransmissionSessionCompletedAndPSMActive = 0xD0,
        TransmissionSessionCompletedAndPSMInactive = 0xD1,
        CommunicationAttemptDenied = 0xD2,
        TransmissionSessionCompletedAndPDPContextLoss = 0xD3,
    }
}