using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsObjectInfo
    {
        public const string XML_SPECIAL_ANSWER = "<Data><OctetString Value=\"12414516216214115615716614\" /></Data>";

        #region Per utilizzo TsmWrapper

        //
        // Summary:
        //     Dlms DlmsServiceType.
        //     Identico al DlmsService di TSM.
        //     Per fare una mappatura senza dover usate TSM in tutto il SAC
        //     Ho aggiunto Unknown, potrebbe essere utile nei casi di estrazione incompleta
        public enum DlmsServiceType : byte
        {
            //
            // Summary:
            //     Connect request service
            ConnectRequest = 0,
            //
            // Summary:
            //     Disconnect request service
            DisconnectRequest = 1,
            //
            // Summary:
            //     Get request service
            GetRequest = 2,
            //
            // Summary:
            //     Set request service
            SetRequest = 3,
            //
            // Summary:
            //     Exec request service
            ActionRequest = 4,
            //
            // Summary:
            //     Read request service
            ReadRequest = 5,
            //
            // Summary:
            //     Write request service
            WriteRequest = 6,
            //
            // Summary:
            //     Connect response service
            ConnectResponse = 7,
            //
            // Summary:
            //     Disconnect response service
            DisconnectResponse = 8,
            //
            // Summary:
            //     Get response service
            GetResponse = 9,
            //
            // Summary:
            //     Set response service
            SetResponse = 10,
            //
            // Summary:
            //     Exec response service
            ActionResponse = 11,
            //
            // Summary:
            //     Read response service
            ReadResponse = 12,
            //
            // Summary:
            //     Write response service
            WriteResponse = 13,
            //
            // Summary:
            //     Push event notification request
            EventNotification = 14,
            //
            // Summary:
            //     Data notification request
            DataNotification = 15,
            //
            // Summary:
            //     Exception response service
            ExceptionResponse = 16,
            //
            // Summary:
            //     Error request service
            ErrorRequest = 17,
            //
            // Summary:
            //     Request for next data block service
            RequestNextBlock = 18,
            //
            // Summary:
            //     Get request with list service
            GetRequestWithList = 19,
            //
            // Summary:
            //     Get response with list service
            GetResponseWithList = 20,

            Unknown = 0xFF
        }

        //Valida anche per i Result delle Action con l'accortezza che i codici 15 e 16 si riferiscono ad una Action anzich? una Get
        public enum DlmsResult
        {
            Success = 0,
            HardwareFault = 1,
            TemporaryFailure = 2,
            ReadWriteDenied = 3,
            ObjectUndefined = 4,
            ObjectClassInconsistent = 9,
            ObjectUnavailable = 11,
            TypeUnmatched = 12,
            ScopeOfAccessViolated = 13,
            DataBlockUnavailable = 14,
            LongGetAborted = 15,
            NoLongGetInProgress = 16,
            LongSetAborted = 17,
            NoLongSetInProgress = 18,
            AuthRequired = 19,
            AuthenticationFailure = 43,
            OtherReason = 250,
            NoAnswer = -1,
            TnvLibraryErrcode = -2,
            ExceptionResponse = -3,
        }

        /// <returns>True se il DlmsResult è un errore temporaneo che potrebbe essere recuperato in futuro. False altrimenti</returns>
        public static bool IsTemporaryFault(DlmsResult result)
        {
            switch (result)
            {
                case DlmsResult.TemporaryFailure:
                case DlmsResult.OtherReason:
                case DlmsResult.ExceptionResponse:
                case DlmsResult.NoAnswer:
                case DlmsResult.TypeUnmatched:
                    return true;
                default:
                    return false;
            }
        }


        public enum DlmsStateError
        {
            ServiceNotAllowed = 1,
            ServiceUnknown = 2
        }

        public enum DlmsServiceError
        {
            OperationNotPossible = 1,
            ServiceNotSupported = 2,
            OtherReason = 3,
            PduTooLong = 4,
            DecipheringError = 5,
            InvocationCounterError = 6
        }

        public enum IndexSelectorType
        {
            Standard,
            CustomAEM,
            CustomMoreAEM
        }

        #endregion Per utilizzo TsmWrapper

        #region Enumerati Classi, Obis, Attributi, ...

        public enum DlmsClass : ushort
        {
            C0001 = 0x1,
            C0003 = 0x3,
            C0004 = 0x4,
            C0005 = 0x5,
            C0007 = 0x7,
            C0008 = 0x8,
            C0009 = 0x9,
            C000B = 0xB, // Class 11
            C000C = 0x0C, // Class 12
            C000F = 0x0F, // Class 15
            C0011 = 0x11, // Class 17 
            C0012 = 0x12, // Class 18
            C0014 = 0x14, // Class 20
            C0015 = 0x15, // Class 21
            C0016 = 0x16, // Class 22
            C001C = 0x1C, // Class 28
            C001D = 0x1D, // Class 1D
            C0028 = 0x28, // Class 40
            C002C = 0x2C, // Class 44
            C002D = 0x2D, // Class 45
            C002F = 0x2F, // Class 47
            C003E = 0x3E, // Class 62 Compact Frames
            C0040 = 0x40, // Class 64
            C0046 = 0x46, // Class 70 
            C0097 = 0x97, // Class 151
            C23B2 = 0x23B2, // Class 9138 Themis Plus: oggetto per i riferiment del SAC. Valido fino alla versione 1.21.87. 
                            // Dopo la versione 1.21.87 ? stato riutilizzato per impostare l'utilizzo della finestra di chiamata 
                            // predefinita e l'uso della stringa XML. Usato nella procedura di arruolamento dei Themis 
            C23B3 = 0x23B3, // Class 9139 Themis Plus: oggetto far partire le richiamate giornaliere. Valido dalla versione 1.21.87 in poi
                            // Usato nella procedura di arruolamento dei Themis 
            Unknown = 0xFFFF
        }

        public enum DlmsObjectId : ulong
        {
            DUMMY,
            // Standard Electric
            Electric_Dbase_Billing = 0x0100620100FF,

            // Dbase_Month_current
            Vb_Month_current = 0x07000B2F00FF,
            Vm_Month_current = 0X07000B2D00FF,
            // Dbase_Month_previous
            Vb_Month_previous = 0x07000B2F0065,
            Vm_Month_previous = 0x07000B2D0065,

            // Dbases
            Dbase_15 = 0x0700636301FF,
            Dbase_Billing = 0x0700620B00FF,
            Dbase_Billing_current = 0x0000150005FF,
            Dbase_Hour = 0x0700636302FF,
            Dbase_Hour_Fiorentini = 0x0701636302FF,
            Dbase_Day = 0x0700636303FF,
            Dbase_Day_SSM = 0x070063628008,
            Dbase_Day_FiorentiniAquoNBioT = 0x080063628001,
            LoadProfileWithInterval1 = 0x0700630100FF,
            Dbase_Month = 0x0700636304FF,
            Dbase_Hour_FiorentiniSSM = 0x070063628009,
            Dbase_Hour_FiorentinAquoNBioT = 0x080063628000,
            AutoConnect = 0x0000020100FF, /* NOI INIAMO QUESTI */
            AutoConnectAEM = 0x0001020100FF,

            // Dbases for Metersit
            LoadProfilePeriod1_4 = 0x0000630103FF,
            LoadProfilePeriod1_2 = 0x0000630101FF,
            Dbase_Billing_Period_Schema1 = 0x0000620100FF,
            Dbase_Billing_Period_Schema1_L = 0x00006201007E,
            //
            // Metersit
            CommunicationSoftwareVersion = 0x0700000202FF,
            // Firmware download for Metersit
            CustomImageTransfer = 0x00000A006CFF,
            CustomPassiveClientServerSettings = 0x0000190600FE,
            //Totalizzatori in errore custom Metersit 
            MetersitVtotErrCondBillPer0 = 0x07000D020400,
            MetersitVtotErrCondBillPer1 = 0x07000D020401,
            MetersitVtotErrCondBillPer2 = 0x07000D020402,
            MetersitVtotErrCondCurrVal = 0x07000D0204FF,
            MetersitProprietaryEvents = 0x000061610102,
            MetersitHourlyProfile = 0x0000630102FF,
            MetersitCIHourlyProfile = 0x0000630104FF,

            //CustomActiveClientServerSettings =  0x0000190600FF, //Renamed to DLMS standsrd
            GSM_Diagnostic = 0x0000190600FF,   //FIORENTINI_RSE_NBIOT
                                               //
            Event_Log_Met = 0x0700636300FF,
            Event_Log_Std = 0x0700636200FF,
            EventLog2 = 0x0700636201FF,
            EventLog3 = 0x0700636202FF,
            EventLog4 = 0x0700636203FF,
            Event_Log_Modem = 0x0700638002FF,
            Event_Log_Modem_Par = 0x0700638001FF,
            EventLogMetSsm = 0x070063628002,
            EventLogAlarmSsm = 0x070063628006,
            Event_Counter_for_Alarm_log = 0x0080600F03FF,
            EventLogEarthQuakeSsm = 0x070063628007,
            Event_Counter_for_EarthQuake_log = 0x0080600F04FF,
            EventLogMetEdmi = 0x0000636280FF,
            //Itron_Event_Log_Met_Par =         0x0000636300FF,
            //Itron_Event_Log_Mid  =            0x0000636201FF,
            // Itron_Event_Log_Non_Mid =        0x0000636200FF,// ? gi? EventLog1_ACTARIS
            // Events_Logs
            Event_Counter_for_Metol_log = 0x0700603101FF,
            Event_Counter_for_Standard_log = 0x0700603102FF,
            // Focus+
            GPRSAPN = 0x0000190180FF,
            GPRSauthenticationmode = 0x0000190280FF,
            GPRSpassword = 0x0000190480FF,
            PINcode = 0x0000190080FF,
            GPRSuser = 0x0000190380FF,
            listeningdataport = 0x0000190580FF,
            listeningmaintenanceport = 0x0000190680FF,
            listeningwindowoverride = 0x0000190A80FF,
            outgoingsocketremoteaddress = 0x0000190780FF,
            outgoingsocketremoteport = 0x0000190880FF,
            outgoingsockettries = 0x0000190980FF,

            ModemFirmwareVersion = 0x0000191080FF,  //Da mettere nel GallusObjectInfo 

            ListeningWindow1 = 0x0000190B80FF,
            ListeningWindow2 = 0x0000190C80FF,
            ListeningWindow3 = 0x0000190D80FF,
            ListeningWindow4 = 0x0000190E80FF,
            ListeningWindow5 = 0x0000190F80FF,
            //Instantaneous				
            Alarmregister = 0x0000616200FF,
            C = 0x0700340000FF,
            GasDeviceStatus = 0x0700600500FF,
            AbstractDeviceStatus = 0x0000600500FF,
            Diagnostic_longformat = 0x0700600501FF,
            Diagnostic_shortformat = 0x0000600A01FF,
            Pressure = 0x07002A0000FF,
            Qb = 0x07002B0200FF,
            Qb_conv = 0x07002B2500FF,
            Qm = 0x07002B0000FF,
            Temperature = 0x0700290000FF,
            Tot_Vm = 0x07000B0000FF,
            Vmtotalizerinalarmcondition = 0x07000C0000FF,
            VTotAttuale = 0x07000B0200FF,
            VTotAttAllarmeF1 = 0x07000C0201FF,
            VTotAttAllarmeF2 = 0x07000C0202FF,
            VTotAttAllarmeF3 = 0x07000C0203FF,
            VTotAttF1 = 0x07000B0201FF,
            VTotAttF2 = 0x07000B0202FF,
            VTotAttF3 = 0x07000B0203FF,
            Z = 0x0700350000FF,
            Zb_Z = 0x0700350200FF,
            // Others
            ConventionalGasDayStart = 0x0700000903FF,
            ConverterType = 0x070000020DFF,
            Currently_active_tariff = 0x0000600E00FF,
            //Date_Time =                       0x000001020DFF,
            Date_Time = 0x0000010000FF,
            Default_lowest_tariff_register = 0x0000600E0FFF,
            Firmware_version = 0x0700000201FF,
            Firmwaredigitalsignature = 0x0700000208FF,
            Firmware_version_Fio_Aquo_NBioT = 0x0800000201FF,
            Pdr = 0x000060010AFF,
            MeterType = 0x070000020EFF,
            ItalGasMode = 0x078000A501FF,
            // Metrology parameters
            AirVolumicmass = 0x0700310200FF,
            CO2 = 0x0700000C42FF,
            CurrentZcomputationformula = 0x0700000402FF,
            Densityofgas_baseconditions = 0x0700000C2DFF,
            H2 = 0x0700000C3DFF,
            InputPulseWeight = 0x0700000702FF,
            N2 = 0x0700000C3CFF,
            Pb_reference = 0x07002A0200FF,
            CH4 = 0x0700000C43FF,
            //CO =                              0x0700000C45FF, //Il dlms riporta questo codice per C2H6 (Etano) dovrebbe essere 0x0700000C41FF
            CO = 0x0700000C41FF, //Questo ? l'obis corretto per il CO. Verificare che nessuno usi per il CO l'obis 0x0700000C41FF.
            PCS = 0x0700000C36FF,
            Relativedensity = 0x0700000C2EFF,
            Tb_reference = 0x0700290200FF,
            // ImageTrans
            Imagetransfer = 0x00002C0000FF,
            // Script
            Reseteventbuffer = 0x00000A000AFF,
            FunctionChangeMode = 0x00000A0066FF,
            DataBasereset = 0x00000A000EFF,
            ItronFunctionChangeMode = 0x00000A0166FF,
            ItronFunctionBatteryChangeMB = 0x00010A0082FF,
            //
            CurrentAssociation = 0x0000280000FF,
            ScriptTable = 0x00000A007DFF,
            COSEMLogicalDeviceName = 0x00002A0000FF,
            ActiveFirmwareIdentifier1 = 0x0100000200FF,
            LoadProfileRecordingPeriod1 = 0x0100630100FF,
            Demand_ActivePowerImport = 0x0101010400FF,
            Demand_ReactiveQI = 0x0101050400FF,
            Demand_ReactiveQIV = 0x0101080400FF,
            Demand_ActivePowerExport = 0x0101020400FF,
            Demand_ReactiveQII = 0x0101060400FF,
            Demand_ReactiveQIII = 0x0101070400FF,
            ManufacturingNumber = 0x0000600100FF,
            DeviceID = 0x0000600101FF,
            ErrorObjectsNumber = 0x000061610000,
            ErrorObject = 0x000061610001,
            EventLog1 = 0x0100636200FF,
            // TODO: find BatteryCharge and GSMSignal
            // TODO: billing data (Tariff, Schedule, Invoicing period...)
            /* To ask if there are more than one logical devices */
            SAP_assignment = 0x0000290000FF,
            //AssociationInstanceCurr =         0x0000280000FF,
            //AssociationInstance1 =            0x0000280001FF,
            //AssociationInstance2 =            0x0000280002FF,
            //AssociationInstanceAdmin =        0x0000280028FF,
            //AssociationInstanceUser =         0x0000280014FF,
            //LogicalDeviceName =               0x00002A0000FF,
            DisconnectControlObject = 0x000060030AFF,
            TimeOfDisconnectionAEM = 0x0700808082FF,
            ReconnectionWindowBeginAEM = 0x0700808080FE,
            ReconnectionWindowEndAEM = 0x0700808081FE,
            //In uso in ITRON COMPACT
            CCbatteryremain = 0x0001600606FF, // Da inserire in batteria modem
            BatteryChargeDisplay = 0x0000600601FF,
            BatteryVoltage = 0x0000600603FF,
            BatteryResidual = 0x0000600606FF, // Batteria Correttore (o Datalogger)
            AEMBatteryLifeTime = 0x0001600600FF,

            //Oggetti custom Elster Themis Plus
            ModemBatteryVoltageThemis = 0x0080600603FF, //Voltaggio della batteria del modem del Themis
            ModemBatteryRemainThemis = 0x0080600606FF, //Tempo residuo della batteria del modem del Themis (Sempre a 0)
            RSSIThemis = 0x0080600C05FF, //RSSI Themis Plus
            CustomConfigThemis = 0x008060C265FF, //Riferimenti del SAC. Dalla versione 1.21.87 in poi diventa valido l'oggetto standard AutoConnect.
                                                 //Dalla versione 1.21.87 questo oggetto ? usato nell'arruolamento per abilitare l'uso finestra di 
                                                 //chiamata preconfigurata e della stringa XML
            CustomConfigThemis2 = 0x008060C266FF, //Dalla versione 1.21.87 questo oggetto ? usato nell'arruolamento per far partire iol timer per far 
                                                  //si che il meter chiami ogni giorno

            //Oggetti custom UNI-TS
            ManagementFrameCounter = 0x00002B0101FF,
            //UNI-TS        
            DisconnectControlSchedule = 0x00000F0001FF,
            OpeningCommandDurationValidity = 0x00005E2706FF,
            ValveConfigurationPGV = 0x00005E2703FF,
            ValveEnablePassword = 0x00005E2701FF,
            GlobalScript = 0x00000A0000FF,
            SynchronizationRegister = 0x00005E2714FF,
            PhysicalChannelInformationPlan = 0x00005E270FFF,
            PowerLevelSelection = 0x00005E2711FF,
            OrphanedThreshold = 0x00005E270AFF,
            AntiFraudTotalizer = 0x0000601419FF,
            EventCounter = 0x0000600F02FF,
            MetrologicalEventCounter = 0x0000600F01FF,
            FirmwareVersionNonMetrological = 0x0701000201FF,
            UNIXtime = 0x0000010100FF,
            ActiveFirmwareIdentifier0 = 0x0000000200FF,
            AdditionalReadoutProfile6 = 0x000015000AFF,
            AdditionalReadoutProfile7 = 0x000015000BFF,
            AdditionalReadoutProfileE = 0x000015000EFF,
            White_Listed_Devices = 0x00005E2730FF,
            Black_Listed_Devices = 0x00005E272FFF,
            MaintenanceWindow = 0x00005E270CFF,
            BroadcastCommandQueue = 0x000015000CFF,
            DetectedListNotEnrolled = 0x0000150001FF,
            DetectedListEnrolled = 0x0001150001FF,
            WhiteList = 0x0000150002FF,
            BlackList = 0x0000150003FF,
            CompactFrame01 = 0x0000420001FF,
            CompactFrame02 = 0x000042008002,
            CompactFrame03 = 0x0000420003FF,
            CompactFrame04 = 0x0000420004FF,
            CompactFrame05 = 0x0000420005FF,
            CompactFrame06 = 0x0000420006FF,
            CompactFrame07 = 0x0000420007FF,
            CompactFrame08 = 0x0000420008FF,
            CompactFrame09 = 0x0000420009FF,
            CompactFrame10 = 0x000042000AFF,
            CompactFrame11 = 0x000042000BFF,
            CompactFrame12 = 0x000042000CFF,
            CompactFrame13 = 0x000042000DFF,
            CompactFrame14 = 0x000042000EFF,
            CompactFrame15 = 0x000042000FFF,
            CompactFrame16 = 0x0000420010FF,
            CompactFrame17 = 0x0000420011FF,
            CompactFrame18 = 0x0000420012FF,
            CompactFrame19 = 0x0000420013FF,
            CompactFrame20 = 0x0000420014FF,
            CompactFrame21 = 0x0000420015FF,
            CompactFrame22 = 0x0000420016FF,
            CompactFrame23 = 0x0000420017FF,
            CompactFrame25 = 0x0000420019FF,
            CompactFrame40 = 0x0000420028FF,
            CompactFrame41 = 0x0000420029FF,
            CompactFrame47 = 0x000042002FFF,
            CompactFrame48 = 0x0000420030FF,
            CompactFrame49 = 0x0000420031FF,
            CompactFrame51 = 0x0000420033FF,
            CompactFrame61 = 0x000042003DFF,
            CompactFrame62 = 0x000042003EFF,
            CompactFrame63 = 0x000042003FFF,
            CompactFrame64 = 0x0000420040FF,
            CompactFrame65 = 0x0000420041FF,
            CompactFrame73 = 0x000042008049,
            CompactFrame74 = 0x000042004AFF,
            CompactFrame97 = 0x0000420061FF,
            CompactFrame100 = 0x0000420064FF,
            CompactFrame101 = 0x0000420065FF,
            PM1FirstDetectionTimestamp = 0x00005E2724FF,
            SnapshotPeriodCounter = 0x0700000100FF,
            GPRS_Setup = 0x0000190400FF,
            PPP_Setup = 0x0000190300FF,
            PushSetup1 = 0x0001190900FF,
            PushSetup2 = 0x0002190900FF,
            PushSetup3 = 0x0003190900FF,
            PushSetup4 = 0x0004190900FF,
            PushScheduler1 = 0x00010F0004FF,
            PushScheduler2 = 0x00020F0004FF,
            PushScheduler4 = 0x00040F0004FF,
            DaysWithoutCommsThreshold = 0x00005E2705FF,
            TamperingAttemptsThreshold = 0x00005E2719FF,
            //AEM
            PushScheduler3 = 0x00030F0004FF,
            ImageTransferNM = 0x00012C0000FF,
            //EDMI
            ValidationCommandEDMI = 0x0000608004FF,
            ////Istantanei elettrici
            ElectricalTotEP = 0x0101010800FF, // Total Active Imported
            ElectricalTotEPExp = 0x0101020800FF, // Total Active Exported 
            ElectricalTotEQInd = 0x0101050800FF, // Total Reactive Inductive Imported
            ElectricalTotEQCap = 0x0101060800FF, // Total Reactive Capacitive Imported
            ElectricalTotEQIndExp = 0x0101070800FF, // Total Reactive Inductive Exported
            ElectricalTotEQCapExp = 0x0101080800FF, // Total Reactive Capactitive Exported
            ElectricalMaxEP = 0x0101010600FF, // Max Active Imported
            ElectricalMaxEPF1 = 0x0101010601FF, // Max Active Imported F1
            ElectricalMaxEPF2 = 0x0101010602FF, // Max Active Imported F2
            ElectricalMaxEPF3 = 0x0101010603FF, // Max Active Imported F3
            ElectricalMaxEPF4 = 0x0101010604FF, // Max Active Imported F4
            ElectricalMaxEPExp = 0x0101020600FF, // Max Active Exported
            ElectricalMaxEPExpF1 = 0x0101020601FF, // Max Active Exported F1
            ElectricalMaxEPExpF2 = 0x0101020602FF, // Max Active Exported F2
            ElectricalMaxEPExpF3 = 0x0101020603FF, // Max Active Exported F3
            ElectricalMaxEPExpF4 = 0x0101020604FF, // Max Active Exported F4

            //
            GatewayAssociation = 0x0000280040FF,
            BroadcastingAssociation = 0x0000280020FF,
            ManagementSecuritySetup = 0x00002B0001FF,
            // ACTARIS
            LoadProfilePeriod15_ACTARIS = 0x0000630100FF,
            LoadProfileInformation_ACTARIS = 0x0000638001FF,    // 0;0;99;128;1;255
            VF_ACTARIS = 0x00008E0101FF,
            Dbase_Billing_Period_ACTARIS = 0x000162010065, //0.1.98.1.0.101 //0x0001620100FF,
            EventLog1_ACTARIS = 0x0000636200FF, //Usato anche da CONTAR
            TotalEnergyCurrent_ACTARIS = 0xFFFF628503FF,
            MaximumDemand1 = 0x000062853DFF,
            MaximumDemand2 = 0x000062853EFF,
            MaximumDemand3 = 0x000062853FFF,
            MaximumDemand4 = 0x0000628540FF,
            MaximumDemand5 = 0x0000628541FF,
            MaximumDemand6 = 0x0000628542FF,

            // LeverTech
            LeverTech_CTScalerNum = 0x0100000402FF,
            LeverTech_CTScalerDen = 0x0100000404FF,
            //ITRON (Gallus)
            Model_Identifier = 0x0000600107FF,
            //ISKRA MT880
            Dbase_Billing_Period_MT880 = 0x0001620100FF,
            ElectricalTotEP_MT880 = 0x0100010800FF,         //Total Active Imported - Energia attiva importata (+A),(QI+QIV)	
            ElectricalTotEPExp_MT880 = 0x0100020800FF,      //Total Active Exported - Energia attiva esportata (-A),(QII+QIII)
            ElectricalTotEQInd_MT880 = 0x0100050800FF,      //Total Reactive Inductive Imported - Energia reattiva (QI),(+Ri)
            ElectricalTotEQCap_MT880 = 0x0100060800FF,      //Total Reactive Capacitive Imported - Energia reattiva (QII),(+Rc)
            ElectricalTotEQIndExp_MT880 = 0x0100070800FF,   //Total Reactive Inductive Exported - Energia reattiva (QIII),(-Ri)
            ElectricalTotEQCapExp_MT880 = 0x0100080800FF,   //Total Reactive Capactitive Exported - Energia reattiva (QIV),(-Rc)
            ElectricalMaxEP_MT880 = 0x0100010600FF,         //Max Active Imported Potenza massima - Energia attiva importata (+A),(QI+QIV)
            ElectricalMaxEPExp_MT880 = 0x0100020600FF,      //Max Active Exported Potenza massima - Energia attiva esportata (-A),(QII+QIII)
            ElectricalDemandEP_MT880 = 0x0100010500FF,
            AutoAnswer = 0x0000020200FF,
            //ModemConfiguration =              0x0000020000FF,
            //SetupTCP =                        0x0000190000FF,  
            ConserethPort = 0x0000801700FF,
            //CONTAR
            EventLogSubGroup11_CONTAR = 0x0000636203FF,
            EventLogSubGroup12_CONTAR = 0x0000636204FF,
            EventLogSubGroup13_CONTAR = 0x0000636208FF,
            EventLogSubGroup14_CONTAR = 0x000063620AFF,
            EventLogSubGroup20_CONTAR = 0x0000636202FF,
            EventLogSubGroup31_CONTAR = 0x0000636205FF,
            EventLogSubGroup32_CONTAR = 0x0000636209FF,
            EventLogSubGroup40_CONTAR = 0x0000636201FF,
            EventLogSubGroup50_CONTAR = 0x0000636206FF,
            EventLogSubGroup60_CONTAR = 0x0000636207FF,
            Dbase_Billing_2 = 0x0000620201FF,
            Dbase_Billing_Period_1_T1 = 0x0000620101FF,
            //MeterItalia Custom
            New_Meteritalia_Behavior = 0x0080818205FF,
            ActivityCalendar = 0x00000D0001FF,
            GPRSParameters = 0x0000801E15FF,
            Special_Days = 0x00000B0004FF,
            CF1_PushPeriod = 0x0000801E32FF,
            CF2_PushPeriod = 0x0000801E33FF,
            VF_CONTAR = 0x0000600106FF,
            //SmartMeterQ
            CallingPeriod = 0x000060AA00FF, //0x0060AA0000FF
                                            //11291-12
            /// <summary>
            /// 0-1:94.39.52.255
            /// </summary>
            NBIOT_Timeouts = 0x00015E2734FF,
            NBIOT_SIM_Setup = 0x0001190400FF,
            NBIOT_PPP_Setup = 0x0001190300FF,
            LTE_MONITORING = 0x0000190B00FF,
            //H20
            VF_SONATA = 0x0881000201FF, //8-129:0.2.1.255 Versione non metrologica
            EventLog2_SONATA = 0x0800636201FF, //8-0:99.98.1.255  Eventi metrologici
            // Fiorentini
            IM_Setup = 0x00005E271EFF, //Inserito per la gestione dei fiorentini
            DailyStatistics = 0x00800001FF10, //Serve solo per descrivere la struttura nel load profile
            AlarmMask = 0x07805D27FF04, //7-128:93.39.255.4 Alarm mask per Fiorentini_SSM_ICON250_LTE
            Dbase_Billing_Period_EMH = 0x01006201007E,
            SecurityContext = 0x0000608003FF, //0-0:96.128.3.255 Necessario per l'agg frmw del Siconia H2O 
            Pressure_Thresholds = 0x07805D27FF2D,  //7-128:93.39.255.45 Per FIORENTINI_SSM_ICON250_LTE
            Snapshot_Period = 0x0700000817FF, //Periodicit? dello snapshot effettuato ad intervalli regolari.
            NBIoT_BandToUse = 0x00805D27FF10, //0-128:93.39.255.16 NB_IoT band_to_use per  FIORENTINI_SSM_ICON250_LTE
            Cat_M_NB_Priority = 0x00805D27FF11, //0-128:93.39.255.17 CAT M/NBIOT priority per  FIORENTINI_SSM_ICON250_LTE
            NBIoT_Setup = 0x00005E273AFF,  // 0-0:94.39.58.255 NB-IoT Setup (da norma UNITS-12), struttura il cui primo elemento ? il PLMN
            NBIoT_Setup_Units13 = 0x00015E273AFF,  // 0-1:94.39.58.255 NB-IoT UNITS-13
            Prover_Pulse = 0x07805D27FF25,  // 7-128:93.39.255.37 Prover Pulses per Measure Unit,  per  FIORENTINI_SSM_ICON250_LTE
            AlarmReset = 0x0880610000FF, // RW Reset Alarms Fiorenti Aquo NBioT  
            Night_Consumption = 0x0880600001FF, // Night Consumption for Fiorentini Aquo NBioT
            Threshold_Settings = 0x0880600203FF, // Threshold Settings
            PushNotification = 0x000063C61600,  // Edmi NBioT
            Water_FreezingGuardTemp = 0x0880030400FF, // for Fiorentini Aquo NBioT
            Water_Consumption = 0x0880020500FF, // for Fiorentini Aquo NBioT

            /// <summary>
            /// ICCID for SIM card 0-0:94.39.61.255
            /// </summary>
            IntegratedCircuitCardID = 0x00005E273DFF,
            /// <summary>
            /// Custom obis TEXNOPARK for ICCID for SIM card 0-128:96.194.2.255
            /// </summary>
            IntegratedCircuitCardIDTexnopark = 0x008060C202FF,
        }

        public enum ReleaseRequestReason : byte
        {
            normal = 0,
            urgent = 1,
            userdefined = 30,
            noreason = 255
        }

        public enum DlmsParameter
        {
            Value,

            Qc,
            Qm,
            P,
            T,

            Vm,
            Vb,
            Tot_Vb,                 //Vb_Totalizer
            Tot_Vb_F1,              //Vb_Totalizer_F1
            Tot_Vb_F2,              //Vb_Totalizer_F2
            Tot_Vb_F3,              //Vb_Totalizer_F3
            Tot_Vm,                 //Vm_Totalizer
            Tot_VmAl,               //Vm_Totalizer_Al
            Tot_VmAl_F1,            //Vm_Totalizer_Al_F1
            Tot_VmAl_F2,            //Vm_Totalizer_Al_F2
            Tot_VmAl_F3,            //Vm_Totalizer_Al_F3

            QbMax,
            QbMax_hour,

            Tariff,

            // IN EventLogs:
            OldValue,
            NewValue,

            //Elettrico
            PAq14,
            PAq23,
            PRq1,
            PRq2,
            PRq3,
            PRq4,

            BillingCounter,
        }

        public enum DlmsAttributeId : byte
        {
            Unknown = 0xFF,
            AttrMinus6 = 0xFA,
            AttrMinus5 = 0xFB,
            AttrMinus3 = 0xFD,
            Everything = 0,
            LogicalName = 1,
            Attr2 = 2,
            Attr3 = 3,
            Attr4 = 4,
            Attr5 = 5,
            Attr6 = 6,
            Attr7 = 7,
            Attr8 = 8,
            Attr9 = 9,
            Attr10 = 10,
            Attr17 = 17,
            Attr30 = 30,
            Attr31 = 31,
        }

        public enum DlmsMethodId : byte
        {
            Method1 = 1,
            Method2 = 2,
            Method3 = 3,
            Method4 = 4,
            Method5 = 5,
            Method6 = 6,
            MethodMeno5 = 0xFB,
            MethodMeno4 = 0xFC,
            MethodMeno3 = 0xFD,
            // TODO(Gabriele): add other method IDs
        }

        public enum TimeRangeSelectorType
        {
            Clock,
            Null,
            Unix
            //Digicom
        }

        #endregion Enumerati Classi, Obis, Attributi, ...
        public static string Text(byte[] id)
        {
            if (id.Length < 6)
                return "malformed";
            return $"{id[0]}-{id[1]}:{id[2]}.{id[3]}.{id[4]}.{id[5]}";
        }
        public static string Text(DlmsObjectId id)
        {
            byte[] mybyt = BitConverter.GetBytes((ulong)id);
            return $"{mybyt[5]}-{mybyt[4]}:{mybyt[3]}.{mybyt[2]}.{mybyt[1]}.{mybyt[0]}";
        }

        public class DlmsDataParameter
        {
            public DlmsDataType type { get; set; }

            //In futuro (con il wrapper) il value potrebbe diventare un object
            public string value { get; set; }
            public List<DlmsDataParameter> paramList;

            public DlmsDataParameter(DlmsDataType t, string v)
            {
                type = t;
                value = v;
                paramList = new List<DlmsDataParameter>();
            }
        }

        public class DataParametersBuilder
        {
            private DlmsDataParameter topParameter;
            public List<DlmsDataParameter> Lista
            {
                get
                {
                    return topParameter.paramList;
                }
            }

            private DlmsDataParameter currentParameter;
            private Stack<DlmsDataParameter> stack;
            //Costruttori
            public DataParametersBuilder()
            {
                stack = new Stack<DlmsDataParameter>();
                topParameter = new DlmsDataParameter(DlmsDataType.NullData, "TOP");
                currentParameter = topParameter;
            }
            //public DataParametersBuilder(Int16 valore) : this()
            //{
            //    AddLong(valore);
            //}
            public void Clear()
            {
                stack = new Stack<DlmsDataParameter>();
                topParameter = new DlmsDataParameter(DlmsDataType.NullData, "TOP");
                currentParameter = topParameter;
            }
            //---------------------------------------------------
            //In questo modo duplico il codice di conversione
            //Meglio introdurre una GetElement(tipo) con i vari override del caso
            public static List<DlmsDataParameter> SingleElementList(byte valore)
            {
                return new List<DlmsDataParameter>() { new DlmsDataParameter(DlmsDataType.Integer, valore.ToString("X2")) };
            }
            public static List<DlmsDataParameter> SingleElementList(Int16 valore)
            {
                return new List<DlmsDataParameter>() { new DlmsDataParameter(DlmsDataType.Long, valore.ToString("X4")) };
            }
            public static List<DlmsDataParameter> SingleElementList(UInt16 valore)
            {
                return new List<DlmsDataParameter>() { new DlmsDataParameter(DlmsDataType.LongUnsigned, valore.ToString("X4")) };
            }
            //---------------------------------------------------
            public void OpenStructure()
            {
                stack.Push(currentParameter);
                currentParameter = new DlmsDataParameter(DlmsDataType.Structure, string.Empty);
            }

            public void CloseStructure()
            {
                //chiudo la lista dei parametri del parametro corrente.
                currentParameter.value = currentParameter.paramList.Count.ToString();

                //Aggiungo il parametro corrente alla lista del parametro padre
                DlmsDataParameter fatherParameter = stack.Pop();
                fatherParameter.paramList.Add(currentParameter);

                //reimposto il parametro padre come parametro corrente.
                currentParameter = fatherParameter;
            }

            public void OpenArray()
            {
                stack.Push(currentParameter);
                currentParameter = new DlmsDataParameter(DlmsDataType.Array, string.Empty);
            }

            public void OpenCompactArray()
            {
                stack.Push(currentParameter);
                currentParameter = new DlmsDataParameter(DlmsDataType.CompactArray, string.Empty);
            }

            public void CloseArray()
            {
                CloseStructure();
            }

            public void CloseCompactArray()
            {
                CloseStructure();
            }
            //---------------------------------------------------
            public void AddOctetString(byte[] byteBuffer)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.OctetString, StringByteHelper.ByteArrayToString(byteBuffer)));
            }
            public void AddOctetString(string strOctetString)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.OctetString, strOctetString));
            }
            public void AddVisibleString(string strVisibleString)
            {
                string sTmp = StringByteHelper.EncodeAsciiStringAsOctetString(strVisibleString);
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.VisibleString, sTmp));
            }
            //public void AddLongUnsigned(UInt32 valore)
            //{
            //    currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.LongUnsigned, valore.ToString("X4")));
            //}
            public void AddDoubleLongUnsigned(UInt32 valore)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.DoubleLongUnsigned, valore.ToString("X8")));
            }
            public void AddDoubleLong(Int32 valore)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.DoubleLong, valore.ToString("X8")));
            }

            public void AddInteger(sbyte valore)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.Integer, valore.ToString("X2")));
            }
            public void AddEnum(byte valore)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.Enum, valore.ToString("X2")));
            }
            public void AddUnsigned(byte valore)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.Unsigned, valore.ToString("X2")));
            }
            public void AddLong(Int16 valore)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.Long, valore.ToString("X4")));
            }
            public void AddLongUnsigned(UInt16 valore)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.LongUnsigned, valore.ToString("X4")));
            }
            public void AddDateTime(DateTime date)
            {
                //In futuro (con il wrapper) potremmo passare un DateTime e non una stringa. Questo eviterebbe l'utilizzo del dataManager
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.DateTime, SACObjects.Communications.DataManagers.DlmsDataManagerTnv.DateTimeToCosemString(date)));
            }
            public void AddDateTime(SharedDataStore.ClockValue date)
            {
                //In futuro (con il wrapper) potremmo passare un DateTime e non una stringa. Questo eviterebbe l'utilizzo del dataManager
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.DateTime, SACObjects.Communications.DataManagers.DlmsDataManagerTnv.DateTimeToCosemString(date)));
            }
            public void AddTime(byte[] byteBuffer)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.Time, StringByteHelper.ByteArrayToString(byteBuffer)));
            }
            public void AddTime(TimeSpan time)
            {
                byte[] byteBuffer = new byte[4];
                byteBuffer[0] = (byte)time.Hours;
                byteBuffer[1] = (byte)time.Minutes;
                byteBuffer[2] = (byte)time.Seconds;
                byteBuffer[3] = 0;
                AddTime(byteBuffer);
            }
            public void AddBool(bool valore)
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.Bool, valore ? "01" : "00"));
            }
            public void AddNull()
            {
                currentParameter.paramList.Add(new DlmsDataParameter(DlmsDataType.NullData, ""));
            }

            //--------------------------------------------------
            //Overload dei metodi per semplificare la vita: attenzione se i tipi non corrispondono il compilatore sceglie silenziosamente il 'best'
            public void Add(bool valore)
            {
                AddBool(valore);
            }
            public void Add(SharedDataStore.ClockValue date)
            {
                AddDateTime(date);
            }
            public void Add(DateTime date)
            {
                AddDateTime(date);
            }
            public void Add(Int16 valore)
            {
                AddLong(valore);
            }
            public void Add(UInt16 valore)
            {
                AddLongUnsigned(valore);
            }
            public void Add(byte valore)
            {
                AddUnsigned(valore);
            }
            public void Add(sbyte valore)
            {
                AddInteger(valore);
            }
            public void Add(UInt32 valore)
            {
                AddDoubleLongUnsigned(valore);
            }
            public void Add(string strOctetString)
            {
                AddOctetString(strOctetString);
            }
            public void Add(byte[] valori)
            {
                AddOctetString(StringByteHelper.ByteArrayToString(valori));
            }
        }


        public enum DlmsDataType
        {
            // XML data type      Itron doc data type

            NullData,             //NULL                          
            Array,                //ARRAY
            CompactArray,         //COMPACTARRAY    
            Structure,            //STRUCTURE        
            Bool,                 //BOOLEAN          
            BitString,            //BITSTRING          
            DoubleLong,           //INTEGER32          
            DoubleLongUnsigned,   //UNSIGNED32         
            FloatingPoint,        //FLOATINGPOINT      
            OctetString,          //OCTETSTRING        
            VisibleString,        //OCTETSTRING        
            Bcd,                  //INTEGER8           
            Integer,              //INTEGER8           
            Long,                 //INTEGER16          
            Unsigned,             //UNSIGNED8          
            LongUnsigned,         //UNSIGNED16         
            Long64,               //INTEGER64          
            Long64Unsigned,       //UNSIGNED64         
            Enum,                 //ENUMERATED         
            Float32,              //FLOAT32            
            Float64,              //FLOAT64            
            DateTime,             //DATETIME           
            Date,                 //DATE               
            Time,                 //TIME, GENERALIZEDTIME              
            DontCare              //NULL                  
        }




        public class DlmsFullObject
        {
            public DlmsObjectId oId;
            public DlmsObjectProperties oProperty;
            public DlmsFullObject(DlmsObjectId oId, DlmsObjectProperties oProperty)
            {
                this.oId = oId;
                this.oProperty = oProperty;
            }
        }

        public static class DlmsObject
        {
            public static string LogicalNameHexadecimal(DlmsObjectId objId)
            {
                ulong code = (ulong)objId;
                return (code & 0xFFFFFFFFFFFF).ToString("X12");
            }
            public static string LogicalNameDotted(DlmsObjectId objId)
            {
                return string.Join(".", BitConverter.GetBytes((ulong)objId).Take(6).Reverse().Select(c => c.ToString()).ToArray());
            }
            public static string ClassString(DlmsClass Class)
            {
                return ((ushort)Class).ToString("X4");
            }

            public static byte[] LogicalNameByteArray(DlmsObjectId objId)
            {
                ulong code = (ulong)objId;
                code = (code & 0xFFFFFFFFFFFF);
                byte[] tmp = BitConverter.GetBytes(code);
                byte[] retVal = new byte[6];
                Array.Copy(tmp, retVal, 6);
                return retVal.Reverse().ToArray();
            }

        }

        public class DlmsObjectProperties
        {
            public DlmsClass Class { get; private set; }
            public DlmsDataType[] Attributes;

            public DlmsObjectProperties(DlmsClass Class, DlmsDataType[] Attributes)
            {
                this.Class = Class;
                this.Attributes = Attributes;
            }

            public DlmsDataType GetAttributeDataType(DlmsAttributeId attrId)
            {
                int iAttr = (int)attrId - 2;
                if (Attributes == null || Attributes.Length <= iAttr)
                    return DlmsDataType.NullData;
                return Attributes[iAttr];
            }
        }

        public static class DlmsObjectInfo_Default
        {
            private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsProperties = new Dictionary<DlmsObjectId, DlmsObjectProperties>();
            static DlmsObjectInfo_Default()
            {
                DlmsParameter[] valueOnlyParameterArray = new DlmsParameter[] { DlmsParameter.Value };

                for (byte b = 0; b < 180; b++)
                {
                    _objectsProperties.Add((DlmsObjectId)(DlmsObjectId.ErrorObject + b), new DlmsObjectProperties(DlmsClass.C0004,
                        new DlmsDataType[] { DlmsDataType.Long64Unsigned, DlmsDataType.NullData, DlmsDataType.NullData, DlmsDataType.OctetString }));

                }

                foreach (DlmsObjectId objectId in SACObjects.Communications.WMHelper.GetValues(typeof(DlmsObjectId)))
                {
                    //In questo switch vengono inseriti gli OBISCODE con la loro classe di appartenenza e le lista dei tipi degli attributi (a partire dal 2)
                    switch (objectId)
                    {
                        //---------------------------------------------------------------  C L A S S E  1  ------------------------------------                    
                        case DlmsObjectId.SnapshotPeriodCounter:
                        case DlmsObjectId.ValidationCommandEDMI:
                        case DlmsObjectId.Currently_active_tariff:
                        case DlmsObjectId.outgoingsockettries:
                        case DlmsObjectId.Default_lowest_tariff_register:
                        case DlmsObjectId.CurrentZcomputationformula:
                        case DlmsObjectId.GasDeviceStatus:
                        case DlmsObjectId.New_Meteritalia_Behavior:
                        case DlmsObjectId.Snapshot_Period:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.Unsigned }));
                            break;
                        case DlmsObjectId.White_Listed_Devices:
                        case DlmsObjectId.Black_Listed_Devices:
                        case DlmsObjectId.AdditionalReadoutProfileE:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.Array }));
                            break;
                        case DlmsObjectId.ListeningWindow1:
                        case DlmsObjectId.ListeningWindow2:
                        case DlmsObjectId.ListeningWindow3:
                        case DlmsObjectId.ListeningWindow4:
                        case DlmsObjectId.ListeningWindow5:
                        case DlmsObjectId.CustomPassiveClientServerSettings:
                        case DlmsObjectId.SynchronizationRegister:
                        case DlmsObjectId.GPRSParameters:
                        case DlmsObjectId.CallingPeriod:
                        case DlmsObjectId.NBIOT_Timeouts:
                        case DlmsObjectId.IM_Setup:
                        case DlmsObjectId.DailyStatistics:
                        case DlmsObjectId.Pressure_Thresholds:
                        case DlmsObjectId.NBIoT_BandToUse:
                        case DlmsObjectId.NBIoT_Setup:
                        case DlmsObjectId.NBIoT_Setup_Units13:
                        case DlmsObjectId.Night_Consumption:
                        case DlmsObjectId.Threshold_Settings:
                        case DlmsObjectId.AlarmReset:
                        case DlmsObjectId.Water_Consumption:
                        case DlmsObjectId.Water_FreezingGuardTemp:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.Structure }));
                            break;
                        case DlmsObjectId.ItalGasMode:
                        case DlmsObjectId.listeningwindowoverride:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.Bool }));
                            break;
                        case DlmsObjectId.DUMMY:
                        case DlmsObjectId.Event_Counter_for_Metol_log:
                        case DlmsObjectId.Event_Counter_for_Standard_log:
                        case DlmsObjectId.PINcode:
                        case DlmsObjectId.outgoingsocketremoteaddress:
                        case DlmsObjectId.UNIXtime:
                        case DlmsObjectId.AntiFraudTotalizer:
                        case DlmsObjectId.ErrorObjectsNumber:
                        case DlmsObjectId.PM1FirstDetectionTimestamp:
                        case DlmsObjectId.AEMBatteryLifeTime:
                        case DlmsObjectId.ManagementFrameCounter:
                        case DlmsObjectId.AlarmMask:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
                            break;
                        case DlmsObjectId.GPRSAPN:
                        case DlmsObjectId.GPRSpassword:
                        case DlmsObjectId.GPRSuser:
                        case DlmsObjectId.Firmware_version:
                        case DlmsObjectId.Firmware_version_Fio_Aquo_NBioT:  // Fio Aquo NBioT
                        case DlmsObjectId.ModemFirmwareVersion: //Da mettere nel GallusObjectInfo 
                        case DlmsObjectId.Pdr:
                        case DlmsObjectId.MeterType:
                        case DlmsObjectId.COSEMLogicalDeviceName:
                        case DlmsObjectId.CustomImageTransfer:
                        case DlmsObjectId.ActiveFirmwareIdentifier0:
                        case DlmsObjectId.FirmwareVersionNonMetrological:
                        case DlmsObjectId.TimeOfDisconnectionAEM:
                        case DlmsObjectId.ReconnectionWindowBeginAEM:
                        case DlmsObjectId.ReconnectionWindowEndAEM:
                        case DlmsObjectId.CommunicationSoftwareVersion:
                        case DlmsObjectId.VF_ACTARIS:
                        case DlmsObjectId.VF_CONTAR:
                        case DlmsObjectId.VF_SONATA:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.OctetString }));
                            break;
                        case DlmsObjectId.ActiveFirmwareIdentifier1:
                        case DlmsObjectId.ManufacturingNumber:
                        case DlmsObjectId.DeviceID:
                        case DlmsObjectId.ConverterType:
                        case DlmsObjectId.Cat_M_NB_Priority:
                        case DlmsObjectId.IntegratedCircuitCardID:
                        case DlmsObjectId.IntegratedCircuitCardIDTexnopark:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.VisibleString }));
                            break;
                        case DlmsObjectId.listeningdataport:
                        case DlmsObjectId.listeningmaintenanceport:
                        case DlmsObjectId.outgoingsocketremoteport:
                        case DlmsObjectId.EventCounter:
                        case DlmsObjectId.MetrologicalEventCounter:
                        case DlmsObjectId.OpeningCommandDurationValidity:
                        case DlmsObjectId.ValveEnablePassword:
                        case DlmsObjectId.LeverTech_CTScalerNum:
                        case DlmsObjectId.LeverTech_CTScalerDen:
                        case DlmsObjectId.ConserethPort:
                        case DlmsObjectId.ValveConfigurationPGV:
                        case DlmsObjectId.Event_Counter_for_Alarm_log:
                        case DlmsObjectId.Event_Counter_for_EarthQuake_log:
                        case DlmsObjectId.Prover_Pulse:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.LongUnsigned }));
                            break;
                        case DlmsObjectId.AbstractDeviceStatus:
                        case DlmsObjectId.MetersitVtotErrCondBillPer0:
                        case DlmsObjectId.MetersitVtotErrCondBillPer1:
                        case DlmsObjectId.MetersitVtotErrCondBillPer2:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.Long64Unsigned }));
                            break;

                        case DlmsObjectId.BatteryChargeDisplay:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.Integer }));
                            break;
                        case DlmsObjectId.GPRSauthenticationmode:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.Enum }));
                            break;

                        case DlmsObjectId.SecurityContext:   // Usato per il Siconia H2O 
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.OctetString }));
                            break;

                        case DlmsObjectId.PushNotification:  // Edmi NBioT
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.BitString }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  3  ------------------------------------
                        case DlmsObjectId.Alarmregister:
                        case DlmsObjectId.Diagnostic_longformat:
                        case DlmsObjectId.Diagnostic_shortformat:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.BitString }));
                            break;
                        case DlmsObjectId.Tot_Vm:
                        case DlmsObjectId.Vmtotalizerinalarmcondition:
                        case DlmsObjectId.VTotAttuale:
                        case DlmsObjectId.VTotAttAllarmeF1:
                        case DlmsObjectId.VTotAttAllarmeF2:
                        case DlmsObjectId.VTotAttAllarmeF3:
                        case DlmsObjectId.VTotAttF1:
                        case DlmsObjectId.VTotAttF2:
                        case DlmsObjectId.VTotAttF3:
                        case DlmsObjectId.Firmwaredigitalsignature:
                        case DlmsObjectId.Vb_Month_current:
                        case DlmsObjectId.Vm_Month_current:
                        case DlmsObjectId.Vb_Month_previous:
                        case DlmsObjectId.Vm_Month_previous:
                        case DlmsObjectId.ModemBatteryRemainThemis:      //Themis Plus
                        case DlmsObjectId.ElectricalTotEP_MT880:
                        case DlmsObjectId.ElectricalTotEPExp_MT880:
                        case DlmsObjectId.ElectricalTotEQCapExp_MT880:
                        case DlmsObjectId.ElectricalTotEQIndExp_MT880:
                        case DlmsObjectId.ElectricalTotEQCap_MT880:
                        case DlmsObjectId.ElectricalTotEQInd_MT880:
                        case DlmsObjectId.CF1_PushPeriod:
                        case DlmsObjectId.CF2_PushPeriod:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
                            break;
                        case DlmsObjectId.RSSIThemis:      //Themis Plus
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.Long }));
                            break;
                        case DlmsObjectId.ConventionalGasDayStart:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.Unsigned }));
                            break;
                        case DlmsObjectId.CCbatteryremain:      //Focus Compact
                        case DlmsObjectId.BatteryResidual:      //Focus Compact e non solo
                        case DlmsObjectId.BatteryVoltage:
                        case DlmsObjectId.ModemBatteryVoltageThemis:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.LongUnsigned }));
                            break;
                        case DlmsObjectId.C:
                        case DlmsObjectId.Pressure:
                        case DlmsObjectId.Qb:
                        case DlmsObjectId.Qb_conv:
                        case DlmsObjectId.Qm:
                        case DlmsObjectId.Temperature:
                        case DlmsObjectId.Z:
                        case DlmsObjectId.Zb_Z:
                        case DlmsObjectId.AirVolumicmass:
                        case DlmsObjectId.CO2:
                        case DlmsObjectId.Densityofgas_baseconditions:
                        case DlmsObjectId.H2:
                        case DlmsObjectId.InputPulseWeight:
                        case DlmsObjectId.N2:
                        case DlmsObjectId.Pb_reference:
                        case DlmsObjectId.CH4:
                        case DlmsObjectId.CO:
                        case DlmsObjectId.PCS:
                        case DlmsObjectId.Relativedensity:
                        case DlmsObjectId.Tb_reference:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.Float32 }));
                            break;
                        case DlmsObjectId.MetersitVtotErrCondCurrVal:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0003, new DlmsDataType[] { DlmsDataType.Long64Unsigned }));
                            break;
                        //---------------------------------------------------------------  C L A S S E  4  ------------------------------------
                        //case DlmsObjectId.ErrorObject:
                        case DlmsObjectId.ElectricalDemandEP_MT880:
                        case DlmsObjectId.ElectricalMaxEP_MT880:
                        case DlmsObjectId.ElectricalMaxEPExp_MT880:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0004, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
                            break;
                        //---------------------------------------------------------------  C L A S S E  5  ------------------------------------
                        case DlmsObjectId.Demand_ActivePowerExport:
                        case DlmsObjectId.Demand_ActivePowerImport:
                        case DlmsObjectId.Demand_ReactiveQI:
                        case DlmsObjectId.Demand_ReactiveQII:
                        case DlmsObjectId.Demand_ReactiveQIII:
                        case DlmsObjectId.Demand_ReactiveQIV:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0005, new DlmsDataType[] { DlmsDataType.Long64Unsigned }));
                            break;
                        //---------------------------------------------------------------  C L A S S E  7  ------------------------------------
                        case DlmsObjectId.Dbase_15:
                        case DlmsObjectId.Dbase_Billing:
                        case DlmsObjectId.Dbase_Billing_current:
                        case DlmsObjectId.Dbase_Hour:
                        case DlmsObjectId.Dbase_Day_SSM:
                        case DlmsObjectId.Dbase_Day_FiorentiniAquoNBioT:
                        case DlmsObjectId.Dbase_Hour_Fiorentini:
                        case DlmsObjectId.Dbase_Hour_FiorentiniSSM:
                        case DlmsObjectId.Dbase_Hour_FiorentinAquoNBioT:
                        case DlmsObjectId.Dbase_Day:
                        case DlmsObjectId.LoadProfileWithInterval1:
                        case DlmsObjectId.Dbase_Month:
                        case DlmsObjectId.LoadProfilePeriod1_4:
                        case DlmsObjectId.LoadProfilePeriod1_2:
                        case DlmsObjectId.Dbase_Billing_Period_Schema1:
                        case DlmsObjectId.Event_Log_Met:
                        case DlmsObjectId.Event_Log_Std:
                        case DlmsObjectId.Event_Log_Modem:          //Focus Compact e Gallus
                        case DlmsObjectId.Event_Log_Modem_Par:      //Focus Compact e Gallus
                        case DlmsObjectId.EventLog1:
                        case DlmsObjectId.EventLog2:                //Themis Plus
                        case DlmsObjectId.EventLog3:                //Themis Plus
                        case DlmsObjectId.EventLog4:                //Themis Plus
                        case DlmsObjectId.EventLogMetSsm:           //Fiorentini SSM
                        case DlmsObjectId.EventLogAlarmSsm:         //Fiorentini SSM
                        case DlmsObjectId.EventLogEarthQuakeSsm:    //Fiorentini SSM
                        case DlmsObjectId.EventLog1_ACTARIS:                //Actaris
                        case DlmsObjectId.EventLogMetEdmi:          // Edmi NBioT
                        case DlmsObjectId.EventLogSubGroup11_CONTAR:
                        case DlmsObjectId.EventLogSubGroup12_CONTAR:
                        case DlmsObjectId.EventLogSubGroup13_CONTAR:
                        case DlmsObjectId.EventLogSubGroup14_CONTAR:
                        case DlmsObjectId.EventLogSubGroup20_CONTAR:
                        case DlmsObjectId.EventLogSubGroup31_CONTAR:
                        case DlmsObjectId.EventLogSubGroup32_CONTAR:
                        case DlmsObjectId.EventLogSubGroup40_CONTAR:
                        case DlmsObjectId.EventLogSubGroup50_CONTAR:
                        case DlmsObjectId.EventLogSubGroup60_CONTAR:
                        case DlmsObjectId.LoadProfileRecordingPeriod1:
                        case DlmsObjectId.LoadProfilePeriod15_ACTARIS:
                        case DlmsObjectId.AdditionalReadoutProfile6:
                        case DlmsObjectId.AdditionalReadoutProfile7:
                        case DlmsObjectId.Electric_Dbase_Billing:
                        case DlmsObjectId.TotalEnergyCurrent_ACTARIS:
                        case DlmsObjectId.MaximumDemand1:
                        case DlmsObjectId.MaximumDemand2:
                        case DlmsObjectId.MaximumDemand3:
                        case DlmsObjectId.MaximumDemand4:
                        case DlmsObjectId.MaximumDemand5:
                        case DlmsObjectId.MaximumDemand6:
                        case DlmsObjectId.Dbase_Billing_2:
                        case DlmsObjectId.Dbase_Billing_Period_1_T1:
                        case DlmsObjectId.MetersitProprietaryEvents:
                        case DlmsObjectId.LoadProfileInformation_ACTARIS:
                        case DlmsObjectId.EventLog2_SONATA:
                        case DlmsObjectId.MetersitHourlyProfile:
                        case DlmsObjectId.MetersitCIHourlyProfile:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0007, null));
                            break;
                        case DlmsObjectId.DetectedListNotEnrolled:
                        case DlmsObjectId.DetectedListEnrolled:
                        case DlmsObjectId.WhiteList:
                        case DlmsObjectId.BlackList:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0007, new DlmsDataType[] { DlmsDataType.Array })); //CompactArray
                            break;
                        case DlmsObjectId.Dbase_Billing_Period_Schema1_L:
                        case DlmsObjectId.Dbase_Billing_Period_ACTARIS:
                        case DlmsObjectId.Dbase_Billing_Period_MT880:
                        case DlmsObjectId.Dbase_Billing_Period_EMH:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0007, new DlmsDataType[] { DlmsDataType.Array, DlmsDataType.Array }));
                            break;
                        case DlmsObjectId.BroadcastCommandQueue:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0007, new DlmsDataType[] { DlmsDataType.CompactArray }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  8  ------------------------------------
                        //case DlmsObjectId.Date_Time:
                        //    //_objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0008, new DlmsDataType[] { DlmsDataType.OctetString }));
                        //    _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0008, new DlmsDataType[] { DlmsDataType.OctetString, DlmsDataType.Long, DlmsDataType.NullData, DlmsDataType.OctetString, DlmsDataType.OctetString, DlmsDataType.Integer, DlmsDataType.Bool }));
                        //    break;
                        case DlmsObjectId.Date_Time:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0008, new DlmsDataType[] { DlmsDataType.OctetString, DlmsDataType.Long, DlmsDataType.NullData, DlmsDataType.OctetString, DlmsDataType.OctetString, DlmsDataType.Integer, DlmsDataType.Bool }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  9  ------------------------------------
                        case DlmsObjectId.Reseteventbuffer:
                        case DlmsObjectId.FunctionChangeMode:
                        case DlmsObjectId.DataBasereset:
                        case DlmsObjectId.GlobalScript:
                        case DlmsObjectId.PowerLevelSelection:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0009, new DlmsDataType[] { DlmsDataType.NullData }));
                            break;
                        //---------------------------------------------------------------  C L A S S E  11  ------------------------------------
                        case DlmsObjectId.Special_Days:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C000B, new DlmsDataType[] { DlmsDataType.OctetString }));

                            break;
                        //---------------------------------------------------------------  C L A S S E  15  ------------------------------------
                        case DlmsObjectId.CurrentAssociation:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C000F, new DlmsDataType[] { DlmsDataType.NullData }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  17  ------------------------------------
                        case DlmsObjectId.SAP_assignment:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0011, new DlmsDataType[] { DlmsDataType.Array }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  18  ------------------------------------
                        case DlmsObjectId.Imagetransfer:
                        case DlmsObjectId.ImageTransferNM:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0012, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned, DlmsDataType.BitString, DlmsDataType.DoubleLongUnsigned, DlmsDataType.Bool, DlmsDataType.Enum, DlmsDataType.Array }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  20  ------------------------------------
                        case DlmsObjectId.ActivityCalendar:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0014, new DlmsDataType[] { DlmsDataType.OctetString }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  21  ------------------------------------
                        case DlmsObjectId.OrphanedThreshold:
                        case DlmsObjectId.DaysWithoutCommsThreshold:
                        case DlmsObjectId.TamperingAttemptsThreshold:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0015, new DlmsDataType[] { DlmsDataType.Array }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  22  ------------------------------------
                        case DlmsObjectId.PushScheduler1:
                        case DlmsObjectId.PushScheduler2:
                        case DlmsObjectId.PushScheduler3:
                        case DlmsObjectId.PushScheduler4:
                        case DlmsObjectId.DisconnectControlSchedule:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0016, new DlmsDataType[] { DlmsDataType.Structure, DlmsDataType.Enum, DlmsDataType.Array }));
                            break;
                        //---------------------------------------------------------------  C L A S S E  28  ------------------------------------
                        case DlmsObjectId.AutoAnswer:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C001C, new DlmsDataType[] { DlmsDataType.Enum, DlmsDataType.Array, DlmsDataType.Enum, DlmsDataType.Unsigned, DlmsDataType.Structure }));
                            break;
                        //---------------------------------------------------------------  C L A S S E  29  ------------------------------------
                        case DlmsObjectId.AutoConnect:
                        case DlmsObjectId.AutoConnectAEM:
                            // _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C001D, new DlmsDataType[] { DlmsDataType.Structure }));
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C001D, new DlmsDataType[] { DlmsDataType.Enum, DlmsDataType.Unsigned, DlmsDataType.LongUnsigned, DlmsDataType.Array, DlmsDataType.Array }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  40  ------------------------------------
                        case DlmsObjectId.PushSetup1:
                        case DlmsObjectId.PushSetup2:
                        case DlmsObjectId.PushSetup3:
                        case DlmsObjectId.PushSetup4:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0028, new DlmsDataType[] { DlmsDataType.Array, DlmsDataType.Structure, DlmsDataType.Array, DlmsDataType.LongUnsigned, DlmsDataType.Unsigned, DlmsDataType.LongUnsigned }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  44  ------------------------------------
                        case DlmsObjectId.PPP_Setup:
                        case DlmsObjectId.NBIOT_PPP_Setup:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C002C, new DlmsDataType[] { DlmsDataType.OctetString, DlmsDataType.LongUnsigned, DlmsDataType.Structure }));
                            break;


                        //---------------------------------------------------------------  C L A S S E  45  -----------------------------------
                        case DlmsObjectId.GPRS_Setup:
                        case DlmsObjectId.NBIOT_SIM_Setup:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C002D, new DlmsDataType[] { DlmsDataType.OctetString, DlmsDataType.LongUnsigned, DlmsDataType.Structure }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  47  -----------------------------------
                        case DlmsObjectId.GSM_Diagnostic:
                            _objectsProperties.Add(DlmsObjectId.GSM_Diagnostic, new DlmsObjectProperties(DlmsClass.C002F, new DlmsDataType[] { DlmsDataType.Structure }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  62  ------------------------------------
                        case DlmsObjectId.CompactFrame01:
                        case DlmsObjectId.CompactFrame02:
                        case DlmsObjectId.CompactFrame03:
                        case DlmsObjectId.CompactFrame04:
                        case DlmsObjectId.CompactFrame05:
                        case DlmsObjectId.CompactFrame06:
                        case DlmsObjectId.CompactFrame07:
                        case DlmsObjectId.CompactFrame08:
                        case DlmsObjectId.CompactFrame09:
                        case DlmsObjectId.CompactFrame10:
                        case DlmsObjectId.CompactFrame11:
                        case DlmsObjectId.CompactFrame12:
                        case DlmsObjectId.CompactFrame13:
                        case DlmsObjectId.CompactFrame14:
                        case DlmsObjectId.CompactFrame15:
                        case DlmsObjectId.CompactFrame16:
                        case DlmsObjectId.CompactFrame17:
                        case DlmsObjectId.CompactFrame18:
                        case DlmsObjectId.CompactFrame19:
                        case DlmsObjectId.CompactFrame20:
                        case DlmsObjectId.CompactFrame21:
                        case DlmsObjectId.CompactFrame22:
                        case DlmsObjectId.CompactFrame23:
                        case DlmsObjectId.CompactFrame41:
                        case DlmsObjectId.CompactFrame47:
                        case DlmsObjectId.CompactFrame48:
                        case DlmsObjectId.CompactFrame49:
                        case DlmsObjectId.CompactFrame51:
                        case DlmsObjectId.CompactFrame61:
                        case DlmsObjectId.CompactFrame62:
                        case DlmsObjectId.CompactFrame63:
                        case DlmsObjectId.CompactFrame64:
                        case DlmsObjectId.CompactFrame65:
                        case DlmsObjectId.CompactFrame97:
                        case DlmsObjectId.CompactFrame100:
                        case DlmsObjectId.CompactFrame101:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C003E, new DlmsDataType[] { DlmsDataType.NullData }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  64  ------------------------------------
                        case DlmsObjectId.ManagementSecuritySetup:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0040, new DlmsDataType[] { DlmsDataType.NullData }));
                            break;

                        //---------------------------------------------------------------  C L A S S E  70  ------------------------------------
                        case DlmsObjectId.DisconnectControlObject:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0046, new DlmsDataType[] { DlmsDataType.Bool, DlmsDataType.Enum, DlmsDataType.Enum }));
                            break;
                        //---------------------------------------------------------------  C L A S S E  151  ------------------------------------
                        case DlmsObjectId.LTE_MONITORING:
                            _objectsProperties.Add(objectId, new DlmsObjectProperties(DlmsClass.C0097, new DlmsDataType[] { DlmsDataType.Structure, DlmsDataType.Unsigned }));
                            break;
                        default:
                            //throw new Exception(string.Format("OBIS CODE {0} non caratterizzato .. PROVVEDERE!", objectId));
                            LoggerManager.Debug("OBIS CODE {0} non caratterizzato .. VERIFICARE CHE SIA CARATTERIZZATO ALTROVE!", objectId);
                            break;
                    }
                }
            }

            public static DlmsObjectProperties GetInfo(DlmsObjectId objId)
            {
                if (_objectsProperties.ContainsKey(objId))
                    return _objectsProperties[objId];
                else
                    return null;
            }

            public static DlmsDataType GetValueDataType(DlmsObjectId objectId, DlmsAttributeId attributeId)
            {
                return GetInfo(objectId).GetAttributeDataType(attributeId);
            }
        }

        public class DlmsObjectDescriptor
        {
            public DlmsObjectDescriptor(DlmsFullObject obj, DlmsAttributeId attrib)
            {
                ObisCode = obj;
                AttribId = attrib;
            }

            public DlmsFullObject ObisCode { get; protected set; }
            public DlmsAttributeId AttribId { get; protected set; }
        }

        public abstract class AbstractCompactFrame
        {
            private byte[] Buffer;
            private int Ptr;
            public int Id { get { return Buffer[0]; } }

            protected void Init(byte[] Buffer, int? Id, int? Size)
            {
                if (Id.HasValue && Buffer[0] != Id)
                    throw new Exception($"Wrong type of Compact Frame: {Buffer[0]} instead of {Id}");
                if (Size.HasValue && Buffer.Length != Size)
                    throw new Exception($"Wrong size for Compact Frame: {Buffer.Length} instead of {Size}");
                this.Buffer = Buffer;
                Ptr = 1;
            }

            public abstract bool Extract(byte[] CompactFrame);
            public virtual byte[] Create()
            {
                throw new NotImplementedException();
            }

            /// <summary>
            /// Sposta il puntatore a x byte dalla fine
            /// </summary>
            /// <param name="offset">Numero di byte dalla fine a cui spostare il puntatore</param>
            protected void MovePointerToEnd(int offset)
            {
                Ptr = Buffer.Length - offset;
            }

            /// <summary>
            /// Effettua un controllo sun un numero consecutivo di byte e se sono tutti uguali a 0xFF, allora skippa il numero di byte indicato
            /// </summary>
            /// <param name="toCheck">Numero di byte consecutivi di cui controllare se il valore è 0xFF</param>
            /// <param name="toSkip">Numero di byte da skippare</param>
            /// <returns>True se ha effettuato lo skip, false altrimenti</returns>
            protected bool CheckAndSkip(int toCheck, int toSkip)
            {
                if (Buffer[Ptr] != 0xFF)
                    return false;

                for (int i = Ptr + 1; i < Ptr + toCheck; i++)
                {
                    if (Buffer[i] != 0xFF)
                        return false;
                }
                Ptr += toSkip;
                return true;

                //Questa parte sotto è più 'costosa' computazionalmente
                //byte[] TestBytes = new byte[toCheck];
                //Array.Copy(Buffer,Ptr,TestBytes,0,toCheck);

                //if (TestBytes.All(x => x == 0xFF))
                //{
                //    Ptr += toSkip;
                //    return true;
                //}
                //return false;
            }

            /// <summary>
            /// Fa avanzare il puntatore del numero di bytes indicato
            /// </summary>
            /// <param name="toSkip">Numero di bytes da skippare</param>
            protected void SkipBytes(int toSkip)
            {
                Ptr += toSkip;
            }


            protected UInt32? Extract_DOUBLELU()
            {
                const int LENGTH = 4;
                byte[] tmpBuffer = new byte[LENGTH];
                Array.Copy(Buffer, Ptr, tmpBuffer, 0, LENGTH);
                Ptr += LENGTH;
                Array.Reverse(tmpBuffer);
                UInt32 result = BitConverter.ToUInt32(tmpBuffer, 0);
                if (result == 0xFFFFFFFF)
                    return null;
                return result;
            }
            protected Int32? Extract_DOUBLEL()
            {
                const int LENGTH = 4;
                byte[] tmpBuffer = new byte[LENGTH];
                Array.Copy(Buffer, Ptr, tmpBuffer, 0, LENGTH);
                Ptr += LENGTH;
                Array.Reverse(tmpBuffer);
                Int32 result = BitConverter.ToInt32(tmpBuffer, 0);
                if (result == -1)
                    return null;
                return result;
            }
            protected Int16? Extract_LONG()
            {
                const int LENGTH = 2;
                byte[] tmpBuffer = new byte[LENGTH];
                Array.Copy(Buffer, Ptr, tmpBuffer, 0, LENGTH);
                Ptr += LENGTH;
                Array.Reverse(tmpBuffer);
                Int16 Result = BitConverter.ToInt16(tmpBuffer, 0);
                if (Result == -1)   //0xFF undefined
                    return null;
                return Result;
            }
            protected UInt16? Extract_ULONG()
            {
                const int LENGTH = 2;
                byte[] tmpBuffer = Buffer.Skip(Ptr).Take(LENGTH).ToArray();
                //byte[] tmpBuffer = new byte[LENGTH];
                //Array.Copy(Buffer, Ptr, tmpBuffer, 0, LENGTH);
                Ptr += LENGTH;
                Array.Reverse(tmpBuffer);
                UInt16 Result = BitConverter.ToUInt16(tmpBuffer, 0);
                if (Result == 0xFFFF)   //0xFF undefined
                    return null;
                return Result;
            }
            protected byte? Extract_UNSIGNED()
            {
                byte result = Buffer[Ptr++];
                return (result == 255) ? null : (byte?)result;
            }
            protected sbyte Extract_INTEGER()
            {
                return (sbyte)Buffer[Ptr++];
            }
            protected bool Extract_BOOL()
            {
                return (Extract_UNSIGNED() != 0);
            }
            private DateTime ExtractX_DATETIMEASOCTETSTRING()
            {
                byte x = Extract_UNSIGNED().Value;
                if (x == 12)
                {
                    string tmp = BitConverter.ToString(Buffer, Ptr, 12).Replace("-", string.Empty);
                    Ptr += 12;
                    return Dlms_DataManager.CosemOctetStringToDateTime(tmp);
                }
                if (x == 5)
                {
                    string tmp = BitConverter.ToString(Buffer, Ptr, 5).Replace("-", string.Empty);
                    Ptr += 5;
                    tmp += "00000000000000";
                    return Dlms_DataManager.CosemOctetStringToDateTime(tmp);
                }
                throw new Exception("DateTime wrong format");
            }
            protected DateTime? Extract_DATETIMEASOCTETSTRING()
            {
                DateTime tmp = ExtractX_DATETIMEASOCTETSTRING();
                if (tmp == DateTime.MaxValue)
                    return null;
                return tmp;
            }
            protected DateTime Extract_DATETIMEASOCTETSTRINGValue()
            {
                return ExtractX_DATETIMEASOCTETSTRING();
            }
            protected DateTime Extract_DATETIMESTRING()
            {
                //string tmp = BitConverter.ToString(Buffer, Ptr, 12).Replace("-", string.Empty);
                string tmp = StringByteHelper.ByteArrayToString(Buffer.Skip(Ptr).Take(12));
                Ptr += 12;
                return DataManagers.Dlms_DataManager.CosemOctetStringToDateTime(tmp);
            }
            protected byte[] Extract_OCTETSTRING()
            {
                int n = GetVariableLength();
                return Extract_OCTETSTRING(n);
            }
            protected byte[] Extract_custom_OCTETSTRING(int size)
            {
                int n = Buffer[Ptr++];
                if (n == 0xFF)
                {
                    Ptr += size;
                    return null;
                }
                if (n > 127)
                    throw new Exception("Estrazione OctetString da CF limitata (per ora) a 127 byte max");
                return Extract_OCTETSTRING(n);
            }
            protected byte[] Extract_OCTETSTRING(int n)
            {
                byte[] tmpBuffer = new byte[n];
                Array.Copy(Buffer, Ptr, tmpBuffer, 0, n);
                Ptr += n;
                return tmpBuffer;
            }
            protected bool[] Extract_BITSTRING()
            {
                int n = GetVariableLength();
                return Extract_BITSTRING(n);
            }
            protected bool[] Extract_BITSTRING(int n)
            {
                int byte_size = (n + 7) / 8;
                bool[] resultA = new bool[n];
                int q = 0;
                for (int i = 0; i < byte_size; i++)
                {
                    byte mask = Buffer[Ptr++];
                    for (int k = 0x80; k != 0; k >>= 1)
                    {
                        if (q < n)
                            resultA[q++] = (mask & k) != 0;
                    }
                }
                return resultA;

                //int byte_size = (n+7)/8;
                //byte[] tmpBuffer = new byte[byte_size];
                //Array.Copy(Buffer, Ptr, tmpBuffer, 0, byte_size);
                //Ptr += byte_size;

                //List<bool> result = new List<bool>(byte_size * 8);
                //for (int i = 0; i < byte_size; i++)
                //{
                //    for (int k = 0x80; k != 0; k >>= 1)
                //    {
                //        result.Add((tmpBuffer[i] & k) != 0);
                //    }
                //}
                //return result.Take(n).ToArray();
            }
            private int GetVariableLength()
            {
                int n = Buffer[Ptr++];
                if (n < 128)
                    return n;
                n &= 0x7F;
                if (n > 3)
                    throw new Exception("Value length > 3 byte");
                int result = 0;
                for (int i = 0; i < n; i++)
                {
                    result = (result << 8) + Buffer[Ptr++];
                }
                return result;
            }
        }
    }

    public abstract class DlmsBaseRequestData : BaseCommandFromMDM
    {
        public DlmsObjectInfo.DlmsObjectId ObjectId { get; protected set; }
        public List<DlmsObjectInfo.DlmsDataParameter> lParamList { get; protected set; }
        public bool GoOn = false;
    }
}
