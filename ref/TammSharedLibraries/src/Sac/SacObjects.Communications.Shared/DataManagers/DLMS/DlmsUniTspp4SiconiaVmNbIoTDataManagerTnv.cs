using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers.DLMS
{
    public class DlmsUniTspp4SiconiaVmNbIoTDataManagerTnv : DlmsUniTsPxxDataManagerTnv
    {
        public static readonly DlmsProfileElement UNITShour_ProfileElementVm = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour_Fiorentini, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.Qm_1h,            OutType.Qm_1h,     DlmsDataType.LongUnsigned, -3),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.LongUnsigned)
        });

        static readonly DlmsProfileElement UNITSday_ProfileElementVm = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vm_g,         OutType.Tot_Vm_g,  DlmsDataType.DoubleLongUnsigned, -3),
            new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned, -3),
        });

        bool isPgvSagemcom = false;

        public DlmsUniTspp4SiconiaVmNbIoTDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, bool IsPgvSagemcom)
        : base(OFG, RemoteZone)
        {
            ActualDBases = new DlmsDBasess();
            ActualDBases.Add(UNITSday_ProfileElementVm);
            isPgvSagemcom = IsPgvSagemcom;

        }

        protected override OutType GetOutType(MeasureType Type)
        {
            switch (Type)
            {
                case MeasureType.Daily:
                    return OutType.Tot_Vm_g;
                case MeasureType.DailyError:
                    return OutType.Tot_Vme_g;
                case MeasureType.HourlyFlowrate:
                    return OutType.Qm_1h;
                case MeasureType.Billing:
                    return OutType.Tot_Vm_pf;
                case MeasureType.BillingError:
                    return OutType.Tot_Vme_pf;
                case MeasureType.BillingMax:
                    return OutType.Qm_max_pf;
                case MeasureType.Current:
                    return OutType.Tot_Vm;
                case MeasureType.CurrentError:
                    return OutType.Tot_Vme;
                default:
                    return OutType.None;
            }
        }
        protected override EgId.EInfoBase GetEventDescription(ushort id, LogSource logSrc)
        {
            return GetEventDescription_12(id, logSrc);
        }
        protected override bool StoreLteSignalLevelExtra(IStrategyResult sr, object oResult)
        {
            try
            {
                if (sr.InternalInfo.NetMonitoring == null)
                    sr.InternalInfo.NetMonitoring = new NetworkMonitoring();

                object[] oVector = (object[])oResult;
                if (oVector.Length != 4)
                    return false;

                sr.InternalInfo.NetMonitoring.T3402 = (ushort)oVector[0];
                sr.InternalInfo.NetMonitoring.T3412 = (ushort)oVector[1];

                sr.InternalInfo.NetMonitoring.RSRQ = ConvertRSRQ_dbm((byte)oVector[2]);

                sr.InternalInfo.NetMonitoring.RSRP = ConvertRSRP_dbm((byte)oVector[3]);

                LoggerManager.Debug($"ID {sr.IDTLT} - Got lte_quality_of_service: T3402 {sr.InternalInfo.NetMonitoring.T3402}; T3412 {sr.InternalInfo.NetMonitoring.T3412};" +
                   $" RSRQ {sr.InternalInfo.NetMonitoring.RSRQ} dBm; RSRP {sr.InternalInfo.NetMonitoring.RSRP} dBm ");

                return true;
            }
            catch (Exception Ex)
            {
                LoggerManager.Error(Ex.Message);
                return false;
            }
        }


        #region [Store_] Memorizzazione su StrategyResult

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            string sVF = Build_Custom_Firmware_Version(oResult as byte[]);
            return Store_VF(sr, sVF, objId);
        }
        public static string Build_Custom_Firmware_Version(byte[] bVersion)
        {
            string sVersion = Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar(bVersion));
            if (sVersion.Length == 6)
                sVersion = $"{sVersion.Substring(0, 1)}.{sVersion.Substring(1, 1)}.{sVersion.Substring(2, 2)}.{sVersion.Substring(4, 2)}";
            return sVersion;
        }

        protected override bool StoreValveConfigurationPGV(IStrategyResult sr, object oResult)
        {
            if (!isPgvSagemcom)
                return base.StoreValveConfigurationPGV(sr, oResult);

            if (!IsPgvSupported)
                throw new MethodAccessException("Method not available");
            UInt16 tmp = SetPgvBit6((UInt16)oResult);
            string result = new string(Convert.ToString(tmp, 2).Reverse().ToArray()).PadRight(16, '0');
            LoggerManager.Debug($"ID {sr.IDTLT} - Valve programs: {result}");
            (sr.CurrentDeviceConfiguration as GasMeterConfiguration).ValveConfigurationPGVSAGEMCOM = result;
            return true;
        }

        #endregion

    }
}
