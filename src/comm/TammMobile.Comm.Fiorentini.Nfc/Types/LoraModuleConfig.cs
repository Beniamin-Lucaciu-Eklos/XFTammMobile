namespace TammMobile.Comm.Fiorentini.Nfc.Types
{
    public class LoraModuleConfig
    {
        public bool IsLoraModuleEnabled { get; set; }

        public int DailyTransmission { get; set; }

        public bool IsSpreadingFactorEnabled { get; set; }

        public bool IsHourlyDataTransmissionEnabled { get; set; }

        public byte[] Payload { get; set; }
    }
}
