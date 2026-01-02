using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes
{
    [ExcludeFromCodeCoverage]
    public class HesDeviceMainInfoV1
    {
        public string Disco { get; set; }
        public string OldRemoteReadingId { get; set; }
        public string RemoteReadingId { get; set; }
        public DateTime ActivationDate { get; set; }
        public DateTime? RemovalDate { get; set; }
        public string OldHesProtocolCode { get; set; }
        public string HesProtocolCode { get; set; }
        public string PrimaryPhoneNumber { get; set; }
        public string SecondaryPhoneNumber { get; set; }
        public int TimeZone { get; set; }
        public string IpAddress { get; set; }
        public int? EndOfConventionalMetrologicalDayHour { get; set; }
        public MdmCommunicationModeForElectricDevices? CommunicationModeForElectricDevices { get; set; }
        public bool DisableClockSynchronization { get; set; }
        public int? PhysicalAddress { get; set; }
        public TrnDaylightSavingTime DaylightSavingTime { get; set; }
        public string OldSerialNumber { get; set; }
        public string SerialNumber { get; set; }

        public HesDeviceMainInfoV1()
        {

        }

        public HesDeviceMainInfoV1(HesDeviceMainInfoV1 deviceInfo)
        {
            Disco = deviceInfo.Disco;
            OldRemoteReadingId = deviceInfo.OldRemoteReadingId;
            RemoteReadingId = deviceInfo.RemoteReadingId;
            ActivationDate = deviceInfo.ActivationDate;
            OldHesProtocolCode = deviceInfo.OldHesProtocolCode;
            HesProtocolCode = deviceInfo.HesProtocolCode;
            PrimaryPhoneNumber = deviceInfo.PrimaryPhoneNumber;
            SecondaryPhoneNumber = deviceInfo.SecondaryPhoneNumber;
            TimeZone = deviceInfo.TimeZone;
            IpAddress = deviceInfo.IpAddress;
            EndOfConventionalMetrologicalDayHour = deviceInfo.EndOfConventionalMetrologicalDayHour;
            CommunicationModeForElectricDevices = deviceInfo.CommunicationModeForElectricDevices;
            RemovalDate = deviceInfo.RemovalDate;
            DisableClockSynchronization = deviceInfo.DisableClockSynchronization;
            PhysicalAddress = deviceInfo.PhysicalAddress;
            DaylightSavingTime = deviceInfo.DaylightSavingTime;
            OldSerialNumber = deviceInfo.OldSerialNumber;
            SerialNumber = deviceInfo.SerialNumber;
        }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(OldRemoteReadingId), OldRemoteReadingId)
                .Add(nameof(RemoteReadingId), RemoteReadingId)
                .Add(nameof(OldHesProtocolCode), OldHesProtocolCode)
                .Add(nameof(HesProtocolCode), HesProtocolCode)
                .Add(nameof(ActivationDate), ActivationDate)
                .AddIf(() => nameof(RemovalDate), RemovalDate)
                .AddIf(() => nameof(PrimaryPhoneNumber), PrimaryPhoneNumber)
                .AddIf(() => nameof(SecondaryPhoneNumber), SecondaryPhoneNumber)
                .AddIf(() => nameof(IpAddress), IpAddress)
                .Add(nameof(EndOfConventionalMetrologicalDayHour), EndOfConventionalMetrologicalDayHour)
                .Add(nameof(CommunicationModeForElectricDevices), CommunicationModeForElectricDevices)
                .Add(nameof(TimeZone), TimeZone)
                .Add(nameof(Disco), Disco)
                .Add(nameof(DisableClockSynchronization), DisableClockSynchronization)
                .Add(nameof(PhysicalAddress), PhysicalAddress)
                .Add(nameof(DaylightSavingTime), DaylightSavingTime)
                .Add(nameof(OldSerialNumber), OldSerialNumber)
                .Add(nameof(SerialNumber), SerialNumber);
        }
    }
}
