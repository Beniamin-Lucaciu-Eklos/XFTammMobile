using System;
using System.Runtime.Serialization;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Types
{
    public class Val_Attr
    {
        public double Valore { get; set; }
        public TMDeviceReadingValidity Check { get; set; }
        public byte Fascia { get; set; }

        public Val_Attr()
        {
            Valore = 0.0;
            Check = TMDeviceReadingValidity.Null;
            Fascia = 0;
        }
    }

    //Al momento usata solo per poter evitare di creare una List<object> nello strategyResult
    [KnownType(typeof(MeterTableDEC))]
    [KnownType(typeof(MeterTableDE0))]
    [KnownType(typeof(MeterTableDECF))]
    [KnownType(typeof(BillingTable))]
    [KnownType(typeof(ElectricalBillingTable))]
    [KnownType(typeof(MassMarketBillingTable))]
    public abstract class MeterTable
    {
        public byte Channel { get; set; }
        public DateTime DataS { get; set; }
        public TipoTable Tipo { get; set; }
    }

    public class MeterTableDE0 : MeterTable
    {
        public bool OraEstiva { get; set; }
        public bool ShiftAttivo { get; set; }
        public ushort Shift { get; set; }
        public uint Diagnostica { get; set; }
        public ushort NEM { get; set; }
        public byte StatoDispositivo { get; set; }
        public ushort StatoSigilli { get; set; }
    }

    public class MeterTableDEC : MeterTable
    {
        public bool OraEstiva { get; set; }
        public bool ShiftAttivo { get; set; }
        public TMDeviceReadingValidity TotalizzatoreVolumiLordiCheck { get; set; }
        public double TotalizzatoreVolumiLordi { get; set; }
        public TMDeviceReadingValidity TotalizzatoreVolumiCorrettiCheck { get; set; }
        public double TotalizzatoreVolumiCorretti { get; set; }
        public TMDeviceReadingValidity TotalizzatoreVolumiLordiInAllarmeCheck { get; set; }
        public double TotalizzatoreVolumiLordiInAllarme { get; set; }
        public TMDeviceReadingValidity PortataIstantaneaLordaCheck { get; set; }
        public double PortataIstantaneaLorda { get; set; }
        public TMDeviceReadingValidity PortataIstantaneaCorrettaCheck { get; set; }
        public double PortataIstantaneaCorretta { get; set; }
        public byte StatoIngressiDigitali { get; set; }
        public byte StatoAllarmeIngressiDigitali { get; set; }
        public TMDeviceReadingValidity PressioneAssolutaDiMisuraCheck { get; set; }
        public double PressioneAssolutaDiMisura { get; set; }
        public TMDeviceReadingValidity TemperaturaAssolutaDiMisuraCheck { get; set; }
        public double TemperaturaAssolutaDiMisura { get; set; }
        public TMDeviceReadingValidity FattoreDiConversioneCheck { get; set; }
        public double FattoreDiConversione { get; set; }
        public TMDeviceReadingValidity CoefficienteDiCompressibilitaCheck { get; set; }
        public double CoefficienteDiCompressibilita { get; set; }
        public ushort Shift { get; set; }
        public ushort NEM { get; set; }
        public byte StatoDispositivo { get; set; }
        public ushort StatoSigilli { get; set; }
    }

    public class MeterTableDECF : MeterTable
    {
        public ushort NEventi { get; set; }

        public ushort PT { get; set; }
        public bool OraEstiva { get; set; }
        public bool ShiftAttivo { get; set; }
        public Val_Attr[] Valori { get; set; }

        public ushort PTpre { get; set; }
        public DateTime DataS_pre { get; set; }
        public bool OraEstiva_pre { get; set; }
        public bool ShiftAttivo_pre { get; set; }
        public Val_Attr[] Valori_pre { get; set; }
    }

    public class BillingTable : MeterTable
    {
        public TMDeviceReadingValidity Stato { get; set; }
        public double TotVm { get; set; }
        public double Tot_Vb_F1 { get; set; }
        public double Tot_Vb_F2 { get; set; }
        public double Tot_Vb_F3 { get; set; }
        public double TotVb { get; set; }
        public double TotVmAl { get; set; }
        public double TotVmAl_F1 { get; set; }
        public double TotVmAl_F2 { get; set; }
        public double TotVmAl_F3 { get; set; }
    }

    public class MassMarketBillingTable : MeterTable
    {
        public TMDeviceReadingValidity Stato { get; set; } //Ricavato dalle diagnostiche
        //Diagnostic
        //Snapshot reason code
        //Snapshot /Billing period counter
        public double Tot_Vb_F1 { get; set; }
        public double Tot_Vb_F2 { get; set; }
        public double Tot_Vb_F3 { get; set; }
        public double TotVb { get; set; }
        public double Tot_Ve { get; set; }
        public double Qmax { get; set; }
        public DateTime QmaxTimestamp { get; set; }
        //Snapshot Period Diagnostic
        //Active UNI/TS Tariff Plan
    }


    public class ElectricalBillingTable : MeterTable
    {
        public TMDeviceReadingValidity Check { get; set; }
        public bool LettureAConsumo;   //True se i valori di fascia delle energie sono del periodo e non cumulativi
        //public DateTime DataRif;
        public uint Counter { get; set; }
        public double EEA_F1;
        public double EEA_F2;
        public double EEA_F3;
        //public double EEA_F4;
        public double EERInd_F1;
        public double EERInd_F2;
        public double EERInd_F3;
        //public double EERInd_F4;
        public double EERCap_F1;
        public double EERCap_F2;
        public double EERCap_F3;
        //public double EERCap_F4;
        public double EEAexp_F1;
        public double EEAexp_F2;
        public double EEAexp_F3;
        //public double EEAexp_F4;
        public double EERexpCap_F1;
        public double EERexpCap_F2;
        public double EERexpCap_F3;
        //public double EERexpCap_F4;
        public double EERexpInd_F1;
        public double EERexpInd_F2;
        public double EERexpInd_F3;
        //public double EERexpInd_F4;
        public double EMaxP_F1;
        public ClockValue ETimeStampMaxP_F1 { get; set; }
        public double EMaxP_F2;
        public ClockValue ETimeStampMaxP_F2 { get; set; }
        public double EMaxP_F3;
        public ClockValue ETimeStampMaxP_F3 { get; set; }
        //public double EMaxP_F4;
        //public ClockValue ETimeStampMaxP_F4 { get; set; }
        public double EMaxQ_F1;
        public ClockValue ETimeStampMaxQ_F1 { get; set; }
        public double EMaxQ_F2;
        public ClockValue ETimeStampMaxQ_F2 { get; set; }
        public double EMaxQ_F3;
        public ClockValue ETimeStampMaxQ_F3 { get; set; }
        //public double EMaxQ_F4;
        //public ClockValue ETimeStampMaxQ_F4 { get; set; }
        public double EEA_Tot;
        public double EERInd_Tot;
        public double EERCap_Tot;
        public double EEAexp_Tot;
        public double EERexpInd_Tot;
        public double EERexpCap_Tot;
    }
}
