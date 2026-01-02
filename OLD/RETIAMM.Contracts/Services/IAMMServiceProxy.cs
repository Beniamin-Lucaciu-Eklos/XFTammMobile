using TammMobile.Contracts.Devices;
using TammMobile.Contracts.MDMServiceAMMReference;
using TammMobile.Contracts.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Services
{
    public interface IAMMServiceProxy : IDisposable
    {
        IUserContext UserContext { get; }
        bool RetryLoginAfterFail { get; set; }
        WebServiceStatus Status { get; }

        WebServiceOutcome<PreProtectedManagementCommandFrame[]> BuildPreProtectedManagementCommand(IDeviceIdentity identity, string fileName);
        WebServiceOutcome<bool?> CheckTSMLibraryActivation();
        WebServiceOutcome<AZI_AMM[]> GetAZIItems();
        WebServiceOutcome<AndroidPackage> GetCurrentAndroidPackage();
        WebServiceOutcome<AndroidPackageInfo> GetCurrentAndroidPackageInfo();
        WebServiceOutcome<MDMFirmware> GetFirmware(string fln);
        WebServiceOutcome<MDMFirmware[]> GetFirmwareListAvailable(string cost);
        WebServiceOutcome<ATC_AMM[]> GetATCList();
        WebServiceOutcome<SHUCAR_AMM[]> GetSHUCARList();
        WebServiceOutcome<FLATCFGNEG[]> GetFlatConfigurationItems();
        WebServiceOutcome<OPE_AMM[]> GetOPEItems();
        WebServiceOutcome<MDMSecurityKeys> GetSecurityKeys(IDeviceIdentity identity);
        WebServiceOutcome<byte[]> GetTSMLibraryActivationKey();
        WebServiceOutcome<ILoginInfoExtended> LoginByIdnAndBarcode(string idn, string barcode);
        WebServiceOutcome<ILoginInfoExtended> LoginByUsernameAndPassword(string idn, string username, string password);
        WebServiceOutcome RevokeTSMLibrary();
        WebServiceOutcome SetOfflineManagementFrameCounter(IDeviceIdentity identity);
        WebServiceOutcome<MDMCollegamento[]> GetElencoCollegamentiOdierni(IDeviceIdentity identity, bool getLastOnly);

        bool IsSacModuleEnabled { get; }
    }
}