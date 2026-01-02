#if DEBUG_TEST_FEATURES
using Microsoft.Extensions.DependencyInjection;
using System;
using TammMobile.Core.App;
using TammMobile.Core.Debugging;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace TammMobile.App;

public class TMDebugOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<ITMApplication>();

        var optionsSingleton = application.Services.GetRequiredService<ITrnOptionsSingleton<TMDebugOptions>>();

        var options = optionsSingleton.Value;

        //options.SetUser("gbondi", "Terranova!1", TrnAuthenticationKind.Form, "0025");
        //options.SetUser("emarino", "Terranova!5", TrnAuthenticationKind.Form, "0025");
        options.SetUser("sdipede", "Terranova!5", TrnAuthenticationKind.Form, "0025");
        //options.SetUser("gblasini", "Terranova89!", TrnAuthenticationKind.Form, "0025");

        options.IsFakeLicense = false;
        options.IsOnlineLicenseToBeChecked = false;

        options.HasUserAllSwFeaturesProfile = false;
        options.HasUserAllTammMobileCodesEnabled = false;
        options.IsAutoLogin = true;
        options.IsOnlineLogin = true;

        //options.PreselectedModelKind = DeviceModelKind.FiorentiniFastModus;

        //options.PreselectedSerialNumber = "16T9M5C2416614888";
        //options.PreselectedDeviceKeys = new TammMobileDeviceSecurityKeysV1
        //{
        //    InstallerKey = "MUeTrbzn4h0ZZBYt5buUaj7fi4aJKNgNfiyU8tInuF+87+R4qqbYvW/uZ1oyb0luBF49r8rvmHRt/Q0Lj9+pjTaoCqt5Y6WpwEsLjp2jHywT05WKz12AzU6go302KMNCXnNnGIkP/clrXNT/lDOJkBWJ6IpqE74KhvN+37UWgK1YKRPcDbC/qtoL9ffNdpmuZ8pbjVAv2IX0/bdYKpymA9FLrK4M1c1mlnCzI3UsNEEx7fDKFB1lC1Fgv34gLAjJj9YYdSRDdAtwlBU2A32LrttiSzGANfNa1JAAXT5AmC/ltfKOO2A6SABpFua3TKUOekUObMKX0yiwDp2qqJblCA==",
        //    Token = "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOjEsIm5hbWUiOiJUZXN0IiwiZXhwIjoxNTc1ODc5ODY3LCJpYXQiOjE1NzUwMTU4Njd9.gNnULpzLQgKSOFgn5VdNFgdHhL6Z3YBO3lgxwmA11nYqGvgLetRlLQNGLb0d-A9hrC0mbsqhkMEjZWOMYC0PLKfkb8pkSZT-SZQ7OkFc_yhK9DM4EdVQ39OiCqnUjrKB2_k7AOoLDQiHJN7OoQGX0Jz18YdXppNmqM_t-tApp_clMYXsMaLeXLSjGss2ZcB0W9wJjtxNVdPxONd5tWD9vxA7cG83YujExKSeBnEyT47UtmOKZ7d8dVfBFwAFsWkYkB52Iv8ZhlEyz0-WAFVUbF9fPyr03BA3i1RRI8CIQGAJcLHKuSasTJbYhOuT2u-l8XpwEUkEnsFWWJItFAHl_CAf7HvkpbOqHRZBP6JLnfVnXQ_ZyEIS1JhVRA9cnyS5jQXG6qnDMnKdV_eyetwi3DWq_RdLhqujheBq-kckDM9p9nhWGomqA0HZswvcw-cmPcaULAgIacjMaNAEnK3R_-TeAyEDsi0mBlN3VlgUDRKn90HK3MwO4s-t4e87SQV4qfkeETwfIj3KOwRn66mDVF_Ar8LQx98XuPMd_MnuIJqqspkiAnkUZFm0bPQEUvOFjUeeUIsN8nwWsRC3erJlmV1gEsro3TC86KIacxEMDZ3wC25k29-46QeHbU8sMRDyFc9KHFdYxcsuMtQenxa0Bc4qvBB593tnUjSdLVWF-2o"
        //};
        options.IsPreBind = true;

        options.IsDebugPageEnabled = false;

        options.Targets.SetFlag(TMDebugTarget.ElectricBTStandAlone, false)
                                .SetFlag(TMDebugTarget.ElectricGMEStandAlone, false)
                                .SetFlag(TMDebugTarget.GasStandAlone, true)
                                .SetFlag(TMDebugTarget.DownloadKeys, false)
                                .SetFlag(TMDebugTarget.IdentifyDevice, true)
                                .SetFlag(TMDebugTarget.Installation, false)
                                .SetFlag(TMDebugTarget.BatteryChange, false)
                                .SetFlag(TMDebugTarget.DataReadings, false)
                                .SetFlag(TMDebugTarget.SettingsPage, false)
                                .SetFlag(TMDebugTarget.WorkForceActivities, false)
                                .SetFlag(TMDebugTarget.WaterConfigurator, false)
                                .SetFlag(TMDebugTarget.WaterWalkByStandAlone, false)
                                .SetFlag(TMDebugTarget.WaterWalkByBackOffice, false)
                                .SetFlag(TMDebugTarget.DebugPage, false);

        options.IsEnableDeviceSecurityKeysDownloadForced = false;

        options.IsCommDemo = false;

        //options.IsBreakOnError.Reset();
        //options.IsBreakOnError.Set();
        //options.IsBreakOnTag.Reset();
        //options.IsBreakOnTag.Set();

        optionsSingleton.NotifyChange();
    }
}
#endif
