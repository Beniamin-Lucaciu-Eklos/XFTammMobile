using Newtonsoft.Json;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketWinccoaDataManager : Packet_DataManager  
    {

        public PacketWinccoaDataManager(TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG) { }

        
        public override List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX)
        {
            //{
            // "tag": "T_MON_010050_010094_001_MF_PRIM1_ENE01",
            // "kwh": 191488.984375,
            // "ts": "2024-03-19T06:59:20Z"
            // }
            try
            {
                WinccoaMessage Packet = JsonConvert.DeserializeObject<WinccoaMessage>(Encoding.ASCII.GetString(buffer));
                MeterReading MeterReading = new MeterReading();
                MeterReading.Timestamp = BaseTime.ConvertUTCToRemoteTime(GetTimeStampUTC(Packet.UtcTimeStamp));
                MeterReading.Value = Packet.Measure * 1000.0;   //Sono KWh, li convertiamo in W 
                MeterReading.Check = ValidityCheck.Ok;
                MeterReading.PhysicalQuantity = OutType.EHeat;  //Sono Wh
                //MeterReading.PhysicalQuantity = OutType.Tot_EP; //Provvisoria, associata a una energia importata (anche se il dbdescriptor ricorda una potenza ma sono Wh)

                return new List<MeterReading>() { MeterReading };
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"[ExtractReadings]: {ex}");
                return null;
            }
        }

        private DateTime GetTimeStampUTC(string Timestamp)
        {
            //Il formato di Winccoa è 2024-06-28T12:19:18Z
            return DateTime.TryParse(Timestamp, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AdjustToUniversal, out DateTime Received_at) ? Received_at : DateTime.MinValue;
        }

    }
}
