using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Ctr.Types
{
    public enum TipoTable
    {
        TableDE0,
        TableDEC,
        TableDECF,
        TableDECF1,
        TableDECF2,
        TableDatiFatt,
        TableDatiFattMassMarket,
        TableDatiFattElettrico
    }

    public enum CommandName
    {
        SetValue,
        ExecuteFunction,
        Download,
        PreDownload,
        PostDownload,
        Raw
    }

    public enum Costruttore
    {
        ItronCorus,
        ItronSmartCompact,
        ItronEcora,
        ItronGallus,
        CplEcor,
        CplEg,
        TecnosystemPitagora,
        ElgasPicoelcor,
        ElsterMTU155,
        ElsterThemis,
        ElsterEK280,
        MetrixMX3000,
        DeDIMPFC,
        FimiGasUnigas300,
        FiorentiniExplorer,
        FiorentiniHM,
        TecnosystemEcocubo,
        FiorentiniFio,
        FiorentiniFio2,
        FAST,
        IGS,
        AIMAG,
        METERSIT,
        METERSIT169,
        LANDISGYR,
        SENECA,
        SACOFGAS,
        SIEMENS,
        ELCON,
        WEBDYN,
        WebdynGW,
        ISKRA,
        GASNATURAL,
        FlonidanUniflo,
        CabinoFio,
        SamgasRseGsm,
        SamgasRse169,
        Pafal,
        MeterItaliaF4,
        FiorentiniDL,
        ALFACENTAURI,
        TerranovaGW,
        TerranovaNms,          //Non visibile a MDM
        YULONGDA,
        XEXUN,
        FiorentiniMiniDL,
        EdmiPp4,
        TelereadingGW,
        DigicomGW,
        OlivettiGW,
        EdmiGW,
        UrmetGW,
        AemGsm,
        Aem169,
        DresserGsm,
        FiorentiniFloweb,
        MeterItaliaF4169,
        Edmi169,
        FiorentiniSmartLogDL,
        TecnosystemNext,
    }

    public enum MeterDiag
    {
        LowBattery,
        RegistroEventi90,
        AllarmeGenerico,
        NoConnessioneConvertitore,
        RegistroEventiPieno,
        DisallineamentoClock,
        AllarmeHardware,
        TemperaturaFuoriRange,
        PressioneFuoriRange,      //Downstream
        PressioneUpstreamFuoriRange,
        PortataContatoreFuoriLimite,
        ErroreValvolaInChiusura,
        ErroreValvolaInApertura,
        ErroreValvolaBloccata,
        StatoNonPrevisto,
        AllarmeNonGestito,
        ErroreAttuazione,
        FlussoInverso,
        PerditaRilevata,
        ErroreComunicazione,
        GuastoAlimentazione,
    }

    public enum NTForcingType
    {
        Dismiss,
        Enroll,
        LaidOff,
        Orphan,
    }

    public enum StatoComando
    {
        Ko,
        Ok,
        Pendente,
        Annullato,
        Timeout,
        InEsecuzione,
        Waiting         //Un terzo attore lo ha preso in carico (NM per SAC, CONC per NM)
    }

    public enum FSAType
    {
        Enrolled,
        Visible,
        BlackListed
    }

    public enum CommunicationResult
    {
        OK,
        OkWarningPDR,
        OkNoData,
        WrongPDR,
        WrongStrategy,
        WrongTelNum,
        InvalidPacket,
        WrongCPA,
        MissingKeys,
        TimeoutExpired,
        TemporaryFailure,
        WrongPassword
    }

    public enum CTRCommunicationMode
    {
        Primary,
        Backup,
        DataRequest,
        Asynchronous,
        RealTime,
        Alarm,
    }
}