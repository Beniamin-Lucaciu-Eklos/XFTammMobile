using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class Gm3ObjectInfo
    {
        public enum Gm3MessageType : byte
        {
            Undefined = 0x00,
            DpTableStructQuery = 0x01,
            DpTableStructAnswer = 0x81,
            ZdTableStructQuery = 0x03,
            ZdTableStructAnswer = 0x83,
            IdentificationQuery = 0x09,
            IdentificationAnswer = 0x89,
            CurrentValuesQuery = 0x40,
            CurrentValuesAnswer = 0xC0,
            RegisteredDataQuery = 0x41,
            RegisteredDataAnswer = 0xC1,
            RegisteredDataNextQuery = 0x42,
            RegisteredDataNextAnswer = 0xC2,

            ParametersChangeRequest = 0x45,

            CurrentEventsRequest = 0x47,
            CurrentEventsAnswer = 0xC7,

            ClockModificationOrder = 0x49,
            AutorizationRequest = 0x4F,
            AuthorizationRequired = 0xB0,
            ModificationAccepted = 0xE5,
            AutorizationError = 0x7D,
            ModificationRefused = 0x7F,

            TransactionResponse = 0xC5,
        }

        public enum PlumDeviceType
        {
            unknown,
            MacR6_IoT,
            MacR6_Z0,
            MacBat5,
            MacBat5_3653,
        }

        public enum Gm3ObjectId
        {
            Undefined,
            Tot1,
            Tot2,
            dV1,
            dV2,
            DateTime,
            SacReference,
            TotBilling1,
            TotBilling2,
            TotBilling1Time,
            BatteryLevel,
            Apn,
            Pin,
            BatteryCounter,
            ImpLF,
            ImpLF2,
            ProgramVersion,
            BootLoaderVersion,
            CSQ,
            SerialNumber1,
            SerialNumber2,
            OFG,
            ReportHour,
            ReportDayWeek,
            ReportDayMonth,
            ReportDelay,
            PDR,

            //Per MAcBat5
            Tot_Vb,
            Tot_Vm,
            Tot_Vme,
            Tot_Vbe,
            Tot_Vm_rev,
            dVb,
            dVm,
            dVme,
            dVmR,
            Qb,
            Qm,
            P1,
            P2,
            PAtm,
            T,
            Z,
            Zb,
            PCS,
            GASDENSITY,
            RELDENSITY,
            CH4C,
            N2C,
            CO2C,
            H2C,
            COC,
            ModemBatteryLevel,
            //CurrentUnixUTCTime
            TimeZoneOffset,
            DstOffset,
            ApnUserName,
            ApnPassword,
        }

        /// <param name="gm3Frame">Byte del frame GM3</param>
        /// <returns>Il tipo di pacchetto GM3</returns>
        public static Gm3MessageType GetGm3MessageType(byte[] gm3Frame)
        {
            byte tom = gm3Frame[7];
            if (!Enum.IsDefined(typeof(Gm3MessageType), tom))
            {
                LoggerManager.Warn($"Invalid value {tom:X2} for GM3 Message type");
                return Gm3MessageType.Undefined;
            }

            return (Gm3MessageType)tom;
        }

    }
}
