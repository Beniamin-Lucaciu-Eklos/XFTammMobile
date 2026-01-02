using System;
using SharedDataStore;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{
    public class ContazNBIoTRev02DataManager : ContazNBIoTRev01DataManager
    {
        public ContazNBIoTRev02DataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }

        #region estrazione oggetti


        #region estrazione Oggetto 1

        protected override bool ExtractProgrammation(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            if (!base.ExtractProgrammation(receivedPacket, sr, ref index))
                return false;

            try
            {
                //Estrazione dell'array che contiene i nove ritardi
                byte[] connectionDelaies = new byte[18];
                Array.Copy(receivedPacket, index, connectionDelaies, 0, 18);
                index += 18;
                ((CtzExtraInfo)sr.InternalInfo).connectionDelaies = connectionDelaies;
            }
            catch (Exception)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Error in extracting connection delaies");
                return false;
            }
            return true;
        }

        #endregion estrazione Oggetto 1


        #endregion estrazione oggetti
    }
}
