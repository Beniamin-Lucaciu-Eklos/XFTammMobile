using SharedDataStore;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.Abstractions.Helpers
{
    public static class DeviceHesProtocolCodeHelper
    {
        public static string TryComputeRemoteReadingIdFromDeviceInfo(string deviceSerialNumber, string hesProtocolCode, string deviceBrand = null, string deviceModel = null)
        {
            try
            {
                string remoteReadingId = deviceSerialNumber;

                if (!hesProtocolCode.IsNullOrEmpty())
                {
                    if (hesProtocolCode == Costruttore.ACTARIS.ToString())
                    {
                        string SL7000_PREFIX = "SLB761MA";
                        string ACE6000_PREFIX = "ACE661MA";
                        if (deviceSerialNumber.Length == 8)
                        {
                            if (!deviceModel.IsNullOrEmpty())
                            {
                                if (deviceModel.ToUpper().Contains("SL") && deviceModel.Contains("7000"))
                                    remoteReadingId = SL7000_PREFIX + deviceSerialNumber;
                                else if (deviceModel.ToUpper().Contains("ACE") && deviceModel.Contains("6000"))
                                    remoteReadingId = ACE6000_PREFIX + deviceSerialNumber;
                            }
                        }
                    }
                    else if (hesProtocolCode == Costruttore.LANDISGYR.ToString())
                    {
                        string LANDISGYR_PREFIX = "LGZ";
                        if (deviceSerialNumber.Length == 8)
                        {
                            //TODO(Gabriele): NOT ALWAYS TRUE!!!! Need to define with manufacturer
                            remoteReadingId = LANDISGYR_PREFIX + deviceSerialNumber;
                        }
                    }
                    else if (hesProtocolCode == Costruttore.CEWE.ToString()
                        || hesProtocolCode == Costruttore.CHINT.ToString()
                        || hesProtocolCode == Costruttore.DPEE.ToString()
                        || hesProtocolCode == Costruttore.ISKRA_DLMS.ToString()
                        || hesProtocolCode == Costruttore.LEVERTECH.ToString()
                        || hesProtocolCode == Costruttore.PAFAL.ToString()
                        || hesProtocolCode == Costruttore.SIEMENS.ToString()
                        || hesProtocolCode == Costruttore.ELSTER_A1700.ToString()
                        || hesProtocolCode == Costruttore.EMH.ToString()
                        || hesProtocolCode == Costruttore.EMH_DLMS.ToString()
                        || hesProtocolCode == Costruttore.EMH_MODE_E_DLMS.ToString()
                        || hesProtocolCode == Costruttore.ISKRA_DLMS_HDLC.ToString()
                        || hesProtocolCode == Costruttore.ISKRA_IEC62056.ToString()
                        || hesProtocolCode == Costruttore.LANDISGYR_IEC62056.ToString())
                    {
                        remoteReadingId = deviceSerialNumber;
                    }
                }

                return remoteReadingId;
            }
            catch (Exception ex)
            {
                throw new TrnCriticalException($"Error mapping RemoteReadingId with parameters (Device Serial Number: {deviceSerialNumber}, HesProtocol: {hesProtocolCode}): {ex.Message}");
            }
        }
    }
}
