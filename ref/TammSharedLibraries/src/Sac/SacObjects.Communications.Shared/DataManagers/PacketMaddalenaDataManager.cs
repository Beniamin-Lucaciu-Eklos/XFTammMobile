using System;
using System.Collections.Generic;
using System.Linq;
using SharedDataStore;
using SACObjects.Communications;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{
    public abstract class PacketMaddalenaDataManager : MBusDataManager  // Clyde CS
    {
        protected PacketMaddalenaDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG) { }

        //protected override OutType CustomizeOutType(OutType entity, FunctionField function_field, int storage_number)
        protected override OutType CustomizeOutType(Drh item)
        {
            switch (item.DIB.FUNCTION_FIELD)
            {
                case FunctionField.Max:
                    return OutType.Qm_max_g;        //Modificato 26/01/22 con le nuove grandezze per il servizio idrico
                case FunctionField.Min:
                    return OutType.Qm_min_g;        //Modificato 26/01/22 con le nuove grandezze per il servizio idrico
                default:
                    switch (item.DIB.STORAGE_NUMBER)
                    {
                        case 8:
                            if (item.VIB.Out_Type == OutType.Tot_Vmr)
                            {
                                return OutType.Tot_Vmr_g;
                            }
                            break;
                        case 9:
                            if (item.VIB.Out_Type == OutType.Tot_Vmr)
                                return OutType.Tot_Vmr_pf;
                            else
                                return OutType.Tot_Vm_pf;
                    }
                    return item.VIB.Out_Type;
            }
        }

        protected override bool CheckDiagnosticValue(Drh[] meterDiagDiagnostic, IStrategyResult sr)
        {
            try
            {
                foreach (var drh in meterDiagDiagnostic)
                {
                    if (drh.VIB.Description.Replace(" ", "").ToLower().Equals("diagnosticamensile"))
                    {
                        // Ci serve gestirlo? per ora lo stampo solo sul log
                        LoggerManager.Debug($"ID {sr.IDTLT} - Skipping meter month diagnostic data of storage: {drh.DIB.STORAGE_NUMBER} : {drh.DIB.DATA_FIELD}");
                    }
                    else
                    {
                        byte sWord = Convert.ToByte(drh.DIB.DATA_FIELD);
                        List<MeterDiag> mInsDiag = StringBitHelper.BitmappedFlagsToList(sWord, MeterDiagFromMaddalena);
                        //TODO (verifica) È corretto riportare in 'Diagnostica' l'OR di tutte le diagnostiche (giornaliere) ricevute?
                        //Non dovremmo riportare solo la Diagnostica corrente?
                        sr.DiagnosticInformation = sr.DiagnosticInformation.Union(mInsDiag).ToList();
                        LoggerManager.Debug($"ID {sr.IDTLT} - Add meter diagnostic data of storage: {drh.DIB.STORAGE_NUMBER} : {Convert.ToString(sWord, 2).PadLeft(8, '0')}");
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return true;
        }

        private static readonly MeterDiag?[] MeterDiagFromMaddalena = new MeterDiag?[]
        {
            MeterDiag.Flusso_inverso,                       //0
            MeterDiag.Perdita_rilevata,                     //1
            MeterDiag.Tampering,                            //2
            MeterDiag.Portata_contatore_fuori_limite,       //3
            ///    ????
            //MeterDiag.OverflowIs,                         //4
            //MeterDiag.MeterReversedIs,                    //5
            MeterDiag.No_Consumption,                       //6
        };
    }
}
