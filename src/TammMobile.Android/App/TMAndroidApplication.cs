using TammMobile.App;
using TammMobile.Core.App;

namespace TammMobile.Droid.App;

public class TMAndroidApplication : TMApplication
{
    public TMAndroidApplication()
    : this(default, false)
    {
    }

    public TMAndroidApplication(ITMPlatformService platformService, bool isAppToApp)
        : base(platformService, isAppToApp)
    {
    }

    //TMBL !![APP2APP]
    protected override void OnResume()
    {
        base.OnResume();
    }
}