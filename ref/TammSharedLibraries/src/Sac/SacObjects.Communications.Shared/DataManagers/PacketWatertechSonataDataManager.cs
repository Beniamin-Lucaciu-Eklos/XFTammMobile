using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;

namespace SACObjects.Communications.DataManagers
{
    public class PacketWatertechSonataDataManager : PacketWatertechBDataManager
    {
        public PacketWatertechSonataDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
        : base(Zona, DSTenabled, OFG)
        {
        }

        protected override MeterDiag?[] SpecificDiagnosticDescriptor { get { return WatertechSonataStatusByte; } }

        private static readonly MeterDiag?[] WatertechSonataStatusByte = new MeterDiag?[]
        {
            MeterDiag.Perdita_rilevata,     //0 Leakage
            MeterDiag.Burst,                //1 Rottura
            MeterDiag.Low_battery,          //2 Power Low  
            MeterDiag.Flusso_inverso,       //3 Reverse Alarm  
            MeterDiag.No_Water,             //4 Dry
            MeterDiag.Allarme_generico,     //5 Not Specified anomaly 
            MeterDiag.Allarme_Software,     //6 Not Expected power comsumption (Da gestire "Giorgio")
            MeterDiag.Orfano                //7 Radio Network Orphan 
        };
    }
}
