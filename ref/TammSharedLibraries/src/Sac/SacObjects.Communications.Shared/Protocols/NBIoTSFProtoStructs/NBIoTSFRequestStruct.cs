using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFRequestStruct : NBIoTSFStruct
    {
        #region per l'invio
        public NBIoTSFRequestStruct(NBIoTSFObjId dataID) : base(dataID)
        {
        }

        #endregion

        public override bool ExtractData(IStrategyResult sr)
        {
            throw new NotImplementedException();
        }

        protected override void writeOnStream()
        {
        }
    }
}
