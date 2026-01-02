using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class Dlms_UNITSpp4_WatertechVm_DataManager : Dlms_UNITSpp4_Watertech_DataManager
    {
        static readonly DlmsProfileElement UNITSday_ProfileElementVm = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
        {
            new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned),
            new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
            new CapturedEntityDescriptor(OutType.Tot_Vm_g,         OutType.Tot_Vm_g,  DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
            new CapturedEntityDescriptor(OutType.Tot_Vme_g,        OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned, MillimateUnitConverter),
        });


        public Dlms_UNITSpp4_WatertechVm_DataManager(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone)
        {
            ActualDBases = new DlmsDBasess();
            ActualDBases.Add(UNITSday_ProfileElementVm);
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



    }
}