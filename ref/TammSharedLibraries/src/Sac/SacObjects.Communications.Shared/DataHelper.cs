using System;
using System.Linq;
using SharedDataStore;

namespace SACObjects.Communications
{
    public static class DataHelper
    {
        //Spostato qui per facilitare lo snellimento della solution del termiale GRDF
        public enum Period
        {   //Attenzione, per eventuali inserzioni, mantenere l'ordine crescente
            QuarterHour,
            Hour,
            Day,
            Billing,
        }

        public static bool IsInstantMeasure(OutType ot)
        {
            return GetSamplePeriod(ot) == TimeSpan.Zero;
        }
        public static bool IsDailyMeasure(OutType ot)
        {
            return GetSamplePeriod(ot) == TimeSpan.FromDays(1);
        }

        public static TimeSpan GetSamplePeriod(OutType ot)
        {
            string sTest = ot.ToString();

            if (sTest.EndsWith("max_g"))
            {
                return TimeSpan.Zero;
            }

            if (sTest.EndsWith("min_g"))
            {
                return TimeSpan.Zero;
            }

            if (sTest.EndsWith("_h") ||
                sTest.EndsWith("_1h"))                                         //Letture per Trace di valori Orari
            {
                return TimeSpan.FromHours(1);
            }
            if (sTest.EndsWith("_g"))                                          //Letture per Trace di valori Giornalieri
            {
                return TimeSpan.FromDays(1);
            }
            if (sTest.EndsWith("_15"))                                         //Letture per Trace di valori Orari
            {
                return TimeSpan.FromMinutes(15);
            }
            if (sTest.EndsWith("_5"))                                          //Letture per Trace di valori Orari
            {
                return TimeSpan.FromMinutes(5);
            }
            if (sTest.EndsWith("_m") ||                                        //Letture per Billing
              //sTest.EndsWith("_pf") ||                                       //Letture per Billing trasformato in 'istantaneo' per lasciarlo tra le letture in modo da abbandonare l'uso delle Tables
                sTest.EndsWith("_f1") ||                                       //Letture per Billing
                sTest.EndsWith("_f2") ||                                       //Letture per Billing
                sTest.EndsWith("_f3") ||                                       //Letture per Billing
                ot == OutType.Parametri)                                       //Letture per Billing
            {
                return TimeSpan.FromDays(30);
            }
            return TimeSpan.Zero; //Usato x i valori ISTANTANEI
            //return TimeSpan.MaxValue;
        }

        public static OutType GetTotForTraceOf(OutType ot)
        {
            switch (ot)
            {
                case OutType.Qm_1h:
                    return OutType.Tot_Vm_g;
                case OutType.Qb_h:
                    return OutType.Tot_Vb_g;
                case OutType.P_h:
                    return OutType.Tot_Vme_g;
                case OutType.T_h:
                    return OutType.Qbc_max_g;

                case OutType.Vm_g:
                case OutType.Tot_Vm_g:
                case OutType.Vm_m:
                    return OutType.Tot_Vm;
                case OutType.Tot_Vme_g:
                    return OutType.Tot_Vme_pf;  //Incorretto: dovrebbe essere Tot_Vme
                case OutType.Tot_Vb_g:
                case OutType.Vb_g:
                case OutType.Qbc_max_g:
                case OutType.Diagnostica:
                    return OutType.Tot_Vb;
            }
            string sTmp = ot.ToString();
            if (sTmp[sTmp.Length - 1] == 'h')
                return OutType.Tot_Vb_g;
            return OutType.Tot_Vb;
        }

        public static Period GetPeriodFromOutType(OutType ot)
        {
            string sTest = ot.ToString();
            if (sTest.EndsWith("_h") ||
                sTest.EndsWith("_1h"))                                         //Letture per Trace di valori Orari
            {
                return Period.Hour;
            }
            if (sTest.EndsWith("_g"))                                          //Letture per Trace di valori Giornalieri
            {
                return Period.Day;
            }
            if (sTest.EndsWith("_15"))                                         //Letture per Trace di valori Orari
            {
                return Period.QuarterHour;
            }
            if (sTest.EndsWith("_m") ||                                        //Letture per Billing
                //sTest.EndsWith("_pf") ||                                     //Letture per Billing trasformato in 'istantaneo' per lasciarlo tra le letture in modo da abbandonare l'uso delle Tables
                sTest.EndsWith("_f1") ||                                       //Letture per Billing
                sTest.EndsWith("_f2") ||                                       //Letture per Billing
                sTest.EndsWith("_f3") ||                                       //Letture per Billing
                ot == OutType.Parametri)                                       //Letture per Billing
            {
                return Period.Billing;
            }
            return (Period)0xFF;
        }

