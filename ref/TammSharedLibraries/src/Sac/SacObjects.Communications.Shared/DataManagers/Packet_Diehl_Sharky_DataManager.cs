using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.DataManagers
{
    public class Packet_Diehl_Sharky_DataManager : Packet_DataManager
    {
        public Packet_Diehl_Sharky_DataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG) : base(Zona, DSTenabled, OFG) { }

        /// <summary>
        /// Estrazione lettura 
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns>Misura di Tot_Vm con timestamp</returns>
        public override List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX)
        {
            List<MeterReading> lstMR = new List<MeterReading>();

            // la documentazione non è chiara sul significato di questa data: 
            //      "example of OMS telegram for heat meter.docx" la indica come data senza ora
            //      "DIEHL analisi trame" la indica come Operating time error counter
            //DateTime? DateOfSample = MBusHelper.DecodeMBusDate(buffer[43], buffer[44]);

            //In attesa di correzione del valore spedito dal meter utilizzo il timestamp di ricezione del pacchetto da parte del GW (COME DIEHL CORONA)
            DateTime UTCofRX_DT = BaseTime.ConvertUTCToRemoteTime(UTCofRX);

            MeterReading mr;
            // Current Volume
            mr = new MeterReading
            {
                PhysicalQuantity = OutType.Tot_Vm,
                Value = MBusHelper.DecodeInt32Bcd(buffer, 10, 4) * MBusHelper.DecodeMBusVIFVolume(buffer[9]),
                Timestamp = UTCofRX_DT
            };
            mr.Check = mr.Value.HasValue ? ValidityCheck.Ok : ValidityCheck.Invalid;            
            lstMR.Add(mr);

            // Current Energy
            mr = new MeterReading
            {
                PhysicalQuantity = OutType.EP,
                Value = MBusHelper.DecodeInt32Bcd(buffer, 4, 4) * MBusHelper.DecodeMBusVIF(buffer[3]),  //DA FARE (Simone) Non sarebbe meglio scoprire il tipo attesa einvocare un metodo specifico come per il volume? Saremmo a prova di errore
                Timestamp = UTCofRX_DT
            };
            mr.Check = mr.Value.HasValue ? ValidityCheck.Ok : ValidityCheck.Invalid;
            lstMR.Add(mr);

            return lstMR;
        }
    }
}
