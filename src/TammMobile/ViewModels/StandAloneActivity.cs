using TammMobile.Core.Activities;

namespace TammMobile.ViewModels
{
    public class StandAloneActivity
    {
        public DeviceActivityCode Code { get; }
        public string Title { get; }
        public string PageName { get; }
        public string Icon { get; }

        public StandAloneActivity(DeviceActivityCode code, string title, string pageName, string icon)
        {
            Code = code;
            Title = title;
            PageName = pageName;
            Icon = icon;
        }
    }
}
