namespace SACObjects.Communications.Protocols
{
    public interface IDlmsDecoderProtocol
    {
        #region decoding

        //Il metodo virtuale mi piace poco. C'è un modo migliore?

        /// <summary>
        /// Extract content of GetRequest responce from device
        /// </summary>
        /// <param name="receivedPacket"></param>
        /// <returns> DlmsReceivedData </returns>
        DataManagers.DlmsReceivedData decodeReceivedPacket(byte[] receivedPacket);

        #endregion decoding
    }
}
