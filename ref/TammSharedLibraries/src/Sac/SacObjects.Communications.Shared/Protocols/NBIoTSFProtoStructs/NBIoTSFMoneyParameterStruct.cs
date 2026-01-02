using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDataStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.Protocols.NBIoTSFProtoStructs
{
    public class NBIoTSFMoneyParameterStruct : NBIoTSFStruct
    {
        public DateTime timeStamp;
        private uint timeStampSeconds;
        public uint remainingGasConsumption;
        public int newBalance;

        #region per l'invio
        public NBIoTSFMoneyParameterStruct() : base(NBIoTSFObjId.MoneyParameter)
        {
        }

        protected override void writeOnStream()
        {
            timeStampSeconds = EpochLibrary.Unix.FromDateTime(timeStamp);
            byte[] tmpByteArray = BitConverter.GetBytes(timeStampSeconds);
            structMs.Write(tmpByteArray, 0, tmpByteArray.Length);

            tmpByteArray = NBIoTSFDataManager.uintToBcdArray(remainingGasConsumption);
            if (tmpByteArray.Length > 4)
                throw new Exception("BCD array too long");
            if (tmpByteArray.Length == 4)
            {
                structMs.Write(tmpByteArray, 0, tmpByteArray.Length);
            }
            else
            {
                byte[] bcdByteArray = new byte[4];
                Array.Copy(tmpByteArray, bcdByteArray, tmpByteArray.Length);
                structMs.Write(bcdByteArray, 0, bcdByteArray.Length);
            }

            tmpByteArray = BitConverter.GetBytes(newBalance);
            structMs.Write(tmpByteArray, 0, tmpByteArray.Length);
        }

        #endregion

        #region per la ricezione

        public NBIoTSFMoneyParameterStruct(byte[] completePacket) : base(completePacket)
        {
            int index = (int)NBIoTSFGeneralPacket.dataStartIndex;
            timeStampSeconds = BitConverter.ToUInt32(completePacket, index);

            timeStamp = EpochLibrary.Unix.ToDateTime(timeStampSeconds);
            index += 4;

            remainingGasConsumption = NBIoTSFDataManager.bcdArrayToUintAndSwap(completePacket, (uint)index, 4) / 10;
            index += 4;

            newBalance = BitConverter.ToInt32(completePacket, index);
            index += 4;
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            if (sr.CurrentDeviceConfiguration.PrePayment == null)
                sr.CurrentDeviceConfiguration.PrePayment = new PrePaymentGroup();

            sr.CurrentDeviceConfiguration.PrePayment.balanceOnDevice = newBalance;
            sr.CurrentDeviceConfiguration.PrePayment.devBalanceTimeStamp = timeStamp;
            return true;
        }
        #endregion

    }
}
