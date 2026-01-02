using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{

    public class ContazNBIoTRev20DataManager : ContazNBIoTRev02DataManager 
    {
        public ContazNBIoTRev20DataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode) : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
        }


        #region estrazione oggetti


        #region estrazione Oggetto 8

        protected override bool ExtractConnectionParams(byte[] receivedPacket, IStrategyResult sr, ref int index)
        {
            bool extracted = base.ExtractConnectionParams(receivedPacket, sr, ref index);
            if (!extracted)
                return false;

            try
            {
                //NetMode
                ((CtzExtraInfo)sr.InternalInfo).NetMode = receivedPacket[index++];

                //Time Retry1
                ((CtzExtraInfo)sr.InternalInfo).TimeRetry1 = receivedPacket[index++];

                //Time Retry2
                ((CtzExtraInfo)sr.InternalInfo).TimeRetry2 = receivedPacket[index++];

                //Tries1
                ((CtzExtraInfo)sr.InternalInfo).Tries1 = receivedPacket[index++];

                //Tries2
                ((CtzExtraInfo)sr.InternalInfo).Tries2 = receivedPacket[index++];

            }
            catch (Exception)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - Error in extracting connection parameters");
                return false;
            }

            return true;
        }

        #endregion estrazione Oggetto 8


        #endregion estrazione oggetti
    }
}
