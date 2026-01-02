using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public abstract class DlmsUniTsDataManagerTnv : DlmsDataManagerTnv
    {
        #region Metodi statici per la verifica delle risposte (NAK, InvokeID) =====================
        //CF 21 - Session error
        public class SessionError_CF21 : AbstractCompactFrame
        {
            public SessionError_CF21() { }
            public byte? InvokeId { get; set; }
            public byte? SessionErrorReasonCode { get; set; }
            public uint? FrameCounter_Management_Online { get; set; }
            public uint? FrameCounter_Management_Offline { get; set; }
            public uint? FrameCounter_GuarantorAuthority { get; set; }
            public uint? FrameCounter_InstallerMaintainer { get; set; }
            public uint? FrameCounter_Gateway { get; set; }

            public override bool Extract(byte[] CompactFrame)
            {
                try
                {
                    Init(CompactFrame, 21, 23);
                    InvokeId = Extract_UNSIGNED();
                    SessionErrorReasonCode = Extract_UNSIGNED();
                    FrameCounter_Management_Online = Extract_DOUBLELU();
                    FrameCounter_Management_Offline = Extract_DOUBLELU();
                    FrameCounter_GuarantorAuthority = Extract_DOUBLELU();
                    FrameCounter_InstallerMaintainer = Extract_DOUBLELU();
                    FrameCounter_Gateway = Extract_DOUBLELU();
                    return true;
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("Exception: " + ex.Message, ex);
                    return false;
                }
            }
        }

        public static bool IsNotificationResponse(DlmsReceivedData dlmsReceivedData)
        {
            return dlmsReceivedData.dlmsServiceType == DlmsServiceType.DataNotification;
        }

        public static bool IsExceptionResponse(DlmsReceivedData dlmsReceivedData)
        {
            return dlmsReceivedData.dlmsServiceType == DlmsServiceType.ExceptionResponse;
        }

        public static bool IsConfirmedServiceError(DlmsReceivedData dlmsReceivedData)
        {
            return dlmsReceivedData.dlmsServiceType == DlmsServiceType.ErrorRequest;
        }

        //[UNUSED]
        //public static bool GetCounterFromNAK(DlmsReceivedData dlmsReceivedData, out UInt32 Online, out UInt32 Offline)
        //{
        //    DlmsValueAndType x = dlmsReceivedData.dlmsValueAndType;
        //    if (x == null)
        //    {
        //        Online = Offline = 0;
        //        return false;
        //    }
        //    byte[] CompactFrame21 = (byte[])x.value;
        //    return GetCounterFromNAKByteArray(CompactFrame21, out Online, out Offline);
        //}

        //[UNUSED]
        //public static bool GetCounterFromNAKByteArray(byte[] CompactFrame21, out UInt32 Online, out UInt32 Offline)
        //{
        //    SessionError_CF21 CF_NAK = new SessionError_CF21();
        //    //CF_NAK.Extract(CompactFrame21.Skip(2).ToArray());  Lo SKIP dei primi due byte non è corretto nel caso di risposte nel PP3/PP4
        //    CF_NAK.Extract(CompactFrame21.ToArray());
        //    Online = CF_NAK.FrameCounter_Management_Online ?? 0;
        //    Offline = (CF_NAK.FrameCounter_Management_Offline ?? 0) & 0x7FFFFFFF;
        //    return true;
        //}

        public static bool IsInvocationCounterError(DlmsReceivedData dlmsReceivedData)
        {
            if (!GetCounterFromExceptionResponse(dlmsReceivedData, out uint? OnlineCounter))
                return false;
            return OnlineCounter != null;
        }

        public static bool GetCounterFromExceptionResponse(DlmsReceivedData dlmsReceivedData, out uint? FC_Online)
        {
            FC_Online = null;

            /*  Esempio di ExceptionResponse (ricavata da Book DLMS, aspettandone una reale da un dispositivo
             <ExceptionResponse>
                <StateError Value="ServiceNotAllowed" />
                <ServiceError>
                    <InvocationCounterError Value="00000001" />
                </ServiceError>
              </ExceptionResponse>
             */

            /*Il wrapper ritorna nel field data una struct del tipo:
             * <Structure Qty='0002'>
             *      <Unsigned Value='x'>                        x vale 1 o 2
             *      <Structure Qty='0002'>
             *          <Unsigned Value='y'>                    y vale da 1 a 6
             *          <DoubleLongUnsigned Value='z'>          z è il valore dell'InvocationCounterError (popolato solo se x==1 && y==6)
             *      </Structure>
             *  </Structure>
               
                ExceptionResponse ::= SEQUENCE
                {
                    state-error                        [0] IMPLICIT ENUMERATED
                    {
                        service-not-allowed                 (1),
                        service-unknown                     (2)
                    },
                    service-error                      [1] CHOICE
                    {
                        operation-not-possible              [1] IMPLICIT NULL,
                        service-not-supported               [2] IMPLICIT NULL,
                        other-reason                        [3] IMPLICIT NULL,
                        pdu-too-long                        [4] IMPLICIT NULL,
                        deciphering-error                   [5] IMPLICIT NULL,
                        invocation-counter-error            [6] IMPLICIT Unsigned32
                    }
                }*/

            try
            {
                if (dlmsReceivedData.dlmsServiceType == DlmsServiceType.ExceptionResponse)
                {
                    DlmsValueAndType[] Data = (DlmsValueAndType[])dlmsReceivedData.dlmsValueAndType.value;
                    byte StateError = (byte)Data[0].value;
                    DlmsValueAndType[] Fields = (DlmsValueAndType[])Data[1].value;
                    byte ServiceError = (byte)Fields[0].value;

                    //Se ServiceNotAllowed e InvocationCounterError estraggo il FrameCounter
                    if (StateError == (byte)DlmsStateError.ServiceNotAllowed && ServiceError == (byte)DlmsServiceError.InvocationCounterError)
                    {
                        uint FCON = (uint)Fields[1].value;  //Unsigned32
                        FC_Online = FCON;
                        LoggerManager.Info($"ExceptionResponse: StateError:ServiceNotAllowed/InvocationCounterError, FCounter = {FCON}");
                        return true;
                    }
                    else
                    {
                        LoggerManager.Debug($"ExceptionResponse: {(DlmsStateError)StateError}-{(DlmsServiceError)ServiceError}. Implicit value is null");
                        return false;
                    }
                }
                else
                {
                    LoggerManager.Warn($"ServiceType was not ExceptionResponse but {dlmsReceivedData.dlmsServiceType}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Exception getting InvocationCounter from ExceptionResponse: " + ex.Message);
                return false;
            }
        }

        public static uint? GetCounterFromExceptionResponse(DlmsReceivedData dlmsReceivedData)
        {
            GetCounterFromExceptionResponse(dlmsReceivedData, out uint? FC_Online);
            return FC_Online;
        }

        public static uint? GetCounterFromCF21(DlmsReceivedData dlmsReceivedData)
        {
            byte[] CF = (byte[])dlmsReceivedData.dlmsValueAndType.value;
            byte[] FrameCounterBytes = new byte[4];
            Array.Copy(CF, 3, FrameCounterBytes, 0, 4);
            Array.Reverse(FrameCounterBytes);
            return BitConverter.ToUInt32(FrameCounterBytes, 0);
        }


        public static int ExtractInvokeId(DlmsReceivedData dlmsReceivedData)
        {
            try
            {
                int InvokeIdAndPriority = dlmsReceivedData.InvokeId;
                return (InvokeIdAndPriority & 0x0F); //Vd GreenBook 8th pag 307
            }
            catch (Exception)
            {
                LoggerManager.Warn($"Failed to extract InvokeID from dlmsReceivedData decoded in: {dlmsReceivedData}");
                return -2;
            }
        }

        #endregion


        #region Events description ================================================================

        /// <summary>
        /// Recupera descrizione e tio di evento dal suo ID
        /// </summary>
        /// <param name="id">Identificatore dell'evento</param>
        /// <param name="logSrc">Log contenete l'evento</param>
        /// <returns>La struttura contente le informazioni. Non ritorna mai null.</returns>
        /// <remarks>Per lo standard UNI/TS gli eventi sono identificati univocamente dal loro ID, non importa che siano eventi metrologici o no.
        ///          Il campo logSrc serve solo per i dispositivi che non rispettano questo statndard</remarks>
        protected virtual EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.StandardUniTs_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        /// <summary>
        /// Contiene i nuovi eventi UNITS12 + Custom Fiorentini + Custom Digicom
        /// </summary>
        /// <param name="id"></param>
        /// <param name="logSrc"></param>
        /// <returns></returns>
        protected EgId.EInfoBase GetEventDescription_12(ushort id, LogSource logSrc)
        {
            EgId.EInfoBase Result;
            if (EventDescriptors.EventDescription_12.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        #endregion


        #region OBJECTVALUES ======================================================================

        //DlmsObjectId.BatteryResidual UNI-TS - Attr2 - double-long-unsigned
        protected override bool Store_BatteryResidual(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            uint BatteryResidualInSeconds = (uint)oResult;
            sr.MeterInfo.BatteryDataLogger = BatteryResidualInSeconds / 3600; //Tempo residuo in ore
            LoggerManager.Debug($"ID {sr.IDTLT} - Got main battery estimated residual time: {sr.MeterInfo.BatteryDataLogger} hours");
            return true;
        }

        protected override bool Store_Events(IStrategyResult sr, LogSource src, object[] vResult)
        {
            foreach (object item in vResult)
            {
                //item[0] -> <DoubleLongUnsigned Value='60A7512A' />
                //item[1] -> <LongUnsigned Value='00F0' />
                //item[2] -> <Unsigned Value='0E' />
                //item[3] -> <LongUnsigned Value='0800' />
                //item[4] -> <Structure Qty='0002'><Unsigned Value='00'/><VisibleString Value='00000000'/></Structure>
                if (item is object[])
                {
                    try
                    {
                        object[] x = item as object[];
                        MeterEvent me = new MeterEvent();
                        me.DataEvento = BaseTime.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime((uint)x[0]));
                        me.ProgressivoEvento = (ushort)x[1];
                        ushort id = (byte)x[2];
                        me.SourceQueue = (int)src;

                        DeviceEventInfoV1 EventInfo = GetEventInfoNormalized(id, src);
                        if (EventInfo != null)
                        {
                            CharacterizeEvent(me, EventInfo);
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT} Event ID {id} not found in EventsInfoMapper for source {src}");
                            me.HexEvento = id.ToString("X2");
                            EgId.EInfoBase EventInformation = GetEventDescription(id, src);
                            me.Descrizione = EventInformation.description;
                            me.InizioFine = EventInformation.fase;
                            me.GlobalID = EventInformation.globalID;
                        }

                        sr.Events.Add(me);
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT} - Exception extracting {src} event: {ex.Message}");
                    }
                }
                else
                    LoggerManager.Warn($"ID {sr.IDTLT} - Error extracting {src} events");
            }
            return true;
        }

        protected override bool Store_IM_SETUP(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;
            DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;
            DateTime schedulerTime = EpochLibrary.Unix.ToDateTime((uint)oVector[1].value);
            int duration = ((ushort)oVector[2].value) / 24; //MDM lo vuole come intero.
            string ImSetupConfiguration = SACUtils.PackDate(schedulerTime) + ";" + duration.ToString();
            (sr.CurrentDeviceConfiguration as GasMeterConfiguration).IMSetup = ImSetupConfiguration;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got current IM Setup configuration: {ImSetupConfiguration}");
            return true;
        }

        #endregion OBJECTVALUES ======================================================================


        #region Compact Frames

        public class DlmsScript
        {
            protected byte[] logical_name;
            protected ushort selector;
            public DlmsScript(string ObisCode, ushort Selector)
            {
                string[] tmp = ObisCode.Split('.');
                if (tmp.Length != 6)
                    throw new ArgumentException("ObisCode elements must be 6 not " + tmp.Length.ToString());
                logical_name = new byte[6];
                for (int i = 0; i < 6; i++)
                {
                    logical_name[i] = byte.Parse(tmp[i]);
                }
                this.selector = Selector;
            }

            public DlmsScript(byte[] data)
            {
                if (data.Length != 8)
                    throw new ArgumentException($"Wrong number of byte for a DLMS script: {data.Length}");
                logical_name = data.Take(6).ToArray();
                selector = (UInt16)((data[6] << 8) + data[7]);
            }
            public virtual List<byte> Serialize()
            {
                List<byte> Result = new List<byte>(9);
                Result.Add(6);
                Result.AddRange(logical_name);
                Result.AddRange(BitConverter.GetBytes(selector).Reverse());
                return Result;
            }

            public List<DlmsDataParameter> AsParametersList
            {
                get
                {
                    DataParametersBuilder parametersList = new DataParametersBuilder();
                    parametersList.OpenStructure();
                    parametersList.Add(logical_name);
                    parametersList.AddLongUnsigned(selector);
                    parametersList.CloseStructure();
                    return parametersList.Lista;
                }
            }
        }

        public class UniTsCustomDlmsScript : DlmsScript
        {
            public UniTsCustomDlmsScript(string ObisCode, ushort Selector) : base(ObisCode, Selector) { }
            public override List<byte> Serialize()
            {
                List<byte> Result = new List<byte>(8);
                Result.Add(7);
                Result.AddRange(logical_name);
                Result.Add((byte)selector);
                return Result;
            }
        }

        public class CompactFrames
        {
            //CF 3 - Read of Diagn. and Alarms
            public class DiagnosticInformationCF03 : AbstractCompactFrame
            {
                public ushort? CurrentDiagnostic { get; set; }
                public ushort? DailyDiagnostic { get; set; }
                public ushort? SnapshotPeriodDiagnostic { get; set; }
                public uint?[] SynchronizationRegisters { get; set; } = new uint?[3];
                public uint? AntifraudTotalizer { get; set; }
                public byte[] MetrologicalFirmwareVersion { get; set; }
                public byte[] NonMetrologicalFirmwareVersion { get; set; }
                public byte[] ActiveTariffPlan { get; set; }
                public ushort? EOBSnapshotPeriod { get; set; }
                public ushort? MetrologicalEventCounter { get; set; }

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 3, null);    //La lunghezza di default è 44 byte ma potrebbe variare per effetto delle octet-string
                        CurrentDiagnostic = Extract_ULONG();
                        DailyDiagnostic = Extract_ULONG();
                        SnapshotPeriodDiagnostic = Extract_ULONG();

                        for (int i = 0; i < 3; i++)
                        {
                            SynchronizationRegisters[i] = Extract_DOUBLELU();
                        }

                        AntifraudTotalizer = Extract_DOUBLELU();
                        MetrologicalFirmwareVersion = Extract_OCTETSTRING();
                        NonMetrologicalFirmwareVersion = Extract_OCTETSTRING();
                        ActiveTariffPlan = Extract_custom_OCTETSTRING(2);
                        EOBSnapshotPeriod = Extract_UNSIGNED();
                        MetrologicalEventCounter = Extract_ULONG();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }
            }

            //CF 9 - Valve Management
            public class ValveManagementCF09 : AbstractCompactFrame
            {
                private readonly TimeZoneHelper TimeConverter;
                public ValveManagementCF09(TimeZoneHelper BaseTime)
                {
                    this.TimeConverter = BaseTime;
                }
                public DlmsScript SingleActionSchedule { get; set; }
                public DateTime ExecutionTime { get; set; }
                public UInt16 ValveEnablePassword { get; set; }
                public UInt16 OpeningCommandDurationValidityInHours { get; set; }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 9, 26);
                        SingleActionSchedule = new DlmsScript(Extract_OCTETSTRING());
                        int ArrayQty = Extract_UNSIGNED().Value;
                        if (ArrayQty != 1)
                            throw new ArgumentException($"Only 1 element array allowed in CF9 (not {ArrayQty})");
                        byte[] time = Extract_OCTETSTRING();
                        byte[] date = Extract_OCTETSTRING();
                        ExecutionTime = TimeConverter.ConvertUTCToRemoteTime(CosemOctetStringToDate(date) + CosemOctetStringToTime(time)); //Domanda per CERAMI
                        ValveEnablePassword = Extract_ULONG().Value;
                        OpeningCommandDurationValidityInHours = Extract_ULONG().Value;
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                public override byte[] Create()
                {
                    List<byte> compactFrame = new List<byte>();
                    try
                    {
                        compactFrame.Add(9);

                        compactFrame.AddRange(SingleActionSchedule.Serialize());

                        compactFrame.Add(1);
                        //Time
                        compactFrame.Add(4);
                        compactFrame.Add((byte)ExecutionTime.Hour);
                        compactFrame.Add((byte)ExecutionTime.Minute);
                        compactFrame.Add((byte)ExecutionTime.Second);
                        compactFrame.Add(0);
                        //Date
                        compactFrame.Add(5);
                        compactFrame.AddRange(BitConverter.GetBytes((UInt16)ExecutionTime.Year).Reverse());
                        compactFrame.Add((byte)ExecutionTime.Month);
                        compactFrame.Add((byte)ExecutionTime.Day);
                        //compactFrame.Add(0xFF);
                        compactFrame.Add(Dlms_DataManager.GetUniTsDayOfWeek(ExecutionTime.DayOfWeek)); //MeterItalia non accetta il valore 0xFF come undefined

                        compactFrame.AddRange(BitConverter.GetBytes(ValveEnablePassword).Reverse());

                        compactFrame.AddRange(BitConverter.GetBytes(OpeningCommandDurationValidityInHours).Reverse());

                        compactFrame.Add(0);
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return null;
                    }
                    return compactFrame.ToArray();
                }
            }

            //CF10 e 11 - Communication Setup1
            public class PushSetupCF10_11 : AbstractCompactFrame
            {
                public class PushScheduler
                {
                    public DlmsDateTime[] ExecutionTime { get; set; }
                    public CF10_11_DlmsObjectDefinition PushObject { get; set; }
                    public CF10_11_TransportServiceType SendTransportServiceType { get; set; }
                    public byte[] SendDestination { get; set; }
                    public CF10_11_MessageType SendMessageType { get; set; }
                    public ushort RandomisationStartInterval { get; set; }
                    public byte NumberOfRetries { get; set; }
                    public ushort RepetitionDelay { get; set; }

                    public List<byte> Serialize()
                    {
                        List<byte> Result = new List<byte>(68);
                        //execution_time
                        Result.Add((byte)ExecutionTime.Length);
                        foreach (DlmsDateTime ddt in ExecutionTime)
                        {
                            Result.AddRange(ddt.AsValueForTimeString);
                            Result.AddRange(ddt.AsValueForDateString);
                        }

                        //push_object_list
                        Result.Add(1);
                        Result.AddRange(BitConverter.GetBytes(PushObject.ClassId).Reverse());
                        Result.Add((byte)PushObject.LogicalName.Length);
                        Result.AddRange(PushObject.LogicalName);
                        Result.Add((byte)PushObject.AttributeIndex);
                        Result.AddRange(BitConverter.GetBytes(PushObject.DataIndex).Reverse());

                        //send_destination_and_method
                        Result.Add((byte)SendTransportServiceType);
                        Result.Add((byte)SendDestination.Length);
                        Result.AddRange(SendDestination);
                        Result.Add((byte)SendMessageType);

                        Result.AddRange(BitConverter.GetBytes(RandomisationStartInterval).Reverse());
                        Result.Add(NumberOfRetries);
                        Result.AddRange(BitConverter.GetBytes(RepetitionDelay).Reverse());
                        return Result;
                    }

                    public override string ToString()
                    {
                        return $"Execution Time {ExecutionTime[0]} | {ExecutionTime[1]} | {ExecutionTime[2]} | {ExecutionTime[3]}, ClassId {PushObject.ClassId}, Logical Name {StringByteHelper.ByteArrayToString(PushObject.LogicalName)}, Attibute Index {PushObject.AttributeIndex}, Data Index {PushObject.DataIndex}, Transport Service {SendTransportServiceType}, Destination {StringByteHelper.ByteArrayToString(SendDestination)}, Message {SendMessageType}, Randomisation Start Interval {RandomisationStartInterval}, Number Of Retries {NumberOfRetries}, Repetition Delay {RepetitionDelay}";
                    }
                }

                public enum Tipo { CF10 = 10, CF11 }
                public PushSetupCF10_11(Tipo CF, TimeZoneHelper BaseTime)
                {
                    CFid = CF;
                }
                public PushScheduler PushSchedulerA { get; set; }
                public PushScheduler PushSchedulerB { get; set; }
                private readonly Tipo CFid;
                public override byte[] Create()
                {
                    List<byte> compactFrame = new List<byte>();
                    try
                    {
                        compactFrame.Add(CFid == Tipo.CF10 ? (byte)10 : (byte)11);
                        compactFrame.AddRange(PushSchedulerA.Serialize());
                        compactFrame.AddRange(PushSchedulerB.Serialize());
                        compactFrame.Add(0);    //Spare object
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return null;
                    }
                    return compactFrame.ToArray();
                }

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, (int)CFid, 138);
                        PushSchedulerA = ReadPushScheduler();
                        PushSchedulerB = ReadPushScheduler();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                protected PushScheduler ReadPushScheduler()
                {
                    PushScheduler Result = new PushScheduler();
                    int ArrayQty = Extract_UNSIGNED().Value;
                    if (ArrayQty != 4)
                        throw new ArgumentException($"Only 4 element array allowed in CF10 (not {ArrayQty})");
                    Result.ExecutionTime = new DlmsDateTime[ArrayQty];
                    for (int i = 0; i < ArrayQty; i++)
                    {
                        byte[] time = Extract_OCTETSTRING();
                        byte[] date = Extract_OCTETSTRING();
                        //Result.ExecutionTime[i] = TimeConverter.ConvertUTCToRemoteTime(CosemOctetStringToDate(date) + CosemOctetStringToTime(time)); //Domanda per CERAMI
                        Result.ExecutionTime[i] = new DlmsDateTime(date, time);
                    }
                    ArrayQty = Extract_UNSIGNED().Value;
                    if (ArrayQty != 1)
                        throw new ArgumentException($"Only 1 element array allowed in CF10 (not {ArrayQty})");
                    for (int i = 0; i < ArrayQty; i++)
                    {
                        Result.PushObject = new CF10_11_DlmsObjectDefinition();
                        Result.PushObject.ClassId = Extract_ULONG().Value;
                        Result.PushObject.LogicalName = Extract_OCTETSTRING();
                        Result.PushObject.AttributeIndex = base.Extract_INTEGER();
                        Result.PushObject.DataIndex = Extract_ULONG().Value;
                    }
                    Result.SendTransportServiceType = (CF10_11_TransportServiceType)(Extract_UNSIGNED() ?? 255);
                    Result.SendDestination = Extract_OCTETSTRING();
                    Result.SendMessageType = (CF10_11_MessageType)Extract_UNSIGNED();
                    Result.RandomisationStartInterval = Extract_ULONG().Value;
                    Result.NumberOfRetries = Extract_UNSIGNED().Value;
                    Result.RepetitionDelay = Extract_ULONG().Value;
                    return Result;
                }

                public override string ToString()
                {
                    int number = ((int)CFid - 10) * 2;
                    return $"Push Setup {number + 1}: {PushSchedulerA} / Push Setup {number + 2}: {PushSchedulerB}";
                }
            }

            //CF12 - Manitenance Window
            public class MaintenanceWindowsCF12 : AbstractCompactFrame
            {
                public override bool Extract(byte[] CompactFrame)
                {
                    throw new NotImplementedException("Not available");
                }

                public override byte[] Create()
                {
                    try
                    {
                        List<byte> compactFrame = new List<byte>();
                        compactFrame.Add(12);
                        compactFrame.AddRange(BitConverter.GetBytes(mcr.ChannelAccessInfo).Reverse());              // Channel
                        compactFrame.AddRange(BitConverter.GetBytes(mcr.StartTimeUnix).Reverse());                  //Start Time
                        compactFrame.AddRange(BitConverter.GetBytes(mcr.Resolution).Reverse());                     //Resolution
                        compactFrame.AddRange(BitConverter.GetBytes(mcr.NumberOfFramesInWindow).Reverse());         //NumberOfFramesInWindow
                        compactFrame.AddRange(BitConverter.GetBytes(mcr.NumberOfFramesInDrift).Reverse());          //NumberOfFramesInDrift
                        compactFrame.AddRange(BitConverter.GetBytes(mcr.NumberOfRepeat).Reverse());                 //NumberOfRepeat
                        compactFrame.AddRange(BitConverter.GetBytes(mcr.TimeBetweenRepeat).Reverse());              //TimeBetweenRepeat
                        compactFrame.Add(4);                                                                        //Windows of 4

                        int number_of_transmission_window = mcr.WindowStartTimes.Length;
                        if (number_of_transmission_window > 4)
                            throw new ArgumentException($"Superato il massimo numero di finestre di trasmissione in una finestra di manutenzione {number_of_transmission_window} invece di 4 ");

                        if (number_of_transmission_window < 4)
                        {
                            List<ushort> temp = new List<ushort>(4);
                            temp.AddRange(mcr.WindowStartTimes);
                            while (temp.Count < 4)
                                temp.Add(0);
                            mcr.WindowStartTimes = temp.ToArray();
                        }

                        compactFrame.AddRange(BitConverter.GetBytes(mcr.WindowStartTimes[0]).Reverse());              //WindowStartTimes
                        compactFrame.AddRange(BitConverter.GetBytes(mcr.WindowStartTimes[1]).Reverse());              //WindowStartTimes
                        compactFrame.AddRange(BitConverter.GetBytes(mcr.WindowStartTimes[2]).Reverse());              //WindowStartTimes
                        compactFrame.AddRange(BitConverter.GetBytes(mcr.WindowStartTimes[3]).Reverse());              //WindowStartTimes

                        compactFrame.AddRange(BitConverter.GetBytes(mcr.RepeaterOffsetTime).Reverse());               //RepeaterOffsetTime
                        compactFrame.Add((byte)mcr.SoftAddress.Length);
                        compactFrame.AddRange(mcr.SoftAddress);                                                       //SoftAddress
                        compactFrame.Add(1);                                                                          //Image Transfer Enable
                        compactFrame.Add(0);                                                                          //Spare Object

                        return compactFrame.ToArray();
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return null;
                    }
                }

                PreProtected_MaintenanceWindow mcr;
                public MaintenanceWindowsCF12(PreProtected_MaintenanceWindow MW)
                {
                    mcr = MW;
                }
            }

            //CF13 & CF22 - TransferStatus
            public abstract class TransferStatusCF : AbstractCompactFrame
            {
                public int? ImageTransferStatus { get; set; }
                public bool[] TransferredBlocksFlag { get; set; }

                public abstract int Tipo { get; }

                public abstract int[] GetMissingBlocks();

                public abstract string Progress();
            }

            //CF22 - FW Transfer Status
            public class TransferStatusCF22 : TransferStatusCF
            {
                public override int Tipo { get { return 22; } }

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 22, null);
                        ImageTransferStatus = Extract_UNSIGNED();
                        TransferredBlocksFlag = Extract_BITSTRING();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                public override int[] GetMissingBlocks()
                {
                    if (ImageTransferStatus.HasValue && ImageTransferStatus.Value != 1)
                        return new int[0];
                    List<int> result = new List<int>();
                    int q = TransferredBlocksFlag.Length;
                    for (int i = 0; i < q; i++)
                    {
                        if (!TransferredBlocksFlag[i])
                            result.Add(i);
                    }
                    return result.ToArray();
                }

                public override string Progress()
                {
                    if (TransferredBlocksFlag == null)
                        return "???";
                    int good = TransferredBlocksFlag.Count(t => t);
                    return ((double)good / (double)TransferredBlocksFlag.Length).ToString("P1");
                }

                public override string ToString()
                {
                    StringBuilder sb = new StringBuilder(TransferredBlocksFlag.Length);
                    foreach (bool item in TransferredBlocksFlag)
                    {
                        sb.Append(item ? "+" : "-");
                    }
                    return $"Transfer Status: {ImageTransferStatus}, Block Status: {sb}";
                }
            }

            //CF13 - FW Transfer Status
            public class TransferStatusCF13 : TransferStatusCF
            {
                public uint? FirstNotTransferredBlock { get; set; }
                public int? BlocksOffset { get; set; }

                public override int Tipo { get { return 13; } }

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 13, 17);
                        FirstNotTransferredBlock = Extract_DOUBLELU();
                        ImageTransferStatus = Extract_UNSIGNED();
                        BlocksOffset = Extract_UNSIGNED();
                        TransferredBlocksFlag = Extract_BITSTRING(64);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                public override int[] GetMissingBlocks()
                {
                    if (ImageTransferStatus.HasValue && ImageTransferStatus.Value != 1)
                        return new int[0];
                    if (!IsConsistent)
                    {
                        return FirstNotTransferredBlock.HasValue ? new int[] { (int)FirstNotTransferredBlock.Value } : null;
                    }
                    bool status_of_first_missing;
                    if (FirstNotTransferredBlock.HasValue)
                        status_of_first_missing = TransferredBlocksFlag[FirstNotTransferredBlock.Value % 64];
                    else
                        status_of_first_missing = true; //secondo le FAQ
                    List<int> result = new List<int>();
                    int k = BlocksOffset.Value * 64;
                    for (int i = 0; i < 64; i++)
                    {
                        if (TransferredBlocksFlag[i] == status_of_first_missing)
                            result.Add(k + i);
                    }
                    return result.ToArray();
                }

                public override string Progress()
                {
                    return (FirstNotTransferredBlock ?? 0).ToString();
                }

                /// <summary>
                /// Verifia consistenza delle indicazioni presenti nella CF13
                /// </summary>
                /// <param name="first_missing_block"></param>
                /// <param name="blocks_offset"></param>
                /// <returns></returns>
                public bool IsConsistent
                {
                    get
                    {
                        return (FirstNotTransferredBlock.HasValue && BlocksOffset.HasValue && (FirstNotTransferredBlock / 64 == BlocksOffset));
                    }
                }

                public override string ToString()
                {
                    StringBuilder sb = new StringBuilder(64);
                    foreach (bool item in TransferredBlocksFlag)
                    {
                        sb.Append(item ? "+" : "-");
                    }
                    return $"First Not Transferred Block: {FirstNotTransferredBlock}, Transfer Status: {ImageTransferStatus}, Block Status: {BlocksOffset} / {sb}";
                }
            }

            //CF13 - FW Transfer Status - Legacy version con significato dei bit come da norma pre-FAQ
            //TODO Verificare l'effettiva utilità di questa classe: è utile avere la CF13 con i bit a 'norma'? Quando viene creata la lista dei blocchi mancanti il meccanismo di Davide è in grado di interpretare correttamente i valori
            public class LegacyTransferStatusCF13 : TransferStatusCF13
            {
                public override bool Extract(byte[] CompactFrame)
                {
                    if (!base.Extract(CompactFrame))
                        return false;
                    int q = TransferredBlocksFlag.Length;
                    for (int i = 0; i < q; i++)
                    {
                        TransferredBlocksFlag[i] = !TransferredBlocksFlag[i];
                    }
                    return true;
                }
            }

            //CF14 - Get Daily Prof Response
            public class DailyLoadProfileCF14 : AbstractCompactFrame
            {
                public DataPush.DailyProfile[] DailyReading { get; set; }
                public DailyLoadProfileCF14(TimeZoneHelper BaseTime)
                {
                    TimeConverter = BaseTime;
                }
                protected TimeZoneHelper TimeConverter;

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 14, null);
                        int? ArrayQty = Extract_UNSIGNED(); //In alcune versioni FIORENTINI questo valore è la lunghezza in byte anziché il numero di eventi
                        if (!ArrayQty.HasValue)
                            throw new FormatException("Daily Load Profile is empty. CF14");
                        if (ArrayQty.Value < 0)
                            return false;

                        if (ArrayQty.Value == 0)
                        {
                            DailyReading = new DataPush.DailyProfile[0];
                            return true;
                        }

                        //Verifica di Array Qty: alcune versioni FIORENTINI (probabilmente precedenti la 2.11) sono state ricevute delle letture valide quindi dovrebbero essere a posto)
                        //inseriscono la lunghezza della PDU anziché il numero di eventi nell'array.
                        if (ArrayQty.Value == CompactFrame.Length - 2)
                        {
                            int realArrayQty = ArrayQty.Value / 14; //4+2+4+4
                            LoggerManager.Warn($"Anomaly in the CF15 size, Array Qty should be {realArrayQty} instead of {ArrayQty}");
                            ArrayQty = realArrayQty;
                        }

                        List<DataPush.DailyProfile> CollecteMeasures = new List<DataPush.DailyProfile>(ArrayQty.Value * 2);

                        for (int i = 0; i < ArrayQty; i++)
                        {
                            try
                            {
                                DataPush.DailyProfile tmp = new DataPush.DailyProfile();
                                tmp.EndOfGasDayTimestamp = TimeConverter.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0));
                                tmp.DailyDiagnostic = (Extract_ULONG() ?? 0);
                                tmp.TotVbg = Extract_DOUBLELU() ?? 0;
                                tmp.TotVag = Extract_DOUBLELU() ?? 0;
                                CollecteMeasures.Add(tmp);
                            }
                            catch (Exception ex)
                            {
                                LoggerManager.Warn($"Anomaly in the CF14 data [{LogHelper.HexFormat(CompactFrame)}]: {ex.Message}");
                                break;
                            }
                        }
                        DailyReading = CollecteMeasures.ToArray();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }
            }

            //CF15 - Get Event Response
            public class MetrologicalLogbookCF15 : AbstractCompactFrame
            {
                public class UniEvents
                {
                    public DateTime DateTime;
                    public ushort IdEvent;
                    public ushort Counter;
                    public UInt32 Diagnostic;
                    public string User;
                    public UInt32 TotVb;
                }
                public UniEvents[] Events;

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 15, null);
                        int? ArrayQty = Extract_UNSIGNED(); //In alcune versioni FIORENTINI questo valore è la lunghezza in byte anziché il numero di eventi
                        if (!ArrayQty.HasValue)
                        {
                            //Con i Metersit (MTS*036701218811, MTS*036701218808, MTS*032000669354, etc ) capita regolarmente: preferisco loggare un warning e lasciare perdere l'eccezione
                            //throw new Exception(string.Format("Metrological logbook is empty. CF15"));
                            LoggerManager.Warn("Undefined array length ");
                            return false;
                        }
                        if (ArrayQty.Value < 1)
                        {
                            //Nel caso di 0 eventi presenti Events è null.
                            //In questo caso (e solo in questo) vengono generati i dummy
                            return true;
                        }


                        //Verifica di Array Qty: alcune versioni FIORENTINI (probabilmente precedenti la 2.11) sono state ricevute delle letture valide quindi dovrebbero essere a posto)
                        //inseriscono la lunghezza della PDU anziché il numero di eventi nell'array.
                        if (ArrayQty.Value == CompactFrame.Length - 2)
                        {
                            int realArrayQty = ArrayQty.Value / 15;
                            LoggerManager.Warn($"Anomaly in the CF15 size, Array Qty should be {realArrayQty} instead of {ArrayQty}");
                            ArrayQty = realArrayQty;
                        }

                        List<UniEvents> CollectedEvents = new List<UniEvents>(ArrayQty.Value);

                        for (int i = 0; i < ArrayQty; i++)
                        {
                            // per poter gestire i casi dei samgas buggati: sono capitati casi di ArrayQty diverso dagli elementi effettivamente presenti oppure buffer che non avevano tutti i dati
                            try
                            {
                                UniEvents Event = new UniEvents();
                                Event.DateTime = EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0);
                                Event.IdEvent = Extract_UNSIGNED() ?? 0;
                                Event.Counter = Extract_ULONG() ?? 0;
                                Event.User = "[" + (Extract_UNSIGNED() ?? -1).ToString() + "] " + ExtractCurrentassociationUserName().Trim('\0');
                                Event.TotVb = Extract_DOUBLELU() ?? 0;
                                Event.Diagnostic = (uint)(Extract_LONG() ?? -1);
                                CollectedEvents.Add(Event);
                            }
                            catch (Exception ex)
                            {
                                LoggerManager.Warn($"Anomaly in the CF15 data [{LogHelper.HexFormat(CompactFrame)}]: {ex.Message}");
                                break;
                            }
                        }
                        Events = CollectedEvents.ToArray(); //In caso di "Anomaly in the CF15 data" Events potrebbe essere vuoto, mai null
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                protected virtual string ExtractCurrentassociationUserName()
                {
                    return Encoding.ASCII.GetString(Extract_OCTETSTRING());
                }
            }

            //Content of pushes
            public abstract class DataPush : AbstractCompactFrame
            {
                public class DailyProfile
                {
                    public DateTime EndOfGasDayTimestamp { get; set; }
                    public UInt16 DailyDiagnostic { get; set; }
                    public uint? TotVbg { get; set; }
                    public uint? TotVag { get; set; }
                }

                public class EventProfile
                {
                    public LogSource Source { get; set; }
                    public DateTime EventTimestamp { get; set; }
                    public ushort EventCode { get; set; }
                    public UInt16 EventNumber { get; set; }
                    public UInt32 TotVb { get; set; }
                    public UInt32 TotVa { get; set; }
                    public UInt16 Diagnostic { get; set; }
                    public Int32 Pressure { get; set; }
                    public UInt32 Temperature { get; set; }
                }

                public class EdmiEvent
                {
                    public LogSource Source { get; set; }
                    public uint? ReservedBit { get; set; }
                    public uint? MoreDataAvailable { get; set; }
                    public DateTime? EventTimestamp { get; set; }
                    public uint? EventCode { get; set; }
                }

                public class DailyProfileUniTs13 : DailyProfile
                {
                    public ulong? QbcMaxg { get; set; }
                    public ushort? QbcMaxgStatus { get; set; }
                }

                public class HourlyProfileUniTs13
                {
                    public ushort? HourlyDiag { get; set; }
                    public ushort? Qbh { get; set; }
                    public ushort? Qbh_a { get; set; }
                    public uint? HourlyTimestamp { get; set; }
                }

                /// <summary>
                /// LTE_quality_of_service
                /// </summary>
                public struct LteMonitoring
                {
                    /// <summary>Represents the signal quality as defined in 3GPP TS 36.133. </summary>
                    public byte? Rsrq { get; set; }
                    ///<summary>Represents the signal level as defined in 3GPP TS 36.133. </summary>
                    public byte? Rsrp { get; set; }
                    /// <summary>The Signal to Noise Ratio in a range from -20 dB to 50 dB </summary>
                    public byte? Snr { get; set; }
                    /// <summary>Coverage Enhancement Mode A or B in case of LTE Cat M1, CE Level 0,1 or 2 in case of LTE Cat NB1/NB2</summary>
                    public byte? Coverage { get; set; }

                    public bool HasValue => (Rsrp.HasValue && Rsrq.HasValue && Snr.HasValue && Coverage.HasValue);
                }

                public class DailyProfileH2O
                {   // Non fatto derivare da DailyProfile perchè si complicherebbe molto la parte di Store dei dati
                    public DateTime EndOfGasDayTimestamp { get; set; }
                    public UInt16 DailyDiagnostic { get; set; }
                    public double TotVbg { get; set; } //Volume giornaliero a cui è già stato applicato lo scaler
                    public double TotVag { get; set; } //Volume giornaliero in errore a cui è già stato applicato lo scaler
                    public double TotVrg { get; set; } //Volume giornaliero inverso a cui è già stato applicato lo scaler
                    public double Temp { get; set; }   //Temperatura minima giornaliera
                    public double FlowRateMax { get; set; }  //Portata max con già applicato lo scaler
                    public DateTime FlowRateMaxTimestamp { get; set; }
                    public double FlowRateMin { get; set; } //Portata min con già applicato lo scaler
                    public DateTime FlowRateMinTimestamp { get; set; }
                    public double[] HourlyArchive { get; set; }  //Portate orarie con già applicato lo scaler
                }

                #region Spare Objects

                public class SpareObjectH2O
                {
                    // CF48 & CF100 Spare Objects
                    public byte? Lenght { get; set; }
                    public sbyte? SignalStrength { get; set; } // Signal Strength in dB(available only on 00.47 – RC2 and higher)
                    public byte? SignalQuality { get; set; }
                    public sbyte? RSSI { get; set; }
                    public byte? SignalNoise { get; set; }
                    public byte[] CellID { get; set; }
                    public byte? Ecl { get; set; }
                    public ushort? ActiveTime { get; set; }
                    public ushort? NbJoinSuccess { get; set; }
                    public ushort? NbTx { get; set; }
                    public ushort? NbRx { get; set; }
                    public uint? Diagnostic { get; set; }
                    public byte[] AppVersion { get; set; }
                    public byte[] MidVersion { get; set; }
                }

                protected object ExtractSpareObject()
                {
                    SpareObjectH2O spr = new SpareObjectH2O();
                    spr.Lenght = Extract_UNSIGNED();
                    if (spr?.Lenght > 0)
                    {
                        spr.SignalStrength = Extract_INTEGER();   // 1 Byte
                        spr.SignalQuality = Extract_UNSIGNED();   // 1 Byte
                        switch (spr.Lenght)  // Troppo specifico per spostarlo nel racoglitore dei metodi di extrazione
                        {
                            case 10:
                                spr.Diagnostic = Extract_DOUBLELU();      // 4 Bytes
                                spr.AppVersion = Extract_OCTETSTRING(2);
                                spr.MidVersion = Extract_OCTETSTRING(2);
                                break;
                            case 26:
                                spr.RSSI = (sbyte)Extract_ULONG();
                                spr.SignalNoise = Extract_UNSIGNED();
                                spr.CellID = Extract_OCTETSTRING(4);
                                spr.Ecl = Extract_UNSIGNED();
                                spr.ActiveTime = Extract_ULONG();
                                spr.NbJoinSuccess = Extract_ULONG();
                                spr.NbTx = Extract_ULONG();
                                spr.NbRx = Extract_ULONG();
                                spr.Diagnostic = Extract_DOUBLELU();
                                spr.AppVersion = Extract_OCTETSTRING(2);
                                spr.MidVersion = Extract_OCTETSTRING(2);
                                break;
                            default:
                                return null;
                        }
                    }
                    return spr;
                }

                #endregion

                #region Common Watertech

                protected void ExtractCommonWatertech(int CfNumber, out double Scaler)
                {
                    NumberOfCF = CfNumber;
                    this.UtcClock = EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0);
                    PM1NetworkStatus = (byte)Extract_LONG();
                    Extract_OCTETSTRING(5);     // T3402 e T3412 e RSRQ (non usati)
                    RSRP = Extract_UNSIGNED();  //RSRP
                    Extract_OCTETSTRING(1);     // qRxlevMin (non usato)
                    MetrologicalEventCounter = Extract_ULONG() ?? 0;
                    EventCounter = Extract_ULONG();
                    if (CfNumber == 73)
                        CurrentDiagnostic = Extract_ULONG();
                    else
                        DailyDiagnostic = Extract_ULONG();
                    Scaler = Math.Pow(10, (sbyte)Extract_INTEGER());
                    Extract_UNSIGNED(); //Non usato (sempre m3)

                    //*******************************************
                    /* Come da mail di Umberto Watertech del 19-04-2023
                        In breve, nella CF gli oggetti “istantanei” si trovano con quest’ordine:
                        1.	Net volume
                        2.	Volume under alarm
                        3.	Reverse volume
                    Nell’archivio giornaliero  sia che faccia parte di una CF74 o CF75 
                        1.	Net volume
                        2.	Reverse volume
                        3.	Volume under alarm
                     */
                    TotVm = (Extract_DOUBLELU() ?? 0) * Scaler;  //Corrente
                    TotVe = (Extract_DOUBLELU() ?? 0) * Scaler;  //Corrente
                    TotVmr = (Extract_DOUBLELU() ?? 0) * Scaler; //Corrente 

                    // ********************************************
                }

                #endregion

                #region Common Fiorentini Aquo NBioT

                //protected void ExtractCommonFiorentiniAquoNBioT(DeviceFirmwareVersion version)
                //{
                //    this.UtcClock = EpochLibrary.Unix.ToDateTime((int)Extract_DOUBLELU());
                //    //UtcClock = TimeConverter.ConvertRemoteToUTC(UtcClock); // nella versione < 17 del Fiorentini Aquo NBioT l'ora è locale e non UTC

                //    TotVm = Extract_DOUBLELU() / 1000.0;
                //    CurrentDiagnostic = (UInt16)(Extract_LONG() ?? 0);
                //    TotVm_Prev = Extract_DOUBLELU() / 1000.0;
                //    TotVmr_Prev = Extract_DOUBLELU() / 1000.0;

                //    if (version.IsUnknown || Version.IsAtLeast(23))
                //        Temp = Extract_UNSIGNED() + 273.15;  // Solo nelle versioni >= 17
                //    MaxTemp_Prev = (Extract_UNSIGNED() ?? 0) + 273.15;
                //    MinTemp_Prev = (Extract_UNSIGNED() ?? 0) + 273.15;
                //    BatteryRemain = Extract_UNSIGNED() ?? 0;

                //    int numberOfDelta = Extract_UNSIGNED() ?? 0;
                //    // Archivio orario
                //    if (NumberOfCF is 3 or 4 or 5)
                //    {
                //        HourlyArchiveH2O = new double?[numberOfDelta + 1];
                //        double total = TotVm_Prev ?? 0;

                //        // Costruzione dell'array partendo dalla fine (HourlyArchiveH2O[numberOfDelta] = TotVm_Prev)
                //        for (int i = numberOfDelta; i >= 0; i--)
                //        {
                //            HourlyArchiveH2O[i] = Math.Round(total, 3);

                //            if (i > 0)
                //            {
                //                double? deltaRaw = Extract_ULONG();
                //                if (deltaRaw is not null)
                //                    total -= Math.Round(deltaRaw.Value / 1000.0, 3);
                //                else
                //                    LoggerManager.Warn($"Delta nullo all'indice {i - 1} per l'archivio orario.");
                //            }
                //        }
                //    }
                //    else // Archivio giornaliero
                //    {
                //        DailyArchives = new double?[numberOfDelta];
                //        for (int i = 0; i < numberOfDelta; i++)
                //        {
                //            DailyArchives[i] = Extract_DOUBLELU() / 1000.0;
                //        }
                //        Array.Reverse(DailyArchives);
                //    }
                //}

                protected void ExtractCommonFiorentiniAquoNBioT(DeviceFirmwareVersion version)
                {
                    this.UtcClock = EpochLibrary.Unix.ToDateTime((int)Extract_DOUBLELU());
                    //UtcClock = TimeConverter.ConvertRemoteToUTC(UtcClock); // nella versione < 17 del Fiorentini Aquo NBioT l'ora è locale e non UTC

                    TotVm = Extract_DOUBLELU() / 1000.0;
                    CurrentDiagnostic = (UInt16)(Extract_LONG() ?? 0);
                    TotVm_Prev = Extract_DOUBLELU() / 1000.0;
                    TotVmr_Prev = Extract_DOUBLELU() / 1000.0;

                    if (version.IsUnknown || version.IsAtLeast(23))  
                        Temp = Extract_UNSIGNED() + 273.15;  // Solo nelle versioni >= 17
                    MaxTemp_Prev = (Extract_UNSIGNED() ?? 0) + 273.15;
                    MinTemp_Prev = (Extract_UNSIGNED() ?? 0) + 273.15;
                    BatteryRemain = Extract_UNSIGNED() ?? 0;

                    if (version.IsUnknown || Version.IsAtLeast(39))  
                        ExtractNetworkMonitoring();
                    ExtractDataLog();
                }

                private void ExtractDataLog()
                {

                    int numberOfDelta = Extract_UNSIGNED() ?? 0;
                    // Archivio orario
                    if (NumberOfCF is 3 or 4 or 5)
                    {
                        HourlyArchiveH2O = new double?[numberOfDelta + 1];
                        double total = TotVm_Prev ?? 0;

                        // Costruzione dell'array partendo dalla fine (HourlyArchiveH2O[numberOfDelta] = TotVm_Prev)
                        for (int i = numberOfDelta; i >= 0; i--)
                        {
                            HourlyArchiveH2O[i] = Math.Round(total, 3);

                            if (i > 0)
                            {
                                double? deltaRaw = Extract_ULONG();
                                if (deltaRaw is not null)
                                    total -= Math.Round(deltaRaw.Value / 1000.0, 3);
                                else
                                    LoggerManager.Warn($"Delta nullo all'indice {i - 1} per l'archivio orario.");
                            }
                        }
                    }
                    else // Archivio giornaliero
                    {
                        DailyArchives = new double?[numberOfDelta];
                        for (int i = 0; i < numberOfDelta; i++)
                        {
                            DailyArchives[i] = Extract_DOUBLELU() / 1000.0;
                        }
                        Array.Reverse(DailyArchives);
                    }
                }

                private void ExtractNetworkMonitoring()
                {
                    Tx_Vsca = (UInt16)(Extract_LONG() ?? 0);
                    Ecl0 = (UInt16)(Extract_LONG() ?? 0);
                    Ecl1 = (UInt16)(Extract_LONG() ?? 0);
                    Ecl2 = (UInt16)(Extract_LONG() ?? 0);
                }

                #endregion

                #region Extract Common Edmi
                protected void ExtractCommonEdmiEvent(DateTime UtcClock)
                {
                    EventNumber = Extract_UNSIGNED() ?? 0;
                    EventArray = new List<EdmiEvent>();
                    for (int i = 0; i < EventNumber; i++)
                    {
                        var value = Extract_DOUBLELU();
                        EdmiEvent edmiEvent = new EdmiEvent
                        {
                            ReservedBit = (value >> 31) & 0x01,
                            MoreDataAvailable = (value >> 30) & 0x01,
                            EventTimestamp = UtcClock.AddSeconds(-(((value >> 13) & 0x1FFFF).Value)),
                            EventCode = value & 0X1FFFF
                        };
                        EventArray.Add(edmiEvent);
                    }
                    FirstEventBeforeArray = Extract_DOUBLELU() ?? 0;   // Id of log event before first event on array mi serve?? Clyde
                    LastEventBeforeArray = Extract_DOUBLELU() ?? 0;   // Id of last log event before first event on array mi serve?? Clyde
                }

                #endregion

                #region Valve State

                protected void ReadValveState()
                {
                    uint? DisconnectControl_OutputState = Extract_UNSIGNED();
                    uint? DisconnectControl_ControlState = Extract_UNSIGNED();
                    //Il controlstate e outputState devono essere entrambi specificati altrimenti lo stato della valvola non ha validità
                    if (DisconnectControl_OutputState != null && DisconnectControl_ControlState != null)
                    {
                        Valve = new ValveStatusGroup();
                        Valve.valveStatus = OutputState(DisconnectControl_OutputState.Value);
                        Valve.controlState = ControlState(DisconnectControl_ControlState.Value);
                    }
                }

                private ControlState ControlState(uint state)
                {
                    if (state >= 3)
                    {
                        throw new ArgumentOutOfRangeException($"ControlState ({state})");
                    }
                    return (ControlState)state;
                }

                private ValveStatus OutputState(uint state)
                {
                    if (state > 1)
                    {
                        throw new ArgumentOutOfRangeException($"OutputState ({state})");
                    }

                    return state == 0 ? ValveStatus.DISCONNECTED : ValveStatus.CONNECTED;
                }

                #endregion

                protected DataPush(TimeZoneHelper BaseTime)
                {
                    this.TimeConverter = BaseTime;
                }
                //Comune
                protected TimeZoneHelper TimeConverter;
                //CF01
                public List<EventProfile> Events;
                public ushort? CurrentDiagnostic;
                public ushort? AlarmCounter;

                //CF17
                public DateTime UtcClock;
                public byte? PM1NetworkStatus;
                public ValveStatusGroup Valve;
                public ushort MetrologicalEventCounter;

                public DailyProfile[] DailyReading;
                public DateTime? EndOfGasDayTimestamp;
                //public UInt16 DailyDiagnostic;
                //public UInt32 TotVbg;
                //public UInt32 TotVag;

                /// <summary>
                /// 7-0:0.1.0.255 Tale registro mantiene memoria del numero di voci scritte nel Billing / Snapshot Period Profile a partire dalla prima installazione del GdM.
                /// </summary>
                public byte? SnapshotCounter;
                //public int OFG { get { return DailyReading.Length == 0 ? TimeConverter.OFG.Hours : (DailyReading[0].EndOfGasDayTimestamp + TimeSpan.FromMinutes(10)).Hour; } }                //Recupero OFG: se il timestamp è compreso tra (X-1):50:00 e (X):50:00 l'OFG viene dichiarata essere X
                //public int OFG { get { return TimeConverter.OFG.Hours; } }
                //CF18
                public uint? TotVb;
                public uint? TotVme;
                //CF19
                public uint? TotVbF1;
                public uint? TotVbF2;
                public uint? TotVbF3;
                public uint? QbcMax;
                public DateTime? QbcMaxTimestamp;
                //CF20
                //DateTime EndBillingPeriod;
                public DateTime? SnapshotTimeStamp;
                public ushort? PFDiagnostic;
                public byte? SnapshotReasonCode;
                public byte? PfSnapshotCounter;   //E' il reale counter dell'ultimo EoB, in genere è -1 del counter che arriva con le CF, sarebbe l'indice da usare per l'accesso selettivo del buffer
                public uint? TotVbPF;
                public uint? TotVbF1PF;
                public uint? TotVbF2PF;
                public uint? TotVbF3PF;
                public uint? TotVmePF;
                public byte[] ActiveTariffPlan;
                //CF47
                public ushort? EventCounter;
                public ushort? DailyDiagnostic;
                public uint? FrameCounter_OnLine;
                public DailyProfileH2O[] DailyReadingH2O;

                // CF48 SpareObject
                public object SpareObj { get; set; }

                //CF74 Sonata H2O
                public double? TotVm;  //Volume misurato istantaneo a cui è già stato applicato lo scaler
                public double? TotVe;  //Volume misurato istantaneo a cui è già stato applicato lo scaler
                public double? TotVmr; //Volume inverso istantaneo a cui è già stato applicato lo scaler
                public byte DailyLoadProfileQuantity;
                public byte? RSRP;    //Represents the signal level as defined in 3GPP TS 24.301 V13.4.0 (2016-01)

                //CF97 e CF63/64
                public ushort?[] ConsumiOrari;
                public ushort?[] DiagnosticaOraria;

                //CF100 Siconia H2O
                public double? Temp;   //Temperatura Istantanea 

                // Fiorentini Aquo NBioT
                public double? MaxTemp_Prev { get; set; } // Previous day
                public double? MinTemp_Prev { get; set; } // Previous day
                public double? TotVm_Prev { get; set; }   // Previous day
                public double? TotVmr_Prev { get; set; }  // Previous day
                public double? BatteryRemain { get; set; }
                public DeviceFirmwareVersion Version { get; set; }
                public double?[] DailyArchives { get; set; }
                public ushort? Tx_Vsca { get; set; }
                public ushort? Ecl0 { get; set; }
                public ushort? Ecl1 { get; set; }
                public ushort? Ecl2 { get; set; }

                //CF101 Siconia H2O
                public double?[] HourlyArchiveH2O { get; set; }

                public int NumberOfCF;

                // CF 11 Edmi NBioT
                public byte[] FmwVersion { get; set; }
                public byte? SignalQuality { get; set; }
                public byte? BatteryCapacity { get; set; }
                public ushort Location { get; set; }
                public ushort? CellId { get; set; }
                public List<EdmiEvent> EventArray;
                public int EventNumber { get; set; }
                public UInt32 FirstEventBeforeArray { get; set; }
                public UInt32 LastEventBeforeArray { get; set; }

                public static DataPush Extract(byte[] Payload, TimeZoneHelper BaseTime)
                {
                    DataPush compactFrame;
                    switch (Payload[0])
                    {
                        case 1: //FIORENTINI_SSM_ICON250_LTE
                            compactFrame = new DataPushCF01(BaseTime);
                            break;
                        case 2: //FIORENTINI_SSM_ICON250_LTE
                            compactFrame = new DataPushCF02(BaseTime);
                            break;
                        case 3: //FIORENTINI_SSM_ICON250_LTE
                            compactFrame = new DataPushCF03(BaseTime);
                            break;
                        case 10: //EDMI_NBIOT
                            compactFrame = new DataPushCf10(BaseTime);
                            break;
                        case 11: //EDMI NBIOT
                            compactFrame = new DataPushCf11(BaseTime);
                            break;
                        case 17:
                            compactFrame = new DataPushCF17(BaseTime);
                            break;
                        case 18:
                            compactFrame = new DataPushCF18(BaseTime);
                            break;
                        case 19:
                            compactFrame = new DataPushCF19(BaseTime);
                            break;
                        case 20:
                            compactFrame = new DataPushCF20(BaseTime);
                            break;
                        case 24:
                            compactFrame = new DataPushCF24(BaseTime);
                            break;
                        case 25: //EDMI NBIO
                            compactFrame = new DataPushCf25(BaseTime);
                            break;
                        case 40:
                            compactFrame = new PanasonicDataPushCF40(BaseTime);
                            break;
                        case 41:
                            compactFrame = new PanasonicDataPushCF41(BaseTime);
                            break;
                        case 47:
                            compactFrame = new DataPushCF47(BaseTime);
                            break;
                        case 48:
                            compactFrame = new DataPushCF48(BaseTime);
                            break;
                        case 49:
                            compactFrame = new DataPushCF49(BaseTime);
                            break;
                        case 51:
                            compactFrame = new DataPushCF51(BaseTime);
                            break;
                        case 73:
                            compactFrame = new DataPushCF73(BaseTime);
                            break;
                        case 74:
                            compactFrame = new DataPushCF74(BaseTime);
                            break;
                        case 95:
                            compactFrame = new DataPushCF95(BaseTime);
                            break;
                        case 97:
                            compactFrame = new DataPushCF97(BaseTime);
                            break;
                        default:
                            throw new ArgumentException($"Compact frame {Payload[0]} not implemented yet", "Payload");
                    }
                    return compactFrame.Extract(Payload) ? compactFrame : null;
                }

                /// <summary>
                /// Legge un captured_object dell'OBIS Snapshot Period Data. Nella base perchè usata dalla CF49 e dalla CF65
                /// </summary>
                protected void ReadSnapshotPeriodData()
                {
                    uint? UnixTimeEndOfBillingPeriod = Extract_DOUBLELU();
                    if (UnixTimeEndOfBillingPeriod.HasValue)
                    {
                        SnapshotTimeStamp = TimeConverter.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(UnixTimeEndOfBillingPeriod.Value));
                    }
                    PFDiagnostic = Extract_ULONG(); //DUMMY: il valore verrà sovrascritto con quello corretto nel metodo successivo (ReadPart20b)
                    SnapshotReasonCode = Extract_UNSIGNED();
                    PfSnapshotCounter = Extract_UNSIGNED();
                    TotVbPF = Extract_DOUBLELU();
                    TotVbF1PF = Extract_DOUBLELU();
                    TotVbF2PF = Extract_DOUBLELU();
                    TotVbF3PF = Extract_DOUBLELU();
                    TotVmePF = Extract_DOUBLELU();
                    QbcMax = Extract_DOUBLELU();
                    QbcMaxTimestamp = Extract_DATETIMEASOCTETSTRING();
                    PFDiagnostic = Extract_ULONG();     //Diagnostica di PF il valore precedente che adesso viene sovrascritto è quello Corrente mentre quello interessante è solo quello di fine periodo
                    ActiveTariffPlan = Extract_OCTETSTRING();
                }
            }

            #region Implementazioni DataPush

            public class DataPushCF17 : DataPush
            {
                public DataPushCF17(TimeZoneHelper BaseTime)
                    : base(BaseTime)
                { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 17, null);
                        NumberOfCF = 17;
                        ReadPart17a();
                        ReadPart17b(1);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                protected void ReadPart17a()
                {
                    this.UtcClock = EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0);
                    PM1NetworkStatus = Extract_PM1NetworkStatus();
                    ReadValveState();
                    MetrologicalEventCounter = Extract_ULONG() ?? 0;
                }

                protected virtual byte? Extract_PM1NetworkStatus()
                {
                    return Extract_UNSIGNED();
                }

                protected void ReadPart17b(int n)
                {
                    DailyReading = new DailyProfile[n];
                    DailyReading[0] = ReadPart17Core();
                    SnapshotCounter = Extract_UNSIGNED();
                }

                protected DailyProfile ReadPart17Core()
                {
                    DailyProfile DailyReading = null;
                    uint? x = Extract_DOUBLELU();
                    if (x.HasValue)
                    {
                        DailyReading = new DailyProfile();
                        DailyReading.EndOfGasDayTimestamp = TimeConverter.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(x.Value));
                        ////Diagnostica con lo stato
                        ////Vedi 6.4.14.2 di UNI/TS 11291-11-2
                        ////B0 Sincronizzazione orologio fallita
                        ////B1 Generico - riservato al fabbricante
                        ////B2 Errore generico apparato / Grave errore software
                        ////B3 Errore di memoria
                        ////B4 Copia del bit meno significativo del registro UNI/TS Device Status
                        ////B5 Livello batteria minore del 10% (se applicabile)
                        ////B6 Rilevata manomissione (tamper)
                        ////B7 Ora legale attiva
                        DailyReading.DailyDiagnostic = (ushort)(Extract_LONG() ?? 0);
                        DailyReading.TotVbg = Extract_DOUBLELU();
                        DailyReading.TotVag = Extract_DOUBLELU();
                    }
                    return DailyReading;
                }
                public override string ToString()
                {
                    return $"Clock (UTC) {this.UtcClock} / (SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(this.UtcClock)}, OutputState {(Valve?.valveStatus.Value.ToString() ?? "NotSpecified")}, ControlState {(Valve?.controlState.Value.ToString() ?? "NotSpecified")}, MetrologicalEventCounter {MetrologicalEventCounter}, EndOfGasDay (Remote) {DailyReading[0].EndOfGasDayTimestamp}, DailyDiagnostic 0x{DailyReading[0].DailyDiagnostic:X}, TotVbg {DailyReading[0].TotVbg}, TotVmeg {DailyReading[0].TotVag}, SnapshotCounter {SnapshotCounter}";
                }
            }

            public class DataPushCF18 : DataPushCF17
            {
                public DataPushCF18(TimeZoneHelper BaseTime) : base(BaseTime) { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 18, null);
                        NumberOfCF = 18;
                        ReadPart17a();
                        ReadPart18();
                        ReadPart17b(1);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }
                protected void ReadPart18()
                {
                    TotVb = Extract_DOUBLELU();
                    TotVme = Extract_DOUBLELU();
                }
                public override string ToString()
                {
                    return base.ToString() + $", TotVb {TotVb}, TotVme {TotVme}";
                }
            }

            public class DataPushCF19 : DataPushCF18
            {
                public DataPushCF19(TimeZoneHelper BaseTime) : base(BaseTime) { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 19, null);
                        NumberOfCF = 19;
                        ReadPart17a();
                        ReadPart18();
                        ReadPart19a();
                        ReadPart17b(1);
                        ReadPart19b();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }
                protected void ReadPart19a()
                {
                    TotVbF1 = Extract_DOUBLELU();
                    TotVbF2 = Extract_DOUBLELU();
                    TotVbF3 = Extract_DOUBLELU();
                }
                protected void ReadPart19b()
                {
                    QbcMax = Extract_DOUBLELU();
                    QbcMaxTimestamp = Extract_DATETIMEASOCTETSTRING();
                }
                public override string ToString()
                {
                    return base.ToString() + $", TotVbF1 {TotVbF1}, TotVbF2 {TotVbF2}, TotVbF3 {TotVbF3}, QbMax {QbcMax}, QbMaxTime {QbcMaxTimestamp}";
                }
            }
            public class DataPushCF20 : DataPushCF19
            {
                public DataPushCF20(TimeZoneHelper BaseTime) : base(BaseTime) { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 20, null);
                        NumberOfCF = 20;
                        BonificaPerAEM(CompactFrame);
                        ReadPart17a();
                        ReadPart18();
                        ReadPart19a();
                        ReadPart17b(1);
                        ReadPart20a();
                        ReadPart19b();
                        ReadPart20b();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }
                protected void ReadPart20a()
                {
                    uint? UnixTimeEndOfBillingPeriod = Extract_DOUBLELU();
                    if (UnixTimeEndOfBillingPeriod.HasValue)
                    {
                        SnapshotTimeStamp = TimeConverter.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(UnixTimeEndOfBillingPeriod.Value));
                    }
                    PFDiagnostic = Extract_ULONG(); //DUMMY: il valore verrà sovrascritto con quello corretto nel metodo successivo (ReadPart20b)
                    SnapshotReasonCode = Extract_UNSIGNED();
                    PfSnapshotCounter = Extract_UNSIGNED();
                    TotVbPF = Extract_DOUBLELU();
                    TotVbF1PF = Extract_DOUBLELU();
                    TotVbF2PF = Extract_DOUBLELU();
                    TotVbF3PF = Extract_DOUBLELU();
                    TotVmePF = Extract_DOUBLELU();
                }
                protected void ReadPart20b()
                {
                    PFDiagnostic = Extract_ULONG();     //Diagnostica di PF il valore precedente che adesso viene sovrascritto è quello Corrente mentre quello interessante è solo quello di fine periodo
                    ActiveTariffPlan = Extract_OCTETSTRING(); //???? OBIS sconosciuto ma assimilabile al pianotariffario
                }
                public override string ToString()
                {
                    StringBuilder result = new StringBuilder(base.ToString());
                    result.Append($", PfDiagnostic {PFDiagnostic}, ");
                    result.Append($"SnapshotReasonCode {SnapshotReasonCode}, ");
                    result.Append($"PfSnapshotCounter {PfSnapshotCounter}, ");
                    result.Append($"TotVb_pf {TotVbPF}, ");
                    result.Append($"TotVbF1_pf {TotVbF1PF}, ");
                    result.Append($"TotVbF2_pf {TotVbF2PF}, ");
                    result.Append($"TotVbF3_pf {TotVbF3PF}, ");
                    result.Append($"TotVme_pf {TotVmePF}, ");
                    if (ActiveTariffPlan != null && ActiveTariffPlan.Length == 2)
                        result.Append($"ActiveTariffPlan {ActiveTariffPlan[0]}.{ActiveTariffPlan[1]}");
                    return result.ToString();
                }
                private void BonificaPerAEM(byte[] buffer)
                {
                    if (buffer[92] == 255)
                        buffer[92] = 2;
                    if (buffer[95] == 255)
                        buffer[95] = 0;
                }
            }
            public class DataPushCF24 : DataPushCF17      //Implementata da EDMI
            {
                public DataPushCF24(TimeZoneHelper BaseTime) : base(BaseTime) { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 24, null);
                        NumberOfCF = 24;
                        ReadPart17a();
                        ReadPart17b(4);
                        DailyReading[1] = ReadPart17Core();
                        DailyReading[2] = ReadPart17Core();
                        DailyReading[3] = ReadPart17Core();
                        if (DailyReading.Any(t => t == null))
                            DailyReading = DailyReading.Where(t => t != null).ToArray();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }
                public override string ToString()
                {
                    StringBuilder sb = new StringBuilder(base.ToString());
                    for (int i = 1; i < 4; i++)
                    {
                        sb.Append($", Day -{i}: {DailyReading[i].EndOfGasDayTimestamp} {DailyReading[i].TotVbg}/{DailyReading[i].TotVag}/{DailyReading[i].DailyDiagnostic}");
                    }
                    return sb.ToString();
                }
            }

            //CF 40 Panasonic
            public class PanasonicDataPushCF40 : DataPush
            {
                public DateTime firstSampleClosureTime;

                public PanasonicDataPushCF40(TimeZoneHelper BaseTime) : base(BaseTime)
                {
                }

                public override bool Extract(byte[] CompactFrame)
                {
                    Init(CompactFrame, 40, null);
                    this.UtcClock = EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0);
                    PM1NetworkStatus = Extract_UNSIGNED();

                    DailyReading = new DailyProfile[1];
                    DailyReading[0] = new DailyProfile();
                    DailyReading[0].EndOfGasDayTimestamp = TimeConverter.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0));
                    firstSampleClosureTime = DailyReading[0].EndOfGasDayTimestamp/*.AddHours(1)*/;
                    ////Diagnostica con lo stato
                    ////Vedi 6.4.14.2 di UNI/TS 11291-11-2
                    ////B0 Sincronizzazione orologio fallita
                    ////B1 Generico - riservato al fabbricante
                    ////B2 Errore generico apparato / Grave errore software
                    ////B3 Errore di memoria
                    ////B4 Copia del bit meno significativo del registro UNI/TS Device Status
                    ////B5 Livello batteria minore del 10% (se applicabile)
                    ////B6 Rilevata manomissione (tamper)
                    ////B7 Ora legale attiva
                    DailyReading[0].DailyDiagnostic = (ushort)Extract_LONG();
                    //SnapshotCounter = Extract_UNSIGNED();                           //<--- Questo è l'intruso che infastidisce
                    DailyReading[0].TotVbg = Extract_DOUBLELU();

                    ////Nei panasonic ricevo solo 24 bytes
                    //int numbOfSamples = remainingBytes / 2;
                    //ConsumiOrari = new UInt16?[numbOfSamples];
                    //DiagnosticaOraria = new UInt16?[numbOfSamples];
                    //for (int i = 0; i < numbOfSamples; i++)
                    //    ConsumiOrari[i] = Extract_ULONG();

                    //Nei panasonic ricevo solo 24 bytes.
                    //Secondo la email di Yusuke di mercoledì 15/12/2021 08:23 
                    //I campioni vanno dal più vecchio al più recente 
                    //E partono dalla mezzanotte

                    // 00     00:00 - 01:00
                    // 00     01:00 - 02:00
                    // 00     02:00 - 03:00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00
                    // 00   22:00 - 23:00
                    // 00   23:00 - 24:00

                    int numbOfSamples = 24;
                    ConsumiOrari = new ushort?[numbOfSamples];
                    DiagnosticaOraria = new ushort?[numbOfSamples];
                    for (int i = 0; i < numbOfSamples; i++)
                        ConsumiOrari[i] = Extract_UNSIGNED();

                    return true;
                }
            }

            //CF 41 Panasonic
            public class PanasonicDataPushCF41 : DataPush
            {
                public PanasonicDataPushCF41(TimeZoneHelper BaseTime) : base(BaseTime)
                {
                }

                public override bool Extract(byte[] CompactFrame)
                {
                    Init(CompactFrame, 41, null);
                    //Il primo timestamp è quello di ricezione della push
                    this.UtcClock = EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0);
                    //PM1NetworkStatus = Extract_PM1NetworkStatus();
                    PM1NetworkStatus = Extract_UNSIGNED();
                    //Il secondo timestamp è quello a cui è stato staccato il totalizzatore istantaneo.
                    //Mi interessa questo.
                    this.UtcClock = EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0);
                    ////Diagnostica con lo stato
                    ////Vedi 6.4.14.2 di UNI/TS 11291-11-2
                    ////B0 Sincronizzazione orologio fallita
                    ////B1 Generico - riservato al fabbricante
                    ////B2 Errore generico apparato / Grave errore software
                    ////B3 Errore di memoria
                    ////B4 Copia del bit meno significativo del registro UNI/TS Device Status
                    ////B5 Livello batteria minore del 10% (se applicabile)
                    ////B6 Rilevata manomissione (tamper)
                    ////B7 Ora legale attiva
                    DailyDiagnostic = (ushort)(Extract_LONG() ?? 0);
                    TotVb = Extract_DOUBLELU();
                    return true;
                }
            }

            //CF41 - PushSetup UNITS -12 
            public class PushSetupCF41 : PushSetupCF10_11
            {
                private TimeZoneHelper TimeConverter;
                public PushSetupCF41(TimeZoneHelper BaseTime) : base(Tipo.CF10, BaseTime)
                {
                    TimeConverter = BaseTime;
                    PushSchedulerA = new PushScheduler();
                    PushSchedulerB = new PushScheduler();
                    PushSchedulerC = new PushScheduler();
                    PushSchedulerD = new PushScheduler();
                }

                public PushScheduler PushSchedulerC;
                public PushScheduler PushSchedulerD;

                public override byte[] Create()
                {
                    List<byte> compactFrame = new List<byte>();
                    try
                    {
                        compactFrame.Add((byte)41);
                        compactFrame.AddRange(PushSchedulerA.Serialize());
                        compactFrame.AddRange(PushSchedulerB.Serialize());
                        compactFrame.AddRange(PushSchedulerC.Serialize());
                        compactFrame.AddRange(PushSchedulerD.Serialize());
                        compactFrame.Add(0);    //Spare object
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return null;
                    }
                    return compactFrame.ToArray();
                }

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 41, null);
                        PushSchedulerA = ReadPushScheduler();
                        PushSchedulerB = ReadPushScheduler();
                        PushSchedulerC = ReadPushScheduler();
                        PushSchedulerD = ReadPushScheduler();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                public override string ToString()
                {
                    return $"Push Setup 1: {PushSchedulerA} / Push Setup 2: {PushSchedulerB} / Push Setup 3: {PushSchedulerC} / Push Setup 4: {PushSchedulerD}";
                }

                public enum SchedulerType
                {
                    PushSchedulerA,
                    PushSchedulerB,
                    PushSchedulerC,
                    PushSchedulerD,
                }

                public PushScheduler TakePushScheduler(SchedulerType Type)
                {
                    switch (Type)
                    {
                        case SchedulerType.PushSchedulerA:
                            return PushSchedulerA;
                        case SchedulerType.PushSchedulerB:
                            return PushSchedulerB;
                        case SchedulerType.PushSchedulerC:
                            return PushSchedulerC;
                        default:
                            return PushSchedulerD;
                    }
                }

                /// <summary>
                /// Da usare quando vanno creati i comandi separati per i PushScheduler
                /// </summary>
                /// <param name="Type"></param>
                /// <returns></returns>
                public DataParametersBuilder BuildParametersForScheduler(SchedulerType Type)
                {
                    PushScheduler Ps = TakePushScheduler(Type);
                    DataParametersBuilder listaParametri = new DataParametersBuilder();
                    listaParametri.OpenArray();
                    for (int i = 0; i < Ps.ExecutionTime.Length; i++)
                    {
                        if (Ps.ExecutionTime[i] != null)
                        {
                            listaParametri.OpenStructure();
                            listaParametri.Add(Ps.ExecutionTime[i].AsValueForTimeType);
                            listaParametri.Add(Ps.ExecutionTime[i].AsValueForDateType);
                            listaParametri.CloseStructure();
                        }
                    }
                    listaParametri.CloseArray();
                    return listaParametri;
                }

                /// <summary>
                /// Da usare quando va creato il comando di RandomisationStartInterval
                /// </summary>
                /// <param name="Type"></param>
                /// <returns></returns>
                public DataParametersBuilder BuildParametersForRandomisationStartInterval(SchedulerType Type)
                {
                    PushScheduler Ps = TakePushScheduler(Type);
                    DataParametersBuilder listaParametri = new DataParametersBuilder();
                    listaParametri.AddLongUnsigned(Ps.RandomisationStartInterval);
                    return listaParametri;
                }

                /// <summary>
                /// Da usare quando va creato il comando di RepetitionDelay
                /// </summary>
                /// <param name="Type"></param>
                /// <returns></returns>
                public DataParametersBuilder BuildParameterForRepetitionDelay(SchedulerType Type)
                {
                    PushScheduler Ps = TakePushScheduler(Type);
                    DataParametersBuilder listaParametri = new DataParametersBuilder();
                    listaParametri.AddLongUnsigned(Ps.RepetitionDelay);
                    return listaParametri;
                }

                /// <summary>
                /// Da usare quando va creato il comando di NumberOfRetry
                /// </summary>
                /// <param name="Type"></param>
                /// <returns></returns>
                public DataParametersBuilder BuildParameterForNumberOfRetry(SchedulerType Type)
                {
                    PushScheduler Ps = TakePushScheduler(Type);
                    DataParametersBuilder listaParametri = new DataParametersBuilder();
                    listaParametri.AddUnsigned(Ps.NumberOfRetries);
                    return listaParametri;
                }

                /// <summary>
                /// Da usare quando va creato il comando di PushObjectList
                /// </summary>
                /// <param name="Type"></param>
                /// <returns></returns>
                public DataParametersBuilder BuildParameterForPushObjectList(SchedulerType Type, byte? CF)
                {
                    //PushScheduler Ps = TakePushScheduler(Type);
                    DataParametersBuilder listaParametri = new DataParametersBuilder();
                    listaParametri.OpenArray();
                    listaParametri.OpenStructure();
                    listaParametri.AddLongUnsigned(62);
                    listaParametri.AddOctetString("00004200" + (CF?.ToString("X2") ?? "30") + "FF"); //Se CF null --> CF48
                    listaParametri.AddInteger(2);
                    listaParametri.AddLongUnsigned(0);
                    listaParametri.CloseStructure();
                    listaParametri.CloseArray();
                    return listaParametri;
                }

                /// <summary>
                /// La CF programmata per questo PushSetup sarà la CF48
                /// </summary>
                /// <param name="Type"></param>
                /// <returns></returns>
                public DataParametersBuilder BuildParameterForPushObjectList(SchedulerType Type)
                {
                    return BuildParameterForPushObjectList(Type, null);
                }
            }

            public class DataPushCF47 : DataPushCF17
            {
                public DataPushCF47(TimeZoneHelper BaseTime)
                    : base(BaseTime)
                { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 47, null);
                        NumberOfCF = 47;
                        ReadPart17a();
                        ReadPart47a();
                        ReadPart47b();
                        ReadPart47c();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error($"Exception: {ex.Message}");
                        return false;
                    }
                }

                protected override byte? Extract_PM1NetworkStatus()
                {
                    return (byte)Extract_LONG(); //Nota: al momento gli 8 bit più significativi sono lasciati per usi futuri quindi questa conversione è lecita
                }

                protected void ReadPart47a()
                {
                    EventCounter = Extract_ULONG();
                    DailyDiagnostic = Extract_ULONG();
                    TotVb = Extract_DOUBLELU();
                    TotVme = Extract_DOUBLELU();
                }
                protected void ReadPart47b()
                {
                    SnapshotCounter = Extract_UNSIGNED();
                }

                protected void ReadPart47c()
                {
                    FrameCounter_OnLine = Extract_DOUBLELU();
                    //SpareObject = ...
                }
                public override string ToString()
                {
                    return $"Clock (UTC) {this.UtcClock} / (SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(this.UtcClock)}, OutputState {Valve?.valveStatus.Value.ToString() ?? "NotSpecified"}, ControlState {Valve?.controlState.Value.ToString() ?? "NotSpecified"}, MetrologicalEventCounter {MetrologicalEventCounter}, EventCounter {EventCounter}, DailyDiagnostic 0x{DailyDiagnostic:X}, TotVbg {TotVb}, TotVmeg {TotVme}, SnapshotCounter {SnapshotCounter}, FC Online {FrameCounter_OnLine}";
                }

            }
            public class DataPushCF48 : DataPushCF47
            {
                public DataPushCF48(TimeZoneHelper BaseTime)
                    : base(BaseTime)
                { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 48, null);
                        NumberOfCF = 48;
                        ReadPart17a();
                        ReadPart47a();
                        ReadPart48();
                        ReadPart47b();
                        ReadPart47c();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error($"Exception: {ex.Message}");
                        return false;
                    }
                }

                protected void ReadPart48()
                {
                    int n = Extract_UNSIGNED().Value;  //Potrebbe mai essere null?
                    DailyReading = new DailyProfile[n];
                    for (int i = 0; i < n; i++)
                    {
                        DailyReading[i] = ReadPart17Core();
                    }
                    if (DailyReading.Any(t => t == null))
                        DailyReading = DailyReading.Where(t => t != null).ToArray();
                    ////Trim della sola coda
                    //while (n > 0 && DailyReading[n - 1] == null)
                    //    n--;
                    //if (n == 0)
                    //    DailyReading = null;
                    //else
                    //    Array.Resize(ref DailyReading, n);  //Se newSize è uguale a oldSize, questo metodo non esegue alcuna operazione
                }

                public override string ToString()
                {
                    StringBuilder sb = new StringBuilder(base.ToString());
                    int n = DailyReading.Length;
                    for (int i = 0; i < n; i++)
                    {
                        if (DailyReading[i] != null)
                            sb.Append($", Day -{i}: {DailyReading[i].EndOfGasDayTimestamp} {DailyReading[i].TotVbg}/{DailyReading[i].TotVag}/{DailyReading[i].DailyDiagnostic}");
                    }
                    return sb.ToString();
                }
            }

            public class DataPushH2Ocf48 : DataPushCF48
            {
                public DataPushH2Ocf48(TimeZoneHelper BaseTime)
                    : base(BaseTime)
                {
                }

                public override bool Extract(byte[] CompactFrame)
                {
                    base.Extract(CompactFrame);
                    UtcClock = TimeConverter.ConvertRemoteToUTC(UtcClock); //va considerato come ora locale. non utc
                    foreach (var item in DailyReading)
                    {
                        item.EndOfGasDayTimestamp = TimeConverter.ConvertRemoteToUTC(item.EndOfGasDayTimestamp);
                    }
                    SpareObj = ExtractSpareObject();
                    return SpareObj != null;
                }
            }
            public class DataPushCF49 : DataPushCF48
            {
                public DataPushCF49(TimeZoneHelper BaseTime)
                    : base(BaseTime)
                { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 49, null);
                        NumberOfCF = 49;
                        ReadPart17a();
                        ReadPart47a();
                        ReadPart48();
                        ReadPart47b();
                        //Quando c'è è sempre solo una struttura quindi dovrebbe essere sempre 1.
                        //Si estrae fuori da 'ReadSnapshotPeriodData()' perchè in alcuni dispositivi non è presente
                        _ = Extract_UNSIGNED().Value;
                        ReadSnapshotPeriodData();
                        ReadPart47c();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error($"Exception: {ex.Message}");
                        return false;
                    }
                }



                public override string ToString()
                {
                    string ActiveTariffP = ActiveTariffPlan.Length != 2 ? "" : ActiveTariffPlan[0].ToString() + "." + ActiveTariffPlan[1].ToString();
                    return base.ToString() + $", PfDiagnostic {PFDiagnostic}, SnapshotReasonCode {SnapshotReasonCode}, PfSnapshotCounter {PfSnapshotCounter}, TotVb_pf {TotVbPF}, TotVbF1_pf {TotVbF1PF}, TotVbF2_pf {TotVbF2PF}, TotVbF3_pf {TotVbF3PF}, TotVme_pf {TotVmePF}, ActiveTariffPlan {ActiveTariffP}";
                }
            }

            public class DataPushCF51 : DataPushCF47
            {
                public DataPushCF51(TimeZoneHelper BaseTime)
                    : base(BaseTime)
                { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 51, null);
                        NumberOfCF = 51;
                        ReadPart47c();
                        // Gli altri Frame Counter non ci interessano

                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error($"Exception: {ex.Message}");
                        return false;
                    }
                }

                public override string ToString()
                {
                    return $" FrameCounter Online {FrameCounter_OnLine}";
                }
            }


            #region CF 61/62/63/64

            /// <summary>
            /// Classe base per le CF 61/62/63/64: derivano tutte da questa
            /// </summary>
            public abstract class DataPushCF6X : DataPush
            {
                //Campi delle CF 6X
                /// <summary>Fornisce informazioni sullo stato dell'ultima comunicazione avvenuta (è una maschera di bit)</summary>
                public short? PP4NetworkStatus;
                public LteMonitoring Lte;
                /// <summary>Scaler da applicare a tutte le misure della CF</summary>
                public sbyte? Scaler;
                /// <summary>Indica l'unità di misura delle misure della CF. Nella specifica è un Enum</summary>
                public byte? Unit;

                public DataPushCF6X(TimeZoneHelper BaseTime) : base(BaseTime)
                { }

                public override bool Extract(byte[] compactFrame)
                {
                    try
                    {
                        Init(compactFrame, compactFrame[0], null);  //Poco sensato passargli compactFrame[0], ma altrimenti si deve fare l'override delle 4 Extract???

                        ReadStartPartCF6X();

                        ReadCoreCF6X();

                        ReadEndPartCF6X();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error($"Exception: {ex.Message}");
                        return false;
                    }
                }

                /// <summary>
                /// Legge la parte iniziale (comune) alle CF6x (18 bytes)
                /// </summary>
                protected void ReadStartPartCF6X()
                {
                    UtcClock = EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0);  //Qui non è necessario fare la conversione. La si esegue quando si prende il timestamp dalla reading
                    PP4NetworkStatus = Extract_LONG();
                    ExtractLTE();
                    MetrologicalEventCounter = (ushort)Extract_ULONG();
                    EventCounter = (ushort?)Extract_LONG();
                    DailyDiagnostic = Extract_ULONG();
                    Scaler = (sbyte?)Extract_UNSIGNED();
                    Unit = Extract_UNSIGNED(); //Unit, da norma è metri cubi
                }

                /// <summary>
                /// Estrae il campo LTE Monitoring (4 Bytes)
                /// </summary>
                protected void ExtractLTE()
                {
                    /*Come specificato al riguardo di LTE_QoS_type in BlueBook_15
                        (N)RSRQ: integer,
                        (N)RSRP: integer,
                        SNR: integer,
                        Coverage Enhancement: enum
                     */
                    Lte.Rsrq = Extract_UNSIGNED();
                    Lte.Rsrp = Extract_UNSIGNED();
                    Lte.Snr = Extract_UNSIGNED();
                    Lte.Coverage = Extract_UNSIGNED();
                }

                /// <summary>
                /// Legge la parte finale (comune) alle CF6x (5 bytes)
                /// </summary>
                protected void ReadEndPartCF6X()
                {
                    //Si sposta il puntatore a 5 byte dalla fine del buffer, per leggere
                    //gli ultimi 5 byte della CF, anche nel caso in cui il puntatore non venga aggiornato
                    //durante la lettura dei campi precedenti
                    MovePointerToEnd(5);

                    SnapshotCounter = Extract_UNSIGNED();
                    FrameCounter_OnLine = Extract_DOUBLELU();
                }

                //Astratto perchè è l'unico elemento che cambia nelle CF 61/62/63/64
                protected abstract void ReadCoreCF6X();

                protected string CoreDumpCF6X()
                {
                    StringBuilder Sb = new StringBuilder();
                    //Aggiungo i Daily
                    if (DailyReading != null)
                        for (int i = 0; i < DailyReading.Length && DailyReading[i] != null; i++)
                            Sb.Append($"Rif Day: {DailyReading[i].EndOfGasDayTimestamp} Tot_Vb_g {DailyReading[i].TotVbg}, Tot_Vme_g {DailyReading[i].TotVag}, Diag 0x{DailyReading[i].DailyDiagnostic:X4} ");
                    //Aggiungo gli Hourly
                    if (ConsumiOrari != null)
                        for (int i = 0; i < ConsumiOrari.Length && ConsumiOrari[i] != null; i++)
                            Sb.Append($"Hourly[{i}] Qb_h {ConsumiOrari[i]} Diag_h 0x{DiagnosticaOraria[i]:X4} ");

                    return Sb.ToString();
                }

                protected void ReadDailyProfileUniTs13()
                {
                    byte? ArrDim = Extract_UNSIGNED();  //Anche se è indicata la quantità, c'è solo un DailyRecord
                    if (!ArrDim.HasValue)
                        return;

                    ReadDailyProfileUniTs13(ArrDim.Value);
                }

                protected void ReadHourlyProfileUniTs13()
                {
                    byte? ArrDim2 = Extract_UNSIGNED(); //Indica la dimensione dell'Array
                    if (!ArrDim2.HasValue)
                        return;

                    ReadHourlyProfileUniTs13(ArrDim2.Value);
                }

                /// <summary>
                /// Legge un DailyProfileUniTs13 (20 byte)
                /// </summary>
                protected void ReadDailyProfileUniTs13(byte quantity)
                {
                    if (DailyReading == null)
                        DailyReading = new DailyProfileUniTs13[quantity];

                    for (int i = 0; i < quantity; i++)
                    {
                        if (CheckAndSkip(4, 20))
                        {
                            LoggerManager.Warn($"Skipping extraction of DailyLogProfile in CF{Id}");
                            continue;
                        }

                        DailyReading[i] = new DailyProfileUniTs13();
                        ((DailyProfileUniTs13)DailyReading[i]).EndOfGasDayTimestamp = TimeConverter.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0));
                        ((DailyProfileUniTs13)DailyReading[i]).DailyDiagnostic = Extract_ULONG() ?? 0x0000;
                        ((DailyProfileUniTs13)DailyReading[i]).TotVbg = Extract_DOUBLELU();
                        ((DailyProfileUniTs13)DailyReading[i]).TotVag = Extract_DOUBLELU();
                        ((DailyProfileUniTs13)DailyReading[i]).QbcMaxg = Extract_DOUBLELU();
                        ((DailyProfileUniTs13)DailyReading[i]).QbcMaxgStatus = Extract_ULONG();
                    }
                }



                /// <summary>
                /// Legge 'quantity' hourly profile standard UNITS-13 (4 byte). Nei capture_object hourly delle CF
                /// sono presenti solamente i primi due elementi (diagnostica su 2 byte e consumo orario su 2 byte)
                /// </summary>
                /// <param name="quantity">Numero dei capture_object presenti</param>
                protected void ReadHourlyProfileUniTs13(int quantity)
                {
                    ConsumiOrari = new ushort?[quantity];
                    //Se uno qualsiasi dei DilyProfile contenuti nella CF è stato skippato (ed è quindi rimasto nullo)
                    //si salta l'intera estrazione dei campioni orari, perchè non avendo Timestamp non sapremmo a che data di riferimento
                    //associarli.
                    //if (DailyReading.Any(x => x == null))
                    //{
                    //    SkipBytes(quantity * 2);
                    //    LoggerManager.Warn($"Skipping extraction of {quantity} hourly samples because of missing daily timestamp");
                    //    return;
                    //}

                    if (quantity == 0)
                        return;

                    if (DiagnosticaOraria == null)
                        DiagnosticaOraria = new ushort?[quantity];

                    if (ConsumiOrari == null)
                        ConsumiOrari = new ushort?[quantity];

                    for (int i = 0; i < quantity; i++)
                    {
                        DiagnosticaOraria[i] = Extract_ULONG();
                        ConsumiOrari[i] = Extract_ULONG();
                    }
                }

                public override string ToString()
                {
                    StringBuilder Sb = new StringBuilder();
                    Sb.Append($"Clock (UTC) {UtcClock}||(SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(UtcClock)}, PP4 NetworkStatus 0x{PP4NetworkStatus:X4} [(Strategy:{PP4NetworkStatus & 0x30:X2}), (Orfano:{((PP4NetworkStatus & 0x08) != 0 ? "YES" : "NO")})], LTEMonitoring/Attr3 [(RSRQ){Lte.Rsrq},(RSRP){Lte.Rsrp},(SNR){Lte.Snr},(COVERAGE){Lte.Coverage}], MetrologicalEventCounter {MetrologicalEventCounter}, EventCounter {EventCounter}, DailyDiagnostic 0x{DailyDiagnostic:X4}, Scaler {Scaler}, Unit {Unit}, {CoreDumpCF6X()},  SnapshotCounter {SnapshotCounter}, FrameCounterOnline {FrameCounter_OnLine}");
                    return Sb.ToString();
                }
            }

            public class DataPushCF61 : DataPushCF6X
            {
                public DataPushCF61(TimeZoneHelper BaseTime) : base(BaseTime)
                { }

                /// <summary>
                /// Implementazione per la CF61: legge 1 DailyProfileRecord
                /// </summary>
                protected override void ReadCoreCF6X()
                {
                    NumberOfCF = 61;
                    ReadDailyProfileUniTs13();
                }
            }

            public class DataPushCF62 : DataPushCF6X
            {
                public DataPushCF62(TimeZoneHelper BaseTime) : base(BaseTime)
                { }

                /// <summary>
                /// Implementazione per la CF62: legge 2 DailyProfileRecord
                /// </summary>
                protected override void ReadCoreCF6X()
                {
                    NumberOfCF = 62;
                    ReadDailyProfileUniTs13();
                }
            }


            public class DataPushCF63 : DataPushCF6X
            {
                public DataPushCF63(TimeZoneHelper BaseTime) : base(BaseTime)
                { }

                /// <summary>
                /// Implementazione per la CF63: legge 1 DailyProfileRecord e HourlyProfileRecord di due giorni
                /// </summary>
                protected override void ReadCoreCF6X()
                {
                    NumberOfCF = 63;
                    ReadDailyProfileUniTs13();
                    ReadHourlyProfileUniTs13();
                }
            }

            public class DataPushCF64 : DataPushCF6X
            {
                public DataPushCF64(TimeZoneHelper BaseTime) : base(BaseTime)
                { }

                /// <summary>
                /// Implementazione per la CF64: legge 2 DailyProfileRecord e HourlyProfileRecord di 2 giorni
                /// </summary>
                protected override void ReadCoreCF6X()
                {
                    NumberOfCF = 64;
                    ReadDailyProfileUniTs13();
                    ReadHourlyProfileUniTs13();
                }
            }
            #endregion CF 60/61/62/63

            #region CF 65

            public class DataPushCF65 : DataPush
            {
                public sbyte? Scaler;
                public byte? Unit;

                /// <summary>
                /// Prima del captured object della CF65 c'è un byte. In alcuni dispositivi non è presente. Questo flag ne indica la presenza o meno
                /// </summary>
                private bool IsByteBeforeCF65Present;

                public DataPushCF65(TimeZoneHelper baseTime, bool isByteBeforeCF65Present = true) : base(baseTime)
                {
                    IsByteBeforeCF65Present = isByteBeforeCF65Present;
                }

                public override bool Extract(byte[] compactFrame)
                {
                    Init(compactFrame, 65, null);
                    NumberOfCF = 65;
                    Scaler = (sbyte?)Extract_UNSIGNED();    //Dovrebbe valere sempre -2
                    Unit = Extract_UNSIGNED();    //sono metri cubi (dovrebbe valere sempre 14)

                    //Quando c'è è sempre solo una struttura quindi dovrebbe essere sempre 1.
                    //Si estrae fuori da 'ReadSnapshotPeriodData()' perchè in alcuni dispositivi non è presente
                    if (IsByteBeforeCF65Present)
                        _ = Extract_UNSIGNED().Value;
                    ReadSnapshotPeriodData();
                    SnapshotCounter = PfSnapshotCounter;
                    return true;
                }

                public override string ToString()
                {
                    string ActiveTariffP = ActiveTariffPlan.Length != 2 ? "" : ActiveTariffPlan[0].ToString() + "." + ActiveTariffPlan[1].ToString();
                    return $"Scaler {Scaler}, Unit {Unit}," + $"SnapshotTimeStamp {SnapshotTimeStamp}, PeriodDiagnostic 0x{PFDiagnostic:X4}, SnapshotReasonCode 0x{SnapshotReasonCode:X2}, SnapshotCounter 0x{PfSnapshotCounter:X2}, TotVb_pf {TotVbPF}, TotVbF1_pf {TotVbF1PF}, TotVbF2_pf {TotVbF2PF}, TotVbF3_pf {TotVbF3PF}, TotVme_pf {TotVmePF}, Qbc_max {QbcMax}, Qbc_max Timestamp {QbcMaxTimestamp}, ActiveTariffPlan {ActiveTariffP}";
                }
            }

            #endregion CF 65


            public class DataPushCF73 : DataPush
            {
                public DataPushCF73(TimeZoneHelper BaseTime) : base(BaseTime)
                { }

                public DailyStatistics DailyStat;

                public override bool Extract(byte[] CompactFrame)
                {
                    Init(CompactFrame, 73, null);
                    NumberOfCF = 73;
                    this.UtcClock = EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0);
                    TotVb = Extract_DOUBLELU();
                    TotVme = Extract_DOUBLELU();
                    CurrentDiagnostic = (ushort)(Extract_LONG() ?? 0);

                    ReadDailyStatistics();
                    return true;
                }

                protected void ReadDailyStatistics()
                {
                    DailyStat = new DailyStatistics();
                    //Il dato che arriva è in psi (pound per square inch) moltiplicato per 1000
                    //Devo trasformarlo in bar secondo la formula bar = psi * 0,0689465
                    DailyStat.P_avg_g = Extract_DOUBLEL();
                    DailyStat.P_avg_g = DailyStat.P_avg_g.Value * 0.0000689465;
                    DailyStat.P_std_g = Extract_DOUBLEL();
                    DailyStat.P_std_g = DailyStat.P_std_g.Value * 0.0000689465;
                    DailyStat.P_max_g = Extract_DOUBLEL();
                    DailyStat.P_max_g = DailyStat.P_max_g.Value * 0.0000689465;
                    DailyStat.P_min_g = Extract_DOUBLEL();
                    DailyStat.P_min_g = DailyStat.P_min_g.Value * 0.0000689465;
                    //Il dato che arriva è in gradi kelvin moltiplicato per 100
                    DailyStat.T_avg_g = Extract_ULONG();
                    DailyStat.T_avg_g = DailyStat.T_avg_g.Value * 0.01;
                    DailyStat.T_std_g = Extract_ULONG();
                    DailyStat.T_std_g = DailyStat.T_std_g.Value * 0.01;
                    DailyStat.T_max_g = Extract_ULONG();
                    DailyStat.T_max_g = DailyStat.T_max_g.Value * 0.01;
                    DailyStat.T_min_g = Extract_ULONG();
                    DailyStat.T_min_g = DailyStat.T_min_g.Value * 0.01;

                    DailyStat.Qbc_avg_g = Extract_DOUBLELU();
                    DailyStat.Qbc_std_g = Extract_DOUBLELU();
                    DailyStat.Qbc_max_g = Extract_DOUBLELU();
                    DailyStat.Qbc_min_g = Extract_DOUBLELU();

                    DailyStat.GU_avg_g = Extract_UNSIGNED();
                    DailyStat.GU_std_g = Extract_UNSIGNED();
                    DailyStat.GU_max_g = Extract_UNSIGNED();
                    DailyStat.GU_min_g = Extract_UNSIGNED();

                    DailyStat.GD_avg_g = Extract_UNSIGNED();
                    DailyStat.GD_std_g = Extract_UNSIGNED();
                    DailyStat.GD_max_g = Extract_UNSIGNED();
                    DailyStat.GD_min_g = Extract_UNSIGNED();

                    DailyStat.SS_avg_g = Extract_ULONG();
                    DailyStat.SS_std_g = Extract_ULONG();
                    DailyStat.SS_max_g = Extract_ULONG();
                    DailyStat.SS_min_g = Extract_ULONG();

                    DailyStat.Umu_error_g = Extract_ULONG();
                }
            }

            public class DailyStatistics
            {
                public double? P_avg_g;
                public double? P_std_g;
                public double? P_max_g;
                public double? P_min_g;

                public double? T_avg_g;
                public double? T_std_g;
                public double? T_max_g;
                public double? T_min_g;

                public double? Qbc_avg_g;
                public double? Qbc_std_g;
                public double? Qbc_max_g;
                public double? Qbc_min_g;

                public ushort? GU_avg_g;
                public ushort? GU_std_g;
                public ushort? GU_max_g;
                public ushort? GU_min_g;

                public ushort? GD_avg_g;
                public ushort? GD_std_g;
                public ushort? GD_max_g;
                public ushort? GD_min_g;

                public ulong? SS_avg_g;
                public ulong? SS_std_g;
                public ulong? SS_max_g;
                public ulong? SS_min_g;

                public ulong? Umu_error_g;
            }

            public class DataPushOctaveCF73 : DataPushCF48
            {
                public DataPushOctaveCF73(TimeZoneHelper BaseTime) : base(BaseTime) { } // CF73 del Watertech Ocatve NBioT
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 73, null);
                        NumberOfCF = 73;
                        ExtractCommonWatertech(NumberOfCF, out double Scaler);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                public override string ToString()
                {
                    return $"Clock (UTC) {this.UtcClock} / (SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(this.UtcClock)}, MetrologicalEventCounter {MetrologicalEventCounter}, EventCounter {EventCounter}, CurrentDiagnostic 0x{CurrentDiagnostic:X}, TotVm {TotVm}, TotVme {TotVe}, TotVmr {TotVmr}, FC Online {FrameCounter_OnLine}, RSRP {RSRP}";
                }
            }

            public class DataPushCF74 : DataPushCF48      //Implementata da Watertech
            {
                public DataPushCF74(TimeZoneHelper BaseTime) : base(BaseTime) { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 74, null);
                        NumberOfCF = 74;
                        ExtractCommonWatertech(NumberOfCF, out double Scaler);

                        DailyLoadProfileQuantity = Extract_UNSIGNED() ?? 0;
                        DailyReadingH2O = new DailyProfileH2O[DailyLoadProfileQuantity];
                        for (int i = 0; i < DailyLoadProfileQuantity; i++)
                        {
                            DailyReadingH2O[i] = new DailyProfileH2O();

                            int TimeStamp = (int)Extract_DOUBLELU();
                            if (TimeStamp == 0)
                            {
                                //Caso della trama con il profilo tutto a zero
                                Extract_OCTETSTRING(98);
                                continue;
                            }
                            DailyReadingH2O[i].EndOfGasDayTimestamp = TimeConverter.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(TimeStamp));
                            DailyReadingH2O[i].DailyDiagnostic = (ushort)Extract_LONG();
                            DailyReadingH2O[i].Temp = ((ushort)Extract_LONG() / 1000.0) + 273.15; //trasformato in Kelvin
                                                                                                  //Volumi giornalieri
                            Scaler = Math.Pow(10, (sbyte)Extract_INTEGER());
                            Extract_UNSIGNED(); //Unit, non usata (sempre m3)
                            DailyReadingH2O[i].TotVbg = (Extract_DOUBLELU() ?? 0) * Scaler;
                            DailyReadingH2O[i].TotVrg = (Extract_DOUBLELU() ?? 0) * Scaler;
                            DailyReadingH2O[i].TotVag = (Extract_DOUBLELU() ?? 0) * Scaler;
                            //Portate max, min e orarie
                            Scaler = Math.Pow(10, (sbyte)Extract_INTEGER());
                            Extract_UNSIGNED(); //Unit, non usata (sempre m3/h)
                            DailyReadingH2O[i].FlowRateMax = (Extract_LONG() ?? 0) * Scaler;
                            DailyReadingH2O[i].FlowRateMaxTimestamp = Extract_DATETIMEASOCTETSTRINGValue();
                            DailyReadingH2O[i].FlowRateMin = (Extract_LONG() ?? 0) * Scaler;
                            DailyReadingH2O[i].FlowRateMinTimestamp = Extract_DATETIMEASOCTETSTRINGValue();
                            DailyReadingH2O[i].HourlyArchive = new double[24];
                            for (int j = 0; j < 24; j++)
                                DailyReadingH2O[i].HourlyArchive[j] = Math.Round(((Extract_ULONG() ?? 0) * Scaler), 3); //il Math.Round serve per evitare numeri tipo 0.02000000000001 frutto delle operazioni sui double.
                        }

                        SnapshotCounter = Extract_UNSIGNED();
                        FrameCounter_OnLine = Extract_DOUBLELU();
                        //Spare object

                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                public override string ToString()
                {
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < DailyLoadProfileQuantity; i++)
                    {
                        string s = $" LP[{i}]: {DailyReadingH2O[i].EndOfGasDayTimestamp}, Vm_g {DailyReadingH2O[i].TotVbg}, Vme_g {DailyReadingH2O[i].TotVag}, Vmr_g {DailyReadingH2O[i].TotVrg},  Q_max {DailyReadingH2O[i].FlowRateMax}, Q_max_time {DailyReadingH2O[i].FlowRateMaxTimestamp}, Q_min {DailyReadingH2O[i].FlowRateMin}, Q_min_time {DailyReadingH2O[i].FlowRateMinTimestamp},        ";
                        sb.Append(s);
                    }
                    return $"Clock (UTC) {this.UtcClock} / (SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(this.UtcClock)}, MetrologicalEventCounter {MetrologicalEventCounter}, EventCounter {EventCounter}, DailyDiagnostic 0x{DailyDiagnostic:X}, TotVm {TotVm}, TotVme {TotVe}, TotVmr {TotVmr}, SnapshotCounter {SnapshotCounter}, FC Online {FrameCounter_OnLine}, {sb}";
                }
            }

            public class DataPushCF95 : DataPushCF17      //Implementata da Fiorentini
            {
                public DataPushCF95(TimeZoneHelper BaseTime) : base(BaseTime) { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 95, null);
                        NumberOfCF = 95;
                        ReadPart17a();
                        int n = Extract_UNSIGNED().Value;  //Potrebbe mai essere null?
                        DailyReading = new DailyProfile[n];
                        for (int i = 0; i < n; i++)
                        {
                            DailyReading[i] = ReadPart17Core();
                        }
                        if (DailyReading.Any(t => t == null))
                            DailyReading = DailyReading.Where(t => t != null).ToArray();
                        ////Trim della sola coda
                        //while (n > 0 && DailyReading[n - 1] == null)
                        //    n--;
                        //if (n == 0)
                        //    DailyReading = null;
                        //else
                        //    Array.Resize(ref DailyReading, n);  //Se newSize è uguale a oldSize, questo metodo non esegue alcuna operazione
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }
                public override string ToString()
                {
                    StringBuilder result = new StringBuilder(base.ToString());
                    int n = DailyReading.Length;
                    for (int i = 1; i < n; i++)
                    {
                        if (DailyReading[i] != null)
                            result.Append($", Day -{i}: {DailyReading[i].EndOfGasDayTimestamp} {DailyReading[i].TotVbg}/{DailyReading[i].TotVag}/{DailyReading[i].DailyDiagnostic}");
                    }
                    return result.ToString();
                }
            }

            public class DataPushCF97 : DataPushCF17      //Implementata da Fiorentini
            {
                public DateTime UtcLoadProfileTimestamp { get; protected set; } //Timestamp del campione più recente dell'array

                public DataPushCF97(TimeZoneHelper BaseTime) : base(BaseTime) { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 97, null);
                        NumberOfCF = 97;
                        ReadPart97();
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                    return true;
                }

                protected void ReadPart97()
                {
                    ReadPart17a();
                    DailyReading = new DailyProfile[1];
                    DailyReading[0] = new DailyProfile();
                    UtcLoadProfileTimestamp = DailyReading[0].EndOfGasDayTimestamp = TimeConverter.ConvertUTCToRemoteTime(EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0));
                    ////Diagnostica con lo stato
                    ////Vedi 6.4.14.2 di UNI/TS 11291-11-2
                    ////B0 Sincronizzazione orologio fallita
                    ////B1 Generico - riservato al fabbricante
                    ////B2 Errore generico apparato / Grave errore software
                    ////B3 Errore di memoria
                    ////B4 Copia del bit meno significativo del registro UNI/TS Device Status
                    ////B5 Livello batteria minore del 10% (se applicabile)
                    ////B6 Rilevata manomissione (tamper)
                    ////B7 Ora legale attiva
                    DailyReading[0].DailyDiagnostic = (ushort)Extract_LONG();
                    SnapshotCounter = ReadSnapshotCounter();                           //<--- Questo è l'intruso che infastidisce
                    DailyReading[0].TotVbg = Extract_DOUBLELU();
                    DailyReading[0].TotVag = Extract_DOUBLELU();

                    byte? dummy = Extract_UNSIGNED();
                    ConsumiOrari = new ushort?[25];
                    for (int i = 0; i < 25; i++)
                        ConsumiOrari[i] = Extract_ULONG();
                    dummy = Extract_UNSIGNED();
                    DiagnosticaOraria = new ushort?[25];
                    for (int i = 0; i < 25; i++)
                        DiagnosticaOraria[i] = Extract_ULONG();
                }

                protected virtual byte? ReadSnapshotCounter()
                {
                    return Extract_UNSIGNED();
                }

                public override string ToString()
                {
                    int n = DailyReading.Length;
                    StringBuilder result = new StringBuilder(base.ToString());
                    for (int i = 1; i < n; i++)
                    {
                        result.Append($", {ConsumiOrari?.Count(t => t.HasValue) ?? 0} consumption samples, {DiagnosticaOraria?.Count(t => t.HasValue) ?? 0} diagnostic samples");
                    }
                    return result.ToString();
                }
            }

            public class DataPushH2OCf100And101 : DataPushCF47      //Implementata da Sagemcom Siconia
            {
                public DataPushH2OCf100And101(TimeZoneHelper BaseTime) : base(BaseTime)
                {
                }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, CompactFrame[0], null);
                        NumberOfCF = CompactFrame[0]; // il primo byte è 100 o 101
                        if (CompactFrame[0] == 101)
                            _ = Extract_UNSIGNED(); // Frame Forzed or Scheduled (0/1)
                        this.UtcClock = EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0);
                        UtcClock = TimeConverter.ConvertRemoteToUTC(UtcClock);  // Per il Siconia l'ora è locale.
                        PM1NetworkStatus = Extract_PM1NetworkStatus();          // Pm1 Network Status
                        DailyDiagnostic = Extract_ULONG();                      // Daily Diag
                        MetrologicalEventCounter = Extract_ULONG() ?? 0;        // Metrological Event Counter
                        EventCounter = Extract_ULONG();                         // Event Counter
                        TotVb = Extract_DOUBLELU();                             // Current Index of Converted Volume
                        if (CompactFrame[0] == 100)
                            TotVme = Extract_DOUBLELU();                        // Current Index of Converted volume under Alarm
                        TotVmr = Extract_DOUBLELU();                            // Backflow Volume

                        int numCampioni = Extract_UNSIGNED() ?? 0;
                        HourlyArchiveH2O = new double?[numCampioni];

                        if (CompactFrame[0] == 100)
                        {
                            for (int i = 0; i < numCampioni; i++)
                            {
                                Extract_UNSIGNED();
                                HourlyArchiveH2O[i] = Extract_DOUBLELU() / 1000.0;
                            }
                        }
                        else
                        {
                            for (int i = 0; i < numCampioni; i++)
                            {
                                // nel caso di CF101 ci sono 4 byte per il totalizzatore ed un byte per cl
                                Extract_UNSIGNED();
                                HourlyArchiveH2O[i] = Extract_DOUBLELU() / 1000.0 + Extract_UNSIGNED() / 100000.0;
                            }
                        }
                        Temp = Extract_DOUBLELU() / 1000.0;                                      // Temperatura

                        //-----------------------------------------------------------------

                        FrameCounter_OnLine = Extract_DOUBLELU();
                        SpareObj = ExtractSpareObject();
                        return SpareObj != null;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                public override string ToString()
                {
                    return $"Clock (UTC) {this.UtcClock} / (SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(this.UtcClock)}, MetrologicalEventCounter {MetrologicalEventCounter}, EventCounter {EventCounter}, DailyDiagnostic 0x{DailyDiagnostic:X}, TotVm {TotVb}, TotVme {TotVme}, TotVmr {TotVmr}, SnapshotCounter {SnapshotCounter}, FC Online {FrameCounter_OnLine}";
                }
            }

            public class DataPushCF01 : DataPush
            {
                public DataPushCF01(TimeZoneHelper BaseTime)
                    : base(BaseTime)
                { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 1, null);
                        NumberOfCF = 1;
                        Events = new List<EventProfile>();
                        CurrentDiagnostic = Extract_ULONG();             // Current Daily Diag
                        DailyDiagnostic = Extract_ULONG();               // Daily Diag
                        EventCounter = Extract_ULONG();                  // Event Counter
                        byte ArrayQty = Extract_UNSIGNED() ?? 0;         // Numero di eventi (max 2)

                        for (int i = 0; i < ArrayQty; i++)
                        {
                            Events.Add(ExtractEvent(LogSource.standard));
                        }
                        MetrologicalEventCounter = Extract_ULONG() ?? 0; // Metrological Event Counter
                        ArrayQty = Extract_UNSIGNED() ?? 0;              // Numero di eventi Metrologici (max 2)
                        for (int i = 0; i < ArrayQty; i++)
                        {
                            Events.Add(ExtractEvent(LogSource.metrological));
                        }
                        AlarmCounter = Extract_ULONG() ?? 0;            // Alarms Event Counter
                        ArrayQty = Extract_UNSIGNED() ?? 0;             // Numero di allarmi (max 3)
                        for (int i = 0; i < ArrayQty; i++)
                        {
                            Events.Add(ExtractEvent(LogSource.metrological_alarm));
                        }
                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }

                private EventProfile ExtractEvent(LogSource coda)
                {
                    return new EventProfile
                    {
                        Source = coda,
                        EventTimestamp = EpochLibrary.Unix.ToDateTime(Extract_DOUBLELU() ?? 0),
                        EventCode = Extract_UNSIGNED() ?? 0,
                        EventNumber = Extract_ULONG() ?? 0,
                        TotVb = Extract_DOUBLELU() ?? 0,        //La conversione la faccio dopo
                        TotVa = Extract_DOUBLELU() ?? 0,        //La conversione la faccio dopo        
                        Diagnostic = (Extract_ULONG() ?? 0),
                        Pressure = Extract_DOUBLEL() ?? 0,      //La conversione la faccio dopo
                        Temperature = Extract_DOUBLELU() ?? 0
                    };
                }
            }

            public class DataPushCF02 : DataPushCF97      //Implementata da Fiorentini per SSM
            {
                public DataPushCF02(TimeZoneHelper BaseTime) : base(BaseTime) { }

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 2, null);
                        NumberOfCF = 2;
                        ReadPart97();
                        //Le conversioni e gli scaler verranno applicati in seguito                     
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                    return true;
                }

                protected override byte? Extract_PM1NetworkStatus()
                {
                    return (byte)Extract_LONG(); //Nota: al momento gli 8 bit più significativi sono lasciati per usi futuri quindi questa conversione è lecita
                }
                protected override byte? ReadSnapshotCounter()
                {
                    return null;
                }
            }

            public class DataPushCF03 : DataPushCF97      //Implementata da Fiorentini per SSM
            {
                public DataPushCF03(TimeZoneHelper BaseTime) : base(BaseTime) { }

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 3, null);
                        NumberOfCF = 3;
                        ReadPart97();
                        //Le conversioni e gli scaler verranno applicati in seguito       

                        //IPOTESI ************************************************************
                        //Usano la CF02 solo i FIORENTINI_SSM_ICON250_LTE con sistema metrico imperiale

                        //Trasformo i Giornalieri in Istantanei
                        if (DailyReading?[0].TotVbg != null)
                            TotVb = DailyReading[0].TotVbg;
                        if (DailyReading?[0].TotVag != null)
                            TotVe = DailyReading[0].TotVag;
                        if (DailyReading?[0].DailyDiagnostic != null)
                            CurrentDiagnostic = DailyReading[0].DailyDiagnostic;

                        //Cancello le giornaliere
                        if (DailyReading?[0] != null)
                            DailyReading = new DailyProfile[0];

                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                    return true;
                }

                protected override byte? Extract_PM1NetworkStatus()
                {
                    return (byte)Extract_LONG(); //Nota: al momento gli 8 bit più significativi sono lasciati per usi futuri quindi questa conversione è lecita
                }
                protected override byte? ReadSnapshotCounter()
                {
                    return null;
                }
                public override string ToString()
                {
                    int n = DailyReading.Length;
                    StringBuilder result = new StringBuilder();
                    result.Append($"Clock (UTC) {this.UtcClock} / (SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(this.UtcClock)}, ");
                    result.Append($"OutputState {(Valve?.valveStatus.Value.ToString() ?? "NotSpecified")}, ");
                    result.Append($"ControlState {(Valve?.controlState.Value.ToString() ?? "NotSpecified")}, ");
                    result.Append($"MetrologicalEventCounter {MetrologicalEventCounter}, ");
                    result.Append($"TotVbg {TotVb}, ");
                    result.Append($"TotVmeg {TotVe}, ");
                    result.Append($"SnapshotCounter {SnapshotCounter}");
                    for (int i = 1; i < n; i++)
                    {
                        result.Append($", {ConsumiOrari?.Count(t => t.HasValue) ?? 0} consumption samples, {DiagnosticaOraria?.Count(t => t.HasValue) ?? 0} diagnostic samples");
                    }
                    return result.ToString();
                }
            }

            public class DataPushFiorentiniAquoNbioTCf03040506 : DataPush // Fiorentini Aquo SSM NBioT H20
            {
                public DataPushFiorentiniAquoNbioTCf03040506(TimeZoneHelper BaseTime, DeviceFirmwareVersion CurrentVersion) : base(BaseTime)
                {
                    Version = CurrentVersion;
                }

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, CompactFrame[0], null);
                        NumberOfCF = Id;
                        ExtractCommonFiorentiniAquoNBioT(Version);

                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                    return true;
                }

                public override string ToString()
                {
                    StringBuilder result = new StringBuilder();
                    result.Append($"Clock (UTC) {this.UtcClock} / (SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(this.UtcClock)}, ");
                    result.Append($"TotVm {TotVm}, ");
                    result.Append($"Temp_Ist {Temp}, ");
                    result.Append($"TotVm_Prev_D {TotVm_Prev}, ");
                    result.Append($"TotVmr_Prev_D {TotVmr_Prev}, ");
                    result.Append($"MaxTemp_Prev_D {MaxTemp_Prev}, ");
                    result.Append($"MinTemp_Prev_D {MinTemp_Prev}, ");
                    result.Append($"CurrentDiagnostic 0x{CurrentDiagnostic:X}, ");
                    result.Append($"Battery Remain {BatteryRemain}%");
                    if (Version.IsAtLeast(39)) 
                    {
                        result.Append($"End Tx VSCAP {Tx_Vsca}, ");
                        result.Append($"ECL_0 {Ecl0}, ");
                        result.Append($"ECL_1 {Ecl1}, ");
                        result.Append($"ECL_2 {Ecl2}, ");
                    }
                    return result.ToString();
                }
            }

            public class DataPushCf10 : DataPush      ////Implementata da EDMI
            {
                public DataPushCf10(TimeZoneHelper BaseTime) : base(BaseTime) { }

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 10, null);
                        NumberOfCF = 10;
                        this.UtcClock = EpochLibrary.Unix.ToDateTime((int)Extract_DOUBLELU());
                        ReadValveState();
                        SignalQuality = Extract_UNSIGNED();
                        EndOfGasDayTimestamp = EpochLibrary.Unix.ToDateTime((int)Extract_DOUBLELU());
                        TotVb = Extract_DOUBLELU();  // totalizzatore ore 24.00
                        BatteryCapacity = Extract_UNSIGNED();

                        UInt16?[] Delta = new UInt16?[Extract_UNSIGNED() ?? 0];
                        for (int i = 0; i < Delta.Length; i++)
                            Delta[i] = Extract_ULONG();

                        ConsumiOrari = Enumerable.Range(0, Delta.Length / 2)
                                            .SelectMany(i =>
                                            {
                                                var firstValue = Extract_ULONG();
                                                var secondValue = Extract_ULONG();
                                                return new ushort?[] { (ushort?)(firstValue + secondValue) };
                                            })
                                            .ToArray();

                        ExtractCommonEdmiEvent(UtcClock);

                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                    return true;
                }

                public override string ToString()
                {
                    StringBuilder result = new StringBuilder();
                    result.Append($"Clock (UTC) {this.UtcClock} / (SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(this.UtcClock)}, ");
                    result.Append($"TotVb {TotVb}, ");
                    result.Append($"OutputState {Valve?.valveStatus.Value.ToString() ?? "NotSpecified"}");
                    result.Append($"ControlState {Valve?.controlState.Value.ToString() ?? "NotSpecified"}");
                    result.Append($"EndOfGasDay(Remote) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(EndOfGasDayTimestamp.Value)}");
                    result.Append($"Event Number {EventNumber}, ");
                    result.Append($"Signal Quality {SignalQuality}, ");
                    result.Append($"Battery Capacity Remain {BatteryCapacity}, ");
                    result.Append($"Cell ID {CellId},");
                    result.Append($"Location {Location},");
                    return result.ToString();
                }
            }

            public class DataPushCf11 : DataPush      ////Implementata da EDMI
            {
                public DataPushCf11(TimeZoneHelper BaseTime) : base(BaseTime) { }

                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 11, null);
                        NumberOfCF = 11;
                        this.UtcClock = EpochLibrary.Unix.ToDateTime((int)Extract_DOUBLELU());
                        int? SnLenght = Extract_UNSIGNED();
                        _ = Extract_OCTETSTRING(SnLenght.Value);  // Lenght + Serial Number (1+9)
                        int? FrwLenght = Extract_UNSIGNED();
                        FmwVersion = Extract_OCTETSTRING(FrwLenght.Value);
                        SignalQuality = Extract_UNSIGNED();
                        BatteryCapacity = Extract_UNSIGNED();
                        int? DevLenght = Extract_UNSIGNED();
                        _ = Extract_OCTETSTRING(DevLenght.Value);  // Lenght + Device Config (1 + 7)
                        int? SimCardLenght = Extract_UNSIGNED();
                        _ = Extract_OCTETSTRING(SimCardLenght.Value); // Sim card Id
                        int? MeterTypeLenght = Extract_UNSIGNED();
                        _ = Extract_OCTETSTRING(MeterTypeLenght.Value);  // Meter Type
                        _ = Extract_UNSIGNED();      // Hardware Version
                        int? Imeilenght = Extract_UNSIGNED();
                        _ = Extract_OCTETSTRING(Imeilenght.Value); // Modem serial
                        int? ModemModelLength = Extract_UNSIGNED();
                        _ = Extract_OCTETSTRING(ModemModelLength.Value); // Modem Model
                        CellId = Extract_ULONG() ?? 0;
                        Location = Extract_ULONG() ?? 0;
                        TotVb = Extract_DOUBLELU();
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                    return true;
                }

                public override string ToString()
                {
                    StringBuilder result = new StringBuilder();
                    result.Append($"Clock (UTC) {this.UtcClock} / (SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(this.UtcClock)}, ");
                    result.Append($"TotVb {TotVb}, ");
                    result.Append($"Fmw Version {string.Join(".", (FmwVersion).Select(b => b))}, ");
                    result.Append($"Signal Quality {SignalQuality}, ");
                    result.Append($"Battery Capacity Remain {BatteryCapacity}, %");
                    result.Append($"Cell ID {CellId},");
                    result.Append($"Location {Location},");
                    return result.ToString();
                }
            }

            public class DataPushCf25 : DataPush      //Implementata da EDMI
            {
                public DataPushCf25(TimeZoneHelper BaseTime) : base(BaseTime) { }
                public override bool Extract(byte[] CompactFrame)
                {
                    try
                    {
                        Init(CompactFrame, 25, null);
                        NumberOfCF = 25;
                        this.UtcClock = EpochLibrary.Unix.ToDateTime((int)Extract_DOUBLELU());
                        ExtractCommonEdmiEvent(UtcClock);

                        return true;
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Exception: " + ex.Message, ex);
                        return false;
                    }
                }
                public override string ToString()
                {
                    StringBuilder result = new StringBuilder();
                    result.Append($"Clock (UTC) {this.UtcClock} / (SAC) {SacApplication.Current.GetDateTimeService().CurrentTimeZone.ToLocalTime(this.UtcClock)}, ");
                    result.Append($"Event Number {EventNumber}, ");
                    result.Append($"First Event Before Event on Array {FirstEventBeforeArray}, ");
                    result.Append($"Last Event Before Event on Array {LastEventBeforeArray}, ");

                    return result.ToString();

                }
            }

            #endregion Implementazioni DataPush
        }

        #endregion Compact Frames
    }

}

