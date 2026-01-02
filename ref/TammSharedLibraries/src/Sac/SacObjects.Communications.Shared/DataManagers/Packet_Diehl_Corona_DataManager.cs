using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.DataManagers
{
    public class Packet_Diehl_Corona_DataManager : Packet_DataManager
    {
        public Packet_Diehl_Corona_DataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG) : base(Zona, DSTenabled, OFG) { }

        /// <summary>
        /// Estrazione lettura 
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns>Misura di Tot_Vm con timestamp</returns>
        public override List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX)
        {
            MeterReading mr = new MeterReading
            {
                PhysicalQuantity = OutType.Tot_Vm,
                Value = MBusHelper.DecodeInt32Bcd(buffer, 4, 4) * MBusHelper.DecodeMBusVIFVolume(buffer[3])
            };
            mr.Check = (mr.Value.HasValue) ? ValidityCheck.Ok : ValidityCheck.Invalid;

            DateTime? timestamp = MBusHelper.DecodeMBusDate(buffer[21], buffer[22]);
            if (timestamp.HasValue)
                mr.Timestamp = BaseTime.ConvertUTCToRemoteTime(UTCofRX);    //In attesa di correzione del valore spedito dal meter utilizzo il timestamp di ricezione del pacchetto da parte del GW
            else
                mr.Check = ValidityCheck.Invalid;

            return new List<MeterReading>() { mr };
        }
    }
}
