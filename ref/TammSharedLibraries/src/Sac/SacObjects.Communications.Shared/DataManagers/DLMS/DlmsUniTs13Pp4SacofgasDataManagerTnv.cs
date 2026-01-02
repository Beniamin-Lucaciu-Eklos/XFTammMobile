using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Text;

namespace SACObjects.Communications.DataManagers
{
    //Datamanager specializzato per i Sacofgas
    public class DlmsUniTs13Pp4SacofgasDataManagerTnv : DlmsUniTs13Pp4DataManagerTnv
    {
        //Chiama il costruttore base standard con OFG e Remote Zone configurabili ma Device Zone = UTC
        public DlmsUniTs13Pp4SacofgasDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone)
        {
            //Prima del captured object della CF65 c'è un byte. Nel SACOFGAS non è presente.
            IsByteBeforeCF65Present = false;
        }


        #region Personalized Store objects

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            string sVersion = Encoding.ASCII.GetString(StringByteHelper.StripNonVisibleChar((byte[])oResult));
            string[] SVersionParts = new string[]
            {
                sVersion.Substring(0, 1),
                sVersion.Substring(1, 1),
                sVersion.Substring(2, 2),
                sVersion.Substring(4, 2)
            };
            string Firmwareversion = string.Join(".", SVersionParts);
            return Store_VF(sr, Firmwareversion, objId);
        }

        #endregion Personalized Store objects
    }
}