        ///// <summary>
        ///// Trasforma l'OutType per inserirlo nelle CTV oppure nei nuovi SingleSample
        ///// </summary>
        ///// <param name="origOutType"></param>
        ///// <returns></returns>
        //public static OutType GetOutTypeForCTV(OutType origOutType)
        //{
        //    OutType retVal = OutType.None;

        //    switch (origOutType)
        //    {
        //        case OutType.Pu:
        //        case OutType.Pu_min:
        //        case OutType.Pu_mean:
        //        case OutType.Pu_max:
        //            retVal = OutType.Pu;
        //            break;

        //        case OutType.P:
        //        case OutType.P_15:
        //        case OutType.P_h:
        //        case OutType.P_min:
        //        case OutType.P_mean:
        //        case OutType.P_max:
        //            retVal = OutType.P;
        //            break;

        //        case OutType.T:
        //        case OutType.T_15:
        //        case OutType.T_h:
        //        case OutType.T_min:
        //        case OutType.T_mean:
        //        case OutType.T_max:
        //            retVal = OutType.T;
        //            break;

        //        case OutType.Qm:
        //        case OutType.Qm_15:
        //        case OutType.Qm_1h:
        //            retVal = OutType.Qm;
        //            break;

        //        case OutType.Qb:
        //        case OutType.Qb_15:
        //        case OutType.Qb_h:
        //            retVal = OutType.Qb;
        //            break;

        //        default:
        //            retVal = origOutType;
        //            break;
        //    }

        //    return retVal;
        //}

        #region SingleSample

        private static readonly OutType[] ValidSingleSampleOutTypes = new OutType[]
        {
            //Fast, Ausy, D&D
            OutType.Pu,
            OutType.Pu_15,
            OutType.Pu_mean,
            OutType.P,
            OutType.P_15,
            OutType.P_mean,
            OutType.T,
            OutType.T_15,
            OutType.T_mean,
            OutType.Qm,
            OutType.Qm_15,
            OutType.Qm_1h,
            OutType.Qb,
            OutType.Qb_15,
            OutType.Qb_h,

            //Fio2, Minidl
            OutType.Apertura,
            OutType.Qb1,
            OutType.Pu2,
            OutType.Apertura2,
            OutType.Qb2,
            OutType.Tot_Vb,
            OutType.Qb,
            OutType.Tenv,
            OutType.Qm
        };

        public static bool IsAValidSingleSampleOutType(OutType outType)
        {
            return ValidSingleSampleOutTypes.Contains(outType);
        }

        public static OutType GetOutTypeForSingleSample(OutType origOutType)
        {
            OutType retVal = OutType.None;

            switch (origOutType)
            {
                case OutType.Pu:
                case OutType.Pu_15:
                case OutType.Pu_mean:
                    retVal = OutType.Pu;
                    break;

                case OutType.P:
                case OutType.P_15:
                case OutType.P_mean:
                case OutType.P_h:
                    retVal = OutType.P;
                    break;

                case OutType.T:
                case OutType.T_15:
                case OutType.T_mean:
                case OutType.T_h:
                    retVal = OutType.T;
                    break;

                case OutType.Qm:
                case OutType.Qm_15:
                case OutType.Qm_1h:
                    retVal = OutType.Qm;
                    break;

                case OutType.Qb:
                case OutType.Qb_15:
                case OutType.Qb_h:
                    retVal = OutType.Qb;
                    break;
            }

            return retVal;
        }

        #endregion SingleSample


        public static MeasureDescriptor CreateMeasureDescriptor(DateTime Time, OutType Type, double Value, ValidityCheck Validity, DateTime Now)
        {
            return new MeasureDescriptor()
            {
                Timestamp_R = Time,
                Grandezza = Type,
                Valore = Value,
                Check = Validity,
                FirstTimeRead = Now
            };
        }
    }
}
