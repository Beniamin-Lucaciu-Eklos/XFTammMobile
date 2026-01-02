using SharedDataStore;
using System;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFAlertLimitStruct : NBIoTSFStruct
    {
        public uint alertLimil;

        #region per l'invio
        public NBIoTSFAlertLimitStruct() : base(NBIoTSFObjId.AlertLimit)
        {
        }

        protected override void writeOnStream()
        {
            byte[] timeBa = BitConverter.GetBytes(alertLimil);
            structMs.Write(timeBa, 0, timeBa.Length);
        }

        #endregion
        public override bool ExtractData(IStrategyResult sr)
        {
            throw new NotImplementedException();
        }
    }
}
