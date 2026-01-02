using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public enum DeviceReadingValidity
    {
        [DBValue("O")]
        Ok,
        [DBValue("I")]
        Invalido,
        [DBValue("R")]
        OutOfRange,
        [DBValue("N")]
        Null,
        [DBValue("S")]
        SkipSavingForBug
    }

    public enum DeviceReadingSamplingKind
    {
        [DBValue("I")]
        Instantaneous,
        [DBValue("M")]
        Monthly,
        [DBValue("D")]
        Daily,
        [DBValue("H")]
        Hourly,
        [DBValue("Q")]
        QHourly,
        [DBValue("O")]
        Other
    }

    public enum DeviceReadingRepresentation
    {
        [DBValue("I")]
        Index,
        [DBValue("D")]
        Delta,
        [DBValue("M")]
        Demand,
        [DBValue("X")]
        Max
    }

    public enum DeviceReadingTariff
    {
        [DBValue("A")]
        All,
        [DBValue("1")]
        T1,
        [DBValue("2")]
        T2,
        [DBValue("3")]
        T3,
        [DBValue("4")]
        T4,
        [DBValue("5")]
        T5,
        [DBValue("6")]
        T6,
    }

    public enum DeviceReadingKind
    {
        [DBValue("ActEnImp")]
        ActiveEnergyImport,
        [DBValue("ActEnExp")]
        ActiveEnergyExport,
        [DBValue("ReaEnQI")]
        ReactiveEnergyQI,
        [DBValue("ReaEnQII")]
        ReactiveEnergyQII,
        [DBValue("ReaEnQIII")]
        ReactiveEnergyQIII,
        [DBValue("ReaEnQIV")]
        ReactiveEnergyQIV,
        ApparentEnergyImport,
        ApparentEnergyExport,
        ReactiveEnergyImport,
        ReactiveEnergyExport,
        ReactiveEnergyInductive,
        ReactiveEnergyCapacitive,
        PhaseVoltage,
        LineToLineVoltage,
        Current,
        ActivePower,
        ReactivePower,
        ApparentPower,
        Frequency,
        PhaseAngle,
        PowerFactor,
        THDV,
        THDI,
        ActivePowerImport,
        ActivePowerExport,
        ReactivePowerImport,
        ReactivePowerExport,
        ReactivePowerInductive,
        ReactivePowerCapacitive,
        ReactivePowerQI,
        ReactivePowerQII,
        ReactivePowerQIII,
        ReactivePowerQIV,
        ApparentPowerImport,
        ApparentPowerExport,
    }

    public enum DeviceEventRaiseKind
    {
        [DBValue("I")]
        Instant,
        [DBValue("S")]
        Start,
        [DBValue("E")]
        End
    }

    public enum DeviceEventKind
    {
        [DBValue("E")]
        Standard,
        [DBValue("T")]
        PowerContract,
        [DBValue("W")]
        Firmware,
        [DBValue("Y")]
        Synchronization,
        [DBValue("C")]
        Configuration,
        [DBValue("S")]
        DisconnectControl,
        [DBValue("F")]
        PowerFailures,
        [DBValue("Q")]
        QualityOfService,
        [DBValue("D")]
        Fraud,
        [DBValue("G")]
        DemandManagement,
        [DBValue("O")]
        Common,
        [DBValue("M")]
        Metrologic,
    }

    public enum DeviceEventAdditionalInfoKind
    {
        [DBValue("001")]
        CurrentlyApparentPowerThreshold,
        [DBValue("002")]
        PreviousValveOutputState,
        [DBValue("003")]
        PreviousValveControlState,
        [DBValue("004")]
        CurrentValveOutputState,
        [DBValue("005")]
        CurrentValveControlState,
        [DBValue("006")]
        CurrentlyActivePowerThreshold,
        [DBValue("007")]
        StartTimestamp,
        [DBValue("008")]
        MetrologicalFirmwareVersion,
        [DBValue("009")]
        NonMetrologicalFirmwareVersion,
        [DBValue("010")]
        FormerClock,
        [DBValue("011")]
        NewClock
    }
}