using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpp4_SamgasVm_DataManager : Dlms_UNITSpp4_Samgas_DataManager
    {
        public static readonly DlmsProfileElement UNITShour_ProfileElementVm = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour_Fiorentini, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.Qm_1h,            OutType.Qm_1h,     DlmsDataType.LongUnsigned, MillimateUnitConverter),
            new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.LongUnsigned)
        });

        static readonly DlmsProfileElement UNITSday_ProfileElementVm = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vm_g,         OutType.Tot_Vm_g,  DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
            new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter), //Tot_Vbe_g finchè non capiamo come si differenza da Tot_Vme_g, non si usa (al suo posto Tot_Vme_g)
        });

        public Dlms_UNITSpp4_SamgasVm_DataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone, DeviceFirmwareVersion Version)
            : base(OFG, RemoteZone, Version)
        {
            ActualDBases = new DlmsDBasess();
            ActualDBases.Add(UNITSday_ProfileElementVm);
        }

        public override DlmsProfileElement GetUNITShour_Profile()
        {
            return UNITShour_ProfileElementVm;
        }

        protected override void DBCustomExtraction(string sIDTLT, DlmsPostProcessUnit item)
        {
            //Nel caso specifico del SAMGAS l'unica differenza dagli standard è per le richiesta (che non può essere fatta a giorni pieni)
            //Quindi per l'estrazione può essere usato il metodo standard
            DBStandardExtraction(sIDTLT, UNITShour_ProfileElementVm, item);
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
    }
}